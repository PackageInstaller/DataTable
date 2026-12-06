using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IOCNNMBCDDE : FNJFJGIKAEC, IMessage<IOCNNMBCDDE>, IMessage, IEquatable<IOCNNMBCDDE>, IDeepCloneable<IOCNNMBCDDE>
{
	private static readonly MessageParser<IOCNNMBCDDE> MMNJJHHIGGP = new MessageParser<IOCNNMBCDDE>(() => new IOCNNMBCDDE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public static MessageParser<IOCNNMBCDDE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsQuestActivateConditionReflection.Descriptor.MessageTypes.get_Item(0);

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IOCNNMBCDDE);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IOCNNMBCDDE()
	{
	}

	[DebuggerNonUserCode]
	public IOCNNMBCDDE Clone()
	{
		return new IOCNNMBCDDE(this);
	}

	[DebuggerNonUserCode]
	public IOCNNMBCDDE(IOCNNMBCDDE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
	}

	[DebuggerNonUserCode]
	public bool Equals(IOCNNMBCDDE FAGMGGJEEDO)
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
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IOCNNMBCDDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null && FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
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
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num;
	}
}
