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

	public void UpdateView(int _1, int _1, bool _1 = false, bool _1 = false)
	{
		m_entryId = _1;
		m_talismanId = _1;
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ((_1 > 0) ? ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(_1) : null);
		if (configDataSixXuanXuTalismanInfo == null)
		{
			ClearEquipState();
			return;
		}
		gameObject.SetActiveSafely(_1: true);
		UpdateTalismanItem(configDataSixXuanXuTalismanInfo);
		m_isUnlocked = SixXuanXuUtil.IsTalismanUnlocked(m_entryId, m_talismanId);
		m_canDrag = m_isUnlocked && !_1;
		m_unlockDescText.SetTextSafely((!m_isUnlocked) ? configDataSixXuanXuTalismanInfo.UnlockDesc : string.Empty);
		m_equipMark.SetActiveSafely(_1);
		if (m_stateCtrl != null)
		{
			CommonUIStateController stateCtrl = m_stateCtrl;
			string text;
			if (m_isUnlocked)
			{
				text = (_1 ? "Unuse" : "Normal");
			}
			else
			{
				text = "Lock";
			}
			stateCtrl.SetToUIStateExtra(text);
		}
	}

	public void SetDarkMaskVisible(bool _1)
	{
		if (m_itemCtrl != null)
		{
			m_itemCtrl.SetDarkMaskVisible(_1);
		}
	}

	public void OnBeginDrag(PointerEventData _1)
	{
		if (m_canDrag)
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

	private void ClearEquipState()
	{
		m_isUnlocked = false;
		m_canDrag = false;
		gameObject.SetActiveSafely(_1: false);
		if (m_itemCtrl != null)
		{
			m_itemCtrl.gameObject.SetActiveSafely(_1: false);
			m_itemCtrl.SetDarkMaskVisible(_1: false);
		}
		m_unlockDescText.SetTextSafely(string.Empty);
		m_equipMark.SetActiveSafely(_1: false);
	}

	private void UpdateTalismanItem(ConfigDataSixXuanXuTalismanInfo _1)
	{
		if (m_itemCtrl == null)
		{
			m_itemCtrl = CreateTalismanItemCtrl();
		}
		if (!(m_itemCtrl == null))
		{
			m_itemCtrl.gameObject.SetActiveSafely(_1 != null);
			m_itemCtrl.UpdateView(_1);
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
