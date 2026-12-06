using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LFFFNDMKMHG : FNJFJGIKAEC, IMessage<LFFFNDMKMHG>, IMessage, IEquatable<LFFFNDMKMHG>, IDeepCloneable<LFFFNDMKMHG>
{
	private static readonly MessageParser<LFFFNDMKMHG> MMNJJHHIGGP = new MessageParser<LFFFNDMKMHG>(() => new LFFFNDMKMHG());

	public const int PAIMCPPOHAI = 1;

	private uint BCMPLBCHPBF;

	public const int MIEOHHEGMIH = 2;

	private uint NAJBBPEDLOM;

	public const int DLGLBLBPFNP = 3;

	private int HLOHLCDGMDN;

	public const int LFKKEPDMFNB = 4;

	private static readonly FieldCodec<uint> OGAHFMNKKDC = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> PPANGIEHJMC = new RepeatedField<uint>();

	public const int NFDAPDBMJBC = 5;

	private uint MANCPCDANFM;

	public const int EEIBCKIDPFG = 6;

	private static readonly MapField<uint, uint>.Codec PPHMBOHIBFL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> GIDAJAMGPGG = new MapField<uint, uint>();

	public const int DNJJAFIAAEB = 7;

	private static readonly FieldCodec<uint> GPHMEDHLOAE = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> CFDBLNPIEPM = new RepeatedField<uint>();

	public const int GKBKMECJFJJ = 8;

	private static readonly FieldCodec<uint> JLEOFANEGKG = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> ECOHIAJCKAD = new RepeatedField<uint>();

	public const int DHFIELPFNCI = 9;

	private static readonly FieldCodec<uint> MOLIAGDCHEE = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> BDEPAEDGEGO = new RepeatedField<uint>();

	public const int FBNDNMIEOBE = 10;

	private static readonly FieldCodec<uint> IKEALHGEIBK = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> DPKADFAECDF = new RepeatedField<uint>();

	public const int FAMCIGFBIPF = 11;

	private static readonly FieldCodec<uint> BIEBDEIPBJF = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> OPGNNAFIEGH = new RepeatedField<uint>();

	public const int CGDNAPGKKCG = 12;

	private static readonly FieldCodec<uint> MLGFBMEHLAJ = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> GJLDBGEFAFB = new RepeatedField<uint>();

	public const int DDAHNLNDMBM = 13;

	private static readonly FieldCodec<uint> GKBNCPAOGLK = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> CHHGEMPJCLL = new RepeatedField<uint>();

	public const int IOGEMDLEJJP = 14;

	private static readonly FieldCodec<uint> AGGCPAFNLPL = FieldCodec.ForUInt32(114u);

	private readonly RepeatedField<uint> MJGNEPKPIAH = new RepeatedField<uint>();

	public const int FFPMJMHBFOE = 15;

	private static readonly FieldCodec<uint> DKJCENPMPMI = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> BAKJCHPMMIL = new RepeatedField<uint>();

	public const int ELCFLLPMKMO = 16;

	private static readonly FieldCodec<uint> OBBPBBIBNLN = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> OMKIDEIAFGI = new RepeatedField<uint>();

	public const int CAMMKJGKDHI = 17;

	private uint PCNJJJBHFHK;

	public const int BANKIIDACBF = 18;

	private string CKPIHPEFIKC = "";

	public const int DFMNGKOIGPK = 19;

	private static readonly FieldCodec<uint> AANLJKAOION = FieldCodec.ForUInt32(154u);

	private readonly RepeatedField<uint> AGGBEGAHOBH = new RepeatedField<uint>();

	public const int EBKGNIINIJG = 20;

	private static readonly FieldCodec<uint> LJOLNLPBFGM = FieldCodec.ForUInt32(162u);

	private readonly RepeatedField<uint> AHGJFJGFHNN = new RepeatedField<uint>();

	public const int HPEDFHMCMIM = 21;

	private uint ODDIILFPHGG;

	[DebuggerNonUserCode]
	public static MessageParser<LFFFNDMKMHG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsStageLevelReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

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
	public int MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JAOFPEBGAPH => PPANGIEHJMC;

	[DebuggerNonUserCode]
	public uint PLLKNPKCPCJ
	{
		get
		{
			return MANCPCDANFM;
		}
		set
		{
			MANCPCDANFM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> EJFLKDHFMOO => GIDAJAMGPGG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HNANJDPJCDL => CFDBLNPIEPM;

	[DebuggerNonUserCode]
	public RepeatedField<uint> EFKJKCFCLND => ECOHIAJCKAD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> DHBLNIGEOCI => BDEPAEDGEGO;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ECJIBDKNCLH => DPKADFAECDF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LHFOJKCEGCM => OPGNNAFIEGH;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GPDGNHOKMIN => GJLDBGEFAFB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GGKDHLHNDJB => CHHGEMPJCLL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> DICPOPODGAO => MJGNEPKPIAH;

	[DebuggerNonUserCode]
	public RepeatedField<uint> IKBANHDOMBA => BAKJCHPMMIL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LLKNJAOIAFG => OMKIDEIAFGI;

	[DebuggerNonUserCode]
	public uint EGOFBLFOANK
	{
		get
		{
			return PCNJJJBHFHK;
		}
		set
		{
			PCNJJJBHFHK = value;
		}
	}

	[DebuggerNonUserCode]
	public string GCNCJMMDHHK
	{
		get
		{
			return CKPIHPEFIKC;
		}
		set
		{
			CKPIHPEFIKC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IOJIHNCEHOB => AGGBEGAHOBH;

	[DebuggerNonUserCode]
	public RepeatedField<uint> NFKFCHIMPPF => AHGJFJGFHNN;

	[DebuggerNonUserCode]
	public uint FHCAPPMPLLP
	{
		get
		{
			return ODDIILFPHGG;
		}
		set
		{
			ODDIILFPHGG = value;
		}
	}

	public uint FJLPDJOIEAI => EEKPIJAHOFK;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int CNIAKPFKFJF => MMDABBJGEAC;

	public RepeatedField<uint> JNNDEOABFFP => JAOFPEBGAPH;

	public uint JGAIGJJCBPK => PLLKNPKCPCJ;

	public MapField<uint, uint> EDKBFKIOOEP => EJFLKDHFMOO;

	public RepeatedField<uint> FKMINHHIODF => HNANJDPJCDL;

	public RepeatedField<uint> KNHOKDHCILE => EFKJKCFCLND;

	public RepeatedField<uint> KDKGKJFHDAB => DHBLNIGEOCI;

	public RepeatedField<uint> PKHBLGBCBAF => ECJIBDKNCLH;

	public RepeatedField<uint> CNKFDAPIHKK => LHFOJKCEGCM;

	public RepeatedField<uint> BKCBEIPCENO => GPDGNHOKMIN;

	public RepeatedField<uint> HMLOHCPCIIP => GGKDHLHNDJB;

	public RepeatedField<uint> LLGNJONPOHF => DICPOPODGAO;

	public RepeatedField<uint> FAKHPNKACGI => IKBANHDOMBA;

	public RepeatedField<uint> JGGPDFPGMML => LLKNJAOIAFG;

	public uint DDPNKPJEJAM => EGOFBLFOANK;

	public string KNLLDKNPEHO => GCNCJMMDHHK;

	public RepeatedField<uint> NHOKCKAHAED => IOJIHNCEHOB;

	public RepeatedField<uint> IFMLHMABBBL => NFKFCHIMPPF;

	public uint OFHFAPDPIAG => FHCAPPMPLLP;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EEKPIJAHOFK);
		}
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(MMDABBJGEAC);
		}
		PPANGIEHJMC.WriteTo(PIDKCNDGKEF, OGAHFMNKKDC);
		if (PLLKNPKCPCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PLLKNPKCPCJ);
		}
		GIDAJAMGPGG.WriteTo(PIDKCNDGKEF, PPHMBOHIBFL);
		CFDBLNPIEPM.WriteTo(PIDKCNDGKEF, GPHMEDHLOAE);
		ECOHIAJCKAD.WriteTo(PIDKCNDGKEF, JLEOFANEGKG);
		BDEPAEDGEGO.WriteTo(PIDKCNDGKEF, MOLIAGDCHEE);
		DPKADFAECDF.WriteTo(PIDKCNDGKEF, IKEALHGEIBK);
		OPGNNAFIEGH.WriteTo(PIDKCNDGKEF, BIEBDEIPBJF);
		GJLDBGEFAFB.WriteTo(PIDKCNDGKEF, MLGFBMEHLAJ);
		CHHGEMPJCLL.WriteTo(PIDKCNDGKEF, GKBNCPAOGLK);
		MJGNEPKPIAH.WriteTo(PIDKCNDGKEF, AGGCPAFNLPL);
		BAKJCHPMMIL.WriteTo(PIDKCNDGKEF, DKJCENPMPMI);
		OMKIDEIAFGI.WriteTo(PIDKCNDGKEF, OBBPBBIBNLN);
		if (EGOFBLFOANK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(EGOFBLFOANK);
		}
		if (GCNCJMMDHHK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(GCNCJMMDHHK);
		}
		AGGBEGAHOBH.WriteTo(PIDKCNDGKEF, AANLJKAOION);
		AHGJFJGFHNN.WriteTo(PIDKCNDGKEF, LJOLNLPBFGM);
		if (FHCAPPMPLLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(FHCAPPMPLLP);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LFFFNDMKMHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			PPANGIEHJMC.Add(FAGMGGJEEDO.PPANGIEHJMC);
			if (FAGMGGJEEDO.PLLKNPKCPCJ != 0)
			{
				PLLKNPKCPCJ = FAGMGGJEEDO.PLLKNPKCPCJ;
			}
			GIDAJAMGPGG.Add(FAGMGGJEEDO.GIDAJAMGPGG);
			CFDBLNPIEPM.Add(FAGMGGJEEDO.CFDBLNPIEPM);
			ECOHIAJCKAD.Add(FAGMGGJEEDO.ECOHIAJCKAD);
			BDEPAEDGEGO.Add(FAGMGGJEEDO.BDEPAEDGEGO);
			DPKADFAECDF.Add(FAGMGGJEEDO.DPKADFAECDF);
			OPGNNAFIEGH.Add(FAGMGGJEEDO.OPGNNAFIEGH);
			GJLDBGEFAFB.Add(FAGMGGJEEDO.GJLDBGEFAFB);
			CHHGEMPJCLL.Add(FAGMGGJEEDO.CHHGEMPJCLL);
			MJGNEPKPIAH.Add(FAGMGGJEEDO.MJGNEPKPIAH);
			BAKJCHPMMIL.Add(FAGMGGJEEDO.BAKJCHPMMIL);
			OMKIDEIAFGI.Add(FAGMGGJEEDO.OMKIDEIAFGI);
			if (FAGMGGJEEDO.EGOFBLFOANK != 0)
			{
				EGOFBLFOANK = FAGMGGJEEDO.EGOFBLFOANK;
			}
			if (FAGMGGJEEDO.GCNCJMMDHHK.Length != 0)
			{
				GCNCJMMDHHK = FAGMGGJEEDO.GCNCJMMDHHK;
			}
			AGGBEGAHOBH.Add(FAGMGGJEEDO.AGGBEGAHOBH);
			AHGJFJGFHNN.Add(FAGMGGJEEDO.AHGJFJGFHNN);
			if (FAGMGGJEEDO.FHCAPPMPLLP != 0)
			{
				FHCAPPMPLLP = FAGMGGJEEDO.FHCAPPMPLLP;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		num ^= PPANGIEHJMC.GetHashCode();
		if (PLLKNPKCPCJ != 0)
		{
			num ^= PLLKNPKCPCJ.GetHashCode();
		}
		num ^= EJFLKDHFMOO.GetHashCode();
		num ^= CFDBLNPIEPM.GetHashCode();
		num ^= ECOHIAJCKAD.GetHashCode();
		num ^= BDEPAEDGEGO.GetHashCode();
		num ^= DPKADFAECDF.GetHashCode();
		num ^= OPGNNAFIEGH.GetHashCode();
		num ^= GJLDBGEFAFB.GetHashCode();
		num ^= CHHGEMPJCLL.GetHashCode();
		num ^= MJGNEPKPIAH.GetHashCode();
		num ^= BAKJCHPMMIL.GetHashCode();
		num ^= OMKIDEIAFGI.GetHashCode();
		if (EGOFBLFOANK != 0)
		{
			num ^= EGOFBLFOANK.GetHashCode();
		}
		if (GCNCJMMDHHK.Length != 0)
		{
			num ^= GCNCJMMDHHK.GetHashCode();
		}
		num ^= AGGBEGAHOBH.GetHashCode();
		num ^= AHGJFJGFHNN.GetHashCode();
		if (FHCAPPMPLLP != 0)
		{
			num ^= FHCAPPMPLLP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LFFFNDMKMHG);
	}

	[DebuggerNonUserCode]
	public LFFFNDMKMHG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LFFFNDMKMHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (!PPANGIEHJMC.Equals(FAGMGGJEEDO.PPANGIEHJMC))
		{
			return false;
		}
		if (PLLKNPKCPCJ != FAGMGGJEEDO.PLLKNPKCPCJ)
		{
			return false;
		}
		if (!EJFLKDHFMOO.Equals(FAGMGGJEEDO.EJFLKDHFMOO))
		{
			return false;
		}
		if (!CFDBLNPIEPM.Equals(FAGMGGJEEDO.CFDBLNPIEPM))
		{
			return false;
		}
		if (!ECOHIAJCKAD.Equals(FAGMGGJEEDO.ECOHIAJCKAD))
		{
			return false;
		}
		if (!BDEPAEDGEGO.Equals(FAGMGGJEEDO.BDEPAEDGEGO))
		{
			return false;
		}
		if (!DPKADFAECDF.Equals(FAGMGGJEEDO.DPKADFAECDF))
		{
			return false;
		}
		if (!OPGNNAFIEGH.Equals(FAGMGGJEEDO.OPGNNAFIEGH))
		{
			return false;
		}
		if (!GJLDBGEFAFB.Equals(FAGMGGJEEDO.GJLDBGEFAFB))
		{
			return false;
		}
		if (!CHHGEMPJCLL.Equals(FAGMGGJEEDO.CHHGEMPJCLL))
		{
			return false;
		}
		if (!MJGNEPKPIAH.Equals(FAGMGGJEEDO.MJGNEPKPIAH))
		{
			return false;
		}
		if (!BAKJCHPMMIL.Equals(FAGMGGJEEDO.BAKJCHPMMIL))
		{
			return false;
		}
		if (!OMKIDEIAFGI.Equals(FAGMGGJEEDO.OMKIDEIAFGI))
		{
			return false;
		}
		if (EGOFBLFOANK != FAGMGGJEEDO.EGOFBLFOANK)
		{
			return false;
		}
		if (GCNCJMMDHHK != FAGMGGJEEDO.GCNCJMMDHHK)
		{
			return false;
		}
		if (!AGGBEGAHOBH.Equals(FAGMGGJEEDO.AGGBEGAHOBH))
		{
			return false;
		}
		if (!AHGJFJGFHNN.Equals(FAGMGGJEEDO.AHGJFJGFHNN))
		{
			return false;
		}
		if (FHCAPPMPLLP != FAGMGGJEEDO.FHCAPPMPLLP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LFFFNDMKMHG(LFFFNDMKMHG FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		PPANGIEHJMC = FAGMGGJEEDO.PPANGIEHJMC.Clone();
		MANCPCDANFM = FAGMGGJEEDO.MANCPCDANFM;
		GIDAJAMGPGG = FAGMGGJEEDO.GIDAJAMGPGG.Clone();
		CFDBLNPIEPM = FAGMGGJEEDO.CFDBLNPIEPM.Clone();
		ECOHIAJCKAD = FAGMGGJEEDO.ECOHIAJCKAD.Clone();
		BDEPAEDGEGO = FAGMGGJEEDO.BDEPAEDGEGO.Clone();
		DPKADFAECDF = FAGMGGJEEDO.DPKADFAECDF.Clone();
		OPGNNAFIEGH = FAGMGGJEEDO.OPGNNAFIEGH.Clone();
		GJLDBGEFAFB = FAGMGGJEEDO.GJLDBGEFAFB.Clone();
		CHHGEMPJCLL = FAGMGGJEEDO.CHHGEMPJCLL.Clone();
		MJGNEPKPIAH = FAGMGGJEEDO.MJGNEPKPIAH.Clone();
		BAKJCHPMMIL = FAGMGGJEEDO.BAKJCHPMMIL.Clone();
		OMKIDEIAFGI = FAGMGGJEEDO.OMKIDEIAFGI.Clone();
		PCNJJJBHFHK = FAGMGGJEEDO.PCNJJJBHFHK;
		CKPIHPEFIKC = FAGMGGJEEDO.CKPIHPEFIKC;
		AGGBEGAHOBH = FAGMGGJEEDO.AGGBEGAHOBH.Clone();
		AHGJFJGFHNN = FAGMGGJEEDO.AHGJFJGFHNN.Clone();
		ODDIILFPHGG = FAGMGGJEEDO.ODDIILFPHGG;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MMDABBJGEAC = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
			case 34u:
				PPANGIEHJMC.AddEntriesFrom(NJLELAOLJLP, OGAHFMNKKDC);
				break;
			case 40u:
				PLLKNPKCPCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				GIDAJAMGPGG.AddEntriesFrom(NJLELAOLJLP, PPHMBOHIBFL);
				break;
			case 56u:
			case 58u:
				CFDBLNPIEPM.AddEntriesFrom(NJLELAOLJLP, GPHMEDHLOAE);
				break;
			case 64u:
			case 66u:
				ECOHIAJCKAD.AddEntriesFrom(NJLELAOLJLP, JLEOFANEGKG);
				break;
			case 72u:
			case 74u:
				BDEPAEDGEGO.AddEntriesFrom(NJLELAOLJLP, MOLIAGDCHEE);
				break;
			case 80u:
			case 82u:
				DPKADFAECDF.AddEntriesFrom(NJLELAOLJLP, IKEALHGEIBK);
				break;
			case 88u:
			case 90u:
				OPGNNAFIEGH.AddEntriesFrom(NJLELAOLJLP, BIEBDEIPBJF);
				break;
			case 96u:
			case 98u:
				GJLDBGEFAFB.AddEntriesFrom(NJLELAOLJLP, MLGFBMEHLAJ);
				break;
			case 104u:
			case 106u:
				CHHGEMPJCLL.AddEntriesFrom(NJLELAOLJLP, GKBNCPAOGLK);
				break;
			case 112u:
			case 114u:
				MJGNEPKPIAH.AddEntriesFrom(NJLELAOLJLP, AGGCPAFNLPL);
				break;
			case 120u:
			case 122u:
				BAKJCHPMMIL.AddEntriesFrom(NJLELAOLJLP, DKJCENPMPMI);
				break;
			case 128u:
			case 130u:
				OMKIDEIAFGI.AddEntriesFrom(NJLELAOLJLP, OBBPBBIBNLN);
				break;
			case 136u:
				EGOFBLFOANK = NJLELAOLJLP.ReadUInt32();
				break;
			case 146u:
				GCNCJMMDHHK = NJLELAOLJLP.ReadString();
				break;
			case 152u:
			case 154u:
				AGGBEGAHOBH.AddEntriesFrom(NJLELAOLJLP, AANLJKAOION);
				break;
			case 160u:
			case 162u:
				AHGJFJGFHNN.AddEntriesFrom(NJLELAOLJLP, LJOLNLPBFGM);
				break;
			case 168u:
				FHCAPPMPLLP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
		}
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MMDABBJGEAC);
		}
		num += PPANGIEHJMC.CalculateSize(OGAHFMNKKDC);
		if (PLLKNPKCPCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLLKNPKCPCJ);
		}
		num += GIDAJAMGPGG.CalculateSize(PPHMBOHIBFL);
		num += CFDBLNPIEPM.CalculateSize(GPHMEDHLOAE);
		num += ECOHIAJCKAD.CalculateSize(JLEOFANEGKG);
		num += BDEPAEDGEGO.CalculateSize(MOLIAGDCHEE);
		num += DPKADFAECDF.CalculateSize(IKEALHGEIBK);
		num += OPGNNAFIEGH.CalculateSize(BIEBDEIPBJF);
		num += GJLDBGEFAFB.CalculateSize(MLGFBMEHLAJ);
		num += CHHGEMPJCLL.CalculateSize(GKBNCPAOGLK);
		num += MJGNEPKPIAH.CalculateSize(AGGCPAFNLPL);
		num += BAKJCHPMMIL.CalculateSize(DKJCENPMPMI);
		num += OMKIDEIAFGI.CalculateSize(OBBPBBIBNLN);
		if (EGOFBLFOANK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EGOFBLFOANK);
		}
		if (GCNCJMMDHHK.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GCNCJMMDHHK);
		}
		num += AGGBEGAHOBH.CalculateSize(AANLJKAOION);
		num += AHGJFJGFHNN.CalculateSize(LJOLNLPBFGM);
		if (FHCAPPMPLLP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FHCAPPMPLLP);
		}
		return num;
	}

	public override long GetID()
	{
		return EEKPIJAHOFK;
	}

	[DebuggerNonUserCode]
	public LFFFNDMKMHG Clone()
	{
		return new LFFFNDMKMHG(this);
	}
}
