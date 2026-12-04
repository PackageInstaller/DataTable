using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[Game]
[DontSerialize]
[ResetSingleton]
public class ClientSkillRebuildMonitorSingletonComponent : BaseComponent
{
	public uint LastAskRebuildFrame;

	public const uint ASK_REBUILD_COOLDOWN = 100u;

	public uint LastKeyBattleInfoPkgNumber;

	public bool IsGmTestLossKeyBattleInfoPkg;

	public bool IsGmTestCloseAskRebuildWhenPkgLoss;

	public Dictionary<EStatusEffectType, uint> StatusBeginFrameDict = new Dictionary<EStatusEffectType, uint>();

	public const uint STATUS_OVERTIME_FRAME_THRESHOLD = 900u;

	public static readonly EStatusEffectType[] CLIENT_MONITOR_STATUS_LIST = new EStatusEffectType[4]
	{
		EStatusEffectType.Freeze,
		EStatusEffectType.BlockDash,
		EStatusEffectType.BlockBigAbility,
		EStatusEffectType.Stun
	};

	public override void OnReset()
	{
		LastAskRebuildFrame = 0u;
		LastKeyBattleInfoPkgNumber = 0u;
		IsGmTestLossKeyBattleInfoPkg = false;
		IsGmTestCloseAskRebuildWhenPkgLoss = false;
		StatusBeginFrameDict.Clear();
	}
}
