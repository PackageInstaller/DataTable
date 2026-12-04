using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class UniAnimActionState_Idle : UniAnimActionFsmBaseState
{
	private float _curIdleTime;

	public override EUniAnimActionState stateId => EUniAnimActionState.Idle;

	public UniAnimActionState_Idle(UniAnim uniAnim)
		: base(uniAnim)
	{
	}

	public override void OnEnter(EUniAnimActionState prevStateId)
	{
		base.OnEnter(prevStateId);
		_curIdleTime = 0f;
		curUniAnim.ClearQuestionActionAndFormSwitch();
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (!(_curIdleTime < 0f))
		{
			_curIdleTime += deltaTime;
			if (_curIdleTime >= 30f)
			{
				_curIdleTime = -1f;
				OnIdleTalk().Forget();
			}
		}
	}

	private async UniTaskVoid OnIdleTalk()
	{
		int hour = Singleton<GameServerModule>.Instance.ServerTime.Hour;
		UniAnimActionTag uniAnimActionTag;
		if (hour < 12)
		{
			uniAnimActionTag = ((hour >= 6) ? UniAnimActionTag.Idle_Morning : UniAnimActionTag.Idle_Night);
		}
		else
		{
			uniAnimActionTag = ((hour >= 18) ? UniAnimActionTag.Idle : UniAnimActionTag.Idle_Afternoon);
		}
		UniAnimActionTag tag = uniAnimActionTag;
		await PlayAction(tag, UniAnimActionTag.Idle);
		_curIdleTime = 0f;
	}

	public override bool IsNextStateValid(EUniAnimActionState nextId)
	{
		if (nextId != EUniAnimActionState.Idle)
		{
			return nextId != EUniAnimActionState.None;
		}
		return false;
	}
}
