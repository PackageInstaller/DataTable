using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistCharacterInfoUITask(string _1) : UITask(typeof(BotGameAssistCharacterInfoUITask).Name)
{
	private static string ParamKey_EntryId = "EntryId";

	private static string ParamKey_UserInfo = "UserInfo";

	private static string ParamKey_CharId = "CharId";

	private static string ParamKey_CharInstanceInfo = "CharSimpleInfo";

	private BotGameAssistCharacterInfoUIController m_mainCtrl;

	private int m_entryId;

	private BotGameAssistUserInfo m_userInfo;

	private int m_charId;

	private CharInstanceInfo m_charInstanceInfo;

	private CharSimpleInfo m_charSimpleInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BotGameAssistCharacterInfoUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/KuiXingHeroUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameAssistCharacterInfoUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameAssistCharacterInfoUIController"),
			m_ctrlName = "BotGameAssistCharacterInfoUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(int _1, BotGameAssistUserInfo _1, int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BotGameAssistCharacterInfoUITask).Name);
		uIIntentCustom.SetParam(ParamKey_EntryId, _1);
		uIIntentCustom.SetParam(ParamKey_UserInfo, _1);
		uIIntentCustom.SetParam(ParamKey_CharId, _1);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentCustom, null);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		UIIntentCustom customIntent = _1 as UIIntentCustom;
		if (customIntent == null)
		{
			return;
		}
		BotGameAssistUserInfo classParam = customIntent.GetClassParam<BotGameAssistUserInfo>(ParamKey_UserInfo);
		int structParam = customIntent.GetStructParam<int>(ParamKey_CharId);
		BotGameAssistCharQueryNetTask botGameAssistCharQueryNetTask = new BotGameAssistCharQueryNetTask(classParam._0024yfb(), structParam);
		botGameAssistCharQueryNetTask.EventOnStop += (Task task) =>
		{
			BotGameAssistCharQueryNetTask botGameAssistCharQueryNetTask2 = task as BotGameAssistCharQueryNetTask;
			if (botGameAssistCharQueryNetTask2.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(botGameAssistCharQueryNetTask2.Result);
				if (_1 != null)
				{
					_1(obj: false);
				}
			}
			else
			{
				customIntent.SetParam(ParamKey_CharInstanceInfo, botGameAssistCharQueryNetTask2.CharInstanceInfo);
				if (_1 != null)
				{
					_1(obj: true);
				}
			}
		};
		botGameAssistCharQueryNetTask.Start();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_backBgButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BotGameAssistCharacterInfoUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBgButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_entryId, m_userInfo, m_charSimpleInfo);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("BotGameAssistMainUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			m_userInfo = uIIntentCustom.GetClassParam<BotGameAssistUserInfo>(ParamKey_UserInfo);
			m_charId = uIIntentCustom.GetStructParam<int>(ParamKey_CharId);
			m_charInstanceInfo = uIIntentCustom.GetClassParam<CharInstanceInfo>(ParamKey_CharInstanceInfo);
			m_charSimpleInfo = UIUtility.GetCharSimpleInfo(m_charInstanceInfo);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
