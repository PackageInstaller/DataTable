using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;

namespace IQIGame.Onigao.GamePlay;

public class UniAnimActionState_Gift : UniAnimActionFsmBaseState
{
	private bool _isPlaying;

	public override EUniAnimActionState stateId => EUniAnimActionState.Gift;

	public UniAnimActionState_Gift(UniAnim uniAnim)
		: base(uniAnim)
	{
	}

	public override void OnEnter(EUniAnimActionState prevStateId)
	{
		base.OnEnter(prevStateId);
		_isPlaying = false;
	}

	public override bool IsNextStateValid(EUniAnimActionState nextId)
	{
		if (nextId != EUniAnimActionState.Idle)
		{
			return nextId == EUniAnimActionState.Pause;
		}
		return true;
	}

	public override void OnEvent(EUniAnimActionEvent eventId, params object[] args)
	{
		base.OnEvent(eventId, args);
		if (!_isPlaying && eventId == EUniAnimActionEvent.GiveGift && args.Length != 0 && args[0] is int giftId)
		{
			OnEvent(giftId).Forget();
		}
	}

	private async UniTaskVoid OnEvent(int giftId)
	{
		if (giftId > 0)
		{
			int soulId = TableCenter.skin.Get(curUniAnim.skinId).SoulId;
			CfgGift cfgGift = TableCenter.gift.Get(giftId);
			int index = cfgGift.SoulId.IndexOf(soulId);
			UniAnimActionTag tag = cfgGift.Inclination.get_Item(index) switch
			{
				1 => UniAnimActionTag.Gift_Hate, 
				2 => UniAnimActionTag.Gift_Normal, 
				3 => UniAnimActionTag.Gift_Love, 
				_ => UniAnimActionTag.None, 
			};
			_isPlaying = true;
			try
			{
				await PlayAction(tag);
			}
			finally
			{
				_isPlaying = false;
			}
		}
		ChangeState(EUniAnimActionState.Idle);
	}
}
