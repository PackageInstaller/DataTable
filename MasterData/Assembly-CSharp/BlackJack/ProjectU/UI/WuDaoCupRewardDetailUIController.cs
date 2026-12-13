using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupRewardDetailUIController : UIControllerBase
{
	private readonly List<WuDaoCupRewardRowData> m_rowDataList = new List<WuDaoCupRewardRowData>();

	private readonly List<WuDaoCupRewardRowUIController> m_rowCtrlList = new List<WuDaoCupRewardRowUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemTemplate;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemTemplate.SetActiveSafely(_1: false);
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		if (m_mainStateCtrl == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdatePanel(List<WuDaoCupRewardSlotData> _1)
	{
		BuildRowData(_1);
		EnsureRowCount(m_rowDataList.Count);
		for (int i = 0; i < m_rowCtrlList.Count; i++)
		{
			bool flag = i < m_rowDataList.Count;
			m_rowCtrlList.get_Item(i).SetActiveSafely(flag);
			if (flag)
			{
				m_rowCtrlList.get_Item(i).UpdateRow(m_rowDataList.get_Item(i));
			}
		}
	}

	private void BuildRowData(List<WuDaoCupRewardSlotData> _1)
	{
		m_rowDataList.Clear();
		if (_1 == null)
		{
			return;
		}
		WuDaoCupRewardRowData wuDaoCupRewardRowData = null;
		foreach (WuDaoCupRewardSlotData item in _1)
		{
			if (item != null && item.ProsperityConfig != null)
			{
				if (wuDaoCupRewardRowData == null || wuDaoCupRewardRowData.ProsperityConfig.ID != item.ProsperityConfig.ID)
				{
					wuDaoCupRewardRowData = new WuDaoCupRewardRowData();
					wuDaoCupRewardRowData.ProsperityConfig = item.ProsperityConfig;
					m_rowDataList.Add(wuDaoCupRewardRowData);
				}
				wuDaoCupRewardRowData.RewardSlots.Add(item);
			}
		}
	}

	private void EnsureRowCount(int _1)
	{
		if (!(m_itemTemplate == null))
		{
			while (m_rowCtrlList.Count < _1)
			{
				GameObject gameObject = Object.Instantiate(m_itemTemplate, m_itemTemplate.transform.parent, worldPositionStays: false);
				gameObject.SetActiveSafely(_1: true);
				WuDaoCupRewardRowUIController item = GameObjectUtility.AddControllerToGameObject<WuDaoCupRewardRowUIController>(gameObject);
				m_rowCtrlList.Add(item);
			}
		}
	}
}
