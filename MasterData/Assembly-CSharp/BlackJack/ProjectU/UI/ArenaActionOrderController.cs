using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaActionOrderController : UIControllerBase, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler, IDropHandler
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_rectTransform;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_button;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_rarityImage;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_heroImage;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_propertyDummy;

	public ConfigDataCharacterInfo CharacterInfo { get; private set; }

	public int CharId { get; private set; }

	public int Index { get; private set; }

	public event Action<ArenaActionOrderController, PointerEventData> EventOnBeginDrag;

	public event Action<ArenaActionOrderController, PointerEventData> EventOnEndDrag;

	public event Action<PointerEventData> EventOnDrag;

	public event Action<PointerEventData> EventOnDrop;

	public void Initialize(int _1)
	{
		Index = _1;
	}

	public void UpdateView(int _1)
	{
		CharId = _1;
		CharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(CharId);
		if (CharacterInfo != null)
		{
			UIUtility.SetSmallHeadIcon(m_heroImage, m_rarityImage, _1);
			ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy);
			m_rectTransform.SetActiveSafely(_1: true);
		}
		else
		{
			m_rectTransform.SetActiveSafely(_1: false);
		}
	}

	public void Hide()
	{
		m_rectTransform.SetActiveSafely(_1: false);
	}

	public void OnBeginDrag(PointerEventData _1)
	{
		if (m_button != null)
		{
			m_button.interactable = false;
		}
		if (CharId != 0 && EventOnBeginDrag != null)
		{
			EventOnBeginDrag(this, _1);
		}
	}

	public void OnEndDrag(PointerEventData _1)
	{
		if (m_button != null)
		{
			m_button.interactable = true;
		}
		if (CharId != 0 && EventOnEndDrag != null)
		{
			EventOnEndDrag(this, _1);
		}
	}

	public void OnDrag(PointerEventData _1)
	{
		if (CharId != 0 && EventOnDrag != null)
		{
			EventOnDrag(_1);
		}
	}

	public void OnDrop(PointerEventData _1)
	{
		if (CharId != 0 && EventOnDrop != null)
		{
			EventOnDrop(_1);
		}
	}
}
