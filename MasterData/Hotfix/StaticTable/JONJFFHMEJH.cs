using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JONJFFHMEJH : FNJFJGIKAEC, IMessage<JONJFFHMEJH>, IMessage, IEquatable<JONJFFHMEJH>, IDeepCloneable<JONJFFHMEJH>
{
	private static readonly MessageParser<JONJFFHMEJH> MMNJJHHIGGP = new MessageParser<JONJFFHMEJH>(() => new JONJFFHMEJH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LCJCGHNHCBI = 2;

	private uint EIGFLGJFGOJ;

	public const int DOLGAPKAKML = 3;

	private bool OOBBPCFMHLA;

	public const int KJAKEECCBLH = 4;

	private uint HANLHIKMBMG;

	[DebuggerNonUserCode]
	public static MessageParser<JONJFFHMEJH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PreparationCountdownReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JCMKJBJKJFE
	{
		get
		{
			return EIGFLGJFGOJ;
		}
		set
		{
			EIGFLGJFGOJ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PCPCHNNNNKN
	{
		get
		{
			return OOBBPCFMHLA;
		}
		set
		{
			OOBBPCFMHLA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OAPJGLHJMAA
	{
		get
		{
			return HANLHIKMBMG;
		}
		set
		{
			HANLHIKMBMG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CJEMMNAEPCF => JCMKJBJKJFE;

	public bool ALJGEACFGAG => PCPCHNNNNKN;

	public uint EIDINKKFLJE => OAPJGLHJMAA;

	[DebuggerNonUserCode]
	public JONJFFHMEJH(JONJFFHMEJH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EIGFLGJFGOJ = FAGMGGJEEDO.EIGFLGJFGOJ;
		OOBBPCFMHLA = FAGMGGJEEDO.OOBBPCFMHLA;
		HANLHIKMBMG = FAGMGGJEEDO.HANLHIKMBMG;
	}

	[DebuggerNonUserCode]
	public JONJFFHMEJH Clone()
	{
		return new JONJFFHMEJH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JONJFFHMEJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JCMKJBJKJFE != 0)
			{
				JCMKJBJKJFE = FAGMGGJEEDO.JCMKJBJKJFE;
			}
			if (FAGMGGJEEDO.PCPCHNNNNKN)
			{
				PCPCHNNNNKN = FAGMGGJEEDO.PCPCHNNNNKN;
			}
			if (FAGMGGJEEDO.OAPJGLHJMAA != 0)
			{
				OAPJGLHJMAA = FAGMGGJEEDO.OAPJGLHJMAA;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JONJFFHMEJH FAGMGGJEEDO)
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
		if (JCMKJBJKJFE != FAGMGGJEEDO.JCMKJBJKJFE)
		{
			return false;
		}
		if (PCPCHNNNNKN != FAGMGGJEEDO.PCPCHNNNNKN)
		{
			return false;
		}
		if (OAPJGLHJMAA != FAGMGGJEEDO.OAPJGLHJMAA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JCMKJBJKJFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JCMKJBJKJFE);
		}
		if (PCPCHNNNNKN)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(PCPCHNNNNKN);
		}
		if (OAPJGLHJMAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OAPJGLHJMAA);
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
		if (JCMKJBJKJFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCMKJBJKJFE);
		}
		if (PCPCHNNNNKN)
		{
			num += 2;
		}
		if (OAPJGLHJMAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OAPJGLHJMAA);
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
		if (JCMKJBJKJFE != 0)
		{
			num ^= JCMKJBJKJFE.GetHashCode();
		}
		if (PCPCHNNNNKN)
		{
			num ^= PCPCHNNNNKN.GetHashCode();
		}
		if (OAPJGLHJMAA != 0)
		{
			num ^= OAPJGLHJMAA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JONJFFHMEJH);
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
				JCMKJBJKJFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PCPCHNNNNKN = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				OAPJGLHJMAA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JONJFFHMEJH()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
