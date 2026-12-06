using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GODMBHJLDDM : IMessage<GODMBHJLDDM>, IMessage, IEquatable<GODMBHJLDDM>, IDeepCloneable<GODMBHJLDDM>, IBufferMessage
{
	private static readonly MessageParser<GODMBHJLDDM> MMNJJHHIGGP = new MessageParser<GODMBHJLDDM>(() => new GODMBHJLDDM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFHPPJOEENC = 1;

	private static readonly MapField<uint, OEBPJAJALDB>.Codec CFJKMIDDPBD = new MapField<uint, OEBPJAJALDB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, OEBPJAJALDB.IDHIIDONIOL), 10u);

	private readonly MapField<uint, OEBPJAJALDB> ABGMKHNLNEM = new MapField<uint, OEBPJAJALDB>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GODMBHJLDDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, OEBPJAJALDB> NOGJEPCBLJO => ABGMKHNLNEM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GODMBHJLDDM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GODMBHJLDDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ABGMKHNLNEM.Add(FAGMGGJEEDO.ABGMKHNLNEM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ABGMKHNLNEM.WriteTo(ref PIDKCNDGKEF, CFJKMIDDPBD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GODMBHJLDDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NOGJEPCBLJO.Equals(FAGMGGJEEDO.NOGJEPCBLJO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GODMBHJLDDM()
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
				ABGMKHNLNEM.AddEntriesFrom(ref NJLELAOLJLP, CFJKMIDDPBD);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += ABGMKHNLNEM.CalculateSize(CFJKMIDDPBD);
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
		num ^= NOGJEPCBLJO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GODMBHJLDDM(GODMBHJLDDM FAGMGGJEEDO)
		: this()
	{
		ABGMKHNLNEM = FAGMGGJEEDO.ABGMKHNLNEM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GODMBHJLDDM Clone()
	{
		return new GODMBHJLDDM(this);
	}
}
