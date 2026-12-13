using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.Common;

public static class BattleLogExtensions
{
	public static string _0024kYA(this IEnumerable<BattleActorChar> _1, bool _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (BattleActorChar item in _1)
		{
			stringBuilder.AppendLine(item._0024KYA(_1));
		}
		return stringBuilder.ToString();
	}

	public static string _0024KYA(this BattleActorChar _1, bool _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1._0024MIC());
		List<int> list = new List<int>();
		foreach (ActorBufBase item in _1._0024PgC())
		{
			list.Add(item._0024wK());
		}
		if (_1)
		{
			return $"--CHR beforeCmdExec actorId:{_1._0024AFC()} charId:{_1._0024MIC()} curHp:{_1.GetCurrHp()} movePointMax:{_1._0024ajC()} orgLocation:{_1._0024tFC()._0024DH().ToString()} bufList:{list.ToString('|')} charName:{ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey)} teamId:{_1._0024FFC()} CHR--\r\n";
		}
		return $"--CHR actorId:{_1._0024AFC()} charId:{_1._0024MIC()} curHp:{_1.GetCurrHp()} curMovePoint:{_1._0024zIC()} movePointMax:{_1._0024ajC()} location:{_1._0024lFC().ToString()} orgLocation:{_1._0024tFC()._0024DH().ToString()} bufList:{list.ToString('|')} charName:{ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey)} teamId:{_1._0024FFC()} CHR--\r\n";
	}

	public static string _0024lYA(this RandomFix64 _1)
	{
		return $"--RAND :{_1} RAND--\r\n";
	}

	public static string _0024LYA(this BattleEventTrigger _1)
	{
		return $"--TRG trigger:{_1._0024dYA()} is triggered TGR--\r\n";
	}

	public static string _0024mYA(this FightCmd _1)
	{
		if (_1.m_cmdType == FightCmdType.CastSkill)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1.m_param3);
			return $"--CMD {_1} ({ConfigDataUtils._0024MGb(configDataSkillInfo.NameStrKey)}) CMD--\r\n";
		}
		return $"--CMD {_1} CMD--\r\n";
	}

	public static string _0024MYA(this ConfigDataBattleSceneActionInfo _1)
	{
		return $"--SA {_1.ID} exec SA--\r\n";
	}

	public static string _0024nYA(this ActorBufBase _1)
	{
		int num = ((_1._0024al() != null) ? _1._0024al()._0024AFC() : 0);
		return $"--BUF_TR buf Id:{_1._0024wK()} InstanceId:{_1._0024WK()} actorId:{num} BUF_TR--\r\n";
	}

	public static string _0024NYA(this BattleCompFightBase _1)
	{
		return $"--Turn:{_1._0024izC()} Turn--\r\n";
	}
}
