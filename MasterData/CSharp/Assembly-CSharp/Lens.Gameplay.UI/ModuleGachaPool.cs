using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleGachaPool : UIModule, IUpdateSystem
{
	protected const string TXT_POOL_NAME = "txt_poolName";

	protected const string TXT_END_TIME = "txt_endTime";

	protected const string GO_END_TIME = "go_endTime";

	protected const string BTN_GACHA = "btn_gacha";

	protected const string BTN_GACHA10 = "btn_gacha10";

	protected const string TXT_GUARANTEE = "txt_guarantee";

	protected const string LIST_UP = "list_up";

	protected const string BTN_ACTIVITY = "btn_activity";

	protected const string LIST_STEP = "list_step";

	protected const string GO_UP_SSR = "go_upSSR";

	protected const string BTN_DETAIL = "btn_detail";

	protected const string LIST_STAR = "list_star";

	protected const string TXT_NAME = "txt_name";

	protected const string GO_HERO_POOL = "go_heroPool";

	protected const string BTN_GACHA_DETAIL = "btn_gachaDetail";

	protected const string SC_STEPS = "sc_steps";

	protected const string TXT_PRO = "txt_pro";

	protected const string SC_STEP_POS = "sc_stepPos";

	protected const string GO_GACHA = "go_gacha";

	protected const string TXT_SELF_CHOOSE = "txt_selfChoose";

	protected const string GO_GACHA10 = "go_gacha10";

	protected const string GO_SELF_CHOOSE = "go_selfChoose";

	protected const string BTN_SELF_CHOOSE = "btn_selfChoose";

	protected const string IMG_GACHA_ICON = "img_gachaIcon";

	protected const string IMG_GACHA10_ICON = "img_gacha10Icon";

	protected const string TXT_GACHA_NUM = "txt_gachaNum";

	protected const string TXT_GACHA10_NUM = "txt_gacha10Num";

	protected const string GO_GACHA10DISCOUNT = "go_gacha10discount";

	protected const string TXT_GACHA10DISCOUNT = "txt_gacha10discount";

	protected const string TXT_UP_NUM = "txt_upNum";

	protected const string POOL_NAME_COL = "poolName_col";

	protected const string MODULE_HERO_PROFESSION = "moduleHeroProfession";

	protected const string TXT_GACHA_TITLE = "txt_gacha_title";

	protected const string TXT_TITLE = "txt_Title";

	protected const string TXT_TIPS = "txt_Tips";

	protected const string GO_TIPS = "go_tips";

	protected const string GO_EMPTY = "go_Empty";

	protected const string GO_SELF_CHOOSE_RWD = "go_selfChooseRwd";

	protected const string TXT_SELF_CHOOSE_RWD = "txt_selfChooseRwd";

	protected const string TXT_ROLE_NUM = "txt_RoleNum";

	protected const string IMG_SOUL_ICON = "img_soulIcon";

	protected const string GO_GROUP_BOTTOM_BTN = "go_groupBottomBtn";

	protected LTextMeshProUGUIBinderWrap<string> m_txtPoolName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEndTime;

	protected GameObjectBinderWrapBool m_goEndTime;

	protected LButtonBinderWrap<UnityAction> m_btnGacha;

	protected LButtonBinderWrap<UnityAction> m_btnGacha10;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGuarantee;

	protected LListBinderModuleWrap<CellGachaUpItem> m_listUp;

	protected LButtonBinderWrap<UnityAction> m_btnActivity;

	protected LListBinderModuleWrap<CellGachaStepItem> m_listStep;

	protected GameObjectBinderWrapBool m_goUpSsr;

	protected LButtonBinderWrap<UnityAction> m_btnDetail;

	protected LListBinderModuleWrap<CellIconUnitStar> m_listStar;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_goHeroPool;

	protected LButtonBinderWrap<UnityAction> m_btnGachaDetail;

	protected LScrollViewBinderWrap<UnityAction<Vector2>> m_scSteps;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPro;

	protected LScrollViewBinderWrapFloat m_scStepPos;

	protected GameObjectBinderWrapBool m_goGacha;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelfChoose;

	protected GameObjectBinderWrapBool m_goGacha10;

	protected GameObjectBinderWrapBool m_goSelfChoose;

	protected LButtonBinderWrap<UnityAction> m_btnSelfChoose;

	protected LImageBinderWrap<string> m_imgGachaIcon;

	protected LImageBinderWrap<string> m_imgGacha10Icon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGachaNum;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGacha10Num;

	protected GameObjectBinderWrapBool m_goGacha10discount;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGacha10discount;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUpNum;

	protected LUIGradientBinderWrap<Color[]> m_poolNameCol;

	protected UIBindingBinderWrap<ModuleHeroProfession> m_moduleHeroProfession;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGachaTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTips;

	protected GameObjectBinderWrapBool m_goTips;

	protected GameObjectBinderWrapBool m_goEmpty;

	protected GameObjectBinderWrapBool m_goSelfChooseRwd;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelfChooseRwd;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRoleNum;

	protected LImageBinderWrap<string> m_imgSoulIcon;

	protected GameObjectBinderWrapBool m_goGroupBottomBtn;

	protected const string RECT_UP_HERO = "rect_upHero";

	protected const string RECT_UP_SOUL_ESSENCE = "rect_upSoulEssence";

	protected const string RECT_UP_SSR = "rect_upSSR";

	protected RectTransform m_rectUpHero;

	protected RectTransform m_rectUpSoulEssence;

	protected RectTransform m_rectUpSsr;

	private GachaPoolItem data;

	private double endTimeStamp;

	private bool alwaysShow;

	private List<TDGachaStep> tdSteps = new List<TDGachaStep>();

	private List<TDGachaUpReward> tDGachaUpRewards = new List<TDGachaUpReward>();

	private List<List<int>> listUpSr = new List<List<int>>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectUpHero = bind.GetComponent<RectTransform>("rect_upHero");
		m_rectUpSoulEssence = bind.GetComponent<RectTransform>("rect_upSoulEssence");
		m_rectUpSsr = bind.GetComponent<RectTransform>("rect_upSSR");
		m_txtPoolName = new LTextMeshProUGUIBinderWrap<string>("txt_poolName", bind);
		m_txtEndTime = new LTextMeshProUGUIBinderWrap<string>("txt_endTime", bind);
		m_goEndTime = new GameObjectBinderWrapBool("go_endTime", bind);
		m_btnGacha = new LButtonBinderWrap<UnityAction>("btn_gacha", bind);
		m_btnGacha10 = new LButtonBinderWrap<UnityAction>("btn_gacha10", bind);
		m_txtGuarantee = new LTextMeshProUGUIBinderWrap<string>("txt_guarantee", bind);
		m_listUp = new LListBinderModuleWrap<CellGachaUpItem>("list_up", bind, this);
		m_btnActivity = new LButtonBinderWrap<UnityAction>("btn_activity", bind);
		m_listStep = new LListBinderModuleWrap<CellGachaStepItem>("list_step", bind, this);
		m_goUpSsr = new GameObjectBinderWrapBool("go_upSSR", bind);
		m_btnDetail = new LButtonBinderWrap<UnityAction>("btn_detail", bind);
		m_listStar = new LListBinderModuleWrap<CellIconUnitStar>("list_star", bind, this);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_goHeroPool = new GameObjectBinderWrapBool("go_heroPool", bind);
		m_btnGachaDetail = new LButtonBinderWrap<UnityAction>("btn_gachaDetail", bind);
		m_scSteps = new LScrollViewBinderWrap<UnityAction<Vector2>>("sc_steps", bind);
		m_txtPro = new LTextMeshProUGUIBinderWrap<string>("txt_pro", bind);
		m_scStepPos = new LScrollViewBinderWrapFloat("sc_stepPos", bind);
		m_goGacha = new GameObjectBinderWrapBool("go_gacha", bind);
		m_txtSelfChoose = new LTextMeshProUGUIBinderWrap<string>("txt_selfChoose", bind);
		m_goGacha10 = new GameObjectBinderWrapBool("go_gacha10", bind);
		m_goSelfChoose = new GameObjectBinderWrapBool("go_selfChoose", bind);
		m_btnSelfChoose = new LButtonBinderWrap<UnityAction>("btn_selfChoose", bind);
		m_imgGachaIcon = new LImageBinderWrap<string>("img_gachaIcon", bind);
		m_imgGacha10Icon = new LImageBinderWrap<string>("img_gacha10Icon", bind);
		m_txtGachaNum = new LTextMeshProUGUIBinderWrap<string>("txt_gachaNum", bind);
		m_txtGacha10Num = new LTextMeshProUGUIBinderWrap<string>("txt_gacha10Num", bind);
		m_goGacha10discount = new GameObjectBinderWrapBool("go_gacha10discount", bind);
		m_txtGacha10discount = new LTextMeshProUGUIBinderWrap<string>("txt_gacha10discount", bind);
		m_txtUpNum = new LTextMeshProUGUIBinderWrap<string>("txt_upNum", bind);
		m_poolNameCol = new LUIGradientBinderWrap<Color[]>("poolName_col", bind);
		m_moduleHeroProfession = new UIBindingBinderWrap<ModuleHeroProfession>("moduleHeroProfession", bind, this);
		m_txtGachaTitle = new LTextMeshProUGUIBinderWrap<string>("txt_gacha_title", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_Title", bind);
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txt_Tips", bind);
		m_goTips = new GameObjectBinderWrapBool("go_tips", bind);
		m_goEmpty = new GameObjectBinderWrapBool("go_Empty", bind);
		m_goSelfChooseRwd = new GameObjectBinderWrapBool("go_selfChooseRwd", bind);
		m_txtSelfChooseRwd = new LTextMeshProUGUIBinderWrap<string>("txt_selfChooseRwd", bind);
		m_txtRoleNum = new LTextMeshProUGUIBinderWrap<string>("txt_RoleNum", bind);
		m_imgSoulIcon = new LImageBinderWrap<string>("img_soulIcon", bind);
		m_goGroupBottomBtn = new GameObjectBinderWrapBool("go_groupBottomBtn", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listUp.Dispose();
		m_listStep.Dispose();
		m_listStar.Dispose();
		m_moduleHeroProfession.Dispose();
	}

	public override void Created()
	{
		EventAdapter<EGachaEvent>.instance.RegisterEvent(EGachaEvent.RefreshCurrentGachaPool, OnGachaRefresh);
		m_btnActivity.Add = OnClickActivity;
		m_btnDetail.Add = OnClickUpDetail;
		m_listUp.SetOnAddAction(OnAddCellGachaUpItem);
		m_listStep.SetOnAddAction(OnAddCellGachaStepItem);
		m_scSteps.Add = OnGachaStepScroll;
		m_btnSelfChoose.Add = OnClickChoose;
		m_btnGachaDetail.Add = OnClickGachaDetail;
		m_btnGacha.Add = OnClickGacha;
		m_btnGacha10.Add = OnClickGacha10;
		new BindDataComponent().Initialize(gameObject);
	}

	public override void Destroy()
	{
		base.Destroy();
		EventAdapter<EGachaEvent>.instance.UnregisterEvent(EGachaEvent.RefreshCurrentGachaPool, OnGachaRefresh);
		m_btnActivity.Remove = OnClickActivity;
		m_btnDetail.Remove = OnClickUpDetail;
		m_scSteps.Remove = OnGachaStepScroll;
		m_btnSelfChoose.Remove = OnClickChoose;
		m_btnGachaDetail.Remove = OnClickGachaDetail;
		m_btnGacha.Remove = OnClickGacha;
		m_btnGacha10.Remove = OnClickGacha10;
	}

	public override void OnOpen()
	{
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public void OnUpdate(float time)
	{
		if (!alwaysShow)
		{
			if (endTimeStamp - TimeUtility.NowServer > 0.0)
			{
				m_txtEndTime.Value = TimeUtility.LeftCountdownShow(endTimeStamp, TimeUtility.LeftCountdownShowType.TWO_UNIT_DAY_WORD);
			}
			else
			{
				m_txtEndTime.Value = TDWordsTable.Get("ui_common_time_03", 0, 0);
			}
		}
	}

	public void UpdateResBar(GachaPoolItem st)
	{
		if (st.tdGachaType.resourceBar != null && st.tdGachaType.resourceBar.Count > 0)
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetResourcesByResList(st.tdGachaType.resourceBar.get_Item(0));
		}
	}

	public void SetData(GachaPoolItem st)
	{
		data = st;
		m_txtPoolName.Value = st.tDGacha.gachaName.value;
		m_txtTitle.Value = st.tdGachaType.name.value;
		GameUtil.GetTimelimitById(st.tDGacha.timelimit, out var _, out var endTime);
		if (endTime == 0.0 || st.tdGachaType.showtime == 0)
		{
			alwaysShow = true;
		}
		else
		{
			alwaysShow = false;
			endTimeStamp = endTime;
		}
		m_goGacha.Value = data.tDGacha.onlyTenPull != 1;
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(3, st.tdGachaType.costItem);
		m_imgGachaIcon.Value = itemConfig.icon;
		m_imgGacha10Icon.Value = itemConfig.icon;
		if (!CheckFirstFree())
		{
			m_txtGachaNum.Value = "1";
			string value = TDWordsTable.GetValue("ui_gacha_once_title_text");
			m_txtGachaTitle.Value = value;
		}
		m_txtGacha10Num.Value = ((data.tDGacha.tenPullDiscount != 0) ? ((int)(10f * ((float)data.tDGacha.tenPullDiscount / 10f))) : 10).ToString();
		m_goGacha10discount.Value = data.tDGacha.tenPullDiscount != 0;
		m_txtGacha10discount.Value = "-" + (float)(10 - data.tDGacha.tenPullDiscount) / 10f * 100f + "%";
		UpdateResBar(st);
		m_goEndTime.Value = !alwaysShow;
		string text = "";
		m_goTips.Value = false;
		if (st.pooInfo != null && st.pooInfo.pities != null)
		{
			for (int i = 0; i < st.pooInfo.pities.Count; i++)
			{
				GachaPity gachaPity = st.pooInfo.pities.get_Item(i);
				if (!st.tDGacha.guaranteeId.Contains((int)gachaPity.pityId))
				{
					continue;
				}
				TDGachaGuarantee tDGachaGuarantee = TDBaseTable<TDGachaGuaranteeTable, TDGachaGuarantee, int>.GetData((int)gachaPity.pityId);
				bool isCompleted = data.pooInfo.pities.get_Item(i).isCompleted;
				if ((tDGachaGuarantee.isRepeatable == 0) & isCompleted)
				{
					continue;
				}
				bool flag = false;
				int num = tDGachaGuarantee.guaranteeCount - (int)gachaPity.pityCount;
				switch (tDGachaGuarantee.guaranteeType)
				{
				case 1:
					m_txtUpNum.Value = string.Format(tDGachaGuarantee.desc.value, num);
					break;
				case 2:
					m_goTips.Value = true;
					if (st.tDGacha.gachaType == 10 && GetUpDisplayId() != 0)
					{
						m_txtTips.Value = string.Format(tDGachaGuarantee.desc.value, num);
					}
					else
					{
						m_txtTips.Value = string.Format(tDGachaGuarantee.desc.value, num);
					}
					m_txtRoleNum.Value = "<size=50>" + (int)gachaPity.pityCount + "</size>/" + tDGachaGuarantee.guaranteeCount;
					break;
				case 3:
					text += string.Format(tDGachaGuarantee.desc.value, num);
					flag = true;
					break;
				}
				if ((i != st.pooInfo.pities.Count - 1) & flag)
				{
					text += "\n";
				}
			}
		}
		if (st.tDGacha.gachaType == 1)
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += "\n";
			}
			text = text + TDWordsTable.GetValue("ui_gacha_UP_SR_C") + "\n";
		}
		else if (st.tDGacha.gachaType == 2)
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += "\n";
			}
			text = text + TDWordsTable.GetValue("ui_gacha_UP_SR_S") + "\n";
		}
		long num2 = data.tDGacha.gachaLimit - data.pooInfo.gachaPool.poolDrawCount;
		m_goEmpty.Value = st.tDGacha.gachaLimit != 0 && num2 == 0;
		if (st.tDGacha.gachaLimit != 0 && num2 > 0)
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += "\n";
			}
			text = text + string.Format(TDWordsTable.GetValue("ui_gacha_limit"), num2) + "\n";
		}
		m_txtGuarantee.Value = text;
		m_txtSelfChoose.Value = "";
		if (data.tDGacha.gachaType == 8)
		{
			m_goGacha10.Value = num2 != 0;
		}
		else
		{
			m_goGacha10.Value = true;
		}
		if (data.tDGacha.selfChoose != 0)
		{
			int poolDrawCount = (int)data.pooInfo.gachaPool.poolDrawCount;
			int num3;
			int num4;
			if (poolDrawCount < data.tDGacha.selfChoose)
			{
				num3 = poolDrawCount;
				num4 = data.tDGacha.selfChoose;
			}
			else if (data.tDGacha.selfChooseLoop > 0)
			{
				num3 = (poolDrawCount - data.tDGacha.selfChoose) % data.tDGacha.selfChooseLoop;
				num4 = data.tDGacha.selfChooseLoop;
			}
			else
			{
				num3 = data.tDGacha.selfChoose;
				num4 = data.tDGacha.selfChoose;
			}
			m_txtSelfChoose.Value = "<size=50>" + num3 + "</size>/" + num4;
		}
		m_goSelfChoose.Value = data.tDGacha.selfChoose != 0;
		RefreshGachaAimTargetState();
		int num5 = AzurWorld.GachaMgr.GetSelfChooseClaimCount(data.tDGacha.gachaId) - (int)data.pooInfo.gachaPool.receivedSelfChooseCount;
		m_goSelfChooseRwd.Value = num5 > 0;
		m_txtSelfChooseRwd.Value = ((num5 > 0) ? num5.ToString() : "");
		TDGachaPool tDGachaPool = data.tDGachaPool;
		if (tDGachaPool != null)
		{
			if (data.tDGacha.gachaType == 1)
			{
				listUpSr = tDGachaPool.uP_hero_SR;
				m_listUp.Count = listUpSr.Count;
			}
			else if (data.tDGacha.gachaType == 2 || data.tDGacha.gachaType == 10)
			{
				listUpSr = tDGachaPool.uP_soulessence_SR;
				m_listUp.Count = listUpSr.Count;
			}
			else
			{
				m_listUp.Count = 0;
			}
		}
		else
		{
			m_listUp.Count = 0;
			MJLog.LogError("未找到配置gacha_pool:{0}", data.tDGacha.gachaId);
		}
		m_goHeroPool.Value = data.tDGacha.gachaType == 1;
		SetUpSSR();
	}

	private void RefreshGachaAimTargetState()
	{
		bool flag = AzurWorld.GachaMgr.IsGachaAimTargetReady(data.tDGacha.gachaId);
		m_goGroupBottomBtn.Value = flag;
		LButton lButton = m_btnGacha.bindData.obj as LButton;
		LButton lButton2 = m_btnGacha10.bindData.obj as LButton;
		if (lButton != null)
		{
			lButton.interactable = flag;
		}
		if (lButton2 != null)
		{
			lButton2.interactable = flag;
		}
	}

	private void SetStep()
	{
		tdSteps.Clear();
		foreach (KeyValuePair<int, TDGachaStep> item in TDBaseTable<TDGachaStepTable, TDGachaStep, int>.GetInstance())
		{
			tdSteps.Add(item.Value);
		}
		tdSteps.Sort((TDGachaStep a, TDGachaStep b) => a.id.CompareTo(b.id));
		m_listStep.Count = tdSteps.Count;
		m_txtPro.Value = data.pooInfo.gachaPool.poolDrawCount.ToString();
		int num = tdSteps.get_Item(tdSteps.Count - 1).stepCount;
		for (int num2 = 0; num2 < tdSteps.Count; num2++)
		{
			if (data.pooInfo.gachaPool.poolDrawCount < tdSteps.get_Item(num2).stepCount)
			{
				num = num2;
				break;
			}
		}
		num = ((num > 1) ? num : 0);
		float value = ((num == 0) ? 0f : ((float)num / (float)tdSteps.Count));
		m_scStepPos.Value = Mathf.Clamp01(value);
		OnGachaStepScroll(new Vector2(m_scStepPos.Value, 0f));
	}

	private int GetUpDisplayId()
	{
		int result = 0;
		if (data.tDGacha.gachaType == 1)
		{
			List<List<int>> uP_hero_SSR = data.tDGachaPool.uP_hero_SSR;
			if (uP_hero_SSR != null && uP_hero_SSR.Count > 0)
			{
				result = uP_hero_SSR.get_Item(0).get_Item(1);
			}
		}
		else if (data.tDGacha.gachaType == 2)
		{
			List<List<int>> uP_soulessence_SSR = data.tDGachaPool.uP_soulessence_SSR;
			if (uP_soulessence_SSR != null && uP_soulessence_SSR.Count > 0)
			{
				result = uP_soulessence_SSR.get_Item(0).get_Item(1);
			}
		}
		else if (data.tDGacha.gachaType == 10 && data.pooInfo != null && data.pooInfo.gachaPool != null)
		{
			result = (int)((data.pooInfo.gachaPool.aimedItemIds != null && data.pooInfo.gachaPool.aimedItemIds.Length != 0) ? data.pooInfo.gachaPool.aimedItemIds[0] : 0);
		}
		return result;
	}

	private void SetUpSSR()
	{
		if (data.pooInfo != null && data.pooInfo.gachaPool != null && data.pooInfo.gachaPool.aimedItemIds != null && data.pooInfo.gachaPool.aimedItemIds.Length != 0)
		{
			_ = data.pooInfo.gachaPool.aimedItemIds[0];
		}
		m_goUpSsr.Value = data.tDGacha.gachaType == 1 || data.tDGacha.gachaType == 2;
		m_rectUpSsr.SetParent((data.tDGacha.gachaType == 1) ? m_rectUpHero : m_rectUpSoulEssence);
		m_rectUpSsr.localPosition = Vector3.zero;
		int upDisplayId = GetUpDisplayId();
		if (upDisplayId != 0)
		{
			int num = 0;
			string text = "";
			if (data.tDGacha.gachaType == 1)
			{
				TDHero tDHero = TDBaseTable<TDHeroTable, TDHero, int>.GetData(upDisplayId);
				text = tDHero.name.value;
				num = tDHero.rarity;
			}
			else
			{
				TDSoulessence tDSoulessence = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(upDisplayId);
				text = tDSoulessence.name.value;
				num = tDSoulessence.rarity;
				m_imgSoulIcon.Value = tDSoulessence.icon[0];
			}
			m_moduleHeroProfession.Value.SetData(upDisplayId, (data.tDGacha.gachaType == 1) ? DataConst.ResType.hero : DataConst.ResType.soulessence);
			m_listStar.Count = num + 1;
			m_txtName.Value = text;
		}
		else
		{
			m_imgSoulIcon.Value = "UI/Icon/SoulEssenceS/tex_icon_soulessences_random.png";
		}
	}

	private void SetUpReward()
	{
		tDGachaUpRewards.Clear();
		foreach (KeyValuePair<int, TDGachaUpReward> item in TDBaseTable<TDGachaUpRewardTable, TDGachaUpReward, int>.GetInstance())
		{
			tDGachaUpRewards.Add(item.Value);
		}
		tDGachaUpRewards.Sort((TDGachaUpReward a, TDGachaUpReward b) => a.id.CompareTo(b.id));
	}

	private void OnClickUpDetail()
	{
		if (data.tDGacha.gachaType == 1)
		{
			int value = data.tDGachaPool.uP_hero_SSR.get_Item(0).get_Item(1);
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set(1, value);
			luaOptions.table.Set("heroIdList", luaTable);
			luaOptions.table.Set("pageType", 2);
			UIManager.Open("pageHero", luaOptions);
		}
		else if (data.tDGacha.gachaType == 2 || data.tDGacha.gachaType == 10)
		{
			int upDisplayId = GetUpDisplayId();
			if (upDisplayId != 0)
			{
				LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions2.table.Set("heroGuid", upDisplayId);
				luaOptions2.table.Set("soulEssenceGuid", upDisplayId);
				luaOptions2.table.Set("pageType", 4);
				UIManager.Open("pageSoulEssencePreview", luaOptions2);
			}
		}
	}

	private void OnGachaRefresh(EGachaEvent events, VarList varList)
	{
		SetData(data);
	}

	private void OnClickGacha()
	{
		AzurWorld.GachaMgr.Gacha(data.tDGacha.gachaId, 1);
	}

	private void OnClickGacha10()
	{
		AzurWorld.GachaMgr.Gacha(data.tDGacha.gachaId, 10);
	}

	private void OnAddCellGachaUpItem(GameObject go, int index, bool isNew, CellGachaUpItem cell)
	{
		cell.SetData(listUpSr.get_Item(index), data.tDGacha);
	}

	private void OnAddCellGachaStepItem(GameObject go, int index, bool isNew, CellGachaStepItem cell)
	{
		cell.SetData(tdSteps.get_Item(index), data.pooInfo);
	}

	private void OnAddCellGachaUpRewardItem(GameObject go, int index, bool isNew, CellGachaUpRewardItem cell)
	{
		cell.SetData(tDGachaUpRewards.get_Item(index), data.pooInfo);
	}

	private void OnGachaStepScroll(Vector2 pos)
	{
		int poolDrawCount = (int)data.pooInfo.gachaPool.poolDrawCount;
		int receivedStageCount = (int)data.pooInfo.gachaPool.receivedStageCount;
		float num = Mathf.Clamp01(Mathf.Max(0f, pos.x));
		List<int> list = new List<int>();
		if (receivedStageCount < poolDrawCount)
		{
			for (int i = 0; i < tdSteps.Count; i++)
			{
				TDGachaStep tDGachaStep = tdSteps.get_Item(i);
				if (tDGachaStep.stepCount > receivedStageCount && tDGachaStep.stepCount <= poolDrawCount)
				{
					list.Add(tDGachaStep.stepCount);
				}
			}
		}
		int num2 = Mathf.Max((int)((float)tdSteps.Count * num) - 1, 0);
		tdSteps.get_Item(num2);
		tdSteps.get_Item(Mathf.Min(num2 + 2, tdSteps.Count - 1));
		for (int j = 0; j < num2 && list.IndexOf(tdSteps.get_Item(j).stepCount) == -1; j++)
		{
		}
	}

	private void OnClickActivity()
	{
		AzurWorld.JumpMgr.JumpToCs(data.tDGacha.trialActivity);
	}

	private void OnClickChoose()
	{
		PageGachaChooseOptions pageGachaChooseOptions = ClassManager.Get<PageGachaChooseOptions>();
		pageGachaChooseOptions.tDGacha = data.tDGacha;
		pageGachaChooseOptions.poolInfo = data.pooInfo;
		pageGachaChooseOptions.tDGachaPool = data.tDGachaPool;
		UIManager.Open("pageGachaChoose", pageGachaChooseOptions);
	}

	private void OnClickGachaDetail()
	{
		PageGachaInfoOptions pageGachaInfoOptions = ClassManager.Get<PageGachaInfoOptions>();
		pageGachaInfoOptions.poolId = (int)data.pooInfo.gachaPool.poolId;
		UIManager.Open("pageGachaInfo", pageGachaInfoOptions);
	}

	private bool CheckFirstFree()
	{
		foreach (string item in data.tDGacha.specialRule)
		{
			if (string.Equals(item, "FIRST_FREE") && data.pooInfo.gachaPool.poolDrawCount == 0)
			{
				string value = TDWordsTable.GetValue("ui_gacha_first_free_text");
				m_txtGachaTitle.Value = value;
				m_txtGachaNum.Value = "0";
				return true;
			}
		}
		return false;
	}
}
