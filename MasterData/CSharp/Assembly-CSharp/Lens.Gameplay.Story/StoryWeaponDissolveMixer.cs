using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

public class StoryWeaponDissolveMixer : PlayableBehaviour
{
	private StoryWeaponDissolveTrack track;

	private WeaponDissolve weaponDissolve;

	private bool weaponDissolveInitialized;

	private bool particlePlayed;

	private bool hasActiveClip;

	private bool anyClipPassed;

	private Playable activePlayable;

	private bool cachedWeaponActive;

	private float particleTriggerClipTime = -1f;

	private float particleDuration = -1f;

	private float particleSimulatedElapsed = -1f;

	private bool particleEmissionStopped;

	public void Initialize(StoryWeaponDissolveTrack track, WeaponDissolve weaponDissolve)
	{
		this.track = track;
		this.weaponDissolve = weaponDissolve;
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		hasActiveClip = false;
		weaponDissolveInitialized = false;
		particlePlayed = false;
		particleTriggerClipTime = -1f;
		particleSimulatedElapsed = -1f;
		particleEmissionStopped = false;
		anyClipPassed = false;
		if (!(weaponDissolve == null))
		{
			weaponDissolve.SetWeaponActiveState(activeState: false);
			weaponDissolve.SetWeaponEffectVisible(visible: false);
		}
	}

	public override void PrepareFrame(Playable playable, FrameData info)
	{
		hasActiveClip = false;
		int inputCount = playable.GetInputCount();
		for (int i = 0; i < inputCount; i++)
		{
			if (playable.GetInputWeight(i) > 0f)
			{
				hasActiveClip = true;
				activePlayable = playable.GetInput(i);
			}
		}
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (weaponDissolve == null)
		{
			return;
		}
		if (hasActiveClip)
		{
			StoryWeaponDissolveBehaviour behaviour = ((ScriptPlayable<StoryWeaponDissolveBehaviour>)activePlayable).GetBehaviour();
			if (behaviour != null)
			{
				if (!weaponDissolveInitialized)
				{
					weaponDissolve.Initialize();
					weaponDissolveInitialized = true;
				}
				bool weaponActiveState = behaviour.weaponEnable > 0.5f;
				bool flag = behaviour.playParticle > 0.5f;
				weaponDissolve.SetWeaponActiveState(weaponActiveState);
				weaponDissolve.SetWeaponEffectVisible(visible: true);
				weaponDissolve.UpdateDissolveParams(behaviour.textureDissolveValue, behaviour.uvDissolveValue, behaviour.diffuseColorAlpha, behaviour.emissionIntensity);
				if (flag && !particlePlayed)
				{
					weaponDissolve.StartDissolveEffect();
				}
				particlePlayed = flag;
				cachedWeaponActive = weaponActiveState;
				anyClipPassed = true;
			}
		}
		else
		{
			weaponDissolveInitialized = false;
			particleTriggerClipTime = -1f;
			if (particlePlayed)
			{
				particlePlayed = false;
				weaponDissolve.StopEffect();
			}
			weaponDissolve.SetWeaponEffectVisible(visible: false);
			if (anyClipPassed)
			{
				weaponDissolve.SetWeaponActiveState(cachedWeaponActive);
			}
			else
			{
				weaponDissolve.SetWeaponActiveState(track.initialWeaponActive);
			}
		}
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		RestoreState();
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (!(weaponDissolve == null))
		{
			weaponDissolve.StopEffect(clearParticles: true);
			weaponDissolve.SetWeaponEffectVisible(visible: false);
			particlePlayed = false;
			particleTriggerClipTime = -1f;
			particleSimulatedElapsed = -1f;
			particleEmissionStopped = false;
		}
	}

	private void RestoreState()
	{
		if (!(weaponDissolve == null))
		{
			weaponDissolve.SetWeaponEffectVisible(visible: false);
			weaponDissolve.StopEffect(clearParticles: true);
			particleTriggerClipTime = -1f;
			particleSimulatedElapsed = -1f;
			particleEmissionStopped = false;
			weaponDissolve = null;
		}
	}
}
