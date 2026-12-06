using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MGEELPFFJCH : IMessage<MGEELPFFJCH>, IMessage, IEquatable<MGEELPFFJCH>, IDeepCloneable<MGEELPFFJCH>, IBufferMessage
{
	private static readonly MessageParser<MGEELPFFJCH> MMNJJHHIGGP = new MessageParser<MGEELPFFJCH>(() => new MGEELPFFJCH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MINENHPEAEA = 1;

	private uint CBJCEKMGAIJ;

	public const int LLLJPIKJAPN = 2;

	private static readonly MapField<uint, IIEPDANBDNC>.Codec IFEHCLBJFOL = new MapField<uint, IIEPDANBDNC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IIEPDANBDNC.IDHIIDONIOL), 18u);

	private readonly MapField<uint, IIEPDANBDNC> PGNJGJFNECM = new MapField<uint, IIEPDANBDNC>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MGEELPFFJCH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, IIEPDANBDNC> NAFMLNDGLNP => PGNJGJFNECM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGEELPFFJCH Clone()
	{
		return new MGEELPFFJCH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		PGNJGJFNECM.WriteTo(ref PIDKCNDGKEF, IFEHCLBJFOL);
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
			case 8u:
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				PGNJGJFNECM.AddEntriesFrom(ref NJLELAOLJLP, IFEHCLBJFOL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MGEELPFFJCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (!NAFMLNDGLNP.Equals(FAGMGGJEEDO.NAFMLNDGLNP))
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
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		num += PGNJGJFNECM.CalculateSize(IFEHCLBJFOL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGEELPFFJCH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MGEELPFFJCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HADLJHNHFNC != 0)
			{
				HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
			}
			PGNJGJFNECM.Add(FAGMGGJEEDO.PGNJGJFNECM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		num ^= NAFMLNDGLNP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public MGEELPFFJCH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGEELPFFJCH(MGEELPFFJCH FAGMGGJEEDO)
		: this()
	{
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		PGNJGJFNECM = FAGMGGJEEDO.PGNJGJFNECM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
