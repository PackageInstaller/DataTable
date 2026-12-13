using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HallRestUIController : UIControllerBase
{
	private SouShenDayPeriod m_souShenPerioid;

	private List<HallRestUIItemController> m_restCtrls = new List<HallRestUIItemController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/MiddleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_middleGroup;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_confirmCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/MiddleGroup/FixedGroup/Morning", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_morning;

	[AutoBind("./Detail/MiddleGroup/FixedGroup/Noon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_noon;

	[AutoBind("./Detail/MiddleGroup/FixedGroup/Evening", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_evening;

	[AutoBind("./Detail/MiddleGroup/FixedGroup/Midnight", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_midnight;

	[AutoBind("./Detail/MiddleGroup/ChooseGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_chooseGroup;

	[AutoBind("./Detail/MiddleGroup/ChooseGroup/PointerRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_pointerRoot;

	[AutoBind("./Detail/MiddleGroup/MiddleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_middleText;

	public SouShenDayPeriod DayPeriod => m_souShenPerioid;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
		if (GameStaticVar.gamePlayer._0024vee() == null)
		{
			Debug.LogError("In UpdatePanel, get conf error ~~~~!!!");
		}
		if (m_souShenPerioid == SouShenDayPeriod.SouShenDayPeriod_Unknow && GameStaticVar.gamePlayer._0024vee() != null)
		{
			m_souShenPerioid = GameStaticVar.gamePlayer._0024vee().DLCTime.DayPeriod;
		}
		ShowList();
		m_pointerRoot.SetToUIStateExtra("Common");
		SetChooseGroup(m_souShenPerioid);
		UpdateConfirmState();
	}

	private void UpdateConfirmState()
	{
		SouShenDayPeriod souShenDayPeriod = m_souShenPerioid;
		if (GameStaticVar.gamePlayer._0024vee() != null)
		{
			souShenDayPeriod = GameStaticVar.gamePlayer._0024vee().DLCTime.DayPeriod;
		}
		m_confirmCtrl.SetToUIStateExtra((m_souShenPerioid == souShenDayPeriod) ? "Grey" : "Normal");
	}

	private void SetChooseGroup(SouShenDayPeriod _1)
	{
		switch (_1)
		{
		case SouShenDayPeriod.SouShenDayPeriod_Morning:
			m_chooseGroup.SetToUIStateExtra("ChooseMorning");
			m_middleText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_ShouShenTip1);
			break;
		case SouShenDayPeriod.SouShenDayPeriod_Noon:
			m_chooseGroup.SetToUIStateExtra("ChooseNoon");
			m_middleText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_ShouShenTip2);
			break;
		case SouShenDayPeriod.SouShenDayPeriod_Evening:
			m_chooseGroup.SetToUIStateExtra("ChooseEvening");
			m_middleText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_ShouShenTip3);
			break;
		case SouShenDayPeriod.SouShenDayPeriod_MidNight:
			m_chooseGroup.SetToUIStateExtra("ChooseMidnight");
			m_middleText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_ShouShenTip4);
			break;
		}
	}

	public void CleanCache()
	{
		m_souShenPerioid = SouShenDayPeriod.SouShenDayPeriod_Unknow;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		AddCtrl(m_morning.gameObject);
		AddCtrl(m_noon.gameObject);
		AddCtrl(m_evening.gameObject);
		AddCtrl(m_midnight.gameObject);
	}

	private void AddCtrl(GameObject _1)
	{
		HallRestUIItemController hallRestUIItemController = GameObjectUtility.AddControllerToGameObject<HallRestUIItemController>(_1);
		hallRestUIItemController.EventOnClick += CtrlOnEventOnClick;
		m_restCtrls.Add(hallRestUIItemController);
	}

	private void ShowList()
	{
		List<SouShenDayPeriod> list = new List<SouShenDayPeriod>
		{
			SouShenDayPeriod.SouShenDayPeriod_Morning,
			SouShenDayPeriod.SouShenDayPeriod_Noon,
			SouShenDayPeriod.SouShenDayPeriod_Evening,
			SouShenDayPeriod.SouShenDayPeriod_MidNight
		};
		for (int i = 0; i < list.Count; i++)
		{
			m_restCtrls.get_Item(i).ShowItem(list.get_Item(i));
		}
	}

	private void CtrlOnEventOnClick(SouShenDayPeriod _1)
	{
		m_souShenPerioid = _1;
		m_pointerRoot.SetToUIStateExtra("Choose");
		SetChooseGroup(m_souShenPerioid);
		UpdateConfirmState();
	}
}
