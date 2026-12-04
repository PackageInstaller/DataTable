using Animancer;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class TurretAnimationLogicSocket : EntityActorLogicSocket
{
	public AIAnimationConfig m_AnimationConfig;

	[SerializeField]
	private BoneLeanController boneLeanController;

	[SerializeField]
	private AnimancerComponent animancerComponent;

	private HumanoidFsmParameter humanoidFsmParameter;

	protected override void OnInit()
	{
		humanoidFsmParameter = new HumanoidFsmParameter();
	}

	protected override void OnShutDown()
	{
		humanoidFsmParameter.Clear();
		humanoidFsmParameter = null;
	}

	public void OnMeshLoadComplete(AssetLogicLoader meshloader)
	{
		InitMonoComponent();
		InitializeLayer();
		StartFSM();
	}

	private void InitMonoComponent()
	{
		GameObject model = EntityActor.FindLogicSocket<TurretAvatarLoaderLogicSocket>().GetModel();
		boneLeanController = model.transform.GetComponentInChildren<BoneLeanController>();
		animancerComponent = model.transform.GetComponentInChildren<AnimancerComponent>();
		if (animancerComponent != null && animancerComponent.Animator != null)
		{
			animancerComponent.Playable.PauseGraph();
		}
		if (boneLeanController != null)
		{
			boneLeanController.Init(animancerComponent, humanoidFsmParameter);
		}
	}

	protected virtual void InitializeLayer()
	{
		TurretAvatarInfoComponent component = Entity.GetComponent<TurretAvatarInfoComponent, Game>();
		Turret turret = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbTurret.Get(component.UniqueID);
		if (!string.IsNullOrEmpty(turret.AnimationConfigPath))
		{
			LoadAnimationConfig(turret.AnimationConfigPath);
			GameObject model = EntityActor.FindLogicSocket<TurretAvatarLoaderLogicSocket>().GetModel();
			humanoidFsmParameter.Init(model, World, Entity, component.UniqueID, 0);
			humanoidFsmParameter.AnimancerComponent = animancerComponent;
			humanoidFsmParameter.BaseLayer = humanoidFsmParameter.AnimancerComponent.Layers.get_Item(0);
			SetFsmParameterAnimation();
		}
	}

	public virtual void SetFsmParameterAnimation()
	{
		if (m_AnimationConfig != null)
		{
			humanoidFsmParameter.AIAnimationData = m_AnimationConfig;
		}
	}

	private void StartFSM()
	{
		animancerComponent.Playable.UnpauseGraph();
		humanoidFsmParameter.BaseLayer.Play(humanoidFsmParameter.AIAnimationData.Idle);
	}

	public void LoadAnimationConfig(string animationConfigPath)
	{
		m_AnimationConfig = AssetFacade4Battle.LoadAsset<AIAnimationConfig>(animationConfigPath);
		_ = m_AnimationConfig == null;
	}
}
