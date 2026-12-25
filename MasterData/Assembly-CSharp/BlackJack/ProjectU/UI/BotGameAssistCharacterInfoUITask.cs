using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistCharacterInfoUITask(string p1) : UITask(typeof(BotGameAssistCharacterInfoUITask).Name)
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

	public static void StartUITask(int p1, BotGameAssistUserInfo p2, int p3)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BotGameAssistCharacterInfoUITask).Name);
		uIIntentCustom.SetParam(ParamKey_EntryId, p1);
		uIIntentCustom.SetParam(ParamKey_UserInfo, p2);
		uIIntentCustom.SetParam(ParamKey_CharId, p3);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentCustom, null);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		UIIntentCustom customIntent = p1 as UIIntentCustom;
		if (customIntent == null)
		{
			return;
		}
		BotGameAssistUserInfo classParam = customIntent.GetClassParam<BotGameAssistUserInfo>(ParamKey_UserInfo);
		BotGameAssistCharQueryNetTask botGameAssistCharQueryNetTask = new BotGameAssistCharQueryNetTask(p2: customIntent.GetStructParam<int>(ParamKey_CharId), p1: classParam._0024egb());
		botGameAssistCharQueryNetTask.EventOnStop += (Task task) =>
		{
			BotGameAssistCharQueryNetTask botGameAssistCharQueryNetTask2 = task as BotGameAssistCharQueryNetTask;
			if (botGameAssistCharQueryNetTask2.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(botGameAssistCharQueryNetTask2.Result);
				if (p2 != null)
				{
					p2(obj: false);
				}
			}
			else
			{
				customIntent.SetParam(ParamKey_CharInstanceInfo, botGameAssistCharQueryNetTask2.CharInstanceInfo);
				if (p2 != null)
				{
					p2(obj: true);
				}
			}
		};
		botGameAssistCharQueryNetTask.Start();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameAssistMainUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
