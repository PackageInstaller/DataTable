using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildActorItemUIController : UIControllerBase, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler, IDropHandler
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

	protected ConfigDataCharacterInfo CharacterInfo { get; private set; }

	public int CharacterId { get; private set; }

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
		CharacterId = p1;
		CharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharacterId);
		if (CharacterInfo != null)
		{
			UIUtility.SetSmallHeadIcon(m_heroImage, m_rarityImage, CharacterId);
			ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
			m_rectTransform.SetActiveSafely(p2: true);
			return true;
		}
		m_rectTransform.SetActiveSafely(p2: false);
		return false;
	}

	public void Hide()
	{
		IsValid = false;
		CharacterId = 0;
		m_rectTransform.SetActiveSafely(p2: false);
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		if (m_button != null)
		{
			m_button.interactable = false;
		}
		if (CharacterId != 0 && EventOnBeginDrag != null)
		{
			EventOnBeginDrag(CharacterId, Index, p1);
		}
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (m_button != null)
		{
			m_button.interactable = true;
		}
		if (CharacterId != 0 && EventOnEndDrag != null)
		{
			EventOnEndDrag(p1);
		}
	}

	public void OnDrag(PointerEventData p1)
	{
		if (CharacterId != 0 && EventOnDrag != null)
		{
			EventOnDrag(p1);
		}
	}

	public void OnDrop(PointerEventData p1)
	{
		if (CharacterId != 0 && EventOnDrop != null)
		{
			EventOnDrop(p1);
		}
	}
}
