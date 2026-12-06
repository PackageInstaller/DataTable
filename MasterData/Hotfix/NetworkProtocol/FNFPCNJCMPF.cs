using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FNFPCNJCMPF : IMessage<FNFPCNJCMPF>, IMessage, IEquatable<FNFPCNJCMPF>, IDeepCloneable<FNFPCNJCMPF>, IBufferMessage
{
	private static readonly MessageParser<FNFPCNJCMPF> MMNJJHHIGGP = new MessageParser<FNFPCNJCMPF>(() => new FNFPCNJCMPF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ANLHFJNHCJM = 1;

	private bool ABLAMCOIDHJ;

	public const int NAAEALPODBD = 2;

	private uint NEDMDDDPJBC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FNFPCNJCMPF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RecordsReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool EMNEIGLHBFJ
	{
		get
		{
			return ABLAMCOIDHJ;
		}
		set
		{
			ABLAMCOIDHJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NLKHHNNHHPM
	{
		get
		{
			return NEDMDDDPJBC;
		}
		set
		{
			NEDMDDDPJBC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FNFPCNJCMPF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FNFPCNJCMPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EMNEIGLHBFJ != FAGMGGJEEDO.EMNEIGLHBFJ)
		{
			return false;
		}
		if (NLKHHNNHHPM != FAGMGGJEEDO.NLKHHNNHHPM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				EMNEIGLHBFJ = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				NLKHHNNHHPM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EMNEIGLHBFJ)
		{
			num += 2;
		}
		if (NLKHHNNHHPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLKHHNNHHPM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EMNEIGLHBFJ)
		{
			num ^= EMNEIGLHBFJ.GetHashCode();
		}
		if (NLKHHNNHHPM != 0)
		{
			num ^= NLKHHNNHHPM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FNFPCNJCMPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EMNEIGLHBFJ)
			{
				EMNEIGLHBFJ = FAGMGGJEEDO.EMNEIGLHBFJ;
			}
			if (FAGMGGJEEDO.NLKHHNNHHPM != 0)
			{
				NLKHHNNHHPM = FAGMGGJEEDO.NLKHHNNHHPM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FNFPCNJCMPF(FNFPCNJCMPF FAGMGGJEEDO)
		: this()
	{
		ABLAMCOIDHJ = FAGMGGJEEDO.ABLAMCOIDHJ;
		NEDMDDDPJBC = FAGMGGJEEDO.NEDMDDDPJBC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EMNEIGLHBFJ)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(EMNEIGLHBFJ);
		}
		if (NLKHHNNHHPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLKHHNNHHPM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FNFPCNJCMPF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FNFPCNJCMPF Clone()
	{
		return new FNFPCNJCMPF(this);
	}
}
