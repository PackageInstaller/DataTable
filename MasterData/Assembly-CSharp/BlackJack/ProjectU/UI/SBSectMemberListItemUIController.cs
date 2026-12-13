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
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>(ConstDefine.m_characterItemResPath), m_heroItemDummy);
		m_actorCtrl = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(gameObject);
		CharacterListItemUIController actorCtrl = m_actorCtrl;
		actorCtrl.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(actorCtrl.EventOnHeroItemClick, new Action<CharacterListItemUIController>(OnClickHeroItem));
		CharacterListItemUIController actorCtrl2 = m_actorCtrl;
		actorCtrl2.EventOnCheckBtnClick = (Action<CharacterListItemUIController>)Delegate.Combine(actorCtrl2.EventOnCheckBtnClick, new Action<CharacterListItemUIController>(OnClickHeroCheckBtn));
		m_addButton.AddClickListener(OnClickAddButton);
		m_button.AddClickListener(OnClickAddButton);
		m_shinyList = m_emptyGroup.GetComponentsInChildren<UIShiny>(includeInactive: true);
	}

	public void SetParentScrollRect(ScrollRect _1)
	{
		m_parentScrollRect = _1;
	}

	public void UpdateView(ConfigDataSelfBuildSectShiFuInfo _1, int _1, bool _1)
	{
		IsShiFu = true;
		SlotId = _1.ID;
		UpdateViewInternal(_1.ShiFuType, _1, _1);
	}

	public void UpdateView(ConfigDataSelfBuildSectTuDiInfo _1, int _1, bool _1)
	{
		IsShiFu = false;
		SlotId = _1.ID;
		TuDiInfo = _1;
		UpdateViewInternal(_1.ShiFuType, _1, _1);
	}

	public void SetStateOnDrag(bool _1)
	{
		m_actorCtrl.SetActiveSafely(!_1);
	}

	private void UpdateViewInternal(SBSectShiTuType _1, int _1, bool _1)
	{
		SlotType = _1;
		CharId = _1;
		IsUnlock = _1;
		switch (SlotType)
		{
		case SBSectShiTuType.SBSectShiTuType_Chief:
			m_tagStateCtrl.SetToUIStateExtra("Chairman", false, false);
			break;
		case SBSectShiTuType.SBSectShiTuType_Elder:
			m_tagStateCtrl.SetToUIStateExtra("Elder", false, false);
			break;
		case SBSectShiTuType.SBSectShiTuType_FirstDisciple:
			m_tagStateCtrl.SetToUIStateExtra("BigSideKick", false, false);
			break;
		default:
			m_tagStateCtrl.SetToUIStateExtra("NormalSideKick", false, false);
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
			Actor = GameStaticVar.gamePlayer._0024ayD(CharId) as StaticActor;
			if (m_characterShowInfo == null)
			{
				m_characterShowInfo = new CharacterShowInfo(Actor, _1: true);
			}
			else
			{
				m_characterShowInfo._0024uSb(Actor);
			}
			m_actorCtrl.Initialize(m_characterShowInfo, 0, CharacterListItemUIController.CharacterListItemType.MonterRiver);
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra(IsShiFu ? "Add_ShiFu" : "Add_TuDi");
		}
	}

	public void SetCheckBtnActive(bool _1)
	{
		m_actorCtrl.SetCheckBtnActive(_1);
	}

	public void SetShinyActive(bool _1)
	{
		_1 = _1 && IsUnlock && CharId <= 0;
		UIShiny[] shinyList = m_shinyList;
		foreach (UIShiny uIShiny in shinyList)
		{
			if (uIShiny != null)
			{
				if (_1)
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

	private void OnClickHeroItem(CharacterListItemUIController _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}

	private void OnClickHeroCheckBtn(CharacterListItemUIController _1)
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

	public void OnDrop(PointerEventData _1)
	{
		if (EventOnDrop != null)
		{
			EventOnDrop(this);
		}
	}

	public void OnBeginDrag(PointerEventData _1)
	{
		if (EventOnDragBegin != null && Actor != null && (m_parentScrollRect == null || Vector2.Angle(Vector2.right, _1.position - _1.pressPosition) < 60f || Vector2.Angle(Vector2.left, _1.position - _1.pressPosition) < 60f))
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
			if (EventOnDrag != null && Actor != null)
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
			if (EventOnDragEnd != null && Actor != null)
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
