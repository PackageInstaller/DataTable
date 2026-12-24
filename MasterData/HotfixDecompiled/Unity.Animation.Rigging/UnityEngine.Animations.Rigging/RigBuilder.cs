namespace UnityEngine.Animations.Rigging
{
	[DefaultExecutionOrder(110000)]
	[RequireComponent(typeof(Animator))]
	[AddComponentMenu("Animation Rigging/Setup/Rig Builder")]
	[DisallowMultipleComponent]
	[ExecuteInEditMode]
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.animation.rigging@1.4/manual/RiggingWorkflow.html#rig-builder-component")]
	public class RigBuilder : MonoBehaviour, IAnimationWindowPreview, IRigEffectorHolder
	{
		public delegate void OnAddRigBuilderCallback(RigBuilder rigBuilder);

		public delegate void OnRemoveRigBuilderCallback(RigBuilder rigBuilder);

		internal const int k_RuntimeIKExecutionOrder = 110000;

		[SerializeField]
		private List<RigLayer> m_RigLayers;

		private IRigLayer[] m_RuntimeRigLayers;

		private SyncSceneToStreamLayer m_SyncSceneToStreamLayer;

		private RigIKRuntime m_RuntimeIK;

		private Animator m_RuntimeAnimator;

		private bool m_ManualEvaluation;

		private DirectorUpdateMode m_PreviousGraphUpdateMode = DirectorUpdateMode.GameTime;

		[SerializeField]
		private List<RigEffectorData> m_Effectors = new List<RigEffectorData>();

		private bool m_IsInPreview;

		public static OnAddRigBuilderCallback onAddRigBuilder;

		public static OnRemoveRigBuilderCallback onRemoveRigBuilder;

		public bool isRuntimeIK => m_RuntimeIK != null;

		public bool isBuilt
		{
			get
			{
				if (m_RuntimeIK == null)
				{
					return graph.IsValid();
				}
				return true;
			}
		}

		public bool isManualEvaluation
		{
			get
			{
				if (!m_ManualEvaluation)
				{
					return false;
				}
				if (m_RuntimeIK != null)
				{
					return true;
				}
				if (graph.IsValid())
				{
					return graph.GetTimeUpdateMode() == DirectorUpdateMode.Manual;
				}
				return false;
			}
		}

		public List<RigLayer> layers
		{
			get
			{
				if (m_RigLayers == null)
				{
					m_RigLayers = new List<RigLayer>();
				}
				return m_RigLayers;
			}
			set
			{
				m_RigLayers = value;
			}
		}

		private SyncSceneToStreamLayer syncSceneToStreamLayer
		{
			get
			{
				if (m_SyncSceneToStreamLayer == null)
				{
					m_SyncSceneToStreamLayer = new SyncSceneToStreamLayer();
				}
				return m_SyncSceneToStreamLayer;
			}
			set
			{
				m_SyncSceneToStreamLayer = value;
			}
		}

		public PlayableGraph graph { get; private set; }

		private void OnEnable()
		{
			if (Application.isPlaying)
			{
				Build();
			}
			onAddRigBuilder?.Invoke(this);
		}

		private void OnDisable()
		{
			if (Application.isPlaying)
			{
				Clear();
			}
			onRemoveRigBuilder?.Invoke(this);
		}

		private void OnDestroy()
		{
			Clear();
		}

		public void Evaluate(float deltaTime)
		{
			if (m_RuntimeIK != null)
			{
				SolveRuntimeIK();
			}
			else if (graph.IsValid())
			{
				SyncLayers();
				graph.Evaluate(deltaTime);
			}
		}

		private void Update()
		{
			if (graph.IsValid())
			{
				SyncLayers();
			}
		}

		private void LateUpdate()
		{
			if (m_RuntimeIK != null && !m_ManualEvaluation)
			{
				SolveRuntimeIK();
			}
		}

		private void SolveRuntimeIK()
		{
			if (!(m_RuntimeAnimator == null) && m_RuntimeAnimator.isActiveAndEnabled)
			{
				m_RuntimeIK.Solve();
			}
		}

		public bool SetManualEvaluation(bool manual)
		{
			if (graph.IsValid())
			{
				DirectorUpdateMode timeUpdateMode = graph.GetTimeUpdateMode();
				if (manual && timeUpdateMode != DirectorUpdateMode.Manual)
				{
					m_PreviousGraphUpdateMode = timeUpdateMode;
					graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
				}
				else if (!manual && m_ManualEvaluation && timeUpdateMode == DirectorUpdateMode.Manual)
				{
					graph.SetTimeUpdateMode(m_PreviousGraphUpdateMode);
				}
				m_ManualEvaluation = manual;
				return true;
			}
			if (manual && m_RuntimeIK == null)
			{
				return false;
			}
			m_ManualEvaluation = manual;
			return true;
		}

		public void SyncLayers()
		{
			if (m_RuntimeRigLayers == null)
			{
				return;
			}
			syncSceneToStreamLayer.Update(m_RuntimeRigLayers);
			int i = 0;
			for (int num = m_RuntimeRigLayers.Length; i < num; i++)
			{
				if (m_RuntimeRigLayers[i].IsValid() && m_RuntimeRigLayers[i].active)
				{
					m_RuntimeRigLayers[i].Update();
				}
			}
		}

		public bool Build()
		{
			if (m_IsInPreview)
			{
				return false;
			}
			Clear();
			Animator component = GetComponent<Animator>();
			if (component == null || layers.Count == 0)
			{
				return false;
			}
			if (Application.isPlaying)
			{
				return BuildRuntimeIK(component);
			}
			IRigLayer[] runtimeRigLayers = layers.ToArray();
			m_RuntimeRigLayers = runtimeRigLayers;
			graph = RigBuilderUtils.BuildPlayableGraph(component, m_RuntimeRigLayers, syncSceneToStreamLayer);
			if (!graph.IsValid())
			{
				return false;
			}
			graph.Play();
			return true;
		}

		public bool Build(PlayableGraph graph)
		{
			if (m_IsInPreview)
			{
				return false;
			}
			Clear();
			Animator component = GetComponent<Animator>();
			if (component == null || layers.Count == 0)
			{
				return false;
			}
			if (Application.isPlaying)
			{
				return BuildRuntimeIK(component);
			}
			IRigLayer[] runtimeRigLayers = layers.ToArray();
			m_RuntimeRigLayers = runtimeRigLayers;
			RigBuilderUtils.BuildPlayableGraph(graph, component, m_RuntimeRigLayers, syncSceneToStreamLayer);
			return true;
		}

		public bool BuildSceneIK()
		{
			if (m_RuntimeIK != null)
			{
				return true;
			}
			if (m_IsInPreview || graph.IsValid())
			{
				return false;
			}
			Animator component = GetComponent<Animator>();
			if (component == null || layers.Count == 0)
			{
				return false;
			}
			return BuildRuntimeIK(component);
		}

		private bool BuildRuntimeIK(Animator animator)
		{
			m_RuntimeAnimator = animator;
			m_RuntimeIK = RigIKRuntime.Create(layers);
			return m_RuntimeIK != null;
		}

		public void Clear()
		{
			if (m_RuntimeIK != null)
			{
				m_RuntimeIK.Reset();
				m_RuntimeIK = null;
			}
			m_RuntimeAnimator = null;
			if (m_IsInPreview)
			{
				return;
			}
			if (graph.IsValid())
			{
				graph.Destroy();
			}
			if (m_RuntimeRigLayers != null)
			{
				IRigLayer[] runtimeRigLayers = m_RuntimeRigLayers;
				for (int i = 0; i < runtimeRigLayers.Length; i++)
				{
					runtimeRigLayers[i].Reset();
				}
				m_RuntimeRigLayers = null;
			}
			syncSceneToStreamLayer.Reset();
		}

		public void StartPreview()
		{
			m_IsInPreview = true;
			if (!enabled)
			{
				return;
			}
			if (m_RuntimeRigLayers == null)
			{
				IRigLayer[] runtimeRigLayers = layers.ToArray();
				m_RuntimeRigLayers = runtimeRigLayers;
			}
			Animator component = GetComponent<Animator>();
			if (component != null)
			{
				IRigLayer[] runtimeRigLayers = m_RuntimeRigLayers;
				for (int i = 0; i < runtimeRigLayers.Length; i++)
				{
					runtimeRigLayers[i].Initialize(component);
				}
			}
		}

		public void StopPreview()
		{
			m_IsInPreview = false;
			if (enabled && !Application.isPlaying)
			{
				Clear();
			}
		}

		public void UpdatePreviewGraph(PlayableGraph graph)
		{
			if (!enabled || !graph.IsValid() || m_RuntimeRigLayers == null)
			{
				return;
			}
			syncSceneToStreamLayer.Update(m_RuntimeRigLayers);
			IRigLayer[] runtimeRigLayers = m_RuntimeRigLayers;
			foreach (IRigLayer rigLayer in runtimeRigLayers)
			{
				if (rigLayer.IsValid() && rigLayer.active)
				{
					rigLayer.Update();
				}
			}
		}

		public Playable BuildPreviewGraph(PlayableGraph graph, Playable inputPlayable)
		{
			if (!enabled)
			{
				return inputPlayable;
			}
			if (m_RuntimeRigLayers == null)
			{
				StartPreview();
			}
			Animator component = GetComponent<Animator>();
			if (component == null || m_RuntimeRigLayers == null || m_RuntimeRigLayers.Length == 0)
			{
				return inputPlayable;
			}
			foreach (RigBuilderUtils.PlayableChain item in RigBuilderUtils.BuildPlayables(component, graph, m_RuntimeRigLayers, syncSceneToStreamLayer))
			{
				if (item.playables != null && item.playables.Length != 0)
				{
					item.playables[0].AddInput(inputPlayable, 0, 1f);
					inputPlayable = item.playables[item.playables.Length - 1];
				}
			}
			return inputPlayable;
		}
	}
}
