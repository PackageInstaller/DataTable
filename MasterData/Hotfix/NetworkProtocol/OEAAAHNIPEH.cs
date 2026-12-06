using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OEAAAHNIPEH : IMessage<OEAAAHNIPEH>, IMessage, IEquatable<OEAAAHNIPEH>, IDeepCloneable<OEAAAHNIPEH>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class IHNAJNBDBGF
	{
		public enum PCIJGLKCEOF
		{
			[OriginalName("None")]
			None,
			[OriginalName("KillAllEnemies")]
			KillAllEnemies,
			[OriginalName("KillAllGuns")]
			KillAllGuns,
			[OriginalName("BattleWin")]
			BattleWin,
			[OriginalName("BattleFailed")]
			BattleFailed,
			[OriginalName("BattleOver")]
			BattleOver,
			[OriginalName("DecideEnemyNext")]
			DecideEnemyNext,
			[OriginalName("EnemySkipRound")]
			EnemySkipRound,
			[OriginalName("HandOfGodKill")]
			HandOfGodKill,
			[OriginalName("CastGMSkill")]
			CastGmskill,
			[OriginalName("ChangeDefaultAutoCombat")]
			ChangeDefaultAutoCombat,
			[OriginalName("CastGMBuff")]
			CastGmbuff,
			[OriginalName("MaxTurnBackTimes")]
			MaxTurnBackTimes
		}
	}

	private static readonly MessageParser<OEAAAHNIPEH> MMNJJHHIGGP = new MessageParser<OEAAAHNIPEH>(() => new OEAAAHNIPEH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IKHCKNJPHDK = 1;

	private IHNAJNBDBGF.PCIJGLKCEOF NCPALMOAMPH;

	public const int NBEPAKHAHCM = 2;

	private int INGIBECGLEP;

	public const int FMCJDAENCCH = 3;

	private bool JIAJJJEHJKN;

	public const int LBAECNLBOEN = 4;

	private int HMOKNLPCJGL;

	public const int PDNDINPHANO = 5;

	private long FJEPMLNDFCB;

	public const int LFCOMINDMKL = 6;

	private static readonly FieldCodec<long> LGJOCNACEJH = FieldCodec.ForInt64(50u);

	private readonly RepeatedField<long> GFDGNJIPODF = new RepeatedField<long>();

	public const int JPOCKFPANLK = 7;

	private bool EHGOOGHBEMJ;

	public const int PEFFHIJHOHP = 8;

	private long IOGFEBNBKMN;

	public const int JEOBHOICNHC = 9;

	private long NOAOCEPNGFK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OEAAAHNIPEH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleCommandReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IHNAJNBDBGF.PCIJGLKCEOF BKOGNDEFGNN
	{
		get
		{
			return NCPALMOAMPH;
		}
		set
		{
			NCPALMOAMPH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int MGHGJLFAIEJ
	{
		get
		{
			return INGIBECGLEP;
		}
		set
		{
			INGIBECGLEP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FBAAOHLFFIE
	{
		get
		{
			return JIAJJJEHJKN;
		}
		set
		{
			JIAJJJEHJKN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HHPEAJHKCFD
	{
		get
		{
			return HMOKNLPCJGL;
		}
		set
		{
			HMOKNLPCJGL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FBHICDBCFCJ
	{
		get
		{
			return FJEPMLNDFCB;
		}
		set
		{
			FJEPMLNDFCB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> EEIDHBDCAFF => GFDGNJIPODF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IOIFCLKFJFL
	{
		get
		{
			return EHGOOGHBEMJ;
		}
		set
		{
			EHGOOGHBEMJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PINLPHEFIGK
	{
		get
		{
			return IOGFEBNBKMN;
		}
		set
		{
			IOGFEBNBKMN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long MOMFOPBNADI
	{
		get
		{
			return NOAOCEPNGFK;
		}
		set
		{
			NOAOCEPNGFK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OEAAAHNIPEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BKOGNDEFGNN != IHNAJNBDBGF.PCIJGLKCEOF.None)
			{
				BKOGNDEFGNN = FAGMGGJEEDO.BKOGNDEFGNN;
			}
			if (FAGMGGJEEDO.MGHGJLFAIEJ != 0)
			{
				MGHGJLFAIEJ = FAGMGGJEEDO.MGHGJLFAIEJ;
			}
			if (FAGMGGJEEDO.FBAAOHLFFIE)
			{
				FBAAOHLFFIE = FAGMGGJEEDO.FBAAOHLFFIE;
			}
			if (FAGMGGJEEDO.HHPEAJHKCFD != 0)
			{
				HHPEAJHKCFD = FAGMGGJEEDO.HHPEAJHKCFD;
			}
			if (FAGMGGJEEDO.FBHICDBCFCJ != 0L)
			{
				FBHICDBCFCJ = FAGMGGJEEDO.FBHICDBCFCJ;
			}
			GFDGNJIPODF.Add(FAGMGGJEEDO.GFDGNJIPODF);
			if (FAGMGGJEEDO.IOIFCLKFJFL)
			{
				IOIFCLKFJFL = FAGMGGJEEDO.IOIFCLKFJFL;
			}
			if (FAGMGGJEEDO.PINLPHEFIGK != 0L)
			{
				PINLPHEFIGK = FAGMGGJEEDO.PINLPHEFIGK;
			}
			if (FAGMGGJEEDO.MOMFOPBNADI != 0L)
			{
				MOMFOPBNADI = FAGMGGJEEDO.MOMFOPBNADI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEAAAHNIPEH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BKOGNDEFGNN != IHNAJNBDBGF.PCIJGLKCEOF.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)BKOGNDEFGNN);
		}
		if (MGHGJLFAIEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(MGHGJLFAIEJ);
		}
		if (FBAAOHLFFIE)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(FBAAOHLFFIE);
		}
		if (HHPEAJHKCFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(HHPEAJHKCFD);
		}
		if (FBHICDBCFCJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(FBHICDBCFCJ);
		}
		GFDGNJIPODF.WriteTo(ref PIDKCNDGKEF, LGJOCNACEJH);
		if (IOIFCLKFJFL)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(IOIFCLKFJFL);
		}
		if (PINLPHEFIGK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(PINLPHEFIGK);
		}
		if (MOMFOPBNADI != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt64(MOMFOPBNADI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OEAAAHNIPEH Clone()
	{
		return new OEAAAHNIPEH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				BKOGNDEFGNN = (IHNAJNBDBGF.PCIJGLKCEOF)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				MGHGJLFAIEJ = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				FBAAOHLFFIE = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				HHPEAJHKCFD = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				FBHICDBCFCJ = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
			case 50u:
				GFDGNJIPODF.AddEntriesFrom(ref NJLELAOLJLP, LGJOCNACEJH);
				break;
			case 56u:
				IOIFCLKFJFL = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				PINLPHEFIGK = NJLELAOLJLP.ReadInt64();
				break;
			case 72u:
				MOMFOPBNADI = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OEAAAHNIPEH(OEAAAHNIPEH FAGMGGJEEDO)
		: this()
	{
		NCPALMOAMPH = FAGMGGJEEDO.NCPALMOAMPH;
		INGIBECGLEP = FAGMGGJEEDO.INGIBECGLEP;
		JIAJJJEHJKN = FAGMGGJEEDO.JIAJJJEHJKN;
		HMOKNLPCJGL = FAGMGGJEEDO.HMOKNLPCJGL;
		FJEPMLNDFCB = FAGMGGJEEDO.FJEPMLNDFCB;
		GFDGNJIPODF = FAGMGGJEEDO.GFDGNJIPODF.Clone();
		EHGOOGHBEMJ = FAGMGGJEEDO.EHGOOGHBEMJ;
		IOGFEBNBKMN = FAGMGGJEEDO.IOGFEBNBKMN;
		NOAOCEPNGFK = FAGMGGJEEDO.NOAOCEPNGFK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OEAAAHNIPEH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BKOGNDEFGNN != IHNAJNBDBGF.PCIJGLKCEOF.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BKOGNDEFGNN);
		}
		if (MGHGJLFAIEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MGHGJLFAIEJ);
		}
		if (FBAAOHLFFIE)
		{
			num += 2;
		}
		if (HHPEAJHKCFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HHPEAJHKCFD);
		}
		if (FBHICDBCFCJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FBHICDBCFCJ);
		}
		num += GFDGNJIPODF.CalculateSize(LGJOCNACEJH);
		if (IOIFCLKFJFL)
		{
			num += 2;
		}
		if (PINLPHEFIGK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PINLPHEFIGK);
		}
		if (MOMFOPBNADI != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MOMFOPBNADI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BKOGNDEFGNN != IHNAJNBDBGF.PCIJGLKCEOF.None)
		{
			num ^= BKOGNDEFGNN.GetHashCode();
		}
		if (MGHGJLFAIEJ != 0)
		{
			num ^= MGHGJLFAIEJ.GetHashCode();
		}
		if (FBAAOHLFFIE)
		{
			num ^= FBAAOHLFFIE.GetHashCode();
		}
		if (HHPEAJHKCFD != 0)
		{
			num ^= HHPEAJHKCFD.GetHashCode();
		}
		if (FBHICDBCFCJ != 0L)
		{
			num ^= FBHICDBCFCJ.GetHashCode();
		}
		num ^= GFDGNJIPODF.GetHashCode();
		if (IOIFCLKFJFL)
		{
			num ^= IOIFCLKFJFL.GetHashCode();
		}
		if (PINLPHEFIGK != 0L)
		{
			num ^= PINLPHEFIGK.GetHashCode();
		}
		if (MOMFOPBNADI != 0L)
		{
			num ^= MOMFOPBNADI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OEAAAHNIPEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BKOGNDEFGNN != FAGMGGJEEDO.BKOGNDEFGNN)
		{
			return false;
		}
		if (MGHGJLFAIEJ != FAGMGGJEEDO.MGHGJLFAIEJ)
		{
			return false;
		}
		if (FBAAOHLFFIE != FAGMGGJEEDO.FBAAOHLFFIE)
		{
			return false;
		}
		if (HHPEAJHKCFD != FAGMGGJEEDO.HHPEAJHKCFD)
		{
			return false;
		}
		if (FBHICDBCFCJ != FAGMGGJEEDO.FBHICDBCFCJ)
		{
			return false;
		}
		if (!GFDGNJIPODF.Equals(FAGMGGJEEDO.GFDGNJIPODF))
		{
			return false;
		}
		if (IOIFCLKFJFL != FAGMGGJEEDO.IOIFCLKFJFL)
		{
			return false;
		}
		if (PINLPHEFIGK != FAGMGGJEEDO.PINLPHEFIGK)
		{
			return false;
		}
		if (MOMFOPBNADI != FAGMGGJEEDO.MOMFOPBNADI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
