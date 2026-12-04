using Cysharp.Threading.Tasks;

namespace IQIGame.Onigao.GamePlay;

public class UniAnimActionState_FormSwitch : UniAnimActionFsmBaseState
{
	public override EUniAnimActionState stateId => EUniAnimActionState.FormSwitch;

	public UniAnimActionState_FormSwitch(UniAnim uniAnim)
		: base(uniAnim)
	{
	}

	public override void OnEnter(EUniAnimActionState prevStateId)
	{
		base.OnEnter(prevStateId);
		DoSwitchForm().Forget();
	}

	private async UniTaskVoid DoSwitchForm()
	{
		UniAnim rUniAnim = curUniAnim;
		if (rUniAnim == null)
		{
			return;
		}
		int nGuid = rUniAnim.guid;
		ulong version = rUniAnim.formSwitchVersion;
		if (curUniAnim != null && curUniAnim.questionAction > 0)
		{
			await curUniAnim.PlayAction(curUniAnim.questionAction);
		}
		if (!IsCurrent())
		{
			return;
		}
		if (curUniAnim != null)
		{
			bool flag = await rUniAnim.ExecuteFormSwitch();
			if (!IsCurrent())
			{
				return;
			}
			if (flag && curUniAnim.formConfig != null && curUniAnim.formConfig.InAction > 0)
			{
				await curUniAnim.PlayAction(curUniAnim.formConfig.InAction);
				if (!IsCurrent())
				{
					return;
				}
			}
		}
		ChangeState(EUniAnimActionState.Idle);
		bool IsCurrent()
		{
			if (active && rUniAnim.guid == nGuid)
			{
				return rUniAnim.formSwitchVersion == version;
			}
			return false;
		}
	}

	public override bool IsNextStateValid(EUniAnimActionState nextId)
	{
		if (nextId != EUniAnimActionState.Idle)
		{
			return nextId == EUniAnimActionState.Pause;
		}
		return true;
	}
}
