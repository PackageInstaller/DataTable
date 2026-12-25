using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectActorListItemUIController : ScrollItemBaseUIController, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	private bool m_isDraggingSelf;

	private LoopScrollRect m_parentScrollRect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroIcon;

	[AutoBind("./QualityImageGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rarityStateCtrl;

	[AutoBind("./PropertyImageGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propertyStateCtrl;

	[AutoBind("./GodWeapon", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_godWeaponStateCtrl;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./PropertyRoot/PropertyIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyIcon;

	[AutoBind("./PropertyRoot/JobIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_jobIcon;

	public StaticActor Actor { get; private set; }

	public bool IsCanSelect { get; private set; }

	public event Action<SBSectActorListItemUIController> EventOnDragBegin;

	public event Action<SBSectActorListItemUIController, Vector2> EventOnDrag;

	public event Action<SBSectActorListItemUIController> EventOnDragEnd;

	public void SetParentScrollRect(LoopScrollRect p1)
	{
		m_parentScrollRect = p1;
	}

	public void UpdateView(StaticActor p1, bool p2)
	{
		Actor = p1;
		IsCanSelect = p2;
		if (Actor == null)
		{
			return;
		}
		m_stateCtrl.SetToUIStateExtra(p2 ? "Normal" : "Grey", p2: false, p3: false);
		m_rarityStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(Actor._0024aGC()), p2: false, p3: false);
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = (Actor._0024ymd() ? Actor._0024wmd() : null);
		if (configDataDivineWeaponInfo == null || configDataDivineWeaponInfo.IsFake)
		{
			m_godWeaponStateCtrl.SetActiveSafely(p2: false);
		}
		else
		{
			m_godWeaponStateCtrl.SetActiveSafely(p2: true);
			m_godWeaponStateCtrl.SetToUIStateExtra((Actor._0024ApC() > 0) ? "Light" : "Gray", p2: true, p3: false);
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(Actor._0024IJC());
		if (configDataCharacterInfo != null)
		{
			UIUtility.SetGameObjectChildrenActive(m_starGroup, Actor._0024xgC());
			m_heroIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(Actor._0024JJC()));
			m_levelTxt.text = Actor._0024WgC().ToString();
			m_propertyIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertyPath(configDataCharacterInfo.ActorSign, configDataCharacterInfo.ID));
			CharacterUIUtility.ShowSign(configDataCharacterInfo.ActorSign, m_propertyStateCtrl);
			ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
			m_jobIcon.sprite = ((configDataCareerInfo != null) ? AssetUtility.GetSprite(configDataCareerInfo.BattleIconPath) : null);
			ColorWeaknessComp component = m_propertyIcon.GetComponent<ColorWeaknessComp>();
			if (component != null)
			{
				component.ChangeSprite();
			}
		}
	}

	public void SetStateOnDrag(bool p1)
	{
		m_stateCtrl.SetToUIStateExtra((!p1) ? "Normal" : "Grey", p2: false, p3: false);
		if (Actor != null)
		{
			UIUtility.SetGameObjectChildrenActive(m_starGroup, Actor._0024xgC());
			CharacterUIUtility.ShowSign(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(Actor._0024IJC()).ActorSign, m_propertyStateCtrl);
		}
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		if (EventOnDragBegin != null && IsCanSelect && (m_parentScrollRect == null || Vector2.Angle(Vector2.right, p1.position - p1.pressPosition) < 60f))
		{
			m_isDraggingSelf = true;
			EventOnDragBegin(this);
			return;
		}
		m_isDraggingSelf = false;
		if (m_parentScrollRect != null)
		{
			m_parentScrollRect.OnBeginDrag(p1);
		}
	}

	public void OnDrag(PointerEventData p1)
	{
		if (m_isDraggingSelf)
		{
			if (EventOnDrag != null && IsCanSelect)
			{
				EventOnDrag(this, p1.position);
			}
		}
		else if (m_parentScrollRect != null)
		{
			m_parentScrollRect.OnDrag(p1);
		}
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (m_isDraggingSelf)
		{
			if (EventOnDragEnd != null && IsCanSelect)
			{
				EventOnDragEnd(this);
			}
		}
		else if (m_parentScrollRect != null)
		{
			m_parentScrollRect.OnEndDrag(p1);
		}
	}
}
