using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

public struct RadialBlurInfo
{
	public MyFloat time;

	public MyVector3 center;

	public int blurType;

	public int blurIterations;

	public MyFloat blurScale;

	public int radialBlurDir;

	public int radialBlurIteration;

	public MyFloat radialBlurScale;

	public MyFloat range1;

	public MyFloat range2;

	public MyFloat range1FallOff;

	public MyFloat range2FallOff;

	public MyFloat intensity;

	public ConfigMyCurve blurCurve;
}
