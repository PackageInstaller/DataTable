using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class GameModeLobby : BeanBase
{
	public readonly int Id;

	public readonly int? GameModeName;

	public readonly int? ModeComment;

	public readonly int Modedescribe;

	public readonly int Icon;

	public readonly int? Label;

	public readonly int TabIcon;

	public readonly int ModeGroup;

	public readonly List<int> ModeLabel;

	public readonly bool TeamListShow;

	public readonly Dictionary<int, int> MapPool;

	public readonly int CombatType;

	public readonly List<int> Team;

	public readonly List<int> Faction;

	public readonly List<int> MinTeamPerson;

	public readonly int CampLimit;

	public readonly int MaxPerson;

	public readonly bool SoloMatch;

	public readonly bool IfNoMatch;

	public readonly bool IsOpen;

	public readonly bool IdleDetermination;

	public readonly bool IsTest;

	public readonly List<int> GameReward;

	public readonly int WatchNum;

	public readonly List<int> MinMap;

	public readonly int GoldBonusCard;

	public readonly int BanPickId;

	public readonly List<string> TimeLimit;

	public readonly int ListOrder;

	public const int __ID__ = -1607745218;

	public GameModeLobby(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			GameModeName = _buf.ReadInt();
		}
		else
		{
			GameModeName = null;
		}
		if (_buf.ReadBool())
		{
			ModeComment = _buf.ReadInt();
		}
		else
		{
			ModeComment = null;
		}
		Modedescribe = _buf.ReadInt();
		Icon = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Label = _buf.ReadInt();
		}
		else
		{
			Label = null;
		}
		TabIcon = _buf.ReadInt();
		ModeGroup = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ModeLabel = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			ModeLabel.Add(item);
		}
		TeamListShow = _buf.ReadBool();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		MapPool = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			MapPool.Add(key, value);
		}
		CombatType = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		Team = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item2 = _buf.ReadInt();
			Team.Add(item2);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		Faction = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item3 = _buf.ReadInt();
			Faction.Add(item3);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		MinTeamPerson = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item4 = _buf.ReadInt();
			MinTeamPerson.Add(item4);
		}
		CampLimit = _buf.ReadInt();
		MaxPerson = _buf.ReadInt();
		SoloMatch = _buf.ReadBool();
		IfNoMatch = _buf.ReadBool();
		IsOpen = _buf.ReadBool();
		IdleDetermination = _buf.ReadBool();
		IsTest = _buf.ReadBool();
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		GameReward = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item5 = _buf.ReadInt();
			GameReward.Add(item5);
		}
		WatchNum = _buf.ReadInt();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		MinMap = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item6 = _buf.ReadInt();
			MinMap.Add(item6);
		}
		GoldBonusCard = _buf.ReadInt();
		BanPickId = _buf.ReadInt();
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		TimeLimit = new List<string>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			string item7 = _buf.ReadString();
			TimeLimit.Add(item7);
		}
		ListOrder = _buf.ReadInt();
	}

	public static GameModeLobby DeserializeGameModeLobby(ByteBuf _buf)
	{
		return new GameModeLobby(_buf);
	}

	public override int GetTypeId()
	{
		return -1607745218;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",gameModeName:" + GameModeName + ",ModeComment:" + ModeComment + ",Modedescribe:" + Modedescribe + ",Icon:" + Icon + ",Label:" + Label + ",TabIcon:" + TabIcon + ",ModeGroup:" + ModeGroup + ",ModeLabel:" + StringUtil.CollectionToString(ModeLabel) + ",TeamListShow:" + TeamListShow + ",MapPool:" + StringUtil.CollectionToString(MapPool) + ",combatType:" + CombatType + ",team:" + StringUtil.CollectionToString(Team) + ",faction:" + StringUtil.CollectionToString(Faction) + ",minTeamPerson:" + StringUtil.CollectionToString(MinTeamPerson) + ",campLimit:" + CampLimit + ",maxPerson:" + MaxPerson + ",soloMatch:" + SoloMatch + ",IfNoMatch:" + IfNoMatch + ",IsOpen:" + IsOpen + ",idleDetermination:" + IdleDetermination + ",IsTest:" + IsTest + ",GameReward:" + StringUtil.CollectionToString(GameReward) + ",watchNum:" + WatchNum + ",MinMap:" + StringUtil.CollectionToString(MinMap) + ",GoldBonusCard:" + GoldBonusCard + ",banPickId:" + BanPickId + ",timeLimit:" + StringUtil.CollectionToString(TimeLimit) + ",ListOrder:" + ListOrder + ",}";
	}
}
