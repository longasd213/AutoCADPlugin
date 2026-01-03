using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;

namespace AutoCADPlugin.Commands
{
    public static class DrawCircleService
    {
        public static void Execute()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var ed = doc.Editor;
            var db = doc.Database;

            // 1️⃣ Chọn tâm
            var centerRes = ed.GetPoint("\nChọn tâm hình tròn:");
            if (centerRes.Status != PromptStatus.OK) return;

            // 2️⃣ Nhập bán kính
            var radiusRes = ed.GetDouble("\nNhập bán kính:");
            if (radiusRes.Status != PromptStatus.OK || radiusRes.Value <= 0)
            {
                ed.WriteMessage("\nBán kính không hợp lệ.");
                return;
            }

            var circle = new Circle
            {
                Center = centerRes.Value,
                Radius = radiusRes.Value
            };

            using (doc.LockDocument())
            using (var tr = db.TransactionManager.StartTransaction())
            {
                var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var btr = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace],
                    OpenMode.ForWrite);

                btr.AppendEntity(circle);
                tr.AddNewlyCreatedDBObject(circle, true);
                tr.Commit();
            }
        }
    }
}
