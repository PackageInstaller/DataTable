using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CrosswordLevelItemUIController : UIControllerBase
{
	private int m_levelId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./BookImage/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redMark;

	[AutoBind("./BookImage/Lock/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockText;

	public event Action<int> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public void UpdateItem(int p1)
	{
		m_levelId = p1;
		bool flag = !CrosswordUtil.IsLevelUnlock(p1);
		bool flag2 = GameStaticVar.gamePlayer._0024Lwd(m_levelId);
		CommonUIStateController stateCtrl = m_stateCtrl;
		string p2;
		if (flag)
		{
			p2 = "Lock";
		}
		else
		{
			p2 = (flag2 ? "Finished" : "UnLock");
		}
		stateCtrl.SetToUIStateExtra(p2);
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_Crossword, 0, out var p3);
		m_redMark.SetActiveSafely(!flag && (p3 == null || !p3.Contains(m_levelId)));
		if (flag)
		{
			if (CrosswordUtil.GetLevelUnlockDateTime(p1) != DateTime.MaxValue)
			{
				m_unlockText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XiYouBossChallengeUnlockTip), (CrosswordUtil.GetLevelUnlockDateTime(p1) - GameStaticVar.playerContext.GetCurrServerTime()).Days + 1));
			}
			else
			{
				m_unlockText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityEnded));
			}
		}
	}

	private void OnButtonClick(UIControllerBase p1)
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_levelId);
		}
	}
}
