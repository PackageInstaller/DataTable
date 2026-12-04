using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("配置调度参数", 0)]
[Category("行为树/设置参数和状态")]
[Description("配置调度系统所需要的参数")]
public class BTAT_SetDispatchConfig : BT_ActionTask
{
	[Name("调度配置", 0)]
	public AIDispatchConfig DispatchConfig = new AIDispatchConfig();

	protected override void OnExecute()
	{
		base.OnExecute();
		if (DispatchConfig == null)
		{
			EndAction(success: false);
			return;
		}
		DispatchConfig.CloneTo(Context.OwnerEntity.GetComponent<AIDispatchComponent>().DispatchConfig);
		EndAction(success: true);
	}
}
