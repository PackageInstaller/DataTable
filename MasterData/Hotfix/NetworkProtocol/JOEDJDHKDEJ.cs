using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JOEDJDHKDEJ : IMessage<JOEDJDHKDEJ>, IMessage, IEquatable<JOEDJDHKDEJ>, IDeepCloneable<JOEDJDHKDEJ>, IBufferMessage
{
	private static readonly MessageParser<JOEDJDHKDEJ> MMNJJHHIGGP = new MessageParser<JOEDJDHKDEJ>(() => new JOEDJDHKDEJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LLLJPIKJAPN = 1;

	private static readonly MapField<uint, LGKJHJHPPEP>.Codec IFEHCLBJFOL = new MapField<uint, LGKJHJHPPEP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LGKJHJHPPEP.IDHIIDONIOL), 10u);

	private readonly MapField<uint, LGKJHJHPPEP> PGNJGJFNECM = new MapField<uint, LGKJHJHPPEP>();

	public const int NPNNINAINAK = 2;

	private MDLIILBGOKO FCBNCBLADJF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JOEDJDHKDEJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, LGKJHJHPPEP> NAFMLNDGLNP => PGNJGJFNECM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MDLIILBGOKO HHGBAFJPHEF
	{
		get
		{
			return FCBNCBLADJF;
		}
		set
		{
			FCBNCBLADJF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PGNJGJFNECM.WriteTo(ref PIDKCNDGKEF, IFEHCLBJFOL);
		if (FCBNCBLADJF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HHGBAFJPHEF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOEDJDHKDEJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JOEDJDHKDEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NAFMLNDGLNP.Equals(FAGMGGJEEDO.NAFMLNDGLNP))
		{
			return false;
		}
		if (!object.Equals(HHGBAFJPHEF, FAGMGGJEEDO.HHGBAFJPHEF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				PGNJGJFNECM.AddEntriesFrom(ref NJLELAOLJLP, IFEHCLBJFOL);
				break;
			case 18u:
				if (FCBNCBLADJF == null)
				{
					HHGBAFJPHEF = new MDLIILBGOKO();
				}
				NJLELAOLJLP.ReadMessage(HHGBAFJPHEF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOEDJDHKDEJ(JOEDJDHKDEJ FAGMGGJEEDO)
		: this()
	{
		PGNJGJFNECM = FAGMGGJEEDO.PGNJGJFNECM.Clone();
		FCBNCBLADJF = ((FAGMGGJEEDO.FCBNCBLADJF != null) ? FAGMGGJEEDO.FCBNCBLADJF.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JOEDJDHKDEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		PGNJGJFNECM.Add(FAGMGGJEEDO.PGNJGJFNECM);
		if (FAGMGGJEEDO.FCBNCBLADJF != null)
		{
			if (FCBNCBLADJF == null)
			{
				HHGBAFJPHEF = new MDLIILBGOKO();
			}
			HHGBAFJPHEF.MergeFrom(FAGMGGJEEDO.HHGBAFJPHEF);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOEDJDHKDEJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOEDJDHKDEJ Clone()
	{
		return new JOEDJDHKDEJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PGNJGJFNECM.CalculateSize(IFEHCLBJFOL);
		if (FCBNCBLADJF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HHGBAFJPHEF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NAFMLNDGLNP.GetHashCode();
		if (FCBNCBLADJF != null)
		{
			num ^= HHGBAFJPHEF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
