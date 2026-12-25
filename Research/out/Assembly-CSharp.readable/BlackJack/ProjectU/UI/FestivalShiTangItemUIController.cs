using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FestivalShiTangItemUIController : UIControllerBase
{
	private int m_settingId;

	public Action<FestivalShiTangItemUIController> OnLevelItemClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./TitText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./Time/Text ", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	public ConfigDataUnrealSeaInfo SeaInfoCnf { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.OnClick.AddListener(() =>
		{
			if (OnLevelItemClick != null)
			{
				OnLevelItemClick(this);
			}
		});
	}

	public void UpdateLevel(int p1, ConfigDataUnrealSeaInfo p2)
	{
		m_settingId = p1;
		SeaInfoCnf = p2;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p1);
		if (p2 == null || configDataUnrealSeaSetting == null)
		{
			return;
		}
		int p3 = 0;
		bool flag = GameStaticVar.gamePlayer._0024Rae(configDataUnrealSeaSetting.ActivityID, p2.ID, out p3);
		string p4 = (GameStaticVar.gamePlayer._0024Qae(p2.ID) ? "Finished" : "Normal");
		if (!flag)
		{
			p4 = ((p3 == 7310) ? "TimeLimit" : "Lock");
			if (p3 == 7310)
			{
				DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
				DateTime p5 = GameStaticVar.gamePlayer._0024XZD(configDataUnrealSeaSetting.ActivityID)._0024Gke().AddDays(SeaInfoCnf.DaysSinceFuncOpen);
				int num = (int)Math.Ceiling(GameStaticVar.gamePlayer._0024FJD(p5).Subtract(currServerTime).TotalDays);
				string p6 = string.Format(StringTableId.StringTableId_TianDiZhanJiChallengeTimeLocked.GetString(), num);
				m_timeTxt.SetTextSafely(p6);
			}
		}
		m_mainStateController.SetToUIStateExtra(p4);
		ConfigDataFestiveShiTang configDataFestiveShiTang = ConfigDataLoader.Instance.GetConfigDataFestiveShiTang(p2.ID);
		m_titleTxt.SetTextSafely(configDataFestiveShiTang.Name);
	}

	public void SetSelected(bool p1)
	{
		m_selectController.SetToUIStateExtra(p1 ? "Select" : "Normal");
	}
}
