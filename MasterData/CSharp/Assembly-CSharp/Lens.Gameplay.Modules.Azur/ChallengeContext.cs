using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

internal sealed class ChallengeContext : IClass
{
	private Action<ChallengeContext, bool> m_Changed;

	internal bool showResetKeyP;

	internal bool showTargetPage;

	private bool m_UseGroup;

	public uint objIndex { get; set; }

	public int version { get; set; }

	internal ChallengeMutexKey Key { get; private set; }

	internal ulong ContextVersion { get; private set; }

	internal ChallengeTargetHandler Targets { get; } = new ChallengeTargetHandler();

	internal ChallengeTargetGroupHandler Groups { get; } = new ChallengeTargetGroupHandler();

	internal ChallengeTimeHandler Timer { get; } = new ChallengeTimeHandler();

	internal IReadOnlyList<ChallengeItem> Items
	{
		get
		{
			if (!m_UseGroup)
			{
				return Targets.GetAllItem();
			}
			return Groups.GetAllItem();
		}
	}

	internal Action ResetAction
	{
		get
		{
			if (!m_UseGroup)
			{
				return Targets.OnReset;
			}
			return Groups.OnReset;
		}
	}

	internal Action RestartAction
	{
		get
		{
			if (!m_UseGroup)
			{
				return Targets.OnRestart;
			}
			return Groups.OnRestart;
		}
	}

	internal bool IsEmpty
	{
		get
		{
			if (Targets.IsEmpty() && !Groups.GetChallenge())
			{
				return !Timer.Running;
			}
			return false;
		}
	}

	internal void Init(ChallengeMutexKey key, ulong contextVersion, Action beforeRelease, Action<ChallengeContext, bool> changed)
	{
		Key = key;
		ContextVersion = contextVersion;
		m_Changed = changed;
		Targets.Changed = NotifyTargetsChanged;
		Targets.BeforeRelease = beforeRelease;
		Groups.changed = NotifyTargetsChanged;
		Groups.beforeRelease = beforeRelease;
		Timer.Changed = NotifyTimerChanged;
	}

	internal void NotifyTargetsChanged()
	{
		m_Changed?.Invoke(this, arg2: false);
	}

	private void NotifyTimerChanged()
	{
		m_Changed?.Invoke(this, arg2: true);
	}

	internal void UseDirectTargets()
	{
		if (m_UseGroup)
		{
			m_UseGroup = false;
			Groups.Clear();
		}
	}

	internal void InitGroup(int groupId, bool checkMap)
	{
		Targets.Clear();
		Groups.Clear();
		m_UseGroup = true;
		Groups.Init(groupId, checkMap);
		NotifyTargetsChanged();
	}

	internal void SetResetAction(Action action)
	{
		if (m_UseGroup)
		{
			Groups.SetResetAction(action);
		}
		else
		{
			Targets.SetResetAction(action);
		}
	}

	internal void SetRestartAction(Action action)
	{
		if (m_UseGroup)
		{
			Groups.SetReStartAction(action);
		}
		else
		{
			Targets.SetReStartAction(action);
		}
	}

	public void OnReset()
	{
		m_Changed = null;
		Timer.ResetForReuse();
		Targets.ResetForReuse();
		Groups.ResetForReuse();
		Key = default;
		ContextVersion = 0uL;
		m_UseGroup = false;
		showResetKeyP = false;
		showTargetPage = false;
	}
}
