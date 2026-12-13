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

	public void UpdateView(SixXuanXuTalismanSlotViewData _1)
	{
		m_viewData = _1;
		gameObject.SetActiveSafely(_1 != null);
		if (_1 != null)
		{
			ConfigDataSixXuanXuTalismanInfo talismanConfig = _1.TalismanConfig;
			bool flag = talismanConfig != null;
			string text;
			if (_1.IsUnlocked)
			{
				text = (flag ? "Normal" : "Unuse");
			}
			else
			{
				text = "Lock";
			}
			if (m_stateCtrl != null)
			{
				m_stateCtrl.SetToUIStateExtra(text);
			}
			UpdateTalismanItem(flag ? talismanConfig.ID : 0);
			m_lockDescText.SetTextSafely(_1.LockDesc);
		}
	}

	public void SetDarkMaskVisible(bool _1)
	{
		if (m_talismanItemCtrl != null)
		{
			m_talismanItemCtrl.SetDarkMaskVisible(_1);
		}
	}

	public bool ContainsScreenPoint(Vector2 _1, Camera _1)
	{
		RectTransform rectTransform = transform as RectTransform;
		if (rectTransform != null)
		{
			return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, _1, _1);
		}
		return false;
	}

	public void OnBeginDrag(PointerEventData _1)
	{
		if (m_viewData != null && m_viewData.IsUnlocked && m_viewData.TalismanId > 0)
		{
			m_isDragging = true;
			if (EventOnBeginDrag != null)
			{
				EventOnBeginDrag(this, _1);
			}
		}
	}

	public void OnDrag(PointerEventData _1)
	{
		if (m_isDragging && EventOnDrag != null)
		{
			EventOnDrag(this, _1);
		}
	}

	public void OnEndDrag(PointerEventData _1)
	{
		if (m_isDragging)
		{
			m_isDragging = false;
			if (EventOnEndDrag != null)
			{
				EventOnEndDrag(this, _1);
			}
		}
	}

	private void UpdateTalismanItem(int _1)
	{
		if (m_talismanItemCtrl == null)
		{
			if (_1 <= 0)
			{
				return;
			}
			m_talismanItemCtrl = CreateTalismanItemCtrl();
		}
		if (m_talismanItemCtrl != null)
		{
			m_talismanItemCtrl.gameObject.SetActiveSafely(_1 > 0);
			m_talismanItemCtrl.UpdateView(_1);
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
