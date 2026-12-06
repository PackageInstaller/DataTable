using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MJPOMGNBOHN : IMessage<MJPOMGNBOHN>, IMessage, IEquatable<MJPOMGNBOHN>, IDeepCloneable<MJPOMGNBOHN>, IBufferMessage
{
	private static readonly MessageParser<MJPOMGNBOHN> MMNJJHHIGGP = new MessageParser<MJPOMGNBOHN>(() => new MJPOMGNBOHN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EKOCCKPIKOH = 1;

	private static readonly FieldCodec<BDFDGNJJJBG> PMDLHEAAKJB = FieldCodec.ForMessage(10u, BDFDGNJJJBG.IDHIIDONIOL);

	private readonly RepeatedField<BDFDGNJJJBG> PFCEPGIOMCE = new RepeatedField<BDFDGNJJJBG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MJPOMGNBOHN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BDFDGNJJJBG> ABADANFNFMN => PFCEPGIOMCE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MJPOMGNBOHN Clone()
	{
		return new MJPOMGNBOHN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MJPOMGNBOHN(MJPOMGNBOHN FAGMGGJEEDO)
		: this()
	{
		PFCEPGIOMCE = FAGMGGJEEDO.PFCEPGIOMCE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PFCEPGIOMCE.WriteTo(ref PIDKCNDGKEF, PMDLHEAAKJB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PFCEPGIOMCE.CalculateSize(PMDLHEAAKJB);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				PFCEPGIOMCE.AddEntriesFrom(ref NJLELAOLJLP, PMDLHEAAKJB);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJPOMGNBOHN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PFCEPGIOMCE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MJPOMGNBOHN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MJPOMGNBOHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PFCEPGIOMCE.Equals(FAGMGGJEEDO.PFCEPGIOMCE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MJPOMGNBOHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PFCEPGIOMCE.Add(FAGMGGJEEDO.PFCEPGIOMCE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
