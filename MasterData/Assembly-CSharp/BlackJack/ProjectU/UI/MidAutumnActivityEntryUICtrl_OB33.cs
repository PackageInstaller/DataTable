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

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[MidAutumnActivityEntryUICtrl_OB33] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[MidAutumnActivityEntryUICtrl_OB33] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[MidAutumnActivityEntryUICtrl_OB33] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[MidAutumnActivityEntryUICtrl_OB33] {_1}");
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

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetBelongTask(MidAutumnActivityEntryUITask_OB33 _1)
	{
		m_belongTask = _1;
		if ((bool)m_currencyUICtrl)
		{
			m_currencyUICtrl.m_belongTask = _1;
		}
	}

	private void OnFuncItemClick(GameFunctionType _1)
	{
		if (EventOnFuncItemClicked != null)
		{
			EventOnFuncItemClicked(_1);
		}
	}

	public void RefreshFuncItemCtrls()
	{
		foreach (MidAutumnActivityFuncItemController funcItemCtrl in m_funcItemCtrls)
		{
			funcItemCtrl.RefreshUI();
		}
	}

	public void RefreshBookState(int _1)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		ConfigDataZhongQiuUIComplement configDataZhongQiuUIComplement = ConfigDataLoader.Instance.GetConfigDataZhongQiuUIComplement(_1);
		if (configDataZhongQiuUIComplement != null)
		{
			text = configDataZhongQiuUIComplement.GetLocBookTitle1();
			text2 = configDataZhongQiuUIComplement.GetLocBookTitle2();
		}
		m_txtBookName.SetTextSafely(text);
		m_txtBookHeroName.SetTextSafely(text2);
	}
}
