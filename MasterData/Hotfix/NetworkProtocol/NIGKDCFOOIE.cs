using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NIGKDCFOOIE : IMessage<NIGKDCFOOIE>, IMessage, IEquatable<NIGKDCFOOIE>, IDeepCloneable<NIGKDCFOOIE>, IBufferMessage
{
	private static readonly MessageParser<NIGKDCFOOIE> MMNJJHHIGGP = new MessageParser<NIGKDCFOOIE>(() => new NIGKDCFOOIE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PFLHKMKEIPJ = 1;

	private static readonly MapField<uint, BNJJPIHDBEO>.Codec IJFIHBGAGNO = new MapField<uint, BNJJPIHDBEO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, BNJJPIHDBEO.IDHIIDONIOL), 10u);

	private readonly MapField<uint, BNJJPIHDBEO> NIHGCGJIOPB = new MapField<uint, BNJJPIHDBEO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NIGKDCFOOIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, BNJJPIHDBEO> NMDEIGADJOP => NIHGCGJIOPB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NIGKDCFOOIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NMDEIGADJOP.Equals(FAGMGGJEEDO.NMDEIGADJOP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIGKDCFOOIE(NIGKDCFOOIE FAGMGGJEEDO)
		: this()
	{
		NIHGCGJIOPB = FAGMGGJEEDO.NIHGCGJIOPB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIGKDCFOOIE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NIHGCGJIOPB.WriteTo(ref PIDKCNDGKEF, IJFIHBGAGNO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				NIHGCGJIOPB.AddEntriesFrom(ref NJLELAOLJLP, IJFIHBGAGNO);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIGKDCFOOIE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += NIHGCGJIOPB.CalculateSize(IJFIHBGAGNO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NIGKDCFOOIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NIHGCGJIOPB.Add(FAGMGGJEEDO.NIHGCGJIOPB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
		num ^= NMDEIGADJOP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIGKDCFOOIE Clone()
	{
		return new NIGKDCFOOIE(this);
	}
}
