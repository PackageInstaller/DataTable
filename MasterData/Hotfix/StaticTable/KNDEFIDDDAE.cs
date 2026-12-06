using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KNDEFIDDDAE : FNJFJGIKAEC, IMessage<KNDEFIDDDAE>, IMessage, IEquatable<KNDEFIDDDAE>, IDeepCloneable<KNDEFIDDDAE>
{
	private static readonly MessageParser<KNDEFIDDDAE> MMNJJHHIGGP = new MessageParser<KNDEFIDDDAE>(() => new KNDEFIDDDAE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EIPGGCODFGE = 2;

	private uint KONEMGMDFBB;

	[DebuggerNonUserCode]
	public static MessageParser<KNDEFIDDDAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LotteryV2PhaseBelongReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DNDKEOHFOGL
	{
		get
		{
			return KONEMGMDFBB;
		}
		set
		{
			KONEMGMDFBB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EIHBLNKMIKN => DNDKEOHFOGL;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DNDKEOHFOGL != 0)
		{
			num ^= DNDKEOHFOGL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KNDEFIDDDAE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KNDEFIDDDAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DNDKEOHFOGL != 0)
			{
				DNDKEOHFOGL = FAGMGGJEEDO.DNDKEOHFOGL;
			}
		}
	}

	[DebuggerNonUserCode]
	public KNDEFIDDDAE Clone()
	{
		return new KNDEFIDDDAE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KNDEFIDDDAE FAGMGGJEEDO)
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
		if (DNDKEOHFOGL != FAGMGGJEEDO.DNDKEOHFOGL)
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

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DNDKEOHFOGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DNDKEOHFOGL);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNDEFIDDDAE);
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
				DNDKEOHFOGL = NJLELAOLJLP.ReadUInt32();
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
		if (DNDKEOHFOGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNDKEOHFOGL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KNDEFIDDDAE(KNDEFIDDDAE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KONEMGMDFBB = FAGMGGJEEDO.KONEMGMDFBB;
	}
}
