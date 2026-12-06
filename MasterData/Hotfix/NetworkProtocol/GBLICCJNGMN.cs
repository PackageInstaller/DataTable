using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GBLICCJNGMN : IMessage<GBLICCJNGMN>, IMessage, IEquatable<GBLICCJNGMN>, IDeepCloneable<GBLICCJNGMN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GBLICCJNGMN> MMNJJHHIGGP = new MessageParser<GBLICCJNGMN>(() => new GBLICCJNGMN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NNFDMCPBOEB = 1;

	private static readonly FieldCodec<uint> EICEPGOEMPK = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> HEILCPMOBDB = new RepeatedField<uint>();

	public const int PEIIGNBPOHJ = 2;

	private static readonly FieldCodec<uint> FIDODHIEAHD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KHEEOFPFKDA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GBLICCJNGMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(67);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> HOAMFKGHPFJ => HEILCPMOBDB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GHHHNLFNOHF => KHEEOFPFKDA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBLICCJNGMN()
	{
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
		num += HEILCPMOBDB.CalculateSize(EICEPGOEMPK);
		num += KHEEOFPFKDA.CalculateSize(FIDODHIEAHD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				HEILCPMOBDB.AddEntriesFrom(ref NJLELAOLJLP, EICEPGOEMPK);
				break;
			case 16u:
			case 18u:
				KHEEOFPFKDA.AddEntriesFrom(ref NJLELAOLJLP, FIDODHIEAHD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GBLICCJNGMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HEILCPMOBDB.Add(FAGMGGJEEDO.HEILCPMOBDB);
			KHEEOFPFKDA.Add(FAGMGGJEEDO.KHEEOFPFKDA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBLICCJNGMN(GBLICCJNGMN FAGMGGJEEDO)
		: this()
	{
		HEILCPMOBDB = FAGMGGJEEDO.HEILCPMOBDB.Clone();
		KHEEOFPFKDA = FAGMGGJEEDO.KHEEOFPFKDA.Clone();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBLICCJNGMN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GBLICCJNGMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HEILCPMOBDB.Equals(FAGMGGJEEDO.HEILCPMOBDB))
		{
			return false;
		}
		if (!KHEEOFPFKDA.Equals(FAGMGGJEEDO.KHEEOFPFKDA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HEILCPMOBDB.WriteTo(ref PIDKCNDGKEF, EICEPGOEMPK);
		KHEEOFPFKDA.WriteTo(ref PIDKCNDGKEF, FIDODHIEAHD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBLICCJNGMN Clone()
	{
		return new GBLICCJNGMN(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11079u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HEILCPMOBDB.GetHashCode();
		num ^= KHEEOFPFKDA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
