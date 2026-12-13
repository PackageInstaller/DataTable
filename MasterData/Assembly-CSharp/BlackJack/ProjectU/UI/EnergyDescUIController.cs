using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EnergyDescUIController : UIControllerBase
{
	private Coroutine m_curCoroutine;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController StateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx CloseBtn;

	[AutoBind("./DescPanel/NowTime/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text NowTime;

	[AutoBind("./DescPanel/RecoverTime/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text RecoverTime;

	[AutoBind("./DescPanel/AllRecoverTime/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text AllRecoverTime;

	[AutoBind("./DescPanel/FoodBoxEnergy/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_foodBoxEnergyText;

	public event Action EventOnClose;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CloseBtn.PressedAudioName = "UI_General_EmptyClick_0";
		SetButtonClickListener("CloseBtn", OnCloseBtnClick);
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
		if (m_curCoroutine != null)
		{
			StopCoroutine(m_curCoroutine);
		}
		m_curCoroutine = null;
	}

	private IEnumerator UpdateViewEverySecond()
	{
		while (true)
		{
			GamePlayer gamePlayer = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer as GamePlayer;
			DateTime dateTime = gamePlayer._0024NTd();
			DateTime dateTime2 = gamePlayer._0024yID();
			int num = gamePlayer._0024YiD();
			int num2 = gamePlayer._0024aID();
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_EnergyRegainTimeInterval);
			int num3 = Math.Max(num2 - num - 1, 0);
			DateTime dateTime3 = dateTime2.AddSeconds(configDataConfigableConstInt * num3);
			NowTime.text = UIUtility.DateTimeHoursString(dateTime);
			RecoverTime.text = ((dateTime2 > dateTime && num < num2) ? UIUtility.TimeSpanToStringDay2(dateTime2 - dateTime) : "00:00:00");
			AllRecoverTime.text = ((dateTime3 > dateTime && num < num2) ? UIUtility.TimeSpanToStringDay2(dateTime3 - dateTime) : "00:00:00");
			string text = $"{gamePlayer._0024ziD()}/{gamePlayer._0024AID()}";
			m_foodBoxEnergyText.SetTextSafely(text);
			yield return new WaitForSeconds(1f);
		}
	}

	public void UpdateView()
	{
		StateCtrl.SetToUIStateExtra("Show");
		if (m_curCoroutine != null)
		{
			StopCoroutine(m_curCoroutine);
		}
		m_curCoroutine = StartCoroutine(UpdateViewEverySecond());
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(StateCtrl, "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}
}
