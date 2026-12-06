using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ALGPLACKJBH : IMessage<ALGPLACKJBH>, IMessage, IEquatable<ALGPLACKJBH>, IDeepCloneable<ALGPLACKJBH>, IBufferMessage
{
	private static readonly MessageParser<ALGPLACKJBH> MMNJJHHIGGP = new MessageParser<ALGPLACKJBH>(() => new ALGPLACKJBH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JKNKJDBGCHN = 1;

	private static readonly FieldCodec<FCCBPBKGKCN> DMNEKAMFLGA = FieldCodec.ForMessage(10u, FCCBPBKGKCN.IDHIIDONIOL);

	private readonly RepeatedField<FCCBPBKGKCN> CNIAABIPPLO = new RepeatedField<FCCBPBKGKCN>();

	public const int BIEOJOFPEEH = 2;

	private static readonly FieldCodec<uint> MHMDCOCEGBC = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> MJOHDLJGANJ = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ALGPLACKJBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCombatReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FCCBPBKGKCN> PDOLPJECFBP => CNIAABIPPLO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DIKIAIPKKEG => MJOHDLJGANJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CNIAABIPPLO.GetHashCode();
		num ^= MJOHDLJGANJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CNIAABIPPLO.WriteTo(ref PIDKCNDGKEF, DMNEKAMFLGA);
		MJOHDLJGANJ.WriteTo(ref PIDKCNDGKEF, MHMDCOCEGBC);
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
		num += CNIAABIPPLO.CalculateSize(DMNEKAMFLGA);
		num += MJOHDLJGANJ.CalculateSize(MHMDCOCEGBC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			case 10u:
				CNIAABIPPLO.AddEntriesFrom(ref NJLELAOLJLP, DMNEKAMFLGA);
				break;
			case 16u:
			case 18u:
				MJOHDLJGANJ.AddEntriesFrom(ref NJLELAOLJLP, MHMDCOCEGBC);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALGPLACKJBH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ALGPLACKJBH Clone()
	{
		return new ALGPLACKJBH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ALGPLACKJBH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ALGPLACKJBH(ALGPLACKJBH FAGMGGJEEDO)
		: this()
	{
		CNIAABIPPLO = FAGMGGJEEDO.CNIAABIPPLO.Clone();
		MJOHDLJGANJ = FAGMGGJEEDO.MJOHDLJGANJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ALGPLACKJBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CNIAABIPPLO.Add(FAGMGGJEEDO.CNIAABIPPLO);
			MJOHDLJGANJ.Add(FAGMGGJEEDO.MJOHDLJGANJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ALGPLACKJBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CNIAABIPPLO.Equals(FAGMGGJEEDO.CNIAABIPPLO))
		{
			return false;
		}
		if (!MJOHDLJGANJ.Equals(FAGMGGJEEDO.MJOHDLJGANJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
