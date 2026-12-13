using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectFormationOrganItemUIController : ScrollItemBaseUIController, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	private bool m_isDraggingSelf;

	private LoopScrollRect m_parentScrollRect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./PointText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costText;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countText;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	public ConfigDataSelfBuildSectOrganInfo OrganInfo { get; private set; }

	public ConfigDataSelfBuildSectOrganLevelInfo LevelInfo { get; private set; }

	public int UsedCount { get; private set; }

	public int TotalCount { get; private set; }

	public bool IsCanSelect => UsedCount < TotalCount;

	public event Action<SBSectFormationOrganItemUIController> EventOnDragBegin;

	public event Action<SBSectFormationOrganItemUIController, Vector2> EventOnDrag;

	public event Action<SBSectFormationOrganItemUIController, Vector2> EventOnDragEnd;

	public void SetParentScrollRect(LoopScrollRect _1)
	{
		m_parentScrollRect = _1;
	}

	public void UpdateView(int _1, int _1, int _1)
	{
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1);
		UpdateView(configDataSelfBuildSectOrganInfo, _1, _1);
	}

	public void UpdateView(ConfigDataSelfBuildSectOrganInfo _1, int _1, int _1)
	{
		OrganInfo = _1;
		UsedCount = _1;
		TotalCount = _1;
		int organLevel = SBSectMechanismUIUtil.GetOrganLevel(_1.ID);
		m_costText.text = _1.Cost.ToString();
		m_levelText.text = organLevel.ToString();
		m_countText.text = (TotalCount - UsedCount).ToString();
		m_stateCtrl.SetToUIStateExtra((!IsCanSelect) ? "Gray" : "Normal");
		LevelInfo = SBSectMechanismUIUtil.GetOrganLevelConfig(_1.ID, organLevel);
		if (LevelInfo != null)
		{
			m_iconImage.SetSpriteSafely(AssetUtility.GetSprite(LevelInfo.Icon));
		}
	}

	public void SetStateOnDrag(bool _1)
	{
		m_countText.text = (TotalCount - UsedCount - (_1 ? 1 : 0)).ToString();
		m_stateCtrl.SetToUIStateExtra(_1 ? "Gray" : "Normal");
	}

	public void OnBeginDrag(PointerEventData _1)
	{
		if (EventOnDragBegin != null && IsCanSelect && (m_parentScrollRect == null || Vector2.Angle(Vector2.up, _1.position - _1.pressPosition) < 60f))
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
				EventOnDragEnd(this, _1.position);
			}
		}
		else if (m_parentScrollRect != null)
		{
			m_parentScrollRect.OnEndDrag(_1);
		}
	}
}
