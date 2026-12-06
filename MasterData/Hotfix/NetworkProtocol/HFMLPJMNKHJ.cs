using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HFMLPJMNKHJ : IMessage<HFMLPJMNKHJ>, IMessage, IEquatable<HFMLPJMNKHJ>, IDeepCloneable<HFMLPJMNKHJ>, IBufferMessage
{
	private static readonly MessageParser<HFMLPJMNKHJ> MMNJJHHIGGP = new MessageParser<HFMLPJMNKHJ>(() => new HFMLPJMNKHJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MAMFKCKFHJJ = 1;

	private static readonly MapField<uint, uint>.Codec PLJLBMKKLNK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> OECCGEDNEKK = new MapField<uint, uint>();

	public const int KKOMPCNADMC = 2;

	private uint GBMIEMFFMLF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HFMLPJMNKHJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RecordsReflection.Descriptor.MessageTypes.get_Item(14);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> DJCEIIBKGOG => OECCGEDNEKK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JEOOIECEMAO
	{
		get
		{
			return GBMIEMFFMLF;
		}
		set
		{
			GBMIEMFFMLF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFMLPJMNKHJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HFMLPJMNKHJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DJCEIIBKGOG.Equals(FAGMGGJEEDO.DJCEIIBKGOG))
		{
			return false;
		}
		if (JEOOIECEMAO != FAGMGGJEEDO.JEOOIECEMAO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OECCGEDNEKK.WriteTo(ref PIDKCNDGKEF, PLJLBMKKLNK);
		if (JEOOIECEMAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JEOOIECEMAO);
		}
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
	public void MergeFrom(HFMLPJMNKHJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OECCGEDNEKK.Add(FAGMGGJEEDO.OECCGEDNEKK);
			if (FAGMGGJEEDO.JEOOIECEMAO != 0)
			{
				JEOOIECEMAO = FAGMGGJEEDO.JEOOIECEMAO;
			}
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFMLPJMNKHJ(HFMLPJMNKHJ FAGMGGJEEDO)
		: this()
	{
		OECCGEDNEKK = FAGMGGJEEDO.OECCGEDNEKK.Clone();
		GBMIEMFFMLF = FAGMGGJEEDO.GBMIEMFFMLF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				OECCGEDNEKK.AddEntriesFrom(ref NJLELAOLJLP, PLJLBMKKLNK);
				break;
			case 16u:
				JEOOIECEMAO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += OECCGEDNEKK.CalculateSize(PLJLBMKKLNK);
		if (JEOOIECEMAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEOOIECEMAO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HFMLPJMNKHJ Clone()
	{
		return new HFMLPJMNKHJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFMLPJMNKHJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DJCEIIBKGOG.GetHashCode();
		if (JEOOIECEMAO != 0)
		{
			num ^= JEOOIECEMAO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
