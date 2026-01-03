using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;

namespace AutoCADPlugin.Commands
{
    public static class DrawSquareService
    {
        public static void Execute()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var ed = doc.Editor;
            var db = doc.Database;

            // 1️⃣ Chọn điểm gốc
            var ptRes = ed.GetPoint("\nChọn điểm bắt đầu (góc dưới trái):");
            if (ptRes.Status != PromptStatus.OK) return;

            // 2️⃣ Nhập độ dài cạnh
            var lenRes = ed.GetDouble("\nNhập độ dài cạnh:");
            if (lenRes.Status != PromptStatus.OK || lenRes.Value <= 0)
            {
                ed.WriteMessage("\nĐộ dài không hợp lệ.");
                return;
            }

            double L = lenRes.Value;
            Point3d p0 = ptRes.Value;
            Point3d p1 = p0 + new Vector3d(L, 0, 0);
            Point3d p2 = p1 + new Vector3d(0, L, 0);
            Point3d p3 = p0 + new Vector3d(0, L, 0);

            var square = new Polyline(4);
            square.AddVertexAt(0, new Point2d(p0.X, p0.Y), 0, 0, 0);
            square.AddVertexAt(1, new Point2d(p1.X, p1.Y), 0, 0, 0);
            square.AddVertexAt(2, new Point2d(p2.X, p2.Y), 0, 0, 0);
            square.AddVertexAt(3, new Point2d(p3.X, p3.Y), 0, 0, 0);
            square.Closed = true;

            using (doc.LockDocument())
            using (var tr = db.TransactionManager.StartTransaction())
            {
                var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var btr = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace],
                    OpenMode.ForWrite);

                btr.AppendEntity(square);
                tr.AddNewlyCreatedDBObject(square, true);
                tr.Commit();
            }
        }
    }
}
