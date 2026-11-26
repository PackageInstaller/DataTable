using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleScenarioSoulEssenceReward : UIModule
{
	protected const string TXT_SP_NAME = "txt_spName";

	protected const string BTN_SP_INFO = "btn_spInfo";

	protected const string BTN_GET_REWAD = "btn_getRewad";

	protected const string TXT_FIRST_TARGET = "txt_firstTarget";

	protected const string LIST_REWARD_INFO = "list_rewardInfo";

	protected const string BTN_CLOSE = "btn_close";

	protected const string TXT_REWARD_BTN_NAME = "txt_rewardBtnName";

	protected const string IMG_SP_P_ICON = "img_spPIcon";

	protected const string TXT_SP_P_NAME = "txt_spPName";

	protected const string LIST_STAR = "list_star";

	protected const string GO_GET_REWARD_BTN = "go_getRewardBtn";

	protected const string GO_TIP_FIRST_STATE = "go_tipFirstState";

	protected const string TXT_FIRST_STATE = "txt_FirstState";

	protected const string CG_TIP_FIRST_STATE = "cg_tipFirstState";

	protected const string TXT_RIGHT_DESC = "txt_RightDesc";

	protected LTextMeshProUGUIBinderWrap<string> m_txtSpName;

	protected LButtonBinderWrap<UnityAction> m_btnSpInfo;

	protected LButtonBinderWrap<UnityAction> m_btnGetRewad;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFirstTarget;

	protected LListBinderModuleWrap<CellScenarioSoulEssenceRewardInfo> m_listRewardInfo;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewardBtnName;

	protected LTextMeshProUGUIBinderWrap<string> m_imgSpPicon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSpPname;

	protected LListBinderModuleWrap<cellStarContainer> m_listStar;

	protected GameObjectBinderWrapBool m_goGetRewardBtn;

	protected GameObjectBinderWrapBool m_goTipFirstState;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFirstState;

	protected CanvasGroupBinderWrapFloat m_cgTipFirstState;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRightDesc;

	protected const string TXT_SP_NAME_RECT = "txt_spNameRect";

	protected const string TXT_SP_NAME_LAYOUT_ELEMENT = "txt_spNameLayoutElement";

	protected const string ANIMATIONPLAYER = "animPlayer";

	protected const string ANIMATION = "animation";

	protected RectTransform m_txtSpNameRect;

	protected LayoutElement m_txtSpNameLayoutElement;

	protected LAnimationChainPlayer m_animPlayer;

	protected Animation m_anim;

	private string _firstTargetDesc;

	private string _spName;

	private int _soulConfigId;

	private ActivityRewardState _curFirstState;

	private Dictionary<int, ActivityRewardState> _rewardData;

	private List<int> _rewardIds;

	private bool _isGettingReward;

	private int _gettingRewardId;

	private int _curActivityId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("animation");
		m_animPlayer = bind.GetComponent<LAnimationChainPlayer>("animPlayer");
		m_txtSpNameRect = bind.GetComponent<RectTransform>("txt_spNameRect");
		m_txtSpNameLayoutElement = bind.GetComponent<LayoutElement>("txt_spNameLayoutElement");
		m_txtSpName = new LTextMeshProUGUIBinderWrap<string>("txt_spName", bind);
		m_btnSpInfo = new LButtonBinderWrap<UnityAction>("btn_spInfo", bind);
		m_btnGetRewad = new LButtonBinderWrap<UnityAction>("btn_getRewad", bind);
		m_txtFirstTarget = new LTextMeshProUGUIBinderWrap<string>("txt_firstTarget", bind);
		m_listRewardInfo = new LListBinderModuleWrap<CellScenarioSoulEssenceRewardInfo>("list_rewardInfo", bind, this);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_txtRewardBtnName = new LTextMeshProUGUIBinderWrap<string>("txt_rewardBtnName", bind);
		m_imgSpPicon = new LTextMeshProUGUIBinderWrap<string>("img_spPIcon", bind);
		m_txtSpPname = new LTextMeshProUGUIBinderWrap<string>("txt_spPName", bind);
		m_listStar = new LListBinderModuleWrap<cellStarContainer>("list_star", bind, this);
		m_goGetRewardBtn = new GameObjectBinderWrapBool("go_getRewardBtn", bind);
		m_goTipFirstState = new GameObjectBinderWrapBool("go_tipFirstState", bind);
		m_txtFirstState = new LTextMeshProUGUIBinderWrap<string>("txt_FirstState", bind);
		m_cgTipFirstState = new CanvasGroupBinderWrapFloat("cg_tipFirstState", bind);
		m_txtRightDesc = new LTextMeshProUGUIBinderWrap<string>("txt_RightDesc", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listRewardInfo.Dispose();
		m_listStar.Dispose();
	}

	public override void Created()
	{
		m_listRewardInfo.SetOnAddAction(ListHandle_Targets);
		m_btnSpInfo.Add = OnBtnClick_SpInfo;
		m_btnGetRewad.Add = OnBtnClick_GetReward;
		m_btnClose.Add = OnBtnClick_Close;
		m_listStar.SetOnAddAction(ListHandle_Stars);
		m_txtRightDesc.Value = TDWordsTable.GetValue("ui_cul_soulessence_tips");
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVRewardDataChange, OnRewardDataChange);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		AnimPlay root = new AnimPlay(m_anim, m_anim.clip.name, 0f, OnInitNav);
		m_animPlayer.PlayAnimChain(root);
	}

	public override void Destroy()
	{
		base.Destroy();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVRewardDataChange, OnRewardDataChange);
	}

	public void SetId(int id)
	{
		_curActivityId = id;
		Init();
	}

	public void PlayAnim()
	{
		m_anim.Play();
	}

	private void Init()
	{
		_rewardData = new Dictionary<int, ActivityRewardState>();
		int soulRewardGroup = AzurWorld.scenarioManager.GlobalData.GetSoulRewardGroup(_curActivityId);
		foreach (KeyValuePair<int, ActivityRewardState> soulReward in AzurWorld.scenarioManager.GlobalData.SoulRewards)
		{
			TDGameEventsReward data = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(soulReward.Key);
			if (data != null && data.showType == soulRewardGroup)
			{
				_rewardData.set_Item(soulReward.Key, soulReward.Value);
			}
		}
		if (_rewardData == null || _rewardData.Count == 0)
		{
			MJLog.LogError("PageScenarioSoulEssenceReward: No reward data found");
			return;
		}
		_rewardIds = new List<int>(_rewardData.Keys);
		_rewardIds.Sort();
		int key = ((_rewardIds.Count > 0) ? _rewardIds.get_Item(0) : 0);
		ActivityRewardState curFirstState = _rewardData.get_Item(key);
		TDGameEventsReward data2 = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(key);
		if (data2 != null && string.IsNullOrEmpty(_firstTargetDesc))
		{
			_firstTargetDesc = data2.description.value;
			List<RewardData> list = DataUtil.ParseRewardConfig(data2.rewardShow);
			if (list != null && list.Count > 0)
			{
				_soulConfigId = list.get_Item(0).itemId;
			}
		}
		_curFirstState = curFirstState;
		if (_soulConfigId != 0)
		{
			TDSoulessence data3 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(_soulConfigId);
			if (data3 != null)
			{
				_spName = data3.name.value;
				TDProfession data4 = TDBaseTable<TDProfessionTable, TDProfession, int>.GetData(data3.validProfession);
				if (data4 != null)
				{
					m_txtSpPname.Value = data4.name?.value;
					if (data4.icon != null && data4.icon.Length > 2)
					{
						m_imgSpPicon.Value = data4.icon[3];
					}
				}
			}
		}
		if (_rewardData.Count < 2)
		{
			MJLog.LogError("奖励数量少于两个");
			return;
		}
		m_txtFirstTarget.Value = _firstTargetDesc ?? "";
		m_txtSpName.Value = _spName ?? "";
		RefreshView();
		m_listStar.Count = 4;
	}

	private void RefreshView()
	{
		string value = "";
		switch (_curFirstState)
		{
		case ActivityRewardState.ArsNone:
			value = TDWordsTable.GetValue("ui_novice_task_inprogress");
			m_goTipFirstState.Value = true;
			m_goGetRewardBtn.Value = false;
			m_txtFirstState.Value = value;
			break;
		case ActivityRewardState.ArsFinish:
			value = TDWordsTable.GetValue("puzzle_interact_2");
			m_goTipFirstState.Value = false;
			m_goGetRewardBtn.Value = true;
			break;
		case ActivityRewardState.ArsRewarded:
			value = TDWordsTable.GetValue("ui_novicetask_alreadyreceived");
			m_goTipFirstState.Value = true;
			m_goGetRewardBtn.Value = false;
			m_txtFirstState.Value = value;
			break;
		}
		m_txtRewardBtnName.Value = value;
		m_listRewardInfo.Count = _rewardData.Count - 1;
		for (int i = 0; i < m_listRewardInfo.Count; i++)
		{
			if (m_listRewardInfo.ModuleTable.TryGetCell(i, out var cell))
			{
				ListHandle_Targets(cell.gameObject, i, arg2: true, cell);
			}
		}
		m_cgTipFirstState.Value = ((_curFirstState == ActivityRewardState.ArsFinish) ? 0.4f : 1f);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_txtSpNameRect);
		float width = m_txtSpNameRect.rect.width;
		int num = 308;
		if (width >= (float)num)
		{
			m_txtSpNameLayoutElement.enabled = true;
			m_txtSpNameLayoutElement.preferredWidth = num;
		}
		else
		{
			m_txtSpNameLayoutElement.enabled = false;
		}
	}

	private void OnBtnClick_GetReward()
	{
		int num = ((_rewardIds.Count > 0) ? _rewardIds.get_Item(0) : 0);
		ActivityRewardState activityRewardState = _rewardData.get_Item(num);
		if (activityRewardState == ActivityRewardState.ArsFinish)
		{
			GetReward(num);
			return;
		}
		string t = "";
		switch (activityRewardState)
		{
		case ActivityRewardState.ArsNone:
			t = TDWordsTable.GetValue("ui_novice_task_inprogress");
			break;
		case ActivityRewardState.ArsRewarded:
			t = TDWordsTable.GetValue("ui_novicetask_alreadyreceived");
			break;
		}
		LuaShitManager.FlyMsgManager.DoFunc<string, string>("showNormalMsg", t);
	}

	private void OnBtnClick_Close()
	{
		UIManager.Close<PageScenarioSoulEssenceReward_New>();
	}

	private void OnRewardGetCallback(int errorCode, object data)
	{
		if (errorCode == 0 && _rewardData.ContainsKey(_gettingRewardId))
		{
			_rewardData.set_Item(_gettingRewardId, ActivityRewardState.ArsRewarded);
			if (_rewardIds.Count > 0 && _rewardIds.get_Item(0) == _gettingRewardId)
			{
				_curFirstState = ActivityRewardState.ArsRewarded;
			}
			RefreshView();
		}
		_isGettingReward = false;
		_gettingRewardId = 0;
		DataUtil.OnHandleShowRewardWithShowType(errorCode, data, 3);
	}

	private void OnRewardDataChange(EScenarioEvent id, VarList args)
	{
		Init();
	}

	private void OnBtnClick_SpInfo()
	{
		LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", 9, _soulConfigId);
	}

	private void ListHandle_Targets(GameObject go, int index, bool arg2, CellScenarioSoulEssenceRewardInfo cell)
	{
		if (index >= 0 && index < _rewardData.Count)
		{
			int num = _rewardIds.get_Item(index + 1);
			cell.InitData(num, index, GetReward, _curActivityId, _rewardData.get_Item(num));
		}
	}

	private void ListHandle_Stars(GameObject go, int index, bool arg2, cellStarContainer cell)
	{
		cell.Refresh(1, bActive: true);
	}

	private void GetReward(int id)
	{
		if (!_isGettingReward && _rewardData.TryGetValue(id, out var value) && value == ActivityRewardState.ArsFinish)
		{
			_isGettingReward = true;
			_gettingRewardId = id;
			uint[] rewards = new uint[1] { (uint)id };
			AzurWorld.scenarioManager.Requester.ActivityRewardGet(_curActivityId, rewards, OnRewardGetCallback);
		}
	}

	private void OnInitNav()
	{
		inputActionBinding.enabled = true;
		navigationBinding.enabled = true;
	}
}
