using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class BattleSouShenRefinerSKillItemUI : UIControllerBase, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
{
	public void OnDrag(PointerEventData p1)
	{
		if (CanUse())
		{
			Vector2 p2 = BattleCardGameHelper.GetCurrentTouchPosition();
			Singleton<EventManager>.Instance._0024cOb(EventID.SouShenBattleRefinerSKillOnDrag, this, p2);
		}
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		if (CanUse())
		{
			Vector2 p2 = BattleCardGameHelper.GetCurrentTouchPosition();
			Singleton<EventManager>.Instance._0024cOb(EventID.SouShenBattleRefinerSKillDragBegin, this, p2);
		}
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (CanUse())
		{
			Vector2 p2 = BattleCardGameHelper.GetCurrentTouchPosition();
			Singleton<EventManager>.Instance._0024cOb(EventID.SouShenBattleRefinerSKillDragEnd, this, p2);
		}
	}

	private bool CanUse()
	{
		if (!BattleStaticVar.IsHostTeamActiveInClient)
		{
			return false;
		}
		if (BattleLocalManager.Instance.IsReplaying)
		{
			return false;
		}
		if (!BattleCardGameHelper.GetPlayerRefiner()._0024KHA(out var _))
		{
			return false;
		}
		return true;
	}
}
