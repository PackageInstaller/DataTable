using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CABFBFIIAEI : FNJFJGIKAEC, IMessage<CABFBFIIAEI>, IMessage, IEquatable<CABFBFIIAEI>, IDeepCloneable<CABFBFIIAEI>
{
	private static readonly MessageParser<CABFBFIIAEI> MMNJJHHIGGP = new MessageParser<CABFBFIIAEI>(() => new CABFBFIIAEI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int GCDPNIAGFDI = 3;

	private string OFPHJABODPE = "";

	public const int LBGNLAAJBKN = 4;

	private uint EOHCGDDLLPD;

	public const int FHNINFBEHOG = 5;

	private uint PMPMJMMKOHO;

	public const int AMHNNPBPCEH = 6;

	private string FGLEDPIEOCK = "";

	public const int LHPKFLBLGMC = 7;

	private uint IDFJHDEDKOM;

	public const int OJNPGFMNPLA = 8;

	private double MCDFELOGJKC;

	public const int BAGIKCGFFEL = 9;

	private static readonly FieldCodec<double> HGBHNANKHOC = FieldCodec.ForDouble(74u);

	private readonly RepeatedField<double> AICKHOCLPJA = new RepeatedField<double>();

	[DebuggerNonUserCode]
	public static MessageParser<CABFBFIIAEI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcyclePropReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint PKBAHHPCAHA
	{
		get
		{
			return EOHCGDDLLPD;
		}
		set
		{
			EOHCGDDLLPD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PBMFFNIECIP
	{
		get
		{
			return PMPMJMMKOHO;
		}
		set
		{
			PMPMJMMKOHO = value;
		}
	}

	[DebuggerNonUserCode]
	public string GKLLLJGAAIM
	{
		get
		{
			return FGLEDPIEOCK;
		}
		set
		{
			FGLEDPIEOCK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint LLPAGCDGMIK
	{
		get
		{
			return IDFJHDEDKOM;
		}
		set
		{
			IDFJHDEDKOM = value;
		}
	}

	[DebuggerNonUserCode]
	public double IJNKMELAMPO
	{
		get
		{
			return MCDFELOGJKC;
		}
		set
		{
			MCDFELOGJKC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> MGILGFPAGAG => AICKHOCLPJA;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	public uint BFMMMAJHFLP => PKBAHHPCAHA;

	public uint KNGOCLAADNG => PBMFFNIECIP;

	public string FHPDPDCHAJK => GKLLLJGAAIM;

	public uint KAMKMABBHKA => LLPAGCDGMIK;

	public double CMANGIJMOKN => IJNKMELAMPO;

	public RepeatedField<double> OMMOANBDKGN => MGILGFPAGAG;

	[DebuggerNonUserCode]
	public void MergeFrom(CABFBFIIAEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
			{
				BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
			}
			if (FAGMGGJEEDO.PKBAHHPCAHA != 0)
			{
				PKBAHHPCAHA = FAGMGGJEEDO.PKBAHHPCAHA;
			}
			if (FAGMGGJEEDO.PBMFFNIECIP != 0)
			{
				PBMFFNIECIP = FAGMGGJEEDO.PBMFFNIECIP;
			}
			if (FAGMGGJEEDO.GKLLLJGAAIM.Length != 0)
			{
				GKLLLJGAAIM = FAGMGGJEEDO.GKLLLJGAAIM;
			}
			if (FAGMGGJEEDO.LLPAGCDGMIK != 0)
			{
				LLPAGCDGMIK = FAGMGGJEEDO.LLPAGCDGMIK;
			}
			if (FAGMGGJEEDO.IJNKMELAMPO != 0.0)
			{
				IJNKMELAMPO = FAGMGGJEEDO.IJNKMELAMPO;
			}
			AICKHOCLPJA.Add(FAGMGGJEEDO.AICKHOCLPJA);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CABFBFIIAEI FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		if (PKBAHHPCAHA != FAGMGGJEEDO.PKBAHHPCAHA)
		{
			return false;
		}
		if (PBMFFNIECIP != FAGMGGJEEDO.PBMFFNIECIP)
		{
			return false;
		}
		if (GKLLLJGAAIM != FAGMGGJEEDO.GKLLLJGAAIM)
		{
			return false;
		}
		if (LLPAGCDGMIK != FAGMGGJEEDO.LLPAGCDGMIK)
		{
			return false;
		}
		if (IJNKMELAMPO != FAGMGGJEEDO.IJNKMELAMPO)
		{
			return false;
		}
		if (!AICKHOCLPJA.Equals(FAGMGGJEEDO.AICKHOCLPJA))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		if (PKBAHHPCAHA != 0)
		{
			num ^= PKBAHHPCAHA.GetHashCode();
		}
		if (PBMFFNIECIP != 0)
		{
			num ^= PBMFFNIECIP.GetHashCode();
		}
		if (GKLLLJGAAIM.Length != 0)
		{
			num ^= GKLLLJGAAIM.GetHashCode();
		}
		if (LLPAGCDGMIK != 0)
		{
			num ^= LLPAGCDGMIK.GetHashCode();
		}
		if (IJNKMELAMPO != 0.0)
		{
			num ^= IJNKMELAMPO.GetHashCode();
		}
		return num ^ AICKHOCLPJA.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public CABFBFIIAEI(CABFBFIIAEI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		EOHCGDDLLPD = FAGMGGJEEDO.EOHCGDDLLPD;
		PMPMJMMKOHO = FAGMGGJEEDO.PMPMJMMKOHO;
		FGLEDPIEOCK = FAGMGGJEEDO.FGLEDPIEOCK;
		IDFJHDEDKOM = FAGMGGJEEDO.IDFJHDEDKOM;
		MCDFELOGJKC = FAGMGGJEEDO.MCDFELOGJKC;
		AICKHOCLPJA = FAGMGGJEEDO.AICKHOCLPJA.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CABFBFIIAEI);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
		}
		if (PKBAHHPCAHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PKBAHHPCAHA);
		}
		if (PBMFFNIECIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PBMFFNIECIP);
		}
		if (GKLLLJGAAIM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GKLLLJGAAIM);
		}
		if (LLPAGCDGMIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LLPAGCDGMIK);
		}
		if (IJNKMELAMPO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(65);
			PIDKCNDGKEF.WriteDouble(IJNKMELAMPO);
		}
		AICKHOCLPJA.WriteTo(PIDKCNDGKEF, HGBHNANKHOC);
	}

	[DebuggerNonUserCode]
	public CABFBFIIAEI Clone()
	{
		return new CABFBFIIAEI(this);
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				PKBAHHPCAHA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PBMFFNIECIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				GKLLLJGAAIM = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				LLPAGCDGMIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 65u:
				IJNKMELAMPO = NJLELAOLJLP.ReadDouble();
				break;
			case 73u:
			case 74u:
				AICKHOCLPJA.AddEntriesFrom(NJLELAOLJLP, HGBHNANKHOC);
				break;
			}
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		if (PKBAHHPCAHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PKBAHHPCAHA);
		}
		if (PBMFFNIECIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBMFFNIECIP);
		}
		if (GKLLLJGAAIM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GKLLLJGAAIM);
		}
		if (LLPAGCDGMIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LLPAGCDGMIK);
		}
		if (IJNKMELAMPO != 0.0)
		{
			num += 9;
		}
		return num + AICKHOCLPJA.CalculateSize(HGBHNANKHOC);
	}

	[DebuggerNonUserCode]
	public CABFBFIIAEI()
	{
	}
}
