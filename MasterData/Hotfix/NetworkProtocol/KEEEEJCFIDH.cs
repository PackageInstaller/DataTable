using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KEEEEJCFIDH : IMessage<KEEEEJCFIDH>, IMessage, IEquatable<KEEEEJCFIDH>, IDeepCloneable<KEEEEJCFIDH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KEEEEJCFIDH> MMNJJHHIGGP = new MessageParser<KEEEEJCFIDH>(() => new KEEEEJCFIDH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int BFMIPOMKCLA = 2;

	private uint IHFMBNPIHDE;

	public const int ELBPIBKJJAH = 3;

	private uint LAEBPEIEEKC;

	public const int LDCJJIPABOD = 4;

	private uint HLOGHMPOAAB;

	public const int MMAKHMAKNBF = 5;

	private static readonly MapField<uint, uint>.Codec DAEIKDELPCE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> CFEGEPHEIAC = new MapField<uint, uint>();

	public const int HPMGDLBHEIN = 6;

	private static readonly MapField<uint, uint>.Codec JGOGAKHAGLB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> FNLMMFOFELG = new MapField<uint, uint>();

	public const int OEJGECFMCOE = 7;

	private static readonly MapField<uint, NDPEGOMGDOJ>.Codec JHJDPHGNOOO = new MapField<uint, NDPEGOMGDOJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NDPEGOMGDOJ.IDHIIDONIOL), 58u);

	private readonly MapField<uint, NDPEGOMGDOJ> ACOGPALPAFG = new MapField<uint, NDPEGOMGDOJ>();

	public const int CBDOLPMDMBL = 8;

	private static readonly FieldCodec<INFKLANCKHF> IAFPABLIJAL = FieldCodec.ForMessage(66u, INFKLANCKHF.IDHIIDONIOL);

	private readonly RepeatedField<INFKLANCKHF> FDMGNBGPNKB = new RepeatedField<INFKLANCKHF>();

	public const int GGCDIHPNAKE = 9;

	private static readonly FieldCodec<FBLHJKBNBMI> BMJPPDOPIEB = FieldCodec.ForMessage(74u, FBLHJKBNBMI.IDHIIDONIOL);

	private readonly RepeatedField<FBLHJKBNBMI> PAIPMJPHLKO = new RepeatedField<FBLHJKBNBMI>();

	public const int HCCIMCIGBCE = 10;

	private static readonly MapField<uint, uint>.Codec IMFDGBMIGJH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 82u);

	private readonly MapField<uint, uint> OLELKCPCCFJ = new MapField<uint, uint>();

	public const int EAKPKKJKJAL = 11;

	private static readonly MapField<uint, uint>.Codec OKMPGFMJDLG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 90u);

	private readonly MapField<uint, uint> EOLHINOBHAJ = new MapField<uint, uint>();

	public const int BALDLIGBICA = 12;

	private bool LFKCBHOLNGF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KEEEEJCFIDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarV2Reflection.Descriptor.MessageTypes.get_Item(21);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AICJDAFFBNB
	{
		get
		{
			return IHFMBNPIHDE;
		}
		set
		{
			IHFMBNPIHDE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FKIOOCKKJKG
	{
		get
		{
			return LAEBPEIEEKC;
		}
		set
		{
			LAEBPEIEEKC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FENBEKGPODJ
	{
		get
		{
			return HLOGHMPOAAB;
		}
		set
		{
			HLOGHMPOAAB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> HOIDABPGLNH => CFEGEPHEIAC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> KFCEBCGFPNH => FNLMMFOFELG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, NDPEGOMGDOJ> PBOAIIHLMIN => ACOGPALPAFG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<INFKLANCKHF> LNACJKKBFCK => FDMGNBGPNKB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FBLHJKBNBMI> AFCENJIMHOP => PAIPMJPHLKO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> FHCLECDCNFG => OLELKCPCCFJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> LNBDLEPMCEK => EOLHINOBHAJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool OPHCEJEOMDP
	{
		get
		{
			return LFKCBHOLNGF;
		}
		set
		{
			LFKCBHOLNGF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEEEEJCFIDH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (AICJDAFFBNB != 0)
		{
			num ^= AICJDAFFBNB.GetHashCode();
		}
		if (FKIOOCKKJKG != 0)
		{
			num ^= FKIOOCKKJKG.GetHashCode();
		}
		if (FENBEKGPODJ != 0)
		{
			num ^= FENBEKGPODJ.GetHashCode();
		}
		num ^= HOIDABPGLNH.GetHashCode();
		num ^= KFCEBCGFPNH.GetHashCode();
		num ^= PBOAIIHLMIN.GetHashCode();
		num ^= FDMGNBGPNKB.GetHashCode();
		num ^= PAIPMJPHLKO.GetHashCode();
		num ^= FHCLECDCNFG.GetHashCode();
		num ^= LNBDLEPMCEK.GetHashCode();
		if (OPHCEJEOMDP)
		{
			num ^= OPHCEJEOMDP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KEEEEJCFIDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (AICJDAFFBNB != FAGMGGJEEDO.AICJDAFFBNB)
		{
			return false;
		}
		if (FKIOOCKKJKG != FAGMGGJEEDO.FKIOOCKKJKG)
		{
			return false;
		}
		if (FENBEKGPODJ != FAGMGGJEEDO.FENBEKGPODJ)
		{
			return false;
		}
		if (!HOIDABPGLNH.Equals(FAGMGGJEEDO.HOIDABPGLNH))
		{
			return false;
		}
		if (!KFCEBCGFPNH.Equals(FAGMGGJEEDO.KFCEBCGFPNH))
		{
			return false;
		}
		if (!PBOAIIHLMIN.Equals(FAGMGGJEEDO.PBOAIIHLMIN))
		{
			return false;
		}
		if (!FDMGNBGPNKB.Equals(FAGMGGJEEDO.FDMGNBGPNKB))
		{
			return false;
		}
		if (!PAIPMJPHLKO.Equals(FAGMGGJEEDO.PAIPMJPHLKO))
		{
			return false;
		}
		if (!FHCLECDCNFG.Equals(FAGMGGJEEDO.FHCLECDCNFG))
		{
			return false;
		}
		if (!LNBDLEPMCEK.Equals(FAGMGGJEEDO.LNBDLEPMCEK))
		{
			return false;
		}
		if (OPHCEJEOMDP != FAGMGGJEEDO.OPHCEJEOMDP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEEEEJCFIDH(KEEEEJCFIDH FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		IHFMBNPIHDE = FAGMGGJEEDO.IHFMBNPIHDE;
		LAEBPEIEEKC = FAGMGGJEEDO.LAEBPEIEEKC;
		HLOGHMPOAAB = FAGMGGJEEDO.HLOGHMPOAAB;
		CFEGEPHEIAC = FAGMGGJEEDO.CFEGEPHEIAC.Clone();
		FNLMMFOFELG = FAGMGGJEEDO.FNLMMFOFELG.Clone();
		ACOGPALPAFG = FAGMGGJEEDO.ACOGPALPAFG.Clone();
		FDMGNBGPNKB = FAGMGGJEEDO.FDMGNBGPNKB.Clone();
		PAIPMJPHLKO = FAGMGGJEEDO.PAIPMJPHLKO.Clone();
		OLELKCPCCFJ = FAGMGGJEEDO.OLELKCPCCFJ.Clone();
		EOLHINOBHAJ = FAGMGGJEEDO.EOLHINOBHAJ.Clone();
		LFKCBHOLNGF = FAGMGGJEEDO.LFKCBHOLNGF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AICJDAFFBNB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FKIOOCKKJKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FENBEKGPODJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				CFEGEPHEIAC.AddEntriesFrom(ref NJLELAOLJLP, DAEIKDELPCE);
				break;
			case 50u:
				FNLMMFOFELG.AddEntriesFrom(ref NJLELAOLJLP, JGOGAKHAGLB);
				break;
			case 58u:
				ACOGPALPAFG.AddEntriesFrom(ref NJLELAOLJLP, JHJDPHGNOOO);
				break;
			case 66u:
				FDMGNBGPNKB.AddEntriesFrom(ref NJLELAOLJLP, IAFPABLIJAL);
				break;
			case 74u:
				PAIPMJPHLKO.AddEntriesFrom(ref NJLELAOLJLP, BMJPPDOPIEB);
				break;
			case 82u:
				OLELKCPCCFJ.AddEntriesFrom(ref NJLELAOLJLP, IMFDGBMIGJH);
				break;
			case 90u:
				EOLHINOBHAJ.AddEntriesFrom(ref NJLELAOLJLP, OKMPGFMJDLG);
				break;
			case 96u:
				OPHCEJEOMDP = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (AICJDAFFBNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AICJDAFFBNB);
		}
		if (FKIOOCKKJKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKIOOCKKJKG);
		}
		if (FENBEKGPODJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FENBEKGPODJ);
		}
		num += CFEGEPHEIAC.CalculateSize(DAEIKDELPCE);
		num += FNLMMFOFELG.CalculateSize(JGOGAKHAGLB);
		num += ACOGPALPAFG.CalculateSize(JHJDPHGNOOO);
		num += FDMGNBGPNKB.CalculateSize(IAFPABLIJAL);
		num += PAIPMJPHLKO.CalculateSize(BMJPPDOPIEB);
		num += OLELKCPCCFJ.CalculateSize(IMFDGBMIGJH);
		num += EOLHINOBHAJ.CalculateSize(OKMPGFMJDLG);
		if (OPHCEJEOMDP)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEEEEJCFIDH Clone()
	{
		return new KEEEEJCFIDH(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 22122u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KEEEEJCFIDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			if (FAGMGGJEEDO.AICJDAFFBNB != 0)
			{
				AICJDAFFBNB = FAGMGGJEEDO.AICJDAFFBNB;
			}
			if (FAGMGGJEEDO.FKIOOCKKJKG != 0)
			{
				FKIOOCKKJKG = FAGMGGJEEDO.FKIOOCKKJKG;
			}
			if (FAGMGGJEEDO.FENBEKGPODJ != 0)
			{
				FENBEKGPODJ = FAGMGGJEEDO.FENBEKGPODJ;
			}
			CFEGEPHEIAC.Add(FAGMGGJEEDO.CFEGEPHEIAC);
			FNLMMFOFELG.Add(FAGMGGJEEDO.FNLMMFOFELG);
			ACOGPALPAFG.Add(FAGMGGJEEDO.ACOGPALPAFG);
			FDMGNBGPNKB.Add(FAGMGGJEEDO.FDMGNBGPNKB);
			PAIPMJPHLKO.Add(FAGMGGJEEDO.PAIPMJPHLKO);
			OLELKCPCCFJ.Add(FAGMGGJEEDO.OLELKCPCCFJ);
			EOLHINOBHAJ.Add(FAGMGGJEEDO.EOLHINOBHAJ);
			if (FAGMGGJEEDO.OPHCEJEOMDP)
			{
				OPHCEJEOMDP = FAGMGGJEEDO.OPHCEJEOMDP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		if (AICJDAFFBNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AICJDAFFBNB);
		}
		if (FKIOOCKKJKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FKIOOCKKJKG);
		}
		if (FENBEKGPODJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FENBEKGPODJ);
		}
		CFEGEPHEIAC.WriteTo(ref PIDKCNDGKEF, DAEIKDELPCE);
		FNLMMFOFELG.WriteTo(ref PIDKCNDGKEF, JGOGAKHAGLB);
		ACOGPALPAFG.WriteTo(ref PIDKCNDGKEF, JHJDPHGNOOO);
		FDMGNBGPNKB.WriteTo(ref PIDKCNDGKEF, IAFPABLIJAL);
		PAIPMJPHLKO.WriteTo(ref PIDKCNDGKEF, BMJPPDOPIEB);
		OLELKCPCCFJ.WriteTo(ref PIDKCNDGKEF, IMFDGBMIGJH);
		EOLHINOBHAJ.WriteTo(ref PIDKCNDGKEF, OKMPGFMJDLG);
		if (OPHCEJEOMDP)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(OPHCEJEOMDP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEEEEJCFIDH()
	{
	}
}
