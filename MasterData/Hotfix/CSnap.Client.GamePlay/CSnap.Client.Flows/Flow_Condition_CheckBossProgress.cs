using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查BOSS关跳转进度", 0)]
[Category("关卡Trigger/关卡")]
public class Flow_Condition_CheckBossProgress : Flow_Condition_Base
{
	[Header("进度千分比")]
	public BBParameter<int> BossProgress = 1000;

	public override string name => $"检查BOSS关跳转千分比进度达到[{BossProgress}]（{(float)BossProgress.value * 0.1f}%）";

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		OnChangedTips = AddFlowOutput("触发提示", "Tips");
	}
}
