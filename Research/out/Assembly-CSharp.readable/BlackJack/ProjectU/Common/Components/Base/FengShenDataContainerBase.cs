using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FengShenDataContainerBase : IFengShenDataContainerBase
{
	private FengShenDataSectionBase _0024Ysb;

	public virtual void _0024lFD(FengShenDataSectionBase p1)
	{
		_0024Ysb = p1;
	}

	public void _0024vze()
	{
		_0024Ysb._0024Ewc();
	}

	public void _0024Vze(int p1, int p2, int p3)
	{
		_0024Ysb.RoundInfo = new FengShenRoundInfo
		{
			Round = p1,
			Schedule = -1,
			ChiefId = p2,
			TeamLevel = p3
		};
		_0024Ysb._0024wHd();
	}

	public void _0024wze()
	{
		_0024Ysb.RoundInfo = null;
		_0024Ysb._0024wHd();
	}

	public FengShenRoundInfo _0024Wze()
	{
		return _0024Ysb.RoundInfo;
	}

	public int _0024xze()
	{
		return _0024Wze()?.Round ?? (-1);
	}

	public void _0024Xze(int p1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.Loop = p1;
			_0024Ysb._0024wHd();
		}
	}

	public void _0024yze(int p1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.Schedule = p1;
			_0024Ysb._0024wHd();
		}
	}

	public void _0024Yze(int p1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.AssistId = p1;
			fengShenRoundInfo.SelectedAssists.Add(p1);
			_0024Ysb._0024wHd();
		}
	}

	public void _0024zze()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.AssistId = 0;
			_0024Ysb._0024wHd();
		}
	}

	public int _0024Zze()
	{
		return _0024Wze()?.TeamLevel ?? 1;
	}

	public void _0024aZe(out int p1, out int p2)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo == null)
		{
			p1 = 1;
			p2 = 0;
		}
		else
		{
			p1 = fengShenRoundInfo.TeamLevel;
			p2 = fengShenRoundInfo.Exp;
		}
	}

	public void _0024AZe(int p1, int p2)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.TeamLevel = p1;
			fengShenRoundInfo.Exp = p2;
			_0024Ysb._0024wHd();
		}
	}

	public void _0024bZe(bool p1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.IsBattleWin = p1;
			_0024Ysb._0024wHd();
		}
	}

	public bool _0024BZe(int p1)
	{
		return _0024Wze()?.Actors.ContainsKey(p1) ?? false;
	}

	public FengShenActorInfo _0024cZe(int p1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo == null)
		{
			return null;
		}
		fengShenRoundInfo.Actors.TryGetValue(p1, out var value);
		return value;
	}

	public IEnumerable<int> _0024CZe()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo == null)
		{
			yield break;
		}
		foreach (int key in fengShenRoundInfo.Actors.Keys)
		{
			yield return key;
		}
	}

	public void _0024dZe(FengShenActorInfo p1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null && p1 != null)
		{
			fengShenRoundInfo.Actors.set_Item(p1.CharId, p1);
			_0024Ysb._0024wHd();
		}
	}

	public void _0024DZe(int p1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null && fengShenRoundInfo.Actors.Remove(p1))
		{
			_0024Ysb._0024wHd();
		}
	}

	public void _0024eZe(int p1, int p2, bool p3)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null && fengShenRoundInfo.Actors.TryGetValue(p1, out var value))
		{
			(p3 ? value.Skills : value.PassiveSkills).Add(p2);
			_0024Ysb._0024wHd();
		}
	}

	public void _0024EZe(int p1, int p2, bool p3)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null && fengShenRoundInfo.Actors.TryGetValue(p1, out var value) && (p3 ? value.Skills : value.PassiveSkills).Remove(p2))
		{
			_0024Ysb._0024wHd();
		}
	}

	public IEnumerable<int> _0024fZe()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo == null)
		{
			yield break;
		}
		foreach (int item in fengShenRoundInfo.SelectedFaBao)
		{
			yield return item;
		}
	}

	public void _0024FZe(List<int> p1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null)
		{
			bool flag = false;
			if (fengShenRoundInfo.SelectedFaBao.Count > 0)
			{
				fengShenRoundInfo.SelectedFaBao.Clear();
				flag = true;
			}
			if (p1 != null && p1.Count > 0)
			{
				fengShenRoundInfo.SelectedFaBao.AddRange(p1);
				flag = true;
			}
			if (flag)
			{
				_0024Ysb._0024wHd();
			}
		}
	}

	public void _0024gZe(int p1, int p2)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null && fengShenRoundInfo.GainedFaBao.Add(p1))
		{
			if (fengShenRoundInfo.SelectedFaBao.Count < p2)
			{
				fengShenRoundInfo.SelectedFaBao.Add(p1);
			}
			_0024Ysb._0024wHd();
		}
	}

	public IEnumerable<int> _0024GZe()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo == null)
		{
			yield break;
		}
		foreach (int learnedPracticeNode in fengShenRoundInfo.LearnedPracticeNodes)
		{
			yield return learnedPracticeNode;
		}
	}

	public bool _0024hZe(int p1)
	{
		return _0024Wze()?.LearnedPracticeNodes.Contains(p1) ?? false;
	}

	public void _0024HZe(int p1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null && fengShenRoundInfo.LearnedPracticeNodes.Add(p1))
		{
			_0024Ysb._0024wHd();
		}
	}

	public void _0024iZe(int p1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.Gold += p1;
			if (fengShenRoundInfo.Gold < 0)
			{
				fengShenRoundInfo.Gold = 0;
			}
			_0024Ysb._0024wHd();
		}
	}

	public void _0024IZe(FengShenDailyExtraAddGoldEffectInfo p1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null && p1 != null)
		{
			fengShenRoundInfo.DailyExtraAddGoldInfos.Add(p1);
			_0024Ysb._0024wHd();
		}
	}

	public void _0024jZe()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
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
			_0024Ysb._0024wHd();
		}
	}

	public FengShenTrainingInfo _0024JZe()
	{
		return _0024Wze()?.TrainingInfo;
	}

	public void _0024kZe(FengShenTrainingInfo p1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.TrainingInfo = p1;
			_0024Ysb._0024wHd();
		}
	}

	public void _0024KZe(int p1, int p2)
	{
		FengShenTrainingInfo fengShenTrainingInfo = _0024JZe();
		if (fengShenTrainingInfo == null)
		{
			return;
		}
		foreach (FengShenTrainingInstructionInfo instructionInfo in fengShenTrainingInfo.InstructionInfos)
		{
			if (instructionInfo.Id == p1)
			{
				instructionInfo.Id = p2;
				_0024Ysb._0024wHd();
				break;
			}
		}
	}

	public void _0024lZe(FengShenTrainingInstructionInfo p1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = _0024JZe();
		if (fengShenTrainingInfo != null)
		{
			fengShenTrainingInfo.InstructionInfos.Add(p1);
			_0024Ysb._0024wHd();
		}
	}

	public void _0024LZe(FengShenTrainingInstructionInfo p1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = _0024JZe();
		if (fengShenTrainingInfo != null)
		{
			fengShenTrainingInfo.InstructionInfos.Remove(p1);
			_0024Ysb._0024wHd();
		}
	}

	public int _0024mZe(int p1)
	{
		if (_0024Ysb.m_chiefFinishedRound.TryGetValue(p1, out var value))
		{
			return value;
		}
		return 0;
	}

	public void _0024MZe(int p1, int p2)
	{
		_0024Ysb.m_chiefFinishedRound.set_Item(p1, p2);
		_0024Ysb._0024wHd();
	}

	public void _0024nZe(FengShenMapEventInfo p1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null)
		{
			int num = fengShenRoundInfo.MapEvents.FindIndex((FengShenMapEventInfo fengShenMapEventInfo) => fengShenMapEventInfo.Id == p1.Id && fengShenMapEventInfo.Location == p1.Location);
			if (num == -1)
			{
				fengShenRoundInfo.MapEvents.Add(p1);
			}
			else
			{
				fengShenRoundInfo.MapEvents.set_Item(num, p1);
			}
			_0024Ysb._0024wHd();
		}
	}

	public void _0024NZe(int p1, int p2, bool p3)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null)
		{
			int num = fengShenRoundInfo.MapEvents.FindIndex((FengShenMapEventInfo fengShenMapEventInfo2) => fengShenMapEventInfo2.Location == p2);
			if (num == -1)
			{
				FengShenMapEventInfo item = new FengShenMapEventInfo
				{
					Id = p1,
					Location = p2,
					IsFinished = p3
				};
				fengShenRoundInfo.MapEvents.Add(item);
			}
			else if (p1 == 0)
			{
				fengShenRoundInfo.MapEvents.RemoveAt(num);
			}
			else
			{
				FengShenMapEventInfo fengShenMapEventInfo = fengShenRoundInfo.MapEvents.get_Item(num);
				fengShenMapEventInfo.Id = p1;
				fengShenMapEventInfo.IsFinished = p3;
			}
			_0024Ysb._0024wHd();
		}
	}

	public void _0024oZe(IEnumerable<FengShenMapEventInfo> p1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.MapEvents.Clear();
			fengShenRoundInfo.MapEvents.AddRange(p1);
			_0024Ysb._0024wHd();
		}
	}

	public void _0024OZe()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null)
		{
			fengShenRoundInfo.MapEvents.Clear();
			_0024Ysb._0024wHd();
		}
	}

	public void _0024pZe(int p1, int p2)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo != null)
		{
			FengShenBattleScheduleInfo fengShenBattleScheduleInfo = new FengShenBattleScheduleInfo(p1);
			fengShenBattleScheduleInfo.EffectGroupId = p2;
			fengShenRoundInfo.BattleScheduleEvents.Add(fengShenBattleScheduleInfo);
			_0024Ysb._0024wHd();
		}
	}

	public void _0024PZe()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo == null)
		{
			return;
		}
		List<FengShenBattleScheduleInfo> list = new List<FengShenBattleScheduleInfo>();
		foreach (FengShenBattleScheduleInfo battleScheduleEvent in fengShenRoundInfo.BattleScheduleEvents)
		{
			int lifeTime = battleScheduleEvent.LifeTime - 1;
			battleScheduleEvent.LifeTime = lifeTime;
			if (!battleScheduleEvent._0024lib())
			{
				list.Add(battleScheduleEvent);
			}
		}
		foreach (FengShenBattleScheduleInfo item in list)
		{
			fengShenRoundInfo.BattleScheduleEvents.Remove(item);
		}
		_0024Ysb._0024wHd();
	}

	public IEnumerable<FengShenBattleScheduleInfo> _0024qZe()
	{
		FengShenRoundInfo fengShenRoundInfo = _0024Wze();
		if (fengShenRoundInfo == null)
		{
			yield break;
		}
		foreach (FengShenBattleScheduleInfo battleScheduleEvent in fengShenRoundInfo.BattleScheduleEvents)
		{
			if (battleScheduleEvent._0024lib())
			{
				yield return battleScheduleEvent;
			}
		}
	}
}
