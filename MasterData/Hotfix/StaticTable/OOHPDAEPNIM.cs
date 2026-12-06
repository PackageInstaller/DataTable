using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OOHPDAEPNIM : FNJFJGIKAEC, IMessage<OOHPDAEPNIM>, IMessage, IEquatable<OOHPDAEPNIM>, IDeepCloneable<OOHPDAEPNIM>
{
	private static readonly MessageParser<OOHPDAEPNIM> MMNJJHHIGGP = new MessageParser<OOHPDAEPNIM>(() => new OOHPDAEPNIM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NCPNFIPGNKH = 2;

	private uint GBOPPIAIPMP;

	public const int CANHJCAFNNL = 3;

	private string HNFILEKIIPG = "";

	public const int EPDDLEBBJLK = 4;

	private uint HPADFBHIDEH;

	public const int BJDPKKFIEHG = 5;

	private uint KMMMIPJIHMK;

	public const int GOJFFCDLNFD = 6;

	private string IBNJABGEMHM = "";

	public const int MDOLPDPPFEO = 7;

	private string KMMNEOIDNEL = "";

	public const int NIEFJDPGGLH = 8;

	private uint PPAFOMPKNFH;

	public const int GKDJHEIBPPM = 9;

	private uint PGJMOAGILGG;

	public const int BOIKMIKJJBC = 10;

	private uint KJHOIECLABN;

	public const int FKLJOAFBEBI = 11;

	private string IAFOIHFLNCJ = "";

	public const int HHJGKCJEFIP = 12;

	private string LKJLLINPEJO = "";

	public const int FAEINPKOPJO = 13;

	private uint FJCPCNICLLF;

	public const int EKKILMLPIGO = 14;

	private uint ENAKOCKAELG;

	public const int LACPNBFJKHH = 15;

	private static readonly FieldCodec<uint> KICHAMHIKPO = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> BKNHBBEPDGG = new RepeatedField<uint>();

	public const int OHEIDJGIFDA = 16;

	private static readonly FieldCodec<uint> AKKNNABJEFK = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> EKOFDNEHECD = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<OOHPDAEPNIM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootEnemySkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JBIKOJNGKIP
	{
		get
		{
			return GBOPPIAIPMP;
		}
		set
		{
			GBOPPIAIPMP = value;
		}
	}

	[DebuggerNonUserCode]
	public string KENCAHHFCJN
	{
		get
		{
			return HNFILEKIIPG;
		}
		set
		{
			HNFILEKIIPG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NOHEMKJPLDJ
	{
		get
		{
			return HPADFBHIDEH;
		}
		set
		{
			HPADFBHIDEH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PJAAMDHCEKP
	{
		get
		{
			return KMMMIPJIHMK;
		}
		set
		{
			KMMMIPJIHMK = value;
		}
	}

	[DebuggerNonUserCode]
	public string IGPFHNLFAPE
	{
		get
		{
			return IBNJABGEMHM;
		}
		set
		{
			IBNJABGEMHM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LBFFHLHDPHF
	{
		get
		{
			return KMMNEOIDNEL;
		}
		set
		{
			KMMNEOIDNEL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GDGCNDMCKLN
	{
		get
		{
			return PPAFOMPKNFH;
		}
		set
		{
			PPAFOMPKNFH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MNNDGGAICJG
	{
		get
		{
			return PGJMOAGILGG;
		}
		set
		{
			PGJMOAGILGG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDKNEDHAHOF
	{
		get
		{
			return KJHOIECLABN;
		}
		set
		{
			KJHOIECLABN = value;
		}
	}

	[DebuggerNonUserCode]
	public string IEJOCHOKBLD
	{
		get
		{
			return IAFOIHFLNCJ;
		}
		set
		{
			IAFOIHFLNCJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CBDCCLJNKBP
	{
		get
		{
			return LKJLLINPEJO;
		}
		set
		{
			LKJLLINPEJO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MAGJOGKMMNO
	{
		get
		{
			return FJCPCNICLLF;
		}
		set
		{
			FJCPCNICLLF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OKENDDLOJAL
	{
		get
		{
			return ENAKOCKAELG;
		}
		set
		{
			ENAKOCKAELG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OIGMIAGNGBD => BKNHBBEPDGG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CFLCHODADNC => EKOFDNEHECD;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CJKKIJMKKHP => JBIKOJNGKIP;

	public string OINGEAGOEFI => KENCAHHFCJN;

	public uint JHMHJOLMJJK => NOHEMKJPLDJ;

	public uint GPLOHGADADH => PJAAMDHCEKP;

	public string BLLIHLPKDIG => IGPFHNLFAPE;

	public string KAFHEPNCPKM => LBFFHLHDPHF;

	public uint GMPCMHPBJGF => GDGCNDMCKLN;

	public uint MDAKHFIJIOB => MNNDGGAICJG;

	public uint NCCFCHAEFEI => LDKNEDHAHOF;

	public string FGHCJECFDIB => IEJOCHOKBLD;

	public string FLBDBNHAMPP => CBDCCLJNKBP;

	public uint LMIOHLDEPHG => MAGJOGKMMNO;

	public uint LIOGPAIGCND => OKENDDLOJAL;

	public RepeatedField<uint> OFDDHDJLKAP => OIGMIAGNGBD;

	public RepeatedField<uint> PJEFBOMEHLN => CFLCHODADNC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOHPDAEPNIM);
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
	public void MergeFrom(OOHPDAEPNIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JBIKOJNGKIP != 0)
			{
				JBIKOJNGKIP = FAGMGGJEEDO.JBIKOJNGKIP;
			}
			if (FAGMGGJEEDO.KENCAHHFCJN.Length != 0)
			{
				KENCAHHFCJN = FAGMGGJEEDO.KENCAHHFCJN;
			}
			if (FAGMGGJEEDO.NOHEMKJPLDJ != 0)
			{
				NOHEMKJPLDJ = FAGMGGJEEDO.NOHEMKJPLDJ;
			}
			if (FAGMGGJEEDO.PJAAMDHCEKP != 0)
			{
				PJAAMDHCEKP = FAGMGGJEEDO.PJAAMDHCEKP;
			}
			if (FAGMGGJEEDO.IGPFHNLFAPE.Length != 0)
			{
				IGPFHNLFAPE = FAGMGGJEEDO.IGPFHNLFAPE;
			}
			if (FAGMGGJEEDO.LBFFHLHDPHF.Length != 0)
			{
				LBFFHLHDPHF = FAGMGGJEEDO.LBFFHLHDPHF;
			}
			if (FAGMGGJEEDO.GDGCNDMCKLN != 0)
			{
				GDGCNDMCKLN = FAGMGGJEEDO.GDGCNDMCKLN;
			}
			if (FAGMGGJEEDO.MNNDGGAICJG != 0)
			{
				MNNDGGAICJG = FAGMGGJEEDO.MNNDGGAICJG;
			}
			if (FAGMGGJEEDO.LDKNEDHAHOF != 0)
			{
				LDKNEDHAHOF = FAGMGGJEEDO.LDKNEDHAHOF;
			}
			if (FAGMGGJEEDO.IEJOCHOKBLD.Length != 0)
			{
				IEJOCHOKBLD = FAGMGGJEEDO.IEJOCHOKBLD;
			}
			if (FAGMGGJEEDO.CBDCCLJNKBP.Length != 0)
			{
				CBDCCLJNKBP = FAGMGGJEEDO.CBDCCLJNKBP;
			}
			if (FAGMGGJEEDO.MAGJOGKMMNO != 0)
			{
				MAGJOGKMMNO = FAGMGGJEEDO.MAGJOGKMMNO;
			}
			if (FAGMGGJEEDO.OKENDDLOJAL != 0)
			{
				OKENDDLOJAL = FAGMGGJEEDO.OKENDDLOJAL;
			}
			BKNHBBEPDGG.Add(FAGMGGJEEDO.BKNHBBEPDGG);
			EKOFDNEHECD.Add(FAGMGGJEEDO.EKOFDNEHECD);
		}
	}

	[DebuggerNonUserCode]
	public OOHPDAEPNIM(OOHPDAEPNIM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GBOPPIAIPMP = FAGMGGJEEDO.GBOPPIAIPMP;
		HNFILEKIIPG = FAGMGGJEEDO.HNFILEKIIPG;
		HPADFBHIDEH = FAGMGGJEEDO.HPADFBHIDEH;
		KMMMIPJIHMK = FAGMGGJEEDO.KMMMIPJIHMK;
		IBNJABGEMHM = FAGMGGJEEDO.IBNJABGEMHM;
		KMMNEOIDNEL = FAGMGGJEEDO.KMMNEOIDNEL;
		PPAFOMPKNFH = FAGMGGJEEDO.PPAFOMPKNFH;
		PGJMOAGILGG = FAGMGGJEEDO.PGJMOAGILGG;
		KJHOIECLABN = FAGMGGJEEDO.KJHOIECLABN;
		IAFOIHFLNCJ = FAGMGGJEEDO.IAFOIHFLNCJ;
		LKJLLINPEJO = FAGMGGJEEDO.LKJLLINPEJO;
		FJCPCNICLLF = FAGMGGJEEDO.FJCPCNICLLF;
		ENAKOCKAELG = FAGMGGJEEDO.ENAKOCKAELG;
		BKNHBBEPDGG = FAGMGGJEEDO.BKNHBBEPDGG.Clone();
		EKOFDNEHECD = FAGMGGJEEDO.EKOFDNEHECD.Clone();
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
				JBIKOJNGKIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				KENCAHHFCJN = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				NOHEMKJPLDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PJAAMDHCEKP = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				IGPFHNLFAPE = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				LBFFHLHDPHF = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				GDGCNDMCKLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				MNNDGGAICJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				LDKNEDHAHOF = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				IEJOCHOKBLD = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				CBDCCLJNKBP = NJLELAOLJLP.ReadString();
				break;
			case 104u:
				MAGJOGKMMNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				OKENDDLOJAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
			case 122u:
				BKNHBBEPDGG.AddEntriesFrom(NJLELAOLJLP, KICHAMHIKPO);
				break;
			case 128u:
			case 130u:
				EKOFDNEHECD.AddEntriesFrom(NJLELAOLJLP, AKKNNABJEFK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OOHPDAEPNIM Clone()
	{
		return new OOHPDAEPNIM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JBIKOJNGKIP != 0)
		{
			num ^= JBIKOJNGKIP.GetHashCode();
		}
		if (KENCAHHFCJN.Length != 0)
		{
			num ^= KENCAHHFCJN.GetHashCode();
		}
		if (NOHEMKJPLDJ != 0)
		{
			num ^= NOHEMKJPLDJ.GetHashCode();
		}
		if (PJAAMDHCEKP != 0)
		{
			num ^= PJAAMDHCEKP.GetHashCode();
		}
		if (IGPFHNLFAPE.Length != 0)
		{
			num ^= IGPFHNLFAPE.GetHashCode();
		}
		if (LBFFHLHDPHF.Length != 0)
		{
			num ^= LBFFHLHDPHF.GetHashCode();
		}
		if (GDGCNDMCKLN != 0)
		{
			num ^= GDGCNDMCKLN.GetHashCode();
		}
		if (MNNDGGAICJG != 0)
		{
			num ^= MNNDGGAICJG.GetHashCode();
		}
		if (LDKNEDHAHOF != 0)
		{
			num ^= LDKNEDHAHOF.GetHashCode();
		}
		if (IEJOCHOKBLD.Length != 0)
		{
			num ^= IEJOCHOKBLD.GetHashCode();
		}
		if (CBDCCLJNKBP.Length != 0)
		{
			num ^= CBDCCLJNKBP.GetHashCode();
		}
		if (MAGJOGKMMNO != 0)
		{
			num ^= MAGJOGKMMNO.GetHashCode();
		}
		if (OKENDDLOJAL != 0)
		{
			num ^= OKENDDLOJAL.GetHashCode();
		}
		num ^= BKNHBBEPDGG.GetHashCode();
		return num ^ EKOFDNEHECD.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JBIKOJNGKIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JBIKOJNGKIP);
		}
		if (KENCAHHFCJN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(KENCAHHFCJN);
		}
		if (NOHEMKJPLDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NOHEMKJPLDJ);
		}
		if (PJAAMDHCEKP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PJAAMDHCEKP);
		}
		if (IGPFHNLFAPE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(IGPFHNLFAPE);
		}
		if (LBFFHLHDPHF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(LBFFHLHDPHF);
		}
		if (GDGCNDMCKLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(GDGCNDMCKLN);
		}
		if (MNNDGGAICJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MNNDGGAICJG);
		}
		if (LDKNEDHAHOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(LDKNEDHAHOF);
		}
		if (IEJOCHOKBLD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(IEJOCHOKBLD);
		}
		if (CBDCCLJNKBP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(CBDCCLJNKBP);
		}
		if (MAGJOGKMMNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(MAGJOGKMMNO);
		}
		if (OKENDDLOJAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(OKENDDLOJAL);
		}
		BKNHBBEPDGG.WriteTo(PIDKCNDGKEF, KICHAMHIKPO);
		EKOFDNEHECD.WriteTo(PIDKCNDGKEF, AKKNNABJEFK);
	}

	[DebuggerNonUserCode]
	public bool Equals(OOHPDAEPNIM FAGMGGJEEDO)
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
		if (JBIKOJNGKIP != FAGMGGJEEDO.JBIKOJNGKIP)
		{
			return false;
		}
		if (KENCAHHFCJN != FAGMGGJEEDO.KENCAHHFCJN)
		{
			return false;
		}
		if (NOHEMKJPLDJ != FAGMGGJEEDO.NOHEMKJPLDJ)
		{
			return false;
		}
		if (PJAAMDHCEKP != FAGMGGJEEDO.PJAAMDHCEKP)
		{
			return false;
		}
		if (IGPFHNLFAPE != FAGMGGJEEDO.IGPFHNLFAPE)
		{
			return false;
		}
		if (LBFFHLHDPHF != FAGMGGJEEDO.LBFFHLHDPHF)
		{
			return false;
		}
		if (GDGCNDMCKLN != FAGMGGJEEDO.GDGCNDMCKLN)
		{
			return false;
		}
		if (MNNDGGAICJG != FAGMGGJEEDO.MNNDGGAICJG)
		{
			return false;
		}
		if (LDKNEDHAHOF != FAGMGGJEEDO.LDKNEDHAHOF)
		{
			return false;
		}
		if (IEJOCHOKBLD != FAGMGGJEEDO.IEJOCHOKBLD)
		{
			return false;
		}
		if (CBDCCLJNKBP != FAGMGGJEEDO.CBDCCLJNKBP)
		{
			return false;
		}
		if (MAGJOGKMMNO != FAGMGGJEEDO.MAGJOGKMMNO)
		{
			return false;
		}
		if (OKENDDLOJAL != FAGMGGJEEDO.OKENDDLOJAL)
		{
			return false;
		}
		if (!BKNHBBEPDGG.Equals(FAGMGGJEEDO.BKNHBBEPDGG))
		{
			return false;
		}
		if (!EKOFDNEHECD.Equals(FAGMGGJEEDO.EKOFDNEHECD))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OOHPDAEPNIM()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JBIKOJNGKIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBIKOJNGKIP);
		}
		if (KENCAHHFCJN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KENCAHHFCJN);
		}
		if (NOHEMKJPLDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOHEMKJPLDJ);
		}
		if (PJAAMDHCEKP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PJAAMDHCEKP);
		}
		if (IGPFHNLFAPE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IGPFHNLFAPE);
		}
		if (LBFFHLHDPHF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LBFFHLHDPHF);
		}
		if (GDGCNDMCKLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDGCNDMCKLN);
		}
		if (MNNDGGAICJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MNNDGGAICJG);
		}
		if (LDKNEDHAHOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDKNEDHAHOF);
		}
		if (IEJOCHOKBLD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IEJOCHOKBLD);
		}
		if (CBDCCLJNKBP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBDCCLJNKBP);
		}
		if (MAGJOGKMMNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAGJOGKMMNO);
		}
		if (OKENDDLOJAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKENDDLOJAL);
		}
		num += BKNHBBEPDGG.CalculateSize(KICHAMHIKPO);
		return num + EKOFDNEHECD.CalculateSize(AKKNNABJEFK);
	}
}
