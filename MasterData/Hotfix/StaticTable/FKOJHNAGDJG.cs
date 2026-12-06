using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FKOJHNAGDJG : FNJFJGIKAEC, IMessage<FKOJHNAGDJG>, IMessage, IEquatable<FKOJHNAGDJG>, IDeepCloneable<FKOJHNAGDJG>
{
	private static readonly MessageParser<FKOJHNAGDJG> MMNJJHHIGGP = new MessageParser<FKOJHNAGDJG>(() => new FKOJHNAGDJG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AKMBAFCGNOA = 2;

	private uint GJBDNFADIEA;

	public const int OFKJFHPCGIK = 3;

	private string FLNBBFMKILD = "";

	public const int FDNKCIDOFKF = 4;

	private string PLPEKEPPGGP = "";

	public const int DLJPHHIFAEM = 5;

	private uint CGDKPIPLKMF;

	public const int DLIDOPPJGDH = 6;

	private uint HCBJODBMHIK;

	[DebuggerNonUserCode]
	public static MessageParser<FKOJHNAGDJG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2NodeLibraryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FFENOJABKGG
	{
		get
		{
			return GJBDNFADIEA;
		}
		set
		{
			GJBDNFADIEA = value;
		}
	}

	[DebuggerNonUserCode]
	public string HLONONMPEDJ
	{
		get
		{
			return FLNBBFMKILD;
		}
		set
		{
			FLNBBFMKILD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KNHKDNILIGG
	{
		get
		{
			return PLPEKEPPGGP;
		}
		set
		{
			PLPEKEPPGGP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IHAAMANEKNM
	{
		get
		{
			return CGDKPIPLKMF;
		}
		set
		{
			CGDKPIPLKMF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OPGKAGOHAHF => FFENOJABKGG;

	public string AGELEMNMBKM => HLONONMPEDJ;

	public string DDDLFFNACGN => KNHKDNILIGG;

	public uint MEOBLINMHAE => IHAAMANEKNM;

	public uint BLBAOLKJKLI => DDFILLABJKL;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FFENOJABKGG != 0)
		{
			num ^= FFENOJABKGG.GetHashCode();
		}
		if (HLONONMPEDJ.Length != 0)
		{
			num ^= HLONONMPEDJ.GetHashCode();
		}
		if (KNHKDNILIGG.Length != 0)
		{
			num ^= KNHKDNILIGG.GetHashCode();
		}
		if (IHAAMANEKNM != 0)
		{
			num ^= IHAAMANEKNM.GetHashCode();
		}
		if (DDFILLABJKL != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKOJHNAGDJG);
	}

	[DebuggerNonUserCode]
	public bool Equals(FKOJHNAGDJG FAGMGGJEEDO)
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
		if (FFENOJABKGG != FAGMGGJEEDO.FFENOJABKGG)
		{
			return false;
		}
		if (HLONONMPEDJ != FAGMGGJEEDO.HLONONMPEDJ)
		{
			return false;
		}
		if (KNHKDNILIGG != FAGMGGJEEDO.KNHKDNILIGG)
		{
			return false;
		}
		if (IHAAMANEKNM != FAGMGGJEEDO.IHAAMANEKNM)
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FKOJHNAGDJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FFENOJABKGG != 0)
			{
				FFENOJABKGG = FAGMGGJEEDO.FFENOJABKGG;
			}
			if (FAGMGGJEEDO.HLONONMPEDJ.Length != 0)
			{
				HLONONMPEDJ = FAGMGGJEEDO.HLONONMPEDJ;
			}
			if (FAGMGGJEEDO.KNHKDNILIGG.Length != 0)
			{
				KNHKDNILIGG = FAGMGGJEEDO.KNHKDNILIGG;
			}
			if (FAGMGGJEEDO.IHAAMANEKNM != 0)
			{
				IHAAMANEKNM = FAGMGGJEEDO.IHAAMANEKNM;
			}
			if (FAGMGGJEEDO.DDFILLABJKL != 0)
			{
				DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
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
		if (FFENOJABKGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFENOJABKGG);
		}
		if (HLONONMPEDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HLONONMPEDJ);
		}
		if (KNHKDNILIGG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KNHKDNILIGG);
		}
		if (IHAAMANEKNM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHAAMANEKNM);
		}
		if (DDFILLABJKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDFILLABJKL);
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
		if (FFENOJABKGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FFENOJABKGG);
		}
		if (HLONONMPEDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HLONONMPEDJ);
		}
		if (KNHKDNILIGG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(KNHKDNILIGG);
		}
		if (IHAAMANEKNM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IHAAMANEKNM);
		}
		if (DDFILLABJKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DDFILLABJKL);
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
			case 16u:
				FFENOJABKGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				HLONONMPEDJ = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				KNHKDNILIGG = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				IHAAMANEKNM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				DDFILLABJKL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FKOJHNAGDJG Clone()
	{
		return new FKOJHNAGDJG(this);
	}

	[DebuggerNonUserCode]
	public FKOJHNAGDJG(FKOJHNAGDJG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GJBDNFADIEA = FAGMGGJEEDO.GJBDNFADIEA;
		FLNBBFMKILD = FAGMGGJEEDO.FLNBBFMKILD;
		PLPEKEPPGGP = FAGMGGJEEDO.PLPEKEPPGGP;
		CGDKPIPLKMF = FAGMGGJEEDO.CGDKPIPLKMF;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FKOJHNAGDJG()
	{
	}
}
