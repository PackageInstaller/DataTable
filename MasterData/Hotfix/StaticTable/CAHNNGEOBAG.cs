using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CAHNNGEOBAG : FNJFJGIKAEC, IMessage<CAHNNGEOBAG>, IMessage, IEquatable<CAHNNGEOBAG>, IDeepCloneable<CAHNNGEOBAG>
{
	private static readonly MessageParser<CAHNNGEOBAG> MMNJJHHIGGP = new MessageParser<CAHNNGEOBAG>(() => new CAHNNGEOBAG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HFNEDOLDPOE = 3;

	private uint JCJCNHJNLHA;

	public const int MJOJOCCODOF = 4;

	private uint OKCIGEFNANL;

	public const int HENJAFOHCIP = 5;

	private uint ONFJNAEINCD;

	public const int GHNLIAKHGBK = 6;

	private uint JHMOHIAAFDO;

	public const int FBKOHKGKMJI = 7;

	private uint MNEBHOFPEKM;

	public const int BLBKAHFHJHI = 8;

	private uint EEOOGLDPHBC;

	public const int KDNDIOKOEIB = 9;

	private uint CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public static MessageParser<CAHNNGEOBAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessStoryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MKFKIGOPDGB
	{
		get
		{
			return OKCIGEFNANL;
		}
		set
		{
			OKCIGEFNANL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FAKLGFMHKMI
	{
		get
		{
			return ONFJNAEINCD;
		}
		set
		{
			ONFJNAEINCD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ICANGPPIFMF
	{
		get
		{
			return JHMOHIAAFDO;
		}
		set
		{
			JHMOHIAAFDO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DNHHBFJGPGP
	{
		get
		{
			return MNEBHOFPEKM;
		}
		set
		{
			MNEBHOFPEKM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LFHLCGLLFFK
	{
		get
		{
			return EEOOGLDPHBC;
		}
		set
		{
			EEOOGLDPHBC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLDIEBOKMDP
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint FGFDEEDIBAO => MKFKIGOPDGB;

	public uint FHGHOBHELNK => FAKLGFMHKMI;

	public uint FJMIGGHJDHN => ICANGPPIFMF;

	public uint APMOPAIPEEP => DNHHBFJGPGP;

	public uint JDBMGCFJKPC => LFHLCGLLFFK;

	public uint AGIAEBKPEIM => NLDIEBOKMDP;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (MKFKIGOPDGB != 0)
		{
			num ^= MKFKIGOPDGB.GetHashCode();
		}
		if (FAKLGFMHKMI != 0)
		{
			num ^= FAKLGFMHKMI.GetHashCode();
		}
		if (ICANGPPIFMF != 0)
		{
			num ^= ICANGPPIFMF.GetHashCode();
		}
		if (DNHHBFJGPGP != 0)
		{
			num ^= DNHHBFJGPGP.GetHashCode();
		}
		if (LFHLCGLLFFK != 0)
		{
			num ^= LFHLCGLLFFK.GetHashCode();
		}
		if (NLDIEBOKMDP != 0)
		{
			num ^= NLDIEBOKMDP.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CAHNNGEOBAG Clone()
	{
		return new CAHNNGEOBAG(this);
	}

	[DebuggerNonUserCode]
	public CAHNNGEOBAG(CAHNNGEOBAG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		OKCIGEFNANL = FAGMGGJEEDO.OKCIGEFNANL;
		ONFJNAEINCD = FAGMGGJEEDO.ONFJNAEINCD;
		JHMOHIAAFDO = FAGMGGJEEDO.JHMOHIAAFDO;
		MNEBHOFPEKM = FAGMGGJEEDO.MNEBHOFPEKM;
		EEOOGLDPHBC = FAGMGGJEEDO.EEOOGLDPHBC;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (MKFKIGOPDGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKFKIGOPDGB);
		}
		if (FAKLGFMHKMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FAKLGFMHKMI);
		}
		if (ICANGPPIFMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICANGPPIFMF);
		}
		if (DNHHBFJGPGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNHHBFJGPGP);
		}
		if (LFHLCGLLFFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LFHLCGLLFFK);
		}
		if (NLDIEBOKMDP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLDIEBOKMDP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CAHNNGEOBAG);
	}

	[DebuggerNonUserCode]
	public bool Equals(CAHNNGEOBAG FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (MKFKIGOPDGB != FAGMGGJEEDO.MKFKIGOPDGB)
		{
			return false;
		}
		if (FAKLGFMHKMI != FAGMGGJEEDO.FAKLGFMHKMI)
		{
			return false;
		}
		if (ICANGPPIFMF != FAGMGGJEEDO.ICANGPPIFMF)
		{
			return false;
		}
		if (DNHHBFJGPGP != FAGMGGJEEDO.DNHHBFJGPGP)
		{
			return false;
		}
		if (LFHLCGLLFFK != FAGMGGJEEDO.LFHLCGLLFFK)
		{
			return false;
		}
		if (NLDIEBOKMDP != FAGMGGJEEDO.NLDIEBOKMDP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public CAHNNGEOBAG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CAHNNGEOBAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.MKFKIGOPDGB != 0)
		{
			MKFKIGOPDGB = FAGMGGJEEDO.MKFKIGOPDGB;
		}
		if (FAGMGGJEEDO.FAKLGFMHKMI != 0)
		{
			FAKLGFMHKMI = FAGMGGJEEDO.FAKLGFMHKMI;
		}
		if (FAGMGGJEEDO.ICANGPPIFMF != 0)
		{
			ICANGPPIFMF = FAGMGGJEEDO.ICANGPPIFMF;
		}
		if (FAGMGGJEEDO.DNHHBFJGPGP != 0)
		{
			DNHHBFJGPGP = FAGMGGJEEDO.DNHHBFJGPGP;
		}
		if (FAGMGGJEEDO.LFHLCGLLFFK != 0)
		{
			LFHLCGLLFFK = FAGMGGJEEDO.LFHLCGLLFFK;
		}
		if (FAGMGGJEEDO.NLDIEBOKMDP != 0)
		{
			NLDIEBOKMDP = FAGMGGJEEDO.NLDIEBOKMDP;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (MKFKIGOPDGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MKFKIGOPDGB);
		}
		if (FAKLGFMHKMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FAKLGFMHKMI);
		}
		if (ICANGPPIFMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ICANGPPIFMF);
		}
		if (DNHHBFJGPGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(DNHHBFJGPGP);
		}
		if (LFHLCGLLFFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LFHLCGLLFFK);
		}
		if (NLDIEBOKMDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NLDIEBOKMDP);
		}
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MKFKIGOPDGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FAKLGFMHKMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ICANGPPIFMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				DNHHBFJGPGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				LFHLCGLLFFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				NLDIEBOKMDP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
