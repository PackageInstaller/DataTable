using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FengShenDataContainerBase : IFengShenDataContainerBase
{
	private FengShenDataSectionBase _0024csb;

	public virtual void _0024jED(FengShenDataSectionBase _1)
	{
		_0024csb = _1;
	}

	public void _0024gye()
	{
		_0024csb._0024Jvc();
	}

	public void _0024Gye(int _1, int _1, int _1)
	{
		_0024csb.RoundInfo = new FengShenRoundInfo
		{
			Round = _1,
			Schedule = -1,
			ChiefId = _1,
			TeamLevel = _1
		};
		_0024csb._0024uGd();
	}

	public void _0024hye()
	{
		_0024csb.RoundInfo = null;
		_0024csb._0024uGd();
	}

	public FengShenRoundInfo _0024Hye()
	{
		return _0024csb.RoundInfo;
	}

	public int _0024iye()
	{
		return _0024Hye()?.Round ?? (-1);
	}

	public void _0024Iye(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.Loop = _1;
			_0024csb._0024uGd();
		}
	}

	public void _0024jye(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.Schedule = _1;
			_0024csb._0024uGd();
		}
	}

	public void _0024Jye(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.AssistId = _1;
			fengShenRoundInfo.SelectedAssists.Add(_1);
			_0024csb._0024uGd();
		}
	}

	public void _0024kye()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.AssistId = 0;
			_0024csb._0024uGd();
		}
	}

	public int _0024Kye()
	{
		return _0024Hye()?.TeamLevel ?? 1;
	}

	public void _0024lye(out int _1, out int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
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

	public void _0024Lye(int _1, int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.TeamLevel = _1;
			fengShenRoundInfo.Exp = _1;
			_0024csb._0024uGd();
		}
	}

	public void _0024mye(bool _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.IsBattleWin = _1;
			_0024csb._0024uGd();
		}
	}

	public bool _0024Mye(int _1)
	{
		return _0024Hye()?.Actors.ContainsKey(_1) ?? false;
	}

	public FengShenActorInfo _0024nye(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo == null)
		{
			return null;
		}
		fengShenRoundInfo.Actors.TryGetValue(_1, out var value);
		return value;
	}

	public IEnumerable<int> _0024Nye()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo == null)
		{
			yield break;
		}
		foreach (int key in fengShenRoundInfo.Actors.Keys)
		{
			yield return key;
		}
	}

	public void _0024oye(FengShenActorInfo _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null && _1 != null)
		{
			fengShenRoundInfo.Actors.set_Item(_1.CharId, _1);
			_0024csb._0024uGd();
		}
	}

	public void _0024Oye(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null && fengShenRoundInfo.Actors.Remove(_1))
		{
			_0024csb._0024uGd();
		}
	}

	public void _0024pye(int _1, int _1, bool _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null && fengShenRoundInfo.Actors.TryGetValue(_1, out var value))
		{
			(_1 ? value.Skills : value.PassiveSkills).Add(_1);
			_0024csb._0024uGd();
		}
	}

	public void _0024Pye(int _1, int _1, bool _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null && fengShenRoundInfo.Actors.TryGetValue(_1, out var value) && (_1 ? value.Skills : value.PassiveSkills).Remove(_1))
		{
			_0024csb._0024uGd();
		}
	}

	public IEnumerable<int> _0024qye()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo == null)
		{
			yield break;
		}
		foreach (int item in fengShenRoundInfo.SelectedFaBao)
		{
			yield return item;
		}
	}

	public void _0024Qye(List<int> _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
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
				_0024csb._0024uGd();
			}
		}
	}

	public void _0024rye(int _1, int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null && fengShenRoundInfo.GainedFaBao.Add(_1))
		{
			if (fengShenRoundInfo.SelectedFaBao.Count < _1)
			{
				fengShenRoundInfo.SelectedFaBao.Add(_1);
			}
			_0024csb._0024uGd();
		}
	}

	public IEnumerable<int> _0024Rye()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo == null)
		{
			yield break;
		}
		foreach (int learnedPracticeNode in fengShenRoundInfo.LearnedPracticeNodes)
		{
			yield return learnedPracticeNode;
		}
	}

	public bool _0024sye(int _1)
	{
		return _0024Hye()?.LearnedPracticeNodes.Contains(_1) ?? false;
	}

	public void _0024Sye(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null && fengShenRoundInfo.LearnedPracticeNodes.Add(_1))
		{
			_0024csb._0024uGd();
		}
	}

	public void _0024tye(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.Gold += _1;
			if (fengShenRoundInfo.Gold < 0)
			{
				fengShenRoundInfo.Gold = 0;
			}
			_0024csb._0024uGd();
		}
	}

	public void _0024Tye(FengShenDailyExtraAddGoldEffectInfo _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null && _1 != null)
		{
			fengShenRoundInfo.DailyExtraAddGoldInfos.Add(_1);
			_0024csb._0024uGd();
		}
	}

	public void _0024uye()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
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
			_0024csb._0024uGd();
		}
	}

	public FengShenTrainingInfo _0024Uye()
	{
		return _0024Hye()?.TrainingInfo;
	}

	public void _0024vye(FengShenTrainingInfo _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.TrainingInfo = _1;
			_0024csb._0024uGd();
		}
	}

	public void _0024Vye(int _1, int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = _0024Uye();
		if (fengShenTrainingInfo == null)
		{
			return;
		}
		foreach (FengShenTrainingInstructionInfo instructionInfo in fengShenTrainingInfo.InstructionInfos)
		{
			if (instructionInfo.Id == _1)
			{
				instructionInfo.Id = _1;
				_0024csb._0024uGd();
				break;
			}
		}
	}

	public void _0024wye(FengShenTrainingInstructionInfo _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = _0024Uye();
		if (fengShenTrainingInfo != null)
		{
			fengShenTrainingInfo.InstructionInfos.Add(_1);
			_0024csb._0024uGd();
		}
	}

	public void _0024Wye(FengShenTrainingInstructionInfo _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = _0024Uye();
		if (fengShenTrainingInfo != null)
		{
			fengShenTrainingInfo.InstructionInfos.Remove(_1);
			_0024csb._0024uGd();
		}
	}

	public int _0024xye(int _1)
	{
		if (_0024csb.m_chiefFinishedRound.TryGetValue(_1, out var value))
		{
			return value;
		}
		return 0;
	}

	public void _0024Xye(int _1, int _1)
	{
		_0024csb.m_chiefFinishedRound.set_Item(_1, _1);
		_0024csb._0024uGd();
	}

	public void _0024yye(FengShenMapEventInfo _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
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
			_0024csb._0024uGd();
		}
	}

	public void _0024Yye(int _1, int _1, bool _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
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
			_0024csb._0024uGd();
		}
	}

	public void _0024zye(IEnumerable<FengShenMapEventInfo> _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.MapEvents.Clear();
			fengShenRoundInfo.MapEvents.AddRange(_1);
			_0024csb._0024uGd();
		}
	}

	public void _0024Zye()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.MapEvents.Clear();
			_0024csb._0024uGd();
		}
	}

	public void _0024aYe(int _1, int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo != null)
		{
			FengShenBattleScheduleInfo fengShenBattleScheduleInfo = new FengShenBattleScheduleInfo(_1);
			fengShenBattleScheduleInfo.EffectGroupId = _1;
			fengShenRoundInfo.BattleScheduleEvents.Add(fengShenBattleScheduleInfo);
			_0024csb._0024uGd();
		}
	}

	public void _0024AYe()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo == null)
		{
			return;
		}
		List<FengShenBattleScheduleInfo> list = new List<FengShenBattleScheduleInfo>();
		foreach (FengShenBattleScheduleInfo battleScheduleEvent in fengShenRoundInfo.BattleScheduleEvents)
		{
			int lifeTime = battleScheduleEvent.LifeTime - 1;
			battleScheduleEvent.LifeTime = lifeTime;
			if (!battleScheduleEvent._0024fHb())
			{
				list.Add(battleScheduleEvent);
			}
		}
		foreach (FengShenBattleScheduleInfo item in list)
		{
			fengShenRoundInfo.BattleScheduleEvents.Remove(item);
		}
		_0024csb._0024uGd();
	}

	public IEnumerable<FengShenBattleScheduleInfo> _0024bYe()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Hye();
		if (fengShenRoundInfo == null)
		{
			yield break;
		}
		foreach (FengShenBattleScheduleInfo battleScheduleEvent in fengShenRoundInfo.BattleScheduleEvents)
		{
			if (battleScheduleEvent._0024fHb())
			{
				yield return battleScheduleEvent;
			}
		}
	}
}
