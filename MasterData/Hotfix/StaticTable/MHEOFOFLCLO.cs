using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MHEOFOFLCLO : FNJFJGIKAEC, IMessage<MHEOFOFLCLO>, IMessage, IEquatable<MHEOFOFLCLO>, IDeepCloneable<MHEOFOFLCLO>
{
	private static readonly MessageParser<MHEOFOFLCLO> MMNJJHHIGGP = new MessageParser<MHEOFOFLCLO>(() => new MHEOFOFLCLO());

	public const int PLOOBDHHDCP = 1;

	private uint ABCLGLDOPCP;

	[DebuggerNonUserCode]
	public static MessageParser<MHEOFOFLCLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AiGlobalReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KEJFCCDBMFF
	{
		get
		{
			return ABCLGLDOPCP;
		}
		set
		{
			ABCLGLDOPCP = value;
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KEJFCCDBMFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEJFCCDBMFF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MHEOFOFLCLO Clone()
	{
		return new MHEOFOFLCLO(this);
	}

	[DebuggerNonUserCode]
	public MHEOFOFLCLO(MHEOFOFLCLO FAGMGGJEEDO)
		: this()
	{
		ABCLGLDOPCP = FAGMGGJEEDO.ABCLGLDOPCP;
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
				KEJFCCDBMFF = NJLELAOLJLP.ReadUInt32();
			}
		}
	}

	[DebuggerNonUserCode]
	public MHEOFOFLCLO()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MHEOFOFLCLO);
	}

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MHEOFOFLCLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null && FAGMGGJEEDO.KEJFCCDBMFF != 0)
		{
			KEJFCCDBMFF = FAGMGGJEEDO.KEJFCCDBMFF;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MHEOFOFLCLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KEJFCCDBMFF != FAGMGGJEEDO.KEJFCCDBMFF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KEJFCCDBMFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KEJFCCDBMFF);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KEJFCCDBMFF != 0)
		{
			num ^= KEJFCCDBMFF.GetHashCode();
		}
		return num;
	}
}
