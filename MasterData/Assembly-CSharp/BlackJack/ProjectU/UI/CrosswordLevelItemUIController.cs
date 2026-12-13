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

	public void UpdateItem(int _1)
	{
		m_levelId = _1;
		bool flag = !CrosswordUtil.IsLevelUnlock(_1);
		bool flag2 = GameStaticVar.gamePlayer._0024Jvd(m_levelId);
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (flag)
		{
			text = "Lock";
		}
		else
		{
			text = (flag2 ? "Finished" : "UnLock");
		}
		stateCtrl.SetToUIStateExtra(text);
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_Crossword, 0, out var _2);
		m_redMark.SetActiveSafely(!flag && (_2 == null || !_2.Contains(m_levelId)));
		if (flag)
		{
			if (CrosswordUtil.GetLevelUnlockDateTime(_1) != DateTime.MaxValue)
			{
				m_unlockText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_XiYouBossChallengeUnlockTip), (CrosswordUtil.GetLevelUnlockDateTime(_1) - GameStaticVar.playerContext.GetCurrServerTime()).Days + 1));
			}
			else
			{
				m_unlockText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnchartedActivityEnded));
			}
		}
	}

	private void OnButtonClick(UIControllerBase _1)
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_levelId);
		}
	}
}
