using System;
using System.Collections.Generic;
using Gameplay.Modules.HomeDorm.Runtime;
using Lens.Framework.Animancer;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessCharacterStockingAnimancerControl : MonoBehaviour
{
	[Serializable]
	public struct StockingConfig
	{
		public HomeDormRoleStockingsController.E_HomeDormRoleStockingsType type;

		public HomeDormRoleStockingsCurveConfig curveConfig;
	}

	public AnimancerComponent PlayableAnimancer;

	private Animator m_Animator;

	public HomeDormRoleStockingsController StockingsController;

	public bool NeedLookAt = true;

	[SerializeField]
	public List<StockingConfig> curveConfigs = new List<StockingConfig>();

	public bool DebugMode;

	private HomeDormRoleStockingsTest _debugIndicator;

	private bool m_isInit;

	public DormProcessCharacterActor TargetActor;

	private HashSet<int> m_playingLayerIndex = new HashSet<int>();

	private void Init()
	{
		if (m_isInit)
		{
			return;
		}
		if (TargetActor == null)
		{
			TargetActor = base.gameObject.GetComponentInChildren<DormProcessCharacterActor>(includeInactive: true);
		}
		if (m_Animator == null && TargetActor.GetEntityGo != null)
		{
			m_Animator = TargetActor.GetEntityGo.GetComponentInChildren<Animator>(includeInactive: true);
			if (m_Animator == null)
			{
				m_Animator = TargetActor.GetEntityGo.GetOrAddComponent<Animator>();
			}
		}
		if (PlayableAnimancer == null && TargetActor.GetEntityGo != null)
		{
			PlayableAnimancer = TargetActor.GetEntityGo.GetComponentInChildren<AnimancerComponent>(includeInactive: true);
			if (PlayableAnimancer == null)
			{
				PlayableAnimancer = m_Animator.gameObject.GetOrAddComponent<ConfigAnimancerComponent>();
			}
			if (PlayableAnimancer.Animator == null)
			{
				PlayableAnimancer.Animator = m_Animator;
			}
			PlayableAnimancer.Layers.Capacity = 16;
		}
		if (StockingsController == null && PlayableAnimancer != null)
		{
			GameObject gameObject = PlayableAnimancer.gameObject;
			StockingsController = gameObject.GetOrAddComponent<HomeDormRoleStockingsController>();
			if (DebugMode && AppConfigManager.IsEditor)
			{
				_debugIndicator = gameObject.GetOrAddComponent<HomeDormRoleStockingsTest>();
			}
			foreach (StockingConfig curveConfig in curveConfigs)
			{
				StockingsController.SetConfig(curveConfig.type, curveConfig.curveConfig);
			}
			StockingsController.TargetActor = TargetActor;
			StockingsController.EnableLookAtTarget = NeedLookAt;
		}
		if (PlayableAnimancer != null)
		{
			m_isInit = true;
		}
	}

	public void ResetInit()
	{
		m_isInit = false;
		Init();
	}

	private void Awake()
	{
		if (PlayableAnimancer == null)
		{
			PlayableAnimancer = GetComponentInChildren<AnimancerComponent>(includeInactive: true);
		}
	}

	private void OnAnimEnd(int clipHash)
	{
	}

	public void Play(DormProcessCharacterStockingAnimancerAsset inputAsset, FrameData info)
	{
		if (!m_isInit)
		{
			Init();
		}
		if (inputAsset != null && !(PlayableAnimancer == null))
		{
			int layer = (int)inputAsset.layer;
			m_playingLayerIndex.Add(layer);
			AnimancerLayer animancerLayer = PlayableAnimancer.Layers.get_Item(layer);
			animancerLayer.SetMask(inputAsset.avatarMask);
			AnimancerState orCreate = PlayableAnimancer.States.GetOrCreate(inputAsset.clip);
			orCreate.LayerIndex = layer;
			if (_debugIndicator != null)
			{
				_debugIndicator.Init();
			}
			bool flag = animancerLayer.CurrentState == orCreate;
			OnRuntimeProcessFrame(inputAsset, info);
			if (!flag)
			{
				DestroyNonPlayingState(layer, orCreate);
				PlayableAnimancer.Play(orCreate, 0f);
				animancerLayer.Weight = 0f;
				animancerLayer.StartFade(1f, 0.3f);
			}
		}
	}

	public void OnRuntimeProcessFrame(DormProcessCharacterStockingAnimancerAsset inputAsset, FrameData info)
	{
		if (!m_isInit)
		{
			Init();
		}
		if (!(StockingsController == null))
		{
			HomeDormRoleStockingsController.HomeDormRoleStockingsData dataByType = StockingsController.GetDataByType(inputAsset.type);
			AnimancerState orCreate = PlayableAnimancer.States.GetOrCreate(inputAsset.clip);
			int layer = (int)inputAsset.layer;
			AnimancerLayer animancerLayer = PlayableAnimancer.Layers.get_Item(layer);
			orCreate.Speed = 0f;
			orCreate.NormalizedTime = Mathf.Clamp(dataByType.Progress, 0f, 1f);
			if (orCreate.IsPlaying && animancerLayer.Weight >= 1f)
			{
				StockingsController.AllowInteract = true;
			}
			else
			{
				StockingsController.AllowInteract = false;
			}
		}
	}

	private void DestroyNonPlayingState(int layerIndex, AnimancerState exceptState = null)
	{
		AnimancerLayer animancerLayer = PlayableAnimancer.Layers.get_Item(layerIndex);
		for (int num = animancerLayer.ChildCount - 1; num >= 0; num--)
		{
			AnimancerState child = animancerLayer.GetChild(num);
			if (child != null && child != exceptState)
			{
				child.Destroy();
			}
		}
	}

	public void ResetLayers()
	{
		m_playingLayerIndex.Clear();
	}

	public void OnStop()
	{
		StockingsController.AllowInteract = false;
		if (PlayableAnimancer == null)
		{
			return;
		}
		foreach (int item in m_playingLayerIndex)
		{
			PlayableAnimancer.Layers.get_Item(item).StartFade(0f, 0.3f);
		}
		m_playingLayerIndex.Clear();
	}

	public void Stop()
	{
		if (!(PlayableAnimancer == null))
		{
			PlayableAnimancer.Stop();
		}
	}

	public void Pause()
	{
		if (!(PlayableAnimancer == null) && PlayableAnimancer.Playable.IsValid)
		{
			PlayableAnimancer.Playable.PauseGraph();
		}
	}

	public void Resume()
	{
		if (!(PlayableAnimancer == null) && PlayableAnimancer.Playable.IsValid)
		{
			PlayableAnimancer.Playable.UnpauseGraph();
		}
	}

	public void SetSpeed(float playSpeed)
	{
		if (!(PlayableAnimancer == null) && PlayableAnimancer.Playable.IsValid)
		{
			PlayableAnimancer.Playable.Speed = playSpeed;
		}
	}

	public void CheckActorLoaded()
	{
		if (Application.isPlaying && !(TargetActor == null))
		{
			if (TargetActor.IsLoadCompleted)
			{
				Init();
			}
			else
			{
				TargetActor.AddLoadCompleteAction(OnTargetActorLoadComplete_Init);
			}
		}
	}

	private void OnTargetActorLoadComplete_Init()
	{
		TargetActor?.RemoveLoadCompleteAction(OnTargetActorLoadComplete_Init);
		Init();
	}
}
