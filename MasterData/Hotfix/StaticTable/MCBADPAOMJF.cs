using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MCBADPAOMJF : FNJFJGIKAEC, IMessage<MCBADPAOMJF>, IMessage, IEquatable<MCBADPAOMJF>, IDeepCloneable<MCBADPAOMJF>
{
	private static readonly MessageParser<MCBADPAOMJF> MMNJJHHIGGP = new MessageParser<MCBADPAOMJF>(() => new MCBADPAOMJF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CJNAAJNBDDD = 2;

	private uint NIIEPDKCAGH;

	public const int EJIMHDNNMAO = 3;

	private string GBOMDNAMCCN = "";

	public const int GKGPGBAEEKM = 4;

	private string GOGFHGBANKK = "";

	public const int KMAKAKNNBGO = 5;

	private long KNPFAOHHINF;

	public const int IAPCBKHGMBB = 6;

	private uint IFOJIMDNEAD;

	public const int LJOJCCCKHDB = 7;

	private JPKBLHJDOAI COPMKJPEAEH;

	public const int ACCHOFIHLDA = 8;

	private string BPNLGCBFGOG = "";

	public const int GFFABINJJOO = 9;

	private uint PLBFDACJKHP;

	public const int FBFMJHACDDL = 10;

	private uint BEIKFNOFONJ;

	public const int HJDNKEPKHHH = 11;

	private uint PPJFKPJODJB;

	[DebuggerNonUserCode]
	public static MessageParser<MCBADPAOMJF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2LevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JIIEFKICIIB
	{
		get
		{
			return NIIEPDKCAGH;
		}
		set
		{
			NIIEPDKCAGH = value;
		}
	}

	[DebuggerNonUserCode]
	public string KJHOMJHDLOH
	{
		get
		{
			return GBOMDNAMCCN;
		}
		set
		{
			GBOMDNAMCCN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DNOFEBHAPJJ
	{
		get
		{
			return GOGFHGBANKK;
		}
		set
		{
			GOGFHGBANKK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long NHEFOGMFOAM
	{
		get
		{
			return KNPFAOHHINF;
		}
		set
		{
			KNPFAOHHINF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CHGBBMFBFFN
	{
		get
		{
			return IFOJIMDNEAD;
		}
		set
		{
			IFOJIMDNEAD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOMHFEJGMIF
	{
		get
		{
			return COPMKJPEAEH;
		}
		set
		{
			COPMKJPEAEH = value;
		}
	}

	[DebuggerNonUserCode]
	public string MCEBPNLCKDA
	{
		get
		{
			return BPNLGCBFGOG;
		}
		set
		{
			BPNLGCBFGOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DIEHIJGCDJD
	{
		get
		{
			return PLBFDACJKHP;
		}
		set
		{
			PLBFDACJKHP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DPFKLJOGLIF
	{
		get
		{
			return BEIKFNOFONJ;
		}
		set
		{
			BEIKFNOFONJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NNOABMEPPBB
	{
		get
		{
			return PPJFKPJODJB;
		}
		set
		{
			PPJFKPJODJB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FIFDALEFCLO => JIIEFKICIIB;

	public string FAJOABKODDO => KJHOMJHDLOH;

	public string ONLDCJENKJK => DNOFEBHAPJJ;

	public long BJOBIOMLHOD => NHEFOGMFOAM;

	public uint IFAGECONKEA => CHGBBMFBFFN;

	public JPKBLHJDOAI KFJCBOOLFIP => MOMHFEJGMIF;

	public string KBDANJBLDEE => MCEBPNLCKDA;

	public uint LNOPKIOKCKE => DIEHIJGCDJD;

	public uint LAOALHEMACB => DPFKLJOGLIF;

	public uint INNJPDAGFLN => NNOABMEPPBB;

	[DebuggerNonUserCode]
	public MCBADPAOMJF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MCBADPAOMJF FAGMGGJEEDO)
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
		if (JIIEFKICIIB != FAGMGGJEEDO.JIIEFKICIIB)
		{
			return false;
		}
		if (KJHOMJHDLOH != FAGMGGJEEDO.KJHOMJHDLOH)
		{
			return false;
		}
		if (DNOFEBHAPJJ != FAGMGGJEEDO.DNOFEBHAPJJ)
		{
			return false;
		}
		if (NHEFOGMFOAM != FAGMGGJEEDO.NHEFOGMFOAM)
		{
			return false;
		}
		if (CHGBBMFBFFN != FAGMGGJEEDO.CHGBBMFBFFN)
		{
			return false;
		}
		if (!object.Equals(MOMHFEJGMIF, FAGMGGJEEDO.MOMHFEJGMIF))
		{
			return false;
		}
		if (MCEBPNLCKDA != FAGMGGJEEDO.MCEBPNLCKDA)
		{
			return false;
		}
		if (DIEHIJGCDJD != FAGMGGJEEDO.DIEHIJGCDJD)
		{
			return false;
		}
		if (DPFKLJOGLIF != FAGMGGJEEDO.DPFKLJOGLIF)
		{
			return false;
		}
		if (NNOABMEPPBB != FAGMGGJEEDO.NNOABMEPPBB)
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
	public void MergeFrom(MCBADPAOMJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.JIIEFKICIIB != 0)
		{
			JIIEFKICIIB = FAGMGGJEEDO.JIIEFKICIIB;
		}
		if (FAGMGGJEEDO.KJHOMJHDLOH.Length != 0)
		{
			KJHOMJHDLOH = FAGMGGJEEDO.KJHOMJHDLOH;
		}
		if (FAGMGGJEEDO.DNOFEBHAPJJ.Length != 0)
		{
			DNOFEBHAPJJ = FAGMGGJEEDO.DNOFEBHAPJJ;
		}
		if (FAGMGGJEEDO.NHEFOGMFOAM != 0L)
		{
			NHEFOGMFOAM = FAGMGGJEEDO.NHEFOGMFOAM;
		}
		if (FAGMGGJEEDO.CHGBBMFBFFN != 0)
		{
			CHGBBMFBFFN = FAGMGGJEEDO.CHGBBMFBFFN;
		}
		if (FAGMGGJEEDO.COPMKJPEAEH != null)
		{
			if (COPMKJPEAEH == null)
			{
				COPMKJPEAEH = new JPKBLHJDOAI();
			}
			MOMHFEJGMIF.MergeFrom(FAGMGGJEEDO.MOMHFEJGMIF);
		}
		if (FAGMGGJEEDO.MCEBPNLCKDA.Length != 0)
		{
			MCEBPNLCKDA = FAGMGGJEEDO.MCEBPNLCKDA;
		}
		if (FAGMGGJEEDO.DIEHIJGCDJD != 0)
		{
			DIEHIJGCDJD = FAGMGGJEEDO.DIEHIJGCDJD;
		}
		if (FAGMGGJEEDO.DPFKLJOGLIF != 0)
		{
			DPFKLJOGLIF = FAGMGGJEEDO.DPFKLJOGLIF;
		}
		if (FAGMGGJEEDO.NNOABMEPPBB != 0)
		{
			NNOABMEPPBB = FAGMGGJEEDO.NNOABMEPPBB;
		}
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JIIEFKICIIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				KJHOMJHDLOH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				DNOFEBHAPJJ = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				NHEFOGMFOAM = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				CHGBBMFBFFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (COPMKJPEAEH == null)
				{
					COPMKJPEAEH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(COPMKJPEAEH);
				break;
			case 66u:
				MCEBPNLCKDA = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				DIEHIJGCDJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				DPFKLJOGLIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				NNOABMEPPBB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MCBADPAOMJF);
	}

	[DebuggerNonUserCode]
	public MCBADPAOMJF Clone()
	{
		return new MCBADPAOMJF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JIIEFKICIIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JIIEFKICIIB);
		}
		if (KJHOMJHDLOH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(KJHOMJHDLOH);
		}
		if (DNOFEBHAPJJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DNOFEBHAPJJ);
		}
		if (NHEFOGMFOAM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(NHEFOGMFOAM);
		}
		if (CHGBBMFBFFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CHGBBMFBFFN);
		}
		if (COPMKJPEAEH != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(MOMHFEJGMIF);
		}
		if (MCEBPNLCKDA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(MCEBPNLCKDA);
		}
		if (DIEHIJGCDJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DIEHIJGCDJD);
		}
		if (DPFKLJOGLIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(DPFKLJOGLIF);
		}
		if (NNOABMEPPBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(NNOABMEPPBB);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JIIEFKICIIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIIEFKICIIB);
		}
		if (KJHOMJHDLOH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KJHOMJHDLOH);
		}
		if (DNOFEBHAPJJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DNOFEBHAPJJ);
		}
		if (NHEFOGMFOAM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NHEFOGMFOAM);
		}
		if (CHGBBMFBFFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CHGBBMFBFFN);
		}
		if (COPMKJPEAEH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOMHFEJGMIF);
		}
		if (MCEBPNLCKDA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MCEBPNLCKDA);
		}
		if (DIEHIJGCDJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIEHIJGCDJD);
		}
		if (DPFKLJOGLIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPFKLJOGLIF);
		}
		if (NNOABMEPPBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NNOABMEPPBB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JIIEFKICIIB != 0)
		{
			num ^= JIIEFKICIIB.GetHashCode();
		}
		if (KJHOMJHDLOH.Length != 0)
		{
			num ^= KJHOMJHDLOH.GetHashCode();
		}
		if (DNOFEBHAPJJ.Length != 0)
		{
			num ^= DNOFEBHAPJJ.GetHashCode();
		}
		if (NHEFOGMFOAM != 0L)
		{
			num ^= NHEFOGMFOAM.GetHashCode();
		}
		if (CHGBBMFBFFN != 0)
		{
			num ^= CHGBBMFBFFN.GetHashCode();
		}
		if (COPMKJPEAEH != null)
		{
			num ^= MOMHFEJGMIF.GetHashCode();
		}
		if (MCEBPNLCKDA.Length != 0)
		{
			num ^= MCEBPNLCKDA.GetHashCode();
		}
		if (DIEHIJGCDJD != 0)
		{
			num ^= DIEHIJGCDJD.GetHashCode();
		}
		if (DPFKLJOGLIF != 0)
		{
			num ^= DPFKLJOGLIF.GetHashCode();
		}
		if (NNOABMEPPBB != 0)
		{
			num ^= NNOABMEPPBB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MCBADPAOMJF(MCBADPAOMJF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NIIEPDKCAGH = FAGMGGJEEDO.NIIEPDKCAGH;
		GBOMDNAMCCN = FAGMGGJEEDO.GBOMDNAMCCN;
		GOGFHGBANKK = FAGMGGJEEDO.GOGFHGBANKK;
		KNPFAOHHINF = FAGMGGJEEDO.KNPFAOHHINF;
		IFOJIMDNEAD = FAGMGGJEEDO.IFOJIMDNEAD;
		MOMHFEJGMIF = ((FAGMGGJEEDO.COPMKJPEAEH != null) ? FAGMGGJEEDO.MOMHFEJGMIF.Clone() : null);
		BPNLGCBFGOG = FAGMGGJEEDO.BPNLGCBFGOG;
		PLBFDACJKHP = FAGMGGJEEDO.PLBFDACJKHP;
		BEIKFNOFONJ = FAGMGGJEEDO.BEIKFNOFONJ;
		PPJFKPJODJB = FAGMGGJEEDO.PPJFKPJODJB;
	}
}
