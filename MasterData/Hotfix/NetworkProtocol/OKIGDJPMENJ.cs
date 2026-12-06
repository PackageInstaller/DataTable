using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OKIGDJPMENJ : IMessage<OKIGDJPMENJ>, IMessage, IEquatable<OKIGDJPMENJ>, IDeepCloneable<OKIGDJPMENJ>, IBufferMessage
{
	private static readonly MessageParser<OKIGDJPMENJ> MMNJJHHIGGP = new MessageParser<OKIGDJPMENJ>(() => new OKIGDJPMENJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int APIBLGGEEBL = 1;

	private static readonly FieldCodec<CPHBPAEDBNK> IFIOFDMPEGA = FieldCodec.ForMessage(10u, CPHBPAEDBNK.IDHIIDONIOL);

	private readonly RepeatedField<CPHBPAEDBNK> HJFCANEGNHP = new RepeatedField<CPHBPAEDBNK>();

	public const int BHPKEFCGCLK = 10;

	private static readonly FieldCodec<PDFENGHFFEP> PPCNIPJMOKI = FieldCodec.ForMessage(82u, PDFENGHFFEP.IDHIIDONIOL);

	private readonly RepeatedField<PDFENGHFFEP> BPJMLFLHJJI = new RepeatedField<PDFENGHFFEP>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OKIGDJPMENJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCombatReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CPHBPAEDBNK> OCKCOBONFIB => HJFCANEGNHP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PDFENGHFFEP> FEEJPOONKEC => BPJMLFLHJJI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OKIGDJPMENJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OKIGDJPMENJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HJFCANEGNHP.Add(FAGMGGJEEDO.HJFCANEGNHP);
			BPJMLFLHJJI.Add(FAGMGGJEEDO.BPJMLFLHJJI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += HJFCANEGNHP.CalculateSize(IFIOFDMPEGA);
		num += BPJMLFLHJJI.CalculateSize(PPCNIPJMOKI);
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
		HJFCANEGNHP.WriteTo(ref PIDKCNDGKEF, IFIOFDMPEGA);
		BPJMLFLHJJI.WriteTo(ref PIDKCNDGKEF, PPCNIPJMOKI);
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
		num ^= HJFCANEGNHP.GetHashCode();
		num ^= BPJMLFLHJJI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OKIGDJPMENJ(OKIGDJPMENJ FAGMGGJEEDO)
		: this()
	{
		HJFCANEGNHP = FAGMGGJEEDO.HJFCANEGNHP.Clone();
		BPJMLFLHJJI = FAGMGGJEEDO.BPJMLFLHJJI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKIGDJPMENJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OKIGDJPMENJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HJFCANEGNHP.Equals(FAGMGGJEEDO.HJFCANEGNHP))
		{
			return false;
		}
		if (!BPJMLFLHJJI.Equals(FAGMGGJEEDO.BPJMLFLHJJI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			case 10u:
				HJFCANEGNHP.AddEntriesFrom(ref NJLELAOLJLP, IFIOFDMPEGA);
				break;
			case 82u:
				BPJMLFLHJJI.AddEntriesFrom(ref NJLELAOLJLP, PPCNIPJMOKI);
				break;
			}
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
	public OKIGDJPMENJ Clone()
	{
		return new OKIGDJPMENJ(this);
	}
}
