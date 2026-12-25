using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuTalismanEquipSlotUIController : UIControllerBase, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	private bool m_isDragging;

	private SixXuanXuTalismanSlotViewData m_viewData;

	private SixXuanXuTalismanItemUIController m_talismanItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_talismanItemDummy;

	[AutoBind("./Lock/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_lockDescText;

	public SixXuanXuTalismanSlotViewData ViewData => m_viewData;

	public event Action<SixXuanXuTalismanEquipSlotUIController, PointerEventData> EventOnBeginDrag;

	public event Action<SixXuanXuTalismanEquipSlotUIController, PointerEventData> EventOnDrag;

	public event Action<SixXuanXuTalismanEquipSlotUIController, PointerEventData> EventOnEndDrag;

	public override void Clear()
	{
		EventOnBeginDrag = null;
		EventOnDrag = null;
		EventOnEndDrag = null;
		base.Clear();
	}

	public void UpdateView(SixXuanXuTalismanSlotViewData p1)
	{
		m_viewData = p1;
		gameObject.SetActiveSafely(p1 != null);
		if (p1 != null)
		{
			ConfigDataSixXuanXuTalismanInfo talismanConfig = p1.TalismanConfig;
			bool flag = talismanConfig != null;
			string p2;
			if (p1.IsUnlocked)
			{
				p2 = (flag ? "Normal" : "Unuse");
			}
			else
			{
				p2 = "Lock";
			}
			if (m_stateCtrl != null)
			{
				m_stateCtrl.SetToUIStateExtra(p2);
			}
			UpdateTalismanItem(flag ? talismanConfig.ID : 0);
			m_lockDescText.SetTextSafely(p1.LockDesc);
		}
	}

	public void SetDarkMaskVisible(bool p1)
	{
		if (m_talismanItemCtrl != null)
		{
			m_talismanItemCtrl.SetDarkMaskVisible(p1);
		}
	}

	public bool ContainsScreenPoint(Vector2 p1, Camera p2)
	{
		RectTransform rectTransform = transform as RectTransform;
		if (rectTransform != null)
		{
			return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, p1, p2);
		}
		return false;
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		if (m_viewData != null && m_viewData.IsUnlocked && m_viewData.TalismanId > 0)
		{
			m_isDragging = true;
			if (EventOnBeginDrag != null)
			{
				EventOnBeginDrag(this, p1);
			}
		}
	}

	public void OnDrag(PointerEventData p1)
	{
		if (m_isDragging && EventOnDrag != null)
		{
			EventOnDrag(this, p1);
		}
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (m_isDragging)
		{
			m_isDragging = false;
			if (EventOnEndDrag != null)
			{
				EventOnEndDrag(this, p1);
			}
		}
	}

	private void UpdateTalismanItem(int p1)
	{
		if (m_talismanItemCtrl == null)
		{
			if (p1 <= 0)
			{
				return;
			}
			m_talismanItemCtrl = CreateTalismanItemCtrl();
		}
		if (m_talismanItemCtrl != null)
		{
			m_talismanItemCtrl.gameObject.SetActiveSafely(p1 > 0);
			m_talismanItemCtrl.UpdateView(p1);
		}
	}

	private SixXuanXuTalismanItemUIController CreateTalismanItemCtrl()
	{
		if (m_talismanItemDummy == null)
		{
			return null;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanJiFuItem.prefab");
		if (asset == null)
		{
			Debug.LogWarningFormat("SixXuanXu talisman item prefab is null");
			return null;
		}
		return GameObjectUtility.AddControllerToGameObject<SixXuanXuTalismanItemUIController>(GameObjectUtility.CloneGameObject(asset, m_talismanItemDummy));
	}
}
