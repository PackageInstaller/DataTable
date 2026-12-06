using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JEGLJFCKHAA : FNJFJGIKAEC, IMessage<JEGLJFCKHAA>, IMessage, IEquatable<JEGLJFCKHAA>, IDeepCloneable<JEGLJFCKHAA>
{
	private static readonly MessageParser<JEGLJFCKHAA> MMNJJHHIGGP = new MessageParser<JEGLJFCKHAA>(() => new JEGLJFCKHAA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PEPMNEHMLJJ = 2;

	private int OMDLJCODIMJ;

	[DebuggerNonUserCode]
	public static MessageParser<JEGLJFCKHAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FuncPropertyRateReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int IHJNPOLLNOI
	{
		get
		{
			return OMDLJCODIMJ;
		}
		set
		{
			OMDLJCODIMJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int KJLLGLKOOPK => IHJNPOLLNOI;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IHJNPOLLNOI != 0)
		{
			num ^= IHJNPOLLNOI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IHJNPOLLNOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(IHJNPOLLNOI);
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
				IHJNPOLLNOI = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JEGLJFCKHAA FAGMGGJEEDO)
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
		if (IHJNPOLLNOI != FAGMGGJEEDO.IHJNPOLLNOI)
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
		if (IHJNPOLLNOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IHJNPOLLNOI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JEGLJFCKHAA()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JEGLJFCKHAA);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JEGLJFCKHAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IHJNPOLLNOI != 0)
			{
				IHJNPOLLNOI = FAGMGGJEEDO.IHJNPOLLNOI;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JEGLJFCKHAA(JEGLJFCKHAA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OMDLJCODIMJ = FAGMGGJEEDO.OMDLJCODIMJ;
	}

	[DebuggerNonUserCode]
	public JEGLJFCKHAA Clone()
	{
		return new JEGLJFCKHAA(this);
	}
}
