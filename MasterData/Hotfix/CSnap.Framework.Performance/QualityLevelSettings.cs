using System;
using CSnap.Core;
using CSnap.Performance;
using UnityEngine;

[Serializable]
public class QualityLevelSettings
{
	public static string CurBattleAndPeer = "";

	public static string CurLoadedArtScene = "";

	public static string CurLoadedMode = "";

	public readonly int index;

	public FPS_LEVEL lobbyFPS;

	public int fixedUpdateFrequency = 30;

	[SerializeField]
	public int[] playerAnimationUpdateFrequency = new int[3];

	[SerializeField]
	public int[] monsterAnimationUpdateFrequency = new int[3];

	public MagicaBoneClothFlags enableMagicaBoneCloth;

	public int vfxParticleSystemLimitCount = -1;

	public int vfxParticleLimitCount = -1;

	public int vfxSpawnLimitCountInFrame = -1;

	public float vfxParticleCountFactor = 1f;

	public int particleRaycastBudget = 64;

	public VFXTeamVisibleFlags vfxTeamVisibleFlags = VFXTeamVisibleFlags.All;

	public bool onlySpawnImportantVFX;

	public int vSyncCount = 1;

	public int realtimeGICPUUsage = 25;

	public AnisotropicFiltering anisotropicFiltering = AnisotropicFiltering.Enable;

	public int asyncUploadBufferSize = 16;

	public bool asyncUploadPersistentBuffer = true;

	public int asyncUploadTimeSlice = 2;

	public StageQualityLevelSettings lobbySettings = new StageQualityLevelSettings();

	public StageQualityLevelSettings battleSettings = new StageQualityLevelSettings();

	public QualityLevelSettings(int index)
	{
		this.index = index;
	}

	internal void ApplySettings(bool isBattle)
	{
		QualitySettings.SetQualityLevel(index, applyExpensiveChanges: true);
		QualitySettings.particleRaycastBudget = particleRaycastBudget;
		QualitySettings.vSyncCount = vSyncCount;
		QualitySettings.realtimeGICPUUsage = realtimeGICPUUsage;
		QualitySettings.anisotropicFiltering = anisotropicFiltering;
		QualitySettings.asyncUploadBufferSize = asyncUploadBufferSize;
		QualitySettings.asyncUploadPersistentBuffer = asyncUploadPersistentBuffer;
		QualitySettings.asyncUploadTimeSlice = asyncUploadTimeSlice;
		MonoSingleton<QualityManager>.Instance.SetLobbyFPS(lobbyFPS);
		MonoSingleton<QualityManager>.Instance.SetFixedUpdateFrequency(fixedUpdateFrequency);
		MonoSingleton<QualityManager>.Instance.SetAnimUpdateFrequency(playerAnimationUpdateFrequency, monsterAnimationUpdateFrequency);
		MonoSingleton<QualityManager>.Instance.SetVFXParticleSettings(vfxParticleCountFactor, vfxParticleLimitCount, vfxParticleSystemLimitCount, vfxSpawnLimitCountInFrame, vfxTeamVisibleFlags, onlySpawnImportantVFX);
		MonoSingleton<QualityManager>.Instance.EnableMagicaBoneCloth = enableMagicaBoneCloth;
		if (isBattle)
		{
			battleSettings.ApplySettings();
		}
		else
		{
			lobbySettings.ApplySettings();
		}
		QualityUtils.Log($"QualityLevelSettings.ApplySettings, isBattle:{isBattle} index:{index}");
	}

	public static void CopyAllSettingsWithoutPipelineAsset(QualityLevelSettings src, QualityLevelSettings dst)
	{
		StageQualityLevelSettings.CopyAllSettingsWithoutPipelineAsset(src.lobbySettings, dst.lobbySettings);
		StageQualityLevelSettings.CopyAllSettingsWithoutPipelineAsset(src.battleSettings, dst.battleSettings);
	}
}
