using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LNBDKPMLCOA : IMessage<LNBDKPMLCOA>, IMessage, IEquatable<LNBDKPMLCOA>, IDeepCloneable<LNBDKPMLCOA>, IBufferMessage
{
	private static readonly MessageParser<LNBDKPMLCOA> MMNJJHHIGGP = new MessageParser<LNBDKPMLCOA>(() => new LNBDKPMLCOA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BHDEEFGBNAO = 1;

	private static readonly MapField<uint, FPNHNHPINND>.Codec DDCJGAGAHEA = new MapField<uint, FPNHNHPINND>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FPNHNHPINND.IDHIIDONIOL), 10u);

	private readonly MapField<uint, FPNHNHPINND> CILBKKBAJIJ = new MapField<uint, FPNHNHPINND>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LNBDKPMLCOA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BaseReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, FPNHNHPINND> EKMPCOCNJEH => CILBKKBAJIJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LNBDKPMLCOA Clone()
	{
		return new LNBDKPMLCOA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LNBDKPMLCOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EKMPCOCNJEH.Equals(FAGMGGJEEDO.EKMPCOCNJEH))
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
		num += CILBKKBAJIJ.CalculateSize(DDCJGAGAHEA);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CILBKKBAJIJ.WriteTo(ref PIDKCNDGKEF, DDCJGAGAHEA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNBDKPMLCOA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LNBDKPMLCOA(LNBDKPMLCOA FAGMGGJEEDO)
		: this()
	{
		CILBKKBAJIJ = FAGMGGJEEDO.CILBKKBAJIJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EKMPCOCNJEH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				CILBKKBAJIJ.AddEntriesFrom(ref NJLELAOLJLP, DDCJGAGAHEA);
			}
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
	public void MergeFrom(LNBDKPMLCOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CILBKKBAJIJ.Add(FAGMGGJEEDO.CILBKKBAJIJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LNBDKPMLCOA()
	{
	}
}
