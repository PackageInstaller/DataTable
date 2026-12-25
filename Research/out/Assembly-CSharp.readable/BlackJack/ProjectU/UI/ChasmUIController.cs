using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.Comp.Client;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChasmUIController : UIControllerBase
{
	private ChasmNoticeUIController m_noticeCtrl;

	private List<ChasmNodeBaseUIController> m_nodeCtrls = new List<ChasmNodeBaseUIController>();

	private List<UIPlayingEffectInfo> m_tempEffects = new List<UIPlayingEffectInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./TopRoot/SubmitButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_submitBtn;

	[AutoBind("./TopRoot/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_slider;

	[AutoBind("./TopRoot/PercentText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_percentTxt;

	[AutoBind("./TopRoot/ProgressFrameImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dotParent;

	[AutoBind("./TopRoot/TopTipsGroup /ItemGroup/JewelIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./TimeTipsGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./MidRoot/Map1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_map;

	[AutoBind("./MidRoot/Map2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_information1;

	[AutoBind("./MidRoot/Map4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_information2;

	[AutoBind("./MidRoot/Map5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_information3;

	[AutoBind("./MidRoot/Map3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_boss;

	public event Action<ConfigDataChasmNodeInfo> EventOnInformationNodeBtnClick;

	public event Action<ConfigDataChasmNodeInfo> EventOnBossInfoNodeBtnClick;

	public event Action EventOnMapBtnClick;

	public event Action EventOnSubmitBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		ChasmNodeBaseUIController chasmNodeBaseUIController = null;
		for (int i = 0; i < m_dotParent.transform.childCount; i++)
		{
			chasmNodeBaseUIController = m_dotParent.transform.GetChild(i).gameObject.AddComponent<ChasmDotUIController>();
			chasmNodeBaseUIController.Init(ENChasmNodeType.Dot, i);
			m_nodeCtrls.Add(chasmNodeBaseUIController);
		}
		chasmNodeBaseUIController = m_map.AddComponent<ChasmMapInfoUIController>();
		chasmNodeBaseUIController.Init(ENChasmNodeType.Map, -1, OnNodeBtnClick);
		m_nodeCtrls.Add(chasmNodeBaseUIController);
		chasmNodeBaseUIController = m_boss.AddComponent<ChasmBossInfoUIController>();
		chasmNodeBaseUIController.Init(ENChasmNodeType.Boss, 0, OnNodeBtnClick);
		m_nodeCtrls.Add(chasmNodeBaseUIController);
		GameObject[] array = new GameObject[3] { m_information1, m_information2, m_information3 };
		for (int j = 0; j < array.Length; j++)
		{
			chasmNodeBaseUIController = array[j].AddComponent<ChasmInformationUIController>();
			chasmNodeBaseUIController.Init(ENChasmNodeType.Information, j, OnNodeBtnClick);
			m_nodeCtrls.Add(chasmNodeBaseUIController);
		}
		m_noticeCtrl = gameObject.AddComponent<ChasmNoticeUIController>();
		m_submitBtn.onClick.AddListener(OnSubmitBtnClick);
	}

	public void UpdateView()
	{
		for (int i = 0; i < m_nodeCtrls.Count; i++)
		{
			m_nodeCtrls.get_Item(i).UpdateNode();
		}
		SerialPlayDotOpenEffect();
		m_noticeCtrl.UpdateNotice();
		ConfigDataItemInfo itemConfig = ChasmUIUtil.GetItemConfig();
		m_iconImage.sprite = ((itemConfig != null) ? AssetUtility.GetSprite(itemConfig.ItemIcon) : m_iconImage.sprite);
		IGlobalEventOfChasm chasm = ChasmUIUtil.GetChasm();
		m_slider.value = ((chasm != null) ? ((float)chasm._0024BId() / 100f) : 0f);
		m_percentTxt.text = ((chasm != null) ? (chasm._0024BId() + "%") : "0%");
		if (chasm != null)
		{
			DateTime dateTime = chasm._0024CId();
			DateTime dateTime2 = chasm._0024dId();
			string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day);
			string arg = string.Format(text + " {2:D2}:{3:D2}", dateTime.Month, dateTime.Day, dateTime.TimeOfDay.Hours, dateTime.TimeOfDay.Minutes);
			string arg2 = string.Format(text + " {2:D2}:{3:D2}", dateTime2.Month, dateTime2.Day, dateTime2.TimeOfDay.Hours, dateTime2.TimeOfDay.Minutes);
			m_timeTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityTime), arg, arg2);
		}
	}

	public CommonUIStateEffectProcess CreateShowEffect()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_stateCtrl, "Show", p3: false, p4: true));
	}

	private void SerialPlayDotOpenEffect()
	{
		m_tempEffects.Clear();
		for (int i = 0; i < m_nodeCtrls.Count; i++)
		{
			if (m_nodeCtrls.get_Item(i) is ChasmDotUIController)
			{
				(m_nodeCtrls.get_Item(i) as ChasmDotUIController).NeedPlayCompleteEffect();
			}
		}
		if (m_tempEffects.Count >= 1)
		{
			UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, m_tempEffects.ToArray()).Start();
		}
	}

	private void OnNodeBtnClick(ENChasmNodeType p1, ConfigDataChasmNodeInfo p2)
	{
		if (p1 == ENChasmNodeType.Map && EventOnMapBtnClick != null)
		{
			EventOnMapBtnClick();
		}
		else if (p1 == ENChasmNodeType.Boss && EventOnBossInfoNodeBtnClick != null)
		{
			EventOnBossInfoNodeBtnClick(p2);
		}
		else if (p1 == ENChasmNodeType.Information && EventOnInformationNodeBtnClick != null)
		{
			EventOnInformationNodeBtnClick(p2);
		}
	}

	private void OnSubmitBtnClick()
	{
		if (EventOnSubmitBtnClick != null)
		{
			EventOnSubmitBtnClick();
		}
	}
}
