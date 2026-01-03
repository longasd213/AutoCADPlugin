using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;

namespace AutoCADPlugin.Commands
{
    public static class DrawDoorService
    {
        public static void Execute()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var ed = doc.Editor;
            var db = doc.Database;

            // 1️⃣ Chọn bản lề
            var ptRes = ed.GetPoint("\nChọn điểm bản lề cửa:");
            if (ptRes.Status != PromptStatus.OK) return;

            // 2️⃣ Nhập width
            var widthRes = ed.GetDouble("\nNhập chiều rộng cửa:");
            if (widthRes.Status != PromptStatus.OK || widthRes.Value <= 0)
            {
                ed.WriteMessage("\nChiều rộng không hợp lệ.");
                return;
            }

            var jig = new DoorJig(ptRes.Value, widthRes.Value);
            if (ed.Drag(jig).Status != PromptStatus.OK) return;

            // 🔐 BẮT BUỘC KHI GỌI TỪ PALETTE / WPF
            using (doc.LockDocument())
            using (var tr = db.TransactionManager.StartTransaction())
            {
                var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var btr = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace],
                    OpenMode.ForWrite);

                foreach (var ent in jig.GetEntities())
                {
                    btr.AppendEntity(ent);
                    tr.AddNewlyCreatedDBObject(ent, true);
                }

                tr.Commit();
            }
        }
    }
}
