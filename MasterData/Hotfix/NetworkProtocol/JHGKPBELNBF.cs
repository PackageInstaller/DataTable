using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class JHGKPBELNBF : IMessage<JHGKPBELNBF>, IMessage, IEquatable<JHGKPBELNBF>, IDeepCloneable<JHGKPBELNBF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JHGKPBELNBF> MMNJJHHIGGP = new MessageParser<JHGKPBELNBF>(() => new JHGKPBELNBF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int PNOFBLHLOIM = 3;

	private DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB ENGLNJNNAOJ;

	public const int OICEIGKKBMG = 4;

	private static readonly MapField<uint, bool>.Codec LPCNBOGGMGO = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 34u);

	private readonly MapField<uint, bool> BJLINMDIDNF = new MapField<uint, bool>();

	public const int GNCCBHEOBBO = 5;

	private static readonly MapField<uint, uint>.Codec PLANLBGCMOG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> KDGJFMJGOEK = new MapField<uint, uint>();

	public const int KAPFLDAODCJ = 6;

	private bool CFPGMINJHLJ;

	public const int JEHGIDNNBBJ = 7;

	private uint ALHHPHACBFB;

	public const int FMBMGCKALLD = 8;

	private static readonly MapField<uint, KFDPKLOJMOH>.Codec LEBOCLCDPEF = new MapField<uint, KFDPKLOJMOH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KFDPKLOJMOH.IDHIIDONIOL), 66u);

	private readonly MapField<uint, KFDPKLOJMOH> JNMOLEMNPNA = new MapField<uint, KFDPKLOJMOH>();

	public const int LKNMCAMDJKF = 9;

	private uint CJHBIOGOPPC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JHGKPBELNBF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB OFCHBADIANN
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> BFGPDHILPPH => BJLINMDIDNF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> HGAPOCFNHON => KDGJFMJGOEK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AMIMBJODCHH
	{
		get
		{
			return CFPGMINJHLJ;
		}
		set
		{
			CFPGMINJHLJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CDABLBKOJBC
	{
		get
		{
			return ALHHPHACBFB;
		}
		set
		{
			ALHHPHACBFB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, KFDPKLOJMOH> CKODOHIKMIF => JNMOLEMNPNA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MCOIFKMMNNA
	{
		get
		{
			return CJHBIOGOPPC;
		}
		set
		{
			CJHBIOGOPPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (OFCHBADIANN != DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB.None)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		BJLINMDIDNF.WriteTo(ref PIDKCNDGKEF, LPCNBOGGMGO);
		KDGJFMJGOEK.WriteTo(ref PIDKCNDGKEF, PLANLBGCMOG);
		if (AMIMBJODCHH)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(AMIMBJODCHH);
		}
		if (CDABLBKOJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CDABLBKOJBC);
		}
		JNMOLEMNPNA.WriteTo(ref PIDKCNDGKEF, LEBOCLCDPEF);
		if (MCOIFKMMNNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MCOIFKMMNNA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (OFCHBADIANN != DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB.None)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		num ^= BFGPDHILPPH.GetHashCode();
		num ^= HGAPOCFNHON.GetHashCode();
		if (AMIMBJODCHH)
		{
			num ^= AMIMBJODCHH.GetHashCode();
		}
		if (CDABLBKOJBC != 0)
		{
			num ^= CDABLBKOJBC.GetHashCode();
		}
		num ^= CKODOHIKMIF.GetHashCode();
		if (MCOIFKMMNNA != 0)
		{
			num ^= MCOIFKMMNNA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (OFCHBADIANN != DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		num += BJLINMDIDNF.CalculateSize(LPCNBOGGMGO);
		num += KDGJFMJGOEK.CalculateSize(PLANLBGCMOG);
		if (AMIMBJODCHH)
		{
			num += 2;
		}
		if (CDABLBKOJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDABLBKOJBC);
		}
		num += JNMOLEMNPNA.CalculateSize(LEBOCLCDPEF);
		if (MCOIFKMMNNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCOIFKMMNNA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JHGKPBELNBF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JHGKPBELNBF Clone()
	{
		return new JHGKPBELNBF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12436u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JHGKPBELNBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (!BFGPDHILPPH.Equals(FAGMGGJEEDO.BFGPDHILPPH))
		{
			return false;
		}
		if (!HGAPOCFNHON.Equals(FAGMGGJEEDO.HGAPOCFNHON))
		{
			return false;
		}
		if (AMIMBJODCHH != FAGMGGJEEDO.AMIMBJODCHH)
		{
			return false;
		}
		if (CDABLBKOJBC != FAGMGGJEEDO.CDABLBKOJBC)
		{
			return false;
		}
		if (!CKODOHIKMIF.Equals(FAGMGGJEEDO.CKODOHIKMIF))
		{
			return false;
		}
		if (MCOIFKMMNNA != FAGMGGJEEDO.MCOIFKMMNNA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JHGKPBELNBF(JHGKPBELNBF FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		BJLINMDIDNF = FAGMGGJEEDO.BJLINMDIDNF.Clone();
		KDGJFMJGOEK = FAGMGGJEEDO.KDGJFMJGOEK.Clone();
		CFPGMINJHLJ = FAGMGGJEEDO.CFPGMINJHLJ;
		ALHHPHACBFB = FAGMGGJEEDO.ALHHPHACBFB;
		JNMOLEMNPNA = FAGMGGJEEDO.JNMOLEMNPNA.Clone();
		CJHBIOGOPPC = FAGMGGJEEDO.CJHBIOGOPPC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OFCHBADIANN = (DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB)NJLELAOLJLP.ReadEnum();
				break;
			case 34u:
				BJLINMDIDNF.AddEntriesFrom(ref NJLELAOLJLP, LPCNBOGGMGO);
				break;
			case 42u:
				KDGJFMJGOEK.AddEntriesFrom(ref NJLELAOLJLP, PLANLBGCMOG);
				break;
			case 48u:
				AMIMBJODCHH = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				CDABLBKOJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				JNMOLEMNPNA.AddEntriesFrom(ref NJLELAOLJLP, LEBOCLCDPEF);
				break;
			case 72u:
				MCOIFKMMNNA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JHGKPBELNBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.OFCHBADIANN != DFGKALDILPN.ENMMAKONDND.OHFLKMMPCGB.None)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			BJLINMDIDNF.Add(FAGMGGJEEDO.BJLINMDIDNF);
			KDGJFMJGOEK.Add(FAGMGGJEEDO.KDGJFMJGOEK);
			if (FAGMGGJEEDO.AMIMBJODCHH)
			{
				AMIMBJODCHH = FAGMGGJEEDO.AMIMBJODCHH;
			}
			if (FAGMGGJEEDO.CDABLBKOJBC != 0)
			{
				CDABLBKOJBC = FAGMGGJEEDO.CDABLBKOJBC;
			}
			JNMOLEMNPNA.Add(FAGMGGJEEDO.JNMOLEMNPNA);
			if (FAGMGGJEEDO.MCOIFKMMNNA != 0)
			{
				MCOIFKMMNNA = FAGMGGJEEDO.MCOIFKMMNNA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JHGKPBELNBF()
	{
	}
}
