using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CDNHHGOMKJE : FNJFJGIKAEC, IMessage<CDNHHGOMKJE>, IMessage, IEquatable<CDNHHGOMKJE>, IDeepCloneable<CDNHHGOMKJE>
{
	private static readonly MessageParser<CDNHHGOMKJE> MMNJJHHIGGP = new MessageParser<CDNHHGOMKJE>(() => new CDNHHGOMKJE());

	public const int MINENHPEAEA = 1;

	private uint CBJCEKMGAIJ;

	public const int ANBELHNACFI = 2;

	private uint ANCENLACLLO;

	public const int GIINBLHNODP = 3;

	private JPKBLHJDOAI CCKEIHFBCEB;

	public const int BCJEFKBFBHC = 4;

	private static readonly FieldCodec<double> JGLAOIOJBGI = FieldCodec.ForDouble(34u);

	private readonly RepeatedField<double> KOFJKPPEBHG = new RepeatedField<double>();

	public const int EGNNHHEJFPO = 5;

	private static readonly FieldCodec<double> JBJGDDLALKP = FieldCodec.ForDouble(42u);

	private readonly RepeatedField<double> DONGALNGIBL = new RepeatedField<double>();

	[DebuggerNonUserCode]
	public static MessageParser<CDNHHGOMKJE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgameAvgReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EDFIAIJKHBP
	{
		get
		{
			return ANCENLACLLO;
		}
		set
		{
			ANCENLACLLO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HLDAOADPJJH
	{
		get
		{
			return CCKEIHFBCEB;
		}
		set
		{
			CCKEIHFBCEB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> NNJJJDLBEKP => KOFJKPPEBHG;

	[DebuggerNonUserCode]
	public RepeatedField<double> DHJHEHKKBPF => DONGALNGIBL;

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public uint LIEKHNPPHCP => EDFIAIJKHBP;

	public JPKBLHJDOAI BPCEINKGLMD => HLDAOADPJJH;

	public RepeatedField<double> NDIKNCGPKHL => NNJJJDLBEKP;

	public RepeatedField<double> GGAIFFOAEHC => DHJHEHKKBPF;

	[DebuggerNonUserCode]
	public CDNHHGOMKJE Clone()
	{
		return new CDNHHGOMKJE(this);
	}

	[DebuggerNonUserCode]
	public CDNHHGOMKJE()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CDNHHGOMKJE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CDNHHGOMKJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HADLJHNHFNC != 0)
		{
			HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
		}
		if (FAGMGGJEEDO.EDFIAIJKHBP != 0)
		{
			EDFIAIJKHBP = FAGMGGJEEDO.EDFIAIJKHBP;
		}
		if (FAGMGGJEEDO.CCKEIHFBCEB != null)
		{
			if (CCKEIHFBCEB == null)
			{
				CCKEIHFBCEB = new JPKBLHJDOAI();
			}
			HLDAOADPJJH.MergeFrom(FAGMGGJEEDO.HLDAOADPJJH);
		}
		KOFJKPPEBHG.Add(FAGMGGJEEDO.KOFJKPPEBHG);
		DONGALNGIBL.Add(FAGMGGJEEDO.DONGALNGIBL);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CDNHHGOMKJE(CDNHHGOMKJE FAGMGGJEEDO)
		: this()
	{
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		ANCENLACLLO = FAGMGGJEEDO.ANCENLACLLO;
		HLDAOADPJJH = ((FAGMGGJEEDO.CCKEIHFBCEB != null) ? FAGMGGJEEDO.HLDAOADPJJH.Clone() : null);
		KOFJKPPEBHG = FAGMGGJEEDO.KOFJKPPEBHG.Clone();
		DONGALNGIBL = FAGMGGJEEDO.DONGALNGIBL.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (EDFIAIJKHBP != 0)
		{
			num ^= EDFIAIJKHBP.GetHashCode();
		}
		if (CCKEIHFBCEB != null)
		{
			num ^= HLDAOADPJJH.GetHashCode();
		}
		num ^= KOFJKPPEBHG.GetHashCode();
		return num ^ DONGALNGIBL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (EDFIAIJKHBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EDFIAIJKHBP);
		}
		if (CCKEIHFBCEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(HLDAOADPJJH);
		}
		KOFJKPPEBHG.WriteTo(PIDKCNDGKEF, JGLAOIOJBGI);
		DONGALNGIBL.WriteTo(PIDKCNDGKEF, JBJGDDLALKP);
	}

	public override long GetID()
	{
		return HADLJHNHFNC;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (EDFIAIJKHBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDFIAIJKHBP);
		}
		if (CCKEIHFBCEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HLDAOADPJJH);
		}
		num += KOFJKPPEBHG.CalculateSize(JGLAOIOJBGI);
		return num + DONGALNGIBL.CalculateSize(JBJGDDLALKP);
	}

	[DebuggerNonUserCode]
	public bool Equals(CDNHHGOMKJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (EDFIAIJKHBP != FAGMGGJEEDO.EDFIAIJKHBP)
		{
			return false;
		}
		if (!object.Equals(HLDAOADPJJH, FAGMGGJEEDO.HLDAOADPJJH))
		{
			return false;
		}
		if (!KOFJKPPEBHG.Equals(FAGMGGJEEDO.KOFJKPPEBHG))
		{
			return false;
		}
		if (!DONGALNGIBL.Equals(FAGMGGJEEDO.DONGALNGIBL))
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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EDFIAIJKHBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (CCKEIHFBCEB == null)
				{
					CCKEIHFBCEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CCKEIHFBCEB);
				break;
			case 33u:
			case 34u:
				KOFJKPPEBHG.AddEntriesFrom(NJLELAOLJLP, JGLAOIOJBGI);
				break;
			case 41u:
			case 42u:
				DONGALNGIBL.AddEntriesFrom(NJLELAOLJLP, JBJGDDLALKP);
				break;
			}
		}
	}
}
