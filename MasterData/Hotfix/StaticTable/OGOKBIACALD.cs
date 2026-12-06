using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OGOKBIACALD : FNJFJGIKAEC, IMessage<OGOKBIACALD>, IMessage, IEquatable<OGOKBIACALD>, IDeepCloneable<OGOKBIACALD>, OCKHJIPBLAO
{
	private static readonly MessageParser<OGOKBIACALD> MMNJJHHIGGP = new MessageParser<OGOKBIACALD>(() => new OGOKBIACALD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PLEIOGBPICB = 2;

	private static readonly FieldCodec<string> CJPIGCLNCCI = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> FKOOLLFLEJH = new RepeatedField<string>();

	public const int IOMNJEMHHCL = 3;

	private static readonly FieldCodec<int> CMHHENGGHJL = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> OHIOGICMEBD = new RepeatedField<int>();

	public const int PNHODIBMPCD = 4;

	private static readonly FieldCodec<int> KFMDPDCNJFP = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> LOLCKHBOKII = new RepeatedField<int>();

	public const int LPDHIFCOGEK = 5;

	private string EPJMCEGAHLP = "";

	public const int AJJJAFBCGFF = 6;

	private static readonly FieldCodec<int> DDCKCEGMOBC = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> MKJDMMJALHC = new RepeatedField<int>();

	public const int JKPAIBONAIG = 7;

	private int NEHELGGCCIJ;

	public const int EDGGBGBDCEA = 8;

	private int BIDJADIKGOF;

	public const int OBBGACJFDMG = 9;

	private bool BONNHPKKJLF;

	public const int AJAGHLDNPLG = 10;

	private int ALJBDHNFFGO;

	public const int BKPHAALJOFC = 11;

	private string IGGBKGIDJLC = "";

	public const int IDJCAJFCGLF = 12;

	private string AEEBCDBPAAM = "";

	public int FPMIPIBBFLO;

	[DebuggerNonUserCode]
	public static MessageParser<OGOKBIACALD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleSkillAnimControlReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<string> KPONKBGEMJF => FKOOLLFLEJH;

	[DebuggerNonUserCode]
	public RepeatedField<int> PGCPEMEDFHF => OHIOGICMEBD;

	[DebuggerNonUserCode]
	public RepeatedField<int> PLEPADBKBKC => LOLCKHBOKII;

	[DebuggerNonUserCode]
	public string FMILONHDHJE
	{
		get
		{
			return EPJMCEGAHLP;
		}
		set
		{
			EPJMCEGAHLP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GHFHDMHPGAJ => MKJDMMJALHC;

	[DebuggerNonUserCode]
	public int LHEIAFHAJEH
	{
		get
		{
			return NEHELGGCCIJ;
		}
		set
		{
			NEHELGGCCIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IJHMDPLPOKG
	{
		get
		{
			return BIDJADIKGOF;
		}
		set
		{
			BIDJADIKGOF = value;
		}
	}

	[DebuggerNonUserCode]
	public bool JJMKOPMCGAM
	{
		get
		{
			return BONNHPKKJLF;
		}
		set
		{
			BONNHPKKJLF = value;
		}
	}

	[DebuggerNonUserCode]
	public int KEHPNPBIOKN
	{
		get
		{
			return ALJBDHNFFGO;
		}
		set
		{
			ALJBDHNFFGO = value;
		}
	}

	[DebuggerNonUserCode]
	public string GCJGEEDMMAF
	{
		get
		{
			return IGGBKGIDJLC;
		}
		set
		{
			IGGBKGIDJLC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HLNBFPGHJAJ
	{
		get
		{
			return AEEBCDBPAAM;
		}
		set
		{
			AEEBCDBPAAM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<string> OKIBLDOJHKF => KPONKBGEMJF;

	public RepeatedField<int> NHGHFOOABHC => PGCPEMEDFHF;

	public RepeatedField<int> LIOMBNPOGPF => PLEPADBKBKC;

	public string ODJINLHHKPE => FMILONHDHJE;

	public RepeatedField<int> KBEHDOCHHHK => GHFHDMHPGAJ;

	public int JGONADGEHAE => LHEIAFHAJEH;

	public int OFDHADIGCBF => IJHMDPLPOKG;

	public bool KOPCPFGOEKO => JJMKOPMCGAM;

	public int DGNFPELHEGL => KEHPNPBIOKN;

	public string LMICMPMAJBN => GCJGEEDMMAF;

	public string FDBHDDBOBKJ => HLNBFPGHJAJ;

	[DebuggerNonUserCode]
	public OGOKBIACALD()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(OGOKBIACALD FAGMGGJEEDO)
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
		if (!FKOOLLFLEJH.Equals(FAGMGGJEEDO.FKOOLLFLEJH))
		{
			return false;
		}
		if (!OHIOGICMEBD.Equals(FAGMGGJEEDO.OHIOGICMEBD))
		{
			return false;
		}
		if (!LOLCKHBOKII.Equals(FAGMGGJEEDO.LOLCKHBOKII))
		{
			return false;
		}
		if (FMILONHDHJE != FAGMGGJEEDO.FMILONHDHJE)
		{
			return false;
		}
		if (!MKJDMMJALHC.Equals(FAGMGGJEEDO.MKJDMMJALHC))
		{
			return false;
		}
		if (LHEIAFHAJEH != FAGMGGJEEDO.LHEIAFHAJEH)
		{
			return false;
		}
		if (IJHMDPLPOKG != FAGMGGJEEDO.IJHMDPLPOKG)
		{
			return false;
		}
		if (JJMKOPMCGAM != FAGMGGJEEDO.JJMKOPMCGAM)
		{
			return false;
		}
		if (KEHPNPBIOKN != FAGMGGJEEDO.KEHPNPBIOKN)
		{
			return false;
		}
		if (GCJGEEDMMAF != FAGMGGJEEDO.GCJGEEDMMAF)
		{
			return false;
		}
		if (HLNBFPGHJAJ != FAGMGGJEEDO.HLNBFPGHJAJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OGOKBIACALD);
	}

	[DebuggerNonUserCode]
	public OGOKBIACALD Clone()
	{
		return new OGOKBIACALD(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += FKOOLLFLEJH.CalculateSize(CJPIGCLNCCI);
		num += OHIOGICMEBD.CalculateSize(CMHHENGGHJL);
		num += LOLCKHBOKII.CalculateSize(KFMDPDCNJFP);
		if (FMILONHDHJE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FMILONHDHJE);
		}
		num += MKJDMMJALHC.CalculateSize(DDCKCEGMOBC);
		if (LHEIAFHAJEH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LHEIAFHAJEH);
		}
		if (IJHMDPLPOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IJHMDPLPOKG);
		}
		if (JJMKOPMCGAM)
		{
			num += 2;
		}
		if (KEHPNPBIOKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KEHPNPBIOKN);
		}
		if (GCJGEEDMMAF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GCJGEEDMMAF);
		}
		if (HLNBFPGHJAJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HLNBFPGHJAJ);
		}
		return num;
	}

	public void Init()
	{
		for (int i = 0; i < KBEHDOCHHHK.Count; i++)
		{
			FPMIPIBBFLO += KBEHDOCHHHK[i];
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
		num ^= FKOOLLFLEJH.GetHashCode();
		num ^= OHIOGICMEBD.GetHashCode();
		num ^= LOLCKHBOKII.GetHashCode();
		if (FMILONHDHJE.Length != 0)
		{
			num ^= FMILONHDHJE.GetHashCode();
		}
		num ^= MKJDMMJALHC.GetHashCode();
		if (LHEIAFHAJEH != 0)
		{
			num ^= LHEIAFHAJEH.GetHashCode();
		}
		if (IJHMDPLPOKG != 0)
		{
			num ^= IJHMDPLPOKG.GetHashCode();
		}
		if (JJMKOPMCGAM)
		{
			num ^= JJMKOPMCGAM.GetHashCode();
		}
		if (KEHPNPBIOKN != 0)
		{
			num ^= KEHPNPBIOKN.GetHashCode();
		}
		if (GCJGEEDMMAF.Length != 0)
		{
			num ^= GCJGEEDMMAF.GetHashCode();
		}
		if (HLNBFPGHJAJ.Length != 0)
		{
			num ^= HLNBFPGHJAJ.GetHashCode();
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
		FKOOLLFLEJH.WriteTo(PIDKCNDGKEF, CJPIGCLNCCI);
		OHIOGICMEBD.WriteTo(PIDKCNDGKEF, CMHHENGGHJL);
		LOLCKHBOKII.WriteTo(PIDKCNDGKEF, KFMDPDCNJFP);
		if (FMILONHDHJE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FMILONHDHJE);
		}
		MKJDMMJALHC.WriteTo(PIDKCNDGKEF, DDCKCEGMOBC);
		if (LHEIAFHAJEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(LHEIAFHAJEH);
		}
		if (IJHMDPLPOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(IJHMDPLPOKG);
		}
		if (JJMKOPMCGAM)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(JJMKOPMCGAM);
		}
		if (KEHPNPBIOKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(KEHPNPBIOKN);
		}
		if (GCJGEEDMMAF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(GCJGEEDMMAF);
		}
		if (HLNBFPGHJAJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(HLNBFPGHJAJ);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OGOKBIACALD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			FKOOLLFLEJH.Add(FAGMGGJEEDO.FKOOLLFLEJH);
			OHIOGICMEBD.Add(FAGMGGJEEDO.OHIOGICMEBD);
			LOLCKHBOKII.Add(FAGMGGJEEDO.LOLCKHBOKII);
			if (FAGMGGJEEDO.FMILONHDHJE.Length != 0)
			{
				FMILONHDHJE = FAGMGGJEEDO.FMILONHDHJE;
			}
			MKJDMMJALHC.Add(FAGMGGJEEDO.MKJDMMJALHC);
			if (FAGMGGJEEDO.LHEIAFHAJEH != 0)
			{
				LHEIAFHAJEH = FAGMGGJEEDO.LHEIAFHAJEH;
			}
			if (FAGMGGJEEDO.IJHMDPLPOKG != 0)
			{
				IJHMDPLPOKG = FAGMGGJEEDO.IJHMDPLPOKG;
			}
			if (FAGMGGJEEDO.JJMKOPMCGAM)
			{
				JJMKOPMCGAM = FAGMGGJEEDO.JJMKOPMCGAM;
			}
			if (FAGMGGJEEDO.KEHPNPBIOKN != 0)
			{
				KEHPNPBIOKN = FAGMGGJEEDO.KEHPNPBIOKN;
			}
			if (FAGMGGJEEDO.GCJGEEDMMAF.Length != 0)
			{
				GCJGEEDMMAF = FAGMGGJEEDO.GCJGEEDMMAF;
			}
			if (FAGMGGJEEDO.HLNBFPGHJAJ.Length != 0)
			{
				HLNBFPGHJAJ = FAGMGGJEEDO.HLNBFPGHJAJ;
			}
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
				FKOOLLFLEJH.AddEntriesFrom(NJLELAOLJLP, CJPIGCLNCCI);
				break;
			case 24u:
			case 26u:
				OHIOGICMEBD.AddEntriesFrom(NJLELAOLJLP, CMHHENGGHJL);
				break;
			case 32u:
			case 34u:
				LOLCKHBOKII.AddEntriesFrom(NJLELAOLJLP, KFMDPDCNJFP);
				break;
			case 42u:
				FMILONHDHJE = NJLELAOLJLP.ReadString();
				break;
			case 48u:
			case 50u:
				MKJDMMJALHC.AddEntriesFrom(NJLELAOLJLP, DDCKCEGMOBC);
				break;
			case 56u:
				LHEIAFHAJEH = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				IJHMDPLPOKG = NJLELAOLJLP.ReadInt32();
				break;
			case 72u:
				JJMKOPMCGAM = NJLELAOLJLP.ReadBool();
				break;
			case 80u:
				KEHPNPBIOKN = NJLELAOLJLP.ReadInt32();
				break;
			case 90u:
				GCJGEEDMMAF = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				HLNBFPGHJAJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OGOKBIACALD(OGOKBIACALD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FKOOLLFLEJH = FAGMGGJEEDO.FKOOLLFLEJH.Clone();
		OHIOGICMEBD = FAGMGGJEEDO.OHIOGICMEBD.Clone();
		LOLCKHBOKII = FAGMGGJEEDO.LOLCKHBOKII.Clone();
		EPJMCEGAHLP = FAGMGGJEEDO.EPJMCEGAHLP;
		MKJDMMJALHC = FAGMGGJEEDO.MKJDMMJALHC.Clone();
		NEHELGGCCIJ = FAGMGGJEEDO.NEHELGGCCIJ;
		BIDJADIKGOF = FAGMGGJEEDO.BIDJADIKGOF;
		BONNHPKKJLF = FAGMGGJEEDO.BONNHPKKJLF;
		ALJBDHNFFGO = FAGMGGJEEDO.ALJBDHNFFGO;
		IGGBKGIDJLC = FAGMGGJEEDO.IGGBKGIDJLC;
		AEEBCDBPAAM = FAGMGGJEEDO.AEEBCDBPAAM;
	}
}
