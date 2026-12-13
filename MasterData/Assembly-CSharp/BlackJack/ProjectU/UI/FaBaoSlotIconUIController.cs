using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoSlotIconUIController : UIControllerBase
{
	public int m_slotId;

	public FaBaoActor m_faBaoActor;

	public ConfigDataFaBaoSoulSlotInfo m_slotConf;

	protected FaBaoSoulSlotInfo m_slotInfo;

	protected FaBaoSoulType m_soulType;

	public ConfigDataFaBaoLinbaoInfo m_confLinbao;

	public FaBaoLinbaoHandBookInfo m_bookInfo;

	private ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./NumberGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_numberGroup;

	[AutoBind("./NumberGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./SubscriptImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_subscriptImage;

	[AutoBind("./NewImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_newImage;

	public bool IsUnlock
	{
		get
		{
			if (m_slotInfo != null)
			{
				return m_slotInfo.Unlock;
			}
			return false;
		}
	}

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public static FaBaoSlotIconUIController CreateItemIcon(Transform _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_faBaoSoulSlotBigIconPrefab), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<FaBaoSlotIconUIController>(gameObject);
	}

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
			m_scrollItemCtrl.Init(this);
		}
	}

	public void ShowItem(int _1, FaBaoActor _1)
	{
		CleanCache();
		m_slotId = _1;
		m_faBaoActor = _1;
		m_slotConf = ConfigDataLoader.Instance.GetConfigDataFaBaoSoulSlotInfo(_1);
		m_slotInfo = _1._0024wNC(_1, out m_soulType);
		if (m_slotInfo != null)
		{
			m_confLinbao = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(m_slotInfo.LinbaoId);
		}
		ShowInternal();
	}

	public void ShowItem(FaBaoLinbaoHandBookInfo _1, ConfigDataFaBaoLinbaoInfo _1)
	{
		CleanCache();
		m_bookInfo = _1;
		m_confLinbao = _1;
		m_numberGroup.SetActiveSafely(_1: true);
		m_panelState.SetToUIStateExtra("Normal");
		m_subscriptImage.SetActiveSafely(_1: false);
		ShowNewImage(_1: false);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ID);
		if (configDataItemInfo != null)
		{
			m_icon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		}
		int linbaoLevel = FaBaoUtility.GetLinbaoLevel(_1.ID, _1.LinbaoHandbookId);
		m_text.text = UIUtility.GetChineseNumbers(linbaoLevel);
		if (_1 != null && _1.FaBaoId != 0)
		{
			ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1.FaBaoId);
			if (!string.IsNullOrEmpty(configDataFaBaoInfo.SmallIcon))
			{
				m_subscriptImage.SetActiveSafely(_1: true);
				m_subscriptImage.sprite = AssetUtility.GetSprite(configDataFaBaoInfo.SmallIcon);
			}
		}
	}

	public void ShowItem(int _1)
	{
		ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(_1);
		ShowItem(null, configDataFaBaoLinbaoInfo);
		ShowFrame(_1: false);
	}

	public void ShowAddState()
	{
		m_numberGroup.SetActiveSafely(_1: false);
		m_subscriptImage.SetActiveSafely(_1: false);
		ShowFrame(_1: false);
		m_panelState.SetToUIStateExtra("Add");
	}

	public void ShowNorState()
	{
		m_numberGroup.SetActiveSafely(_1: false);
		m_subscriptImage.SetActiveSafely(_1: false);
		m_panelState.SetToUIStateExtra("EmptyPattern");
		ShowFrame(_1: false);
	}

	public void ShowNewImage(bool _1)
	{
		m_newImage.SetActiveSafely(_1);
	}

	public void ShowLockState()
	{
		m_numberGroup.SetActiveSafely(_1: false);
		m_subscriptImage.SetActiveSafely(_1: false);
		m_panelState.SetToUIStateExtra("EmptyWithIconAndLock");
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = _1;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	public void ShowFrame(bool _1)
	{
		m_selectImage.SetActiveSafely(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void CleanCache()
	{
		m_slotId = 0;
		m_faBaoActor = null;
		m_slotConf = null;
		m_slotInfo = null;
		m_confLinbao = null;
		m_bookInfo = null;
	}

	public void ShowIsUnLock()
	{
		if (!IsUnlock)
		{
			m_panelState.SetToUIStateExtra((m_soulType == FaBaoSoulType.FaBaoSoulType_Point) ? "EmptyWithIconAndLock" : "EmptyWithLock");
			m_numberGroup.SetActiveSafely(_1: false);
			if (!string.IsNullOrEmpty(m_slotConf.SlotIcon) && m_soulType == FaBaoSoulType.FaBaoSoulType_Point)
			{
				m_icon.sprite = AssetUtility.GetSprite(m_slotConf.SlotIcon);
			}
			bool flag = false;
			flag = GameStaticVar.gamePlayer._0024hSD(m_faBaoActor, m_slotConf.GetLinbaoSlotExtInfo().PreCondInfoList, out var _);
			m_panelState.SetToUIStateExtra(flag ? "Gray" : "EmptyWithLock");
		}
	}

	private void ShowInternal()
	{
		gameObject.SetActiveSafely(_1: true);
		m_selectImage.SetActiveSafely(_1: false);
		m_subscriptImage.SetActiveSafely(_1: false);
		if (!IsUnlock)
		{
			m_panelState.SetToUIStateExtra((m_soulType == FaBaoSoulType.FaBaoSoulType_Point) ? "EmptyWithIconAndLock" : "EmptyWithLock");
			m_numberGroup.SetActiveSafely(_1: false);
			if (!string.IsNullOrEmpty(m_slotConf.SlotIcon) && m_soulType == FaBaoSoulType.FaBaoSoulType_Point)
			{
				m_icon.sprite = AssetUtility.GetSprite(m_slotConf.SlotIcon);
			}
			return;
		}
		int linbaoId = m_slotInfo.LinbaoId;
		m_numberGroup.SetActiveSafely(linbaoId != 0);
		int linbaoLevel = FaBaoUtility.GetLinbaoLevel(linbaoId, m_slotInfo.LinbaoHandBookId);
		m_panelState.SetToUIStateExtra((linbaoId != 0) ? "Normal" : "Add");
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(linbaoId);
		if (configDataItemInfo != null)
		{
			m_icon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = m_faBaoActor._0024Dpd();
		if (configDataFaBaoInfo != null && string.IsNullOrEmpty(configDataFaBaoInfo.SmallIcon))
		{
			m_subscriptImage.SetActiveSafely(_1: true);
			m_subscriptImage.sprite = AssetUtility.GetSprite(configDataFaBaoInfo.SmallIcon);
		}
		m_text.text = UIUtility.GetChineseNumbers(linbaoLevel);
	}
}
