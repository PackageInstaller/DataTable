using System.IO;
using CSnap.Client;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;
using com.csnap.framework.asset;

public class AudioSetting
{
	public static readonly string soundBanksPath = "Audio/GeneratedSoundBanks";

	public static readonly string moveSwitchGroup = "Material";

	public static readonly string defaultMoveMaterial = "Gravel";

	public static readonly string inRoomSwitchGroup = "Player_Pos_States";

	public static readonly string inRoomStateIn = "Indoor";

	public static readonly string inRoomStateOut = "Outdoor";

	public static readonly Vector3 offset = Vector3.up * 0.1f;

	public static readonly Vector3 dir = Vector3.down;

	public static readonly string WEAPONCOMMON = "WEAPON_COMMON";

	public static readonly string UIBATTLE = "UI_BATTLE";

	public static readonly string BATTLEHITMATERIAL = "BATTLE_HITMATERIAL";

	public static readonly string MUSICBATTLE = "MUSIC_BATTLE";

	public static readonly string COMMON = "COMMON";

	public static readonly string BATTLE_AMB_BATTLEFIELD = "BATTLE_AMB_BATTLEFIELD";

	public static readonly string BATTLE_BUILD_COMMON = "BATTLE_BUILD_COMMON";

	public static readonly string ENEMY_CYCLOPS_GRE = "ENEMY_CYCLOPS_GRE";

	public static readonly string ENEMY_CYCLOPS_ROC = "ENEMY_CYCLOPS_ROC";

	public static readonly string ENEMY_CYCLOPS_COMMON = "ENEMY_CYCLOPS_COMMON";

	public static readonly string BATTLE_COMMON = "BATTLE_COMMON";

	public static readonly string TACTICALGEAR = "TACTICALGEAR";

	public static readonly string VOICE_BROADCAST_COMMON = "VOICE_BROADCAST_COMMON";

	public static readonly string CHARACTER_COMMON_MOVE = "CHARACTER_COMMON_MOVE";

	public static readonly string CHARACTER_COMMON_HIT = "CHARACTER_COMMON_HIT";

	public static readonly string WEAPON_BD = "WEAPON_BD";

	public static readonly string TEMP = "TEMP";

	public static readonly string[] UsualBanks = new string[3] { "Init", "MUSIC_SYSTEM", "UI_SYSTEM" };

	private static string _soundBankFloderPath = string.Empty;

	public static string SoundBankFloderPath
	{
		get
		{
			if (string.IsNullOrEmpty(_soundBankFloderPath))
			{
				string path = Path.Combine(soundBanksPath, PathUtil.GetPlatformName());
				PathUtil.FixFileSlashes(ref path);
				_soundBankFloderPath = path;
			}
			return _soundBankFloderPath;
		}
	}

	public static string GetSourceFolderAddr()
	{
		string path = Path.Combine(Application.streamingAssetsPath, SoundBankFloderPath);
		PathUtil.FixFileSlashes(ref path);
		return path;
	}

	public static string GetDestinationFolderAddr()
	{
		return GetFullSoundBankPathEditor();
	}

	public static string GetFullSoundBankPathEditor()
	{
		string path = Path.Combine(Application.streamingAssetsPath, SoundBankFloderPath);
		PathUtil.FixFileSlashes(ref path);
		return path;
	}

	public static string GetSoundBankOuterDLCAddr()
	{
		return VFileSystem.Instance.GetOuterPath(SoundBankFloderPath);
	}

	public static string GetSoundBankStreamingAssetsPath()
	{
		return Application.streamingAssetsPath + "/Audio";
	}

	private static PlayerSoundEffectConfig GetSoundEffectConfig(World world, int soundEffectIndex)
	{
		return world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPlayerSoundEffectConfig?.Get(soundEffectIndex);
	}

	public static string GetMoveSound(World world, int soundEffectIndex, AudioManager.EEntityType entityType)
	{
		PlayerSoundEffectConfig soundEffectConfig = GetSoundEffectConfig(world, soundEffectIndex);
		if (soundEffectConfig == null)
		{
			return "";
		}
		return entityType switch
		{
			AudioManager.EEntityType.LocalPlayer => soundEffectConfig.Movesound1p, 
			AudioManager.EEntityType.Teammate => soundEffectConfig.MovesoundTeammate, 
			AudioManager.EEntityType.Enemy => soundEffectConfig.MovesoundEnemy, 
			_ => "", 
		};
	}

	public static string GetJumpSound(World world, uint entityId, int soundEffectIndex)
	{
		bool flag = CameraUtil.IsCameraOwnerEntity(world, entityId);
		PlayerSoundEffectConfig soundEffectConfig = GetSoundEffectConfig(world, soundEffectIndex);
		if (soundEffectConfig != null)
		{
			if (!flag)
			{
				return soundEffectConfig.JumpSound3p;
			}
			return soundEffectConfig.JumpSound;
		}
		return "";
	}

	public static string GetLandSound(World world, uint entityId, int soundEffectIndex)
	{
		bool flag = CameraUtil.IsCameraOwnerEntity(world, entityId);
		PlayerSoundEffectConfig soundEffectConfig = GetSoundEffectConfig(world, soundEffectIndex);
		if (soundEffectConfig != null)
		{
			if (!flag)
			{
				return soundEffectConfig.JumpLandSound3p;
			}
			return soundEffectConfig.JumpLandSound;
		}
		return "";
	}

	public static string GetResurrectedSound(World world, int soundEffectIndex)
	{
		PlayerSoundEffectConfig soundEffectConfig = GetSoundEffectConfig(world, soundEffectIndex);
		if (soundEffectConfig != null)
		{
			return soundEffectConfig.RespawnSound;
		}
		return "";
	}

	public static string GetFarAttackSound(World world, uint entityId, int soundEffectIndex)
	{
		bool flag = CameraUtil.IsCameraOwnerEntity(world, entityId);
		PlayerSoundEffectConfig soundEffectConfig = GetSoundEffectConfig(world, soundEffectIndex);
		if (soundEffectConfig != null)
		{
			if (!flag)
			{
				return soundEffectConfig.FarAttackHit3p;
			}
			return soundEffectConfig.FarAttackHit;
		}
		return "";
	}

	public static string GetShieldFarAttackSound(World world, uint entityId, int soundEffectIndex)
	{
		bool flag = CameraUtil.IsCameraOwnerEntity(world, entityId);
		PlayerSoundEffectConfig soundEffectConfig = GetSoundEffectConfig(world, soundEffectIndex);
		if (soundEffectConfig != null)
		{
			if (!flag)
			{
				return soundEffectConfig.ShieldFarAttackHit3p;
			}
			return soundEffectConfig.ShieldFarAttackHit;
		}
		return "";
	}

	public static string GetNearAttackSound(World world, uint entityId, int soundEffectIndex)
	{
		bool flag = CameraUtil.IsCameraOwnerEntity(world, entityId);
		PlayerSoundEffectConfig soundEffectConfig = GetSoundEffectConfig(world, soundEffectIndex);
		if (soundEffectConfig != null)
		{
			if (!flag)
			{
				return soundEffectConfig.NearAttackHit3p;
			}
			return soundEffectConfig.NearAttackHit;
		}
		return "";
	}

	public static string GetShieldNearAttackSound(World world, uint entityId, int soundEffectIndex)
	{
		bool flag = CameraUtil.IsCameraOwnerEntity(world, entityId);
		PlayerSoundEffectConfig soundEffectConfig = GetSoundEffectConfig(world, soundEffectIndex);
		if (soundEffectConfig != null)
		{
			if (!flag)
			{
				return soundEffectConfig.ShieldNearAttackHit3p;
			}
			return soundEffectConfig.ShieldNearAttackHit;
		}
		return "";
	}

	public static int GetPlayerSoundEffectIndex(World world, Entity entity)
	{
		if (entity == null)
		{
			return 0;
		}
		RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent, Game>();
		return world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbRoleBase.Get((int)component.m_PlayerRoleId)?.PlayerSoundEffectIndex ?? 0;
	}
}
