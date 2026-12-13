using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.Common;

public static class BattleLogExtensions
{
	public static string _0024jYA(this IEnumerable<BattleActorChar> _1, bool _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (BattleActorChar item in _1)
		{
			stringBuilder.AppendLine(item._0024JYA(_1));
		}
		return stringBuilder.ToString();
	}

	public static string _0024JYA(this BattleActorChar _1, bool _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1._0024QeC());
		List<int> list = new List<int>();
		foreach (ActorBufBase item in _1._0024uBC())
		{
			list.Add(item._0024wK());
		}
		if (_1)
		{
			return $"--CHR beforeCmdExec actorId:{_1._0024EbC()} charId:{_1._0024QeC()} curHp:{_1.GetCurrHp()} movePointMax:{_1._0024eEC()} orgLocation:{_1._0024xbC()._0024dH().ToString()} bufList:{list.ToString('|')} charName:{ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey)} teamId:{_1._0024JbC()} CHR--\r\n";
		}
		return $"--CHR actorId:{_1._0024EbC()} charId:{_1._0024QeC()} curHp:{_1.GetCurrHp()} curMovePoint:{_1._0024dEC()} movePointMax:{_1._0024eEC()} location:{_1._0024pbC().ToString()} orgLocation:{_1._0024xbC()._0024dH().ToString()} bufList:{list.ToString('|')} charName:{ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey)} teamId:{_1._0024JbC()} CHR--\r\n";
	}

	public static string _0024kYA(this RandomFix64 _1)
	{
		return $"--RAND :{_1} RAND--\r\n";
	}

	public static string _0024KYA(this BattleEventTrigger _1)
	{
		return $"--TRG trigger:{_1._0024BYA()} is triggered TGR--\r\n";
	}

	public static string _0024lYA(this FightCmd _1)
	{
		if (_1.m_cmdType == FightCmdType.CastSkill)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1.m_param3);
			return $"--CMD {_1} ({ConfigDataUtils._0024kGb(configDataSkillInfo.NameStrKey)}) CMD--\r\n";
		}
		return $"--CMD {_1} CMD--\r\n";
	}

	public static string _0024LYA(this ConfigDataBattleSceneActionInfo _1)
	{
		return $"--SA {_1.ID} exec SA--\r\n";
	}

	public static string _0024mYA(this ActorBufBase _1)
	{
		int num = ((_1._0024al() != null) ? _1._0024al()._0024EbC() : 0);
		return $"--BUF_TR buf Id:{_1._0024wK()} InstanceId:{_1._0024WK()} actorId:{num} BUF_TR--\r\n";
	}

	public static string _0024MYA(this BattleCompFightBase _1)
	{
		return $"--Turn:{_1._0024gUC()} Turn--\r\n";
	}
}
