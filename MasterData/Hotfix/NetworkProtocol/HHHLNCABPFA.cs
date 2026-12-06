using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HHHLNCABPFA : IMessage<HHHLNCABPFA>, IMessage, IEquatable<HHHLNCABPFA>, IDeepCloneable<HHHLNCABPFA>, IBufferMessage
{
	private static readonly MessageParser<HHHLNCABPFA> MMNJJHHIGGP = new MessageParser<HHHLNCABPFA>(() => new HHHLNCABPFA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MMBGPOKCBPI = 1;

	private uint PFLNJBGGALP;

	public const int ADANDPHBAKA = 2;

	private static readonly MapField<uint, bool>.Codec GLKCCKGINAH = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> NMEPLHCJNGL = new MapField<uint, bool>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HHHLNCABPFA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JILCHALKDEI
	{
		get
		{
			return PFLNJBGGALP;
		}
		set
		{
			PFLNJBGGALP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> KLGDOEJLLGI => NMEPLHCJNGL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHHLNCABPFA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JILCHALKDEI != 0)
		{
			num ^= JILCHALKDEI.GetHashCode();
		}
		num ^= KLGDOEJLLGI.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HHHLNCABPFA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JILCHALKDEI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JILCHALKDEI);
		}
		num += NMEPLHCJNGL.CalculateSize(GLKCCKGINAH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HHHLNCABPFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JILCHALKDEI != 0)
			{
				JILCHALKDEI = FAGMGGJEEDO.JILCHALKDEI;
			}
			NMEPLHCJNGL.Add(FAGMGGJEEDO.NMEPLHCJNGL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HHHLNCABPFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JILCHALKDEI != FAGMGGJEEDO.JILCHALKDEI)
		{
			return false;
		}
		if (!KLGDOEJLLGI.Equals(FAGMGGJEEDO.KLGDOEJLLGI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HHHLNCABPFA(HHHLNCABPFA FAGMGGJEEDO)
		: this()
	{
		PFLNJBGGALP = FAGMGGJEEDO.PFLNJBGGALP;
		NMEPLHCJNGL = FAGMGGJEEDO.NMEPLHCJNGL.Clone();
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
				JILCHALKDEI = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NMEPLHCJNGL.AddEntriesFrom(ref NJLELAOLJLP, GLKCCKGINAH);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HHHLNCABPFA Clone()
	{
		return new HHHLNCABPFA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JILCHALKDEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JILCHALKDEI);
		}
		NMEPLHCJNGL.WriteTo(ref PIDKCNDGKEF, GLKCCKGINAH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
