using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("切换关卡氛围特效", 0)]
[Category("服务端/关卡/关卡状态")]
public class Flow_Action_AtmosphereControl : Flow_Action_Base
{
	[Header("关卡氛围表Id")]
	public int TargetAtmosphereId = -1;

	public override string name => $"切换关卡氛围特效至：{TargetAtmosphereId}";
}
