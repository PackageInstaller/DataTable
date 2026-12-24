namespace StoryFlowSys
{
	[ExecuteAlways]
	[DefaultExecutionOrder(100000)]
	public class StoryFlowAnimCore : MonoSingleton<StoryFlowAnimCore>
	{
		private float _speed = 1f;

		private bool _evaluationRequested;

		private StoryFlowEvaluationFlushPoint _flushPoint;

		public List<LogicPerformGraphBase> LogicPerformGraphs { get; private set; }

		public float Speed
		{
			get
			{
				if (_speed == 0f)
				{
					return 1E-06f;
				}
				return _speed;
			}
			set
			{
				_speed = value;
			}
		}

		public float DurationTime { get; set; }

		public static float StoryDeltaTime
		{
			get
			{
				if (!MonoSingleton<StoryFlowAnimCore>.HasInstance())
				{
					return 0f;
				}
				return ((StoryFlowAnimCore)(MonoSingleton<StoryFlowAnimCore>.instance)).DurationTime;
			}
		}

		protected override void Init()
		{
			((MonoSingleton<StoryFlowAnimCore>)(this)).Init();
			((StoryFlowAnimCore)(this)).LogicPerformGraphs = (List<LogicPerformGraphBase>)(new List<LogicPerformGraphBase>());
			StoryFlowActorLifecycle.Initialize();
		}

		protected override void Uninit()
		{
			((MonoSingleton<StoryFlowAnimCore>)(this)).Uninit();
			StoryFlowActorLifecycle.Shutdown();
			((StoryFlowAnimCore)(this)).RemoveAllLogicPerformGraphs();
		}

		public void AddNewLogicPerformGraph(LogicPerformGraphBase logicCharacterPerform)
		{
			if (((StoryFlowAnimCore)(this)).LogicPerformGraphs != null && !((StoryFlowAnimCore)(this)).LogicPerformGraphs.Contains(logicCharacterPerform))
			{
				((StoryFlowAnimCore)(this)).LogicPerformGraphs.Add(logicCharacterPerform);
			}
		}

		public void RemoveLogicPerformGraph(LogicPerformGraphBase logicCharacterPerform)
		{
			if (((StoryFlowAnimCore)(this)).LogicPerformGraphs != null && ((StoryFlowAnimCore)(this)).LogicPerformGraphs.Contains(logicCharacterPerform))
			{
				((StoryFlowAnimCore)(this)).LogicPerformGraphs.Remove(logicCharacterPerform);
			}
		}

		private void RemoveAllLogicPerformGraphs()
		{
			if (((StoryFlowAnimCore)(this)).LogicPerformGraphs != null)
			{
				((StoryFlowAnimCore)(this)).LogicPerformGraphs.Clear();
			}
		}

		public void RequestEvaluation()
		{
			if (!Application.isPlaying)
			{
				((StoryFlowAnimCore)(this)).EvaluateGraphs(((0)) != 0);
				return;
			}
			if ((UnityEngine.Object)(_flushPoint) == (UnityEngine.Object)(null))
			{
				_flushPoint = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<StoryFlowEvaluationFlushPoint>();
			}
			_evaluationRequested = true;
		}

		public static void FlushPendingEvaluations()
		{
			if (MonoSingleton<StoryFlowAnimCore>.HasInstance())
			{
				StoryFlowAnimCore storyFlowAnimCore = MonoSingleton<StoryFlowAnimCore>.instance;
				if (storyFlowAnimCore._evaluationRequested)
				{
					storyFlowAnimCore._evaluationRequested = false;
					((StoryFlowAnimCore)(storyFlowAnimCore)).EvaluateGraphs(((0)) != 0);
				}
			}
		}

		public static void NotifyPlaybackStarted()
		{
			if (!MonoSingleton<StoryFlowAnimCore>.HasInstance() || ((StoryFlowAnimCore)(MonoSingleton<StoryFlowAnimCore>.instance)).LogicPerformGraphs == null)
			{
				return;
			}
			List<LogicPerformGraphBase> list = ((StoryFlowAnimCore)(MonoSingleton<StoryFlowAnimCore>.instance)).LogicPerformGraphs;
			for (int i = 0; i < list.Count; i++)
			{
				if (StoryFlowAnimCore.IsDriven((LogicPerformGraphBase)(list[i])))
				{
					((LogicPerformGraphBase)(list[i])).OnPlaybackStarted();
				}
			}
		}

		private static bool IsDriven(LogicPerformGraphBase graph)
		{
			if ((UnityEngine.Object)(graph) != (UnityEngine.Object)(null) && ((Behaviour)(graph)).enabled && ((GameObject)(((UnityEngine.Component)(graph)).gameObject)).activeInHierarchy)
			{
				return !((LogicPerformGraphBase)(graph)).IsDormant;
			}
			return false;
		}

		private void EvaluateGraphs(bool force)
		{
			if (((StoryFlowAnimCore)(this)).LogicPerformGraphs == null)
			{
				return;
			}
			foreach (LogicPerformGraphBase item in ((StoryFlowAnimCore)(this)).LogicPerformGraphs)
			{
				if (StoryFlowAnimCore.IsDriven((LogicPerformGraphBase)(item)))
				{
					((LogicPerformGraphBase)(item)).EvaluateDirty(((force ? ((byte)1) : ((byte)0))) != 0);
				}
			}
		}

		private void Update()
		{
			((StoryFlowAnimCore)(this)).DurationTime = (Time.deltaTime * ((StoryFlowAnimCore)(this)).Speed);
			if (Application.isPlaying)
			{
				((StoryFlowAnimCore)(this)).UpdateLogicPerformGraph(((0)) != 0, (((StoryFlowAnimCore)(this)).DurationTime));
			}
		}

		private void LateUpdate()
		{
			((StoryFlowAnimCore)(this)).FlushBodyRootMotion();
			if (Application.isPlaying)
			{
				((StoryFlowAnimCore)(this)).LateUpdateLogicPerformGraph(((0)) != 0, (((StoryFlowAnimCore)(this)).DurationTime));
			}
		}

		private void FlushBodyRootMotion()
		{
			if (((StoryFlowAnimCore)(this)).LogicPerformGraphs == null)
			{
				return;
			}
			for (int i = 0; i < ((StoryFlowAnimCore)(this)).LogicPerformGraphs.Count; i++)
			{
				CharacterPerformGraph characterPerformGraph = ((StoryFlowAnimCore)(this)).LogicPerformGraphs[i] as CharacterPerformGraph;
				if ((UnityEngine.Object)(characterPerformGraph) != (UnityEngine.Object)(null) && StoryFlowAnimCore.IsDriven((LogicPerformGraphBase)(characterPerformGraph)))
				{
					((CharacterPerformGraph)(characterPerformGraph)).FlushBodyRootMotion();
				}
			}
		}

		private void UpdateLogicPerformGraph(bool evaluateImmediately = false, float deltaTime = 1E-06f)
		{
			if (((StoryFlowAnimCore)(this)).LogicPerformGraphs == null)
			{
				return;
			}
			foreach (LogicPerformGraphBase item in ((StoryFlowAnimCore)(this)).LogicPerformGraphs)
			{
				if (StoryFlowAnimCore.IsDriven((LogicPerformGraphBase)(item)))
				{
					((LogicPerformGraphBase)(item)).Move((deltaTime), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0);
				}
			}
		}

		private void LateUpdateLogicPerformGraph(bool evaluateImmediately = false, float deltaTime = 1E-06f)
		{
			if (((StoryFlowAnimCore)(this)).LogicPerformGraphs == null)
			{
				return;
			}
			foreach (LogicPerformGraphBase item in ((StoryFlowAnimCore)(this)).LogicPerformGraphs)
			{
				if (StoryFlowAnimCore.IsDriven((LogicPerformGraphBase)(item)))
				{
					((LogicPerformGraphBase)(item)).MovePostProcess((deltaTime), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0);
				}
			}
		}

		private void UpdateLogicPerformGraphInEditorMode(float deltaTime = 1E-06f)
		{
			if (((StoryFlowAnimCore)(this)).LogicPerformGraphs == null)
			{
				return;
			}
			foreach (LogicPerformGraphBase item in ((StoryFlowAnimCore)(this)).LogicPerformGraphs)
			{
				if (StoryFlowAnimCore.IsDriven((LogicPerformGraphBase)(item)))
				{
					((LogicPerformGraphBase)(item)).MoveInEditorMode((deltaTime));
				}
			}
		}

		private void LateUpdateLogicPerformGraphInEditorMode(float deltaTime = 1E-06f)
		{
			if (((StoryFlowAnimCore)(this)).LogicPerformGraphs == null)
			{
				return;
			}
			foreach (LogicPerformGraphBase item in ((StoryFlowAnimCore)(this)).LogicPerformGraphs)
			{
				if (StoryFlowAnimCore.IsDriven((LogicPerformGraphBase)(item)))
				{
					((LogicPerformGraphBase)(item)).MovePostProcessInEditorMode((deltaTime));
				}
			}
		}
	}
}
