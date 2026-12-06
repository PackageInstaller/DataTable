using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NJKHENPIBDG : IMessage<NJKHENPIBDG>, IMessage, IEquatable<NJKHENPIBDG>, IDeepCloneable<NJKHENPIBDG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NJKHENPIBDG> MMNJJHHIGGP = new MessageParser<NJKHENPIBDG>(() => new NJKHENPIBDG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OBLDMOPANAO = 1;

	private static readonly MapField<uint, JICEMPFMNHH>.Codec KJACFKCJJGH = new MapField<uint, JICEMPFMNHH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JICEMPFMNHH.IDHIIDONIOL), 10u);

	private readonly MapField<uint, JICEMPFMNHH> DLHMKBHBBND = new MapField<uint, JICEMPFMNHH>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NJKHENPIBDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => CommandRoomReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JICEMPFMNHH> EEOJALBPEBP => DLHMKBHBBND;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NJKHENPIBDG Clone()
	{
		return new NJKHENPIBDG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EEOJALBPEBP.GetHashCode();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NJKHENPIBDG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12201u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += DLHMKBHBBND.CalculateSize(KJACFKCJJGH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NJKHENPIBDG(NJKHENPIBDG FAGMGGJEEDO)
		: this()
	{
		DLHMKBHBBND = FAGMGGJEEDO.DLHMKBHBBND.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NJKHENPIBDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EEOJALBPEBP.Equals(FAGMGGJEEDO.EEOJALBPEBP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NJKHENPIBDG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NJKHENPIBDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DLHMKBHBBND.Add(FAGMGGJEEDO.DLHMKBHBBND);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DLHMKBHBBND.WriteTo(ref PIDKCNDGKEF, KJACFKCJJGH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				DLHMKBHBBND.AddEntriesFrom(ref NJLELAOLJLP, KJACFKCJJGH);
			}
		}
	}
}
