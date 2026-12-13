using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FengShenDataContainerBase : IFengShenDataContainerBase
{
	private FengShenDataSectionBase _0024Fpb;

	public virtual void _0024LZd(FengShenDataSectionBase _1)
	{
		_0024Fpb = _1;
	}

	public void _0024mRe()
	{
		_0024Fpb._0024OQc();
	}

	public void _0024MRe(int _1, int _1, int _1)
	{
		_0024Fpb.RoundInfo = new FengShenRoundInfo
		{
			Round = _1,
			Schedule = -1,
			ChiefId = _1,
			TeamLevel = _1
		};
		_0024Fpb._0024scd();
	}

	public void _0024nRe()
	{
		_0024Fpb.RoundInfo = null;
		_0024Fpb._0024scd();
	}

	public FengShenRoundInfo _0024NRe()
	{
		return _0024Fpb.RoundInfo;
	}

	public int _0024oRe()
	{
		return _0024NRe()?.Round ?? (-1);
	}

	public void _0024ORe(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.Loop = _1;
			_0024Fpb._0024scd();
		}
	}

	public void _0024pRe(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.Schedule = _1;
			_0024Fpb._0024scd();
		}
	}

	public void _0024PRe(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.AssistId = _1;
			fengShenRoundInfo.SelectedAssists.Add(_1);
			_0024Fpb._0024scd();
		}
	}

	public void _0024qRe()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.AssistId = 0;
			_0024Fpb._0024scd();
		}
	}

	public int _0024QRe()
	{
		return _0024NRe()?.TeamLevel ?? 1;
	}

	public void _0024rRe(out int _1, out int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo == null)
		{
			_1 = 1;
			_1 = 0;
		}
		else
		{
			_1 = fengShenRoundInfo.TeamLevel;
			_1 = fengShenRoundInfo.Exp;
		}
	}

	public void _0024RRe(int _1, int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.TeamLevel = _1;
			fengShenRoundInfo.Exp = _1;
			_0024Fpb._0024scd();
		}
	}

	public void _0024sRe(bool _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.IsBattleWin = _1;
			_0024Fpb._0024scd();
		}
	}

	public bool _0024SRe(int _1)
	{
		return _0024NRe()?.Actors.ContainsKey(_1) ?? false;
	}

	public FengShenActorInfo _0024tRe(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo == null)
		{
			return null;
		}
		fengShenRoundInfo.Actors.TryGetValue(_1, out var value);
		return value;
	}

	public IEnumerable<int> _0024TRe()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo == null)
		{
			yield break;
		}
		foreach (int key in fengShenRoundInfo.Actors.Keys)
		{
			yield return key;
		}
	}

	public void _0024uRe(FengShenActorInfo _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null && _1 != null)
		{
			fengShenRoundInfo.Actors.set_Item(_1.CharId, _1);
			_0024Fpb._0024scd();
		}
	}

	public void _0024URe(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null && fengShenRoundInfo.Actors.Remove(_1))
		{
			_0024Fpb._0024scd();
		}
	}

	public void _0024vRe(int _1, int _1, bool _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null && fengShenRoundInfo.Actors.TryGetValue(_1, out var value))
		{
			(_1 ? value.Skills : value.PassiveSkills).Add(_1);
			_0024Fpb._0024scd();
		}
	}

	public void _0024VRe(int _1, int _1, bool _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null && fengShenRoundInfo.Actors.TryGetValue(_1, out var value) && (_1 ? value.Skills : value.PassiveSkills).Remove(_1))
		{
			_0024Fpb._0024scd();
		}
	}

	public IEnumerable<int> _0024wRe()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo == null)
		{
			yield break;
		}
		foreach (int item in fengShenRoundInfo.SelectedFaBao)
		{
			yield return item;
		}
	}

	public void _0024WRe(List<int> _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null)
		{
			bool flag = false;
			if (fengShenRoundInfo.SelectedFaBao.Count > 0)
			{
				fengShenRoundInfo.SelectedFaBao.Clear();
				flag = true;
			}
			if (_1 != null && _1.Count > 0)
			{
				fengShenRoundInfo.SelectedFaBao.AddRange(_1);
				flag = true;
			}
			if (flag)
			{
				_0024Fpb._0024scd();
			}
		}
	}

	public void _0024xRe(int _1, int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null && fengShenRoundInfo.GainedFaBao.Add(_1))
		{
			if (fengShenRoundInfo.SelectedFaBao.Count < _1)
			{
				fengShenRoundInfo.SelectedFaBao.Add(_1);
			}
			_0024Fpb._0024scd();
		}
	}

	public IEnumerable<int> _0024XRe()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo == null)
		{
			yield break;
		}
		foreach (int learnedPracticeNode in fengShenRoundInfo.LearnedPracticeNodes)
		{
			yield return learnedPracticeNode;
		}
	}

	public bool _0024yRe(int _1)
	{
		return _0024NRe()?.LearnedPracticeNodes.Contains(_1) ?? false;
	}

	public void _0024YRe(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null && fengShenRoundInfo.LearnedPracticeNodes.Add(_1))
		{
			_0024Fpb._0024scd();
		}
	}

	public void _0024zRe(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.Gold += _1;
			if (fengShenRoundInfo.Gold < 0)
			{
				fengShenRoundInfo.Gold = 0;
			}
			_0024Fpb._0024scd();
		}
	}

	public void _0024ZRe(FengShenDailyExtraAddGoldEffectInfo _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null && _1 != null)
		{
			fengShenRoundInfo.DailyExtraAddGoldInfos.Add(_1);
			_0024Fpb._0024scd();
		}
	}

	public void _0024ase()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo == null || fengShenRoundInfo.DailyExtraAddGoldInfos.Count == 0)
		{
			return;
		}
		bool flag = false;
		for (int num = fengShenRoundInfo.DailyExtraAddGoldInfos.Count - 1; num >= 0; num--)
		{
			FengShenDailyExtraAddGoldEffectInfo fengShenDailyExtraAddGoldEffectInfo = fengShenRoundInfo.DailyExtraAddGoldInfos.get_Item(num);
			if (fengShenDailyExtraAddGoldEffectInfo.LeftTime != 0)
			{
				flag = true;
				fengShenDailyExtraAddGoldEffectInfo.LeftTime--;
				if (fengShenDailyExtraAddGoldEffectInfo.LeftTime == 0)
				{
					fengShenRoundInfo.DailyExtraAddGoldInfos.RemoveAt(num);
				}
			}
		}
		if (flag)
		{
			_0024Fpb._0024scd();
		}
	}

	public FengShenTrainingInfo _0024Ase()
	{
		return _0024NRe()?.TrainingInfo;
	}

	public void _0024bse(FengShenTrainingInfo _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.TrainingInfo = _1;
			_0024Fpb._0024scd();
		}
	}

	public void _0024Bse(int _1, int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = _0024Ase();
		if (fengShenTrainingInfo == null)
		{
			return;
		}
		foreach (FengShenTrainingInstructionInfo instructionInfo in fengShenTrainingInfo.InstructionInfos)
		{
			if (instructionInfo.Id == _1)
			{
				instructionInfo.Id = _1;
				_0024Fpb._0024scd();
				break;
			}
		}
	}

	public void _0024cse(FengShenTrainingInstructionInfo _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = _0024Ase();
		if (fengShenTrainingInfo != null)
		{
			fengShenTrainingInfo.InstructionInfos.Add(_1);
			_0024Fpb._0024scd();
		}
	}

	public void _0024Cse(FengShenTrainingInstructionInfo _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = _0024Ase();
		if (fengShenTrainingInfo != null)
		{
			fengShenTrainingInfo.InstructionInfos.Remove(_1);
			_0024Fpb._0024scd();
		}
	}

	public int _0024dse(int _1)
	{
		if (_0024Fpb.m_chiefFinishedRound.TryGetValue(_1, out var value))
		{
			return value;
		}
		return 0;
	}

	public void _0024Dse(int _1, int _1)
	{
		_0024Fpb.m_chiefFinishedRound.set_Item(_1, _1);
		_0024Fpb._0024scd();
	}

	public void _0024ese(FengShenMapEventInfo _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null)
		{
			int num = fengShenRoundInfo.MapEvents.FindIndex((FengShenMapEventInfo fengShenMapEventInfo) => fengShenMapEventInfo.Id == _1.Id && fengShenMapEventInfo.Location == _1.Location);
			if (num == -1)
			{
				fengShenRoundInfo.MapEvents.Add(_1);
			}
			else
			{
				fengShenRoundInfo.MapEvents.set_Item(num, _1);
			}
			_0024Fpb._0024scd();
		}
	}

	public void _0024Ese(int _1, int _1, bool _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null)
		{
			int num = fengShenRoundInfo.MapEvents.FindIndex((FengShenMapEventInfo fengShenMapEventInfo2) => fengShenMapEventInfo2.Location == _1);
			if (num == -1)
			{
				FengShenMapEventInfo item = new FengShenMapEventInfo
				{
					Id = _1,
					Location = _1,
					IsFinished = _1
				};
				fengShenRoundInfo.MapEvents.Add(item);
			}
			else if (_1 == 0)
			{
				fengShenRoundInfo.MapEvents.RemoveAt(num);
			}
			else
			{
				FengShenMapEventInfo fengShenMapEventInfo = fengShenRoundInfo.MapEvents.get_Item(num);
				fengShenMapEventInfo.Id = _1;
				fengShenMapEventInfo.IsFinished = _1;
			}
			_0024Fpb._0024scd();
		}
	}

	public void _0024fse(IEnumerable<FengShenMapEventInfo> _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.MapEvents.Clear();
			fengShenRoundInfo.MapEvents.AddRange(_1);
			_0024Fpb._0024scd();
		}
	}

	public void _0024Fse()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.MapEvents.Clear();
			_0024Fpb._0024scd();
		}
	}

	public void _0024gse(int _1, int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo != null)
		{
			FengShenBattleScheduleInfo fengShenBattleScheduleInfo = new FengShenBattleScheduleInfo(_1);
			fengShenBattleScheduleInfo.EffectGroupId = _1;
			fengShenRoundInfo.BattleScheduleEvents.Add(fengShenBattleScheduleInfo);
			_0024Fpb._0024scd();
		}
	}

	public void _0024Gse()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo == null)
		{
			return;
		}
		List<FengShenBattleScheduleInfo> list = new List<FengShenBattleScheduleInfo>();
		foreach (FengShenBattleScheduleInfo battleScheduleEvent in fengShenRoundInfo.BattleScheduleEvents)
		{
			int lifeTime = battleScheduleEvent.LifeTime - 1;
			battleScheduleEvent.LifeTime = lifeTime;
			if (!battleScheduleEvent._0024CHb())
			{
				list.Add(battleScheduleEvent);
			}
		}
		foreach (FengShenBattleScheduleInfo item in list)
		{
			fengShenRoundInfo.BattleScheduleEvents.Remove(item);
		}
		_0024Fpb._0024scd();
	}

	public IEnumerable<FengShenBattleScheduleInfo> _0024hse()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024NRe();
		if (fengShenRoundInfo == null)
		{
			yield break;
		}
		foreach (FengShenBattleScheduleInfo battleScheduleEvent in fengShenRoundInfo.BattleScheduleEvents)
		{
			if (battleScheduleEvent._0024CHb())
			{
				yield return battleScheduleEvent;
			}
		}
	}
}
