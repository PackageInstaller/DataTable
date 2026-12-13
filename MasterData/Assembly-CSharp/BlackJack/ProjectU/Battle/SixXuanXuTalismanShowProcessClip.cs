using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class SixXuanXuTalismanShowProcessClip : ActionProcessClip
{
	private int m_totalRateInfoCnt;

	private int m_curPlayIndex;

	private int m_currentFinalRate;

	private ActionProcessSixXuanXuTalismanShow m_talismanShowProcess;

	public void CombineOtherProcess(ActionProcess _1)
	{
		if (!(_1 is ActionProcessSixXuanXuTalismanShow actionProcessSixXuanXuTalismanShow) || !(m_actionProcess is ActionProcessSixXuanXuTalismanShow actionProcessSixXuanXuTalismanShow2))
		{
			return;
		}
		foreach (SixXuanXuTalismanRateInfo rateInfo in actionProcessSixXuanXuTalismanShow.m_talismanRateInfoList)
		{
			SixXuanXuTalismanRateInfo sixXuanXuTalismanRateInfo = actionProcessSixXuanXuTalismanShow2.m_talismanRateInfoList.Find((SixXuanXuTalismanRateInfo sixXuanXuTalismanRateInfo2) => sixXuanXuTalismanRateInfo2.m_talismanId == rateInfo.m_talismanId);
			if (sixXuanXuTalismanRateInfo != null)
			{
				sixXuanXuTalismanRateInfo.m_modifyDamageRate = Math.Max(sixXuanXuTalismanRateInfo.m_modifyDamageRate, rateInfo.m_modifyDamageRate);
			}
			else
			{
				actionProcessSixXuanXuTalismanShow2.m_talismanRateInfoList.Add(rateInfo);
			}
		}
		actionProcessSixXuanXuTalismanShow2.m_baseDamageRate = Math.Max(actionProcessSixXuanXuTalismanShow2.m_baseDamageRate, actionProcessSixXuanXuTalismanShow.m_baseDamageRate);
		actionProcessSixXuanXuTalismanShow2.m_finalDamageRate = Math.Max(actionProcessSixXuanXuTalismanShow2.m_finalDamageRate, actionProcessSixXuanXuTalismanShow.m_finalDamageRate);
	}

	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		m_talismanShowProcess = m_actionProcess as ActionProcessSixXuanXuTalismanShow;
		if (m_talismanShowProcess == null)
		{
			End();
			return;
		}
		if (m_talismanShowProcess.m_talismanRateInfoList.IsNullOrEmpty())
		{
			End();
			return;
		}
		if (BattleUITask.GetUITask() == null)
		{
			End();
			return;
		}
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		List<int> talismanIds = mainBattle._0024NYC();
		if (!talismanIds.IsNullOrEmpty())
		{
			m_talismanShowProcess.m_talismanRateInfoList.Sort((SixXuanXuTalismanRateInfo sixXuanXuTalismanRateInfo, SixXuanXuTalismanRateInfo sixXuanXuTalismanRateInfo2) => talismanIds.IndexOf(sixXuanXuTalismanRateInfo.m_talismanId).CompareTo(talismanIds.IndexOf(sixXuanXuTalismanRateInfo2.m_talismanId)));
		}
		m_totalRateInfoCnt = m_talismanShowProcess.m_talismanRateInfoList.Count;
		if (m_totalRateInfoCnt > 0)
		{
			m_curPlayIndex = 0;
			m_currentFinalRate = m_talismanShowProcess.m_baseDamageRate;
			PlayTalismanShow();
			for (int num = 1; num < m_totalRateInfoCnt; num++)
			{
				Singleton<TimerManager>.Instance.Start(0.9f * (float)num, PlayTalismanShow);
			}
			DelayEnd((float)m_totalRateInfoCnt * 1.5f);
		}
	}

	private void PlayTalismanShow()
	{
		int curPlayIndex = m_curPlayIndex;
		int count = m_talismanShowProcess.m_talismanRateInfoList.Count;
		if (curPlayIndex >= count || m_talismanShowProcess == null)
		{
			End();
			return;
		}
		m_curPlayIndex++;
		SixXuanXuTalismanRateInfo sixXuanXuTalismanRateInfo = m_talismanShowProcess.m_talismanRateInfoList.get_Item(curPlayIndex);
		m_currentFinalRate += sixXuanXuTalismanRateInfo.m_modifyDamageRate;
		sixXuanXuTalismanRateInfo.m_finalDamageRate = m_currentFinalRate;
		if (curPlayIndex == count - 1)
		{
			sixXuanXuTalismanRateInfo.m_finalDamageRate = m_talismanShowProcess.m_finalDamageRate;
		}
		BattleUITask uITask = BattleUITask.GetUITask();
		if (uITask == null)
		{
			End();
		}
		else
		{
			uITask.ShowTalismanNotice(sixXuanXuTalismanRateInfo, ShowEnd);
		}
	}

	private void ShowEnd(bool _1)
	{
		if (_1)
		{
			m_totalRateInfoCnt--;
			if (m_totalRateInfoCnt <= 0)
			{
				End();
			}
		}
	}
}
