namespace Slate
{
	public interface IDirectable
	{
		IDirector root { get; }

		IDirectable parent { get; }

		IEnumerable<IDirectable> children { get; }

		IDirector parentCutscene { get; }

		GameObject actor { get; }

		string name { get; }

		bool isActive { get; }

		bool isCollapsed { get; }

		bool isLocked { get; }

		float startTime { get; }

		float endTime { get; }

		float blendIn { get; }

		float blendOut { get; }

		bool canCrossBlend { get; }

		bool loop { get; }

		void Validate(IDirector root, IDirectable parent, IDirector parentCutscene);

		bool Initialize();

		void Enter();

		void Exit();

		void Update(float time, float previousTime);

		void ReverseEnter();

		void Reverse();

		void RootEnabled();

		void RootUpdated(float time, float previousTime);

		void RootDisabled();

		void RootDestroyed();

		void RootPreDisabled();
	}
}
