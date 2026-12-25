using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.Common;

public static class BattleLogExtensions
{
	public static string _0024fzA(this IEnumerable<BattleActorChar> p1, bool p2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (BattleActorChar item in p1)
		{
			stringBuilder.AppendLine(item._0024FzA(p2));
		}
		return stringBuilder.ToString();
	}

	public static string _0024FzA(this BattleActorChar p1, bool p2)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1._0024IJC());
		List<int> list = new List<int>();
		foreach (ActorBufBase item in p1._0024LhC())
		{
			list.Add(item._0024wK());
		}
		if (p2)
		{
			return $"--CHR beforeCmdExec actorId:{p1._0024wgC()} charId:{p1._0024IJC()} curHp:{p1.GetCurrHp()} movePointMax:{p1._0024wJC()} orgLocation:{p1._0024OGC()._0024DH().ToString()} bufList:{list.ToString('|')} charName:{ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey)} teamId:{p1._0024bGC()} CHR--\r\n";
		}
		return $"--CHR actorId:{p1._0024wgC()} charId:{p1._0024IJC()} curHp:{p1.GetCurrHp()} curMovePoint:{p1._0024vJC()} movePointMax:{p1._0024wJC()} location:{p1._0024GGC().ToString()} orgLocation:{p1._0024OGC()._0024DH().ToString()} bufList:{list.ToString('|')} charName:{ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey)} teamId:{p1._0024bGC()} CHR--\r\n";
	}

	public static string _0024gzA(this RandomFix64 p1)
	{
		return $"--RAND :{p1} RAND--\r\n";
	}

	public static string _0024GzA(this BattleEventTrigger p1)
	{
		return $"--TRG trigger:{p1._0024xYA()} is triggered TGR--\r\n";
	}

	public static string _0024hzA(this FightCmd p1)
	{
		if (p1.m_cmdType == FightCmdType.CastSkill)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1.m_param3);
			return $"--CMD {p1} ({ConfigDataUtils._0024Shb(configDataSkillInfo.NameStrKey)}) CMD--\r\n";
		}
		return $"--CMD {p1} CMD--\r\n";
	}

	public static string _0024HzA(this ConfigDataBattleSceneActionInfo p1)
	{
		return $"--SA {p1.ID} exec SA--\r\n";
	}

	public static string _0024izA(this ActorBufBase p1)
	{
		int num = ((p1._0024al() != null) ? p1._0024al()._0024wgC() : 0);
		return $"--BUF_TR buf Id:{p1._0024wK()} InstanceId:{p1._0024WK()} actorId:{num} BUF_TR--\r\n";
	}

	public static string _0024IzA(this BattleCompFightBase p1)
	{
		return $"--Turn:{p1._0024jad()} Turn--\r\n";
	}
}
