using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PLGHFNNAOBC : IMessage<PLGHFNNAOBC>, IMessage, IEquatable<PLGHFNNAOBC>, IDeepCloneable<PLGHFNNAOBC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PLGHFNNAOBC> MMNJJHHIGGP = new MessageParser<PLGHFNNAOBC>(() => new PLGHFNNAOBC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBCCALDDHOF = 1;

	private static readonly MapField<uint, ulong>.Codec HBGFFPOGHNH = new MapField<uint, ulong>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt64(16u, 0uL), 10u);

	private readonly MapField<uint, ulong> PANMEPFNKJO = new MapField<uint, ulong>();

	public const int PJBPPLCEEKK = 2;

	private static readonly MapField<ulong, uint>.Codec BHNJPBJEHPL = new MapField<ulong, uint>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<ulong, uint> MKOIPHNHOHL = new MapField<ulong, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PLGHFNNAOBC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomReflection.Descriptor.MessageTypes.get_Item(20);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, ulong> GLHHFBJECMD => PANMEPFNKJO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, uint> LOIGJGJHIAN => MKOIPHNHOHL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PLGHFNNAOBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GLHHFBJECMD.Equals(FAGMGGJEEDO.GLHHFBJECMD))
		{
			return false;
		}
		if (!LOIGJGJHIAN.Equals(FAGMGGJEEDO.LOIGJGJHIAN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLGHFNNAOBC(PLGHFNNAOBC FAGMGGJEEDO)
		: this()
	{
		PANMEPFNKJO = FAGMGGJEEDO.PANMEPFNKJO.Clone();
		MKOIPHNHOHL = FAGMGGJEEDO.MKOIPHNHOHL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLGHFNNAOBC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PLGHFNNAOBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PANMEPFNKJO.Add(FAGMGGJEEDO.PANMEPFNKJO);
			MKOIPHNHOHL.Add(FAGMGGJEEDO.MKOIPHNHOHL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLGHFNNAOBC Clone()
	{
		return new PLGHFNNAOBC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLGHFNNAOBC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PANMEPFNKJO.WriteTo(ref PIDKCNDGKEF, HBGFFPOGHNH);
		MKOIPHNHOHL.WriteTo(ref PIDKCNDGKEF, BHNJPBJEHPL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 22018u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PANMEPFNKJO.CalculateSize(HBGFFPOGHNH);
		num += MKOIPHNHOHL.CalculateSize(BHNJPBJEHPL);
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
			case 10u:
				PANMEPFNKJO.AddEntriesFrom(ref NJLELAOLJLP, HBGFFPOGHNH);
				break;
			case 18u:
				MKOIPHNHOHL.AddEntriesFrom(ref NJLELAOLJLP, BHNJPBJEHPL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GLHHFBJECMD.GetHashCode();
		num ^= LOIGJGJHIAN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
