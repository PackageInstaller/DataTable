using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MKNNMDHGJBJ : IMessage<MKNNMDHGJBJ>, IMessage, IEquatable<MKNNMDHGJBJ>, IDeepCloneable<MKNNMDHGJBJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MKNNMDHGJBJ> MMNJJHHIGGP = new MessageParser<MKNNMDHGJBJ>(() => new MKNNMDHGJBJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IBENKKCEHNG = 1;

	private static readonly MapField<long, ADPPDKOGFJL>.Codec BGPDIDKAIHG = new MapField<long, ADPPDKOGFJL>.Codec(FieldCodec.ForSFixed64(9u, 0L), FieldCodec.ForMessage(18u, ADPPDKOGFJL.IDHIIDONIOL), 10u);

	private readonly MapField<long, ADPPDKOGFJL> ELAHBGLKOHN = new MapField<long, ADPPDKOGFJL>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MKNNMDHGJBJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<long, ADPPDKOGFJL> PANNNCKPMGK => ELAHBGLKOHN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PANNNCKPMGK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
		ELAHBGLKOHN.WriteTo(ref PIDKCNDGKEF, BGPDIDKAIHG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MKNNMDHGJBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PANNNCKPMGK.Equals(FAGMGGJEEDO.PANNNCKPMGK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += ELAHBGLKOHN.CalculateSize(BGPDIDKAIHG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MKNNMDHGJBJ(MKNNMDHGJBJ FAGMGGJEEDO)
		: this()
	{
		ELAHBGLKOHN = FAGMGGJEEDO.ELAHBGLKOHN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MKNNMDHGJBJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MKNNMDHGJBJ Clone()
	{
		return new MKNNMDHGJBJ(this);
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
				ELAHBGLKOHN.AddEntriesFrom(ref NJLELAOLJLP, BGPDIDKAIHG);
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10406u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MKNNMDHGJBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ELAHBGLKOHN.Add(FAGMGGJEEDO.ELAHBGLKOHN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKNNMDHGJBJ);
	}
}
