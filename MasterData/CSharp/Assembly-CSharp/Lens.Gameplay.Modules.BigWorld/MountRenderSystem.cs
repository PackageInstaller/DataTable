using System.Collections.Generic;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class MountRenderSystem : RenderSystem
{
	private EntityHandle m_mountEntity;

	private Renderer m_saddleRender;

	private AvatarBehaviour m_riderAvatar;

	private List<CharacterShadowFeature.RenderUnit> m_saddleRenderUnits;

	private Renderer[] m_saddleRenderers;

	private ShadowBevAgent m_shadowBev;

	private const string SHADOW_PASS_NAME = "ShadowCaster";

	private bool fadeOn;

	private float m_cameraFace = 1f;

	protected override async UniTask ExternInitialize(EntityHandle entity)
	{
		await base.ExternInitialize(entity);
		m_mountEntity = entity;
		if (m_mountEntity != null && m_mountEntity.entity.data.entityType == EEntityType.Mount)
		{
			MountEntity mount = m_mountEntity.GetEntity<MountEntity>();
			TDMount mountCfg = (mount.data.mountProperty as MountPetProperty).mountCfg;
			mount.data.mountControlConfig = MountControlConfigManager.Get(mountCfg.controlConfig[0], mount.data.entityId);
			Transform saddleMountPoint = mount.model.GetTransform(mount.data.mountControlConfig.saddleMountPoint);
			Transform mountPoint = mount.model.GetTransform(mount.data.mountControlConfig.rideOnPoint);
			if (mountCfg.defaultSaddle.Length != 0)
			{
				MountData data = mount.data;
				data.saddle = await ModelManager.Get(mountCfg.defaultSaddle[0].GetHashCode(), null, Vector3.zero, Quaternion.identity);
				mount.data.saddle.transform.localScale = Vector3.one;
				mount.data.saddle.transform.SetParent(saddleMountPoint);
				mount.data.saddle.transform.localPosition = Vector3.zero;
				mount.data.saddle.transform.localRotation = Quaternion.identity;
				mount.data.saddle.Get<WeaponDissolveControl>().gameObject.SetActive(value: false);
				m_saddleRender = mount.data.saddle.Get<SkinnedMeshRenderer>();
				m_shadowBev = mount.model.agentProxy.Get<ShadowBevAgent>();
				CollectSaddleRenderUnits();
				fadeOn = false;
				m_cameraFace = 1f;
				m_saddleRender.enabled = false;
			}
			m_riderAvatar = mount.data.rider?.GetEntity<AliveEntity>()?.avatarBehaviour;
			mount.data.mountPoint = mountPoint;
		}
	}

	public override void OnReset()
	{
		if ((bool)m_saddleRender)
		{
			m_mountEntity.GetEntity<MountEntity>().avatarBehaviour.renderBev.RemoveDynamicRenderer(m_saddleRender);
		}
		SyncSaddleShadow(show: false);
		base.OnReset();
		m_saddleRender = null;
		m_mountEntity = null;
		m_riderAvatar = null;
		m_shadowBev = null;
		m_saddleRenderers = null;
		if (m_saddleRenderUnits != null)
		{
			m_saddleRenderUnits.Clear();
			m_saddleRenderUnits = null;
		}
	}

	protected override void ResetRenderList()
	{
		m_skinedMeshRenderList.Clear();
		MountEntity entity = m_mountEntity.GetEntity<MountEntity>();
		entity.model.Gets(ref m_skinedMeshRenderList);
		if ((bool)m_saddleRender)
		{
			m_skinedMeshRenderList.Add(m_saddleRender);
			entity.avatarBehaviour.renderBev.AddDynamicRenderer(m_saddleRender);
		}
	}

	protected override void SetModelActive()
	{
		base.SetModelActive();
		SetSaddleActive();
	}

	private void SetSaddleActive()
	{
		if ((bool)m_saddleRender)
		{
			MountEntity entity = m_mountEntity.GetEntity<MountEntity>();
			if (m_saddleRender.enabled != entity.data.controlProperty.show)
			{
				m_saddleRender.enabled = entity.data.controlProperty.show;
				SyncSaddleShadow(m_saddleRender.enabled);
			}
		}
	}

	private void CollectSaddleRenderUnits()
	{
		if (m_shadowBev == null || m_mountEntity == null)
		{
			return;
		}
		IModel saddle = m_mountEntity.GetEntity<MountEntity>().data.saddle;
		if (saddle == null || saddle.transform == null)
		{
			return;
		}
		if (m_saddleRenderUnits == null)
		{
			m_saddleRenderUnits = new List<CharacterShadowFeature.RenderUnit>();
		}
		else
		{
			m_saddleRenderUnits.Clear();
		}
		m_saddleRenderers = saddle.transform.GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int i = 0; i < m_saddleRenderers.Length; i++)
		{
			Renderer renderer = m_saddleRenderers[i];
			if (renderer == null)
			{
				continue;
			}
			Material sharedMaterial = renderer.sharedMaterial;
			if (!(sharedMaterial == null))
			{
				int num = sharedMaterial.FindPass("ShadowCaster");
				if (num >= 0 && renderer is SkinnedMeshRenderer)
				{
					CharacterShadowFeature.RenderUnit item = new CharacterShadowFeature.RenderUnit
					{
						material = sharedMaterial,
						renderer = renderer,
						passIdx = num,
						subMesh = 0
					};
					m_saddleRenderUnits.Add(item);
				}
			}
		}
	}

	private void SyncSaddleShadow(bool show)
	{
		if (m_shadowBev != null && m_saddleRenderUnits != null && m_saddleRenderUnits.Count != 0)
		{
			if (show)
			{
				m_shadowBev.RefreshRenderUnits(m_saddleRenderUnits);
			}
			else
			{
				m_shadowBev.RemoveRenderUnits(m_saddleRenderUnits);
			}
		}
	}

	public override void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.ChangeWeaponFade:
		{
			GenericFloatTransmitArgs genericFloatTransmitArgs = (GenericFloatTransmitArgs)args;
			m_cameraFace = genericFloatTransmitArgs.value;
			if ((bool)m_riderAvatar)
			{
				m_cameraFace = m_riderAvatar.renderBev.GetFadeVal();
			}
			if (fadeOn && (bool)m_saddleRender)
			{
				EffectUtility.SetFadeClip(m_saddleRender, m_cameraFace);
			}
			m_mountEntity.GetData<MountData>().weaponProperty.SetFadeValue(m_cameraFace);
			break;
		}
		case ETransmitType.LeaveRide:
		{
			MountData data = m_mountEntity.GetData<MountData>();
			if (!Macro.MOUNT_PRELOAD && data != null && (bool)m_saddleRender)
			{
				m_skinedMeshRenderList.Remove(m_saddleRender);
				SyncSaddleShadow(show: false);
				data.FreeSaddle();
			}
			if (m_dissolveStart != null)
			{
				m_dissolveStart();
				m_dissolveStart = null;
			}
			if (m_dissolveEnd != null)
			{
				m_dissolveEnd();
				m_dissolveEnd = null;
			}
			isDissolving = false;
			m_dissolveDuration = 0f;
			if (m_biologyData != null && Macro.MOUNT_PRELOAD)
			{
				ResetDissolveValue();
			}
			m_riderAvatar = null;
			break;
		}
		case ETransmitType.EnterRide:
			m_riderAvatar = m_mountEntity.GetData<MountData>().rider?.GetEntity<AliveEntity>()?.avatarBehaviour;
			break;
		case ETransmitType.SwitchHeroFinish:
			m_riderAvatar = m_mountEntity.GetData<MountData>().rider?.GetEntity<AliveEntity>()?.avatarBehaviour;
			break;
		}
		base.OnTransmit(type, args);
		if (type == ETransmitType.CameraZoomIn && (bool)m_saddleRender)
		{
			m_saddleRender.AZCancelFade(ERenderLayer.CameraZoom);
		}
	}

	protected override void UpdateDissolveValue(float dissolveValue)
	{
		base.UpdateDissolveValue(dissolveValue);
		SetSaddleActive();
	}
}
