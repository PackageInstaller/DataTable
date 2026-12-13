using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class BattleSouShenRefinerSKillItemUI : UIControllerBase, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
{
	public void OnDrag(PointerEventData _1)
	{
		if (CanUse())
		{
			Vector2 vector = BattleCardGameHelper.GetCurrentTouchPosition();
			Singleton<EventManager>.Instance._0024wNb(EventID.SouShenBattleRefinerSKillOnDrag, this, vector);
		}
	}

	public void OnBeginDrag(PointerEventData _1)
	{
		if (CanUse())
		{
			Vector2 vector = BattleCardGameHelper.GetCurrentTouchPosition();
			Singleton<EventManager>.Instance._0024wNb(EventID.SouShenBattleRefinerSKillDragBegin, this, vector);
		}
	}

	public void OnEndDrag(PointerEventData _1)
	{
		if (CanUse())
		{
			Vector2 vector = BattleCardGameHelper.GetCurrentTouchPosition();
			Singleton<EventManager>.Instance._0024wNb(EventID.SouShenBattleRefinerSKillDragEnd, this, vector);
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
		if (!BattleCardGameHelper.GetPlayerRefiner()._0024whA(out var _))
		{
			return false;
		}
		return true;
	}
}
