using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("关卡更改怪物组阶段", 0)]
[Category("关卡Action/怪物")]
public class Flow_Action_MonsterGroupChangeStage : Flow_Action_Base
{
	[Header("激活怪物组阶段,从0开始;负数关闭怪物组刷怪")]
	public int StageIndex;

	[Header("启动持续刷怪")]
	public bool activeAutoSystem;

	[Header("图销毁时自动移除")]
	public bool AutoDespawn = true;

	public override string name
	{
		get
		{
			if (StageIndex >= 0)
			{
				return $"关卡激活怪物组阶段:{TargetEventName}, stage:{StageIndex}";
			}
			return "关卡关闭怪物组:" + TargetEventName;
		}
	}
}
