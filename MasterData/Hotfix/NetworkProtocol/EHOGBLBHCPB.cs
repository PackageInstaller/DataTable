using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EHOGBLBHCPB : IMessage<EHOGBLBHCPB>, IMessage, IEquatable<EHOGBLBHCPB>, IDeepCloneable<EHOGBLBHCPB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EHOGBLBHCPB> MMNJJHHIGGP = new MessageParser<EHOGBLBHCPB>(() => new EHOGBLBHCPB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EDEPKCKJCJC = 1;

	private static readonly FieldCodec<ulong> HCHCJNCPIOD = FieldCodec.ForUInt64(10u);

	private readonly RepeatedField<ulong> CJHLLCFFFDP = new RepeatedField<ulong>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EHOGBLBHCPB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(77);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> AILLJFKNAEJ => CJHLLCFFFDP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EHOGBLBHCPB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CJHLLCFFFDP.WriteTo(ref PIDKCNDGKEF, HCHCJNCPIOD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EHOGBLBHCPB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CJHLLCFFFDP.Equals(FAGMGGJEEDO.CJHLLCFFFDP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHOGBLBHCPB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EHOGBLBHCPB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CJHLLCFFFDP.Add(FAGMGGJEEDO.CJHLLCFFFDP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		num ^= CJHLLCFFFDP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				CJHLLCFFFDP.AddEntriesFrom(ref NJLELAOLJLP, HCHCJNCPIOD);
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 20027u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CJHLLCFFFDP.CalculateSize(HCHCJNCPIOD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHOGBLBHCPB(EHOGBLBHCPB FAGMGGJEEDO)
		: this()
	{
		CJHLLCFFFDP = FAGMGGJEEDO.CJHLLCFFFDP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHOGBLBHCPB Clone()
	{
		return new EHOGBLBHCPB(this);
	}
}
