using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;

namespace AutoCADPlugin.Commands
{
    public static class DrawTriangle3PtsService
    {
        public static void Execute()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var ed = doc.Editor;
            var db = doc.Database;

            // 1️⃣ Điểm 1
            var p1Res = ed.GetPoint("\nChọn điểm thứ nhất:");
            if (p1Res.Status != PromptStatus.OK) return;

            // 2️⃣ Điểm 2
            var p2Opts = new PromptPointOptions("\nChọn điểm thứ hai:")
            {
                BasePoint = p1Res.Value,
                UseBasePoint = true
            };
            var p2Res = ed.GetPoint(p2Opts);
            if (p2Res.Status != PromptStatus.OK) return;

            // 3️⃣ Điểm 3
            var p3Opts = new PromptPointOptions("\nChọn điểm thứ ba:")
            {
                BasePoint = p2Res.Value,
                UseBasePoint = true
            };
            var p3Res = ed.GetPoint(p3Opts);
            if (p3Res.Status != PromptStatus.OK) return;

            Point3d p1 = p1Res.Value;
            Point3d p2 = p2Res.Value;
            Point3d p3 = p3Res.Value;

            // ❗ Tránh 3 điểm thẳng hàng
            if (IsCollinear(p1, p2, p3))
            {
                ed.WriteMessage("\n3 điểm thẳng hàng – không tạo được tam giác.");
                return;
            }

            var triangle = new Polyline(3);
            triangle.AddVertexAt(0, new Point2d(p1.X, p1.Y), 0, 0, 0);
            triangle.AddVertexAt(1, new Point2d(p2.X, p2.Y), 0, 0, 0);
            triangle.AddVertexAt(2, new Point2d(p3.X, p3.Y), 0, 0, 0);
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

        // 🔍 Kiểm tra 3 điểm có thẳng hàng không
        private static bool IsCollinear(Point3d a, Point3d b, Point3d c)
        {
            var ab = b - a;
            var ac = c - a;
            return ab.CrossProduct(ac).Length < 1e-6;
        }
    }
}
