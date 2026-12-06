using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KBKDCPKCMCA : IMessage<KBKDCPKCMCA>, IMessage, IEquatable<KBKDCPKCMCA>, IDeepCloneable<KBKDCPKCMCA>, IBufferMessage
{
	private static readonly MessageParser<KBKDCPKCMCA> MMNJJHHIGGP = new MessageParser<KBKDCPKCMCA>(() => new KBKDCPKCMCA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PBEHKJNADGF = 1;

	private static readonly FieldCodec<MLMMPABNOGP> BEODJPLHDPO = FieldCodec.ForMessage(10u, MLMMPABNOGP.IDHIIDONIOL);

	private readonly RepeatedField<MLMMPABNOGP> BPCFBHIJJNK = new RepeatedField<MLMMPABNOGP>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KBKDCPKCMCA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MLMMPABNOGP> PCADMFCELAG => BPCFBHIJJNK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KBKDCPKCMCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BPCFBHIJJNK.Equals(FAGMGGJEEDO.BPCFBHIJJNK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KBKDCPKCMCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BPCFBHIJJNK.Add(FAGMGGJEEDO.BPCFBHIJJNK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BPCFBHIJJNK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBKDCPKCMCA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BPCFBHIJJNK.WriteTo(ref PIDKCNDGKEF, BEODJPLHDPO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KBKDCPKCMCA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				BPCFBHIJJNK.AddEntriesFrom(ref NJLELAOLJLP, BEODJPLHDPO);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KBKDCPKCMCA(KBKDCPKCMCA FAGMGGJEEDO)
		: this()
	{
		BPCFBHIJJNK = FAGMGGJEEDO.BPCFBHIJJNK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KBKDCPKCMCA Clone()
	{
		return new KBKDCPKCMCA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BPCFBHIJJNK.CalculateSize(BEODJPLHDPO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
