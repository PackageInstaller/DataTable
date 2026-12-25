using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultPeakArenaBo3PlayerUIController : UIControllerBase
{
	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_charImage;

	[AutoBind("./WinOrLose", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_winOrLose;

	[AutoBind("./WinOrLose", AutoBindAttribute.InitState.NotInit, false)]
	private TweenScale m_delayTween;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./Round1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_round1State;

	[AutoBind("./Round2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_round2State;

	private int m_curWinCount;

	private int m_tarWinCount;

	private List<CommonUIStateController> m_roundStateList = new List<CommonUIStateController>();

	private Timer m_timer = new Timer();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_roundStateList.Add(m_round1State);
		m_roundStateList.Add(m_round2State);
	}

	public void UpdateView(BattleResultPlayerInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		m_winOrLose.SetToUIStateExtra(p1.isWin ? "Win" : "Lose");
		m_nameText.text = p1.name;
		m_levelText.text = p1.level.ToString();
		m_charImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(p1.headIcon, p1.battleShowIcon));
		int num = (m_tarWinCount = Mathf.Min(m_roundStateList.Count, p1.winCount));
		if (p1.isWin)
		{
			m_curWinCount = Mathf.Max(num - 1, 0);
		}
		else
		{
			m_curWinCount = num;
		}
		for (int i = 0; i < m_roundStateList.Count; i++)
		{
			CommonUIStateController commonUIStateController = m_roundStateList.get_Item(i);
			if (!(commonUIStateController == null))
			{
				commonUIStateController.SetToUIStateExtra((i < m_curWinCount) ? "Active" : "Inactive", p2: true);
			}
		}
		if (m_curWinCount != m_tarWinCount)
		{
			if (m_delayTween != null)
			{
				m_delayTween.AddFinishAction(OnPlayRoundUp);
			}
			else
			{
				OnPlayRoundUp();
			}
		}
	}

	private void OnPlayRoundUp()
	{
		for (int i = m_curWinCount; i < m_tarWinCount; i++)
		{
			CommonUIStateController commonUIStateController = m_roundStateList.get_Item(i);
			if (!(commonUIStateController == null))
			{
				commonUIStateController.SetToUIStateExtra("Active");
			}
		}
	}

	private void Update()
	{
		m_timer.Tick(Time.deltaTime);
	}
}
