using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur.Quality;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class LodAvatarModel : AvatarModelBase
{
	private float[] m_lodIntervals;

	private bool m_isRefreshingLod;

	public override string modelName => "LodAvatarModel";

	public override EBiologyOrder order => EBiologyOrder.Base;

	public LodSerializeData lodData => sData.lod;

	public override string ClassName => "BiologyAvatar.LodAvatarModel";

	public override bool IsUpdateOnce => false;

	public override int UpdateInterval => GetLodUpdateInterval(lodData.theoryLodLv);

	public override void OnInitialize()
	{
		m_lodIntervals = LodIndexer.Instance.GetLodInterval(sData.halfHeight * 2f)?.lodIntervals;
		registry.RegisterOnUpdate(OnUpdate);
		lodData.lodSetter.onValueChanged += OnSetterChanged_Lod;
		lodData.shadowLodSetter.onValueChanged += OnSetterChanged_ShadowLod;
		lodData.lodSetter.Invoke();
		lodData.shadowLodSetter.Invoke();
		UpdateLod();
	}

	public override void OnDestroy()
	{
		registry.UnregisterOnUpdate(OnUpdate);
		lodData.lodSetter.onValueChanged -= OnSetterChanged_Lod;
		lodData.shadowLodSetter.onValueChanged -= OnSetterChanged_ShadowLod;
		lodData.Reset();
	}

	public void OnUpdate()
	{
		if (!Macro._OPEN_MANUALUPDATE)
		{
			UpdateLod();
		}
	}

	private void OnSetterChanged_Lod(SetterData<PartAsset.LodLv, ELodLayer> cur, SetterData<PartAsset.LodLv, ELodLayer> pre)
	{
		if (cur.layer == ELodLayer.Default && pre.layer != ELodLayer.Default)
		{
			m_isRefreshingLod = true;
			RefreshLod();
			if (!m_isRefreshingLod)
			{
				return;
			}
		}
		m_isRefreshingLod = false;
		int lodUpdateInterval = GetLodUpdateInterval(pre.value);
		if (lodData.theoryLodLv != cur.value)
		{
			lodData.theoryLodLv = cur.value;
			TryForceUpdateOnLodUpgrade(lodUpdateInterval, cur.value);
			SendMessage(EAvatarEvent.LodUpdated);
		}
	}

	private void OnSetterChanged_ShadowLod(SetterData<int, ELodLayer> cur, SetterData<int, ELodLayer> pre)
	{
		if (lodData.theoryShadowLodLv != cur.value)
		{
			lodData.theoryShadowLodLv = cur.value;
			SendMessage(EAvatarEvent.LodShadowUpdated);
		}
	}

	private void UpdateLod()
	{
		if (!lodData.lockLod)
		{
			RefreshLod();
			RefreshShadowLod();
		}
	}

	private int CalculateShadowLodLevel()
	{
		Transform centerRoot = GetCenterRoot();
		float num = BiologyUtility.CalculateDistance(sData.camera, centerRoot.position, sData.shadow.shadowHalfLength);
		float num2 = (50f - num) / 50f;
		for (int i = 0; i < lodData.shadowLodSections.Count; i++)
		{
			if (num2 >= lodData.shadowLodSections.get_Item(i))
			{
				return i;
			}
		}
		return lodData.shadowLodSections.Count - 1;
	}

	public void RefreshLod()
	{
		EnumSetter<PartAsset.LodLv, ELodLayer> lodSetter = lodData.lodSetter;
		if (lodSetter.isValid && lodSetter.layer == ELodLayer.Default)
		{
			PartAsset.LodLv lod = RecalcTheoryLodFromCamera();
			lod = lodData.config.Clamp(lod);
			lodData.SetTheoryLodLv(lod, ELodLayer.Default);
		}
	}

	private PartAsset.LodLv RecalcTheoryLodFromCamera()
	{
		PartAsset.LodLv result = lodData.theoryLodLv;
		if ((bool)sData.camera)
		{
			Transform centerRoot = GetCenterRoot();
			QualityItemFloat characterLodBias = AvatarLodUtility.LodSetting.CharacterLodBias;
			float rateInCamera = BiologyUtility.GetRateInCamera(sData.camera, centerRoot, sData.halfHeight, characterLodBias);
			List<PartAsset.LodLv> lodLvs = AvatarLodUtility.LodLvs;
			result = lodLvs.get_Item(lodLvs.Count - 1);
			if (m_lodIntervals != null && m_lodIntervals.Length != 0)
			{
				int num = Mathf.Min(AvatarLodUtility.LodLvs.Count, m_lodIntervals.Length);
				for (int i = 0; i < num; i++)
				{
					if (rateInCamera >= m_lodIntervals[i])
					{
						result = AvatarLodUtility.LodLvs.get_Item(i);
						break;
					}
				}
			}
		}
		return result;
	}

	public void RefreshShadowLod()
	{
		int shadowLodLevel = CalculateShadowLodLevel();
		lodData.SetTheoryShadowLodLv(shadowLodLevel);
	}

	private Transform GetCenterRoot()
	{
		Transform transform = avatar.headRoot;
		if (!transform)
		{
			transform = avatar.transform;
		}
		return transform;
	}

	private int GetLodUpdateInterval(PartAsset.LodLv lodLv)
	{
		return lodLv switch
		{
			PartAsset.LodLv.lod0 => 1, 
			PartAsset.LodLv.lod1 => 2, 
			PartAsset.LodLv.lod2 => 4, 
			PartAsset.LodLv.lod3 => 1, 
			PartAsset.LodLv.lod4 => 2, 
			PartAsset.LodLv.lod5 => 4, 
			_ => 8, 
		};
	}

	private void TryForceUpdateOnLodUpgrade(int oldInterval, PartAsset.LodLv newLodLv)
	{
		if (Macro._OPEN_MANUALUPDATE && GetLodUpdateInterval(newLodLv) < oldInterval && ManagedIndex != -1)
		{
			WorldManager.GetManualUpdateHost()?.RequestForceUpdate(ManagedIndex);
		}
	}

	protected override bool CheckDirty()
	{
		if (Application.isPlaying)
		{
			return !lodData.lockLod;
		}
		return false;
	}

	public override void ManualUpdate()
	{
		UpdateLod();
	}
}
