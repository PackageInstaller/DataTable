using Lens.Framework.Avatar;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class ShadowAvatarModel : AvatarModelBase
{
	private bool m_renderDirty;

	public override string modelName => "ShadowAvatarModel";

	public override EBiologyOrder order => EBiologyOrder.Addition;

	public ShadowSerializeData shadowSerializeData => sData.shadow;

	public override string ClassName => "BiologyAvatar.ShadowAvatarModel";

	public override bool IsUpdateOnce => false;

	public override int UpdateInterval => GetBoundsUpdateInterval();

	public override void OnInitialize()
	{
		registry.RegisterOnUpdate(OnUpdate);
		registry.OnLateUpdate += OnLateUpdate;
		ShadowBevAgent shadowBev = avatar.modelControl.shadowBev;
		shadowBev.SetOffset(shadowSerializeData.centerOffset).SetHalfLength(shadowSerializeData.shadowHalfLength).SetTarget(target.transform);
		UpdateBounds();
		OnUpdateShadowLodLevel();
		if (!shadowBev.hasRenderUnit)
		{
			m_renderDirty = true;
		}
	}

	public override void OnEnable()
	{
		base.OnEnable();
		ShadowBevAgent shadowBev = avatar.modelControl.shadowBev;
		if (shadowSerializeData.enableShadow)
		{
			shadowBev.EnableShadow(enable: true, ShadowBevAgent.ELayer.Default);
		}
		if (shadowSerializeData.enableSelfShadow)
		{
			shadowBev.EnableSelfShadow(enable: true);
		}
	}

	public override void OnDisable()
	{
		base.OnDisable();
		ShadowBevAgent shadowBev = avatar.modelControl.shadowBev;
		if (shadowSerializeData.enableShadow)
		{
			shadowBev.EnableShadow(enable: false, ShadowBevAgent.ELayer.Default);
		}
		if (shadowSerializeData.enableSelfShadow)
		{
			shadowBev.EnableSelfShadow(enable: false);
		}
	}

	public override void OnDestroy()
	{
		registry.UnregisterOnUpdate(OnUpdate);
		registry.OnLateUpdate -= OnLateUpdate;
	}

	public void OnUpdate()
	{
		UpdateBounds();
	}

	public void OnLateUpdate()
	{
		if (m_renderDirty)
		{
			m_renderDirty = false;
			avatar.modelControl.shadowBev.RefreshRenderUnits();
		}
	}

	public override void OnMessage(EAvatarEvent eve, AvatarMessage message = null)
	{
		switch (eve)
		{
		case EAvatarEvent.PartUpdated:
		case EAvatarEvent.PartRemoved:
			m_renderDirty = true;
			break;
		case EAvatarEvent.LodShadowUpdated:
		{
			int boundsUpdateInterval = GetBoundsUpdateInterval();
			OnUpdateShadowLodLevel();
			TryForceBoundsUpdateOnLodUpgrade(boundsUpdateInterval);
			break;
		}
		}
	}

	public void UpdateShadowScale()
	{
		float z = target.transform.lossyScale.z;
		float halfLength = shadowSerializeData.shadowHalfLength * z;
		avatar.modelControl.shadowBev.SetHalfLength(halfLength);
	}

	private void OnUpdateShadowLodLevel()
	{
		int theoryShadowLodLv = sData.lod.theoryShadowLodLv;
		avatar.modelControl.shadowBev.SetLodLevel(theoryShadowLodLv);
	}

	private int GetBoundsUpdateInterval()
	{
		int theoryShadowLodLv = sData.lod.theoryShadowLodLv;
		if (theoryShadowLodLv > 1)
		{
			if (theoryShadowLodLv == 2)
			{
				return 2;
			}
			return 4;
		}
		return 1;
	}

	private void TryForceBoundsUpdateOnLodUpgrade(int oldInterval)
	{
		if (Macro._OPEN_MANUALUPDATE && GetBoundsUpdateInterval() < oldInterval && ManagedIndex != -1)
		{
			WorldManager.GetManualUpdateHost()?.RequestForceUpdate(ManagedIndex);
		}
	}

	public void UpdateBounds()
	{
		bool flag = sData.renderer.renderCount > 0;
		avatar.modelControl.shadowBev.SetCanFrustumCull(flag);
		shadowSerializeData.canFrustumCull = flag;
		if (flag)
		{
			UpdateShadowScale();
			Transform hipsRoot = sData.bone.hipsRoot;
			float num = shadowSerializeData.shadowHalfLength * 1.5f;
			Bounds characterBounds;
			if ((bool)hipsRoot)
			{
				characterBounds = new Bounds(hipsRoot.position, new Vector3(num, num, num));
				avatar.modelControl.shadowBev.SetTarget(hipsRoot);
			}
			else
			{
				characterBounds = new Bounds(target.transform.position, new Vector3(num, num, num));
			}
			avatar.modelControl.shadowBev.SetCharacterBounds(characterBounds);
			shadowSerializeData.characterBounds = characterBounds;
		}
	}

	protected override bool CheckDirty()
	{
		return avatar.modelControl.shadowBev.isRegister;
	}

	public override void ManualUpdate()
	{
		UpdateBounds();
	}
}
