using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using System;

namespace AutoCADPlugin.Commands
{
    public static class DrawTriangleService
    {
        public static void Execute()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var ed = doc.Editor;
            var db = doc.Database;

            // 1️⃣ Chọn điểm gốc
            var ptRes = ed.GetPoint("\nChọn điểm bắt đầu tam giác:");
            if (ptRes.Status != PromptStatus.OK) return;

            // 2️⃣ Nhập độ dài cạnh
            var lenRes = ed.GetDouble("\nNhập độ dài cạnh tam giác:");
            if (lenRes.Status != PromptStatus.OK || lenRes.Value <= 0)
            {
                ed.WriteMessage("\nĐộ dài không hợp lệ.");
                return;
            }

            double a = lenRes.Value;
            double h = a * Math.Sqrt(3) / 2;

            Point3d p0 = ptRes.Value;
            Point3d p1 = p0 + new Vector3d(a, 0, 0);
            Point3d p2 = p0 + new Vector3d(a / 2, h, 0);

            var triangle = new Polyline(3);
            triangle.AddVertexAt(0, new Point2d(p0.X, p0.Y), 0, 0, 0);
            triangle.AddVertexAt(1, new Point2d(p1.X, p1.Y), 0, 0, 0);
            triangle.AddVertexAt(2, new Point2d(p2.X, p2.Y), 0, 0, 0);
            triangle.Closed = true;

            using (doc.LockDocument())
            using (var tr = db.TransactionManager.StartTransaction())
            {
                var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var btr = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace],
                    OpenMode.ForWrite);

                btr.AppendEntity(triangle);
                tr.AddNewlyCreatedDBObject(triangle, true);
                tr.Commit();
            }
        }
    }
}
