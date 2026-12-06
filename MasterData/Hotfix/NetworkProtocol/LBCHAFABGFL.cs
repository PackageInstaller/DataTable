using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LBCHAFABGFL : IMessage<LBCHAFABGFL>, IMessage, IEquatable<LBCHAFABGFL>, IDeepCloneable<LBCHAFABGFL>, IBufferMessage
{
	private static readonly MessageParser<LBCHAFABGFL> MMNJJHHIGGP = new MessageParser<LBCHAFABGFL>(() => new LBCHAFABGFL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GANJKIFJGNL = 1;

	private static readonly FieldCodec<uint> PGCOAHMKLIC = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> HMDNPLIMFDN = new RepeatedField<uint>();

	public const int JDNIPPKABJF = 2;

	private static readonly FieldCodec<uint> EDAOHAGHDJJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JBBNNLIKCDD = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LBCHAFABGFL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MPBGKOFLLMF.AJBGJDMNCDO.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> BMIIGAFHLBN => HMDNPLIMFDN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> FPLOMGLLEOP => JBBNNLIKCDD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
			case 10u:
				HMDNPLIMFDN.AddEntriesFrom(ref NJLELAOLJLP, PGCOAHMKLIC);
				break;
			case 16u:
			case 18u:
				JBBNNLIKCDD.AddEntriesFrom(ref NJLELAOLJLP, EDAOHAGHDJJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LBCHAFABGFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HMDNPLIMFDN.Equals(FAGMGGJEEDO.HMDNPLIMFDN))
		{
			return false;
		}
		if (!JBBNNLIKCDD.Equals(FAGMGGJEEDO.JBBNNLIKCDD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HMDNPLIMFDN.WriteTo(ref PIDKCNDGKEF, PGCOAHMKLIC);
		JBBNNLIKCDD.WriteTo(ref PIDKCNDGKEF, EDAOHAGHDJJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LBCHAFABGFL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LBCHAFABGFL Clone()
	{
		return new LBCHAFABGFL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LBCHAFABGFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HMDNPLIMFDN.Add(FAGMGGJEEDO.HMDNPLIMFDN);
			JBBNNLIKCDD.Add(FAGMGGJEEDO.JBBNNLIKCDD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LBCHAFABGFL(LBCHAFABGFL FAGMGGJEEDO)
		: this()
	{
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN.Clone();
		JBBNNLIKCDD = FAGMGGJEEDO.JBBNNLIKCDD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HMDNPLIMFDN.GetHashCode();
		num ^= JBBNNLIKCDD.GetHashCode();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBCHAFABGFL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += HMDNPLIMFDN.CalculateSize(PGCOAHMKLIC);
		num += JBBNNLIKCDD.CalculateSize(EDAOHAGHDJJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
