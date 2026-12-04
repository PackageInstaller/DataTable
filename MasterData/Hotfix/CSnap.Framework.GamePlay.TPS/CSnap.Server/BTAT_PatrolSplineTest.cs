using Dreamteck.Splines;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("测试:沿巡逻线巡逻  指定导航线Test", 0)]
[Category("行为树/移动 指定导航线测试")]
public class BTAT_PatrolSplineTest : BTAT_PatrolSpline
{
	[Name("巡逻线", 0)]
	[Description("越小采样越细，沿巡逻线行为越精确")]
	public BBParameter<SplineComputer> mSplineCustom = new BBParameter<SplineComputer>();

	public BBParameter<int> mPatrolSplineID = new BBParameter<int>();

	protected override SplineComputer GetSpline()
	{
		m_SplineIndex = mPatrolSplineID.value;
		return base.GetSpline();
	}
}
