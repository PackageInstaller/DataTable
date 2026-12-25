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
		m_mainUIStateController.SetToUIStateExtra("Common", p2: true);
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public void UpdateView(FengShenYanYiPlotMainUIController p1, ConfigDataUnrealSeaInfo p2, int p3)
	{
		m_owner = p1;
		m_chapterNum = p3;
		m_unrealSeaInfo = p2;
		SetChapterText(ConfigDataUtils._0024Shb(p2.NameStrKey));
		ConfigDataUnrealSeaLevelInfo unrealSeaLevelInfo = FengShenYanYiPlotUtil.GetUnrealSeaLevelInfo(p2.ID);
		m_isCompleted = GameStaticVar.gamePlayer._0024qae(unrealSeaLevelInfo.ID);
		ILBOperationalActivityBase iLBOperationalActivityBase = (m_activityInfo = FengShenYanYiPlotUtil.GetActivityInfo());
		if (GameStaticVar.gamePlayer._0024Rae(iLBOperationalActivityBase._0024eke(), p2.ID, out var _))
		{
			SetChapterUIState("Common");
		}
		else
		{
			SetChapterUIState("Lock");
		}
	}

	public void SetChapterText(string p1)
	{
		m_text.text = p1;
		m_lightText.text = p1;
	}

	public bool IsUnlock(bool p1 = false)
	{
		bool flag = GameStaticVar.gamePlayer._0024Rae(m_activityInfo._0024eke(), m_unrealSeaInfo.ID, out var p2);
		if (!flag & p1)
		{
			if (p2 == 7310)
			{
				DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
				DateTime dateTime = m_activityInfo._0024Gke();
				if (m_unrealSeaInfo.DaysSinceFuncOpen > 0)
				{
					DateTime p3 = dateTime.AddDays(m_unrealSeaInfo.DaysSinceFuncOpen);
					TipWindowUITask.ShowTipWindow(string.Format(arg0: (int)Math.Ceiling(GameStaticVar.gamePlayer._0024FJD(p3).Subtract(currServerTime).TotalDays), format: ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterDays)));
					return flag;
				}
			}
			else
			{
				TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			}
		}
		return flag;
	}

	public bool IsComplete()
	{
		return m_isCompleted;
	}

	public void SetChapterUIState(string p1)
	{
		m_mainUIStateController.SetToUIStateExtra(p1, p2: true);
	}

	private void OnButtonClick(UIControllerBase p1)
	{
		if (IsUnlock(p1: true) && m_owner != null)
		{
			m_owner.ChooseChapter(m_chapterNum, p2: true);
		}
	}
}
