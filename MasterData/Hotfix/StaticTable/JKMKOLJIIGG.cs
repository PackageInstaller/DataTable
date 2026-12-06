using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JKMKOLJIIGG : FNJFJGIKAEC, IMessage<JKMKOLJIIGG>, IMessage, IEquatable<JKMKOLJIIGG>, IDeepCloneable<JKMKOLJIIGG>
{
	private static readonly MessageParser<JKMKOLJIIGG> MMNJJHHIGGP = new MessageParser<JKMKOLJIIGG>(() => new JKMKOLJIIGG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DPHNMAENKNN = 2;

	private string EDIBCJPAIDI = "";

	public const int LNALPLINMAC = 3;

	private string MGJNPELIBCP = "";

	[DebuggerNonUserCode]
	public static MessageParser<JKMKOLJIIGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAvgPlotReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PGOIBKFGLIA
	{
		get
		{
			return EDIBCJPAIDI;
		}
		set
		{
			EDIBCJPAIDI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GPEKJDPNFKE
	{
		get
		{
			return MGJNPELIBCP;
		}
		set
		{
			MGJNPELIBCP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string DJAJFGJAAFC => PGOIBKFGLIA;

	public string DGGEHBFKFJN => GPEKJDPNFKE;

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
				PGOIBKFGLIA = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				GPEKJDPNFKE = NJLELAOLJLP.ReadString();
				break;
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
		if (PGOIBKFGLIA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(PGOIBKFGLIA);
		}
		if (GPEKJDPNFKE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GPEKJDPNFKE);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKMKOLJIIGG);
	}

	[DebuggerNonUserCode]
	public JKMKOLJIIGG Clone()
	{
		return new JKMKOLJIIGG(this);
	}

	[DebuggerNonUserCode]
	public JKMKOLJIIGG(JKMKOLJIIGG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EDIBCJPAIDI = FAGMGGJEEDO.EDIBCJPAIDI;
		MGJNPELIBCP = FAGMGGJEEDO.MGJNPELIBCP;
	}

	[DebuggerNonUserCode]
	public JKMKOLJIIGG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKMKOLJIIGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PGOIBKFGLIA.Length != 0)
			{
				PGOIBKFGLIA = FAGMGGJEEDO.PGOIBKFGLIA;
			}
			if (FAGMGGJEEDO.GPEKJDPNFKE.Length != 0)
			{
				GPEKJDPNFKE = FAGMGGJEEDO.GPEKJDPNFKE;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JKMKOLJIIGG FAGMGGJEEDO)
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
		if (PGOIBKFGLIA != FAGMGGJEEDO.PGOIBKFGLIA)
		{
			return false;
		}
		if (GPEKJDPNFKE != FAGMGGJEEDO.GPEKJDPNFKE)
		{
			return false;
		}
		return true;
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
		if (PGOIBKFGLIA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PGOIBKFGLIA);
		}
		if (GPEKJDPNFKE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPEKJDPNFKE);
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
		if (PGOIBKFGLIA.Length != 0)
		{
			num ^= PGOIBKFGLIA.GetHashCode();
		}
		if (GPEKJDPNFKE.Length != 0)
		{
			num ^= GPEKJDPNFKE.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
