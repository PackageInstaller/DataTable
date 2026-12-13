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

	public void UpdateLevel(int _1, ConfigDataUnrealSeaInfo _1)
	{
		m_settingId = _1;
		SeaInfoCnf = _1;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		if (_1 == null || configDataUnrealSeaSetting == null)
		{
			return;
		}
		int _2 = 0;
		bool flag = GameStaticVar.gamePlayer._0024yTD(configDataUnrealSeaSetting.ActivityID, _1.ID, out _2);
		string text = (GameStaticVar.gamePlayer._0024xTD(_1.ID) ? "Finished" : "Normal");
		if (!flag)
		{
			text = ((_2 == 7310) ? "TimeLimit" : "Lock");
			if (_2 == 7310)
			{
				DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
				DateTime dateTime = GameStaticVar.gamePlayer._0024eTD(configDataUnrealSeaSetting.ActivityID)._0024FCe().AddDays(SeaInfoCnf.DaysSinceFuncOpen);
				int num = (int)Math.Ceiling(GameStaticVar.gamePlayer._0024fDD(dateTime).Subtract(currServerTime).TotalDays);
				string text2 = string.Format(StringTableId.StringTableId_TianDiZhanJiChallengeTimeLocked.GetString(), num);
				m_timeTxt.SetTextSafely(text2);
			}
		}
		m_mainStateController.SetToUIStateExtra(text);
		ConfigDataFestiveShiTang configDataFestiveShiTang = ConfigDataLoader.Instance.GetConfigDataFestiveShiTang(_1.ID);
		m_titleTxt.SetTextSafely(configDataFestiveShiTang.Name);
	}

	public void SetSelected(bool _1)
	{
		m_selectController.SetToUIStateExtra(_1 ? "Select" : "Normal");
	}
}
