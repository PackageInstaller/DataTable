using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DBHMABLLBBC : FNJFJGIKAEC, IMessage<DBHMABLLBBC>, IMessage, IEquatable<DBHMABLLBBC>, IDeepCloneable<DBHMABLLBBC>
{
	private static readonly MessageParser<DBHMABLLBBC> MMNJJHHIGGP = new MessageParser<DBHMABLLBBC>(() => new DBHMABLLBBC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DBDPHKJPMHB = 2;

	private uint LPJNGLJLDIE;

	public const int AGJOEDILFHA = 3;

	private static readonly MapField<uint, uint>.Codec EKOMDKDNJCH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> LPDJBHKBPLH = new MapField<uint, uint>();

	public const int PLCBMMGDPBP = 4;

	private string DOGODAOOJOC = "";

	public const int HPGFIDENLKO = 5;

	private string DOEEEAOIFHC = "";

	public const int BIHCDNOLDPC = 6;

	private static readonly MapField<uint, uint>.Codec PKDLDIDABCL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> ANDEOEMNMBA = new MapField<uint, uint>();

	public const int INMHIEGOHKF = 7;

	private uint BNMEOMNFHGH;

	public const int MIBGLAGDOKI = 8;

	private string BHJHGLPPOMC = "";

	public const int IKMAALEJAJO = 9;

	private static readonly FieldCodec<uint> LAEGAEBALGE = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> FHNHHMKHFDL = new RepeatedField<uint>();

	public const int GPAHCEKJFDJ = 10;

	private static readonly FieldCodec<uint> DCGMHFEFHLL = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> KNKIHEFAGNA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DBHMABLLBBC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BingoConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMOAFPMANHO
	{
		get
		{
			return LPJNGLJLDIE;
		}
		set
		{
			LPJNGLJLDIE = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> OBGIPLBHKIM => LPDJBHKBPLH;

	[DebuggerNonUserCode]
	public string BLAFCPJENAE
	{
		get
		{
			return DOGODAOOJOC;
		}
		set
		{
			DOGODAOOJOC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string POHNJCDDOEN
	{
		get
		{
			return DOEEEAOIFHC;
		}
		set
		{
			DOEEEAOIFHC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> LFEACHJADJL => ANDEOEMNMBA;

	[DebuggerNonUserCode]
	public uint CKIPCENFILC
	{
		get
		{
			return BNMEOMNFHGH;
		}
		set
		{
			BNMEOMNFHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public string FDPAFMFPAEM
	{
		get
		{
			return BHJHGLPPOMC;
		}
		set
		{
			BHJHGLPPOMC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NCJEBBJBGDG => FHNHHMKHFDL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> PCILPNCKCPP => KNKIHEFAGNA;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EBCLLKAIPDO => DMOAFPMANHO;

	public MapField<uint, uint> KDDAAFBDHFG => OBGIPLBHKIM;

	public string JDKJMGOMHHF => BLAFCPJENAE;

	public string KDJKBBCNPIP => POHNJCDDOEN;

	public MapField<uint, uint> LMPAKPKBLID => LFEACHJADJL;

	public uint FMEEGKOODEM => CKIPCENFILC;

	public string OAEKMCLGODI => FDPAFMFPAEM;

	public RepeatedField<uint> BGDKPFLMGCN => NCJEBBJBGDG;

	public RepeatedField<uint> LDEGPPKONFJ => PCILPNCKCPP;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DMOAFPMANHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMOAFPMANHO);
		}
		num += LPDJBHKBPLH.CalculateSize(EKOMDKDNJCH);
		if (BLAFCPJENAE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BLAFCPJENAE);
		}
		if (POHNJCDDOEN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(POHNJCDDOEN);
		}
		num += ANDEOEMNMBA.CalculateSize(PKDLDIDABCL);
		if (CKIPCENFILC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKIPCENFILC);
		}
		if (FDPAFMFPAEM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FDPAFMFPAEM);
		}
		num += FHNHHMKHFDL.CalculateSize(LAEGAEBALGE);
		return num + KNKIHEFAGNA.CalculateSize(DCGMHFEFHLL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DBHMABLLBBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DMOAFPMANHO != 0)
			{
				DMOAFPMANHO = FAGMGGJEEDO.DMOAFPMANHO;
			}
			LPDJBHKBPLH.Add(FAGMGGJEEDO.LPDJBHKBPLH);
			if (FAGMGGJEEDO.BLAFCPJENAE.Length != 0)
			{
				BLAFCPJENAE = FAGMGGJEEDO.BLAFCPJENAE;
			}
			if (FAGMGGJEEDO.POHNJCDDOEN.Length != 0)
			{
				POHNJCDDOEN = FAGMGGJEEDO.POHNJCDDOEN;
			}
			ANDEOEMNMBA.Add(FAGMGGJEEDO.ANDEOEMNMBA);
			if (FAGMGGJEEDO.CKIPCENFILC != 0)
			{
				CKIPCENFILC = FAGMGGJEEDO.CKIPCENFILC;
			}
			if (FAGMGGJEEDO.FDPAFMFPAEM.Length != 0)
			{
				FDPAFMFPAEM = FAGMGGJEEDO.FDPAFMFPAEM;
			}
			FHNHHMKHFDL.Add(FAGMGGJEEDO.FHNHHMKHFDL);
			KNKIHEFAGNA.Add(FAGMGGJEEDO.KNKIHEFAGNA);
		}
	}

	[DebuggerNonUserCode]
	public DBHMABLLBBC()
	{
	}

	[DebuggerNonUserCode]
	public DBHMABLLBBC Clone()
	{
		return new DBHMABLLBBC(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DMOAFPMANHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DMOAFPMANHO);
		}
		LPDJBHKBPLH.WriteTo(PIDKCNDGKEF, EKOMDKDNJCH);
		if (BLAFCPJENAE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BLAFCPJENAE);
		}
		if (POHNJCDDOEN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(POHNJCDDOEN);
		}
		ANDEOEMNMBA.WriteTo(PIDKCNDGKEF, PKDLDIDABCL);
		if (CKIPCENFILC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CKIPCENFILC);
		}
		if (FDPAFMFPAEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(FDPAFMFPAEM);
		}
		FHNHHMKHFDL.WriteTo(PIDKCNDGKEF, LAEGAEBALGE);
		KNKIHEFAGNA.WriteTo(PIDKCNDGKEF, DCGMHFEFHLL);
	}

	[DebuggerNonUserCode]
	public bool Equals(DBHMABLLBBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (DMOAFPMANHO != FAGMGGJEEDO.DMOAFPMANHO)
		{
			return false;
		}
		if (!OBGIPLBHKIM.Equals(FAGMGGJEEDO.OBGIPLBHKIM))
		{
			return false;
		}
		if (BLAFCPJENAE != FAGMGGJEEDO.BLAFCPJENAE)
		{
			return false;
		}
		if (POHNJCDDOEN != FAGMGGJEEDO.POHNJCDDOEN)
		{
			return false;
		}
		if (!LFEACHJADJL.Equals(FAGMGGJEEDO.LFEACHJADJL))
		{
			return false;
		}
		if (CKIPCENFILC != FAGMGGJEEDO.CKIPCENFILC)
		{
			return false;
		}
		if (FDPAFMFPAEM != FAGMGGJEEDO.FDPAFMFPAEM)
		{
			return false;
		}
		if (!FHNHHMKHFDL.Equals(FAGMGGJEEDO.FHNHHMKHFDL))
		{
			return false;
		}
		if (!KNKIHEFAGNA.Equals(FAGMGGJEEDO.KNKIHEFAGNA))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DMOAFPMANHO != 0)
		{
			num ^= DMOAFPMANHO.GetHashCode();
		}
		num ^= OBGIPLBHKIM.GetHashCode();
		if (BLAFCPJENAE.Length != 0)
		{
			num ^= BLAFCPJENAE.GetHashCode();
		}
		if (POHNJCDDOEN.Length != 0)
		{
			num ^= POHNJCDDOEN.GetHashCode();
		}
		num ^= LFEACHJADJL.GetHashCode();
		if (CKIPCENFILC != 0)
		{
			num ^= CKIPCENFILC.GetHashCode();
		}
		if (FDPAFMFPAEM.Length != 0)
		{
			num ^= FDPAFMFPAEM.GetHashCode();
		}
		num ^= FHNHHMKHFDL.GetHashCode();
		return num ^ KNKIHEFAGNA.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DBHMABLLBBC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DMOAFPMANHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				LPDJBHKBPLH.AddEntriesFrom(NJLELAOLJLP, EKOMDKDNJCH);
				break;
			case 34u:
				BLAFCPJENAE = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				POHNJCDDOEN = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				ANDEOEMNMBA.AddEntriesFrom(NJLELAOLJLP, PKDLDIDABCL);
				break;
			case 56u:
				CKIPCENFILC = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				FDPAFMFPAEM = NJLELAOLJLP.ReadString();
				break;
			case 72u:
			case 74u:
				FHNHHMKHFDL.AddEntriesFrom(NJLELAOLJLP, LAEGAEBALGE);
				break;
			case 80u:
			case 82u:
				KNKIHEFAGNA.AddEntriesFrom(NJLELAOLJLP, DCGMHFEFHLL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DBHMABLLBBC(DBHMABLLBBC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LPJNGLJLDIE = FAGMGGJEEDO.LPJNGLJLDIE;
		LPDJBHKBPLH = FAGMGGJEEDO.LPDJBHKBPLH.Clone();
		DOGODAOOJOC = FAGMGGJEEDO.DOGODAOOJOC;
		DOEEEAOIFHC = FAGMGGJEEDO.DOEEEAOIFHC;
		ANDEOEMNMBA = FAGMGGJEEDO.ANDEOEMNMBA.Clone();
		BNMEOMNFHGH = FAGMGGJEEDO.BNMEOMNFHGH;
		BHJHGLPPOMC = FAGMGGJEEDO.BHJHGLPPOMC;
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL.Clone();
		KNKIHEFAGNA = FAGMGGJEEDO.KNKIHEFAGNA.Clone();
	}
}
