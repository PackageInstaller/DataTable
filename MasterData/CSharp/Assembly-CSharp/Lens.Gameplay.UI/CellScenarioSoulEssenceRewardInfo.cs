using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Common;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using SoftMasking;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellScenarioSoulEssenceRewardInfo : UIModule
{
	protected const string TXT_REWARD_BTN_DESC_NO = "txt_rewardBtnDescNo";

	protected const string IMG_INDEX = "img_index";

	protected const string IMG_BTN_BG = "img_btnBg";

	protected const string LIST_REWARD = "list_reward";

	protected const string TXT_TARGET = "txt_target";

	protected const string TXT_TARGET_PROGRESS = "txt_targetProgress";

	protected const string IMG_BG = "img_bg";

	protected const string TXT_REWARD_BTN_DESC_GET = "txt_rewardBtnDescGet";

	protected const string GO_BTN_DESC_NO = "go_btnDescNo";

	protected const string GO_BTN_DESC_GET = "go_btnDescGet";

	protected const string BTN_REWARD = "btn_reward";

	protected const string STATUS_BTN_BG = "status_btnBg";

	protected const string STATUS_BTN_DECO = "status_btnDeco";

	protected const string STATUS_BG_COLOR = "status_bgColor";

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewardBtnDescNo;

	protected LImageBinderWrap<string> m_imgIndex;

	protected LImageBinderWrap<string> m_imgBtnBg;

	protected LListBinderModuleWrap<CellBasicItem> m_listReward;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTarget;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTargetProgress;

	protected LImageBinderWrap<string> m_imgBg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewardBtnDescGet;

	protected GameObjectBinderWrapBool m_goBtnDescNo;

	protected GameObjectBinderWrapBool m_goBtnDescGet;

	protected LButtonBinderWrap<UnityAction> m_btnReward;

	protected LImageBinderWrapColor m_statusBtnBg;

	protected LTextMeshProUGUIBinderWrapColor m_statusBtnDeco;

	protected LImageBinderWrapColor m_statusBgColor;

	protected const string STATUS = "status";

	protected const string SELECTBTN = "selectBtn";

	protected const string CANVAS_GROUP = "canvasGroup";

	protected const string MASK = "mask";

	protected const string STATECTRLNEW = "stateCtrlNew";

	protected LStatusCtrl m_status;

	protected LButton selectBtn;

	protected CanvasGroup m_canvasGroup;

	protected SoftMask m_mask;

	protected LUIStateController m_stateCtrl;

	private const string QIANDAI_TEXTURE_PATH = "UI/Texture/Scenario_Cul104001/";

	private const string QIANDAI_ATLAS_PATH = "Scenario_Cul104001/";

	private int _rewardId;

	private ActivityRewardState _curFirstState;

	private int _index;

	private List<RewardData> _rewardData;

	private Action<int> _onGetBtnClick;

	private int _activityId;

	public bool IsQiandai => _activityId == 60002;

	public override void BindComponent()
	{
		base.BindComponent();
		m_status = bind.GetComponent<LStatusCtrl>("status");
		selectBtn = bind.GetComponent<LButton>("selectBtn");
		m_stateCtrl = bind.GetComponent<LUIStateController>("stateCtrlNew");
		m_canvasGroup = bind.GetComponent<CanvasGroup>("canvasGroup");
		m_mask = bind.GetComponent<SoftMask>("mask");
		m_txtRewardBtnDescNo = new LTextMeshProUGUIBinderWrap<string>("txt_rewardBtnDescNo", bind);
		m_imgIndex = new LImageBinderWrap<string>("img_index", bind);
		m_imgBtnBg = new LImageBinderWrap<string>("img_btnBg", bind);
		m_listReward = new LListBinderModuleWrap<CellBasicItem>("list_reward", bind, this);
		m_txtTarget = new LTextMeshProUGUIBinderWrap<string>("txt_target", bind);
		m_txtTargetProgress = new LTextMeshProUGUIBinderWrap<string>("txt_targetProgress", bind);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_txtRewardBtnDescGet = new LTextMeshProUGUIBinderWrap<string>("txt_rewardBtnDescGet", bind);
		m_goBtnDescNo = new GameObjectBinderWrapBool("go_btnDescNo", bind);
		m_goBtnDescGet = new GameObjectBinderWrapBool("go_btnDescGet", bind);
		m_btnReward = new LButtonBinderWrap<UnityAction>("btn_reward", bind);
		m_statusBtnBg = new LImageBinderWrapColor("status_btnBg", bind);
		m_statusBgColor = new LImageBinderWrapColor("status_bgColor", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listReward.Dispose();
	}

	public override void Created()
	{
		m_listReward.SetOnAddAction(ListHandle_Reward);
		m_btnReward.Add = OnGetRewardClick;
		selectBtn.onSelected.AddListener(OnSelectGamepad);
		selectBtn.onDeselected.AddListener(OnDeselectGamepad);
	}

	public override void OnClose()
	{
		base.OnClose();
		selectBtn.onSelected.RemoveListener(OnSelectGamepad);
		selectBtn.onDeselected.RemoveListener(OnDeselectGamepad);
	}

	public void InitData(int id, int index, Action<int> onGetRewardClick, int activityid, ActivityRewardState? rewardState = null)
	{
		_rewardId = id;
		_index = index;
		_onGetBtnClick = onGetRewardClick;
		_activityId = activityid;
		if (rewardState.HasValue)
		{
			_curFirstState = rewardState.Value;
		}
		else
		{
			AzurWorld.scenarioManager.GlobalData.SoulRewards.TryGetValue(id, out _curFirstState);
		}
		string text = "";
		string value = "";
		string value2 = "";
		int index2 = 0;
		int index3 = 0;
		switch (_curFirstState)
		{
		case ActivityRewardState.ArsNone:
			text = TDWordsTable.GetValue("ui_novice_task_inprogress");
			m_goBtnDescGet.Value = false;
			m_goBtnDescNo.Value = true;
			m_txtRewardBtnDescNo.Value = text;
			value2 = (IsQiandai ? "UI/Texture/Scenario_Cul104001/tex_cul104001_popup_bg_03.png" : "UI/Texture/Scenario/tex_cul101010_popup_base03.png");
			value = (IsQiandai ? "Scenario_Cul104001/tex_cul104001_popup_dec_fower02.png" : "Scenario/tex_cul101010_popup_flower_gary.png");
			m_canvasGroup.alpha = 1f;
			index2 = 0;
			index3 = 2;
			break;
		case ActivityRewardState.ArsFinish:
			text = TDWordsTable.GetValue("puzzle_interact_2");
			m_goBtnDescGet.Value = true;
			m_goBtnDescNo.Value = false;
			m_txtRewardBtnDescGet.Value = text;
			value2 = (IsQiandai ? "UI/Texture/Scenario_Cul104001/tex_cul104001_popup_bg_02.png" : "UI/Texture/Scenario/tex_cul101010_popup_base02.png");
			value = (IsQiandai ? "Scenario_Cul104001/tex_cul104001_popup_dec_fower01.png" : "Scenario/tex_cul101010_popup_flower_blue.png");
			m_canvasGroup.alpha = 1f;
			index2 = 1;
			index3 = 1;
			break;
		case ActivityRewardState.ArsRewarded:
			text = TDWordsTable.GetValue("ui_product_common_6");
			m_goBtnDescGet.Value = false;
			m_goBtnDescNo.Value = true;
			m_txtRewardBtnDescNo.Value = text;
			value2 = (IsQiandai ? "UI/Texture/Scenario_Cul104001/tex_cul104001_popup_bg_01.png" : "UI/Texture/Scenario/tex_cul101010_popup_base01.png");
			value = (IsQiandai ? "Scenario_Cul104001/tex_cul104001_popup_dec_fower03.png" : "Scenario/tex_cul101010_popup_flower_gary.png");
			m_canvasGroup.alpha = 0.4f;
			index2 = 2;
			index3 = 0;
			break;
		}
		m_imgBg.Value = value2;
		m_imgBtnBg.Value = value;
		TDGameEventsReward data = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(id);
		if (data != null)
		{
			m_txtTarget.Value = data.description.value;
			_rewardData = DataUtil.ParseRewardConfig(data.rewardShow);
			if (_rewardData != null && _rewardData.Count > 0)
			{
				m_listReward.Count = _rewardData.Count;
			}
			var (num, num2) = AzurWorld.scenarioManager.DataHelper.GetRewardProgressByConditionId(data.finishCondition);
			m_txtTargetProgress.Value = string.Format($"{num}/{num2}");
		}
		m_status?.ChangeStatus(index2);
		m_stateCtrl?.ChangeStatus(index3);
		m_imgIndex.Value = GetIndexImg();
	}

	private void ListHandle_Reward(GameObject go, int index, bool arg2, CellBasicItem cell)
	{
		if (index >= 0 && index <= _rewardData.Count)
		{
			CellBasicItemParams cellBasicItemParams = ClassManager.Get<CellBasicItemParams>();
			cellBasicItemParams.itemId = _rewardData.get_Item(index).itemId;
			cellBasicItemParams.itemNum = _rewardData.get_Item(index).itemNum;
			cellBasicItemParams.itemType = _rewardData.get_Item(index).itemType;
			cellBasicItemParams.hasGet = _curFirstState == ActivityRewardState.ArsRewarded;
			cellBasicItemParams.bSel = _curFirstState == ActivityRewardState.ArsFinish;
			cellBasicItemParams.callback = OnRewardClick;
			cell.SetDataContent(cellBasicItemParams, index);
		}
	}

	private void OnRewardClick(CellBasicItemParams param)
	{
		int itemType = param.itemType;
		int itemId = param.itemId;
		ulong guid = param.guid;
		switch (itemType)
		{
		case 1:
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("heroIdList", BuildLuaArray(itemId));
			luaOptions.table.Set("pageType", 2);
			UIManager.Open("pageHero", luaOptions);
			break;
		}
		case 15:
			UIManager.Open("pageAccessoryInfoTipLarge", new PageAccessoryInfoTipLargeParams
			{
				guid = (int)guid,
				itemId = itemId,
				scrollToAccess = true
			});
			break;
		case 9:
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", 9, itemId);
			break;
		default:
		{
			bool t = ((parent?.parent?.parent as PageCommonRewardsTip)?.options as LuaUIOptions)?.Get<bool>("notShowAccess") ?? false;
			LuaShitManager.L_ItemTplManager.DoAction<int, int, ulong, LuaTable, bool>("showInfoTip", itemType, itemId, guid, null, t);
			break;
		}
		}
	}

	private static LuaTable BuildLuaArray(int value)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set(1, value);
		return luaTable;
	}

	private void OnGetRewardClick()
	{
		if (_curFirstState == ActivityRewardState.ArsFinish)
		{
			_onGetBtnClick?.Invoke(_rewardId);
		}
	}

	private void OnDeselectGamepad()
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.enabled = false;
		}
		if (!UIPageAreaStateMachine.instance.isPushing && navigationBinding != null)
		{
			navigationBinding.enabled = false;
		}
	}

	private void OnSelectGamepad()
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.enabled = true;
		}
		if (navigationBinding != null)
		{
			navigationBinding.enabled = true;
		}
	}

	private string GetIndexImg()
	{
		if (_index < 0 || _index > 2)
		{
			return "";
		}
		if (IsQiandai)
		{
			string arg = "";
			switch (_curFirstState)
			{
			case ActivityRewardState.ArsNone:
				arg = "0";
				break;
			default:
				return "";
			case ActivityRewardState.ArsFinish:
			case ActivityRewardState.ArsRewarded:
				break;
			}
			return $"UI/Atlas/Scenario_Cul104001/tex_cul104001_popup_text_{arg}{_index + 1}.png";
		}
		return _index switch
		{
			0 => "Scenario/tex_cul101010_popup_yi.png", 
			1 => "Scenario/tex_cul101010_popup_er.png", 
			2 => "Scenario/tex_cul101010_popup_san.png", 
			_ => "", 
		};
	}
}
