using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IBNDLCJEHGI : IMessage<IBNDLCJEHGI>, IMessage, IEquatable<IBNDLCJEHGI>, IDeepCloneable<IBNDLCJEHGI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IBNDLCJEHGI> MMNJJHHIGGP = new MessageParser<IBNDLCJEHGI>(() => new IBNDLCJEHGI());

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

	private FBLHJKBNBMI PAIPMJPHLKO;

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
	public static MessageParser<IBNDLCJEHGI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(22);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> KFCEBCGFPNH => FNLMMFOFELG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NDPEGOMGDOJ> PBOAIIHLMIN => ACOGPALPAFG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<INFKLANCKHF> LNACJKKBFCK => FDMGNBGPNKB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FBLHJKBNBMI AFCENJIMHOP
	{
		get
		{
			return PAIPMJPHLKO;
		}
		set
		{
			PAIPMJPHLKO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> FHCLECDCNFG => OLELKCPCCFJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> LNBDLEPMCEK => EOLHINOBHAJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IBNDLCJEHGI(IBNDLCJEHGI FAGMGGJEEDO)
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
		PAIPMJPHLKO = ((FAGMGGJEEDO.PAIPMJPHLKO != null) ? FAGMGGJEEDO.PAIPMJPHLKO.Clone() : null);
		OLELKCPCCFJ = FAGMGGJEEDO.OLELKCPCCFJ.Clone();
		EOLHINOBHAJ = FAGMGGJEEDO.EOLHINOBHAJ.Clone();
		LFKCBHOLNGF = FAGMGGJEEDO.LFKCBHOLNGF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (PAIPMJPHLKO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AFCENJIMHOP);
		}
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
		if (PAIPMJPHLKO != null)
		{
			num ^= AFCENJIMHOP.GetHashCode();
		}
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

	public uint KGGCAEPMFHB()
	{
		return 21971u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IBNDLCJEHGI Clone()
	{
		return new IBNDLCJEHGI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IBNDLCJEHGI FAGMGGJEEDO)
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
		if (!object.Equals(AFCENJIMHOP, FAGMGGJEEDO.AFCENJIMHOP))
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
				if (PAIPMJPHLKO == null)
				{
					AFCENJIMHOP = new FBLHJKBNBMI();
				}
				NJLELAOLJLP.ReadMessage(AFCENJIMHOP);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBNDLCJEHGI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IBNDLCJEHGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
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
		if (FAGMGGJEEDO.PAIPMJPHLKO != null)
		{
			if (PAIPMJPHLKO == null)
			{
				AFCENJIMHOP = new FBLHJKBNBMI();
			}
			AFCENJIMHOP.MergeFrom(FAGMGGJEEDO.AFCENJIMHOP);
		}
		OLELKCPCCFJ.Add(FAGMGGJEEDO.OLELKCPCCFJ);
		EOLHINOBHAJ.Add(FAGMGGJEEDO.EOLHINOBHAJ);
		if (FAGMGGJEEDO.OPHCEJEOMDP)
		{
			OPHCEJEOMDP = FAGMGGJEEDO.OPHCEJEOMDP;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBNDLCJEHGI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (PAIPMJPHLKO != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(AFCENJIMHOP);
		}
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
}
