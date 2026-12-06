using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CLJGDBPFNEI : IMessage<CLJGDBPFNEI>, IMessage, IEquatable<CLJGDBPFNEI>, IDeepCloneable<CLJGDBPFNEI>, IBufferMessage
{
	public enum EMJMFJGMGCI
	{
		None = 0,
		SkillRole = 3,
		SkillGrid = 4
	}

	public enum OAPAIOAJPCP
	{
		None = 0,
		SecondSkillRole = 10,
		SecondSkillGrid = 11
	}

	private static readonly MessageParser<CLJGDBPFNEI> MMNJJHHIGGP = new MessageParser<CLJGDBPFNEI>(() => new CLJGDBPFNEI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBAJKBNLJGH = 1;

	private long GOAJGHEMLFI;

	public const int AFHDEMDBMND = 2;

	private long KJJLDKJIFII;

	public const int BNBCKIHEJNC = 3;

	public const int MBEHDIBFJGI = 4;

	public const int ENBHCEFKHIJ = 5;

	private uint CGBPLFJOCHN;

	public const int CIBDNDPHGAD = 6;

	private uint BPIOBIEJNBB;

	public const int APKKIKBIFEF = 7;

	private int ECJCPMEMMOI;

	public const int JJGPPMMHFDK = 8;

	private long NHNGPKPODFG;

	public const int AGDKGBLMDHB = 9;

	private long BLIIJINFPIH;

	public const int CGJMBEIDDCJ = 10;

	public const int LEEGGHOLDOO = 11;

	public const int JEAGILMJLPL = 12;

	private uint GFODLNHOIFA;

	public const int KCKONBBNMJN = 13;

	private int OPMHAAHKKDB;

	public const int HEMACAJANLM = 14;

	private static readonly FieldCodec<CLJGDBPFNEI> OCHNEKBHAKH = FieldCodec.ForMessage(114u, IDHIIDONIOL);

	private readonly RepeatedField<CLJGDBPFNEI> EMLLGFBPMIN = new RepeatedField<CLJGDBPFNEI>();

	private object ADCPJPLDBEE;

	private EMJMFJGMGCI FMJKOJJGBMA;

	private object KCNOMJMDDOA;

	private OAPAIOAJPCP JIGBKEEGEND;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CLJGDBPFNEI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleCommandReflection.Descriptor.MessageTypes.get_Item(9);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GGCNAAFDMME
	{
		get
		{
			return GOAJGHEMLFI;
		}
		set
		{
			GOAJGHEMLFI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GPAOPDMHHFH
	{
		get
		{
			return KJJLDKJIFII;
		}
		set
		{
			KJJLDKJIFII = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long ADDAGNDIKEF
	{
		get
		{
			if (FMJKOJJGBMA != EMJMFJGMGCI.SkillRole)
			{
				return 0L;
			}
			return (long)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = EMJMFJGMGCI.SkillRole;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JFEAEJJGCGJ
	{
		get
		{
			if (FMJKOJJGBMA != EMJMFJGMGCI.SkillGrid)
			{
				return 0u;
			}
			return (uint)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = EMJMFJGMGCI.SkillGrid;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MJIAKNONJHC
	{
		get
		{
			return CGBPLFJOCHN;
		}
		set
		{
			CGBPLFJOCHN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MCLOGDOBJIH
	{
		get
		{
			return BPIOBIEJNBB;
		}
		set
		{
			BPIOBIEJNBB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FAFBKFPMIHC
	{
		get
		{
			return ECJCPMEMMOI;
		}
		set
		{
			ECJCPMEMMOI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EKOGLCCPAPK
	{
		get
		{
			return NHNGPKPODFG;
		}
		set
		{
			NHNGPKPODFG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GGLNLKKJNPH
	{
		get
		{
			return BLIIJINFPIH;
		}
		set
		{
			BLIIJINFPIH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LAKJEPKGBKP
	{
		get
		{
			if (JIGBKEEGEND != OAPAIOAJPCP.SecondSkillRole)
			{
				return 0L;
			}
			return (long)KCNOMJMDDOA;
		}
		set
		{
			KCNOMJMDDOA = value;
			JIGBKEEGEND = OAPAIOAJPCP.SecondSkillRole;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AHJOKPKFLGN
	{
		get
		{
			if (JIGBKEEGEND != OAPAIOAJPCP.SecondSkillGrid)
			{
				return 0u;
			}
			return (uint)KCNOMJMDDOA;
		}
		set
		{
			KCNOMJMDDOA = value;
			JIGBKEEGEND = OAPAIOAJPCP.SecondSkillGrid;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FENKHJDMABL
	{
		get
		{
			return GFODLNHOIFA;
		}
		set
		{
			GFODLNHOIFA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DMNFLGOJGPC
	{
		get
		{
			return OPMHAAHKKDB;
		}
		set
		{
			OPMHAAHKKDB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CLJGDBPFNEI> ODGKPCPGPFH => EMLLGFBPMIN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMJMFJGMGCI OCBKOKIHDOB => FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OAPAIOAJPCP LCKJAOCKJCI => JIGBKEEGEND;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CLJGDBPFNEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GGCNAAFDMME != 0L)
			{
				GGCNAAFDMME = FAGMGGJEEDO.GGCNAAFDMME;
			}
			if (FAGMGGJEEDO.GPAOPDMHHFH != 0L)
			{
				GPAOPDMHHFH = FAGMGGJEEDO.GPAOPDMHHFH;
			}
			if (FAGMGGJEEDO.MJIAKNONJHC != 0)
			{
				MJIAKNONJHC = FAGMGGJEEDO.MJIAKNONJHC;
			}
			if (FAGMGGJEEDO.MCLOGDOBJIH != 0)
			{
				MCLOGDOBJIH = FAGMGGJEEDO.MCLOGDOBJIH;
			}
			if (FAGMGGJEEDO.FAFBKFPMIHC != 0)
			{
				FAFBKFPMIHC = FAGMGGJEEDO.FAFBKFPMIHC;
			}
			if (FAGMGGJEEDO.EKOGLCCPAPK != 0L)
			{
				EKOGLCCPAPK = FAGMGGJEEDO.EKOGLCCPAPK;
			}
			if (FAGMGGJEEDO.GGLNLKKJNPH != 0L)
			{
				GGLNLKKJNPH = FAGMGGJEEDO.GGLNLKKJNPH;
			}
			if (FAGMGGJEEDO.FENKHJDMABL != 0)
			{
				FENKHJDMABL = FAGMGGJEEDO.FENKHJDMABL;
			}
			if (FAGMGGJEEDO.DMNFLGOJGPC != 0)
			{
				DMNFLGOJGPC = FAGMGGJEEDO.DMNFLGOJGPC;
			}
			EMLLGFBPMIN.Add(FAGMGGJEEDO.EMLLGFBPMIN);
			switch (FAGMGGJEEDO.OCBKOKIHDOB)
			{
			case EMJMFJGMGCI.SkillRole:
				ADDAGNDIKEF = FAGMGGJEEDO.ADDAGNDIKEF;
				break;
			case EMJMFJGMGCI.SkillGrid:
				JFEAEJJGCGJ = FAGMGGJEEDO.JFEAEJJGCGJ;
				break;
			}
			switch (FAGMGGJEEDO.LCKJAOCKJCI)
			{
			case OAPAIOAJPCP.SecondSkillRole:
				LAKJEPKGBKP = FAGMGGJEEDO.LAKJEPKGBKP;
				break;
			case OAPAIOAJPCP.SecondSkillGrid:
				AHJOKPKFLGN = FAGMGGJEEDO.AHJOKPKFLGN;
				break;
			}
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
				GGCNAAFDMME = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				GPAOPDMHHFH = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				ADDAGNDIKEF = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				JFEAEJJGCGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MJIAKNONJHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MCLOGDOBJIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FAFBKFPMIHC = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				EKOGLCCPAPK = NJLELAOLJLP.ReadInt64();
				break;
			case 72u:
				GGLNLKKJNPH = NJLELAOLJLP.ReadInt64();
				break;
			case 80u:
				LAKJEPKGBKP = NJLELAOLJLP.ReadInt64();
				break;
			case 88u:
				AHJOKPKFLGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				FENKHJDMABL = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				DMNFLGOJGPC = NJLELAOLJLP.ReadInt32();
				break;
			case 114u:
				EMLLGFBPMIN.AddEntriesFrom(ref NJLELAOLJLP, OCHNEKBHAKH);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLJGDBPFNEI(CLJGDBPFNEI FAGMGGJEEDO)
		: this()
	{
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		KJJLDKJIFII = FAGMGGJEEDO.KJJLDKJIFII;
		CGBPLFJOCHN = FAGMGGJEEDO.CGBPLFJOCHN;
		BPIOBIEJNBB = FAGMGGJEEDO.BPIOBIEJNBB;
		ECJCPMEMMOI = FAGMGGJEEDO.ECJCPMEMMOI;
		NHNGPKPODFG = FAGMGGJEEDO.NHNGPKPODFG;
		BLIIJINFPIH = FAGMGGJEEDO.BLIIJINFPIH;
		GFODLNHOIFA = FAGMGGJEEDO.GFODLNHOIFA;
		OPMHAAHKKDB = FAGMGGJEEDO.OPMHAAHKKDB;
		EMLLGFBPMIN = FAGMGGJEEDO.EMLLGFBPMIN.Clone();
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case EMJMFJGMGCI.SkillRole:
			ADDAGNDIKEF = FAGMGGJEEDO.ADDAGNDIKEF;
			break;
		case EMJMFJGMGCI.SkillGrid:
			JFEAEJJGCGJ = FAGMGGJEEDO.JFEAEJJGCGJ;
			break;
		}
		switch (FAGMGGJEEDO.LCKJAOCKJCI)
		{
		case OAPAIOAJPCP.SecondSkillRole:
			LAKJEPKGBKP = FAGMGGJEEDO.LAKJEPKGBKP;
			break;
		case OAPAIOAJPCP.SecondSkillGrid:
			AHJOKPKFLGN = FAGMGGJEEDO.AHJOKPKFLGN;
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CLJGDBPFNEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GGCNAAFDMME != FAGMGGJEEDO.GGCNAAFDMME)
		{
			return false;
		}
		if (GPAOPDMHHFH != FAGMGGJEEDO.GPAOPDMHHFH)
		{
			return false;
		}
		if (ADDAGNDIKEF != FAGMGGJEEDO.ADDAGNDIKEF)
		{
			return false;
		}
		if (JFEAEJJGCGJ != FAGMGGJEEDO.JFEAEJJGCGJ)
		{
			return false;
		}
		if (MJIAKNONJHC != FAGMGGJEEDO.MJIAKNONJHC)
		{
			return false;
		}
		if (MCLOGDOBJIH != FAGMGGJEEDO.MCLOGDOBJIH)
		{
			return false;
		}
		if (FAFBKFPMIHC != FAGMGGJEEDO.FAFBKFPMIHC)
		{
			return false;
		}
		if (EKOGLCCPAPK != FAGMGGJEEDO.EKOGLCCPAPK)
		{
			return false;
		}
		if (GGLNLKKJNPH != FAGMGGJEEDO.GGLNLKKJNPH)
		{
			return false;
		}
		if (LAKJEPKGBKP != FAGMGGJEEDO.LAKJEPKGBKP)
		{
			return false;
		}
		if (AHJOKPKFLGN != FAGMGGJEEDO.AHJOKPKFLGN)
		{
			return false;
		}
		if (FENKHJDMABL != FAGMGGJEEDO.FENKHJDMABL)
		{
			return false;
		}
		if (DMNFLGOJGPC != FAGMGGJEEDO.DMNFLGOJGPC)
		{
			return false;
		}
		if (!EMLLGFBPMIN.Equals(FAGMGGJEEDO.EMLLGFBPMIN))
		{
			return false;
		}
		if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
		{
			return false;
		}
		if (LCKJAOCKJCI != FAGMGGJEEDO.LCKJAOCKJCI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void KGOJKKFAHAJ()
	{
		JIGBKEEGEND = OAPAIOAJPCP.None;
		KCNOMJMDDOA = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = EMJMFJGMGCI.None;
		ADCPJPLDBEE = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GGCNAAFDMME != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GGCNAAFDMME);
		}
		if (GPAOPDMHHFH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(GPAOPDMHHFH);
		}
		if (FMJKOJJGBMA == EMJMFJGMGCI.SkillRole)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(ADDAGNDIKEF);
		}
		if (FMJKOJJGBMA == EMJMFJGMGCI.SkillGrid)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JFEAEJJGCGJ);
		}
		if (MJIAKNONJHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MJIAKNONJHC);
		}
		if (MCLOGDOBJIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MCLOGDOBJIH);
		}
		if (FAFBKFPMIHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(FAFBKFPMIHC);
		}
		if (EKOGLCCPAPK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(EKOGLCCPAPK);
		}
		if (GGLNLKKJNPH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt64(GGLNLKKJNPH);
		}
		if (JIGBKEEGEND == OAPAIOAJPCP.SecondSkillRole)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt64(LAKJEPKGBKP);
		}
		if (JIGBKEEGEND == OAPAIOAJPCP.SecondSkillGrid)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(AHJOKPKFLGN);
		}
		if (FENKHJDMABL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(FENKHJDMABL);
		}
		if (DMNFLGOJGPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt32(DMNFLGOJGPC);
		}
		EMLLGFBPMIN.WriteTo(ref PIDKCNDGKEF, OCHNEKBHAKH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GGCNAAFDMME != 0L)
		{
			num ^= GGCNAAFDMME.GetHashCode();
		}
		if (GPAOPDMHHFH != 0L)
		{
			num ^= GPAOPDMHHFH.GetHashCode();
		}
		if (FMJKOJJGBMA == EMJMFJGMGCI.SkillRole)
		{
			num ^= ADDAGNDIKEF.GetHashCode();
		}
		if (FMJKOJJGBMA == EMJMFJGMGCI.SkillGrid)
		{
			num ^= JFEAEJJGCGJ.GetHashCode();
		}
		if (MJIAKNONJHC != 0)
		{
			num ^= MJIAKNONJHC.GetHashCode();
		}
		if (MCLOGDOBJIH != 0)
		{
			num ^= MCLOGDOBJIH.GetHashCode();
		}
		if (FAFBKFPMIHC != 0)
		{
			num ^= FAFBKFPMIHC.GetHashCode();
		}
		if (EKOGLCCPAPK != 0L)
		{
			num ^= EKOGLCCPAPK.GetHashCode();
		}
		if (GGLNLKKJNPH != 0L)
		{
			num ^= GGLNLKKJNPH.GetHashCode();
		}
		if (JIGBKEEGEND == OAPAIOAJPCP.SecondSkillRole)
		{
			num ^= LAKJEPKGBKP.GetHashCode();
		}
		if (JIGBKEEGEND == OAPAIOAJPCP.SecondSkillGrid)
		{
			num ^= AHJOKPKFLGN.GetHashCode();
		}
		if (FENKHJDMABL != 0)
		{
			num ^= FENKHJDMABL.GetHashCode();
		}
		if (DMNFLGOJGPC != 0)
		{
			num ^= DMNFLGOJGPC.GetHashCode();
		}
		num ^= EMLLGFBPMIN.GetHashCode();
		num ^= (int)FMJKOJJGBMA;
		num ^= (int)JIGBKEEGEND;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLJGDBPFNEI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GGCNAAFDMME != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGCNAAFDMME);
		}
		if (GPAOPDMHHFH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPAOPDMHHFH);
		}
		if (FMJKOJJGBMA == EMJMFJGMGCI.SkillRole)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ADDAGNDIKEF);
		}
		if (FMJKOJJGBMA == EMJMFJGMGCI.SkillGrid)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFEAEJJGCGJ);
		}
		if (MJIAKNONJHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJIAKNONJHC);
		}
		if (MCLOGDOBJIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCLOGDOBJIH);
		}
		if (FAFBKFPMIHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FAFBKFPMIHC);
		}
		if (EKOGLCCPAPK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EKOGLCCPAPK);
		}
		if (GGLNLKKJNPH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGLNLKKJNPH);
		}
		if (JIGBKEEGEND == OAPAIOAJPCP.SecondSkillRole)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LAKJEPKGBKP);
		}
		if (JIGBKEEGEND == OAPAIOAJPCP.SecondSkillGrid)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHJOKPKFLGN);
		}
		if (FENKHJDMABL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FENKHJDMABL);
		}
		if (DMNFLGOJGPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DMNFLGOJGPC);
		}
		num += EMLLGFBPMIN.CalculateSize(OCHNEKBHAKH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLJGDBPFNEI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLJGDBPFNEI Clone()
	{
		return new CLJGDBPFNEI(this);
	}
}
