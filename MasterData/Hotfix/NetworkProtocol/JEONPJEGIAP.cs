using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JEONPJEGIAP : IMessage<JEONPJEGIAP>, IMessage, IEquatable<JEONPJEGIAP>, IDeepCloneable<JEONPJEGIAP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JEONPJEGIAP> MMNJJHHIGGP = new MessageParser<JEONPJEGIAP>(() => new JEONPJEGIAP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GPAHCEKJFDJ = 1;

	private static readonly FieldCodec<uint> DCGMHFEFHLL = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> KNKIHEFAGNA = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JEONPJEGIAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(84);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PCILPNCKCPP => KNKIHEFAGNA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JEONPJEGIAP(JEONPJEGIAP FAGMGGJEEDO)
		: this()
	{
		KNKIHEFAGNA = FAGMGGJEEDO.KNKIHEFAGNA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JEONPJEGIAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KNKIHEFAGNA.Equals(FAGMGGJEEDO.KNKIHEFAGNA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JEONPJEGIAP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JEONPJEGIAP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JEONPJEGIAP Clone()
	{
		return new JEONPJEGIAP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JEONPJEGIAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KNKIHEFAGNA.Add(FAGMGGJEEDO.KNKIHEFAGNA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KNKIHEFAGNA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += KNKIHEFAGNA.CalculateSize(DCGMHFEFHLL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				KNKIHEFAGNA.AddEntriesFrom(ref NJLELAOLJLP, DCGMHFEFHLL);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KNKIHEFAGNA.WriteTo(ref PIDKCNDGKEF, DCGMHFEFHLL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29124u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
