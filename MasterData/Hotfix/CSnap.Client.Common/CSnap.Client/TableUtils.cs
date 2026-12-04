using System.Collections.Generic;
using CSnap.Gameplay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public static class TableUtils
{
	public enum WeaponSkinsLocationType
	{
		DefaultLocation = 1,
		DefaultRotary,
		SecondLocation,
		SecondRotary,
		ThirdLocation,
		ThirdRotary,
		FourthLocation,
		ShopLocation,
		ShopRotary,
		FifthLocation,
		LotteryLocation,
		LotteryRotary,
		BPLocation,
		BPRotary,
		BPPreviewLocation,
		BPPreviewRotary,
		BPShopLocation,
		BPShopRotary,
		ShopgiftLocation,
		BPShopgiftRotary,
		ActivityLocation,
		ActivityRotary
	}

	public enum WeaponSkinsLocationV3Type
	{
		Pos = 1,
		Rot,
		Scale
	}

	public const int K_DECORATION_TABINDEX_HEAD = 0;

	public const int K_DECORATION_TABINDEX_FRAME = 1;

	public const int K_DECORATION_TABINDEX_CARD = 2;

	public const int K_DECORATION_TABINDEX_BUBBLE = 3;

	public const int K_DECORATION_TABINDEX_TITLE = 4;

	public const int K_DECORATION_TABINDEX_LOADINGFRAME = 5;

	public const int K_DECORATION_TABINDEX_NAMEPLATE = 6;

	public const int K_DECORATION_TABINDEX_GESTURE = 7;

	public const int K_ROLEPERFORMANCE_VIDEO_ID = 8;

	public const int K_WEAPONPERFORMANCE_VIDEO_ID = 17;

	public const int K_MATCH_SCREENID_VIDEO_ID = 999;

	public const int K_LOBBYLOOP_SCREEN_VIDEO_ID = 1000;

	public const int K_GAMECONST_USERSKINSHOWID = 17008;

	public const int K_USERBUBBLE_CELLICON_GCID = 1;

	public const int K_USERENTRY_CELLICON_GCID = 2;

	public const int K_USERTITLE_CELLICON_GCID = 3;

	public const int K_USERLOADBRODER_CELLICON_GCID = 4;

	public const int K_FUNCTIONID_SEASON = 2700;

	public const int K_TIPS_SAFEZONE = 200;

	public const int K_TIPS_NORMALPOI_OPEN = 202;

	public const int K_TIPS_ARAM_WINCONDITION = 203;

	public const int K_TIPS_GOLDRUSH_SUBMITSCORE = 351;

	public const int K_TIPS_MINION_UPGRADED_ALLANCE = 353;

	public const int K_TIPS_MINION_UPGRADED_ENEMY = 354;

	public const int K_TIPS_NEWBD = 390;

	public const int K_TIPS_LOWAMMO = 400;

	public const int K_TIPS_INCOOLDOWN = 500;

	public const int K_TIPS_ITEM_NOTENOUGHT = 505;

	public const int K_TIPS_SWITCHROLE_INCOOLDOWN = 504;

	public const int K_TIPS_PVP_SHUTDOWN = 610;

	public const int K_TIPS_SWITCHPOI = 800;

	public const int K_TIPS_POICOUNTDOWN = 801;

	public const int K_TIPS_PVP_WIN = 900;

	public const int K_TIPS_PVP_LOSE = 1000;

	public const int K_TIPS_PVP_DRAW = 1100;

	public const int K_TIPS_PVE_MISSION_SUCCESS = 1200;

	public const int K_TIPS_PVE_MISSION_FAIL = 1300;

	public const int K_TIPS_TIME_COUNTDOWN = 1400;

	public const int K_TIPS_TURRETDESTORY_ALLIANCE = 1801;

	public const int K_TIPS_TURRETDESTORY_ENEMY = 1800;

	public const int K_TIPS_KILL_SOMEONE = 620;

	public const int K_TIPS_ASSIST_KILL_SOMEONE = 621;

	public const int K_TIPS_SURRENDER_FRIEND = 1806;

	public const int K_TIPS_SURRENDER_ENEMY = 1807;

	public const int K_TIPS_SURRENDER_REJECT = 1808;

	public const int K_TIPS_OCCUPY_OCCUPYING = 1818;

	public const int K_TIPS_OCCUPY_OCCUPIED = 1819;

	public const int K_TIPS_OCCUPY_PROGRESS = 1820;

	public const int K_TIPS_OCCUPY_COMPLETE_OCCUPIED = 1839;

	public const int K_TIPS_TEAM_WIPE_ALLY = 623;

	public const int K_TIPS_TEAM_WIPE_ENEMY = 622;

	public const int K_TIPS_FIRST_BLOOD_ALLY = 600;

	public const int K_TIPS_FIRST_BLOOD_ENEMY = 624;

	public const int K_TIPS_LEAD_CHANGE_ALLY = 1838;

	public const int K_TIPS_LEAD_CHANGE_ENEMY = 1837;

	public const int AUDIO_COMMON_COUNTDOWN = 1001;

	public static string GetTbAttrUIText(this Attribute data, int value)
	{
		if (data == null)
		{
			return string.Empty;
		}
		if (data.DataType == 1)
		{
			return data.DisplayType switch
			{
				1 => IntToStringCache.ToStringCached(value), 
				2 => $"{(float)value * 100f}%", 
				3 => value.ToString().PadLeft(2), 
				4 => string.Format("{0}%", ((float)value * 100f).ToString("F2")), 
				5 => IntToStringCache.ToStringCached(value), 
				6 => IntToStringCache.ToStringCached((int)((float)value * 0.001f)), 
				7 => string.Format("{0}", ((float)value * 0.001f).ToString("F2")), 
				_ => IntToStringCache.ToStringCached(value), 
			};
		}
		if (data.DataType == 2)
		{
			float num = (float)value * 0.001f;
			return data.DisplayType switch
			{
				1 => num.ToString(), 
				2 => $"{num * 100f}%", 
				3 => num.ToString().PadLeft(2), 
				4 => string.Format("{0}%", (num * 100f).ToString("F2")), 
				5 => num.ToString(), 
				6 => IntToStringCache.ToStringCached((int)(num * 0.001f)), 
				7 => string.Format("{0}", ((float)value * 0.001f).ToString("F2")), 
				_ => num.ToString(), 
			};
		}
		return IntToStringCache.ToStringCached(value);
	}

	public static bool IsRoleADUniversal(this AvatarDecoration tbAD, int roleId)
	{
		if (tbAD == null)
		{
			return true;
		}
		if (tbAD.UniversalTag == null || tbAD.UniversalTag.Count == 0)
		{
			return true;
		}
		return tbAD.UniversalTag.Contains(roleId);
	}

	public static Vector3 ToPosition(this FormationCamera tbFC)
	{
		if (tbFC != null && tbFC.Position != null && tbFC.Position.Length >= 3)
		{
			return new Vector3(tbFC.Position[0], tbFC.Position[1], tbFC.Position[2]);
		}
		return Vector3.zero;
	}

	public static Vector3 ToLocalEuler(this FormationCamera tbFC)
	{
		if (tbFC != null && tbFC.Rotation != null && tbFC.Rotation.Length >= 3)
		{
			return new Vector3(tbFC.Rotation[0], tbFC.Rotation[1], tbFC.Rotation[2]);
		}
		return Vector3.zero;
	}

	public static Vector3 ToLocalScale(this FormationCamera tbFC)
	{
		if (tbFC != null && tbFC.Scale != null && tbFC.Scale.Length >= 3)
		{
			return new Vector3(tbFC.Scale[0], tbFC.Scale[1], tbFC.Scale[2]);
		}
		return Vector3.zero;
	}

	public static TierRes GetTbTierRes(this LadderTier tbLT)
	{
		if (tbLT == null)
		{
			return null;
		}
		return PbConfigManager.GetTables().TbTierRes.Get(tbLT.TierResID);
	}

	public static BaseSceneConfig GetBaseSceneConfig(this SceneGameModeConfig tbSGM)
	{
		if (tbSGM == null)
		{
			return null;
		}
		return PbConfigManager.GetTables().TbBaseSceneConfig.Get(tbSGM.IdScene);
	}

	public static bool IsGameModeOpen(this GameModeLobby tbGML)
	{
		if (tbGML != null)
		{
			if (tbGML.TimeLimit != null && tbGML.TimeLimit.Count > 1)
			{
				long serverTimeStampMs = Util.GetServerTimeStampMs();
				long num = Util.TBConvertToUnixTimestampMs(tbGML.TimeLimit.get_Item(0), isLocalTime: true);
				long num2 = Util.TBConvertToUnixTimestampMs(tbGML.TimeLimit.get_Item(1), isLocalTime: true);
				if (serverTimeStampMs >= num)
				{
					return serverTimeStampMs < num2;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static int GetADPartId(this AvatarDecoration tbAD)
	{
		if (tbAD == null)
		{
			return 1;
		}
		if (tbAD.SocketList.Count <= 0)
		{
			return 1;
		}
		return tbAD.SocketList.get_Item(0);
	}

	public static int SortDecoration(DecorationSort l, DecorationSort r)
	{
		if (l.owned && !r.owned)
		{
			return -1;
		}
		if (!l.owned && r.owned)
		{
			return 1;
		}
		if (l.tbData.Order == r.tbData.Order)
		{
			return -1;
		}
		return l.tbData.Order - r.tbData.Order;
	}

	public static Vector3 GetWeaponSkinsLocation(this WeaponSkinsLocation data, WeaponSkinsLocationType type, WeaponSkinsLocationV3Type v3Type)
	{
		if (data == null)
		{
			return Vector3.zero;
		}
		return type switch
		{
			WeaponSkinsLocationType.DefaultLocation => GetWeaponSkinsLocationV3Type(data.DefaultLocation, v3Type), 
			WeaponSkinsLocationType.DefaultRotary => GetWeaponSkinsLocationV3Type(data.DefaultRotary, v3Type), 
			WeaponSkinsLocationType.SecondLocation => GetWeaponSkinsLocationV3Type(data.SecondLocation, v3Type), 
			WeaponSkinsLocationType.SecondRotary => GetWeaponSkinsLocationV3Type(data.SecondRotary, v3Type), 
			WeaponSkinsLocationType.ThirdLocation => GetWeaponSkinsLocationV3Type(data.ThirdLocation, v3Type), 
			WeaponSkinsLocationType.ThirdRotary => GetWeaponSkinsLocationV3Type(data.ThirdRotary, v3Type), 
			WeaponSkinsLocationType.FourthLocation => GetWeaponSkinsLocationV3Type(data.FourthLocation, v3Type), 
			WeaponSkinsLocationType.ShopLocation => GetWeaponSkinsLocationV3Type(data.ShopLocation, v3Type), 
			WeaponSkinsLocationType.ShopRotary => GetWeaponSkinsLocationV3Type(data.ShopRotary, v3Type), 
			WeaponSkinsLocationType.FifthLocation => GetWeaponSkinsLocationV3Type(data.FifthLocation, v3Type), 
			WeaponSkinsLocationType.LotteryLocation => GetWeaponSkinsLocationV3Type(data.LotteryTableLocation, v3Type), 
			WeaponSkinsLocationType.LotteryRotary => GetWeaponSkinsLocationV3Type(data.LotteryTableRotary, v3Type), 
			WeaponSkinsLocationType.BPLocation => GetWeaponSkinsLocationV3Type(data.BPLocation, v3Type), 
			WeaponSkinsLocationType.BPRotary => GetWeaponSkinsLocationV3Type(data.BPRotary, v3Type), 
			WeaponSkinsLocationType.BPPreviewLocation => GetWeaponSkinsLocationV3Type(data.BPPreviewLocation, v3Type), 
			WeaponSkinsLocationType.BPPreviewRotary => GetWeaponSkinsLocationV3Type(data.BPPreviewRotary, v3Type), 
			WeaponSkinsLocationType.BPShopLocation => GetWeaponSkinsLocationV3Type(data.BPMainLocation, v3Type), 
			WeaponSkinsLocationType.BPShopRotary => GetWeaponSkinsLocationV3Type(data.BPMainRotary, v3Type), 
			WeaponSkinsLocationType.ShopgiftLocation => GetWeaponSkinsLocationV3Type(data.ShopgiftLocation, v3Type), 
			WeaponSkinsLocationType.BPShopgiftRotary => GetWeaponSkinsLocationV3Type(data.ShopgiftRotary, v3Type), 
			WeaponSkinsLocationType.ActivityLocation => GetWeaponSkinsLocationV3Type(data.ActivityLocation, v3Type), 
			WeaponSkinsLocationType.ActivityRotary => GetWeaponSkinsLocationV3Type(data.ActivityRotary, v3Type), 
			_ => Vector3.zero, 
		};
	}

	public static Vector3 GetWeaponSkinsLocationV3Type(List<float> location, WeaponSkinsLocationV3Type v3Type)
	{
		switch (v3Type)
		{
		case WeaponSkinsLocationV3Type.Pos:
			if (location.Count < 3)
			{
				return Vector3.zero;
			}
			return new Vector3(location.get_Item(0), location.get_Item(1), location.get_Item(2));
		case WeaponSkinsLocationV3Type.Rot:
			if (location.Count < 6)
			{
				return Vector3.zero;
			}
			return new Vector3(location.get_Item(3), location.get_Item(4), location.get_Item(5));
		case WeaponSkinsLocationV3Type.Scale:
			if (location.Count < 9)
			{
				return Vector3.zero;
			}
			return new Vector3(location.get_Item(6), location.get_Item(7), location.get_Item(8));
		default:
			return Vector3.zero;
		}
	}
}
