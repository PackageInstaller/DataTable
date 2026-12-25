using System;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Battle;

public sealed class BattleResourceAdapterProcessClip : ProcessClip
{
	private ProcessAdapter m_adapter;

	private ProcessClip m_subClip;

	private bool m_buildingAdapterClip;

	public static BattleResourceAdapterProcessClip Create(ProcessAdapter p1)
	{
		BattleResourceAdapterProcessClip battleResourceAdapterProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<BattleResourceAdapterProcessClip>();
		battleResourceAdapterProcessClip.m_adapter = p1;
		return battleResourceAdapterProcessClip;
	}

	protected override void OnStartClip()
	{
		StartSubClip(BattleResourceBarrierProcessClip.Create((m_adapter == null) ? null : m_adapter.resourcePlan, "Static"), p2: false);
	}

	protected override void OnUpdate(float p1)
	{
		if (m_subClip != null && m_subClip.isStart)
		{
			m_subClip.Update(p1);
		}
	}

	protected override void OnSkipClip()
	{
		ReleaseSubClip(p1: true);
	}

	protected override void OnUninit()
	{
		ReleaseSubClip(p1: false);
	}

	public override void OnRelease()
	{
		ReleaseSubClip(p1: false);
		m_adapter = null;
		m_buildingAdapterClip = false;
		base.OnRelease();
	}

	private void StartSubClip(ProcessClip p1, bool p2)
	{
		m_subClip = p1;
		m_buildingAdapterClip = p2;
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

	private void OnSubClipEnd(ProcessClip p1)
	{
		if (m_subClip != p1)
		{
			return;
		}
		bool buildingAdapterClip = m_buildingAdapterClip;
		p1.UnInit();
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
			StartSubClip(clip, p2: true);
		}
	}

	private void ReleaseSubClip(bool p1)
	{
		if (m_subClip != null)
		{
			ProcessClip subClip = m_subClip;
			m_subClip = null;
			subClip.actionOnEnd = (Action<ProcessClip>)Delegate.Remove(subClip.actionOnEnd, new Action<ProcessClip>(OnSubClipEnd));
			if (p1 && subClip.isStart)
			{
				subClip.Skip();
			}
			subClip.UnInit();
		}
	}
}
