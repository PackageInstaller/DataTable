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

	public void UpdateView(ILBProcessingDelegateMissionBase _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = _1._0024ElD();
		if (configDataDelegateMissionInfo != null)
		{
			m_mainStateCtrl2.SetToUIStateExtra("Normal");
			m_completeTime = _1._0024FlD();
			m_nameText.text = ConfigDataUtils._0024kGb(configDataDelegateMissionInfo.NameStrKey);
			List<int> list = _1._0024flD();
			RefreshDescTextProcessing(configDataDelegateMissionInfo, _1);
			RefreshActorList(configDataDelegateMissionInfo, list);
			DelegateUIUtility.RefreshItemCtrlList(m_itemCtrlList, configDataDelegateMissionInfo, list, _1: false);
			m_needTickTime = true;
			m_id = _1._0024elD();
		}
	}

	public void UpdateView(PendingDelegateMissionInfo _1, bool _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1.Id);
		if (configDataDelegateMissionInfo != null)
		{
			m_mainStateCtrl2.SetToUIStateExtra("Stash");
			int num = DelegateUIUtility.GetCompleteTimeInSecond(configDataDelegateMissionInfo) - _1.ReduceTimeSecond;
			m_leftTimeText.text = UIUtility.TimeSpanToStringHMS(TimeSpan.FromSeconds(num));
			m_nameText.text = ConfigDataUtils._0024kGb(configDataDelegateMissionInfo.NameStrKey);
			List<int> characters = _1.Characters;
			RefreshPendingDescText(configDataDelegateMissionInfo, _1);
			RefreshActorList(configDataDelegateMissionInfo, characters);
			DelegateUIUtility.RefreshItemCtrlList(m_itemCtrlList, configDataDelegateMissionInfo, characters, _1: false);
			m_needTickTime = false;
			m_id = _1.Id;
			m_upButton.SetActiveSafely(!_1);
		}
	}

	public void UpdateView(WaitCooperateDelegateMissionInfo _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1.m_id);
		if (configDataDelegateMissionInfo != null)
		{
			m_mainStateCtrl2.SetToUIStateExtra("Normal");
			m_nameText.text = ConfigDataUtils._0024kGb(configDataDelegateMissionInfo.NameStrKey);
			List<int> characters = _1.m_characters;
			RefreshDescTextProcessing(configDataDelegateMissionInfo, null);
			RefreshActorList(configDataDelegateMissionInfo, characters);
			DelegateUIUtility.RefreshItemCtrlList(m_itemCtrlList, configDataDelegateMissionInfo, characters, _1: false);
			m_needTickTime = false;
			m_id = _1.m_id;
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

	private void InitItemCtrl(GameObject _1)
	{
		CommonItemIconUIController item = UIUtility.AttachCommonItemIconCtrl(_1.transform, true, false);
		m_itemCtrlList.Add(item);
	}

	private DelegateDispatchDetailActorUIController InitActorCtrl(GameObject _1)
	{
		return GameObjectUtility.AddControllerToGameObject<DelegateDispatchDetailActorUIController>(_1);
	}

	private void RefreshActorList(ConfigDataDelegateMissionInfo _1, List<int> _1)
	{
		int num = 0;
		foreach (int item in _1)
		{
			DelegateDispatchDetailActorUIController valueSafely = m_actorCtrlList.GetValueSafely(num);
			if (valueSafely != null)
			{
				valueSafely.SetActiveSafely(_1: true);
				valueSafely.UpdateView(item, false, false);
				num++;
			}
		}
		if (_1.Type == DelegateType.DelegateType_Assist && _1.AssistCondList.GetValueSafely(0) != null)
		{
			int assistActorid = GuildUIUtil.GetAssistActorid(_1.ID);
			DelegateDispatchDetailActorUIController valueSafely2 = m_actorCtrlList.GetValueSafely(num);
			if (valueSafely2 != null)
			{
				valueSafely2.SetActiveSafely(_1: true);
				valueSafely2.UpdateView(assistActorid, assistActorid == 0, _1: true);
				num++;
			}
		}
		for (int i = num; i < _1.CharacterCountLimit; i++)
		{
			DelegateDispatchDetailActorUIController valueSafely3 = m_actorCtrlList.GetValueSafely(num);
			if (valueSafely3 != null)
			{
				valueSafely3.SetActiveSafely(_1: true);
				valueSafely3.UpdateView(0, true, false);
				num++;
			}
		}
		for (int j = Mathf.Max(num, _1.CharacterCountLimit); j < m_actorCtrlList.Count; j++)
		{
			m_actorCtrlList.get_Item(j).SetActiveSafely(_1: false);
		}
	}

	private void RefreshDescTextProcessing(ConfigDataDelegateMissionInfo _1, ILBProcessingDelegateMissionBase _1)
	{
		if (_1 == null)
		{
			m_mainStateCtrl.SetToUIStateExtra("Wait");
			m_shareBtn.SetActiveSafely(_1: true);
			m_backBtn.SetActiveSafely(_1: true);
			return;
		}
		if (_1._0024HlD())
		{
			m_mainStateCtrl.SetToUIStateExtra("Completed");
			m_shareBtn.SetActiveSafely(_1: false);
			m_backBtn.SetActiveSafely(_1: false);
			return;
		}
		if (_1.Type == DelegateType.DelegateType_Assist)
		{
			m_mainStateCtrl.SetToUIStateExtra("ZhuZhen");
			DelegateMissionGuildCooperateInfo delegateMissionGuildCooperateInfo = _1._0024jlD();
			DelegateAcceptCondInfo valueSafely = _1.AssistCondList.GetValueSafely(0);
			if (delegateMissionGuildCooperateInfo != null && valueSafely != null)
			{
				int assistActorid = GuildUIUtil.GetAssistActorid(_1.ID);
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(assistActorid);
				string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_DispatchDetailAssistInfo);
				if (configDataCharacterInfo != null)
				{
					m_assistResultText.text = string.Format(format, delegateMissionGuildCooperateInfo.CooperateAssistName, ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey));
				}
				else
				{
					m_assistResultText.text = string.Format(format, delegateMissionGuildCooperateInfo.CooperateAssistName, string.Empty);
				}
			}
			m_shareBtn.SetActiveSafely(_1: false);
			m_backBtn.SetActiveSafely(!_1._0024HlD());
			return;
		}
		m_mainStateCtrl.SetToUIStateExtra("Share");
		DelegateMissionGuildSharedInfo delegateMissionGuildSharedInfo = _1._0024IlD();
		if (delegateMissionGuildSharedInfo != null)
		{
			int count = delegateMissionGuildSharedInfo.SharedAssistUsers.Count;
			SetProcessCount(count);
			string format2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_DispatchDetailShareInfo);
			int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionDesTime);
			int num2 = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_GuildAssistMaxCount);
			m_shareResultText.text = string.Format(format2, count * num, count);
			m_shareBtn.SetActiveSafely(count < num2 && !_1._0024HlD());
		}
		else
		{
			SetProcessCount(0);
			m_shareResultText.text = string.Empty;
			m_shareBtn.SetActiveSafely(!_1._0024HlD());
		}
		m_backBtn.SetActiveSafely(!_1._0024HlD());
	}

	private void RefreshPendingDescText(ConfigDataDelegateMissionInfo _1, PendingDelegateMissionInfo _1)
	{
		if (_1 == null)
		{
			m_mainStateCtrl.SetToUIStateExtra("Wait");
			m_shareBtn.SetActiveSafely(_1: true);
			m_backBtn.SetActiveSafely(_1: true);
			return;
		}
		m_mainStateCtrl.SetToUIStateExtra("Share");
		DelegateMissionGuildSharedInfo guildSharedInfo = _1.GuildSharedInfo;
		if (guildSharedInfo != null)
		{
			int count = guildSharedInfo.SharedAssistUsers.Count;
			SetProcessCount(count);
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_DispatchDetailShareInfo);
			int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionDesTime);
			int num2 = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_GuildAssistMaxCount);
			m_shareResultText.text = string.Format(format, count * num, count);
			m_shareBtn.SetActiveSafely(count < num2);
		}
		else
		{
			SetProcessCount(0);
			m_shareResultText.text = string.Empty;
			m_shareBtn.SetActiveSafely(_1: true);
		}
		m_backBtn.SetActiveSafely(_1: true);
	}

	private void SetProcessCount(int _1)
	{
		for (int i = 0; i < m_processStateCtrlList.Count; i++)
		{
			string text = ((i < _1) ? "Complete" : "Empty");
			m_processStateCtrlList.get_Item(i).SetToUIStateExtra(text);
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
