using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameEntryUIController : UIControllerBase
{
	private int m_curConfId;

	private SpineActor m_spineActor1;

	private SpineActor m_spineActor2;

	private SpineActor m_spineActor3;

	private SpineActor m_spineActor4;

	private CommonCurrencyItemsUIController m_itemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_battleButton;

	[AutoBind("./Root/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleCtrl;

	[AutoBind("./Root/BattleButton/FirstTimeGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_firstTimeGroup;

	[AutoBind("./Root/BattleButton/Energy", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_energy;

	[AutoBind("./Root/BattleButton/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyTex;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Root/LeftButtonGroup/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shopButton;

	[AutoBind("./Root/LeftButtonGroup/BaojianButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_baojianButton;

	[AutoBind("./Root/LeftButtonGroup/TujianButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_tuJianButton;

	[AutoBind("./Root/LeftButtonGroup/QianJiXiaButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qianJiXiaCtrl;

	[AutoBind("./Root/LeftButtonGroup/QianJiXiaButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_qianJiXiaButton;

	[AutoBind("./Root/LeftButtonGroup/QianJiXiaButton/RedPoint", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_qianJiXiaRedMark;

	[AutoBind("./Root/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrency;

	[AutoBind("./Root/ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressGroup;

	[AutoBind("./Root/ProgressGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slot1;

	[AutoBind("./Root/ProgressGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slot2;

	[AutoBind("./Root/ProgressGroup/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slot3;

	[AutoBind("./Root/ProgressGroup/Slot4", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slot4;

	[AutoBind("./Root/ProgressGroup/RemindText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remindText;

	[AutoBind("./Root/ProgressGroup/HonorGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./Root/SpineDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineActorRoot1;

	[AutoBind("./Root/SpineDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineActorRoot3;

	[AutoBind("./Root/RightTopTitleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./Root/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_rightButtonCtrl;

	[AutoBind("./Root/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightButton;

	[AutoBind("./Root/RightButton/ButtonBlue", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buttonBlue;

	[AutoBind("./Root/RightButton/ButtonBlue", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonBlueCtrl;

	[AutoBind("./Root/RightButton/ButtonOrange", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buttonOrange;

	[AutoBind("./Root/RightButton/ButtonOrange", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonOrangeCtrl;

	public event Action<ConfigDataTearlessGateWeeklyRewardRuleInfo> EventOnReward;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public override void Clear()
	{
		base.Clear();
		if (m_spineActor1 != null)
		{
			UnityEngine.Object.Destroy(m_spineActor1);
			m_spineActor1 = null;
		}
		if (m_spineActor3 != null)
		{
			UnityEngine.Object.Destroy(m_spineActor3);
			m_spineActor3 = null;
		}
	}

	public void InitPanel(string _1, string _1, string _1, string _1)
	{
		if (m_spineActor1 == null)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(_1);
			if (asset != null)
			{
				m_spineActor1 = UnityEngine.Object.Instantiate(asset, m_spineActorRoot1.transform).GetComponent<SpineActor>();
				if (m_spineActor1 != null)
				{
					m_spineActor1.transform.localPosition = Vector3.zero;
					m_spineActor1.transform.localScale = Vector3.one;
					m_spineActor1.Init();
				}
			}
		}
		if (m_spineActor2 == null)
		{
			GameObject asset2 = AssetUtility.GetAsset<GameObject>(_1);
			if (asset2 != null)
			{
				m_spineActor2 = UnityEngine.Object.Instantiate(asset2, m_spineActorRoot1.transform).GetComponent<SpineActor>();
				if (m_spineActor2 != null)
				{
					m_spineActor2.transform.localPosition = Vector3.zero;
					m_spineActor2.transform.localScale = Vector3.one;
					m_spineActor2.Init();
				}
			}
		}
		if (m_spineActor3 == null)
		{
			GameObject asset3 = AssetUtility.GetAsset<GameObject>(_1);
			if (asset3 != null)
			{
				m_spineActor3 = UnityEngine.Object.Instantiate(asset3, m_spineActorRoot3.transform).GetComponent<SpineActor>();
				if (m_spineActor3 != null)
				{
					m_spineActor3.transform.localPosition = Vector3.zero;
					m_spineActor3.transform.localScale = Vector3.one;
					m_spineActor3.Init();
				}
			}
		}
		if (!(m_spineActor4 == null))
		{
			return;
		}
		GameObject asset4 = AssetUtility.GetAsset<GameObject>(_1);
		if (asset4 != null)
		{
			m_spineActor4 = UnityEngine.Object.Instantiate(asset4, m_spineActorRoot3.transform).GetComponent<SpineActor>();
			if (m_spineActor4 != null)
			{
				m_spineActor4.transform.localPosition = Vector3.zero;
				m_spineActor4.transform.localScale = Vector3.one;
				m_spineActor4.Init();
			}
		}
	}

	public void UpdatePanel(int _1)
	{
		m_curConfId = _1;
		UpdateBottomUI(_1);
		UpdateCurrencyCtrl();
		UpdateRedPoints();
		UpdateRightBtn(_1);
		UpdateBg(_1);
	}

	public void PlayOpenAni(bool _1, int _1)
	{
		SpineActor actor = m_spineActor1;
		if (_1 == 2)
		{
			actor = m_spineActor3;
		}
		if (_1)
		{
			actor.Play("ui_on", 0f, _1: false, () =>
			{
				actor.Play("ui_on_idle", 0f, true);
			});
		}
		else
		{
			actor.Play("ui_off_idle", 0f, true);
		}
	}

	public void PlayCloseAni(Action _1 = null, int _1 = 0)
	{
		SpineActor actor = m_spineActor1;
		if (_1 == 2)
		{
			actor = m_spineActor3;
		}
		actor.Play("ui_off", 0f, _1: false, () =>
		{
			actor.Play("ui_off_idle", 0f, true);
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void PlayShowAni(int _1 = 0)
	{
		SpineActor spineActor = m_spineActor2;
		if (_1 == 2)
		{
			spineActor = m_spineActor4;
		}
		spineActor.Play("ui_qian", 0f, true);
	}

	private void UpdateRightBtn(int _1)
	{
		m_buttonBlueCtrl.SetToUIStateExtra((_1 == 1) ? "Normal" : "Gray", true, false);
		m_buttonOrangeCtrl.SetToUIStateExtra((_1 != 1) ? "Normal" : "Gray", true, false);
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_TearlessGate2, _1: false);
		m_rightButton.SetActiveSafely(flag);
		if (flag)
		{
			m_rightButtonCtrl.SetToUIStateExtra((_1 == 1) ? "Blue" : "Orange", false, false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_playerCurrency);
		m_itemCtrl.Init(2, null);
		m_explainButton.onClick.AddListener(() =>
		{
			GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_TearlessGate;
			if (m_curConfId == 2)
			{
				gameFunctionType = GameFunctionType.GameFunctionType_TearlessGate2;
			}
			FunctionDescUITask.StartTask(gameFunctionType);
		});
	}

	private void AddRwdCtrl(GameObject _1)
	{
		GameObjectUtility.AddControllerToGameObject<FlopGameEntryRwdBoxUIController>(_1).OnClickReward = OnClickReward;
	}

	private void OnClickReward(ConfigDataTearlessGateWeeklyRewardRuleInfo _1)
	{
		if (EventOnReward != null)
		{
			EventOnReward(_1);
		}
	}

	private void UpdateBottomUI(int _1)
	{
		m_numText.text = GameStaticVar.gamePlayer._0024nWD().ToString();
		int num = GameStaticVar.gamePlayer._0024hyd();
		TearlessGateHelper._0024AMb(_1, num);
		m_energy.SetActiveSafely(_1: false);
		m_qianJiXiaCtrl.SetToUIStateExtra((_1 == 1) ? "1.0" : "2.0", false, false);
		TearlessGateGameInfo tearlessGateGameInfo = GameStaticVar.gamePlayer._0024fyd();
		if (tearlessGateGameInfo == null)
		{
			bool flag = GameStaticVar.gamePlayer._0024IWD(_1, new List<int>(), out var _);
			if (_1 == 1)
			{
				m_battleCtrl.SetToUIStateExtra(flag ? "Blue" : "BlueGray", false, false);
			}
			else
			{
				m_battleCtrl.SetToUIStateExtra(flag ? "Orange" : "OrangeGray", false, false);
			}
		}
		else
		{
			bool flag2 = tearlessGateGameInfo.GameConfId == _1;
			if (_1 == 1)
			{
				m_battleCtrl.SetToUIStateExtra(flag2 ? "Blue" : "BlueGray", false, false);
			}
			else
			{
				m_battleCtrl.SetToUIStateExtra(flag2 ? "Orange" : "OrangeGray", false, false);
			}
		}
	}

	private void UpdateCurrencyCtrl()
	{
		List<int> list = new List<int>(1);
		if (m_curConfId == 1)
		{
			list.Add(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_TearlessGateTalentMaterial));
		}
		m_itemCtrl.RefreshItems(list);
	}

	private void UpdateRedPoints()
	{
		if (m_qianJiXiaCtrl != null && m_qianJiXiaCtrl.CheckCurrentUIState("1.0"))
		{
			FlopGameTalentTreeHelper.UpdateTalentTreeEntryRedPoint(m_qianJiXiaRedMark);
		}
		else
		{
			m_qianJiXiaRedMark.SetActiveSafely(_1: false);
		}
	}

	private void UpdateBg(int _1)
	{
		m_spineActor1.SetActiveSafely(_1 == 1);
		m_spineActor2.SetActiveSafely(_1 == 1);
		m_spineActor3.SetActiveSafely(_1 == 2);
		m_spineActor4.SetActiveSafely(_1 == 2);
	}
}
