using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FHBEIGOBLOF : IMessage<FHBEIGOBLOF>, IMessage, IEquatable<FHBEIGOBLOF>, IDeepCloneable<FHBEIGOBLOF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FHBEIGOBLOF> MMNJJHHIGGP = new MessageParser<FHBEIGOBLOF>(() => new FHBEIGOBLOF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CKCGDKDFBBJ = 1;

	private static readonly FieldCodec<uint> GCKHGAPMCOF = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> FCJOLMAHCII = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FHBEIGOBLOF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PHBEBDAEMBC => FCJOLMAHCII;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHBEIGOBLOF Clone()
	{
		return new FHBEIGOBLOF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FHBEIGOBLOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FCJOLMAHCII.Equals(FAGMGGJEEDO.FCJOLMAHCII))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FHBEIGOBLOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FCJOLMAHCII.Add(FAGMGGJEEDO.FCJOLMAHCII);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHBEIGOBLOF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += FCJOLMAHCII.CalculateSize(GCKHGAPMCOF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHBEIGOBLOF(FHBEIGOBLOF FAGMGGJEEDO)
		: this()
	{
		FCJOLMAHCII = FAGMGGJEEDO.FCJOLMAHCII.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				FCJOLMAHCII.AddEntriesFrom(ref NJLELAOLJLP, GCKHGAPMCOF);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FCJOLMAHCII.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FCJOLMAHCII.WriteTo(ref PIDKCNDGKEF, GCKHGAPMCOF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHBEIGOBLOF);
	}

	public uint KGGCAEPMFHB()
	{
		return 22009u;
	}
}
