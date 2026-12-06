using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LIANPEFAGGO : IMessage<LIANPEFAGGO>, IMessage, IEquatable<LIANPEFAGGO>, IDeepCloneable<LIANPEFAGGO>, IBufferMessage
{
	private static readonly MessageParser<LIANPEFAGGO> MMNJJHHIGGP = new MessageParser<LIANPEFAGGO>(() => new LIANPEFAGGO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EKKLJCDNKEA = 1;

	private static readonly MapField<ulong, uint>.Codec HCEMGCOKGDL = new MapField<ulong, uint>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<ulong, uint> ICAOBPJPFBI = new MapField<ulong, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LIANPEFAGGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, uint> CJBLFEMMNPC => ICAOBPJPFBI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LIANPEFAGGO(LIANPEFAGGO FAGMGGJEEDO)
		: this()
	{
		ICAOBPJPFBI = FAGMGGJEEDO.ICAOBPJPFBI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LIANPEFAGGO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIANPEFAGGO()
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
	public int CalculateSize()
	{
		int num = 0;
		num += ICAOBPJPFBI.CalculateSize(HCEMGCOKGDL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LIANPEFAGGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ICAOBPJPFBI.Add(FAGMGGJEEDO.ICAOBPJPFBI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIANPEFAGGO Clone()
	{
		return new LIANPEFAGGO(this);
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
				ICAOBPJPFBI.AddEntriesFrom(ref NJLELAOLJLP, HCEMGCOKGDL);
			}
		}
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
		ICAOBPJPFBI.WriteTo(ref PIDKCNDGKEF, HCEMGCOKGDL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LIANPEFAGGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CJBLFEMMNPC.Equals(FAGMGGJEEDO.CJBLFEMMNPC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CJBLFEMMNPC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
