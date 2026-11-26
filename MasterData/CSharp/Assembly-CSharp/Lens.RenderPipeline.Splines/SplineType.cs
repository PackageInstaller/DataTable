using System;

namespace Lens.RenderPipeline.Splines;

[Serializable]
public enum SplineType : byte
{
	CatmullRom,
	Bezier,
	Linear,
	CentripetalCatmullRom
}
