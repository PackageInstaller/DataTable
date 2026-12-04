using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class ServerPlayerAntiCheatStateComponent : BaseComponent
{
	public HashSet<FireToken> BlacklistedFireTokens = new HashSet<FireToken>();

	public bool IsUnderDamageDelay;

	public float LastWeaponCheatReportTime;

	public float FirstReportTimeInKickWindow;

	public int ReportCountInKickWindow;

	public int TotalReportCount;

	public Queue<DelayedDamageInfo> DelayedDamageQueue = new Queue<DelayedDamageInfo>();

	public uint WeaponCheatStartFrame;

	public uint WeaponCheatEndFrame;

	public uint ShotsFiredInWindow;

	public uint WeaponCheatWeaponEntityID;

	public uint WeaponID;

	public int FireRateViolationCount;

	public int BulletCountViolationCount;

	public int InvalidFireAttempts;

	public override void OnReset()
	{
		InvalidFireAttempts = 0;
		FireRateViolationCount = 0;
		BulletCountViolationCount = 0;
		ShotsFiredInWindow = 0u;
		TotalReportCount = 0;
		WeaponCheatWeaponEntityID = 0u;
		WeaponID = 0u;
		WeaponCheatStartFrame = 0u;
		WeaponCheatEndFrame = 0u;
	}

	public bool IsCurFrameCheatINPUT()
	{
		return false;
	}

	public bool IsCurFrameCheatVELOCITY()
	{
		return false;
	}

	public bool IsCurFrameCheatWEAPON(uint curFrame)
	{
		if (curFrame >= WeaponCheatStartFrame && curFrame <= WeaponCheatEndFrame)
		{
			return true;
		}
		return false;
	}

	public bool IsCurFrameCheatPOSITION()
	{
		return false;
	}
}
