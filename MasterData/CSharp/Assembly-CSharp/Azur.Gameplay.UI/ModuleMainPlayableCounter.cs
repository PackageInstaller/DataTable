using Azur.Gameplay.CommonCounter;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleMainPlayableCounter : UIModule
{
	protected const string ACTIVE_COUNTER = "active_counter";

	protected const string ACTIVE_TARGET_NUMBER = "active_target_number";

	protected const string ACTIVE_COMBO_NUMBER = "active_combo_number";

	protected const string ACTIVE_HISTORY_BEST_NUMBER = "active_history_best_number";

	protected const string TXT_COMBO = "txt_combo";

	protected const string TXT_COMBO_BEST = "txt_combo_best";

	protected const string IMG_TARGET_HUNDRED = "img_target_hundred";

	protected const string IMG_TARGET_TEN = "img_target_ten";

	protected const string IMG_TARGET_ONE = "img_target_one";

	protected const string TXT_HISTORY_BEST = "txt_history_best";

	protected const string TXT_TIPS = "txt_tips";

	protected const string ACTIVE_TIPS = "active_tips";

	protected const string ACTIVE_COUNTER_NEW = "active_counter_new";

	protected GameObjectBinderWrapBool m_activeCounter;

	protected GameObjectBinderWrapBool m_activeTargetNumber;

	protected GameObjectBinderWrapBool m_activeComboNumber;

	protected GameObjectBinderWrapBool m_activeHistoryBestNumber;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCombo;

	protected LTextMeshProUGUIBinderWrap<string> m_txtComboBest;

	protected LImageBinderWrap<string> m_imgTargetHundred;

	protected LImageBinderWrap<string> m_imgTargetTen;

	protected LImageBinderWrap<string> m_imgTargetOne;

	protected LTextMeshProUGUIBinderWrap<string> m_txtHistoryBest;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTips;

	protected GameObjectBinderWrapBool m_activeTips;

	protected GameObjectBinderWrapBool m_activeCounterNew;

	protected const string CURRENT_NUMBER_TEXT_CTRL = "current_number_text_ctrl";

	protected const string RECT_COUNTER = "rect_counter";

	protected const string RECT_COUNTER_NEW = "rect_counter_new";

	protected ComboTextController m_currentNumberTextCtrl;

	protected RectTransform m_rectCounter;

	protected RectTransform m_rectCounterNew;

	public const string MODULE_CONFIG_NAME = "moduleMainPlayableCounter";

	private const string SCORE_ICON_NUM = "UI/Atlas/DieDieLe/tex_kiborhythmgame1_number_{0}";

	private modulePlayableCounter m_ModulePlayableCounter;

	private bool m_Visible;

	private EPlayableCommonCounterMode m_CounterMode;

	private int m_CurrentValue;

	private int m_TargetValue;

	private int m_ComboValue;

	private int m_BestComboValue;

	private int m_BestHistoryValue;

	private float m_ComboInterval;

	private bool m_IsNewCounterUI;

	private LangString m_TipLangStr;

	private PlayableCommonCounterUIOptions counterUIOptions => options as PlayableCommonCounterUIOptions;

	public override void BindComponent()
	{
		base.BindComponent();
		m_currentNumberTextCtrl = bind.GetComponent<ComboTextController>("current_number_text_ctrl");
		m_rectCounter = bind.GetComponent<RectTransform>("rect_counter");
		m_rectCounterNew = bind.GetComponent<RectTransform>("rect_counter_new");
		m_activeCounter = new GameObjectBinderWrapBool("active_counter", bind);
		m_activeTargetNumber = new GameObjectBinderWrapBool("active_target_number", bind);
		m_activeComboNumber = new GameObjectBinderWrapBool("active_combo_number", bind);
		m_activeHistoryBestNumber = new GameObjectBinderWrapBool("active_history_best_number", bind);
		m_txtCombo = new LTextMeshProUGUIBinderWrap<string>("txt_combo", bind);
		m_txtComboBest = new LTextMeshProUGUIBinderWrap<string>("txt_combo_best", bind);
		m_imgTargetHundred = new LImageBinderWrap<string>("img_target_hundred", bind);
		m_imgTargetTen = new LImageBinderWrap<string>("img_target_ten", bind);
		m_imgTargetOne = new LImageBinderWrap<string>("img_target_one", bind);
		m_txtHistoryBest = new LTextMeshProUGUIBinderWrap<string>("txt_history_best", bind);
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txt_tips", bind);
		m_activeTips = new GameObjectBinderWrapBool("active_tips", bind);
		m_activeCounterNew = new GameObjectBinderWrapBool("active_counter_new", bind);
	}

	public override void Created()
	{
		m_currentNumberTextCtrl.Init();
		m_ModulePlayableCounter = AddModule<modulePlayableCounter, GameObject>(this, m_rectCounterNew?.gameObject);
	}

	public override void Destroy()
	{
		base.Destroy();
		m_Visible = false;
		m_ModulePlayableCounter = null;
	}

	public override void OnShow()
	{
		RefreshVisible();
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
		if (!(newOptions is PlayableCommonCounterUIOptions playableCommonCounterUIOptions))
		{
			return;
		}
		if (playableCommonCounterUIOptions.setVisible)
		{
			m_Visible = playableCommonCounterUIOptions.visible;
			RefreshVisible();
			return;
		}
		if (playableCommonCounterUIOptions.updateOnly)
		{
			if (playableCommonCounterUIOptions.comboEnd)
			{
				m_ComboValue = 0;
			}
			else
			{
				m_CurrentValue = playableCommonCounterUIOptions.currentValue;
				m_ComboValue = playableCommonCounterUIOptions.comboValue;
				m_BestComboValue = playableCommonCounterUIOptions.bestComboValue;
			}
			RefreshUIDisplay();
			return;
		}
		if (options != null)
		{
			ClassManager.Free(options);
			options = null;
		}
		base.SetOptions(newOptions);
		InitDataFromOption();
		ResetCounterData();
		EUIStatus eUIStatus = status;
		if (eUIStatus == EUIStatus.Showed || eUIStatus == EUIStatus.Opened)
		{
			RefreshUIDisplay();
		}
		RefreshVisible();
	}

	private void RefreshVisible()
	{
		PlayableCommonCounterUIOptions playableCommonCounterUIOptions = counterUIOptions;
		int num;
		int num2;
		if (playableCommonCounterUIOptions != null)
		{
			num = (m_Visible ? 1 : 0);
			if (num != 0)
			{
				num2 = ((!m_IsNewCounterUI) ? 1 : 0);
				goto IL_0022;
			}
		}
		else
		{
			num = 0;
		}
		num2 = 0;
		goto IL_0022;
		IL_0022:
		bool flag = (byte)num2 != 0;
		bool flag2 = num != 0 && m_IsNewCounterUI;
		if (m_activeCounter.Value != flag)
		{
			m_activeCounter.Value = flag;
		}
		if (m_activeCounterNew.Value != flag2)
		{
			m_activeCounterNew.Value = flag2;
		}
		bool flag3 = num != 0 && playableCommonCounterUIOptions.counterMode.HasFlag(EPlayableCommonCounterMode.Target);
		if (m_activeTargetNumber.Value != flag3)
		{
			m_activeTargetNumber.Value = flag3;
		}
	}

	private void InitDataFromOption()
	{
		PlayableCommonCounterUIOptions playableCommonCounterUIOptions = counterUIOptions;
		if (playableCommonCounterUIOptions == null)
		{
			return;
		}
		ResetConfigData();
		m_CounterMode = playableCommonCounterUIOptions.counterMode;
		m_CurrentValue = playableCommonCounterUIOptions.currentValue;
		m_TargetValue = playableCommonCounterUIOptions.targetValue;
		m_ComboValue = playableCommonCounterUIOptions.comboValue;
		m_BestComboValue = playableCommonCounterUIOptions.bestComboValue;
		m_BestHistoryValue = playableCommonCounterUIOptions.bestHistoryValue;
		m_ComboInterval = playableCommonCounterUIOptions.comboInterval;
		m_IsNewCounterUI = playableCommonCounterUIOptions.isNewCounter;
		if (m_IsNewCounterUI && m_ModulePlayableCounter != null)
		{
			m_ModulePlayableCounter.Init(m_CurrentValue, playableCommonCounterUIOptions.tipKey);
		}
		if (!string.IsNullOrEmpty(playableCommonCounterUIOptions.tipKey))
		{
			TDWords data = TDWordsTable.GetData(playableCommonCounterUIOptions.tipKey);
			if (data != null)
			{
				m_TipLangStr = data.words;
			}
		}
	}

	private void ResetConfigData()
	{
		m_CounterMode = EPlayableCommonCounterMode.None;
		m_TargetValue = 0;
		m_ComboValue = 0;
		m_BestComboValue = 0;
		m_BestHistoryValue = 0;
		m_ComboInterval = 0f;
		m_TipLangStr = null;
	}

	private void ResetCounterData()
	{
		m_CurrentValue = 0;
		m_ComboValue = 0;
	}

	private void RefreshUIDisplay()
	{
		if (m_IsNewCounterUI)
		{
			m_ModulePlayableCounter.SetNumber(m_CurrentValue);
		}
		else
		{
			m_currentNumberTextCtrl.SetNumber(m_CurrentValue);
		}
		m_activeTargetNumber.Value = m_CounterMode.HasFlag(EPlayableCommonCounterMode.Target);
		if (m_activeTargetNumber.Value)
		{
			int targetValue = m_TargetValue;
			m_imgTargetHundred.Value = $"UI/Atlas/DieDieLe/tex_kiborhythmgame1_number_{(targetValue / 100).ToString()}";
			targetValue %= 100;
			m_imgTargetTen.Value = $"UI/Atlas/DieDieLe/tex_kiborhythmgame1_number_{(targetValue / 10).ToString()}";
			targetValue %= 10;
			m_imgTargetOne.Value = $"UI/Atlas/DieDieLe/tex_kiborhythmgame1_number_{targetValue.ToString()}";
		}
		m_activeComboNumber.Value = m_CounterMode.HasFlag(EPlayableCommonCounterMode.Combo);
		if (m_activeComboNumber.Value)
		{
			m_txtCombo.Value = m_ComboValue.ToString();
			m_txtComboBest.Value = m_BestComboValue.ToString();
		}
		m_activeHistoryBestNumber.Value = m_CounterMode.HasFlag(EPlayableCommonCounterMode.BestHistory);
		if (m_activeHistoryBestNumber.Value)
		{
			m_txtHistoryBest.Value = m_BestHistoryValue.ToString();
		}
		if (m_TipLangStr != null)
		{
			m_activeTips.Value = true;
			m_txtTips.Value = m_TipLangStr.value;
		}
		else
		{
			m_activeTips.Value = false;
		}
	}
}
