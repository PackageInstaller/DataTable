using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WangZhiYuanLevelUpUIController : UIControllerBase
{
	public enum LevelUpStage
	{
		Stage1ToStage2,
		Stage2ToStateEndless
	}

	public Action ActionOnBgBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBackBtn;

	[AutoBind("./Detail/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/LevelGroup/Before/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_beforeStageText;

	[AutoBind("./Detail/LevelGroup/After/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_afterStageText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bgBackBtn.AddClickListener(OnBgBackBtnClick);
		m_backBtn.AddClickListener(OnBgBackBtnClick);
	}

	public void ShowUI(LevelUpStage p1)
	{
		switch (p1)
		{
		case LevelUpStage.Stage1ToStage2:
			m_beforeStageText.SetTextSafely(StringTableId.StringTableId_WangZhiYuanStage1.GetString());
			m_afterStageText.SetTextSafely(StringTableId.StringTableId_WangZhiYuanStage2.GetString());
			break;
		case LevelUpStage.Stage2ToStateEndless:
			m_beforeStageText.SetTextSafely(StringTableId.StringTableId_WangZhiYuanStage2.GetString());
			m_afterStageText.SetTextSafely(StringTableId.StringTableId_WangZhiYuanEndless.GetString());
			break;
		}
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	private void OnBgBackBtnClick()
	{
		if (ActionOnBgBtnClick != null)
		{
			ActionOnBgBtnClick();
		}
	}
}
