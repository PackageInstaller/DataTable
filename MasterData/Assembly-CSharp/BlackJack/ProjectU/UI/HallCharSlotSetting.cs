using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

[DisallowMultipleComponent]
public class HallCharSlotSetting : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	[Tooltip("类型")]
	public E_HallCharPosType SlotType;

	[Tooltip("插槽参数")]
	public int P1;

	[Tooltip("默认动作")]
	public string DefaultAni;

	[Tooltip("默认动作")]
	public bool m_isFunOpen = true;

	public HallCharActorBase HallChrActor { get; private set; }

	public void Init(HallCharActorBase _1)
	{
		HallChrActor = _1;
		Refresh();
	}

	public void Refresh()
	{
		UpdateFunOpenStatus();
		if (SlotType == E_HallCharPosType.Rest)
		{
			gameObject.SetActiveSafely(m_isFunOpen);
		}
		else if (SlotType == E_HallCharPosType.DrawCard)
		{
			bool flag = HallUtils.IsDrawCardOpen(_1: false);
			UIUtility.FindChildGameObject(gameObject, "Camp_HuiGuanChouka_FX").SetActiveSafely(flag);
		}
	}

	private void UpdateFunOpenStatus()
	{
		m_isFunOpen = true;
		int  = 0;
		if (SlotType == E_HallCharPosType.Rest)
		{
			m_isFunOpen = GameStaticVar.gamePlayer._0024tee(out );
		}
	}

	public GameObject HudRoot()
	{
		if (HallChrActor != null)
		{
			return HallChrActor.HudRoot();
		}
		if (transform.Find("HudRoot") == null)
		{
			GameObject gameObject = GameObjectUtility.FindChildGameObject_R(base.gameObject, "HudRoot");
			if (gameObject != null)
			{
				return gameObject;
			}
		}
		return base.gameObject;
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if (SlotType == E_HallCharPosType.Rest || SlotType == E_HallCharPosType.DrawCard)
		{
			Singleton<EventManager>.Instance._0024VNb(EventID.Hall_MonsterCharClick, this);
		}
	}
}
