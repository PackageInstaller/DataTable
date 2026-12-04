using ParadoxNotion.Design;

namespace CSnap.Core;

[Description("在节点开始执行时改变状态，退出时恢复状态")]
public abstract class BTCT_StateKeeper : BT_ConditionTask
{
	public virtual void ChangeState()
	{
	}

	public virtual void RecoverState()
	{
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		ChangeState();
	}

	protected override void OnDisable()
	{
		RecoverState();
		base.OnDisable();
	}
}
