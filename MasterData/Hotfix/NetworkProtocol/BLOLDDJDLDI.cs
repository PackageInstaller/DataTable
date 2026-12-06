using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BLOLDDJDLDI : IMessage<BLOLDDJDLDI>, IMessage, IEquatable<BLOLDDJDLDI>, IDeepCloneable<BLOLDDJDLDI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BLOLDDJDLDI> MMNJJHHIGGP = new MessageParser<BLOLDDJDLDI>(() => new BLOLDDJDLDI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BMECNJODHDL = 1;

	private static readonly FieldCodec<uint> JJOAAOOOMOE = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> AECKBIGEALN = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BLOLDDJDLDI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(30);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BLBICEMLHNO => AECKBIGEALN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AECKBIGEALN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += AECKBIGEALN.CalculateSize(JJOAAOOOMOE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BLOLDDJDLDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AECKBIGEALN.Equals(FAGMGGJEEDO.AECKBIGEALN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BLOLDDJDLDI Clone()
	{
		return new BLOLDDJDLDI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BLOLDDJDLDI(BLOLDDJDLDI FAGMGGJEEDO)
		: this()
	{
		AECKBIGEALN = FAGMGGJEEDO.AECKBIGEALN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AECKBIGEALN.WriteTo(ref PIDKCNDGKEF, JJOAAOOOMOE);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BLOLDDJDLDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AECKBIGEALN.Add(FAGMGGJEEDO.AECKBIGEALN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10447u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BLOLDDJDLDI()
	{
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
				AECKBIGEALN.AddEntriesFrom(ref NJLELAOLJLP, JJOAAOOOMOE);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLOLDDJDLDI);
	}
}
