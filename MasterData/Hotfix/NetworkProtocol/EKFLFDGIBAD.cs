using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class EKFLFDGIBAD : IMessage<EKFLFDGIBAD>, IMessage, IEquatable<EKFLFDGIBAD>, IDeepCloneable<EKFLFDGIBAD>, IBufferMessage
{
	private static readonly MessageParser<EKFLFDGIBAD> MMNJJHHIGGP = new MessageParser<EKFLFDGIBAD>(() => new EKFLFDGIBAD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CLDJIODOCJH = 14;

	private uint KEKOGMCJFCH;

	public const int FBLLLCKLEOJ = 1;

	private static readonly MapField<uint, AMIMMJIHNPH>.Codec CLDDPJOGFGO = new MapField<uint, AMIMMJIHNPH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, AMIMMJIHNPH.IDHIIDONIOL), 10u);

	private readonly MapField<uint, AMIMMJIHNPH> LBGOLBIDGEN = new MapField<uint, AMIMMJIHNPH>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EKFLFDGIBAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GODKFCKIGAI
	{
		get
		{
			return KEKOGMCJFCH;
		}
		set
		{
			KEKOGMCJFCH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, AMIMMJIHNPH> EGHIPNALKMC => LBGOLBIDGEN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKFLFDGIBAD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GODKFCKIGAI != 0)
		{
			num ^= GODKFCKIGAI.GetHashCode();
		}
		num ^= EGHIPNALKMC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKFLFDGIBAD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LBGOLBIDGEN.WriteTo(ref PIDKCNDGKEF, CLDDPJOGFGO);
		if (GODKFCKIGAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(GODKFCKIGAI);
		}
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 10u:
				LBGOLBIDGEN.AddEntriesFrom(ref NJLELAOLJLP, CLDDPJOGFGO);
				break;
			case 112u:
				GODKFCKIGAI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKFLFDGIBAD(EKFLFDGIBAD FAGMGGJEEDO)
		: this()
	{
		KEKOGMCJFCH = FAGMGGJEEDO.KEKOGMCJFCH;
		LBGOLBIDGEN = FAGMGGJEEDO.LBGOLBIDGEN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKFLFDGIBAD Clone()
	{
		return new EKFLFDGIBAD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GODKFCKIGAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GODKFCKIGAI);
		}
		num += LBGOLBIDGEN.CalculateSize(CLDDPJOGFGO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EKFLFDGIBAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GODKFCKIGAI != 0)
			{
				GODKFCKIGAI = FAGMGGJEEDO.GODKFCKIGAI;
			}
			LBGOLBIDGEN.Add(FAGMGGJEEDO.LBGOLBIDGEN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EKFLFDGIBAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GODKFCKIGAI != FAGMGGJEEDO.GODKFCKIGAI)
		{
			return false;
		}
		if (!EGHIPNALKMC.Equals(FAGMGGJEEDO.EGHIPNALKMC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
