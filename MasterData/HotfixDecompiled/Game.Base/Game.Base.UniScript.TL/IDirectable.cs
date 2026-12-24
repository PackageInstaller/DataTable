namespace Game.Base.UniScript.TL
{
	public interface IDirectable
	{
		int UID { get; set; }

		int ID { get; set; }

		IDirector root { get; }

		IDirectable parent { get; }

		IEnumerable<IDirectable> children { get; }

		IActor actor { get; }

		string name { get; }

		bool isActive { get; set; }

		bool isCollapsed { get; }

		bool isLocked { get; }

		FP startTime { get; }

		FP endTime { get; }

		FP blendIn { get; }

		FP blendOut { get; }

		void Validate(IDirector root, IDirectable parent);

		bool Initialize();

		void Enter();

		void Exit();

		void Update(FP time, FP previousTime);

		void TimeUpdate(FP time, FP previousTime);

		void ReverseEnter();

		void Reverse();

		void RootEnabled();

		void RootUpdated(FP time, FP previousTime);

		void RootDisabled();

		void RootDestroyed();
	}
}
