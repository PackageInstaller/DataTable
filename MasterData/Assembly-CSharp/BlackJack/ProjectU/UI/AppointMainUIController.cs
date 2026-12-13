using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AppointMainUIController : UIControllerBase
{
	private Dictionary<AppointType, AppointUnitInfo> m_dicInfos = new Dictionary<AppointType, AppointUnitInfo>();

	private GameObjectPool<AppointMainItemUICtrl> m_ctrls = new GameObjectPool<AppointMainItemUICtrl>();

	public AppointTitleUIController m_currencyUICtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ContentGroup/CountsGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_countsGroup;

	[AutoBind("./ContentGroup/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detail;

	[AutoBind("./ContentGroup/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./ContentGroup/Detail/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./ContentGroup/Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_content;

	[AutoBind("./ContentGroup/Detail/ScrollView/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_itemGroup;

	[AutoBind("./ContentGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_contentGroup;

	[AutoBind("./ContentGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./ContentGroup/CountsGroup/High", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_high;

	[AutoBind("./ContentGroup/CountsGroup/High/ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_highClickButton;

	[AutoBind("./ContentGroup/CountsGroup/High/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_highText;

	[AutoBind("./ContentGroup/CountsGroup/High/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_highAddButton;

	public event Action<ConfigDataAppointInfo> EventOnGoToAction;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
		ShowList();
		ShowTitle();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_explainButton.onClick.AddListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Appoint);
		});
		m_currencyUICtrl = GameObjectUtility.AddControllerToGameObject<AppointTitleUIController>(m_contentGroup.gameObject);
		m_ctrls.Setup(m_itemGroup.gameObject, m_content);
		m_itemGroup.SetActiveSafely(_1: false);
	}

	private void ShowTitle()
	{
		m_currencyUICtrl.ShowTitle();
	}

	private void ShowList()
	{
		m_ctrls.Deactive();
		foreach (KeyValuePair<int, ConfigDataAppointInfo> item in ConfigDataLoader.Instance.GetAllConfigDataAppointInfo())
		{
			AppointUnitInfo appointUnitInfo = AppointUtils.GetAppointUnitInfo(item.Value);
			if (m_dicInfos.ContainsKey(item.Value.AppointType))
			{
				if (appointUnitInfo.m_isComplete)
				{
					AppointUnitInfo appointUnitInfo2 = m_dicInfos.get_Item(item.Value.AppointType);
					if (appointUnitInfo.m_config.Level > appointUnitInfo2.m_config.Level)
					{
						m_dicInfos.set_Item(item.Value.AppointType, appointUnitInfo);
					}
				}
			}
			else
			{
				m_dicInfos.Add(item.Value.AppointType, appointUnitInfo);
			}
		}
		_ = new AppointType[7]
		{
			AppointType.AppointType_InnerPowerPoint,
			AppointType.AppointType_Weapon,
			AppointType.AppointType_CharacterEquip1,
			AppointType.AppointType_CharacterEquip2,
			AppointType.AppointType_Soul,
			AppointType.AppointType_Astrolabe,
			AppointType.AppointType_Exp
		};
		foreach (int value in Enum.GetValues(typeof(AppointType)))
		{
			if (value == 0)
			{
				continue;
			}
			AppointType key = (AppointType)value;
			if (m_dicInfos.ContainsKey(key))
			{
				bool  = false;
				AppointUnitInfo appointUnitInfo3 = m_dicInfos.get_Item(key);
				AppointMainItemUICtrl appointMainItemUICtrl = m_ctrls.Allocate(out );
				if ()
				{
					appointMainItemUICtrl.EventOnGoToAction += OnEventOnGoToAction;
				}
				appointMainItemUICtrl.ShowItem(appointUnitInfo3);
			}
		}
	}

	private void OnEventOnGoToAction(AppointMainItemUICtrl _1)
	{
		if (_1.m_appointInfo.m_isComplete && EventOnGoToAction != null)
		{
			EventOnGoToAction(_1.m_appointInfo.m_config);
		}
	}
}
