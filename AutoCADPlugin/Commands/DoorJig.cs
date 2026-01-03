using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;

namespace AutoCADPlugin.Commands
{
    public class DoorJig : DrawJig
    {
        private const double MAX_ANGLE = System.Math.PI / 2; // 90°

        private Point3d _hinge;
        private double _width;
        private double _angle;

        private Line _doorLine;
        private Arc _doorArc;

        public DoorJig(Point3d hinge, double width)
        {
            _hinge = hinge;
            _width = width;

            _doorLine = new Line();
            _doorArc = new Arc();
        }

        protected override SamplerStatus Sampler(JigPrompts prompts)
        {
            var opts = new JigPromptAngleOptions("\nKéo chuột (0–90°):")
            {
                BasePoint = _hinge,
                UseBasePoint = true
            };

            var res = prompts.AcquireAngle(opts);
            if (res.Status != PromptStatus.OK)
                return SamplerStatus.Cancel;

            // ⛔ Giới hạn 0–90°
            var angle = res.Value;
            if (angle < 0) angle = 0;
            if (angle > MAX_ANGLE) angle = MAX_ANGLE;

            if (System.Math.Abs(angle - _angle) < 1e-6)
                return SamplerStatus.NoChange;

            _angle = angle;
            return SamplerStatus.OK;
        }

        protected override bool WorldDraw(Autodesk.AutoCAD.GraphicsInterface.WorldDraw draw)
        {
            if (_angle <= 1e-6)
                return true;

            var endPoint = _hinge + new Vector3d(
                _width * System.Math.Cos(_angle),
                _width * System.Math.Sin(_angle),
                0);

            _doorLine.StartPoint = _hinge;
            _doorLine.EndPoint = endPoint;

            _doorArc.Center = _hinge;
            _doorArc.Radius = _width;
            _doorArc.StartAngle = 0;
            _doorArc.EndAngle = _angle;

            draw.Geometry.Draw(_doorLine);
            draw.Geometry.Draw(_doorArc);

            return true;
        }

        public Entity[] GetEntities()
        {
            if (_angle <= 1e-6)
                return new Entity[]
                {
            new Line(_hinge,
                _hinge + new Vector3d(_width, 0, 0))
                };

            return new Entity[]
            {
        new Line(_hinge, _doorLine.EndPoint),
        new Arc(_hinge, _width, 0, _angle)
            };
        }
    }
}
