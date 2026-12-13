using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenYanYiPlotMainUIChapterItemController : UIControllerBase
{
	private FengShenYanYiPlotMainUIController m_owner;

	private int m_chapterNum;

	private bool m_isCompleted;

	private ILBOperationalActivityBase m_activityInfo;

	private ConfigDataUnrealSeaInfo m_unrealSeaInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./LightText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lightText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIStateController.SetToUIStateExtra("Common", true);
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public void UpdateView(FengShenYanYiPlotMainUIController _1, ConfigDataUnrealSeaInfo _1, int _1)
	{
		m_owner = _1;
		m_chapterNum = _1;
		m_unrealSeaInfo = _1;
		SetChapterText(ConfigDataUtils._0024kGb(_1.NameStrKey));
		ConfigDataUnrealSeaLevelInfo unrealSeaLevelInfo = FengShenYanYiPlotUtil.GetUnrealSeaLevelInfo(_1.ID);
		m_isCompleted = GameStaticVar.gamePlayer._0024WTD(unrealSeaLevelInfo.ID);
		ILBOperationalActivityBase iLBOperationalActivityBase = (m_activityInfo = FengShenYanYiPlotUtil.GetActivityInfo());
		if (GameStaticVar.gamePlayer._0024yTD(iLBOperationalActivityBase._0024dCe(), _1.ID, out var _))
		{
			SetChapterUIState("Common");
		}
		else
		{
			SetChapterUIState("Lock");
		}
	}

	public void SetChapterText(string _1)
	{
		m_text.text = _1;
		m_lightText.text = _1;
	}

	public bool IsUnlock(bool _1 = false)
	{
		bool flag = GameStaticVar.gamePlayer._0024yTD(m_activityInfo._0024dCe(), m_unrealSeaInfo.ID, out var _2);
		if (!flag & _1)
		{
			if (_2 == 7310)
			{
				DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
				DateTime dateTime = m_activityInfo._0024FCe();
				if (m_unrealSeaInfo.DaysSinceFuncOpen > 0)
				{
					DateTime dateTime2 = dateTime.AddDays(m_unrealSeaInfo.DaysSinceFuncOpen);
					TipWindowUITask.ShowTipWindow(string.Format(arg0: (int)Math.Ceiling(GameStaticVar.gamePlayer._0024fDD(dateTime2).Subtract(currServerTime).TotalDays), format: ConfigDataUtils._0024KGb(StringTableId.StringTableId_ActivityUnLockAfterDays)));
					return flag;
				}
			}
			else
			{
				TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			}
		}
		return flag;
	}

	public bool IsComplete()
	{
		return m_isCompleted;
	}

	public void SetChapterUIState(string _1)
	{
		m_mainUIStateController.SetToUIStateExtra(_1, true);
	}

	private void OnButtonClick(UIControllerBase _1)
	{
		if (IsUnlock(_1: true) && m_owner != null)
		{
			m_owner.ChooseChapter(m_chapterNum, _1: true);
		}
	}
}
