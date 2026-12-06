using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HOKCAPFLJLH : FNJFJGIKAEC, IMessage<HOKCAPFLJLH>, IMessage, IEquatable<HOKCAPFLJLH>, IDeepCloneable<HOKCAPFLJLH>
{
	private static readonly MessageParser<HOKCAPFLJLH> MMNJJHHIGGP = new MessageParser<HOKCAPFLJLH>(() => new HOKCAPFLJLH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PIPIHIGOOKO = 2;

	private static readonly FieldCodec<uint> MDGGKJCNDAP = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KMHBADJJCNP = new RepeatedField<uint>();

	public const int DIODPNEMFDL = 3;

	private static readonly FieldCodec<uint> IKEDLDPMFEN = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> AALAPKEGGNL = new RepeatedField<uint>();

	public const int PCOHKLDAGIG = 4;

	private uint MNJKIFFDCGF;

	public const int GBICMMOKGKL = 5;

	private static readonly MapField<string, string>.Codec IEJNNPHGJOE = new MapField<string, string>.Codec(FieldCodec.ForString(10u), FieldCodec.ForString(18u), 42u);

	private readonly MapField<string, string> NOIKBMKNGPH = new MapField<string, string>();

	public const int NEFNFDJALIN = 6;

	private string KJPNKEBDNPE = "";

	[DebuggerNonUserCode]
	public static MessageParser<HOKCAPFLJLH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityPlatformMapReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> KGCGOMHGGGG => KMHBADJJCNP;

	[DebuggerNonUserCode]
	public RepeatedField<uint> PEFEKEGHKIN => AALAPKEGGNL;

	[DebuggerNonUserCode]
	public uint IAFJDOGNNLM
	{
		get
		{
			return MNJKIFFDCGF;
		}
		set
		{
			MNJKIFFDCGF = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<string, string> NEMCFNGIKKB => NOIKBMKNGPH;

	[DebuggerNonUserCode]
	public string IENFAKKIPEM
	{
		get
		{
			return KJPNKEBDNPE;
		}
		set
		{
			KJPNKEBDNPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> LKBKJBOPILJ => KGCGOMHGGGG;

	public RepeatedField<uint> AACBPBBMNOJ => PEFEKEGHKIN;

	public uint CIKJEHLNBCI => IAFJDOGNNLM;

	public MapField<string, string> KADMGCKFHND => NEMCFNGIKKB;

	public string GMMOMGEMNBG => IENFAKKIPEM;

	[DebuggerNonUserCode]
	public HOKCAPFLJLH(HOKCAPFLJLH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KMHBADJJCNP = FAGMGGJEEDO.KMHBADJJCNP.Clone();
		AALAPKEGGNL = FAGMGGJEEDO.AALAPKEGGNL.Clone();
		MNJKIFFDCGF = FAGMGGJEEDO.MNJKIFFDCGF;
		NOIKBMKNGPH = FAGMGGJEEDO.NOIKBMKNGPH.Clone();
		KJPNKEBDNPE = FAGMGGJEEDO.KJPNKEBDNPE;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= KMHBADJJCNP.GetHashCode();
		num ^= AALAPKEGGNL.GetHashCode();
		if (IAFJDOGNNLM != 0)
		{
			num ^= IAFJDOGNNLM.GetHashCode();
		}
		num ^= NEMCFNGIKKB.GetHashCode();
		if (IENFAKKIPEM.Length != 0)
		{
			num ^= IENFAKKIPEM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOKCAPFLJLH);
	}

	[DebuggerNonUserCode]
	public HOKCAPFLJLH()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		KMHBADJJCNP.WriteTo(PIDKCNDGKEF, MDGGKJCNDAP);
		AALAPKEGGNL.WriteTo(PIDKCNDGKEF, IKEDLDPMFEN);
		if (IAFJDOGNNLM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IAFJDOGNNLM);
		}
		NOIKBMKNGPH.WriteTo(PIDKCNDGKEF, IEJNNPHGJOE);
		if (IENFAKKIPEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(IENFAKKIPEM);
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
			case 18u:
				KMHBADJJCNP.AddEntriesFrom(NJLELAOLJLP, MDGGKJCNDAP);
				break;
			case 24u:
			case 26u:
				AALAPKEGGNL.AddEntriesFrom(NJLELAOLJLP, IKEDLDPMFEN);
				break;
			case 32u:
				IAFJDOGNNLM = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				NOIKBMKNGPH.AddEntriesFrom(NJLELAOLJLP, IEJNNPHGJOE);
				break;
			case 50u:
				IENFAKKIPEM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HOKCAPFLJLH FAGMGGJEEDO)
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
		if (!KMHBADJJCNP.Equals(FAGMGGJEEDO.KMHBADJJCNP))
		{
			return false;
		}
		if (!AALAPKEGGNL.Equals(FAGMGGJEEDO.AALAPKEGGNL))
		{
			return false;
		}
		if (IAFJDOGNNLM != FAGMGGJEEDO.IAFJDOGNNLM)
		{
			return false;
		}
		if (!NEMCFNGIKKB.Equals(FAGMGGJEEDO.NEMCFNGIKKB))
		{
			return false;
		}
		if (IENFAKKIPEM != FAGMGGJEEDO.IENFAKKIPEM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += KMHBADJJCNP.CalculateSize(MDGGKJCNDAP);
		num += AALAPKEGGNL.CalculateSize(IKEDLDPMFEN);
		if (IAFJDOGNNLM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAFJDOGNNLM);
		}
		num += NOIKBMKNGPH.CalculateSize(IEJNNPHGJOE);
		if (IENFAKKIPEM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IENFAKKIPEM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HOKCAPFLJLH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			KMHBADJJCNP.Add(FAGMGGJEEDO.KMHBADJJCNP);
			AALAPKEGGNL.Add(FAGMGGJEEDO.AALAPKEGGNL);
			if (FAGMGGJEEDO.IAFJDOGNNLM != 0)
			{
				IAFJDOGNNLM = FAGMGGJEEDO.IAFJDOGNNLM;
			}
			NOIKBMKNGPH.Add(FAGMGGJEEDO.NOIKBMKNGPH);
			if (FAGMGGJEEDO.IENFAKKIPEM.Length != 0)
			{
				IENFAKKIPEM = FAGMGGJEEDO.IENFAKKIPEM;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HOKCAPFLJLH Clone()
	{
		return new HOKCAPFLJLH(this);
	}
}
