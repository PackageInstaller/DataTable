using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleActorItemUIController : UIControllerBase, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler, IDropHandler
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_rectTransform;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_button;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_rarityImage;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_heroImage;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_propertyDummy;

	protected BattleActorInfo BattleActorInfo { get; private set; }

	public int ActorId { get; private set; }

	public int Index { get; private set; }

	public bool IsValid { get; private set; }

	public event Action<int, int, PointerEventData> EventOnBeginDrag;

	public event Action<PointerEventData> EventOnEndDrag;

	public event Action<PointerEventData> EventOnDrag;

	public event Action<PointerEventData> EventOnDrop;

	public void Initialize(int p1)
	{
		IsValid = true;
		Index = p1;
	}

	public bool UpdateView(int p1)
	{
		ActorId = p1;
		BattleActorInfo = BattleActorInfoManager.Instance.GetActor(p1);
		if (BattleActorInfo != null)
		{
			UIUtility.SetSmallHeadIcon(m_heroImage, m_rarityImage, BattleActorInfo.CharacterId);
			ActorSignCareerCtrl.SetInfo(BattleActorInfo, m_propertyDummy);
			m_rectTransform.SetActiveSafely(p2: true);
			return true;
		}
		m_rectTransform.SetActiveSafely(p2: false);
		return false;
	}

	public void Hide()
	{
		IsValid = false;
		ActorId = 0;
		m_rectTransform.SetActiveSafely(p2: false);
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		if (m_button != null)
		{
			m_button.interactable = false;
		}
		if (ActorId != 0 && EventOnBeginDrag != null)
		{
			EventOnBeginDrag(ActorId, Index, p1);
		}
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (m_button != null)
		{
			m_button.interactable = true;
		}
		if (ActorId != 0 && EventOnEndDrag != null)
		{
			EventOnEndDrag(p1);
		}
	}

	public void OnDrag(PointerEventData p1)
	{
		if (ActorId != 0 && EventOnDrag != null)
		{
			EventOnDrag(p1);
		}
	}

	public void OnDrop(PointerEventData p1)
	{
		if (ActorId != 0 && EventOnDrop != null)
		{
			EventOnDrop(p1);
		}
	}
}
