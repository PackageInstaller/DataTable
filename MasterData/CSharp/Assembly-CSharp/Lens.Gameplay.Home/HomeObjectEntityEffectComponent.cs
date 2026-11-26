using Gameplay.Modules.Home;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeObjectEntityEffectComponent : BaseHomeObjectEntityComponent
{
	private HomeEffectControl m_EffectControl;

	private EHomeEffectModel m_EffectModel;

	public override void InitComponent(EntityHandle homeObjectEntity)
	{
		base.InitComponent(homeObjectEntity);
		m_EffectModel = EHomeEffectModel.None;
		m_EffectControl = m_EntityHandle.GetEntity<HomeObjectEntity>().transform.GetRawTransform().GetComponentInChildren<HomeEffectControl>();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_EffectModel = EHomeEffectModel.None;
		m_EffectControl?.ClearAllEffects();
	}

	private void OnReleaseAllEffect()
	{
		if ((object)m_EffectControl != null)
		{
			m_EffectControl.ClearAllEffects();
		}
	}

	public void OnChangeEffectModel(EHomeEffectModel modelType)
	{
		if ((object)m_EffectControl != null && m_EffectModel != modelType)
		{
			m_EffectModel = modelType;
			m_EffectControl.SetEffectModel(modelType);
		}
	}

	public void OnChangeEffectModel(EAOILodLevel lodLevel)
	{
		if ((object)m_EffectControl != null)
		{
			EHomeEffectModel modelType = OnGetLodLevelToEffectModel(lodLevel);
			OnChangeEffectModel(modelType);
		}
	}

	public EHomeEffectModel OnGetLodLevelToEffectModel(EAOILodLevel lodLevel)
	{
		return lodLevel switch
		{
			EAOILodLevel.Low => EHomeEffectModel.Low, 
			EAOILodLevel.Medium => EHomeEffectModel.Medium, 
			EAOILodLevel.High => EHomeEffectModel.High, 
			_ => EHomeEffectModel.None, 
		};
	}

	public void OnRefreshEffectModel()
	{
		if ((object)m_EffectControl != null)
		{
			m_EffectControl.OnRefreshEffect();
		}
	}

	public void OnRegisterDynamicEffect(string key, string effectPath, EHomeEffectModel effectModel)
	{
		OnRegisterDynamicEffect(key, effectPath, effectModel, Vector3.zero, Vector3.zero, 1f);
	}

	public void OnRegisterDynamicEffect(string key, string effectPath, EHomeEffectModel effectModel, Vector3 targetPos, Vector3 targetRot, float targetScale)
	{
		if ((object)m_EffectControl != null)
		{
			m_EffectControl.OnRegisterDynamicEffect(key, effectPath, effectModel, targetPos, targetRot, targetScale);
		}
	}

	public void OnUnregisterDynamicEffect(string key)
	{
		if ((object)m_EffectControl != null)
		{
			m_EffectControl.OnUnregisterDynamicEffect(key);
		}
	}
}
