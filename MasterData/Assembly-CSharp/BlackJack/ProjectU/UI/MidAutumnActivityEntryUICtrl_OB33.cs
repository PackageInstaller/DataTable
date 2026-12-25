using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MidAutumnActivityEntryUICtrl_OB33 : UIControllerBase
{
	public const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MidAutumn_ABS/Mid2023AutumnMainUIPrefab.prefab";

	public MidAutumnActivityEntryUITask_OB33 m_belongTask;

	public PlayerCurrencyUIController m_currencyUICtrl;

	public List<MidAutumnActivityFuncItemController> m_funcItemCtrls;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./MapRoot/PlayerCurrencyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyPanel;

	[AutoBind("./MapRoot/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./MapRoot/TitleGroup/GameDice", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_btnGameDice;

	[AutoBind("./MapRoot/TitleGroup/WebActivity", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_btnWebActivity;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/GoWorldMapButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnOpenLevelPanel;

	[AutoBind("./MapRoot/BookText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtBookName;

	[AutoBind("./MapRoot/BookText/HeroName", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtBookHeroName;

	public event Action<GameFunctionType> EventOnFuncItemClicked;

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[MidAutumnActivityEntryUICtrl_OB33] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[MidAutumnActivityEntryUICtrl_OB33] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[MidAutumnActivityEntryUICtrl_OB33] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[MidAutumnActivityEntryUICtrl_OB33] {p1}");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitViews();
	}

	public override void Clear()
	{
		if ((bool)m_currencyUICtrl)
		{
			m_currencyUICtrl.Clear();
		}
		base.Clear();
	}

	private void InitViews()
	{
		m_currencyUICtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_playerCurrencyPanel);
		m_currencyUICtrl.InitDefaultCurrencyInfo();
		m_funcItemCtrls = new List<MidAutumnActivityFuncItemController>();
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetBelongTask(MidAutumnActivityEntryUITask_OB33 p1)
	{
		m_belongTask = p1;
		if ((bool)m_currencyUICtrl)
		{
			m_currencyUICtrl.m_belongTask = p1;
		}
	}

	private void OnFuncItemClick(GameFunctionType p1)
	{
		if (EventOnFuncItemClicked != null)
		{
			EventOnFuncItemClicked(p1);
		}
	}

	public void RefreshFuncItemCtrls()
	{
		foreach (MidAutumnActivityFuncItemController funcItemCtrl in m_funcItemCtrls)
		{
			funcItemCtrl.RefreshUI();
		}
	}

	public void RefreshBookState(int p1)
	{
		string p2 = string.Empty;
		string p3 = string.Empty;
		ConfigDataZhongQiuUIComplement configDataZhongQiuUIComplement = ConfigDataLoader.Instance.GetConfigDataZhongQiuUIComplement(p1);
		if (configDataZhongQiuUIComplement != null)
		{
			p2 = configDataZhongQiuUIComplement.GetLocBookTitle1();
			p3 = configDataZhongQiuUIComplement.GetLocBookTitle2();
		}
		m_txtBookName.SetTextSafely(p2);
		m_txtBookHeroName.SetTextSafely(p3);
	}
}
