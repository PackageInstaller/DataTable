using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GCMEGFFJLNI : IMessage<GCMEGFFJLNI>, IMessage, IEquatable<GCMEGFFJLNI>, IDeepCloneable<GCMEGFFJLNI>, IBufferMessage
{
	private static readonly MessageParser<GCMEGFFJLNI> MMNJJHHIGGP = new MessageParser<GCMEGFFJLNI>(() => new GCMEGFFJLNI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GDFHKNBGNMP = 1;

	private uint OCEOLGLBGKE;

	public const int JECODPDCOHB = 2;

	private static readonly MapField<uint, OHJLFDDJEPE>.Codec OJHNJIJANDB = new MapField<uint, OHJLFDDJEPE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, OHJLFDDJEPE.IDHIIDONIOL), 18u);

	private readonly MapField<uint, OHJLFDDJEPE> NANBAEAJPKJ = new MapField<uint, OHJLFDDJEPE>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GCMEGFFJLNI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(50);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KAEFBEIDEDG
	{
		get
		{
			return OCEOLGLBGKE;
		}
		set
		{
			OCEOLGLBGKE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, OHJLFDDJEPE> FHKPNJNCMIE => NANBAEAJPKJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCMEGFFJLNI()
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
				KAEFBEIDEDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NANBAEAJPKJ.AddEntriesFrom(ref NJLELAOLJLP, OJHNJIJANDB);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GCMEGFFJLNI Clone()
	{
		return new GCMEGFFJLNI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCMEGFFJLNI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCMEGFFJLNI(GCMEGFFJLNI FAGMGGJEEDO)
		: this()
	{
		OCEOLGLBGKE = FAGMGGJEEDO.OCEOLGLBGKE;
		NANBAEAJPKJ = FAGMGGJEEDO.NANBAEAJPKJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KAEFBEIDEDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KAEFBEIDEDG);
		}
		NANBAEAJPKJ.WriteTo(ref PIDKCNDGKEF, OJHNJIJANDB);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KAEFBEIDEDG != 0)
		{
			num ^= KAEFBEIDEDG.GetHashCode();
		}
		num ^= FHKPNJNCMIE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GCMEGFFJLNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KAEFBEIDEDG != FAGMGGJEEDO.KAEFBEIDEDG)
		{
			return false;
		}
		if (!FHKPNJNCMIE.Equals(FAGMGGJEEDO.FHKPNJNCMIE))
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
		if (KAEFBEIDEDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAEFBEIDEDG);
		}
		num += NANBAEAJPKJ.CalculateSize(OJHNJIJANDB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GCMEGFFJLNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KAEFBEIDEDG != 0)
			{
				KAEFBEIDEDG = FAGMGGJEEDO.KAEFBEIDEDG;
			}
			NANBAEAJPKJ.Add(FAGMGGJEEDO.NANBAEAJPKJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
