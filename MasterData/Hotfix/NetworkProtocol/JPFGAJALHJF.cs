using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JPFGAJALHJF : IMessage<JPFGAJALHJF>, IMessage, IEquatable<JPFGAJALHJF>, IDeepCloneable<JPFGAJALHJF>, IBufferMessage
{
	private static readonly MessageParser<JPFGAJALHJF> MMNJJHHIGGP = new MessageParser<JPFGAJALHJF>(() => new JPFGAJALHJF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AJPFJDFEEGI = 1;

	private uint FMGMOHHMOMM;

	public const int MMCAKNIDBMO = 2;

	private static readonly MapField<uint, KDLAEFGBEME>.Codec JNPKJEDFGEC = new MapField<uint, KDLAEFGBEME>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KDLAEFGBEME.IDHIIDONIOL), 18u);

	private readonly MapField<uint, KDLAEFGBEME> EDIEBLJIPBJ = new MapField<uint, KDLAEFGBEME>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JPFGAJALHJF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IMIFHEPKEAK
	{
		get
		{
			return FMGMOHHMOMM;
		}
		set
		{
			FMGMOHHMOMM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, KDLAEFGBEME> EDMIOPNCBFG => EDIEBLJIPBJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPFGAJALHJF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JPFGAJALHJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IMIFHEPKEAK != FAGMGGJEEDO.IMIFHEPKEAK)
		{
			return false;
		}
		if (!EDMIOPNCBFG.Equals(FAGMGGJEEDO.EDMIOPNCBFG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPFGAJALHJF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IMIFHEPKEAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMIFHEPKEAK);
		}
		num += EDIEBLJIPBJ.CalculateSize(JNPKJEDFGEC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IMIFHEPKEAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IMIFHEPKEAK);
		}
		EDIEBLJIPBJ.WriteTo(ref PIDKCNDGKEF, JNPKJEDFGEC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPFGAJALHJF Clone()
	{
		return new JPFGAJALHJF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JPFGAJALHJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IMIFHEPKEAK != 0)
			{
				IMIFHEPKEAK = FAGMGGJEEDO.IMIFHEPKEAK;
			}
			EDIEBLJIPBJ.Add(FAGMGGJEEDO.EDIEBLJIPBJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IMIFHEPKEAK != 0)
		{
			num ^= IMIFHEPKEAK.GetHashCode();
		}
		num ^= EDMIOPNCBFG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPFGAJALHJF(JPFGAJALHJF FAGMGGJEEDO)
		: this()
	{
		FMGMOHHMOMM = FAGMGGJEEDO.FMGMOHHMOMM;
		EDIEBLJIPBJ = FAGMGGJEEDO.EDIEBLJIPBJ.Clone();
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
			case 8u:
				IMIFHEPKEAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				EDIEBLJIPBJ.AddEntriesFrom(ref NJLELAOLJLP, JNPKJEDFGEC);
				break;
			}
		}
	}
}
