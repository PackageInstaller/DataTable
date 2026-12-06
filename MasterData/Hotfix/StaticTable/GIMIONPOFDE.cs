using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GIMIONPOFDE : FNJFJGIKAEC, IMessage<GIMIONPOFDE>, IMessage, IEquatable<GIMIONPOFDE>, IDeepCloneable<GIMIONPOFDE>
{
	private static readonly MessageParser<GIMIONPOFDE> MMNJJHHIGGP = new MessageParser<GIMIONPOFDE>(() => new GIMIONPOFDE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ONHKJLNBIKB = 2;

	private uint NCJDIALEBIA;

	public const int PFNFHKEMDKH = 3;

	private string LBEMKGDOGAI = "";

	public const int ODOJCFLOHDG = 4;

	private bool JFEJDNDMJKG;

	public const int EHPCIIDHLEH = 5;

	private static readonly FieldCodec<string> GBFFNEKKLBF = FieldCodec.ForString(42u);

	private readonly RepeatedField<string> NKBHHGKFPIM = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<GIMIONPOFDE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SlgTimelineReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CLKPPOONIGL
	{
		get
		{
			return NCJDIALEBIA;
		}
		set
		{
			NCJDIALEBIA = value;
		}
	}

	[DebuggerNonUserCode]
	public string GIJAKGIFEDJ
	{
		get
		{
			return LBEMKGDOGAI;
		}
		set
		{
			LBEMKGDOGAI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool MADILLEDANM
	{
		get
		{
			return JFEJDNDMJKG;
		}
		set
		{
			JFEJDNDMJKG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> BHHJDHDMEPM => NKBHHGKFPIM;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AHCHBNNMAJD => CLKPPOONIGL;

	public string JLBKFNMLALB => GIJAKGIFEDJ;

	public bool OHACPLKDJLA => MADILLEDANM;

	public RepeatedField<string> JJELMKOCPGC => BHHJDHDMEPM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GIMIONPOFDE);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CLKPPOONIGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CLKPPOONIGL);
		}
		if (GIJAKGIFEDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GIJAKGIFEDJ);
		}
		if (MADILLEDANM)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(MADILLEDANM);
		}
		NKBHHGKFPIM.WriteTo(PIDKCNDGKEF, GBFFNEKKLBF);
	}

	[DebuggerNonUserCode]
	public GIMIONPOFDE Clone()
	{
		return new GIMIONPOFDE(this);
	}

	[DebuggerNonUserCode]
	public GIMIONPOFDE()
	{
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
				CLKPPOONIGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				GIJAKGIFEDJ = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				MADILLEDANM = NJLELAOLJLP.ReadBool();
				break;
			case 42u:
				NKBHHGKFPIM.AddEntriesFrom(NJLELAOLJLP, GBFFNEKKLBF);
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
		if (CLKPPOONIGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CLKPPOONIGL);
		}
		if (GIJAKGIFEDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GIJAKGIFEDJ);
		}
		if (MADILLEDANM)
		{
			num += 2;
		}
		return num + NKBHHGKFPIM.CalculateSize(GBFFNEKKLBF);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(GIMIONPOFDE FAGMGGJEEDO)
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
		if (CLKPPOONIGL != FAGMGGJEEDO.CLKPPOONIGL)
		{
			return false;
		}
		if (GIJAKGIFEDJ != FAGMGGJEEDO.GIJAKGIFEDJ)
		{
			return false;
		}
		if (MADILLEDANM != FAGMGGJEEDO.MADILLEDANM)
		{
			return false;
		}
		if (!NKBHHGKFPIM.Equals(FAGMGGJEEDO.NKBHHGKFPIM))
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
		if (CLKPPOONIGL != 0)
		{
			num ^= CLKPPOONIGL.GetHashCode();
		}
		if (GIJAKGIFEDJ.Length != 0)
		{
			num ^= GIJAKGIFEDJ.GetHashCode();
		}
		if (MADILLEDANM)
		{
			num ^= MADILLEDANM.GetHashCode();
		}
		return num ^ NKBHHGKFPIM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GIMIONPOFDE(GIMIONPOFDE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NCJDIALEBIA = FAGMGGJEEDO.NCJDIALEBIA;
		LBEMKGDOGAI = FAGMGGJEEDO.LBEMKGDOGAI;
		JFEJDNDMJKG = FAGMGGJEEDO.JFEJDNDMJKG;
		NKBHHGKFPIM = FAGMGGJEEDO.NKBHHGKFPIM.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GIMIONPOFDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CLKPPOONIGL != 0)
			{
				CLKPPOONIGL = FAGMGGJEEDO.CLKPPOONIGL;
			}
			if (FAGMGGJEEDO.GIJAKGIFEDJ.Length != 0)
			{
				GIJAKGIFEDJ = FAGMGGJEEDO.GIJAKGIFEDJ;
			}
			if (FAGMGGJEEDO.MADILLEDANM)
			{
				MADILLEDANM = FAGMGGJEEDO.MADILLEDANM;
			}
			NKBHHGKFPIM.Add(FAGMGGJEEDO.NKBHHGKFPIM);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
