namespace StoryFlowSys
{
	public abstract class LogicPerformGraphBase : MonoBehaviour
	{
		protected readonly DirectorUpdateMode UpdateMode = DirectorUpdateMode.GameTime;

		public bool IsDormant { get; internal set; }

		private void Awake()
		{
			((LogicPerformGraphBase)(this)).Init();
		}

		public abstract void Move(float deltaTime, bool evaluateImmediately);

		public abstract void MovePostProcess(float deltaTime, bool evaluateImmediately);

		public virtual void OnPlaybackStarted()
		{
		}

		public abstract void MoveInEditorMode(float deltaTime);

		public abstract void MovePostProcessInEditorMode(float deltaTime);

		public abstract void EvaluateDirty(bool force);

		protected abstract void MarkOutputsDirty();

		protected abstract void Destroy();

		protected virtual void OnEnable()
		{
			((LogicPerformGraphBase)(this)).Init();
			((LogicPerformGraphBase)(this)).MarkOutputsDirty();
		}

		protected virtual void OnDisable()
		{
			((LogicPerformGraphBase)(this)).UnInit();
		}

		private void OnDestroy()
		{
			((LogicPerformGraphBase)(this)).Destroy();
			((LogicPerformGraphBase)(this)).UnInit();
		}

		protected virtual void Init()
		{
			if (!MonoSingleton<StoryFlowAnimCore>.HasInstance())
			{
				MonoSingleton<StoryFlowAnimCore>.CreateInstance();
			}
			((StoryFlowAnimCore)(MonoSingleton<StoryFlowAnimCore>.instance)).AddNewLogicPerformGraph((LogicPerformGraphBase)(this));
		}

		protected virtual void UnInit()
		{
			if (MonoSingleton<StoryFlowAnimCore>.HasInstance())
			{
				((StoryFlowAnimCore)(MonoSingleton<StoryFlowAnimCore>.instance)).RemoveLogicPerformGraph((LogicPerformGraphBase)(this));
			}
		}
	}
}
