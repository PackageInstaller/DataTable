using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FLFOFCADHNF : IMessage<FLFOFCADHNF>, IMessage, IEquatable<FLFOFCADHNF>, IDeepCloneable<FLFOFCADHNF>, IBufferMessage
{
	private static readonly MessageParser<FLFOFCADHNF> MMNJJHHIGGP = new MessageParser<FLFOFCADHNF>(() => new FLFOFCADHNF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OECEHGHLOOL = 1;

	private static readonly FieldCodec<uint> NMHGEEEAGCI = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> KJPNFDGAGBF = new RepeatedField<uint>();

	public const int LPDMKABEHLJ = 2;

	private static readonly FieldCodec<uint> MNAIPCFIFFB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PPEKMLDDNND = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FLFOFCADHNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(175);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ADKKCCMNPCJ => KJPNFDGAGBF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OMPKIALFHKL => PPEKMLDDNND;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FLFOFCADHNF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KJPNFDGAGBF.GetHashCode();
		num ^= PPEKMLDDNND.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FLFOFCADHNF(FLFOFCADHNF FAGMGGJEEDO)
		: this()
	{
		KJPNFDGAGBF = FAGMGGJEEDO.KJPNFDGAGBF.Clone();
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FLFOFCADHNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KJPNFDGAGBF.Add(FAGMGGJEEDO.KJPNFDGAGBF);
			PPEKMLDDNND.Add(FAGMGGJEEDO.PPEKMLDDNND);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				KJPNFDGAGBF.AddEntriesFrom(ref NJLELAOLJLP, NMHGEEEAGCI);
				break;
			case 16u:
			case 18u:
				PPEKMLDDNND.AddEntriesFrom(ref NJLELAOLJLP, MNAIPCFIFFB);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FLFOFCADHNF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FLFOFCADHNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KJPNFDGAGBF.Equals(FAGMGGJEEDO.KJPNFDGAGBF))
		{
			return false;
		}
		if (!PPEKMLDDNND.Equals(FAGMGGJEEDO.PPEKMLDDNND))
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
		num += KJPNFDGAGBF.CalculateSize(NMHGEEEAGCI);
		num += PPEKMLDDNND.CalculateSize(MNAIPCFIFFB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KJPNFDGAGBF.WriteTo(ref PIDKCNDGKEF, NMHGEEEAGCI);
		PPEKMLDDNND.WriteTo(ref PIDKCNDGKEF, MNAIPCFIFFB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FLFOFCADHNF Clone()
	{
		return new FLFOFCADHNF(this);
	}
}
