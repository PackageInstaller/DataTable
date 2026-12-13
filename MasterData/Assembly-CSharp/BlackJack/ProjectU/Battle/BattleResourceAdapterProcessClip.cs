using System;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public sealed class BattleResourceAdapterProcessClip : ProcessClip
{
	private ProcessAdapter m_adapter;

	private ProcessClip m_subClip;

	private bool m_buildingAdapterClip;

	public static BattleResourceAdapterProcessClip Create(ProcessAdapter _1)
	{
		BattleResourceAdapterProcessClip battleResourceAdapterProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<BattleResourceAdapterProcessClip>();
		battleResourceAdapterProcessClip.m_adapter = _1;
		return battleResourceAdapterProcessClip;
	}

	protected override void OnStartClip()
	{
		StartSubClip(BattleResourceBarrierProcessClip.Create((m_adapter == null) ? null : m_adapter.resourcePlan, "Static"), _1: false);
	}

	protected override void OnUpdate(float _1)
	{
		if (m_subClip != null && m_subClip.isStart)
		{
			m_subClip.Update(_1);
		}
	}

	protected override void OnSkipClip()
	{
		ReleaseSubClip(_1: true);
	}

	protected override void OnUninit()
	{
		ReleaseSubClip(_1: false);
	}

	public override void OnRelease()
	{
		ReleaseSubClip(_1: false);
		m_adapter = null;
		m_buildingAdapterClip = false;
		base.OnRelease();
	}

	private void StartSubClip(ProcessClip _1, bool _1)
	{
		m_subClip = _1;
		m_buildingAdapterClip = _1;
		if (m_subClip == null)
		{
			End();
			return;
		}
		m_subClip.isInstant = isInstant;
		ProcessClip subClip = m_subClip;
		subClip.actionOnEnd = (Action<ProcessClip>)Delegate.Combine(subClip.actionOnEnd, new Action<ProcessClip>(OnSubClipEnd));
		m_subClip.Init();
		if (!m_subClip.canStart)
		{
			m_subClip.Skip();
			OnSubClipEnd(m_subClip);
		}
		else
		{
			m_subClip.Start();
		}
	}

	private void OnSubClipEnd(ProcessClip _1)
	{
		if (m_subClip != _1)
		{
			return;
		}
		bool buildingAdapterClip = m_buildingAdapterClip;
		_1.UnInit();
		m_subClip = null;
		if (buildingAdapterClip || m_adapter == null || !isStart)
		{
			if (isStart)
			{
				End();
			}
		}
		else
		{
			ProcessClip clip = m_adapter.GetClip();
			StartSubClip(clip, _1: true);
		}
	}

	private void ReleaseSubClip(bool _1)
	{
		if (m_subClip != null)
		{
			ProcessClip subClip = m_subClip;
			m_subClip = null;
			subClip.actionOnEnd = (Action<ProcessClip>)Delegate.Remove(subClip.actionOnEnd, new Action<ProcessClip>(OnSubClipEnd));
			if (_1 && subClip.isStart)
			{
				subClip.Skip();
			}
			subClip.UnInit();
		}
	}
}
