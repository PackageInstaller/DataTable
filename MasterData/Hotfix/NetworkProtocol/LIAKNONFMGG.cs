using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LIAKNONFMGG : IMessage<LIAKNONFMGG>, IMessage, IEquatable<LIAKNONFMGG>, IDeepCloneable<LIAKNONFMGG>, IBufferMessage
{
	private static readonly MessageParser<LIAKNONFMGG> MMNJJHHIGGP = new MessageParser<LIAKNONFMGG>(() => new LIAKNONFMGG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int BIEOJOFPEEH = 2;

	private static readonly FieldCodec<uint> MHMDCOCEGBC = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> MJOHDLJGANJ = new RepeatedField<uint>();

	public const int IBJKJIOECAF = 3;

	private static readonly FieldCodec<uint> EPLKAEJFEBG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> CKGOKHCINOG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LIAKNONFMGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DIKIAIPKKEG => MJOHDLJGANJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PJOFGPJCPND => CKGOKHCINOG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		num ^= MJOHDLJGANJ.GetHashCode();
		num ^= CKGOKHCINOG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LIAKNONFMGG Clone()
	{
		return new LIAKNONFMGG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		MJOHDLJGANJ.WriteTo(ref PIDKCNDGKEF, MHMDCOCEGBC);
		CKGOKHCINOG.WriteTo(ref PIDKCNDGKEF, EPLKAEJFEBG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LIAKNONFMGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			MJOHDLJGANJ.Add(FAGMGGJEEDO.MJOHDLJGANJ);
			CKGOKHCINOG.Add(FAGMGGJEEDO.CKGOKHCINOG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public LIAKNONFMGG()
	{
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				MJOHDLJGANJ.AddEntriesFrom(ref NJLELAOLJLP, MHMDCOCEGBC);
				break;
			case 24u:
			case 26u:
				CKGOKHCINOG.AddEntriesFrom(ref NJLELAOLJLP, EPLKAEJFEBG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LIAKNONFMGG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		num += MJOHDLJGANJ.CalculateSize(MHMDCOCEGBC);
		num += CKGOKHCINOG.CalculateSize(EPLKAEJFEBG);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIAKNONFMGG(LIAKNONFMGG FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MJOHDLJGANJ = FAGMGGJEEDO.MJOHDLJGANJ.Clone();
		CKGOKHCINOG = FAGMGGJEEDO.CKGOKHCINOG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LIAKNONFMGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!MJOHDLJGANJ.Equals(FAGMGGJEEDO.MJOHDLJGANJ))
		{
			return false;
		}
		if (!CKGOKHCINOG.Equals(FAGMGGJEEDO.CKGOKHCINOG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
