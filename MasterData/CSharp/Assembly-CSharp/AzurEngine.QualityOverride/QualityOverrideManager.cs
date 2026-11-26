using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Story;
using UnityEngine;
using YooAsset;

namespace AzurEngine.QualityOverride;

public class QualityOverrideManager : BasePlay
{
	private const string kWhitelist = "Assets/ResourcesAssets/Config/ast_quality_override_volume_table.asset";

	private QualityOverrideCore m_core;

	private LodBiasSink m_lodBiasSink;

	private FarClipSink m_farClipSink;

	private bool m_platformResolved;

	private bool m_platformWarned;

	private ECameraType m_lastCameraType;

	private string m_lastCameraTypeName = "None";

	public QualityOverrideCore Core => m_core;

	public bool DebugUiVisible
	{
		get
		{
			if (m_core != null)
			{
				return m_core.DebugUiVisible;
			}
			return false;
		}
	}

	public bool HasInfluence
	{
		get
		{
			if (m_core != null)
			{
				return m_core.HasInfluence;
			}
			return false;
		}
	}

	public float GetEffectiveMultiplier(int paramIndex)
	{
		if (m_core == null)
		{
			return 1f;
		}
		return m_core.GetEffectiveMultiplier(paramIndex);
	}

	public float GetEffectiveMultiplier(string paramName)
	{
		if (m_core == null)
		{
			return 1f;
		}
		return m_core.GetEffectiveMultiplier(paramName);
	}

	public void SetTriggerSource(Func<Vector3?> source)
	{
		m_core?.SetTriggerSource(source ?? new Func<Vector3?>(DefaultTriggerPosition));
	}

	public void ToggleDebugUI(bool visible)
	{
		m_core?.ToggleDebugUI(visible);
	}

	protected override void OnCreate()
	{
		m_core = new QualityOverrideCore();
		m_core.SetTriggerSource(DefaultTriggerPosition);
		m_core.SetTriggerLabelSource(DefaultTriggerLabel);
		EnsurePlatformResolved();
		LoadWhitelistIntoCore();
		m_lodBiasSink = new LodBiasSink();
		QualityParamOverride.RegisterSink(m_lodBiasSink);
		m_farClipSink = new FarClipSink();
		QualityParamOverride.RegisterSink(m_farClipSink);
		m_core.Create();
		QualityOverrideCore.BindPlayInstance(m_core);
	}

	protected override void OnDispose()
	{
		QualityOverrideCore.BindPlayInstance(null);
		m_core?.Dispose();
		m_core = null;
		QualityParamOverride.UnregisterSink("far");
		QualityParamOverride.UnregisterSink("lodBias");
		m_farClipSink?.Shutdown();
		m_farClipSink = null;
		m_lodBiasSink?.Shutdown();
		m_lodBiasSink = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		EnsurePlatformResolved();
		UpdateCinematicSuspend();
		bool num = m_farClipSink != null && m_farClipSink.PollRebind();
		m_core?.Tick(deltaTime);
		if (num)
		{
			QualityParamOverride.FinishOutgoingFades();
		}
	}

	private static Vector3? DefaultTriggerPosition()
	{
		Camera mainCamera = CameraManager.mainCamera;
		if (!(mainCamera != null))
		{
			return null;
		}
		return mainCamera.transform.position;
	}

	private static string DefaultTriggerLabel()
	{
		Camera mainCamera = CameraManager.mainCamera;
		if (!(mainCamera != null))
		{
			return null;
		}
		return mainCamera.name;
	}

	private void EnsurePlatformResolved()
	{
		if (m_platformResolved || m_core == null)
		{
			return;
		}
		QualityPlatform? qualityPlatform = ReadPlatform();
		if (!qualityPlatform.HasValue)
		{
			if (!m_platformWarned)
			{
				m_platformWarned = true;
			}
		}
		else
		{
			m_platformResolved = true;
			m_core.SetPlatform(qualityPlatform.Value);
		}
	}

	private static QualityPlatform? ReadPlatform()
	{
		if (!Singleton<AppConfigManager>.isInstanced)
		{
			return null;
		}
		try
		{
			if (AppConfigManager.IsPcPlatform)
			{
				return QualityPlatform.PC;
			}
			if (AppConfigManager.IsMobilePlatform)
			{
				return QualityPlatform.Mobile;
			}
			return (QualityPlatform)(-1);
		}
		catch (NullReferenceException)
		{
			return null;
		}
	}

	private void LoadWhitelistIntoCore()
	{
		AssetHandle assetHandle = AzurAssets.LoadAssetSync<QualityOverrideVolumeTable>("Assets/ResourcesAssets/Config/ast_quality_override_volume_table.asset");
		try
		{
			if (assetHandle == null || assetHandle.Status != EOperationStatus.Succeed)
			{
				MJLog.LogError("QualityOverride 白名单加载失败，{0} 原因：{1}", "Assets/ResourcesAssets/Config/ast_quality_override_volume_table.asset", assetHandle?.LastError, ELogModule.World);
				return;
			}
			QualityOverrideVolumeTable assetObject = assetHandle.GetAssetObject<QualityOverrideVolumeTable>();
			if (!(assetObject == null) && assetObject.entries != null && assetObject.entries.Count != 0)
			{
				m_core.SetWhitelist(assetObject.entries);
			}
		}
		finally
		{
			assetHandle?.Release();
		}
	}

	private void UpdateCinematicSuspend()
	{
		if (m_core != null)
		{
			bool isPlaying = StoryManager.GetIsPlaying();
			ECameraType tacticsType = CameraManager.GetTacticsType();
			if (tacticsType != m_lastCameraType)
			{
				m_lastCameraType = tacticsType;
				m_lastCameraTypeName = tacticsType.ToString();
			}
			bool suspended = isPlaying || tacticsType == ECameraType.Story || tacticsType == ECameraType.UltimateSkill;
			m_core.SetSuspended(suspended);
			m_core.SetCinematicInfo(isPlaying, m_lastCameraTypeName);
		}
	}
}
