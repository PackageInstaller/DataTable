using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OFEHPCLIOJD : IMessage<OFEHPCLIOJD>, IMessage, IEquatable<OFEHPCLIOJD>, IDeepCloneable<OFEHPCLIOJD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OFEHPCLIOJD> MMNJJHHIGGP = new MessageParser<OFEHPCLIOJD>(() => new OFEHPCLIOJD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LHIFNNNOGNE = 1;

	private static readonly FieldCodec<uint> JGHEJGBHOFF = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> PLNLFFCOFFC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OFEHPCLIOJD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FNBBNBMIJLN => PLNLFFCOFFC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PLNLFFCOFFC.WriteTo(ref PIDKCNDGKEF, JGHEJGBHOFF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				PLNLFFCOFFC.AddEntriesFrom(ref NJLELAOLJLP, JGHEJGBHOFF);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OFEHPCLIOJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PLNLFFCOFFC.Equals(FAGMGGJEEDO.PLNLFFCOFFC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OFEHPCLIOJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PLNLFFCOFFC.Add(FAGMGGJEEDO.PLNLFFCOFFC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
		num += PLNLFFCOFFC.CalculateSize(JGHEJGBHOFF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PLNLFFCOFFC.GetHashCode();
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

	public uint KGGCAEPMFHB()
	{
		return 22022u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OFEHPCLIOJD(OFEHPCLIOJD FAGMGGJEEDO)
		: this()
	{
		PLNLFFCOFFC = FAGMGGJEEDO.PLNLFFCOFFC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OFEHPCLIOJD()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFEHPCLIOJD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OFEHPCLIOJD Clone()
	{
		return new OFEHPCLIOJD(this);
	}
}
