using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultPeakArenaHotScrollUIController : UIControllerBase
{
	[AutoBind("./ExpGroup/AddExp", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_addExp;

	[AutoBind("./Exp", AutoBindAttribute.InitState.NotInit, false)]
	private FillAmountController m_fillCtrl;

	public Action actionOnLevelUp;

	public Action actionOnEnd;

	private bool m_isLevelUp;

	private int m_preGrade;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_fillCtrl.funcOnGetMaxValue = OnGetMaxValue;
		m_fillCtrl.actionOnIdChanged = OnLevelChanged;
		m_fillCtrl.actionOnEnd = OnFillEnd;
	}

	public void Ready(int p1, int p2, int p3, int p4, bool p5)
	{
		m_preGrade = p1;
		m_addExp.text = p4.ToString();
		m_fillCtrl.Ready(0, p2, p5 ? 1 : 0, p3, (!p5) ? 1 : 2);
	}

	public void Play()
	{
		m_fillCtrl.Play(0.5f);
	}

	public void Resume()
	{
		m_fillCtrl.Resume();
	}

	private void OnLevelChanged(bool p1)
	{
		m_isLevelUp = true;
		if (actionOnLevelUp != null)
		{
			actionOnLevelUp();
		}
	}

	private int OnGetMaxValue(int p1)
	{
		int num = m_preGrade;
		if (m_isLevelUp)
		{
			num++;
		}
		return ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(num)?.HotScoreRange ?? 0;
	}

	private void OnFillEnd()
	{
		NotifyEnd();
	}

	private void NotifyEnd()
	{
		if (actionOnEnd != null)
		{
			actionOnEnd();
		}
	}
}
