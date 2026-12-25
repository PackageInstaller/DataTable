using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuTalismanEquipItemUIController : ScrollItemBaseUIController, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	private int m_entryId;

	private int m_talismanId;

	private bool m_isUnlocked;

	private bool m_canDrag;

	private bool m_isDragging;

	private SixXuanXuTalismanItemUIController m_itemCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_talismanItemDummy;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Lock/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_unlockDescText;

	[AutoBind("./EquipTag", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_equipMark;

	public int TalismanId => m_talismanId;

	public bool IsUnlocked => m_isUnlocked;

	public event Action<SixXuanXuTalismanEquipItemUIController, PointerEventData> EventOnBeginDrag;

	public event Action<SixXuanXuTalismanEquipItemUIController, PointerEventData> EventOnDrag;

	public event Action<SixXuanXuTalismanEquipItemUIController, PointerEventData> EventOnEndDrag;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CreateTalismanItemCtrl();
	}

	public override void Clear()
	{
		EventOnBeginDrag = null;
		EventOnDrag = null;
		EventOnEndDrag = null;
		base.Clear();
	}

	public void UpdateView(int p1, int p2, bool p3 = false, bool p4 = false)
	{
		m_entryId = p1;
		m_talismanId = p2;
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ((p2 > 0) ? ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(p2) : null);
		if (configDataSixXuanXuTalismanInfo == null)
		{
			ClearEquipState();
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		UpdateTalismanItem(configDataSixXuanXuTalismanInfo);
		m_isUnlocked = SixXuanXuUtil.IsTalismanUnlocked(m_entryId, m_talismanId);
		m_canDrag = m_isUnlocked && !p4;
		m_unlockDescText.SetTextSafely((!m_isUnlocked) ? configDataSixXuanXuTalismanInfo.UnlockDesc : string.Empty);
		m_equipMark.SetActiveSafely(p3);
		if (m_stateCtrl != null)
		{
			CommonUIStateController stateCtrl = m_stateCtrl;
			string p5;
			if (m_isUnlocked)
			{
				p5 = (p4 ? "Unuse" : "Normal");
			}
			else
			{
				p5 = "Lock";
			}
			stateCtrl.SetToUIStateExtra(p5);
		}
	}

	public void SetDarkMaskVisible(bool p1)
	{
		if (m_itemCtrl != null)
		{
			m_itemCtrl.SetDarkMaskVisible(p1);
		}
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		if (m_canDrag)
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

	private void ClearEquipState()
	{
		m_isUnlocked = false;
		m_canDrag = false;
		gameObject.SetActiveSafely(p2: false);
		if (m_itemCtrl != null)
		{
			m_itemCtrl.gameObject.SetActiveSafely(p2: false);
			m_itemCtrl.SetDarkMaskVisible(p1: false);
		}
		m_unlockDescText.SetTextSafely(string.Empty);
		m_equipMark.SetActiveSafely(p2: false);
	}

	private void UpdateTalismanItem(ConfigDataSixXuanXuTalismanInfo p1)
	{
		if (m_itemCtrl == null)
		{
			m_itemCtrl = CreateTalismanItemCtrl();
		}
		if (!(m_itemCtrl == null))
		{
			m_itemCtrl.gameObject.SetActiveSafely(p1 != null);
			m_itemCtrl.UpdateView(p1);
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
			Debug.LogWarningFormat("SixXuanXu talisman equip item prefab is null, path:{0}.", "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanJiFuItem.prefab");
			return null;
		}
		return GameObjectUtility.AddControllerToGameObject<SixXuanXuTalismanItemUIController>(GameObjectUtility.CloneGameObject(asset, m_talismanItemDummy));
	}
}
