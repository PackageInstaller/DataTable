using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ACDMKNGNKNA : FNJFJGIKAEC, IMessage<ACDMKNGNKNA>, IMessage, IEquatable<ACDMKNGNKNA>, IDeepCloneable<ACDMKNGNKNA>
{
	private static readonly MessageParser<ACDMKNGNKNA> MMNJJHHIGGP = new MessageParser<ACDMKNGNKNA>(() => new ACDMKNGNKNA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JOAKMLCJJJK = 2;

	private JPKBLHJDOAI DPCKECGGBFM;

	[DebuggerNonUserCode]
	public static MessageParser<ACDMKNGNKNA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsIobjConditionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI AFONJBDNMLM
	{
		get
		{
			return DPCKECGGBFM;
		}
		set
		{
			DPCKECGGBFM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI EHMIPKAODCE => AFONJBDNMLM;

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
		if (DPCKECGGBFM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(AFONJBDNMLM);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ACDMKNGNKNA FAGMGGJEEDO)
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
		if (!object.Equals(AFONJBDNMLM, FAGMGGJEEDO.AFONJBDNMLM))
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
		if (DPCKECGGBFM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AFONJBDNMLM);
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
		if (DPCKECGGBFM != null)
		{
			num ^= AFONJBDNMLM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ACDMKNGNKNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.DPCKECGGBFM != null)
		{
			if (DPCKECGGBFM == null)
			{
				DPCKECGGBFM = new JPKBLHJDOAI();
			}
			AFONJBDNMLM.MergeFrom(FAGMGGJEEDO.AFONJBDNMLM);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ACDMKNGNKNA);
	}

	[DebuggerNonUserCode]
	public ACDMKNGNKNA(ACDMKNGNKNA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AFONJBDNMLM = ((FAGMGGJEEDO.DPCKECGGBFM != null) ? FAGMGGJEEDO.AFONJBDNMLM.Clone() : null);
	}

	[DebuggerNonUserCode]
	public ACDMKNGNKNA Clone()
	{
		return new ACDMKNGNKNA(this);
	}

	[DebuggerNonUserCode]
	public ACDMKNGNKNA()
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
			case 18u:
				if (DPCKECGGBFM == null)
				{
					DPCKECGGBFM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DPCKECGGBFM);
				break;
			}
		}
	}
}
