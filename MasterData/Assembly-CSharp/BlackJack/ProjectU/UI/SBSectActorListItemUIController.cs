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

	public void SetParentScrollRect(LoopScrollRect _1)
	{
		m_parentScrollRect = _1;
	}

	public void UpdateView(StaticActor _1, bool _1)
	{
		Actor = _1;
		IsCanSelect = _1;
		if (Actor == null)
		{
			return;
		}
		m_stateCtrl.SetToUIStateExtra(_1 ? "Normal" : "Grey", false, false);
		m_rarityStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(Actor._0024IbC()), false, false);
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = (Actor._0024TGd() ? Actor._0024RGd() : null);
		if (configDataDivineWeaponInfo == null || configDataDivineWeaponInfo.IsFake)
		{
			m_godWeaponStateCtrl.SetActiveSafely(_1: false);
		}
		else
		{
			m_godWeaponStateCtrl.SetActiveSafely(_1: true);
			m_godWeaponStateCtrl.SetToUIStateExtra((Actor._0024FJC() > 0) ? "Light" : "Gray", true, false);
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(Actor._0024QeC());
		if (configDataCharacterInfo != null)
		{
			UIUtility.SetGameObjectChildrenActive(m_starGroup, Actor._0024FbC());
			m_heroIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(Actor._0024ReC()));
			m_levelTxt.text = Actor._0024fbC().ToString();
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

	public void SetStateOnDrag(bool _1)
	{
		m_stateCtrl.SetToUIStateExtra((!_1) ? "Normal" : "Grey", false, false);
		if (Actor != null)
		{
			UIUtility.SetGameObjectChildrenActive(m_starGroup, Actor._0024FbC());
			CharacterUIUtility.ShowSign(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(Actor._0024QeC()).ActorSign, m_propertyStateCtrl);
		}
	}

	public void OnBeginDrag(PointerEventData _1)
	{
		if (EventOnDragBegin != null && IsCanSelect && (m_parentScrollRect == null || Vector2.Angle(Vector2.right, _1.position - _1.pressPosition) < 60f))
		{
			m_isDraggingSelf = true;
			EventOnDragBegin(this);
			return;
		}
		m_isDraggingSelf = false;
		if (m_parentScrollRect != null)
		{
			m_parentScrollRect.OnBeginDrag(_1);
		}
	}

	public void OnDrag(PointerEventData _1)
	{
		if (m_isDraggingSelf)
		{
			if (EventOnDrag != null && IsCanSelect)
			{
				EventOnDrag(this, _1.position);
			}
		}
		else if (m_parentScrollRect != null)
		{
			m_parentScrollRect.OnDrag(_1);
		}
	}

	public void OnEndDrag(PointerEventData _1)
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
			m_parentScrollRect.OnEndDrag(_1);
		}
	}
}
