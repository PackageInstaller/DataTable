using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GGPOOJKNIPL : IMessage<GGPOOJKNIPL>, IMessage, IEquatable<GGPOOJKNIPL>, IDeepCloneable<GGPOOJKNIPL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GGPOOJKNIPL> MMNJJHHIGGP = new MessageParser<GGPOOJKNIPL>(() => new GGPOOJKNIPL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LOLLOGLHPOK = 16;

	private static readonly MapField<uint, MMIMHKBMJOC>.Codec OAMKAPDBPBB = new MapField<uint, MMIMHKBMJOC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, MMIMHKBMJOC.IDHIIDONIOL), 130u);

	private readonly MapField<uint, MMIMHKBMJOC> POEAKMFBIOD = new MapField<uint, MMIMHKBMJOC>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GGPOOJKNIPL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, MMIMHKBMJOC> OJNPFOJLCJL => POEAKMFBIOD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += POEAKMFBIOD.CalculateSize(OAMKAPDBPBB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GGPOOJKNIPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			POEAKMFBIOD.Add(FAGMGGJEEDO.POEAKMFBIOD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GGPOOJKNIPL(GGPOOJKNIPL FAGMGGJEEDO)
		: this()
	{
		POEAKMFBIOD = FAGMGGJEEDO.POEAKMFBIOD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 130)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				POEAKMFBIOD.AddEntriesFrom(ref NJLELAOLJLP, OAMKAPDBPBB);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGPOOJKNIPL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GGPOOJKNIPL Clone()
	{
		return new GGPOOJKNIPL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GGPOOJKNIPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OJNPFOJLCJL.Equals(FAGMGGJEEDO.OJNPFOJLCJL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GGPOOJKNIPL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		POEAKMFBIOD.WriteTo(ref PIDKCNDGKEF, OAMKAPDBPBB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 10838u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OJNPFOJLCJL.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
