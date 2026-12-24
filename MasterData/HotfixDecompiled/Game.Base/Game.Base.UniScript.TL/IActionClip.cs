namespace Game.Base.UniScript.TL
{
	public interface IActionClip : IDirectable, IHasHandler
	{
		new IDirector root { get; }

		new IDirectable parent { get; }

		new IActor actor { get; }

		object rootNode { get; }

		new FP startTime { get; set; }

		new FP endTime { get; set; }

		new bool isCollapsed { get; }

		new bool isLocked { get; }

		FP length { get; set; }

		string info { get; }

		bool isValid { get; }

		bool preSample { get; }

		void OnRootPlay();

		void PostCreate(IDirectable parent);

		void Validate();

		new void Validate(IDirector root, IDirectable parent);

		IActionClip GetPreviousClip();

		IActionClip GetNextClip();

		void OnPause(bool inEditor = false);

		void OnResume(bool inEditor = false);
	}
}
