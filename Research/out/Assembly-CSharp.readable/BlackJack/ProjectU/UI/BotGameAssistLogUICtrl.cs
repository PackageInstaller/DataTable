using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistLogUICtrl : UIControllerBase
{
	private const string ItemPoolName = "LogItem";

	private List<BotGameAidLogInfo> m_data;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeButton;

	[AutoBind("./Detail/Panel", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_panelState;

	[AutoBind("./Detail/Panel/TipGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_tipBtn;

	[AutoBind("./Detail/Panel/TipGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_tipState;

	[AutoBind("./Detail/Panel/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private EasyObjectPool m_easyObjectPool;

	[AutoBind("./Detail/Panel/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private LoopScrollRect m_scrollRect;

	[AutoBind("./Prefab/Item", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_itemPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_tipBtn.onClick.AddListener(OnTipClick);
		m_itemPrefab.GetOrAddComponent<ScrollItemBaseUIController>();
		m_easyObjectPool.GetPoolInfoByName("LogItem").prefab = m_itemPrefab;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		m_data = GameStaticVar.gamePlayer._0024cLD();
		m_scrollRect.totalCount = m_data.Count;
		m_scrollRect.RefillCells();
		m_panelState.SetToUIStateExtra(m_data.IsNullOrEmpty() ? "None" : "Normal");
		UpdateTipState();
	}

	private void OnTipClick()
	{
		LocalUserConfigData data = LocalUserConfig.Instance.Data;
		data.BotGameAssistLogRecord.isNotShowTip = !data.BotGameAssistLogRecord.isNotShowTip;
		LocalUserConfig.Instance.Save();
		UpdateTipState();
	}

	private void UpdateTipState()
	{
		LocalUserConfigData data = LocalUserConfig.Instance.Data;
		m_tipState.SetToUIStateExtra(data.BotGameAssistLogRecord.isNotShowTip ? "Select" : "Unselect");
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("LogItem" != p1))
		{
			BotGameAssistLogItemUICtrl botGameAssistLogItemUICtrl = p2.AddPrefabController<BotGameAssistLogItemUICtrl>();
			botGameAssistLogItemUICtrl.Init();
			botGameAssistLogItemUICtrl.RegisterItemNeedFillEvent(OnItemFill);
		}
	}

	private void OnItemFill(UIControllerBase p1)
	{
		BotGameAssistLogItemUICtrl botGameAssistLogItemUICtrl = p1 as BotGameAssistLogItemUICtrl;
		if (!(botGameAssistLogItemUICtrl == null))
		{
			BotGameAidLogInfo valueSafely = m_data.GetValueSafely(botGameAssistLogItemUICtrl.GetItemIndex());
			if (valueSafely != null)
			{
				botGameAssistLogItemUICtrl.UpdateInfo(valueSafely);
			}
		}
	}
}
