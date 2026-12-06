using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JMJIHBDNBHF : IMessage<JMJIHBDNBHF>, IMessage, IEquatable<JMJIHBDNBHF>, IDeepCloneable<JMJIHBDNBHF>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class OOABBEOAMIP
	{
		public enum ECDGNHPHMDP
		{
			[OriginalName("WeeklySimCombat")]
			WeeklySimCombat = 0,
			[OriginalName("PvpDailyPoints")]
			PvpDailyPoints = 1,
			[OriginalName("PvpGuide")]
			PvpGuide = 2,
			[OriginalName("BattlepassDaily")]
			BattlepassDaily = 3,
			[OriginalName("BattlepassShare")]
			BattlepassShare = 5,
			[OriginalName("BattlepassWeekly")]
			BattlepassWeekly = 6,
			[OriginalName("DarkZoneCycle")]
			DarkZoneCycle = 7,
			[OriginalName("DarkZonePermanent")]
			DarkZonePermanent = 8,
			[OriginalName("WeeklyChallenge")]
			WeeklyChallenge = 9,
			[OriginalName("Achievement")]
			Achievement = 10,
			[OriginalName("Guide")]
			Guide = 11,
			[OriginalName("Daily")]
			Daily = 12,
			[OriginalName("Week")]
			Week = 13,
			[OriginalName("BattlepassAccept")]
			BattlepassAccept = 14,
			[OriginalName("ThemeWarmUp")]
			ThemeWarmUp = 15,
			[OriginalName("Newbee")]
			Newbee = 16,
			[OriginalName("MonopolyDaily")]
			MonopolyDaily = 17,
			[OriginalName("MonopolyTask")]
			MonopolyTask = 18,
			[OriginalName("Amo")]
			Amo = 19,
			[OriginalName("DarkZoneAchievement")]
			DarkZoneAchievement = 20,
			[OriginalName("SimCafeGrade")]
			SimCafeGrade = 21,
			[OriginalName("Back")]
			Back = 22,
			[OriginalName("Treasure")]
			Treasure = 23,
			[OriginalName("SimCafeWarmUp")]
			SimCafeWarmUp = 24,
			[OriginalName("Bingo")]
			Bingo = 25,
			[OriginalName("ActivityBingo")]
			ActivityBingo = 26,
			[OriginalName("ActivityCollection")]
			ActivityCollection = 27,
			[OriginalName("GeopoliticalWarmUp")]
			GeopoliticalWarmUp = 28,
			[OriginalName("ControlFight")]
			ControlFight = 29,
			[OriginalName("ActivityDispatch")]
			ActivityDispatch = 30,
			[OriginalName("GeopoliticalDaily")]
			GeopoliticalDaily = 31,
			[OriginalName("GeopoliticalFormal")]
			GeopoliticalFormal = 32,
			[OriginalName("ActivityMainTask")]
			ActivityMainTask = 33,
			[OriginalName("RubyShop")]
			RubyShop = 34,
			[OriginalName("BeginnerLevel")]
			BeginnerLevel = 35,
			[OriginalName("StageFight")]
			StageFight = 36,
			[OriginalName("SandBox")]
			SandBox = 37,
			[OriginalName("Rouge")]
			Rouge = 38,
			[OriginalName("GunExamine")]
			GunExamine = 39,
			[OriginalName("TpsShoot")]
			TpsShoot = 40,
			[OriginalName("ActivityFreeSkin")]
			ActivityFreeSkin = 41,
			[OriginalName("RichMan")]
			RichMan = 42,
			[OriginalName("Dungeon")]
			Dungeon = 43,
			[OriginalName("Shootspace")]
			Shootspace = 44,
			[OriginalName("BattlepassSeason")]
			BattlepassSeason = 45,
			[OriginalName("KittyCafe")]
			KittyCafe = 46,
			[OriginalName("BackBattlePass")]
			BackBattlePass = 47,
			[OriginalName("ActivityItemTask")]
			ActivityItemTask = 48,
			[OriginalName("Motorcycle")]
			Motorcycle = 49,
			[OriginalName("AchievementChallenge")]
			AchievementChallenge = 50,
			[OriginalName("LoadingPicture")]
			LoadingPicture = 51,
			[OriginalName("NewSystem")]
			NewSystem = 52,
			[OriginalName("PastEventStage")]
			PastEventStage = 53,
			[OriginalName("Lottery")]
			Lottery = 54,
			[OriginalName("EventReward")]
			EventReward = 55,
			[OriginalName("WorldBoss")]
			WorldBoss = 56,
			[OriginalName("LobbyMiniGame")]
			LobbyMiniGame = 57,
			[OriginalName("KittyCafe2")]
			KittyCafe2 = 58,
			[OriginalName("EventTask")]
			EventTask = 59,
			[OriginalName("YunTuChess")]
			YunTuChess = 60,
			[OriginalName("BattlepassDailyTimeLimit")]
			BattlepassDailyTimeLimit = 61,
			[OriginalName("BattlepassWeeklyTimeLimit")]
			BattlepassWeeklyTimeLimit = 62,
			[OriginalName("BattlepassSeasonTimeLimit")]
			BattlepassSeasonTimeLimit = 63,
			[OriginalName("LobbyPartyNotes")]
			LobbyPartyNotes = 64,
			[OriginalName("LotteryV2")]
			LotteryV2 = 65,
			[OriginalName("AchievementPs")]
			AchievementPs = 66,
			[OriginalName("ButtGame")]
			ButtGame = 67,
			[OriginalName("OneTime")]
			OneTime = 68,
			[OriginalName("TransformGunUnlock")]
			TransformGunUnlock = 69,
			[OriginalName("EventEndlessTower")]
			EventEndlessTower = 70,
			[OriginalName("LobbyPlant")]
			LobbyPlant = 71,
			[OriginalName("ButtGameV2")]
			ButtGameV2 = 72,
			[OriginalName("AmoTesco")]
			AmoTesco = 73,
			[OriginalName("Iwanna")]
			Iwanna = 74,
			[OriginalName("LobbyBedRoom")]
			LobbyBedRoom = 75,
			[OriginalName("DarkovSeason")]
			DarkovSeason = 76,
			[OriginalName("BackV3")]
			BackV3 = 77,
			[OriginalName("CharacterRerun")]
			CharacterRerun = 78,
			[OriginalName("BattlepassCommonDaily")]
			BattlepassCommonDaily = 79,
			[OriginalName("BattlepassCommonWeekly")]
			BattlepassCommonWeekly = 80,
			[OriginalName("BattlepassCommonSeason")]
			BattlepassCommonSeason = 81,
			[OriginalName("FitnessGame")]
			FitnessGame = 82,
			[OriginalName("DarkovEndGame")]
			DarkovEndGame = 83,
			[OriginalName("DarkvUnlock")]
			DarkvUnlock = 84,
			[OriginalName("AnniversaryCake")]
			AnniversaryCake = 85,
			[OriginalName("Max")]
			Max = 86
		}
	}

	private static readonly MessageParser<JMJIHBDNBHF> MMNJJHHIGGP = new MessageParser<JMJIHBDNBHF>(() => new JMJIHBDNBHF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private OOABBEOAMIP.ECDGNHPHMDP GCMIOPOCHGH;

	public const int OKMLHDAHKMB = 4;

	private static readonly MapField<uint, bool>.Codec JEHNMJICHEL = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 34u);

	private readonly MapField<uint, bool> NGCHFKAFNBN = new MapField<uint, bool>();

	public const int LCMILGPIPGD = 5;

	private static readonly MapField<uint, bool>.Codec FFIJINGKFFF = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 42u);

	private readonly MapField<uint, bool> CIBPCAIFDJF = new MapField<uint, bool>();

	public const int PFMOIMBHEBJ = 6;

	private static readonly MapField<uint, long>.Codec AFMNNBJBIEO = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 50u);

	private readonly MapField<uint, long> OGCKINADLKO = new MapField<uint, long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JMJIHBDNBHF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOABBEOAMIP.ECDGNHPHMDP NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> CDLGLPAMBLK => NGCHFKAFNBN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> BFAPDIMJEMH => CIBPCAIFDJF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, long> MFOLMFBDLOD => OGCKINADLKO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != OOABBEOAMIP.ECDGNHPHMDP.WeeklySimCombat)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
		CIBPCAIFDJF.WriteTo(ref PIDKCNDGKEF, FFIJINGKFFF);
		OGCKINADLKO.WriteTo(ref PIDKCNDGKEF, AFMNNBJBIEO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JMJIHBDNBHF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != OOABBEOAMIP.ECDGNHPHMDP.WeeklySimCombat)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= CDLGLPAMBLK.GetHashCode();
		num ^= BFAPDIMJEMH.GetHashCode();
		num ^= MFOLMFBDLOD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMJIHBDNBHF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JMJIHBDNBHF(JMJIHBDNBHF FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		CIBPCAIFDJF = FAGMGGJEEDO.CIBPCAIFDJF.Clone();
		OGCKINADLKO = FAGMGGJEEDO.OGCKINADLKO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JMJIHBDNBHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NLCEOGLCJCH != OOABBEOAMIP.ECDGNHPHMDP.WeeklySimCombat)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
			CIBPCAIFDJF.Add(FAGMGGJEEDO.CIBPCAIFDJF);
			OGCKINADLKO.Add(FAGMGGJEEDO.OGCKINADLKO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				NLCEOGLCJCH = (OOABBEOAMIP.ECDGNHPHMDP)NJLELAOLJLP.ReadEnum();
				break;
			case 34u:
				NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
				break;
			case 42u:
				CIBPCAIFDJF.AddEntriesFrom(ref NJLELAOLJLP, FFIJINGKFFF);
				break;
			case 50u:
				OGCKINADLKO.AddEntriesFrom(ref NJLELAOLJLP, AFMNNBJBIEO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMJIHBDNBHF Clone()
	{
		return new JMJIHBDNBHF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JMJIHBDNBHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		if (!BFAPDIMJEMH.Equals(FAGMGGJEEDO.BFAPDIMJEMH))
		{
			return false;
		}
		if (!MFOLMFBDLOD.Equals(FAGMGGJEEDO.MFOLMFBDLOD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != OOABBEOAMIP.ECDGNHPHMDP.WeeklySimCombat)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
		num += CIBPCAIFDJF.CalculateSize(FFIJINGKFFF);
		num += OGCKINADLKO.CalculateSize(AFMNNBJBIEO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
