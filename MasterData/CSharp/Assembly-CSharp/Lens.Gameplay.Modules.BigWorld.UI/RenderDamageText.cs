using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class RenderDamageText : IClass
{
	public struct GlobalAnimationInfo
	{
		public Vector3 globalPosition;

		public Vector3 globalScale;

		public float globalAlpha;
	}

	private static float s_dictance = 100f;

	protected Vector3 m_rootPosition;

	protected Vector3 m_rootPosOffset;

	protected DamageTextData m_data;

	protected const float s_distance_max = 100f;

	protected const float s_distance_min = 0f;

	public DamageTextDataInfo damageTextDataInfo { get; private set; }

	public int textCount { get; protected set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void Set(DamageTextData damageTextData)
	{
		m_data = damageTextData;
		m_data.isRuntime = true;
		DamageTextDistribution damageTextDistributionInfo = DamageTextDistributionUtil.GetDamageTextDistributionInfo(m_data.animationRuntimeBakedConfig.id);
		if (damageTextDistributionInfo != null)
		{
			if (!damageTextDistributionInfo.init)
			{
				damageTextDistributionInfo.Init(m_data.animationRuntimeBakedConfig.damageTextDistributionInfo);
			}
			m_rootPosOffset = damageTextDistributionInfo.GetRootPosOffset();
		}
		m_rootPosition = DamageTextUtil.CalculationRootPosition(m_data, m_rootPosOffset, CameraManager.mainCamera);
		damageTextDataInfo = DamageTextUtil.BuildDamageTextDataInfo(m_data, OnGetSpacingCompensation);
		textCount = damageTextDataInfo.textCount;
	}

	private int OnGetSpacingCompensation(int start, int end)
	{
		List<SpacingCompensation> spacingCompensations = DamageTextManager.spacingCompensations;
		for (int i = 0; i < spacingCompensations.Count; i++)
		{
			SpacingCompensation spacingCompensation = spacingCompensations.get_Item(i);
			if (spacingCompensation.startCharacterIndex == start && spacingCompensation.endCharacterIndex == end)
			{
				return spacingCompensation.uvWidth;
			}
		}
		return 0;
	}

	public virtual void Render(float disappearTime)
	{
		DamageTextAnimationRuntimeBakedConfig animationRuntimeBakedConfig = m_data.animationRuntimeBakedConfig;
		float time = animationRuntimeBakedConfig.time - disappearTime;
		GlobalAnimationInfo globalPosition = new GlobalAnimationInfo
		{
			globalAlpha = animationRuntimeBakedConfig.GetMainAlpha(time) * DamageTextManager.GetDamageTextOpacity(m_data.damageSourceType),
			globalScale = animationRuntimeBakedConfig.GetMainScale(time),
			globalPosition = animationRuntimeBakedConfig.GetMainPosition(time)
		};
		m_rootPosition = DamageTextUtil.CalculationRootPosition(m_data, m_rootPosOffset, CameraManager.mainCamera);
		Vector3 rootPosition = m_rootPosition;
		for (int i = 0; i < damageTextDataInfo.textCowInfos.Count; i++)
		{
			DamageTextCowInfo damageTextCowInfo = damageTextDataInfo.textCowInfos.get_Item(i);
			switch (damageTextCowInfo.cowType)
			{
			case DamageTextCowInfo.ECowType.NormalText:
				DamageTextUtil.RenderNumberCow(damageTextCowInfo, m_data, time, globalPosition, rootPosition, CameraManager.uiCamera);
				break;
			case DamageTextCowInfo.ECowType.CritEnglish:
				DamageTextUtil.RenderCriticalCow(damageTextCowInfo, m_data, time, globalPosition, rootPosition, CameraManager.uiCamera);
				break;
			}
		}
	}

	public bool OutOfScreen()
	{
		return m_rootPosition.z < 0f;
	}

	public virtual void OnReset()
	{
		if (damageTextDataInfo != null)
		{
			ClassManager.Free(damageTextDataInfo);
		}
		damageTextDataInfo = null;
	}
}
