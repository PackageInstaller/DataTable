using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AGCFGEGKAGE : FNJFJGIKAEC, IMessage<AGCFGEGKAGE>, IMessage, IEquatable<AGCFGEGKAGE>, IDeepCloneable<AGCFGEGKAGE>
{
	private static readonly MessageParser<AGCFGEGKAGE> MMNJJHHIGGP = new MessageParser<AGCFGEGKAGE>(() => new AGCFGEGKAGE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IBKALDKJHKM = 2;

	private string EDFNOJCIMCH = "";

	public const int AEPCACLHIPL = 3;

	private string OCABMKKHOGM = "";

	public const int NLGNELMEGHM = 4;

	private string IGKIPKCHJEB = "";

	[DebuggerNonUserCode]
	public static MessageParser<AGCFGEGKAGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaOptionalReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NGJGPIPFKIA
	{
		get
		{
			return EDFNOJCIMCH;
		}
		set
		{
			EDFNOJCIMCH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IFNONMEJKOE
	{
		get
		{
			return OCABMKKHOGM;
		}
		set
		{
			OCABMKKHOGM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HBCDMJGECOA
	{
		get
		{
			return IGKIPKCHJEB;
		}
		set
		{
			IGKIPKCHJEB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string GKGBOLBIGLJ => NGJGPIPFKIA;

	public string BOMCFIJHLCF => IFNONMEJKOE;

	public string JJJCIPHCKHN => HBCDMJGECOA;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AGCFGEGKAGE);
	}

	[DebuggerNonUserCode]
	public AGCFGEGKAGE(AGCFGEGKAGE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EDFNOJCIMCH = FAGMGGJEEDO.EDFNOJCIMCH;
		OCABMKKHOGM = FAGMGGJEEDO.OCABMKKHOGM;
		IGKIPKCHJEB = FAGMGGJEEDO.IGKIPKCHJEB;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NGJGPIPFKIA.Length != 0)
		{
			num ^= NGJGPIPFKIA.GetHashCode();
		}
		if (IFNONMEJKOE.Length != 0)
		{
			num ^= IFNONMEJKOE.GetHashCode();
		}
		if (HBCDMJGECOA.Length != 0)
		{
			num ^= HBCDMJGECOA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NGJGPIPFKIA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NGJGPIPFKIA);
		}
		if (IFNONMEJKOE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IFNONMEJKOE);
		}
		if (HBCDMJGECOA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HBCDMJGECOA);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public AGCFGEGKAGE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(AGCFGEGKAGE FAGMGGJEEDO)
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
		if (NGJGPIPFKIA != FAGMGGJEEDO.NGJGPIPFKIA)
		{
			return false;
		}
		if (IFNONMEJKOE != FAGMGGJEEDO.IFNONMEJKOE)
		{
			return false;
		}
		if (HBCDMJGECOA != FAGMGGJEEDO.HBCDMJGECOA)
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NGJGPIPFKIA = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				IFNONMEJKOE = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				HBCDMJGECOA = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AGCFGEGKAGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NGJGPIPFKIA.Length != 0)
			{
				NGJGPIPFKIA = FAGMGGJEEDO.NGJGPIPFKIA;
			}
			if (FAGMGGJEEDO.IFNONMEJKOE.Length != 0)
			{
				IFNONMEJKOE = FAGMGGJEEDO.IFNONMEJKOE;
			}
			if (FAGMGGJEEDO.HBCDMJGECOA.Length != 0)
			{
				HBCDMJGECOA = FAGMGGJEEDO.HBCDMJGECOA;
			}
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
		if (NGJGPIPFKIA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NGJGPIPFKIA);
		}
		if (IFNONMEJKOE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IFNONMEJKOE);
		}
		if (HBCDMJGECOA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(HBCDMJGECOA);
		}
	}

	[DebuggerNonUserCode]
	public AGCFGEGKAGE Clone()
	{
		return new AGCFGEGKAGE(this);
	}
}
