using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulSuPutQuickUIController : UIControllerBase
{
	private ConfigDataItemInfo m_confItem;

	private List<int> m_propIds = new List<int>();

	public List<int> m_chooseIds = new List<int>();

	private CommonItemIconUIController m_itemCtrl;

	private GameObjectPool<SoulSuPutQuickItemUIController> m_pool = new GameObjectPool<SoulSuPutQuickItemUIController>();

	public bool m_isLock;

	private int m_soulTemplateId;

	private bool m_isSlim;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGBlackImage;

	[AutoBind("./Detail/SoulIconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulIconDummy;

	[AutoBind("./Detail/HintText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hintObj;

	[AutoBind("./Detail/EasyText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_easyObj;

	[AutoBind("./Detail/Prop/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public UIGraphicGrayComponent m_confirmButtonGray;

	[AutoBind("./Detail/SoulNum/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/ListItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_listItem;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/SpecialListItem/Toggle", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_toggle;

	public ConfigDataItemInfo ConfItem
	{
		get
		{
			if (m_confItem == null || m_confItem.ID != m_soulTemplateId)
			{
				m_confItem = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_soulTemplateId);
			}
			return m_confItem;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(int _1, int _1, bool _1, List<int> _1)
	{
		m_isSlim = _1;
		m_soulTemplateId = _1;
		SoulUIUtil.GetSoulAllPossiblePropIds(m_soulTemplateId, ref m_propIds);
		m_chooseIds.Clear();
		if (_1 != null)
		{
			m_chooseIds.AddRange(_1.Where((int item) => m_propIds.Contains(item)).Distinct());
		}
		m_hintObj.SetActiveSafely(_1 > 1);
		m_easyObj.SetActiveSafely(_1);
		ShowItemIcon();
		ShowProp();
		ShowLockState();
		if (m_chooseIds.Count > GetMaxLockCount())
		{
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_SoulSuHunMaxPropCount.GetString(), GetMaxLockCount()));
		}
	}

	public bool CanConfirmSelection()
	{
		if (m_chooseIds.Count >= GetMinLockCount())
		{
			return m_chooseIds.Count <= GetMaxLockCount();
		}
		return false;
	}

	public void CleanCache()
	{
		m_soulTemplateId = 0;
		m_isLock = false;
		m_chooseIds.Clear();
		m_propIds.Clear();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_soulIconDummy.transform, null);
		m_toggle.onClick.AddListener(OnLockClick);
		m_pool.Setup(m_listItem, m_content);
		m_listItem.SetActiveSafely(_1: false);
	}

	private void ShowItemIcon()
	{
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(m_soulTemplateId);
		m_itemCtrl.SetItemInfo(ItemType.ItemType_Soul, m_soulTemplateId, string.Empty, _1: false);
		int num = 0;
		bool flag = false;
		foreach (SoulItemInfo item in GameStaticVar.gamePlayer._0024McD<SoulItemInfo>())
		{
			if (item != null && item.Config != null && item.Config.SoulType == configDataSoulStoneInfo.SoulType && item.Config.SuitGroupId == configDataSoulStoneInfo.SuitGroupId && SoulMergeUICtrl.CanAddToShowListOfSuHun(item))
			{
				num++;
				if (!flag)
				{
					flag = true;
					m_itemCtrl.SetItemInfo(item, false);
				}
			}
		}
		m_numText.text = num.ToString();
	}

	private void ShowProp()
	{
		SoulUIUtil.GetSoulAllPossiblePropIds(m_soulTemplateId, ref m_propIds);
		int num = 0;
		foreach (int propId in m_propIds)
		{
			bool  = false;
			SoulSuPutQuickItemUIController soulSuPutQuickItemUIController = m_pool.Refresh(num++, out );
			soulSuPutQuickItemUIController.ShowItem((PropertiesId)propId, m_chooseIds.Contains(propId));
			if ()
			{
				soulSuPutQuickItemUIController.EventOnClick = OnClick;
			}
		}
		m_pool.DeactiveFrom(m_propIds.Count);
		m_valueText.text = $"{m_chooseIds.Count}/{GetMaxLockCount()}";
		m_confirmButton.interactable = CanConfirmSelection();
		m_confirmButtonGray.SetGrayState(!m_confirmButton.interactable);
	}

	private void ShowLockState()
	{
		CommonUIStateController component = m_toggle.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra(m_isLock ? "Select" : "Unselect");
		}
	}

	private void OnClick(PropertiesId _1)
	{
		if (m_chooseIds.Contains((int)_1))
		{
			m_chooseIds.Remove((int)_1);
		}
		else
		{
			int maxLockCount = GetMaxLockCount();
			if (m_chooseIds.Count >= maxLockCount)
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_SoulSuHunMaxPropCount.GetString(), maxLockCount));
				return;
			}
			m_chooseIds.Add((int)_1);
		}
		ShowProp();
	}

	private void OnLockClick()
	{
		m_isLock = !m_isLock;
		ShowLockState();
	}

	private int GetMaxLockCount()
	{
		ConfigDataSoulSuhunConstInfo constInfo = ConfigDataSoulSuhunConstInfo.GetConstInfo();
		if (!m_isSlim)
		{
			return constInfo.AutoPutPropertyMaxCount;
		}
		return constInfo.AutoPutPropertyMaxCountInSlimMode;
	}

	private int GetMinLockCount()
	{
		ConfigDataSoulSuhunConstInfo constInfo = ConfigDataSoulSuhunConstInfo.GetConstInfo();
		if (!m_isSlim)
		{
			return 1;
		}
		return constInfo.AutoPutPropertyMinCountInSlimMode;
	}
}
