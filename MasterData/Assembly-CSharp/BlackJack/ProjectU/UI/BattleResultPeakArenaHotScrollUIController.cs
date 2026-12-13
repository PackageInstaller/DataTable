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

	public void Ready(int _1, int _1, int _1, int _1, bool _1)
	{
		m_preGrade = _1;
		m_addExp.text = _1.ToString();
		m_fillCtrl.Ready(0, _1, _1 ? 1 : 0, _1, (!_1) ? 1 : 2);
	}

	public void Play()
	{
		m_fillCtrl.Play(0.5f);
	}

	public void Resume()
	{
		m_fillCtrl.Resume();
	}

	private void OnLevelChanged(bool _1)
	{
		m_isLevelUp = true;
		if (actionOnLevelUp != null)
		{
			actionOnLevelUp();
		}
	}

	private int OnGetMaxValue(int _1)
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
