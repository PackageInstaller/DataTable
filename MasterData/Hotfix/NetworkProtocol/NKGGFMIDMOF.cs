using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NKGGFMIDMOF : IMessage<NKGGFMIDMOF>, IMessage, IEquatable<NKGGFMIDMOF>, IDeepCloneable<NKGGFMIDMOF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NKGGFMIDMOF> MMNJJHHIGGP = new MessageParser<NKGGFMIDMOF>(() => new NKGGFMIDMOF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNOFBLHLOIM = 1;

	private MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB ENGLNJNNAOJ;

	public const int HOKNFLKLABA = 2;

	private uint CDOOENILAEC;

	public const int ANACHCILDNM = 3;

	private static readonly MapField<uint, uint>.Codec KAGGEEMJOIJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> MNBMGEJHOKP = new MapField<uint, uint>();

	public const int JMJIEENIPAB = 4;

	private uint AHIEAJLLHHD;

	public const int MJFHCPOFAHL = 5;

	private uint JPODGAGLJBN;

	public const int PNIJODPOANO = 6;

	private uint OEOAFAFMBPD;

	public const int BNKKNAFEJLO = 7;

	private uint ICFBKCJAPOK;

	public const int PPCKKBGEFDM = 8;

	private uint MOMPLOLFABI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NKGGFMIDMOF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(31);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IPHIFCGCLKC
	{
		get
		{
			return CDOOENILAEC;
		}
		set
		{
			CDOOENILAEC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public MapField<uint, uint> PNBGKBJECFF => MNBMGEJHOKP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public uint DPEBJNOEHDP
	{
		get
		{
			return AHIEAJLLHHD;
		}
		set
		{
			AHIEAJLLHHD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public uint KGDOHBLCMCG
	{
		get
		{
			return JPODGAGLJBN;
		}
		set
		{
			JPODGAGLJBN = value;
		}
	}

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EAGMCKIKIIG
	{
		get
		{
			return OEOAFAFMBPD;
		}
		set
		{
			OEOAFAFMBPD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KJCIKGFCDEP
	{
		get
		{
			return ICFBKCJAPOK;
		}
		set
		{
			ICFBKCJAPOK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CEBIILFIKEG
	{
		get
		{
			return MOMPLOLFABI;
		}
		set
		{
			MOMPLOLFABI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (IPHIFCGCLKC != 0)
		{
			num ^= IPHIFCGCLKC.GetHashCode();
		}
		num ^= PNBGKBJECFF.GetHashCode();
		if (DPEBJNOEHDP != 0)
		{
			num ^= DPEBJNOEHDP.GetHashCode();
		}
		if (KGDOHBLCMCG != 0)
		{
			num ^= KGDOHBLCMCG.GetHashCode();
		}
		if (EAGMCKIKIIG != 0)
		{
			num ^= EAGMCKIKIIG.GetHashCode();
		}
		if (KJCIKGFCDEP != 0)
		{
			num ^= KJCIKGFCDEP.GetHashCode();
		}
		if (CEBIILFIKEG != 0)
		{
			num ^= CEBIILFIKEG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 11926u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKGGFMIDMOF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NKGGFMIDMOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (IPHIFCGCLKC != FAGMGGJEEDO.IPHIFCGCLKC)
		{
			return false;
		}
		if (!PNBGKBJECFF.Equals(FAGMGGJEEDO.PNBGKBJECFF))
		{
			return false;
		}
		if (DPEBJNOEHDP != FAGMGGJEEDO.DPEBJNOEHDP)
		{
			return false;
		}
		if (KGDOHBLCMCG != FAGMGGJEEDO.KGDOHBLCMCG)
		{
			return false;
		}
		if (EAGMCKIKIIG != FAGMGGJEEDO.EAGMCKIKIIG)
		{
			return false;
		}
		if (KJCIKGFCDEP != FAGMGGJEEDO.KJCIKGFCDEP)
		{
			return false;
		}
		if (CEBIILFIKEG != FAGMGGJEEDO.CEBIILFIKEG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKGGFMIDMOF Clone()
	{
		return new NKGGFMIDMOF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKGGFMIDMOF(NKGGFMIDMOF FAGMGGJEEDO)
		: this()
	{
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		CDOOENILAEC = FAGMGGJEEDO.CDOOENILAEC;
		MNBMGEJHOKP = FAGMGGJEEDO.MNBMGEJHOKP.Clone();
		AHIEAJLLHHD = FAGMGGJEEDO.AHIEAJLLHHD;
		JPODGAGLJBN = FAGMGGJEEDO.JPODGAGLJBN;
		OEOAFAFMBPD = FAGMGGJEEDO.OEOAFAFMBPD;
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK;
		MOMPLOLFABI = FAGMGGJEEDO.MOMPLOLFABI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NKGGFMIDMOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			if (FAGMGGJEEDO.IPHIFCGCLKC != 0)
			{
				IPHIFCGCLKC = FAGMGGJEEDO.IPHIFCGCLKC;
			}
			MNBMGEJHOKP.Add(FAGMGGJEEDO.MNBMGEJHOKP);
			if (FAGMGGJEEDO.DPEBJNOEHDP != 0)
			{
				DPEBJNOEHDP = FAGMGGJEEDO.DPEBJNOEHDP;
			}
			if (FAGMGGJEEDO.KGDOHBLCMCG != 0)
			{
				KGDOHBLCMCG = FAGMGGJEEDO.KGDOHBLCMCG;
			}
			if (FAGMGGJEEDO.EAGMCKIKIIG != 0)
			{
				EAGMCKIKIIG = FAGMGGJEEDO.EAGMCKIKIIG;
			}
			if (FAGMGGJEEDO.KJCIKGFCDEP != 0)
			{
				KJCIKGFCDEP = FAGMGGJEEDO.KJCIKGFCDEP;
			}
			if (FAGMGGJEEDO.CEBIILFIKEG != 0)
			{
				CEBIILFIKEG = FAGMGGJEEDO.CEBIILFIKEG;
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
				OFCHBADIANN = (MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				IPHIFCGCLKC = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MNBMGEJHOKP.AddEntriesFrom(ref NJLELAOLJLP, KAGGEEMJOIJ);
				break;
			case 32u:
				DPEBJNOEHDP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KGDOHBLCMCG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				EAGMCKIKIIG = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KJCIKGFCDEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CEBIILFIKEG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (IPHIFCGCLKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPHIFCGCLKC);
		}
		num += MNBMGEJHOKP.CalculateSize(KAGGEEMJOIJ);
		if (DPEBJNOEHDP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPEBJNOEHDP);
		}
		if (KGDOHBLCMCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGDOHBLCMCG);
		}
		if (EAGMCKIKIIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAGMCKIKIIG);
		}
		if (KJCIKGFCDEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCIKGFCDEP);
		}
		if (CEBIILFIKEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CEBIILFIKEG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKGGFMIDMOF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OFCHBADIANN != MHEIKBCAMLJ.FMMNGLBJBIB.ADBEDBBBBNB.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (IPHIFCGCLKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IPHIFCGCLKC);
		}
		MNBMGEJHOKP.WriteTo(ref PIDKCNDGKEF, KAGGEEMJOIJ);
		if (DPEBJNOEHDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DPEBJNOEHDP);
		}
		if (KGDOHBLCMCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KGDOHBLCMCG);
		}
		if (EAGMCKIKIIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(EAGMCKIKIIG);
		}
		if (KJCIKGFCDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KJCIKGFCDEP);
		}
		if (CEBIILFIKEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CEBIILFIKEG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
