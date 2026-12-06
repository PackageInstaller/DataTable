using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JBJOELMHLFF : IMessage<JBJOELMHLFF>, IMessage, IEquatable<JBJOELMHLFF>, IDeepCloneable<JBJOELMHLFF>, IBufferMessage
{
	private static readonly MessageParser<JBJOELMHLFF> MMNJJHHIGGP = new MessageParser<JBJOELMHLFF>(() => new JBJOELMHLFF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NPLCKONFHAM = 1;

	private static readonly MapField<uint, FCFFIJPLFPL>.Codec ECBBBLNFEPF = new MapField<uint, FCFFIJPLFPL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FCFFIJPLFPL.IDHIIDONIOL), 10u);

	private readonly MapField<uint, FCFFIJPLFPL> KOENKENBCJI = new MapField<uint, FCFFIJPLFPL>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JBJOELMHLFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(19);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, FCFFIJPLFPL> HJOODPGDDIG => KOENKENBCJI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JBJOELMHLFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HJOODPGDDIG.Equals(FAGMGGJEEDO.HJOODPGDDIG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBJOELMHLFF Clone()
	{
		return new JBJOELMHLFF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBJOELMHLFF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += KOENKENBCJI.CalculateSize(ECBBBLNFEPF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HJOODPGDDIG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JBJOELMHLFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KOENKENBCJI.Add(FAGMGGJEEDO.KOENKENBCJI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBJOELMHLFF(JBJOELMHLFF FAGMGGJEEDO)
		: this()
	{
		KOENKENBCJI = FAGMGGJEEDO.KOENKENBCJI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KOENKENBCJI.WriteTo(ref PIDKCNDGKEF, ECBBBLNFEPF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBJOELMHLFF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				KOENKENBCJI.AddEntriesFrom(ref NJLELAOLJLP, ECBBBLNFEPF);
			}
		}
	}
}
