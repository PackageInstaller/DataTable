using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AGEHIDFGCLK : IMessage<AGEHIDFGCLK>, IMessage, IEquatable<AGEHIDFGCLK>, IDeepCloneable<AGEHIDFGCLK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AGEHIDFGCLK> MMNJJHHIGGP = new MessageParser<AGEHIDFGCLK>(() => new AGEHIDFGCLK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LHIFNNNOGNE = 1;

	private static readonly FieldCodec<uint> JGHEJGBHOFF = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> PLNLFFCOFFC = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AGEHIDFGCLK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(103);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> FNBBNBMIJLN => PLNLFFCOFFC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGEHIDFGCLK(AGEHIDFGCLK FAGMGGJEEDO)
		: this()
	{
		PLNLFFCOFFC = FAGMGGJEEDO.PLNLFFCOFFC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGEHIDFGCLK Clone()
	{
		return new AGEHIDFGCLK(this);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PLNLFFCOFFC.WriteTo(ref PIDKCNDGKEF, JGHEJGBHOFF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
	public bool Equals(AGEHIDFGCLK FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AGEHIDFGCLK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AGEHIDFGCLK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PLNLFFCOFFC.Add(FAGMGGJEEDO.PLNLFFCOFFC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGEHIDFGCLK()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 10442u;
	}
}
