namespace CustomGamePlay;

public interface IAnimatorProxy
{
	void GetQualityUpdateFrequency(int distanceLOD, out int updateFrameGroupCount);

	void AnimationUpdate(float deltaTime, bool lowUpdateRateEnabled = false);

	void MonoUpdateAnimationJob(float deltaTime);

	byte PlayMontage(string montageName, byte overrideAnimLayer = 0, float speed = 1f, int abilityID = 0);

	void ForceResetAnimation();

	void ForceRebindAndAnimate();

	void PlayMontageThroughLogicSocket(string animationClipPath, float fadeDuration, float speed, byte AIMontageType, float timeSinceTrigger);

	void StopMotageThroughLogicSocket(byte AIMontageType);

	void ChangeAnimatorCullingMode(CAnimatorCullingMode newMode);

	void ResetAnimatorCullingMode();

	CAnimatorCullingMode GetAnimatorCullingMode();

	string GetCurrentMontageNameByLayer(byte layerIndex);
}
