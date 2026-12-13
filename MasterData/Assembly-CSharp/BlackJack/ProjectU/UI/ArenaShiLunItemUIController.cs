using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaShiLunItemUIController : UIControllerBase
{
	public Action<int> EventOnGetReward;

	private ArenaShiLunMissionUIData m_data;

	private readonly List<CommonItemIconUIController> m_items = new List<CommonItemIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_itemState;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_detailState;

	[AutoBind("./Detail/Title", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_title;

	[AutoBind("./Detail/Info/DescText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_descText;

	[AutoBind("./Detail/Info/ExpImage/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_expProgressBar;

	[AutoBind("./Detail/Info/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_textNum;

	[AutoBind("./Detail/Info/GetRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_getRewardButton;

	[AutoBind("./Detail/Info/GetRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_getRewardState;

	[AutoBind("./Detail/Info/Completed", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_completed;

	[AutoBind("./Detail/ItemGroupDummy/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_itemDummy1;

	[AutoBind("./Detail/ItemGroupDummy/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_itemDummy2;

	[AutoBind("./Detail/ItemGroupDummy/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_itemDummy3;

	[AutoBind("./Detail/ItemGroupDummy/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_itemDummy4;

	[AutoBind("./Detail/Lock/Detail/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_lockText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_getRewardButton.onClick.AddListener(OnGetRewardButtonClick);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_items.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy1)));
		m_items.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy2)));
		m_items.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy3)));
		m_items.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy4)));
		m_items.ForEach((CommonItemIconUIController commonItemIconUIController) =>
		{
			commonItemIconUIController.RegisterDefaultItemClick();
		});
		m_items.ForEach((CommonItemIconUIController commonItemIconUIController) =>
		{
			commonItemIconUIController.SetActiveSafely(_1: false);
		});
	}

	public override void Clear()
	{
		m_getRewardButton.onClick.RemoveListener(OnGetRewardButtonClick);
		foreach (CommonItemIconUIController item in m_items)
		{
			item.Clear();
		}
		m_items.Clear();
		EventOnGetReward = null;
		m_data = null;
		base.Clear();
	}

	public void UpdateView(ArenaShiLunMissionUIData _1)
	{
		m_data = _1;
		m_title.SetTextSafely(_1.Config.Title);
		m_descText.SetTextSafely(_1.Config.Desc);
		int num = _1.Config._0024tjb(0);
		int num2 = (_1.IsReceived ? num : _1.Mission._0024THe());
		m_expProgressBar.fillAmount = ((num > 0) ? ((float)num2 * 1f / (float)num) : 0f);
		m_textNum.SetTextSafely($"<size=40><color=#F19149FF>{num2}</color></size>/{num}");
		bool flag = _1.Mission != null && _1.Mission._0024tHe();
		bool flag2 = _1.IsRewardLocked(GameStaticVar.gamePlayer._0024NTd());
		m_itemState.SetToUIStateExtra(flag2 ? "Lock" : "Normal");
		m_detailState.SetToUIStateExtra(_1.IsReceived ? "Done" : "Get");
		m_completed.SetActiveSafely(_1.IsReceived);
		m_getRewardButton.interactable = flag && !flag2;
		if (_1.IsReceived)
		{
			m_getRewardButton.SetActiveSafely(_1: false);
		}
		else
		{
			m_getRewardState.SetToUIStateExtra((flag && !flag2) ? "Normal" : "Grey");
		}
		UpdateRewards(_1.Config.DropReward);
		UpdateCountdown(GameStaticVar.gamePlayer._0024NTd());
	}

	public void UpdateCountdown(DateTime _1)
	{
		if (m_data != null)
		{
			bool flag = m_data.IsRewardLocked(_1);
			m_lockText.SetTextSafely((flag && m_data.RewardLockTime != DateTime.MinValue) ? ArenaRewardUIController.FormatCountdown(m_data.RewardLockTime - _1, _1: true) : string.Empty);
		}
	}

	private void UpdateRewards(int _1)
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out var _2);
		int i = 0;
		if (_2 != null)
		{
			for (; i < _2.Count && i < m_items.Count; i++)
			{
				m_items.get_Item(i).SetItemInfo(_2.get_Item(i), _2.get_Item(i).m_count != 0);
				m_items.get_Item(i).SetActiveSafely(_1: true);
			}
		}
		while (i < m_items.Count)
		{
			m_items.get_Item(i++).SetActiveSafely(_1: false);
		}
	}

	private void OnGetRewardButtonClick()
	{
		if (m_data != null && !m_data.IsReceived)
		{
			EventOnGetReward?.Invoke(m_data.Config.ID);
		}
	}
}
