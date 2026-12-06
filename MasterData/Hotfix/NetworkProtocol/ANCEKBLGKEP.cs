using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class ANCEKBLGKEP : IMessage<ANCEKBLGKEP>, IMessage, IEquatable<ANCEKBLGKEP>, IDeepCloneable<ANCEKBLGKEP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ANCEKBLGKEP> MMNJJHHIGGP = new MessageParser<ANCEKBLGKEP>(() => new ANCEKBLGKEP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FIPBMOGABMF = 1;

	private uint NJDOPFFPLAH;

	public const int CMBGPNMCGCK = 2;

	private uint NPFFFBFLNNH;

	public const int LEPBFKAOGGE = 3;

	private static readonly FieldCodec<uint> KEDHNMFKFBI = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> NEEGLHBOCND = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ANCEKBLGKEP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(22);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMIOHALHAON
	{
		get
		{
			return NJDOPFFPLAH;
		}
		set
		{
			NJDOPFFPLAH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JAOCCBIECPE
	{
		get
		{
			return NPFFFBFLNNH;
		}
		set
		{
			NPFFFBFLNNH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FKAGOEDJEBM => NEEGLHBOCND;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ANCEKBLGKEP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMIOHALHAON != FAGMGGJEEDO.OMIOHALHAON)
		{
			return false;
		}
		if (JAOCCBIECPE != FAGMGGJEEDO.JAOCCBIECPE)
		{
			return false;
		}
		if (!NEEGLHBOCND.Equals(FAGMGGJEEDO.NEEGLHBOCND))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMIOHALHAON != 0)
		{
			num ^= OMIOHALHAON.GetHashCode();
		}
		if (JAOCCBIECPE != 0)
		{
			num ^= JAOCCBIECPE.GetHashCode();
		}
		num ^= NEEGLHBOCND.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				OMIOHALHAON = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JAOCCBIECPE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				NEEGLHBOCND.AddEntriesFrom(ref NJLELAOLJLP, KEDHNMFKFBI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANCEKBLGKEP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANCEKBLGKEP()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 11846u;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMIOHALHAON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMIOHALHAON);
		}
		if (JAOCCBIECPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JAOCCBIECPE);
		}
		NEEGLHBOCND.WriteTo(ref PIDKCNDGKEF, KEDHNMFKFBI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public ANCEKBLGKEP(ANCEKBLGKEP FAGMGGJEEDO)
		: this()
	{
		NJDOPFFPLAH = FAGMGGJEEDO.NJDOPFFPLAH;
		NPFFFBFLNNH = FAGMGGJEEDO.NPFFFBFLNNH;
		NEEGLHBOCND = FAGMGGJEEDO.NEEGLHBOCND.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ANCEKBLGKEP Clone()
	{
		return new ANCEKBLGKEP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OMIOHALHAON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMIOHALHAON);
		}
		if (JAOCCBIECPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAOCCBIECPE);
		}
		num += NEEGLHBOCND.CalculateSize(KEDHNMFKFBI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ANCEKBLGKEP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMIOHALHAON != 0)
			{
				OMIOHALHAON = FAGMGGJEEDO.OMIOHALHAON;
			}
			if (FAGMGGJEEDO.JAOCCBIECPE != 0)
			{
				JAOCCBIECPE = FAGMGGJEEDO.JAOCCBIECPE;
			}
			NEEGLHBOCND.Add(FAGMGGJEEDO.NEEGLHBOCND);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
