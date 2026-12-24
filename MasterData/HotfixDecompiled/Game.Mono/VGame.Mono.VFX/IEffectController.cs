namespace VGame.Mono.VFX
{
	public interface IEffectController
	{
		float InitTime { get; set; }

		bool AlwayLookAtCamera { get; }

		bool IsAllowInterrupt { get; }

		bool IsLightEffect { get; }

		float IsRandomRotateRangeOnZ { get; }

		bool IsFollow { get; }

		bool IsDynamicAngleCorrection { get; }

		bool IsSyncUnitLayer { get; }

		int ExpectLayer { get; }

		List<Animator> AnimatorList { get; set; }

		Action<GameObject, GameObject> OnCreate { get; set; }

		void DoAwake();

		void DoEnable();

		void DoDisable();

		void DoUpdate(float deltaTime);

		void Reset();

		void Play();

		void Pause();

		void Stop();

		void MoveTime(float time);

		float GetEffectMaxTime();

		void ClearTimelineBinds();

		bool CheckIsAllowFreeze();
	}
}
