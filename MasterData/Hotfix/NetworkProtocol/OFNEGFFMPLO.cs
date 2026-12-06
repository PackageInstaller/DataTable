using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OFNEGFFMPLO : IMessage<OFNEGFFMPLO>, IMessage, IEquatable<OFNEGFFMPLO>, IDeepCloneable<OFNEGFFMPLO>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class CDCCBFNLLIC
	{
		public enum ANNJFJIICDM
		{
			[OriginalName("None")]
			None,
			[OriginalName("Lounge")]
			Lounge,
			[OriginalName("Barrack")]
			Barrack
		}
	}

	private static readonly MessageParser<OFNEGFFMPLO> MMNJJHHIGGP = new MessageParser<OFNEGFFMPLO>(() => new OFNEGFFMPLO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ONJMPFGBKPE = 1;

	private static readonly MapField<uint, PDMBMPHGPGC>.Codec GFIFCJICKDC = new MapField<uint, PDMBMPHGPGC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PDMBMPHGPGC.IDHIIDONIOL), 10u);

	private readonly MapField<uint, PDMBMPHGPGC> MEGPBCKPEAP = new MapField<uint, PDMBMPHGPGC>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OFNEGFFMPLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(24);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, PDMBMPHGPGC> BEFEMBCODGO => MEGPBCKPEAP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFNEGFFMPLO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OFNEGFFMPLO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OFNEGFFMPLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MEGPBCKPEAP.Add(FAGMGGJEEDO.MEGPBCKPEAP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public bool Equals(OFNEGFFMPLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BEFEMBCODGO.Equals(FAGMGGJEEDO.BEFEMBCODGO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				MEGPBCKPEAP.AddEntriesFrom(ref NJLELAOLJLP, GFIFCJICKDC);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OFNEGFFMPLO(OFNEGFFMPLO FAGMGGJEEDO)
		: this()
	{
		MEGPBCKPEAP = FAGMGGJEEDO.MEGPBCKPEAP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BEFEMBCODGO.GetHashCode();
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
	public OFNEGFFMPLO Clone()
	{
		return new OFNEGFFMPLO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MEGPBCKPEAP.CalculateSize(GFIFCJICKDC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MEGPBCKPEAP.WriteTo(ref PIDKCNDGKEF, GFIFCJICKDC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
