using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DMIDLEFFLLL : IMessage<DMIDLEFFLLL>, IMessage, IEquatable<DMIDLEFFLLL>, IDeepCloneable<DMIDLEFFLLL>, IBufferMessage
{
	private static readonly MessageParser<DMIDLEFFLLL> MMNJJHHIGGP = new MessageParser<DMIDLEFFLLL>(() => new DMIDLEFFLLL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MMECJADBONA = 1;

	private static readonly FieldCodec<int> AAEMKEFPNCN = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> OFPIHMKKMNC = new RepeatedField<int>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DMIDLEFFLLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StorageReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> JHDJHHEDLPM => OFPIHMKKMNC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DMIDLEFFLLL(DMIDLEFFLLL FAGMGGJEEDO)
		: this()
	{
		OFPIHMKKMNC = FAGMGGJEEDO.OFPIHMKKMNC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DMIDLEFFLLL Clone()
	{
		return new DMIDLEFFLLL(this);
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
				OFPIHMKKMNC.AddEntriesFrom(ref NJLELAOLJLP, AAEMKEFPNCN);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DMIDLEFFLLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OFPIHMKKMNC.Add(FAGMGGJEEDO.OFPIHMKKMNC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DMIDLEFFLLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OFPIHMKKMNC.Equals(FAGMGGJEEDO.OFPIHMKKMNC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DMIDLEFFLLL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += OFPIHMKKMNC.CalculateSize(AAEMKEFPNCN);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OFPIHMKKMNC.GetHashCode();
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
		OFPIHMKKMNC.WriteTo(ref PIDKCNDGKEF, AAEMKEFPNCN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DMIDLEFFLLL);
	}
}
