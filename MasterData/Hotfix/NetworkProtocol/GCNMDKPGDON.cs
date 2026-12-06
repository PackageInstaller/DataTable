using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GCNMDKPGDON : IMessage<GCNMDKPGDON>, IMessage, IEquatable<GCNMDKPGDON>, IDeepCloneable<GCNMDKPGDON>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GCNMDKPGDON> MMNJJHHIGGP = new MessageParser<GCNMDKPGDON>(() => new GCNMDKPGDON());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GPAHCEKJFDJ = 1;

	private static readonly FieldCodec<uint> DCGMHFEFHLL = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> KNKIHEFAGNA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GCNMDKPGDON> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomReflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PCILPNCKCPP => KNKIHEFAGNA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GCNMDKPGDON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KNKIHEFAGNA.Add(FAGMGGJEEDO.KNKIHEFAGNA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KNKIHEFAGNA.WriteTo(ref PIDKCNDGKEF, DCGMHFEFHLL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GCNMDKPGDON FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	public uint KGGCAEPMFHB()
	{
		return 22032u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GCNMDKPGDON(GCNMDKPGDON FAGMGGJEEDO)
		: this()
	{
		KNKIHEFAGNA = FAGMGGJEEDO.KNKIHEFAGNA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCNMDKPGDON()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCNMDKPGDON);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCNMDKPGDON Clone()
	{
		return new GCNMDKPGDON(this);
	}
}
