using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JGICPOJPPCN : IMessage<JGICPOJPPCN>, IMessage, IEquatable<JGICPOJPPCN>, IDeepCloneable<JGICPOJPPCN>, IBufferMessage
{
	private static readonly MessageParser<JGICPOJPPCN> MMNJJHHIGGP = new MessageParser<JGICPOJPPCN>(() => new JGICPOJPPCN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AOMFEELIAMI = 1;

	private static readonly MapField<uint, BELNHMPKJFP>.Codec DFDOJLNOMEC = new MapField<uint, BELNHMPKJFP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, BELNHMPKJFP.IDHIIDONIOL), 10u);

	private readonly MapField<uint, BELNHMPKJFP> JOAMJMMGLNE = new MapField<uint, BELNHMPKJFP>();

	public const int MPEHCKCOKNB = 2;

	private static readonly MapField<uint, LAONMGCHOKP>.Codec PELFFNKOGMP = new MapField<uint, LAONMGCHOKP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LAONMGCHOKP.IDHIIDONIOL), 18u);

	private readonly MapField<uint, LAONMGCHOKP> JACONJNDPCL = new MapField<uint, LAONMGCHOKP>();

	public const int CINLPKNICMP = 3;

	private static readonly MapField<uint, GEAEPJCBPKE>.Codec MKFENIDBBPJ = new MapField<uint, GEAEPJCBPKE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GEAEPJCBPKE.IDHIIDONIOL), 26u);

	private readonly MapField<uint, GEAEPJCBPKE> IFMDAHKOHLA = new MapField<uint, GEAEPJCBPKE>();

	public const int KCOKEIOGKFI = 4;

	private MFNAEIDHGFJ HOKLCBECGGM;

	public const int GJPPJFGAHBB = 5;

	private static readonly MapField<uint, CJFLKAICPHL>.Codec ICCDHKOHPIO = new MapField<uint, CJFLKAICPHL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CJFLKAICPHL.IDHIIDONIOL), 42u);

	private readonly MapField<uint, CJFLKAICPHL> LNKBHMIDDAA = new MapField<uint, CJFLKAICPHL>();

	public const int OEJGECFMCOE = 6;

	private AEGONGOMJNM ACOGPALPAFG;

	public const int CIEPNOJINKG = 7;

	private static readonly MapField<uint, bool>.Codec OHEICMABCMN = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 58u);

	private readonly MapField<uint, bool> ENFFFFCLOAN = new MapField<uint, bool>();

	public const int MEOEMHPDHFI = 8;

	private static readonly MapField<uint, ILMKIAIBMDI>.Codec KKIAMKDLEJC = new MapField<uint, ILMKIAIBMDI>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, ILMKIAIBMDI.IDHIIDONIOL), 66u);

	private readonly MapField<uint, ILMKIAIBMDI> PCGHINLGCHO = new MapField<uint, ILMKIAIBMDI>();

	public const int NAKKIBFBDPE = 9;

	private static readonly MapField<uint, uint>.Codec EDIGHCKIMCD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 74u);

	private readonly MapField<uint, uint> AGPODGOLOAB = new MapField<uint, uint>();

	public const int PAHJGJKJEAO = 10;

	private static readonly MapField<uint, HEHAKFLNIJG>.Codec AGBMMPFBGPC = new MapField<uint, HEHAKFLNIJG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HEHAKFLNIJG.IDHIIDONIOL), 82u);

	private readonly MapField<uint, HEHAKFLNIJG> KDKDCJEPJPN = new MapField<uint, HEHAKFLNIJG>();

	public const int MDIGNBPGOPM = 11;

	private static readonly MapField<uint, DMOJDLBNJPG>.Codec NCJKHMMMDHB = new MapField<uint, DMOJDLBNJPG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DMOJDLBNJPG.IDHIIDONIOL), 90u);

	private readonly MapField<uint, DMOJDLBNJPG> HGOKKAONEBD = new MapField<uint, DMOJDLBNJPG>();

	public const int KBBPNMLNKHO = 20;

	private static readonly MapField<uint, NDNNJNFBIOM>.Codec CPALEHPBPHE = new MapField<uint, NDNNJNFBIOM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NDNNJNFBIOM.IDHIIDONIOL), 162u);

	private readonly MapField<uint, NDNNJNFBIOM> FLKOJEGLBAK = new MapField<uint, NDNNJNFBIOM>();

	public const int KALCOGJJAMN = 12;

	private static readonly MapField<uint, bool>.Codec BIKHFAIHNFL = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 98u);

	private readonly MapField<uint, bool> IJNCCGNEHOI = new MapField<uint, bool>();

	public const int OLPGBIBENDC = 13;

	private uint LHIABOEHMKO;

	public const int CPJIKGBHLBE = 14;

	private CFNIAJOAJFP JDLLMJHCMNI;

	public const int MKPNEAIFEFG = 15;

	private static readonly MapField<uint, CGNKNKPPJLK>.Codec FLMAPDMACPN = new MapField<uint, CGNKNKPPJLK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CGNKNKPPJLK.IDHIIDONIOL), 122u);

	private readonly MapField<uint, CGNKNKPPJLK> AOPFFIBFKCG = new MapField<uint, CGNKNKPPJLK>();

	public const int GLDBPMHMEMH = 16;

	private static readonly MapField<uint, KJDLJBOAOMB>.Codec BBIOHELJIIA = new MapField<uint, KJDLJBOAOMB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KJDLJBOAOMB.IDHIIDONIOL), 130u);

	private readonly MapField<uint, KJDLJBOAOMB> FIBNJJBINJI = new MapField<uint, KJDLJBOAOMB>();

	public const int KDCBJJMGIFF = 17;

	private DMBIJLENDAM LCGGDMEHEMH;

	public const int GHGFPJNACAL = 18;

	private HNHFGHCHKNF MHPJMEPGALG;

	public const int FELFPKNLKFK = 19;

	private bool NFIMDEJGJDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JGICPOJPPCN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, BELNHMPKJFP> DPKKCNDIHKI => JOAMJMMGLNE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, LAONMGCHOKP> NKOAIOIFDGG => JACONJNDPCL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, GEAEPJCBPKE> HENIOGOGFOI => IFMDAHKOHLA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFNAEIDHGFJ KOEODCJFJFN
	{
		get
		{
			return HOKLCBECGGM;
		}
		set
		{
			HOKLCBECGGM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CJFLKAICPHL> DDODBMHJPIA => LNKBHMIDDAA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AEGONGOMJNM PBOAIIHLMIN
	{
		get
		{
			return ACOGPALPAFG;
		}
		set
		{
			ACOGPALPAFG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> MEDKBOKHNIM => ENFFFFCLOAN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, ILMKIAIBMDI> ECLFGHNJPDF => PCGHINLGCHO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> OEIFKGPNPEN => AGPODGOLOAB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HEHAKFLNIJG> KPOBJBNKLJP => KDKDCJEPJPN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, DMOJDLBNJPG> LNMOFMNPMEP => HGOKKAONEBD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NDNNJNFBIOM> JFMLEJCPLBG => FLKOJEGLBAK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> JCJMNMCFLAI => IJNCCGNEHOI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public uint MFJKCGBBOCC
	{
		get
		{
			return LHIABOEHMKO;
		}
		set
		{
			LHIABOEHMKO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CFNIAJOAJFP NFIFCDIGJBP
	{
		get
		{
			return JDLLMJHCMNI;
		}
		set
		{
			JDLLMJHCMNI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, CGNKNKPPJLK> PFKINIJLILB => AOPFFIBFKCG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, KJDLJBOAOMB> DEHJALKDPEG => FIBNJJBINJI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMBIJLENDAM FOLAHKCCLIB
	{
		get
		{
			return LCGGDMEHEMH;
		}
		set
		{
			LCGGDMEHEMH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HNHFGHCHKNF FBNMFIGMDGO
	{
		get
		{
			return MHPJMEPGALG;
		}
		set
		{
			MHPJMEPGALG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool NNHAIGNAOBC
	{
		get
		{
			return NFIMDEJGJDO;
		}
		set
		{
			NFIMDEJGJDO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JGICPOJPPCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DPKKCNDIHKI.Equals(FAGMGGJEEDO.DPKKCNDIHKI))
		{
			return false;
		}
		if (!NKOAIOIFDGG.Equals(FAGMGGJEEDO.NKOAIOIFDGG))
		{
			return false;
		}
		if (!HENIOGOGFOI.Equals(FAGMGGJEEDO.HENIOGOGFOI))
		{
			return false;
		}
		if (!object.Equals(KOEODCJFJFN, FAGMGGJEEDO.KOEODCJFJFN))
		{
			return false;
		}
		if (!DDODBMHJPIA.Equals(FAGMGGJEEDO.DDODBMHJPIA))
		{
			return false;
		}
		if (!object.Equals(PBOAIIHLMIN, FAGMGGJEEDO.PBOAIIHLMIN))
		{
			return false;
		}
		if (!MEDKBOKHNIM.Equals(FAGMGGJEEDO.MEDKBOKHNIM))
		{
			return false;
		}
		if (!ECLFGHNJPDF.Equals(FAGMGGJEEDO.ECLFGHNJPDF))
		{
			return false;
		}
		if (!OEIFKGPNPEN.Equals(FAGMGGJEEDO.OEIFKGPNPEN))
		{
			return false;
		}
		if (!KPOBJBNKLJP.Equals(FAGMGGJEEDO.KPOBJBNKLJP))
		{
			return false;
		}
		if (!LNMOFMNPMEP.Equals(FAGMGGJEEDO.LNMOFMNPMEP))
		{
			return false;
		}
		if (!JFMLEJCPLBG.Equals(FAGMGGJEEDO.JFMLEJCPLBG))
		{
			return false;
		}
		if (!JCJMNMCFLAI.Equals(FAGMGGJEEDO.JCJMNMCFLAI))
		{
			return false;
		}
		if (MFJKCGBBOCC != FAGMGGJEEDO.MFJKCGBBOCC)
		{
			return false;
		}
		if (!object.Equals(NFIFCDIGJBP, FAGMGGJEEDO.NFIFCDIGJBP))
		{
			return false;
		}
		if (!PFKINIJLILB.Equals(FAGMGGJEEDO.PFKINIJLILB))
		{
			return false;
		}
		if (!DEHJALKDPEG.Equals(FAGMGGJEEDO.DEHJALKDPEG))
		{
			return false;
		}
		if (!object.Equals(FOLAHKCCLIB, FAGMGGJEEDO.FOLAHKCCLIB))
		{
			return false;
		}
		if (!object.Equals(FBNMFIGMDGO, FAGMGGJEEDO.FBNMFIGMDGO))
		{
			return false;
		}
		if (NNHAIGNAOBC != FAGMGGJEEDO.NNHAIGNAOBC)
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
	public void MergeFrom(JGICPOJPPCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		JOAMJMMGLNE.Add(FAGMGGJEEDO.JOAMJMMGLNE);
		JACONJNDPCL.Add(FAGMGGJEEDO.JACONJNDPCL);
		IFMDAHKOHLA.Add(FAGMGGJEEDO.IFMDAHKOHLA);
		if (FAGMGGJEEDO.HOKLCBECGGM != null)
		{
			if (HOKLCBECGGM == null)
			{
				KOEODCJFJFN = new MFNAEIDHGFJ();
			}
			KOEODCJFJFN.MergeFrom(FAGMGGJEEDO.KOEODCJFJFN);
		}
		LNKBHMIDDAA.Add(FAGMGGJEEDO.LNKBHMIDDAA);
		if (FAGMGGJEEDO.ACOGPALPAFG != null)
		{
			if (ACOGPALPAFG == null)
			{
				PBOAIIHLMIN = new AEGONGOMJNM();
			}
			PBOAIIHLMIN.MergeFrom(FAGMGGJEEDO.PBOAIIHLMIN);
		}
		ENFFFFCLOAN.Add(FAGMGGJEEDO.ENFFFFCLOAN);
		PCGHINLGCHO.Add(FAGMGGJEEDO.PCGHINLGCHO);
		AGPODGOLOAB.Add(FAGMGGJEEDO.AGPODGOLOAB);
		KDKDCJEPJPN.Add(FAGMGGJEEDO.KDKDCJEPJPN);
		HGOKKAONEBD.Add(FAGMGGJEEDO.HGOKKAONEBD);
		FLKOJEGLBAK.Add(FAGMGGJEEDO.FLKOJEGLBAK);
		IJNCCGNEHOI.Add(FAGMGGJEEDO.IJNCCGNEHOI);
		if (FAGMGGJEEDO.MFJKCGBBOCC != 0)
		{
			MFJKCGBBOCC = FAGMGGJEEDO.MFJKCGBBOCC;
		}
		if (FAGMGGJEEDO.JDLLMJHCMNI != null)
		{
			if (JDLLMJHCMNI == null)
			{
				NFIFCDIGJBP = new CFNIAJOAJFP();
			}
			NFIFCDIGJBP.MergeFrom(FAGMGGJEEDO.NFIFCDIGJBP);
		}
		AOPFFIBFKCG.Add(FAGMGGJEEDO.AOPFFIBFKCG);
		FIBNJJBINJI.Add(FAGMGGJEEDO.FIBNJJBINJI);
		if (FAGMGGJEEDO.LCGGDMEHEMH != null)
		{
			if (LCGGDMEHEMH == null)
			{
				FOLAHKCCLIB = new DMBIJLENDAM();
			}
			FOLAHKCCLIB.MergeFrom(FAGMGGJEEDO.FOLAHKCCLIB);
		}
		if (FAGMGGJEEDO.MHPJMEPGALG != null)
		{
			if (MHPJMEPGALG == null)
			{
				FBNMFIGMDGO = new HNHFGHCHKNF();
			}
			FBNMFIGMDGO.MergeFrom(FAGMGGJEEDO.FBNMFIGMDGO);
		}
		if (FAGMGGJEEDO.NNHAIGNAOBC)
		{
			NNHAIGNAOBC = FAGMGGJEEDO.NNHAIGNAOBC;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			case 10u:
				JOAMJMMGLNE.AddEntriesFrom(ref NJLELAOLJLP, DFDOJLNOMEC);
				break;
			case 18u:
				JACONJNDPCL.AddEntriesFrom(ref NJLELAOLJLP, PELFFNKOGMP);
				break;
			case 26u:
				IFMDAHKOHLA.AddEntriesFrom(ref NJLELAOLJLP, MKFENIDBBPJ);
				break;
			case 34u:
				if (HOKLCBECGGM == null)
				{
					KOEODCJFJFN = new MFNAEIDHGFJ();
				}
				NJLELAOLJLP.ReadMessage(KOEODCJFJFN);
				break;
			case 42u:
				LNKBHMIDDAA.AddEntriesFrom(ref NJLELAOLJLP, ICCDHKOHPIO);
				break;
			case 50u:
				if (ACOGPALPAFG == null)
				{
					PBOAIIHLMIN = new AEGONGOMJNM();
				}
				NJLELAOLJLP.ReadMessage(PBOAIIHLMIN);
				break;
			case 58u:
				ENFFFFCLOAN.AddEntriesFrom(ref NJLELAOLJLP, OHEICMABCMN);
				break;
			case 66u:
				PCGHINLGCHO.AddEntriesFrom(ref NJLELAOLJLP, KKIAMKDLEJC);
				break;
			case 74u:
				AGPODGOLOAB.AddEntriesFrom(ref NJLELAOLJLP, EDIGHCKIMCD);
				break;
			case 82u:
				KDKDCJEPJPN.AddEntriesFrom(ref NJLELAOLJLP, AGBMMPFBGPC);
				break;
			case 90u:
				HGOKKAONEBD.AddEntriesFrom(ref NJLELAOLJLP, NCJKHMMMDHB);
				break;
			case 98u:
				IJNCCGNEHOI.AddEntriesFrom(ref NJLELAOLJLP, BIKHFAIHNFL);
				break;
			case 104u:
				MFJKCGBBOCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				if (JDLLMJHCMNI == null)
				{
					NFIFCDIGJBP = new CFNIAJOAJFP();
				}
				NJLELAOLJLP.ReadMessage(NFIFCDIGJBP);
				break;
			case 122u:
				AOPFFIBFKCG.AddEntriesFrom(ref NJLELAOLJLP, FLMAPDMACPN);
				break;
			case 130u:
				FIBNJJBINJI.AddEntriesFrom(ref NJLELAOLJLP, BBIOHELJIIA);
				break;
			case 138u:
				if (LCGGDMEHEMH == null)
				{
					FOLAHKCCLIB = new DMBIJLENDAM();
				}
				NJLELAOLJLP.ReadMessage(FOLAHKCCLIB);
				break;
			case 146u:
				if (MHPJMEPGALG == null)
				{
					FBNMFIGMDGO = new HNHFGHCHKNF();
				}
				NJLELAOLJLP.ReadMessage(FBNMFIGMDGO);
				break;
			case 152u:
				NNHAIGNAOBC = NJLELAOLJLP.ReadBool();
				break;
			case 162u:
				FLKOJEGLBAK.AddEntriesFrom(ref NJLELAOLJLP, CPALEHPBPHE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGICPOJPPCN Clone()
	{
		return new JGICPOJPPCN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += JOAMJMMGLNE.CalculateSize(DFDOJLNOMEC);
		num += JACONJNDPCL.CalculateSize(PELFFNKOGMP);
		num += IFMDAHKOHLA.CalculateSize(MKFENIDBBPJ);
		if (HOKLCBECGGM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KOEODCJFJFN);
		}
		num += LNKBHMIDDAA.CalculateSize(ICCDHKOHPIO);
		if (ACOGPALPAFG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PBOAIIHLMIN);
		}
		num += ENFFFFCLOAN.CalculateSize(OHEICMABCMN);
		num += PCGHINLGCHO.CalculateSize(KKIAMKDLEJC);
		num += AGPODGOLOAB.CalculateSize(EDIGHCKIMCD);
		num += KDKDCJEPJPN.CalculateSize(AGBMMPFBGPC);
		num += HGOKKAONEBD.CalculateSize(NCJKHMMMDHB);
		num += FLKOJEGLBAK.CalculateSize(CPALEHPBPHE);
		num += IJNCCGNEHOI.CalculateSize(BIKHFAIHNFL);
		if (MFJKCGBBOCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFJKCGBBOCC);
		}
		if (JDLLMJHCMNI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NFIFCDIGJBP);
		}
		num += AOPFFIBFKCG.CalculateSize(FLMAPDMACPN);
		num += FIBNJJBINJI.CalculateSize(BBIOHELJIIA);
		if (LCGGDMEHEMH != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FOLAHKCCLIB);
		}
		if (MHPJMEPGALG != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FBNMFIGMDGO);
		}
		if (NNHAIGNAOBC)
		{
			num += 3;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGICPOJPPCN(JGICPOJPPCN FAGMGGJEEDO)
		: this()
	{
		JOAMJMMGLNE = FAGMGGJEEDO.JOAMJMMGLNE.Clone();
		JACONJNDPCL = FAGMGGJEEDO.JACONJNDPCL.Clone();
		IFMDAHKOHLA = FAGMGGJEEDO.IFMDAHKOHLA.Clone();
		HOKLCBECGGM = ((FAGMGGJEEDO.HOKLCBECGGM != null) ? FAGMGGJEEDO.HOKLCBECGGM.Clone() : null);
		LNKBHMIDDAA = FAGMGGJEEDO.LNKBHMIDDAA.Clone();
		ACOGPALPAFG = ((FAGMGGJEEDO.ACOGPALPAFG != null) ? FAGMGGJEEDO.ACOGPALPAFG.Clone() : null);
		ENFFFFCLOAN = FAGMGGJEEDO.ENFFFFCLOAN.Clone();
		PCGHINLGCHO = FAGMGGJEEDO.PCGHINLGCHO.Clone();
		AGPODGOLOAB = FAGMGGJEEDO.AGPODGOLOAB.Clone();
		KDKDCJEPJPN = FAGMGGJEEDO.KDKDCJEPJPN.Clone();
		HGOKKAONEBD = FAGMGGJEEDO.HGOKKAONEBD.Clone();
		FLKOJEGLBAK = FAGMGGJEEDO.FLKOJEGLBAK.Clone();
		IJNCCGNEHOI = FAGMGGJEEDO.IJNCCGNEHOI.Clone();
		LHIABOEHMKO = FAGMGGJEEDO.LHIABOEHMKO;
		JDLLMJHCMNI = ((FAGMGGJEEDO.JDLLMJHCMNI != null) ? FAGMGGJEEDO.JDLLMJHCMNI.Clone() : null);
		AOPFFIBFKCG = FAGMGGJEEDO.AOPFFIBFKCG.Clone();
		FIBNJJBINJI = FAGMGGJEEDO.FIBNJJBINJI.Clone();
		LCGGDMEHEMH = ((FAGMGGJEEDO.LCGGDMEHEMH != null) ? FAGMGGJEEDO.LCGGDMEHEMH.Clone() : null);
		MHPJMEPGALG = ((FAGMGGJEEDO.MHPJMEPGALG != null) ? FAGMGGJEEDO.MHPJMEPGALG.Clone() : null);
		NFIMDEJGJDO = FAGMGGJEEDO.NFIMDEJGJDO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGICPOJPPCN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DPKKCNDIHKI.GetHashCode();
		num ^= NKOAIOIFDGG.GetHashCode();
		num ^= HENIOGOGFOI.GetHashCode();
		if (HOKLCBECGGM != null)
		{
			num ^= KOEODCJFJFN.GetHashCode();
		}
		num ^= DDODBMHJPIA.GetHashCode();
		if (ACOGPALPAFG != null)
		{
			num ^= PBOAIIHLMIN.GetHashCode();
		}
		num ^= MEDKBOKHNIM.GetHashCode();
		num ^= ECLFGHNJPDF.GetHashCode();
		num ^= OEIFKGPNPEN.GetHashCode();
		num ^= KPOBJBNKLJP.GetHashCode();
		num ^= LNMOFMNPMEP.GetHashCode();
		num ^= JFMLEJCPLBG.GetHashCode();
		num ^= JCJMNMCFLAI.GetHashCode();
		if (MFJKCGBBOCC != 0)
		{
			num ^= MFJKCGBBOCC.GetHashCode();
		}
		if (JDLLMJHCMNI != null)
		{
			num ^= NFIFCDIGJBP.GetHashCode();
		}
		num ^= PFKINIJLILB.GetHashCode();
		num ^= DEHJALKDPEG.GetHashCode();
		if (LCGGDMEHEMH != null)
		{
			num ^= FOLAHKCCLIB.GetHashCode();
		}
		if (MHPJMEPGALG != null)
		{
			num ^= FBNMFIGMDGO.GetHashCode();
		}
		if (NNHAIGNAOBC)
		{
			num ^= NNHAIGNAOBC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGICPOJPPCN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JOAMJMMGLNE.WriteTo(ref PIDKCNDGKEF, DFDOJLNOMEC);
		JACONJNDPCL.WriteTo(ref PIDKCNDGKEF, PELFFNKOGMP);
		IFMDAHKOHLA.WriteTo(ref PIDKCNDGKEF, MKFENIDBBPJ);
		if (HOKLCBECGGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(KOEODCJFJFN);
		}
		LNKBHMIDDAA.WriteTo(ref PIDKCNDGKEF, ICCDHKOHPIO);
		if (ACOGPALPAFG != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(PBOAIIHLMIN);
		}
		ENFFFFCLOAN.WriteTo(ref PIDKCNDGKEF, OHEICMABCMN);
		PCGHINLGCHO.WriteTo(ref PIDKCNDGKEF, KKIAMKDLEJC);
		AGPODGOLOAB.WriteTo(ref PIDKCNDGKEF, EDIGHCKIMCD);
		KDKDCJEPJPN.WriteTo(ref PIDKCNDGKEF, AGBMMPFBGPC);
		HGOKKAONEBD.WriteTo(ref PIDKCNDGKEF, NCJKHMMMDHB);
		IJNCCGNEHOI.WriteTo(ref PIDKCNDGKEF, BIKHFAIHNFL);
		if (MFJKCGBBOCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(MFJKCGBBOCC);
		}
		if (JDLLMJHCMNI != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(NFIFCDIGJBP);
		}
		AOPFFIBFKCG.WriteTo(ref PIDKCNDGKEF, FLMAPDMACPN);
		FIBNJJBINJI.WriteTo(ref PIDKCNDGKEF, BBIOHELJIIA);
		if (LCGGDMEHEMH != null)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(FOLAHKCCLIB);
		}
		if (MHPJMEPGALG != null)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(FBNMFIGMDGO);
		}
		if (NNHAIGNAOBC)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteBool(NNHAIGNAOBC);
		}
		FLKOJEGLBAK.WriteTo(ref PIDKCNDGKEF, CPALEHPBPHE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
