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

public class AppointBorrowUIController : UIControllerBase
{
	private AppointInfo m_appointInfo;

	private List<AppointBorrowItemCtrl> m_itemCtrls = new List<AppointBorrowItemCtrl>();

	public AppointTitleUIController m_currencyUICtrl;

	public Action<AppointBorrowItemCtrl> EventOnItemClick;

	public Action<AppointBorrowItemCtrl> EventOnBorrowCb;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Content/BJGroup/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleGroup;

	[AutoBind("./BlackBGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGImage;

	[AutoBind("./Content/NumberGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_numberGroup;

	[AutoBind("./Content/NumberGroup/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numberGroupText;

	[AutoBind("./Content/BorrowGroup/Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_group;

	[AutoBind("./Content/BorrowGroup/Group/LighthasmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_lighthasmButton;

	[AutoBind("./Content/BJGroup/TitleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./Content/FishGroup/Number/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_hasCountText;

	[AutoBind("./Content/FishGroup/Fish/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_FishText;

	[AutoBind("./Content/FishGroup/PasteButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_pasteButton;

	[AutoBind("./Content/BJGroup/TitleGroup/CountsGroup/High/Text2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_highText;

	[AutoBind("./Content/NumberGroup/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_curTDailyRemainText;

	[AutoBind("./Content/BJGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_borrowText;

	[AutoBind("./Content/StrengthGroup/Number/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_foodBoxEnergyText;

	[AutoBind("./Content/StrengthGroup/Icon/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_foodBox2AppointEnergyText;

	[AutoBind("./Content/StrengthGroup/PasteButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_foodBoxAllocateBtn;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(AppointInfo p1)
	{
		m_appointInfo = p1;
		ShowTitle();
		ShowList();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyUICtrl = GameObjectUtility.AddControllerToGameObject<AppointTitleUIController>(m_titleGroup);
		for (int i = 0; i < m_group.transform.childCount; i++)
		{
			Transform child = m_group.transform.GetChild(i);
			UnchartedTrainItemConfig component = child.GetComponent<UnchartedTrainItemConfig>();
			if (component != null)
			{
				AppointBorrowItemCtrl appointBorrowItemCtrl = GameObjectUtility.AddControllerToGameObject<AppointBorrowItemCtrl>(child.gameObject);
				m_itemCtrls.Add(appointBorrowItemCtrl);
				ConfigDataSecretsInfo secretsInfo = GetSecretsInfo(component.copyType);
				appointBorrowItemCtrl.SetCopyInfo(secretsInfo);
				appointBorrowItemCtrl.EventOnItemClick = (Action<AppointBorrowItemCtrl>)Delegate.Combine(appointBorrowItemCtrl.EventOnItemClick, new Action<AppointBorrowItemCtrl>(OnItemClick));
				appointBorrowItemCtrl.EventOnBorrowCb = (Action<AppointBorrowItemCtrl>)Delegate.Combine(appointBorrowItemCtrl.EventOnBorrowCb, new Action<AppointBorrowItemCtrl>(OnBorrowClick));
			}
		}
		m_explainButton.onClick.AddListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_AppointDailyReward);
		});
	}

	private void OnItemClick(AppointBorrowItemCtrl p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(p1);
		}
	}

	private void OnBorrowClick(AppointBorrowItemCtrl p1)
	{
		if (EventOnBorrowCb != null)
		{
			EventOnBorrowCb(p1);
		}
	}

	private ConfigDataSecretsInfo GetSecretsInfo(SecretsCopyType p1)
	{
		foreach (KeyValuePair<int, ConfigDataSecretsInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSecretsInfo())
		{
			if (item.Value.CopyType == p1)
			{
				return item.Value;
			}
		}
		return null;
	}

	private ConfigDataAppointInfo GetAppointConf(SecretsCopyType p1)
	{
		GameFunctionType gameFunctionType = UnchartedUIUtility.AdaptGameFunctionType(p1);
		foreach (KeyValuePair<int, ConfigDataAppointInfo> item in ConfigDataLoader.Instance.GetAllConfigDataAppointInfo())
		{
			if (item.Value.FunctionType == gameFunctionType)
			{
				return item.Value;
			}
		}
		return null;
	}

	private void ShowList()
	{
		foreach (AppointBorrowItemCtrl itemCtrl in m_itemCtrls)
		{
			ConfigDataSecretsInfo secretConf = itemCtrl.SecretConf;
			ConfigDataAppointInfo appointConf = GetAppointConf(secretConf.CopyType);
			itemCtrl.ShowItem(appointConf);
		}
	}

	private void ShowTitle()
	{
		m_currencyUICtrl.ShowTitle();
		int p = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_EngeryFishItemId);
		int num = GameStaticVar.gamePlayer._0024Sud(p, ItemType.ItemType_Item);
		m_hasCountText.text = num.ToString();
		m_FishText.text = GameStaticVar.gamePlayer._0024dud().ToString();
		m_foodBoxEnergyText.SetTextSafely(GameStaticVar.gamePlayer._0024bJD());
		m_foodBox2AppointEnergyText.SetTextSafely(GameStaticVar.gamePlayer._0024Dud());
		int p2 = 0;
		AppointUtils.GetAppointTotalCount(out var p3, out p2);
		m_curTDailyRemainText.text = p3 + "/" + p2;
		AppointUtils.GetTotalCount(out p3, out p2);
		m_highText.text = p3 + "/" + p2;
		MonthCard monthCard = GameStaticVar.gamePlayer._0024cAe(2);
		if (monthCard != null)
		{
			m_borrowText.SetActiveSafely(monthCard.ExpiredTime >= GameStaticVar.playerContext.GetCurrServerTime());
		}
		else
		{
			m_borrowText.SetActiveSafely(p2: false);
		}
	}
}
