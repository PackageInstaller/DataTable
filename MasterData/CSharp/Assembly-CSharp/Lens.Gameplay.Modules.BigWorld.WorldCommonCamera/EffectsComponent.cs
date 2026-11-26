using System.Collections.Generic;
using Gameplay.Utility.CinemachineExtensions;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.WorldCommonCamera;

public class EffectsComponent : CameraComponent
{
	private WorldCameraContext Ctx;

	private readonly List<WorldCameraShakeInfo> m_ShakeInfos = new List<WorldCameraShakeInfo>();

	private int m_CurrentShakeIndex;

	private int m_LastShakeIndex = -1;

	private readonly List<WorldCameraDofInfo> m_DofInfos = new List<WorldCameraDofInfo>();

	private int m_CurrentDofIndex;

	private int m_ProfileHandle = -1;

	public override void Init(NewCameraTacticsBase owner, object option)
	{
		base.Init(owner, option);
		if (option is WorldCameraContext ctx)
		{
			Ctx = ctx;
		}
	}

	public override void WorldUpdate(float dt)
	{
		if (Ctx != null)
		{
			UpdateShake(dt);
			UpdateDof();
		}
	}

	public void ClearShake()
	{
		m_ShakeInfos.Clear();
		m_CurrentShakeIndex = 0;
		m_LastShakeIndex = -1;
	}

	public void SetShakeInfo(WorldCameraShakeInfo info)
	{
		m_ShakeInfos.Clear();
		m_CurrentShakeIndex = 0;
		m_LastShakeIndex = -1;
		m_ShakeInfos.Add(info);
	}

	public void SetShakeInfos(List<WorldCameraShakeInfo> infos)
	{
		m_ShakeInfos.Clear();
		m_CurrentShakeIndex = 0;
		m_LastShakeIndex = -1;
		if (infos != null)
		{
			m_ShakeInfos.AddRange(infos);
		}
	}

	public void ClearDof()
	{
		m_DofInfos.Clear();
		m_CurrentDofIndex = 0;
	}

	public void SetDofInfo(WorldCameraDofInfo info)
	{
		m_DofInfos.Clear();
		m_CurrentDofIndex = 0;
		m_DofInfos.Add(info);
	}

	public void SetDofInfos(List<WorldCameraDofInfo> infos)
	{
		m_DofInfos.Clear();
		m_CurrentDofIndex = 0;
		if (infos != null)
		{
			m_DofInfos.AddRange(infos);
		}
	}

	public void Clear()
	{
		ClearShake();
		StopShake();
		ClearDof();
		ClearDOFRuntime();
	}

	public override void Dispose()
	{
		ClearDOFRuntime();
		base.Dispose();
	}

	private void UpdateShake(float dt)
	{
		if (!Ctx.Enable)
		{
			StopShake();
			Ctx.OnShakeComplete?.Invoke();
			return;
		}
		if (m_ShakeInfos.Count == 0)
		{
			StopShake();
			Ctx.OnShakeComplete?.Invoke();
			return;
		}
		WorldCameraShakeInfo worldCameraShakeInfo = m_ShakeInfos.get_Item(m_CurrentShakeIndex);
		if (Ctx.CurrentTime < worldCameraShakeInfo.startTime + worldCameraShakeInfo.shakeTime)
		{
			SetShakeComponent(worldCameraShakeInfo, dt);
		}
		else
		{
			StopShake();
			Ctx.OnShakeComplete?.Invoke();
		}
		if (m_CurrentShakeIndex < m_ShakeInfos.Count - 1)
		{
			WorldCameraShakeInfo worldCameraShakeInfo2 = m_ShakeInfos.get_Item(m_CurrentShakeIndex + 1);
			if (Ctx.CurrentTime >= worldCameraShakeInfo2.startTime)
			{
				SetShakeComponent(worldCameraShakeInfo2, dt);
				m_CurrentShakeIndex++;
			}
		}
		if (m_LastShakeIndex != m_CurrentShakeIndex && m_CurrentShakeIndex < m_ShakeInfos.Count)
		{
			Ctx.OnShakeInfoChanged?.Invoke(m_ShakeInfos.get_Item(m_CurrentShakeIndex));
			m_LastShakeIndex = m_CurrentShakeIndex;
		}
	}

	private void StopShake()
	{
		if (Ctx != null && !(Ctx.ShakeExtension == null))
		{
			Ctx.ShakeExtension.mode = CinemachineCameraShake.ShakeMode.None;
			Ctx.ShakeExtension.shakeTime = 0f;
			if (Ctx.ShakeExtension.enabled)
			{
				Ctx.ShakeExtension.enabled = false;
			}
		}
	}

	private void SetShakeComponent(WorldCameraShakeInfo info, float dtime)
	{
		CinemachineCameraShake shakeExtension = Ctx.ShakeExtension;
		if (shakeExtension == null)
		{
			return;
		}
		shakeExtension.mode = (CinemachineCameraShake.ShakeMode)info.shakeType;
		shakeExtension.frequency = info.frequency;
		shakeExtension.amplitude = info.shakeRange;
		shakeExtension.positionFrequency = info.positionFrequency;
		shakeExtension.rotationFrequency = info.rotationFrequency;
		shakeExtension.offset = info.offset;
		if (info.fadeOut > 0f && info.shakeTime > 0f && Ctx.CurrentTime > info.startTime + info.shakeTime - info.fadeOut)
		{
			float num = Mathf.Clamp01((info.startTime + info.shakeTime - Ctx.CurrentTime) / info.fadeOut);
			if (BattleManager.IsInBattle(EntityManager.MainPlayer))
			{
				num *= info.battleDecayFactor;
			}
			shakeExtension.positionAmplitude = info.positionShakeRange * num;
			shakeExtension.rotationAmplitude = info.rotationShakeRange * num;
		}
		else if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			shakeExtension.positionAmplitude = info.positionShakeRange * info.battleDecayFactor;
			shakeExtension.rotationAmplitude = info.rotationShakeRange * info.battleDecayFactor;
		}
		else
		{
			shakeExtension.positionAmplitude = info.positionShakeRange;
			shakeExtension.rotationAmplitude = info.rotationShakeRange;
		}
		shakeExtension.shakeTime = dtime;
		if (!shakeExtension.enabled)
		{
			shakeExtension.enabled = true;
		}
	}

	private void UpdateDof()
	{
		if (!Ctx.Enable)
		{
			ClearDOFRuntime();
			return;
		}
		if (m_DofInfos.Count == 0)
		{
			ClearDOFRuntime();
			return;
		}
		WorldCameraDofInfo worldCameraDofInfo = m_DofInfos.get_Item(m_CurrentDofIndex);
		if (Ctx.CurrentTime < worldCameraDofInfo.startTime + worldCameraDofInfo.blurTime)
		{
			SetDOFComponent(worldCameraDofInfo);
		}
		else
		{
			ClearDOFRuntime();
		}
		if (m_CurrentDofIndex < m_DofInfos.Count - 1)
		{
			WorldCameraDofInfo worldCameraDofInfo2 = m_DofInfos.get_Item(m_CurrentDofIndex + 1);
			if (Ctx.CurrentTime >= worldCameraDofInfo2.startTime)
			{
				SetDOFComponent(worldCameraDofInfo2);
				m_CurrentDofIndex++;
			}
		}
	}

	private void SetDOFComponent(WorldCameraDofInfo info)
	{
		if (Ctx != null && !(Ctx.VolumeProfile == null) && !(Ctx.DOFComp == null))
		{
			if (!VolumeProfileManager.Contains(Ctx.VolumeProfile))
			{
				m_ProfileHandle = VolumeProfileManager.Add(Ctx.VolumeProfile);
			}
			Ctx.DOFComp.active = true;
			Ctx.DOFComp.focusDistance.value = info.focusDistance;
			Ctx.DOFComp.focalLength.value = info.blurStrength;
		}
	}

	private void ClearDOFRuntime()
	{
		if (Ctx != null && !(Ctx.DOFComp == null) && Ctx.DOFComp.active)
		{
			if (m_ProfileHandle != -1)
			{
				VolumeProfileManager.Remove(m_ProfileHandle);
				m_ProfileHandle = -1;
			}
			Ctx.DOFComp.active = false;
		}
	}
}
