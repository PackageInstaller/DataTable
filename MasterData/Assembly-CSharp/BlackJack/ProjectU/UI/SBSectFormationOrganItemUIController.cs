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

	public void SetParentScrollRect(LoopScrollRect p1)
	{
		m_parentScrollRect = p1;
	}

	public void UpdateView(int p1, int p2, int p3)
	{
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(p1);
		UpdateView(configDataSelfBuildSectOrganInfo, p2, p3);
	}

	public void UpdateView(ConfigDataSelfBuildSectOrganInfo p1, int p2, int p3)
	{
		OrganInfo = p1;
		UsedCount = p2;
		TotalCount = p3;
		int organLevel = SBSectMechanismUIUtil.GetOrganLevel(p1.ID);
		m_costText.text = p1.Cost.ToString();
		m_levelText.text = organLevel.ToString();
		m_countText.text = (TotalCount - UsedCount).ToString();
		m_stateCtrl.SetToUIStateExtra((!IsCanSelect) ? "Gray" : "Normal");
		LevelInfo = SBSectMechanismUIUtil.GetOrganLevelConfig(p1.ID, organLevel);
		if (LevelInfo != null)
		{
			m_iconImage.SetSpriteSafely(AssetUtility.GetSprite(LevelInfo.Icon));
		}
	}

	public void SetStateOnDrag(bool p1)
	{
		m_countText.text = (TotalCount - UsedCount - (p1 ? 1 : 0)).ToString();
		m_stateCtrl.SetToUIStateExtra(p1 ? "Gray" : "Normal");
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		if (EventOnDragBegin != null && IsCanSelect && (m_parentScrollRect == null || Vector2.Angle(Vector2.up, p1.position - p1.pressPosition) < 60f))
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
				EventOnDragEnd(this, p1.position);
			}
		}
		else if (m_parentScrollRect != null)
		{
			m_parentScrollRect.OnEndDrag(p1);
		}
	}
}
