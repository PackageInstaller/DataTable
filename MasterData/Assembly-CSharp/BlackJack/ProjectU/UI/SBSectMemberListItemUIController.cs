using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Coffee.UIEffects;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectMemberListItemUIController : UIControllerBase, IDropHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
	public Action<SBSectMemberListItemUIController> EventOnItemClick;

	public Action<SBSectMemberListItemUIController> EventOnHeroCheckClick;

	private bool m_isDraggingSelf;

	public CharacterListItemUIController m_actorCtrl;

	public CharacterShowInfo m_characterShowInfo;

	private UIShiny[] m_shinyList;

	private ScrollRect m_parentScrollRect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./NameTagGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tagStateCtrl;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_redMark;

	[AutoBind("./HeroItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroItemDummy;

	[AutoBind("./AddGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_addButton;

	[AutoBind("./EmptyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_emptyGroup;

	public int SlotId { get; private set; }

	public SBSectShiTuType SlotType { get; private set; }

	public bool IsShiFu { get; private set; }

	public bool IsUnlock { get; private set; }

	public int CharId { get; private set; }

	public StaticActor Actor { get; private set; }

	public ConfigDataSelfBuildSectTuDiInfo TuDiInfo { get; private set; }

	public event Action<SBSectMemberListItemUIController> EventOnDrop;

	public event Action<SBSectMemberListItemUIController> EventOnDragBegin;

	public event Action<SBSectMemberListItemUIController, Vector2> EventOnDrag;

	public event Action<SBSectMemberListItemUIController> EventOnDragEnd;

	public void Init()
	{
		GameObject p = GameObjectInstanteUtil.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>(ConstDefine.m_characterItemResPath), m_heroItemDummy);
		m_actorCtrl = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(p);
		CharacterListItemUIController actorCtrl = m_actorCtrl;
		actorCtrl.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(actorCtrl.EventOnHeroItemClick, new Action<CharacterListItemUIController>(OnClickHeroItem));
		CharacterListItemUIController actorCtrl2 = m_actorCtrl;
		actorCtrl2.EventOnCheckBtnClick = (Action<CharacterListItemUIController>)Delegate.Combine(actorCtrl2.EventOnCheckBtnClick, new Action<CharacterListItemUIController>(OnClickHeroCheckBtn));
		m_addButton.AddClickListener(OnClickAddButton);
		m_button.AddClickListener(OnClickAddButton);
		m_shinyList = m_emptyGroup.GetComponentsInChildren<UIShiny>(includeInactive: true);
	}

	public void SetParentScrollRect(ScrollRect p1)
	{
		m_parentScrollRect = p1;
	}

	public void UpdateView(ConfigDataSelfBuildSectShiFuInfo p1, int p2, bool p3)
	{
		IsShiFu = true;
		SlotId = p1.ID;
		UpdateViewInternal(p1.ShiFuType, p2, p3);
	}

	public void UpdateView(ConfigDataSelfBuildSectTuDiInfo p1, int p2, bool p3)
	{
		IsShiFu = false;
		SlotId = p1.ID;
		TuDiInfo = p1;
		UpdateViewInternal(p1.ShiFuType, p2, p3);
	}

	public void SetStateOnDrag(bool p1)
	{
		m_actorCtrl.SetActiveSafely(!p1);
	}

	private void UpdateViewInternal(SBSectShiTuType p1, int p2, bool p3)
	{
		SlotType = p1;
		CharId = p2;
		IsUnlock = p3;
		switch (SlotType)
		{
		case SBSectShiTuType.SBSectShiTuType_Chief:
			m_tagStateCtrl.SetToUIStateExtra("Chairman", p2: false, p3: false);
			break;
		case SBSectShiTuType.SBSectShiTuType_Elder:
			m_tagStateCtrl.SetToUIStateExtra("Elder", p2: false, p3: false);
			break;
		case SBSectShiTuType.SBSectShiTuType_FirstDisciple:
			m_tagStateCtrl.SetToUIStateExtra("BigSideKick", p2: false, p3: false);
			break;
		default:
			m_tagStateCtrl.SetToUIStateExtra("NormalSideKick", p2: false, p3: false);
			break;
		}
		m_redMark.SetActiveSafely(!IsShiFu && IsUnlock && CharId <= 0 && SBSectHomeUIUtil.HasMemberListSlotRedMark(SlotId));
		if (!IsUnlock)
		{
			m_stateCtrl.SetToUIStateExtra("Lock");
		}
		else if (CharId > 0)
		{
			m_stateCtrl.SetToUIStateExtra("Normal");
			Actor = GameStaticVar.gamePlayer._0024GEe(CharId) as StaticActor;
			if (m_characterShowInfo == null)
			{
				m_characterShowInfo = new CharacterShowInfo(Actor, p2: true);
			}
			else
			{
				m_characterShowInfo._0024gTb(Actor);
			}
			m_actorCtrl.Initialize(m_characterShowInfo, 0, CharacterListItemUIController.CharacterListItemType.MonterRiver);
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra(IsShiFu ? "Add_ShiFu" : "Add_TuDi");
		}
	}

	public void SetCheckBtnActive(bool p1)
	{
		m_actorCtrl.SetCheckBtnActive(p1);
	}

	public void SetShinyActive(bool p1)
	{
		p1 = p1 && IsUnlock && CharId <= 0;
		UIShiny[] shinyList = m_shinyList;
		foreach (UIShiny uIShiny in shinyList)
		{
			if (uIShiny != null)
			{
				if (p1)
				{
					uIShiny.Play();
				}
				else
				{
					uIShiny.Stop();
				}
			}
		}
	}

	private void OnClickHeroItem(CharacterListItemUIController p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}

	private void OnClickHeroCheckBtn(CharacterListItemUIController p1)
	{
		if (EventOnHeroCheckClick != null)
		{
			EventOnHeroCheckClick(this);
		}
	}

	private void OnClickAddButton()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}

	public void OnDrop(PointerEventData p1)
	{
		if (EventOnDrop != null)
		{
			EventOnDrop(this);
		}
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		if (EventOnDragBegin != null && Actor != null && (m_parentScrollRect == null || Vector2.Angle(Vector2.right, p1.position - p1.pressPosition) < 60f || Vector2.Angle(Vector2.left, p1.position - p1.pressPosition) < 60f))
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
			if (EventOnDrag != null && Actor != null)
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
			if (EventOnDragEnd != null && Actor != null)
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
