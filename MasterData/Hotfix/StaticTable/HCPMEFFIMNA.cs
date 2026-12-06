using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HCPMEFFIMNA : FNJFJGIKAEC, IMessage<HCPMEFFIMNA>, IMessage, IEquatable<HCPMEFFIMNA>, IDeepCloneable<HCPMEFFIMNA>
{
	private static readonly MessageParser<HCPMEFFIMNA> MMNJJHHIGGP = new MessageParser<HCPMEFFIMNA>(() => new HCPMEFFIMNA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int FDKHLMIMDFN = 3;

	private uint KNMOEHPGIFE;

	public const int GGKFBHKANLA = 4;

	private uint ANIGEPFCIAD;

	public const int LNHHBJMFPLI = 5;

	private uint MDFOPHKJDFD;

	public const int OGOIHKELGCO = 6;

	private uint ILBACOEBPKF;

	public const int KIEAIOFGEMP = 7;

	private bool JDMOGJPLHPK;

	public const int EGNKMLNEOKN = 8;

	private uint FIIEMIBNMEL;

	public const int JHMOBCBJGHO = 9;

	private string LNHPONDOCNG = "";

	public const int GMPDLIEGFOK = 10;

	private string JHEMMPCCDCO = "";

	public const int PIFOHCLBJGF = 11;

	private bool MHJJIDKKMGD;

	public const int GGOECJMOCLC = 12;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 13;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int HBGOFNHFGNK = 14;

	private string IJLNFFBALJC = "";

	[DebuggerNonUserCode]
	public static MessageParser<HCPMEFFIMNA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MFBCBGKKEDB
	{
		get
		{
			return MDFOPHKJDFD;
		}
		set
		{
			MDFOPHKJDFD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HIJPHNIMANN
	{
		get
		{
			return ILBACOEBPKF;
		}
		set
		{
			ILBACOEBPKF = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ENLOIHCPLEN
	{
		get
		{
			return JDMOGJPLHPK;
		}
		set
		{
			JDMOGJPLHPK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FCNCKMHPJIB
	{
		get
		{
			return FIIEMIBNMEL;
		}
		set
		{
			FIIEMIBNMEL = value;
		}
	}

	[DebuggerNonUserCode]
	public string GLAFBBMEFDI
	{
		get
		{
			return LNHPONDOCNG;
		}
		set
		{
			LNHPONDOCNG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MIFOPKNABKF
	{
		get
		{
			return JHEMMPCCDCO;
		}
		set
		{
			JHEMMPCCDCO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool AOJLKMGGJCD
	{
		get
		{
			return MHJJIDKKMGD;
		}
		set
		{
			MHJJIDKKMGD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint FGJNFPGFGDM => MFBCBGKKEDB;

	public uint DICIDJAFLCN => HIJPHNIMANN;

	public bool NACMEONCPAF => ENLOIHCPLEN;

	public uint LEDLCINNHFN => FCNCKMHPJIB;

	public string GEOGHOODCKP => GLAFBBMEFDI;

	public string PLOHFMIPEDO => MIFOPKNABKF;

	public bool KKPPGNAGBME => AOJLKMGGJCD;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public string HJANMMINPGN => GPCAEFFCAME;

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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MFBCBGKKEDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HIJPHNIMANN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				ENLOIHCPLEN = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				FCNCKMHPJIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				GLAFBBMEFDI = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				MIFOPKNABKF = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				AOJLKMGGJCD = NJLELAOLJLP.ReadBool();
				break;
			case 98u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 106u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 114u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HCPMEFFIMNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.MFBCBGKKEDB != 0)
		{
			MFBCBGKKEDB = FAGMGGJEEDO.MFBCBGKKEDB;
		}
		if (FAGMGGJEEDO.HIJPHNIMANN != 0)
		{
			HIJPHNIMANN = FAGMGGJEEDO.HIJPHNIMANN;
		}
		if (FAGMGGJEEDO.ENLOIHCPLEN)
		{
			ENLOIHCPLEN = FAGMGGJEEDO.ENLOIHCPLEN;
		}
		if (FAGMGGJEEDO.FCNCKMHPJIB != 0)
		{
			FCNCKMHPJIB = FAGMGGJEEDO.FCNCKMHPJIB;
		}
		if (FAGMGGJEEDO.GLAFBBMEFDI.Length != 0)
		{
			GLAFBBMEFDI = FAGMGGJEEDO.GLAFBBMEFDI;
		}
		if (FAGMGGJEEDO.MIFOPKNABKF.Length != 0)
		{
			MIFOPKNABKF = FAGMGGJEEDO.MIFOPKNABKF;
		}
		if (FAGMGGJEEDO.AOJLKMGGJCD)
		{
			AOJLKMGGJCD = FAGMGGJEEDO.AOJLKMGGJCD;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HCPMEFFIMNA FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (MFBCBGKKEDB != FAGMGGJEEDO.MFBCBGKKEDB)
		{
			return false;
		}
		if (HIJPHNIMANN != FAGMGGJEEDO.HIJPHNIMANN)
		{
			return false;
		}
		if (ENLOIHCPLEN != FAGMGGJEEDO.ENLOIHCPLEN)
		{
			return false;
		}
		if (FCNCKMHPJIB != FAGMGGJEEDO.FCNCKMHPJIB)
		{
			return false;
		}
		if (GLAFBBMEFDI != FAGMGGJEEDO.GLAFBBMEFDI)
		{
			return false;
		}
		if (MIFOPKNABKF != FAGMGGJEEDO.MIFOPKNABKF)
		{
			return false;
		}
		if (AOJLKMGGJCD != FAGMGGJEEDO.AOJLKMGGJCD)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (MFBCBGKKEDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFBCBGKKEDB);
		}
		if (HIJPHNIMANN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HIJPHNIMANN);
		}
		if (ENLOIHCPLEN)
		{
			num += 2;
		}
		if (FCNCKMHPJIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FCNCKMHPJIB);
		}
		if (GLAFBBMEFDI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GLAFBBMEFDI);
		}
		if (MIFOPKNABKF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MIFOPKNABKF);
		}
		if (AOJLKMGGJCD)
		{
			num += 2;
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCPMEFFIMNA);
	}

	[DebuggerNonUserCode]
	public HCPMEFFIMNA(HCPMEFFIMNA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		MDFOPHKJDFD = FAGMGGJEEDO.MDFOPHKJDFD;
		ILBACOEBPKF = FAGMGGJEEDO.ILBACOEBPKF;
		JDMOGJPLHPK = FAGMGGJEEDO.JDMOGJPLHPK;
		FIIEMIBNMEL = FAGMGGJEEDO.FIIEMIBNMEL;
		LNHPONDOCNG = FAGMGGJEEDO.LNHPONDOCNG;
		JHEMMPCCDCO = FAGMGGJEEDO.JHEMMPCCDCO;
		MHJJIDKKMGD = FAGMGGJEEDO.MHJJIDKKMGD;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (MFBCBGKKEDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MFBCBGKKEDB);
		}
		if (HIJPHNIMANN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HIJPHNIMANN);
		}
		if (ENLOIHCPLEN)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(ENLOIHCPLEN);
		}
		if (FCNCKMHPJIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FCNCKMHPJIB);
		}
		if (GLAFBBMEFDI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(GLAFBBMEFDI);
		}
		if (MIFOPKNABKF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(MIFOPKNABKF);
		}
		if (AOJLKMGGJCD)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(AOJLKMGGJCD);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (MFBCBGKKEDB != 0)
		{
			num ^= MFBCBGKKEDB.GetHashCode();
		}
		if (HIJPHNIMANN != 0)
		{
			num ^= HIJPHNIMANN.GetHashCode();
		}
		if (ENLOIHCPLEN)
		{
			num ^= ENLOIHCPLEN.GetHashCode();
		}
		if (FCNCKMHPJIB != 0)
		{
			num ^= FCNCKMHPJIB.GetHashCode();
		}
		if (GLAFBBMEFDI.Length != 0)
		{
			num ^= GLAFBBMEFDI.GetHashCode();
		}
		if (MIFOPKNABKF.Length != 0)
		{
			num ^= MIFOPKNABKF.GetHashCode();
		}
		if (AOJLKMGGJCD)
		{
			num ^= AOJLKMGGJCD.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HCPMEFFIMNA()
	{
	}

	[DebuggerNonUserCode]
	public HCPMEFFIMNA Clone()
	{
		return new HCPMEFFIMNA(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
