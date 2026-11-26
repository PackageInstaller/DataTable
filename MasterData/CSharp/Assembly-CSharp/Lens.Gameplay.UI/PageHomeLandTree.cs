using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageHomeLandTree")]
public class PageHomeLandTree : Page, IEscSystem, IUISystem
{
	protected const string TXT_NEXT_STAGE_TITLE = "txtNextStageTitle";

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextStageTitle;

	protected const string TXT_CUR_STAGE = "txt_curStage";

	protected const string TXT_NEXT_STAGE = "txt_nextStage";

	protected const string TXT_PLANT_PROGRESS = "txt_plantProgress";

	protected const string TXT_FIELD_PROGRESS = "txt_fieldProgress";

	protected const string TXT_CRAFT_PROGRESS = "txt_craftProgress";

	protected const string TXT_COLLECT_PROGRESS = "txt_collectProgress";

	protected const string TXT_PROGRESS_STATE = "txt_progressState";

	protected const string TRAN_CUR_STAGE = "tran_curStage";

	protected const string TRAN_NEXT_STAGE = "tran_nextStage";

	protected const string SLI_PROGRESS = "sli_progress";

	protected const string BTN_CLOSE = "btn_close";

	protected const string TXT_PROGRESS_STATE_DES = "txt_progressStateDes";

	protected const string TXT_PLANT_NAME = "txt_plantName";

	protected const string TXT_FIELD_NAME = "txt_fieldName";

	protected const string TXT_CRAFT_NAME = "txt_craftName";

	protected const string TXT_COLLECT_NAME = "txt_collectName";

	protected const string TXT_LEVEL = "txt_level";

	protected const string TRAN_IMG_END = "tran_imgEnd";

	protected const string TXT_BUILD_NAME = "txt_buildName";

	protected const string TRAN_MAX_POINT = "tran_MaxPoint";

	protected const string ANIM_MAIN_ANIM = "anim_mainAnim";

	protected const string ANIM_MODULE_ANIM = "anim_moduleAnim";

	protected LTextMeshProUGUI m_txtCurStage;

	protected LTextMeshProUGUI m_txtNextStage;

	protected LTextMeshProUGUI m_txtPlantProgress;

	protected LTextMeshProUGUI m_txtFieldProgress;

	protected LTextMeshProUGUI m_txtCraftProgress;

	protected LTextMeshProUGUI m_txtCollectProgress;

	protected LTextMeshProUGUI m_txtProgressState;

	protected RectTransform m_tranCurStage;

	protected RectTransform m_tranNextStage;

	protected LSlider m_sliProgress;

	protected LButton m_btnClose;

	protected LTextMeshProUGUI m_txtProgressStateDes;

	protected LTextMeshProUGUI m_txtPlantName;

	protected LTextMeshProUGUI m_txtFieldName;

	protected LTextMeshProUGUI m_txtCraftName;

	protected LTextMeshProUGUI m_txtCollectName;

	protected LTextMeshProUGUI m_txtLevel;

	protected RectTransform m_tranImgEnd;

	protected LTextMeshProUGUI m_txtBuildName;

	protected RectTransform m_tranMaxPoint;

	protected Animation m_animMainAnim;

	protected Animation m_animModuleAnim;

	private TimerComponent m_TimerComponent;

	private Dictionary<int, string> dic_LevelToRome = new Dictionary<int, string>
	{
		{ 1, "Ⅰ" },
		{ 2, "Ⅱ" },
		{ 3, "Ⅲ" },
		{ 4, "Ⅳ" },
		{ 5, "Ⅴ" },
		{ 6, "Ⅵ" },
		{ 7, "Ⅶ" },
		{ 8, "Ⅷ" },
		{ 9, "Ⅸ" },
		{ 10, "Ⅹ" }
	};

	private readonly int m_playerId = LuaShitManager.L_PlayerStore.DoFunc<int>("getPlayerId");

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtCurStage = bind.GetComponent<LTextMeshProUGUI>("txt_curStage");
		m_txtNextStage = bind.GetComponent<LTextMeshProUGUI>("txt_nextStage");
		m_txtPlantProgress = bind.GetComponent<LTextMeshProUGUI>("txt_plantProgress");
		m_txtFieldProgress = bind.GetComponent<LTextMeshProUGUI>("txt_fieldProgress");
		m_txtCraftProgress = bind.GetComponent<LTextMeshProUGUI>("txt_craftProgress");
		m_txtCollectProgress = bind.GetComponent<LTextMeshProUGUI>("txt_collectProgress");
		m_txtProgressState = bind.GetComponent<LTextMeshProUGUI>("txt_progressState");
		m_tranCurStage = bind.GetComponent<RectTransform>("tran_curStage");
		m_tranNextStage = bind.GetComponent<RectTransform>("tran_nextStage");
		m_sliProgress = bind.GetComponent<LSlider>("sli_progress");
		m_btnClose = bind.GetComponent<LButton>("btn_close");
		m_txtProgressStateDes = bind.GetComponent<LTextMeshProUGUI>("txt_progressStateDes");
		m_txtPlantName = bind.GetComponent<LTextMeshProUGUI>("txt_plantName");
		m_txtFieldName = bind.GetComponent<LTextMeshProUGUI>("txt_fieldName");
		m_txtCraftName = bind.GetComponent<LTextMeshProUGUI>("txt_craftName");
		m_txtCollectName = bind.GetComponent<LTextMeshProUGUI>("txt_collectName");
		m_txtLevel = bind.GetComponent<LTextMeshProUGUI>("txt_level");
		m_tranImgEnd = bind.GetComponent<RectTransform>("tran_imgEnd");
		m_txtBuildName = bind.GetComponent<LTextMeshProUGUI>("txt_buildName");
		m_tranMaxPoint = bind.GetComponent<RectTransform>("tran_MaxPoint");
		m_animMainAnim = bind.GetComponent<Animation>("anim_mainAnim");
		m_animModuleAnim = bind.GetComponent<Animation>("anim_moduleAnim");
		m_txtNextStageTitle = new LTextMeshProUGUIBinderWrap<string>("txtNextStageTitle", bind);
	}

	public override void Created()
	{
		BindComponent();
		m_TimerComponent = AddComponent<TimerComponent>();
		m_btnClose.onClick.AddListener(OnEventBtnClose);
		m_txtBuildName.text = TDWordsTable.GetValue("ui_home_landspace_name");
		m_txtNextStageTitle.Value = TDWordsTable.Get("home_tree_level_02");
	}

	public override void OnShow()
	{
		base.OnShow();
		OnRefreshView();
	}

	private void OnRefreshView()
	{
		HomeTreeData homeTreeData = StoreManager.GetStore<HomeStore>().HomeTreeModule.OnGetLandTreeStage();
		if (homeTreeData == null)
		{
			return;
		}
		m_txtNextStageTitle.Value = TDWordsTable.Get("home_tree_level_02");
		int maxTreeStage = AzurWorld.HomeMgr.SceneModule.OnGetMaxHomeLandTreeLevel();
		int curTreeStage = homeTreeData.Stage;
		int playerId = m_playerId;
		int num = PlayerPrefsUtility.GetInt(playerId + "homeLandTree_Level", 1, forceNoEncrypt: true);
		bool flag = num == curTreeStage;
		if (!flag)
		{
			m_TimerComponent.AddTimerOnce("anim_in", (float _) =>
			{
				m_animModuleAnim.Play((curTreeStage >= maxTreeStage) ? "anim_homelandtree_up1_max" : "anim_homelandtree_up1");
			}, 0.7f);
		}
		int num2 = ((num < curTreeStage) ? num : curTreeStage);
		int key = ((curTreeStage != 1 && !flag) ? num2 : curTreeStage);
		int key2 = ((curTreeStage != 1 && !flag) ? curTreeStage : (curTreeStage + 1));
		m_txtLevel.text = dic_LevelToRome.get_Item(key);
		m_txtCurStage.text = dic_LevelToRome.get_Item(key);
		m_txtNextStage.text = dic_LevelToRome.get_Item(key2);
		if (curTreeStage >= maxTreeStage)
		{
			if (curTreeStage != 1 && !flag)
			{
				m_TimerComponent.AddTimerOnce("level_up_max", (float _) =>
				{
					m_txtLevel.text = dic_LevelToRome.get_Item(curTreeStage);
					m_txtNextStageTitle.Value = TDWordsTable.Get("home_tree_level_01");
				}, 1.4f);
			}
			if (flag)
			{
				m_tranCurStage.anchoredPosition = new Vector2(0f, m_tranCurStage.anchoredPosition.y);
			}
			m_sliProgress.value = 1f;
			m_tranCurStage.gameObject.SetActive(value: true);
			m_tranNextStage.gameObject.SetActive(!flag);
			m_tranImgEnd.gameObject.SetActive(value: true);
			m_txtProgressState.text = TDWordsTable.GetValue("home_tree_level_max");
			m_txtProgressStateDes.text = TDWordsTable.GetValue("residual_code_pagehomelandtree_01");
			if (ColorUtility.TryParseHtmlString("#DF8510", out var color))
			{
				m_txtProgressState.color = color;
				m_txtCraftProgress.color = color;
				m_txtCraftName.color = color;
				m_txtFieldProgress.color = color;
				m_txtFieldName.color = color;
				m_txtCollectProgress.color = color;
				m_txtCollectName.color = color;
			}
		}
		else
		{
			if (curTreeStage != 1 && !flag)
			{
				m_TimerComponent.AddTimerOnce("level_up", (float _) =>
				{
					m_txtCurStage.text = dic_LevelToRome.get_Item(curTreeStage);
					m_txtNextStage.text = dic_LevelToRome.get_Item(curTreeStage + 1);
					m_txtLevel.text = dic_LevelToRome.get_Item(curTreeStage);
				}, 1.4f);
			}
			m_tranNextStage.gameObject.SetActive(value: true);
			TDHomeLandscapeTree data = TDBaseTable<TDHomeLandscapeTreeTable, TDHomeLandscapeTree, int>.GetData(curTreeStage);
			TDHomeLandscapeTree data2 = TDBaseTable<TDHomeLandscapeTreeTable, TDHomeLandscapeTree, int>.GetData(curTreeStage + 1);
			m_txtProgressStateDes.text = string.Format(TDWordsTable.GetValue("residual_code_pagehomelandtree_02"), data2.upNeedschedule);
			m_txtProgressState.text = $"{homeTreeData.Progress}/{data2.upNeedschedule}";
			float num3 = (float)(homeTreeData.Progress - data.upNeedschedule) / (float)(data2.upNeedschedule - data.upNeedschedule);
			num3 = ((num3 > 1f) ? 1f : num3);
			m_sliProgress.value = num3;
			m_tranImgEnd.gameObject.SetActive(value: false);
		}
		playerId = m_playerId;
		PlayerPrefsUtility.SetInt(playerId + "homeLandTree_Level", curTreeStage, forceNoEncrypt: true);
		List<uint> subProcesses = homeTreeData.SubProcesses;
		if (subProcesses != null && subProcesses.Count == 4)
		{
			uint num4 = subProcesses.get_Item(0);
			m_txtCraftProgress.text = num4.ToString();
			uint num5 = subProcesses.get_Item(1);
			m_txtFieldProgress.text = num5.ToString();
			uint num6 = subProcesses.get_Item(2);
			m_txtCollectProgress.text = num6.ToString();
		}
	}

	public void OnEsc()
	{
		UIManager.Close(name);
	}

	private void OnEventBtnClose()
	{
		m_animMainAnim.Play("anim_homelandtree_out");
		m_TimerComponent.AddTimerOnce("anim_out", OnTimerClosePage, 0.3f);
	}

	private void OnTimerClosePage(float time)
	{
		UIManager.Close(name);
	}
}
