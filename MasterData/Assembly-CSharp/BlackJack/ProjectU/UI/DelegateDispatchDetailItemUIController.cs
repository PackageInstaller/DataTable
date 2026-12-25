using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateDispatchDetailItemUIController : UIControllerBase
{
	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./SwitchState2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl2;

	[AutoBind("./NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./ExpectToWait/Text2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_leftTimeText;

	[AutoBind("./HeroGroup/HeroItemLeader", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroItemLeader;

	[AutoBind("./HeroGroup/HeroItem1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroItem1;

	[AutoBind("./HeroGroup/HeroItem2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroItem2;

	[AutoBind("./HeroGroup/HeroItem3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroItem3;

	[AutoBind("./HeroGroup/HeroItem4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroItem4;

	[AutoBind("./RewardGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy1;

	[AutoBind("./RewardGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy2;

	[AutoBind("./RewardGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy3;

	[AutoBind("./Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_shareResultText;

	[AutoBind("./Text2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_assistResultText;

	[AutoBind("./Ach/ProgressItem1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_progressItem1;

	[AutoBind("./Ach/ProgressItem2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_progressItem2;

	[AutoBind("./Ach/ProgressItem3", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_progressItem3;

	[AutoBind("./Ach/ProgressItem4", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_progressItem4;

	[AutoBind("./ZhaoHuiButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backBtn;

	[AutoBind("./ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_shareBtn;

	[AutoBind("./UpButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_upButton;

	public Action<int> actionOnBackBtnClicked;

	public Action<int> actionOnShareBtnClicked;

	public Action<int> actionOnMoveUpBtnClicked;

	private List<DelegateDispatchDetailActorUIController> m_actorCtrlList = new List<DelegateDispatchDetailActorUIController>();

	private List<CommonItemIconUIController> m_itemCtrlList = new List<CommonItemIconUIController>();

	private List<CommonUIStateController> m_processStateCtrlList = new List<CommonUIStateController>();

	private bool m_needTickTime;

	private DateTime m_completeTime;

	private int m_curSec;

	private int m_id;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backBtn.onClick.AddListener(OnBackBtnClicked);
		m_shareBtn.onClick.AddListener(OnShareBtnClicked);
		m_upButton.onClick.AddListener(OnMoveUpBtnClicked);
		InitItemCtrl(m_itemDummy1);
		InitItemCtrl(m_itemDummy2);
		InitItemCtrl(m_itemDummy3);
		m_actorCtrlList.Add(InitActorCtrl(m_heroItemLeader));
		m_actorCtrlList.Add(InitActorCtrl(m_heroItem1));
		m_actorCtrlList.Add(InitActorCtrl(m_heroItem2));
		m_actorCtrlList.Add(InitActorCtrl(m_heroItem3));
		m_actorCtrlList.Add(InitActorCtrl(m_heroItem4));
		m_processStateCtrlList.Add(m_progressItem1);
		m_processStateCtrlList.Add(m_progressItem2);
		m_processStateCtrlList.Add(m_progressItem3);
		m_processStateCtrlList.Add(m_progressItem4);
	}

	public void UpdateView(ILBProcessingDelegateMissionBase p1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = p1._0024WrD();
		if (configDataDelegateMissionInfo != null)
		{
			m_mainStateCtrl2.SetToUIStateExtra("Normal");
			m_completeTime = p1._0024XrD();
			m_nameText.text = ConfigDataUtils._0024Shb(configDataDelegateMissionInfo.NameStrKey);
			List<int> list = p1._0024xrD();
			RefreshDescTextProcessing(configDataDelegateMissionInfo, p1);
			RefreshActorList(configDataDelegateMissionInfo, list);
			DelegateUIUtility.RefreshItemCtrlList(m_itemCtrlList, configDataDelegateMissionInfo, list, p4: false);
			m_needTickTime = true;
			m_id = p1._0024wrD();
		}
	}

	public void UpdateView(PendingDelegateMissionInfo p1, bool p2)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1.Id);
		if (configDataDelegateMissionInfo != null)
		{
			m_mainStateCtrl2.SetToUIStateExtra("Stash");
			int num = DelegateUIUtility.GetCompleteTimeInSecond(configDataDelegateMissionInfo) - p1.ReduceTimeSecond;
			m_leftTimeText.text = UIUtility.TimeSpanToStringHMS(TimeSpan.FromSeconds(num));
			m_nameText.text = ConfigDataUtils._0024Shb(configDataDelegateMissionInfo.NameStrKey);
			List<int> characters = p1.Characters;
			RefreshPendingDescText(configDataDelegateMissionInfo, p1);
			RefreshActorList(configDataDelegateMissionInfo, characters);
			DelegateUIUtility.RefreshItemCtrlList(m_itemCtrlList, configDataDelegateMissionInfo, characters, p4: false);
			m_needTickTime = false;
			m_id = p1.Id;
			m_upButton.SetActiveSafely(!p2);
		}
	}

	public void UpdateView(WaitCooperateDelegateMissionInfo p1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1.m_id);
		if (configDataDelegateMissionInfo != null)
		{
			m_mainStateCtrl2.SetToUIStateExtra("Normal");
			m_nameText.text = ConfigDataUtils._0024Shb(configDataDelegateMissionInfo.NameStrKey);
			List<int> characters = p1.m_characters;
			RefreshDescTextProcessing(configDataDelegateMissionInfo, null);
			RefreshActorList(configDataDelegateMissionInfo, characters);
			DelegateUIUtility.RefreshItemCtrlList(m_itemCtrlList, configDataDelegateMissionInfo, characters, p4: false);
			m_needTickTime = false;
			m_id = p1.m_id;
		}
	}

	private void OnBackBtnClicked()
	{
		if (actionOnBackBtnClicked != null)
		{
			actionOnBackBtnClicked(m_id);
		}
	}

	private void OnShareBtnClicked()
	{
		if (actionOnShareBtnClicked != null)
		{
			actionOnShareBtnClicked(m_id);
		}
	}

	private void OnMoveUpBtnClicked()
	{
		if (actionOnMoveUpBtnClicked != null)
		{
			actionOnMoveUpBtnClicked(m_id);
		}
	}

	private void InitItemCtrl(GameObject p1)
	{
		CommonItemIconUIController item = UIUtility.AttachCommonItemIconCtrl(p1.transform, p2: true, p3: false);
		m_itemCtrlList.Add(item);
	}

	private DelegateDispatchDetailActorUIController InitActorCtrl(GameObject p1)
	{
		return GameObjectUtility.AddControllerToGameObject<DelegateDispatchDetailActorUIController>(p1);
	}

	private void RefreshActorList(ConfigDataDelegateMissionInfo p1, List<int> p2)
	{
		int num = 0;
		foreach (int item in p2)
		{
			DelegateDispatchDetailActorUIController valueSafely = m_actorCtrlList.GetValueSafely(num);
			if (valueSafely != null)
			{
				valueSafely.SetActiveSafely(p2: true);
				valueSafely.UpdateView(item, p2: false, p3: false);
				num++;
			}
		}
		if (p1.Type == DelegateType.DelegateType_Assist && p1.AssistCondList.GetValueSafely(0) != null)
		{
			int assistActorid = GuildUIUtil.GetAssistActorid(p1.ID);
			DelegateDispatchDetailActorUIController valueSafely2 = m_actorCtrlList.GetValueSafely(num);
			if (valueSafely2 != null)
			{
				valueSafely2.SetActiveSafely(p2: true);
				valueSafely2.UpdateView(assistActorid, assistActorid == 0, p3: true);
				num++;
			}
		}
		for (int i = num; i < p1.CharacterCountLimit; i++)
		{
			DelegateDispatchDetailActorUIController valueSafely3 = m_actorCtrlList.GetValueSafely(num);
			if (valueSafely3 != null)
			{
				valueSafely3.SetActiveSafely(p2: true);
				valueSafely3.UpdateView(0, p2: true, p3: false);
				num++;
			}
		}
		for (int j = Mathf.Max(num, p1.CharacterCountLimit); j < m_actorCtrlList.Count; j++)
		{
			m_actorCtrlList.get_Item(j).SetActiveSafely(p2: false);
		}
	}

	private void RefreshDescTextProcessing(ConfigDataDelegateMissionInfo p1, ILBProcessingDelegateMissionBase p2)
	{
		if (p2 == null)
		{
			m_mainStateCtrl.SetToUIStateExtra("Wait");
			m_shareBtn.SetActiveSafely(p2: true);
			m_backBtn.SetActiveSafely(p2: true);
			return;
		}
		if (p2._0024ZrD())
		{
			m_mainStateCtrl.SetToUIStateExtra("Completed");
			m_shareBtn.SetActiveSafely(p2: false);
			m_backBtn.SetActiveSafely(p2: false);
			return;
		}
		if (p1.Type == DelegateType.DelegateType_Assist)
		{
			m_mainStateCtrl.SetToUIStateExtra("ZhuZhen");
			DelegateMissionGuildCooperateInfo delegateMissionGuildCooperateInfo = p2._0024bRD();
			DelegateAcceptCondInfo valueSafely = p1.AssistCondList.GetValueSafely(0);
			if (delegateMissionGuildCooperateInfo != null && valueSafely != null)
			{
				int assistActorid = GuildUIUtil.GetAssistActorid(p1.ID);
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(assistActorid);
				string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_DispatchDetailAssistInfo);
				if (configDataCharacterInfo != null)
				{
					m_assistResultText.text = string.Format(format, delegateMissionGuildCooperateInfo.CooperateAssistName, ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey));
				}
				else
				{
					m_assistResultText.text = string.Format(format, delegateMissionGuildCooperateInfo.CooperateAssistName, string.Empty);
				}
			}
			m_shareBtn.SetActiveSafely(p2: false);
			m_backBtn.SetActiveSafely(!p2._0024ZrD());
			return;
		}
		m_mainStateCtrl.SetToUIStateExtra("Share");
		DelegateMissionGuildSharedInfo delegateMissionGuildSharedInfo = p2._0024ARD();
		if (delegateMissionGuildSharedInfo != null)
		{
			int count = delegateMissionGuildSharedInfo.SharedAssistUsers.Count;
			SetProcessCount(count);
			string format2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_DispatchDetailShareInfo);
			int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionDesTime);
			int num2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_GuildAssistMaxCount);
			m_shareResultText.text = string.Format(format2, count * num, count);
			m_shareBtn.SetActiveSafely(count < num2 && !p2._0024ZrD());
		}
		else
		{
			SetProcessCount(0);
			m_shareResultText.text = string.Empty;
			m_shareBtn.SetActiveSafely(!p2._0024ZrD());
		}
		m_backBtn.SetActiveSafely(!p2._0024ZrD());
	}

	private void RefreshPendingDescText(ConfigDataDelegateMissionInfo p1, PendingDelegateMissionInfo p2)
	{
		if (p2 == null)
		{
			m_mainStateCtrl.SetToUIStateExtra("Wait");
			m_shareBtn.SetActiveSafely(p2: true);
			m_backBtn.SetActiveSafely(p2: true);
			return;
		}
		m_mainStateCtrl.SetToUIStateExtra("Share");
		DelegateMissionGuildSharedInfo guildSharedInfo = p2.GuildSharedInfo;
		if (guildSharedInfo != null)
		{
			int count = guildSharedInfo.SharedAssistUsers.Count;
			SetProcessCount(count);
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_DispatchDetailShareInfo);
			int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionDesTime);
			int num2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_GuildAssistMaxCount);
			m_shareResultText.text = string.Format(format, count * num, count);
			m_shareBtn.SetActiveSafely(count < num2);
		}
		else
		{
			SetProcessCount(0);
			m_shareResultText.text = string.Empty;
			m_shareBtn.SetActiveSafely(p2: true);
		}
		m_backBtn.SetActiveSafely(p2: true);
	}

	private void SetProcessCount(int p1)
	{
		for (int i = 0; i < m_processStateCtrlList.Count; i++)
		{
			string p2 = ((i < p1) ? "Complete" : "Empty");
			m_processStateCtrlList.get_Item(i).SetToUIStateExtra(p2);
		}
	}

	private void Update()
	{
		if (m_needTickTime)
		{
			DelegateUIUtility.RefreshMissionLeftTimeText(m_leftTimeText, m_completeTime, ref m_curSec);
		}
	}
}
