using AK.Wwise;
using Lens.Framework.Avatar;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IEffect : IPoolObject
{
	EffectAgent Agent { get; }

	int freeTime { get; }

	float playSpeed { get; set; }

	long index { get; set; }

	float timeScale { get; }

	float deltaTime { get; }

	string EffectName { get; }

	GameObject gameObject { get; }

	Transform transform { get; }

	AudioSourceWrap atomSourceWrap { get; set; }

	bool isIgnorPriorityRef { get; set; }

	bool isHitEffect { get; set; }

	bool isFollowModelLayer { get; set; }

	bool isBind { get; set; }

	EffectOwnerType EffectOwnerType { get; set; }

	bool isSkillSourceEffect { get; set; }

	void Play();

	void Play(int frame);

	void Simulate(float dt);

	void Create();

	void ToFree();

	void OnFree();

	void OnUpdate();

	void OnLateUpdate();

	void Evaluate(float dt, bool restart = false, bool restartAnim = false, bool isSimulate = true);

	void RefreshParticlePlaybackSpeed();

	void SetManualUpdate(bool manualUpdate);

	void ResumeManualPlayback();

	void ResumeCulledStartupPlayback();

	void FreezeRotation(bool x, bool y, bool z);

	void ReBindParent(Transform parent);

	void Bind(IModel model, Transform trans, Vector3 offset, EEffectBindType bindType, EEffectScaleType bindScaleType, int time, Quaternion rot, Vector3 scale, ECampType campType, EEntityType entityType, EffectPool.EffectHandleRef effectHandleRef, EffectType type = EffectType.Normal, EEffectRotateType rotateType = EEffectRotateType.None);

	void SetTarget(Transform trans);

	void SetTime(float time);

	void ResetLayer();

	void SetLayer(int layer);

	void SetMaterialBlock(MaterialPropertyBlock propertyBlock);

	void StarLinkFxShow();

	void StarLinkFxHidden();

	void SetEffectFxVisible(bool isVisible, bool ignoreTimeline = false);

	void TryAddLodPrefab();

	void PlayAnimToName(string name);
}
