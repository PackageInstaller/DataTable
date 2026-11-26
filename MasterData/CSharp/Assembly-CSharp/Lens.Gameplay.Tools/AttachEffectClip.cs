using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class AttachEffectClip : PlayableAsset, ITimelineClipAsset
{
	[Serializable]
	public class AttachInfo
	{
		public enum EditState
		{
			Error_UsingOriginal = -101,
			Error_IllegalPath = -102,
			None = 0,
			NotPack = 1,
			UsingPacked = 2
		}

		public const string ArtEffectDir = "Assets/Arts/Effect";

		public const string ArtOriginalDir = "Assets/Arts/Effect/Prefab";

		public const string ArtPackedDir = "Assets/Arts/Effect/Packed";

		public ExposedReference<Transform> effect;

		public string attachNodePath;

		public Vector3 attachPosition = Vector3.zero;

		public Vector3 attachRotation = Vector3.zero;

		public Vector3 attachScale = Vector3.one;

		public bool isDynamicEffect;

		public List<DynamicEffectConfig> weaponSkinConfigs = new List<DynamicEffectConfig>();

		[NonSerialized]
		public EditState editState;

		[NonSerialized]
		public GameObject effectObj;

		[NonSerialized]
		public string originAssetPath;

		[NonSerialized]
		public string packedAssetPath;

		public void InitEditInfo(PlayableGraph graph)
		{
		}
	}

	private static readonly List<ParticleSystem> k_EmptyParticlesList = new List<ParticleSystem>(0);

	private static readonly HashSet<ParticleSystem> s_SubEmitterCollector = new HashSet<ParticleSystem>();

	[SerializeField]
	public ExposedReference<Transform> effectParent;

	[SerializeField]
	public ExposedReference<Transform> unitParent;

	[SerializeField]
	public ExposedReference<Transform> timelineRoot;

	[SerializeField]
	public List<AttachInfo> attachInfos;

	public AttachEffectPlayable template = new AttachEffectPlayable();

	public AttachEffectPlayable myTemplate;

	public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public bool RuntimeUpdateParticle => false;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		if (!Application.isPlaying && attachInfos != null && attachInfos.Count > 0)
		{
			foreach (AttachInfo attachInfo in attachInfos)
			{
				attachInfo.InitEditInfo(graph);
			}
		}
		ScriptPlayable<AttachEffectPlayable> scriptPlayable = ScriptPlayable<AttachEffectPlayable>.Create(graph, template);
		AttachEffectPlayable attachEffectPlayable = (myTemplate = scriptPlayable.GetBehaviour());
		List<AttachEffectPlayable.AttachInfo> infos = ConvertAttachInfo(graph, attachInfos);
		attachEffectPlayable.Initialize(owner, infos, effectParent.Resolve(graph.GetResolver()), unitParent.Resolve(graph.GetResolver()), timelineRoot.Resolve(graph.GetResolver()));
		if (RuntimeUpdateParticle)
		{
			List<Playable> list = new List<Playable>();
			list.Add(scriptPlayable);
			IList<ParticleSystem> controllableParticleSystems = GetControllableParticleSystems(graph);
			SearchHierarchyAndConnectParticleSystem(controllableParticleSystems, graph, list);
			return ConnectPlayablesToMixer(graph, list);
		}
		return scriptPlayable;
	}

	private IList<ParticleSystem> GetControllableParticleSystems(PlayableGraph graph)
	{
		List<ParticleSystem> list = new List<ParticleSystem>();
		HashSet<Transform> hashSet = new HashSet<Transform>();
		if (attachInfos != null)
		{
			foreach (AttachInfo attachInfo in attachInfos)
			{
				Transform transform = attachInfo.effect.Resolve(graph.GetResolver());
				if ((bool)transform && hashSet.Add(transform))
				{
					GetControllableParticleSystems(transform, list, s_SubEmitterCollector);
				}
			}
		}
		s_SubEmitterCollector.Clear();
		return list;
	}

	private static void GetControllableParticleSystems(Transform t, ICollection<ParticleSystem> roots, HashSet<ParticleSystem> subEmitters)
	{
		ParticleSystem component = t.GetComponent<ParticleSystem>();
		if (component != null && !subEmitters.Contains(component))
		{
			roots.Add(component);
			CacheSubEmitters(component, subEmitters);
		}
		for (int i = 0; i < t.childCount; i++)
		{
			GetControllableParticleSystems(t.GetChild(i), roots, subEmitters);
		}
	}

	private static void CacheSubEmitters(ParticleSystem ps, HashSet<ParticleSystem> subEmitters)
	{
		if (!(ps == null))
		{
			for (int i = 0; i < ps.subEmitters.subEmittersCount; i++)
			{
				subEmitters.Add(ps.subEmitters.GetSubEmitterSystem(i));
			}
		}
	}

	private void SearchHierarchyAndConnectParticleSystem(IEnumerable<ParticleSystem> particleSystems, PlayableGraph graph, List<Playable> outplayables)
	{
		foreach (ParticleSystem particleSystem in particleSystems)
		{
			if (particleSystem != null)
			{
				outplayables.Add(ParticleControlPlayable.Create(graph, particleSystem, (uint)UnityEngine.Random.Range(1, 10000)));
			}
		}
	}

	private static Playable ConnectPlayablesToMixer(PlayableGraph graph, List<Playable> playables)
	{
		Playable playable = Playable.Create(graph, playables.Count);
		for (int i = 0; i != playables.Count; i++)
		{
			ConnectMixerAndPlayable(graph, playable, playables.get_Item(i), i);
		}
		playable.SetPropagateSetTime(value: true);
		return playable;
	}

	private static void ConnectMixerAndPlayable(PlayableGraph graph, Playable mixer, Playable playable, int portIndex)
	{
		graph.Connect(playable, 0, mixer, portIndex);
		mixer.SetInputWeight(playable, 1f);
	}

	private static List<AttachEffectPlayable.AttachInfo> ConvertAttachInfo(PlayableGraph graph, List<AttachInfo> infos)
	{
		if (infos == null || infos.Count == 0)
		{
			return null;
		}
		List<AttachEffectPlayable.AttachInfo> list = new List<AttachEffectPlayable.AttachInfo>();
		foreach (AttachInfo info in infos)
		{
			AttachEffectPlayable.AttachInfo item = new AttachEffectPlayable.AttachInfo
			{
				effect = info.effect.Resolve(graph.GetResolver()),
				attachNodePath = info.attachNodePath,
				attachPosition = info.attachPosition,
				attachRotation = info.attachRotation,
				attachScale = info.attachScale,
				isDynamicEffect = info.isDynamicEffect,
				weaponSkinConfigs = info.weaponSkinConfigs
			};
			list.Add(item);
		}
		return list;
	}

	private void OnDestroy()
	{
		myTemplate = null;
	}
}
