using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class LocalStagger : MonoBehaviour
{
	[Serializable]
	public class ChainConfig
	{
		public string name;

		public Transform start;

		public Transform end;
	}

	private class NodeHistory
	{
		public Vector3 pos;

		public Quaternion rot;
	}

	private class ChainRuntime
	{
		public ChainConfig config;

		public readonly List<Transform> nodes = new List<Transform>();

		public List<Quaternion> cachedPose;

		public bool isCached;
	}

	[Header("Effect Speed Sync")]
	[Tooltip("是否启用特效速度同步，使特效速度匹配末端肢体节奏")]
	public bool enableEffectSpeedSync = true;

	[Tooltip("实体引用，用于调整特效速度。如果为空，将尝试从父级查找")]
	public EntityHandle entityHandle;

	[Header("Root Transform")]
	[Tooltip("根节点，历史记录的位置旋转相对于此节点。默认为脚本所在的Transform")]
	public Transform root;

	[Header("Chains")]
	public List<ChainConfig> chains = new List<ChainConfig>();

	[Tooltip("链上节点权重曲线，横轴为节点归一化位置(0-1)，纵轴为权重")]
	public AnimationCurve chainWeightCurve = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(1f, 1f));

	[Header("History")]
	[Tooltip("历史记录最大数量，超过此数量会删除最旧的记录")]
	public int maxHistoryCount = 100;

	[Header("Time Weight Curve")]
	public AnimationCurve weightCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.7f, 1f), new Keyframe(1f, 0f));

	private readonly Dictionary<string, ChainRuntime> chainLookup = new Dictionary<string, ChainRuntime>();

	private readonly List<ChainRuntime> activeChains = new List<ChainRuntime>();

	private bool playing;

	private float timer;

	private float duration;

	private int frameCounter;

	private float lastEffectSpeed = 1f;

	private bool effectSpeedInitialized;

	private float TimeScale
	{
		get
		{
			if (entityHandle == null || !entityHandle.IsValid())
			{
				return 1f;
			}
			return entityHandle.GetEntity<AliveEntity>()?.timeScale ?? 1f;
		}
	}

	private void Awake()
	{
		if (root == null)
		{
			root = transform;
		}
		RebuildRuntime();
		TryFindEntityHandle();
	}

	private void Start()
	{
		IModel component = GetComponent<IModel>();
		if (component == null)
		{
			return;
		}
		Transform transform = component.GetTransform("RightHandWeapon");
		Transform transform2 = component.GetTransform("Hips");
		Transform transform3 = component.GetTransform("LeftHandWeapon");
		if (transform2 != null && transform != null)
		{
			ChainConfig item = new ChainConfig
			{
				name = "RightHandWeapon",
				start = transform2,
				end = transform
			};
			if (!chains.Exists((ChainConfig c) => c != null && c.name == "RightHandWeapon"))
			{
				chains.Add(item);
			}
		}
		if (transform2 != null && transform3 != null)
		{
			ChainConfig item2 = new ChainConfig
			{
				name = "LeftHandWeapon",
				start = transform2,
				end = transform3
			};
			if (!chains.Exists((ChainConfig c) => c != null && c.name == "LeftHandWeapon"))
			{
				chains.Add(item2);
			}
		}
		RebuildRuntime();
	}

	private void OnValidate()
	{
		RebuildRuntime();
	}

	private void TryFindEntityHandle()
	{
		if (entityHandle != null && entityHandle.IsValid())
		{
			return;
		}
		Transform parent = transform;
		while (parent != null)
		{
			foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
			{
				AliveEntity entity = allEntity.GetEntity<AliveEntity>();
				if (entity != null && entity.data != null && entity.data.transform != null && (entity.data.transform.GetRawTransform() == parent || IsChildOf(parent, entity.data.transform.GetRawTransform())))
				{
					entityHandle = allEntity;
					return;
				}
			}
			parent = parent.parent;
		}
	}

	private bool IsChildOf(Transform child, Transform parent)
	{
		if (parent == null || child == null)
		{
			return false;
		}
		Transform transform = child;
		while (transform != null)
		{
			if (transform == parent)
			{
				return true;
			}
			transform = transform.parent;
		}
		return false;
	}

	public void Play(float duration, params string[] chainNames)
	{
		if (chainNames == null || chainNames.Length == 0)
		{
			return;
		}
		RebuildRuntime();
		this.duration = Mathf.Max(0.01f, duration);
		timer = 0f;
		frameCounter = 0;
		playing = false;
		activeChains.Clear();
		foreach (string text in chainNames)
		{
			if (!string.IsNullOrEmpty(text) && chainLookup.TryGetValue(text, out var value) && value.nodes.Count != 0)
			{
				activeChains.Add(value);
			}
		}
		if (activeChains.Count != 0)
		{
			if (root == null)
			{
				root = transform;
			}
			effectSpeedInitialized = false;
			lastEffectSpeed = 1f;
			CachePose();
			playing = true;
		}
	}

	public void Stop()
	{
		playing = false;
		if (enableEffectSpeedSync && entityHandle != null && entityHandle.IsValid())
		{
			MediaPackUtility.ChangeEffectSpeed(entityHandle, 1f * TimeScale);
			lastEffectSpeed = 1f;
		}
		effectSpeedInitialized = false;
	}

	private void LateUpdate()
	{
		if (playing && entityHandle != null && entityHandle.IsValid())
		{
			timer += Time.deltaTime * TimeScale;
			frameCounter++;
			UpdateChains();
			if (enableEffectSpeedSync && entityHandle != null && entityHandle.IsValid())
			{
				UpdateEffectSpeed();
			}
		}
	}

	private void CachePose()
	{
		foreach (ChainRuntime activeChain in activeChains)
		{
			int count = activeChain.nodes.Count;
			if (count == 0 || activeChain.isCached)
			{
				continue;
			}
			if (activeChain.cachedPose == null)
			{
				activeChain.cachedPose = new List<Quaternion>(count);
			}
			activeChain.cachedPose.Clear();
			for (int i = 0; i < count; i++)
			{
				Transform transform = activeChain.nodes.get_Item(i);
				if (!(transform == null))
				{
					activeChain.cachedPose.Add(transform.localRotation);
				}
			}
			activeChain.isCached = true;
		}
	}

	private void UpdateChains()
	{
		float time = Mathf.Clamp01(timer / duration);
		float num = weightCurve.Evaluate(time);
		if (timer >= duration)
		{
			playing = false;
			foreach (ChainRuntime activeChain in activeChains)
			{
				activeChain.isCached = false;
			}
			if (enableEffectSpeedSync && entityHandle != null && entityHandle.IsValid())
			{
				MediaPackUtility.ChangeEffectSpeed(entityHandle, 1f * TimeScale);
				lastEffectSpeed = 1f;
			}
			return;
		}
		foreach (ChainRuntime activeChain2 in activeChains)
		{
			int count = activeChain2.nodes.Count;
			if (count == 0)
			{
				continue;
			}
			for (int i = 0; i < count; i++)
			{
				Transform transform = activeChain2.nodes.get_Item(i);
				if (!(transform == null))
				{
					float time2;
					if (count > 2)
					{
						time2 = ((i >= count - 2) ? 1f : ((float)i / (float)(count - 2)));
					}
					else
					{
						time2 = ((i == 0) ? 0f : 1f);
					}
					float num2 = chainWeightCurve.Evaluate(time2);
					float num3 = num * num2;
					if (!(num3 < 0f))
					{
						num3 = Mathf.Clamp01(num3);
						transform.localRotation = Quaternion.Slerp(transform.localRotation, activeChain2.cachedPose.get_Item(i), num3);
					}
				}
			}
		}
	}

	private void UpdateEffectSpeed()
	{
		if (activeChains.Count != 0)
		{
			if (root == null)
			{
				root = transform;
			}
			float time = 1f;
			float num = chainWeightCurve.Evaluate(time);
			float num2 = Mathf.Clamp01(timer / duration);
			float num3 = weightCurve.Evaluate(num2) * num;
			float num4 = 0.01f;
			float time2 = Mathf.Clamp01(num2 + num4);
			float num5 = (weightCurve.Evaluate(time2) * num - num3) / num4;
			float num6 = 2f;
			float b = 1f - num3 - num5 * num6;
			b = Mathf.Max(0.01f, b);
			MediaPackUtility.ChangeEffectSpeed(entityHandle, b * TimeScale);
		}
	}

	private void RebuildRuntime()
	{
		chainLookup.Clear();
		if (chains == null)
		{
			return;
		}
		foreach (ChainConfig chain in chains)
		{
			if (chain != null && !string.IsNullOrEmpty(chain.name) && !chainLookup.ContainsKey(chain.name))
			{
				ChainRuntime chainRuntime = new ChainRuntime
				{
					config = chain
				};
				if (TryBuildNodes(chain, chainRuntime))
				{
					chainRuntime.isCached = false;
					chainLookup.Add(chain.name, chainRuntime);
				}
			}
		}
	}

	private bool TryBuildNodes(ChainConfig cfg, ChainRuntime runtime)
	{
		runtime.nodes.Clear();
		if (cfg.start == null || cfg.end == null)
		{
			return false;
		}
		if (!FindPath(cfg.start, cfg.end, runtime.nodes))
		{
			return false;
		}
		return true;
	}

	private bool FindPath(Transform current, Transform target, List<Transform> path)
	{
		path.Add(current);
		if (current == target)
		{
			return true;
		}
		for (int i = 0; i < current.childCount; i++)
		{
			if (FindPath(current.GetChild(i), target, path))
			{
				return true;
			}
		}
		path.RemoveAt(path.Count - 1);
		return false;
	}
}
