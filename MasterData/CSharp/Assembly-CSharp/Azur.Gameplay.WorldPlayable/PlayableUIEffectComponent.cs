using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableUIEffectComponent : PlayableUnitUIComponent
{
	private enum EEffectCommand
	{
		None,
		Play,
		Stop
	}

	private EEffectCommand m_PendingCommand;

	private EPlayableUIEffectType m_PendingEffectType;

	private float m_PendingDuration;

	protected override EPlayableUIModule UIModule => EPlayableUIModule.Effect;

	public override bool removeWhenPlayableNodeDispose => true;

	protected override void OnPageLoaded()
	{
		base.OnPageLoaded();
		ApplyPendingCommand();
	}

	public override void OnPlayableStop()
	{
		ClearPendingCommand();
		GetUIModule<ModuleMainPlayableEffect>()?.StopAllEffects(playableUnit.id);
		base.OnPlayableStop();
	}

	protected override void OnDispose()
	{
		ClearPendingCommand();
		GetUIModule<ModuleMainPlayableEffect>()?.StopAllEffects(playableUnit.id);
		base.OnDispose();
	}

	public void PlayEffect(EPlayableUIEffectType effectType, float duration)
	{
		ModuleMainPlayableEffect uIModule = GetUIModule<ModuleMainPlayableEffect>();
		if (uIModule != null)
		{
			ClearPendingCommand();
			uIModule.PlayEffect(playableUnit.id, effectType, duration);
		}
		else
		{
			m_PendingCommand = EEffectCommand.Play;
			m_PendingEffectType = effectType;
			m_PendingDuration = duration;
		}
	}

	public void StopEffect(EPlayableUIEffectType effectType)
	{
		ModuleMainPlayableEffect uIModule = GetUIModule<ModuleMainPlayableEffect>();
		if (uIModule != null)
		{
			ClearPendingCommand();
			uIModule.StopEffect(playableUnit.id, effectType);
		}
		else
		{
			m_PendingCommand = EEffectCommand.Stop;
			m_PendingEffectType = effectType;
			m_PendingDuration = 0f;
		}
	}

	private void ApplyPendingCommand()
	{
		if (m_PendingCommand == EEffectCommand.None)
		{
			return;
		}
		ModuleMainPlayableEffect uIModule = GetUIModule<ModuleMainPlayableEffect>();
		if (uIModule != null)
		{
			if (m_PendingCommand == EEffectCommand.Play)
			{
				uIModule.PlayEffect(playableUnit.id, m_PendingEffectType, m_PendingDuration);
			}
			else
			{
				uIModule.StopEffect(playableUnit.id, m_PendingEffectType);
			}
			ClearPendingCommand();
		}
	}

	private void ClearPendingCommand()
	{
		m_PendingCommand = EEffectCommand.None;
		m_PendingEffectType = EPlayableUIEffectType.None;
		m_PendingDuration = 0f;
	}
}
