using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellSoulEssenceStar : UIModule
{
	public override void Created()
	{
	}
}
public class cellSoulEssenceStar : UIModule
{
	protected const string SOUL_ESSENCE_ANIMATOR = "soulEssenceAnimator";

	protected Animator m_soulEssenceAnimator;

	private const string SoulEssenceAnimTriggerIdle = "Idle";

	private const string SoulEssenceAnimTriggerAct = "Act";

	private const string SoulEssenceAnimTriggerWait = "Wait";

	private const string SoulEssenceAnimTriggerLevelUp = "LevelUp";

	public override void BindComponent()
	{
		base.BindComponent();
		m_soulEssenceAnimator = bind.GetComponent<Animator>("soulEssenceAnimator");
	}

	public override void Created()
	{
	}

	public void Refresh(ESoulEseenceAnimType type)
	{
		if (!(m_soulEssenceAnimator == null))
		{
			SetSoulEssenceAnimatorTrigger(GetSoulEssenceAnimTrigger(type));
		}
	}

	private static string GetSoulEssenceAnimTrigger(ESoulEseenceAnimType type)
	{
		return type switch
		{
			ESoulEseenceAnimType.Act => "Act", 
			ESoulEseenceAnimType.Wait => "Wait", 
			ESoulEseenceAnimType.LevelUp => "LevelUp", 
			_ => "Idle", 
		};
	}

	private void SetSoulEssenceAnimatorTrigger(string trigger)
	{
		m_soulEssenceAnimator.SetTrigger(trigger);
	}
}
