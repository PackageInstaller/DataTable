using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JCCPKIKHAMA : FNJFJGIKAEC, IMessage<JCCPKIKHAMA>, IMessage, IEquatable<JCCPKIKHAMA>, IDeepCloneable<JCCPKIKHAMA>
{
	private static readonly MessageParser<JCCPKIKHAMA> MMNJJHHIGGP = new MessageParser<JCCPKIKHAMA>(() => new JCCPKIKHAMA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BLPPDHPMEJL = 2;

	private uint NKAODHBHBOJ;

	public const int PLLCHPNEMBG = 3;

	private uint HCGLGGAJMLE;

	public const int GHOIJDBOJIN = 4;

	private uint AHFPJMODBEB;

	public const int EMHNLJMLCAD = 5;

	private uint HGAPACCMMAA;

	public const int BGJPJHADBOH = 6;

	private uint HPNGHLCDGGB;

	public const int OJNEGPEANNP = 7;

	private uint OIGNOAHMNMN;

	public const int EAMLNBMKEIF = 8;

	private uint KCNJJLBFHGN;

	public const int FJHHEIHGLFI = 9;

	private uint IIKAIGIKDBJ;

	public const int KMCBENENBFI = 10;

	private uint AOONDLLMBGE;

	public const int JMGFHIPCKFL = 11;

	private uint MJFCJFFDAFD;

	public const int ADGBLCKHIAJ = 12;

	private uint FGNFHADMKON;

	[DebuggerNonUserCode]
	public static MessageParser<JCCPKIKHAMA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackTimeConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EFKFKDBPGOI
	{
		get
		{
			return NKAODHBHBOJ;
		}
		set
		{
			NKAODHBHBOJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GFHAIGNPKOP
	{
		get
		{
			return HCGLGGAJMLE;
		}
		set
		{
			HCGLGGAJMLE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GMGBFNBIPIE
	{
		get
		{
			return AHFPJMODBEB;
		}
		set
		{
			AHFPJMODBEB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DCHHBJBFKKI
	{
		get
		{
			return HGAPACCMMAA;
		}
		set
		{
			HGAPACCMMAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EOGBEMCADBA
	{
		get
		{
			return HPNGHLCDGGB;
		}
		set
		{
			HPNGHLCDGGB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KFGKFADHLEO
	{
		get
		{
			return OIGNOAHMNMN;
		}
		set
		{
			OIGNOAHMNMN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HMCFPAEPMLD
	{
		get
		{
			return KCNJJLBFHGN;
		}
		set
		{
			KCNJJLBFHGN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DNANDIFFHLN
	{
		get
		{
			return IIKAIGIKDBJ;
		}
		set
		{
			IIKAIGIKDBJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MBIEBONLMPI
	{
		get
		{
			return AOONDLLMBGE;
		}
		set
		{
			AOONDLLMBGE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BGBBOFBCGFC
	{
		get
		{
			return MJFCJFFDAFD;
		}
		set
		{
			MJFCJFFDAFD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AIOKFGBCGGA
	{
		get
		{
			return FGNFHADMKON;
		}
		set
		{
			FGNFHADMKON = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MENJPGCBDMH => EFKFKDBPGOI;

	public uint NPBMBALMNBF => GFHAIGNPKOP;

	public uint NHMIPMGNPEJ => GMGBFNBIPIE;

	public uint OPGPHDGENIP => DCHHBJBFKKI;

	public uint LEENCBDIBHB => EOGBEMCADBA;

	public uint OECOGKDOEPI => KFGKFADHLEO;

	public uint HHGPDGBLLDD => HMCFPAEPMLD;

	public uint BIHIMCJHPMB => DNANDIFFHLN;

	public uint NGMODGBPMLO => MBIEBONLMPI;

	public uint IEPFIONKBDG => BGBBOFBCGFC;

	public uint DAIAGIBFOMH => AIOKFGBCGGA;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JCCPKIKHAMA);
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
				EFKFKDBPGOI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GFHAIGNPKOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GMGBFNBIPIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DCHHBJBFKKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				EOGBEMCADBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KFGKFADHLEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HMCFPAEPMLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				DNANDIFFHLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				MBIEBONLMPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				BGBBOFBCGFC = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				AIOKFGBCGGA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JCCPKIKHAMA FAGMGGJEEDO)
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
		if (EFKFKDBPGOI != FAGMGGJEEDO.EFKFKDBPGOI)
		{
			return false;
		}
		if (GFHAIGNPKOP != FAGMGGJEEDO.GFHAIGNPKOP)
		{
			return false;
		}
		if (GMGBFNBIPIE != FAGMGGJEEDO.GMGBFNBIPIE)
		{
			return false;
		}
		if (DCHHBJBFKKI != FAGMGGJEEDO.DCHHBJBFKKI)
		{
			return false;
		}
		if (EOGBEMCADBA != FAGMGGJEEDO.EOGBEMCADBA)
		{
			return false;
		}
		if (KFGKFADHLEO != FAGMGGJEEDO.KFGKFADHLEO)
		{
			return false;
		}
		if (HMCFPAEPMLD != FAGMGGJEEDO.HMCFPAEPMLD)
		{
			return false;
		}
		if (DNANDIFFHLN != FAGMGGJEEDO.DNANDIFFHLN)
		{
			return false;
		}
		if (MBIEBONLMPI != FAGMGGJEEDO.MBIEBONLMPI)
		{
			return false;
		}
		if (BGBBOFBCGFC != FAGMGGJEEDO.BGBBOFBCGFC)
		{
			return false;
		}
		if (AIOKFGBCGGA != FAGMGGJEEDO.AIOKFGBCGGA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JCCPKIKHAMA Clone()
	{
		return new JCCPKIKHAMA(this);
	}

	[DebuggerNonUserCode]
	public JCCPKIKHAMA()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EFKFKDBPGOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EFKFKDBPGOI);
		}
		if (GFHAIGNPKOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GFHAIGNPKOP);
		}
		if (GMGBFNBIPIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMGBFNBIPIE);
		}
		if (DCHHBJBFKKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCHHBJBFKKI);
		}
		if (EOGBEMCADBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EOGBEMCADBA);
		}
		if (KFGKFADHLEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KFGKFADHLEO);
		}
		if (HMCFPAEPMLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMCFPAEPMLD);
		}
		if (DNANDIFFHLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNANDIFFHLN);
		}
		if (MBIEBONLMPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBIEBONLMPI);
		}
		if (BGBBOFBCGFC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BGBBOFBCGFC);
		}
		if (AIOKFGBCGGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AIOKFGBCGGA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EFKFKDBPGOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EFKFKDBPGOI);
		}
		if (GFHAIGNPKOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GFHAIGNPKOP);
		}
		if (GMGBFNBIPIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GMGBFNBIPIE);
		}
		if (DCHHBJBFKKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DCHHBJBFKKI);
		}
		if (EOGBEMCADBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(EOGBEMCADBA);
		}
		if (KFGKFADHLEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KFGKFADHLEO);
		}
		if (HMCFPAEPMLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HMCFPAEPMLD);
		}
		if (DNANDIFFHLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DNANDIFFHLN);
		}
		if (MBIEBONLMPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(MBIEBONLMPI);
		}
		if (BGBBOFBCGFC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(BGBBOFBCGFC);
		}
		if (AIOKFGBCGGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(AIOKFGBCGGA);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JCCPKIKHAMA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.EFKFKDBPGOI != 0)
			{
				EFKFKDBPGOI = FAGMGGJEEDO.EFKFKDBPGOI;
			}
			if (FAGMGGJEEDO.GFHAIGNPKOP != 0)
			{
				GFHAIGNPKOP = FAGMGGJEEDO.GFHAIGNPKOP;
			}
			if (FAGMGGJEEDO.GMGBFNBIPIE != 0)
			{
				GMGBFNBIPIE = FAGMGGJEEDO.GMGBFNBIPIE;
			}
			if (FAGMGGJEEDO.DCHHBJBFKKI != 0)
			{
				DCHHBJBFKKI = FAGMGGJEEDO.DCHHBJBFKKI;
			}
			if (FAGMGGJEEDO.EOGBEMCADBA != 0)
			{
				EOGBEMCADBA = FAGMGGJEEDO.EOGBEMCADBA;
			}
			if (FAGMGGJEEDO.KFGKFADHLEO != 0)
			{
				KFGKFADHLEO = FAGMGGJEEDO.KFGKFADHLEO;
			}
			if (FAGMGGJEEDO.HMCFPAEPMLD != 0)
			{
				HMCFPAEPMLD = FAGMGGJEEDO.HMCFPAEPMLD;
			}
			if (FAGMGGJEEDO.DNANDIFFHLN != 0)
			{
				DNANDIFFHLN = FAGMGGJEEDO.DNANDIFFHLN;
			}
			if (FAGMGGJEEDO.MBIEBONLMPI != 0)
			{
				MBIEBONLMPI = FAGMGGJEEDO.MBIEBONLMPI;
			}
			if (FAGMGGJEEDO.BGBBOFBCGFC != 0)
			{
				BGBBOFBCGFC = FAGMGGJEEDO.BGBBOFBCGFC;
			}
			if (FAGMGGJEEDO.AIOKFGBCGGA != 0)
			{
				AIOKFGBCGGA = FAGMGGJEEDO.AIOKFGBCGGA;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (EFKFKDBPGOI != 0)
		{
			num ^= EFKFKDBPGOI.GetHashCode();
		}
		if (GFHAIGNPKOP != 0)
		{
			num ^= GFHAIGNPKOP.GetHashCode();
		}
		if (GMGBFNBIPIE != 0)
		{
			num ^= GMGBFNBIPIE.GetHashCode();
		}
		if (DCHHBJBFKKI != 0)
		{
			num ^= DCHHBJBFKKI.GetHashCode();
		}
		if (EOGBEMCADBA != 0)
		{
			num ^= EOGBEMCADBA.GetHashCode();
		}
		if (KFGKFADHLEO != 0)
		{
			num ^= KFGKFADHLEO.GetHashCode();
		}
		if (HMCFPAEPMLD != 0)
		{
			num ^= HMCFPAEPMLD.GetHashCode();
		}
		if (DNANDIFFHLN != 0)
		{
			num ^= DNANDIFFHLN.GetHashCode();
		}
		if (MBIEBONLMPI != 0)
		{
			num ^= MBIEBONLMPI.GetHashCode();
		}
		if (BGBBOFBCGFC != 0)
		{
			num ^= BGBBOFBCGFC.GetHashCode();
		}
		if (AIOKFGBCGGA != 0)
		{
			num ^= AIOKFGBCGGA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JCCPKIKHAMA(JCCPKIKHAMA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NKAODHBHBOJ = FAGMGGJEEDO.NKAODHBHBOJ;
		HCGLGGAJMLE = FAGMGGJEEDO.HCGLGGAJMLE;
		AHFPJMODBEB = FAGMGGJEEDO.AHFPJMODBEB;
		HGAPACCMMAA = FAGMGGJEEDO.HGAPACCMMAA;
		HPNGHLCDGGB = FAGMGGJEEDO.HPNGHLCDGGB;
		OIGNOAHMNMN = FAGMGGJEEDO.OIGNOAHMNMN;
		KCNJJLBFHGN = FAGMGGJEEDO.KCNJJLBFHGN;
		IIKAIGIKDBJ = FAGMGGJEEDO.IIKAIGIKDBJ;
		AOONDLLMBGE = FAGMGGJEEDO.AOONDLLMBGE;
		MJFCJFFDAFD = FAGMGGJEEDO.MJFCJFFDAFD;
		FGNFHADMKON = FAGMGGJEEDO.FGNFHADMKON;
	}
}
