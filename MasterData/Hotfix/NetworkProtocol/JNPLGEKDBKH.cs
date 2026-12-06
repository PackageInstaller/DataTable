using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JNPLGEKDBKH : IMessage<JNPLGEKDBKH>, IMessage, IEquatable<JNPLGEKDBKH>, IDeepCloneable<JNPLGEKDBKH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JNPLGEKDBKH> MMNJJHHIGGP = new MessageParser<JNPLGEKDBKH>(() => new JNPLGEKDBKH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EDEPKCKJCJC = 1;

	private static readonly FieldCodec<uint> HCHCJNCPIOD = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> CJHLLCFFFDP = new RepeatedField<uint>();

	public const int OPOMIMPFNHI = 2;

	private uint CPMEEIPPOEH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JNPLGEKDBKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> AILLJFKNAEJ => CJHLLCFFFDP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MOLPHLKCLKJ
	{
		get
		{
			return CPMEEIPPOEH;
		}
		set
		{
			CPMEEIPPOEH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CJHLLCFFFDP.CalculateSize(HCHCJNCPIOD);
		if (MOLPHLKCLKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOLPHLKCLKJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CJHLLCFFFDP.GetHashCode();
		if (MOLPHLKCLKJ != 0)
		{
			num ^= MOLPHLKCLKJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 11152u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNPLGEKDBKH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JNPLGEKDBKH Clone()
	{
		return new JNPLGEKDBKH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNPLGEKDBKH(JNPLGEKDBKH FAGMGGJEEDO)
		: this()
	{
		CJHLLCFFFDP = FAGMGGJEEDO.CJHLLCFFFDP.Clone();
		CPMEEIPPOEH = FAGMGGJEEDO.CPMEEIPPOEH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 8u:
			case 10u:
				CJHLLCFFFDP.AddEntriesFrom(ref NJLELAOLJLP, HCHCJNCPIOD);
				break;
			case 16u:
				MOLPHLKCLKJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNPLGEKDBKH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JNPLGEKDBKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CJHLLCFFFDP.Add(FAGMGGJEEDO.CJHLLCFFFDP);
			if (FAGMGGJEEDO.MOLPHLKCLKJ != 0)
			{
				MOLPHLKCLKJ = FAGMGGJEEDO.MOLPHLKCLKJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JNPLGEKDBKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CJHLLCFFFDP.Equals(FAGMGGJEEDO.CJHLLCFFFDP))
		{
			return false;
		}
		if (MOLPHLKCLKJ != FAGMGGJEEDO.MOLPHLKCLKJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CJHLLCFFFDP.WriteTo(ref PIDKCNDGKEF, HCHCJNCPIOD);
		if (MOLPHLKCLKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MOLPHLKCLKJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
