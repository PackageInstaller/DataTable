using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameReportUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Root/RighTop/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dayText;

	[AutoBind("./Root/FirstPart/ExpGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Root/FirstPart/ExpGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_progressSlider;

	[AutoBind("./Root/FirstPart/ExpGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressText;

	[AutoBind("./Root/FirstPart/IncomeGroup/ValueGroup/Item1/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_incFameText;

	[AutoBind("./Root/FirstPart/IncomeGroup/ValueGroup/Item2/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_incomeText;

	[AutoBind("./Root/FirstPart/IncomeGroup/ScrollView/Viewport/DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftRoot;

	[AutoBind("./Root/FirstPart/IncomeGroup/ScrollView/Viewport/DetailGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftItem;

	[AutoBind("./Root/SecondPart/LevelUpGroup/Before/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_beforeLevel;

	[AutoBind("./Root/SecondPart/LevelUpGroup/After/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_afterLevel;

	[AutoBind("./Root/SecondPart/NewActorGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_actorRoot;

	[AutoBind("./Root/SecondPart/NewActorGroup/ItemGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_actorItem;

	[AutoBind("./Root/SecondPart/NewGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleRoot;

	[AutoBind("./Root/SecondPart/NewGroup/ItemGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleItem;

	[AutoBind("./Root/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_spineWrap;

	[AutoBind("./Root/SpineDummy/cat", AutoBindAttribute.InitState.NotInit, false)]
	public SpineActor m_spineCat;

	[AutoBind("./Root/FirstPart/ExpGroup/FxGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_levelUpFx;

	private SimulationGameOperateInfo m_operateInfo;

	private SimulationGameInfo m_gameInfo;

	private int m_oldFameId;

	private bool m_isDisplayLevelUp;

	private GameObjectPool<SimulationGameReportGiftItemUIController> m_giftItemPool = new GameObjectPool<SimulationGameReportGiftItemUIController>();

	private GameObjectPool<SimulationGameReportNewActorItemUIController> m_newActorItemPool = new GameObjectPool<SimulationGameReportNewActorItemUIController>();

	private GameObjectPool<SimulationGameReportNewTuneTitleItemUIController> m_newTitleItemPool = new GameObjectPool<SimulationGameReportNewTuneTitleItemUIController>();

	public UIProcess CreateShowPanelState(bool p1)
	{
		m_isDisplayLevelUp = false;
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateReportDisplay(SimulationGameOperateInfo p1, SimulationGameInfo p2, int p3)
	{
		if (p1 != null && p2 != null)
		{
			m_operateInfo = p1;
			m_gameInfo = p2;
			m_oldFameId = p3;
			UpdateDayText();
			UpdateFameLevelInfo();
			UpdateIncomeInfo();
			UpdateGiftList();
			UpdateLevelUpInfo();
		}
	}

	public void ShowRelatedFx(bool p1 = false)
	{
		UpdateSpine();
		if (p1 && CanLevelUp())
		{
			m_levelUpFx?.SetToUIStateExtra("Show");
		}
	}

	public SimulationGameOperateInfo GetOperateInfo()
	{
		return m_operateInfo;
	}

	public int GetEntryId()
	{
		if (m_gameInfo != null)
		{
			return m_gameInfo.EntryId;
		}
		return 0;
	}

	public bool CanLevelUp()
	{
		if (m_operateInfo != null)
		{
			return m_operateInfo.ToFameInfo > 0;
		}
		return false;
	}

	public bool CanShowLevelUI()
	{
		if (CanLevelUp())
		{
			return true;
		}
		return false;
	}

	public bool ShowLevelUp()
	{
		if (m_isDisplayLevelUp || !CanShowLevelUI())
		{
			return false;
		}
		m_isDisplayLevelUp = true;
		m_panelState.SetToUIStateExtra("Change");
		return true;
	}

	private void UpdateSpine()
	{
		m_spineWrap.Play("NormaleIdle_Show", 0.2f, p3: false, OnAnimationEnd);
	}

	private void OnAnimationEnd()
	{
		m_spineWrap.Play("NormaleIdle1", 0.2f, p3: true);
	}

	private void UpdateDayText()
	{
		m_dayText.SetTextSafely(string.Format(StringTableId.StringTableId_SimulationGameTheDay.GetString(), m_operateInfo.CurDays - 1));
	}

	private void UpdateFameLevelInfo()
	{
		ConfigDataSimulationGameFameInfo configDataSimulationGameFameInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameFameInfo(m_gameInfo.CurFameInfo);
		if (configDataSimulationGameFameInfo == null)
		{
			return;
		}
		if (m_levelText != null)
		{
			m_levelText.SetTextSafely(configDataSimulationGameFameInfo.Level);
		}
		if (m_progressSlider != null)
		{
			int num = 0;
			ConfigDataSimulationGameFameInfo preLevel = ConfigDataSimulationGameFameInfo.GetPreLevel(configDataSimulationGameFameInfo);
			if (preLevel != null)
			{
				num = preLevel.FamePoints;
			}
			int num2 = configDataSimulationGameFameInfo.FamePoints - num;
			float a = (float)(m_gameInfo.CurFamePoints - num) / (float)((num2 <= 0) ? 1 : num2);
			a = Mathf.Min(a, 1f);
			m_progressSlider.value = a;
		}
		m_progressText.SetTextSafely($"+{m_operateInfo.IncFamePoints}");
	}

	private void UpdateIncomeInfo()
	{
		m_incFameText.SetTextSafely($"+{m_operateInfo.InComeFromFame}");
		m_incomeText.SetTextSafely($"+{m_operateInfo.GiftInComes.Sum()}");
	}

	private void UpdateGiftList()
	{
		m_giftItemPool.Deactive();
		foreach (KeyValuePair<int, int> item in m_operateInfo.GiftHeadsRT)
		{
			m_giftItemPool.Allocate().UpdateItem(item.Key, item.Value);
		}
	}

	private void UpdateLevelUpInfo()
	{
		ConfigDataSimulationGameFameInfo configDataSimulationGameFameInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameFameInfo(m_oldFameId);
		if (configDataSimulationGameFameInfo != null)
		{
			m_beforeLevel.SetTextSafely($"{configDataSimulationGameFameInfo.Level}");
		}
		int p = m_oldFameId;
		if (CanLevelUp())
		{
			p = m_operateInfo.ToFameInfo;
		}
		ConfigDataSimulationGameFameInfo configDataSimulationGameFameInfo2 = ConfigDataLoader.Instance.GetConfigDataSimulationGameFameInfo(p);
		if (configDataSimulationGameFameInfo2 != null)
		{
			m_afterLevel.SetTextSafely($"{configDataSimulationGameFameInfo2.Level}");
		}
		m_newActorItemPool.Deactive();
		foreach (int newUnlockActorId in m_operateInfo.NewUnlockActorIds)
		{
			m_newActorItemPool.Allocate().UpdateItem(newUnlockActorId);
		}
		m_newTitleItemPool.Deactive();
		foreach (int key in m_operateInfo.NewTuneTitles.Keys)
		{
			m_newTitleItemPool.Allocate().UpdateItem(key);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_giftItemPool.Setup(m_giftItem, m_giftRoot);
		m_giftItem.SetActiveSafely(p2: false);
		m_newActorItemPool.Setup(m_actorItem, m_actorRoot);
		m_actorItem.SetActiveSafely(p2: false);
		m_newTitleItemPool.Setup(m_titleItem, m_titleRoot);
		m_titleItem.SetActiveSafely(p2: false);
		m_spineWrap.InitSpine(m_spineCat);
	}
}
