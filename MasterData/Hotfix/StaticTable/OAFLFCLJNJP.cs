using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OAFLFCLJNJP : FNJFJGIKAEC, IMessage<OAFLFCLJNJP>, IMessage, IEquatable<OAFLFCLJNJP>, IDeepCloneable<OAFLFCLJNJP>
{
	private static readonly MessageParser<OAFLFCLJNJP> MMNJJHHIGGP = new MessageParser<OAFLFCLJNJP>(() => new OAFLFCLJNJP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DDFDBNDJAMA = 2;

	private uint AJKNLAIIMND;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int FHNMAMLAHME = 4;

	private uint KAHFAGLPLBA;

	public const int NLDJFAFDAML = 5;

	private uint ACJPLAHFFAN;

	public const int GGOECJMOCLC = 6;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DCNILFMJKJN = 7;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int BBDJJICJJPA = 8;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 9;

	private uint ILMJGEDPJPN;

	public const int KDNDIOKOEIB = 10;

	private JHCFGJPMEPJ CCBJIGCMCBH;

	public const int FNMCGLBDFLE = 11;

	private uint LJECEHADFGE;

	public const int BHFJEENIMAH = 12;

	private uint BHDNJECHABP;

	public const int PBANLOLIHBA = 13;

	private uint DDPIBCGKNPO;

	[DebuggerNonUserCode]
	public static MessageParser<OAFLFCLJNJP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyQuestReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NHGJFHDBOKM
	{
		get
		{
			return AJKNLAIIMND;
		}
		set
		{
			AJKNLAIIMND = value;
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
	public uint DBOHNGAAECE
	{
		get
		{
			return KAHFAGLPLBA;
		}
		set
		{
			KAHFAGLPLBA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FIIMALICPLC
	{
		get
		{
			return ACJPLAHFFAN;
		}
		set
		{
			ACJPLAHFFAN = value;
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
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIBOJMJBJNJ
	{
		get
		{
			return NEMJJPOCKBM;
		}
		set
		{
			NEMJJPOCKBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JANBCAGKDBA
	{
		get
		{
			return ILMJGEDPJPN;
		}
		set
		{
			ILMJGEDPJPN = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ NLDIEBOKMDP
	{
		get
		{
			return CCBJIGCMCBH;
		}
		set
		{
			CCBJIGCMCBH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OKDAGLLAMKB
	{
		get
		{
			return LJECEHADFGE;
		}
		set
		{
			LJECEHADFGE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AEPHFEFIGGM
	{
		get
		{
			return BHDNJECHABP;
		}
		set
		{
			BHDNJECHABP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LIIDPALFCAF
	{
		get
		{
			return DDPIBCGKNPO;
		}
		set
		{
			DDPIBCGKNPO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOHNNDEHHJJ => NHGJFHDBOKM;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint OAAFFIPNDOO => DBOHNGAAECE;

	public uint GNPBGCBPGNP => FIIMALICPLC;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public JHCFGJPMEPJ AGIAEBKPEIM => NLDIEBOKMDP;

	public uint KCPPDJDPNHJ => OKDAGLLAMKB;

	public uint NMILCOEHABC => AEPHFEFIGGM;

	public uint HKPKIHEIFDO => LIIDPALFCAF;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NHGJFHDBOKM != 0)
		{
			num ^= NHGJFHDBOKM.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (DBOHNGAAECE != 0)
		{
			num ^= DBOHNGAAECE.GetHashCode();
		}
		if (FIIMALICPLC != 0)
		{
			num ^= FIIMALICPLC.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (CIBOJMJBJNJ != 0)
		{
			num ^= CIBOJMJBJNJ.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		if (CCBJIGCMCBH != null)
		{
			num ^= NLDIEBOKMDP.GetHashCode();
		}
		if (OKDAGLLAMKB != 0)
		{
			num ^= OKDAGLLAMKB.GetHashCode();
		}
		if (AEPHFEFIGGM != 0)
		{
			num ^= AEPHFEFIGGM.GetHashCode();
		}
		if (LIIDPALFCAF != 0)
		{
			num ^= LIIDPALFCAF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NHGJFHDBOKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NHGJFHDBOKM);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (DBOHNGAAECE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DBOHNGAAECE);
		}
		if (FIIMALICPLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FIIMALICPLC);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (CCBJIGCMCBH != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(NLDIEBOKMDP);
		}
		if (OKDAGLLAMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(AEPHFEFIGGM);
		}
		if (LIIDPALFCAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(LIIDPALFCAF);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OAFLFCLJNJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NHGJFHDBOKM != 0)
		{
			NHGJFHDBOKM = FAGMGGJEEDO.NHGJFHDBOKM;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.DBOHNGAAECE != 0)
		{
			DBOHNGAAECE = FAGMGGJEEDO.DBOHNGAAECE;
		}
		if (FAGMGGJEEDO.FIIMALICPLC != 0)
		{
			FIIMALICPLC = FAGMGGJEEDO.FIIMALICPLC;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		if (FAGMGGJEEDO.CIBOJMJBJNJ != 0)
		{
			CIBOJMJBJNJ = FAGMGGJEEDO.CIBOJMJBJNJ;
		}
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
		if (FAGMGGJEEDO.CCBJIGCMCBH != null)
		{
			if (CCBJIGCMCBH == null)
			{
				CCBJIGCMCBH = new JHCFGJPMEPJ();
			}
			NLDIEBOKMDP.MergeFrom(FAGMGGJEEDO.NLDIEBOKMDP);
		}
		if (FAGMGGJEEDO.OKDAGLLAMKB != 0)
		{
			OKDAGLLAMKB = FAGMGGJEEDO.OKDAGLLAMKB;
		}
		if (FAGMGGJEEDO.AEPHFEFIGGM != 0)
		{
			AEPHFEFIGGM = FAGMGGJEEDO.AEPHFEFIGGM;
		}
		if (FAGMGGJEEDO.LIIDPALFCAF != 0)
		{
			LIIDPALFCAF = FAGMGGJEEDO.LIIDPALFCAF;
		}
	}

	[DebuggerNonUserCode]
	public OAFLFCLJNJP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OAFLFCLJNJP FAGMGGJEEDO)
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
		if (NHGJFHDBOKM != FAGMGGJEEDO.NHGJFHDBOKM)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (DBOHNGAAECE != FAGMGGJEEDO.DBOHNGAAECE)
		{
			return false;
		}
		if (FIIMALICPLC != FAGMGGJEEDO.FIIMALICPLC)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (CIBOJMJBJNJ != FAGMGGJEEDO.CIBOJMJBJNJ)
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (!object.Equals(NLDIEBOKMDP, FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (OKDAGLLAMKB != FAGMGGJEEDO.OKDAGLLAMKB)
		{
			return false;
		}
		if (AEPHFEFIGGM != FAGMGGJEEDO.AEPHFEFIGGM)
		{
			return false;
		}
		if (LIIDPALFCAF != FAGMGGJEEDO.LIIDPALFCAF)
		{
			return false;
		}
		return true;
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
				NHGJFHDBOKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DBOHNGAAECE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FIIMALICPLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 58u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 64u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (CCBJIGCMCBH == null)
				{
					CCBJIGCMCBH = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(CCBJIGCMCBH);
				break;
			case 88u:
				OKDAGLLAMKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				AEPHFEFIGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				LIIDPALFCAF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OAFLFCLJNJP Clone()
	{
		return new OAFLFCLJNJP(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NHGJFHDBOKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHGJFHDBOKM);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (DBOHNGAAECE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DBOHNGAAECE);
		}
		if (FIIMALICPLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FIIMALICPLC);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		if (CIBOJMJBJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (CCBJIGCMCBH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLDIEBOKMDP);
		}
		if (OKDAGLLAMKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEPHFEFIGGM);
		}
		if (LIIDPALFCAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIIDPALFCAF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OAFLFCLJNJP(OAFLFCLJNJP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AJKNLAIIMND = FAGMGGJEEDO.AJKNLAIIMND;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		KAHFAGLPLBA = FAGMGGJEEDO.KAHFAGLPLBA;
		ACJPLAHFFAN = FAGMGGJEEDO.ACJPLAHFFAN;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		NLDIEBOKMDP = ((FAGMGGJEEDO.CCBJIGCMCBH != null) ? FAGMGGJEEDO.NLDIEBOKMDP.Clone() : null);
		LJECEHADFGE = FAGMGGJEEDO.LJECEHADFGE;
		BHDNJECHABP = FAGMGGJEEDO.BHDNJECHABP;
		DDPIBCGKNPO = FAGMGGJEEDO.DDPIBCGKNPO;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OAFLFCLJNJP);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
