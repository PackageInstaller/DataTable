using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JOFOLCBIJCJ : IMessage<JOFOLCBIJCJ>, IMessage, IEquatable<JOFOLCBIJCJ>, IDeepCloneable<JOFOLCBIJCJ>, IBufferMessage
{
	private static readonly MessageParser<JOFOLCBIJCJ> MMNJJHHIGGP = new MessageParser<JOFOLCBIJCJ>(() => new JOFOLCBIJCJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AJPFJDFEEGI = 1;

	private uint FMGMOHHMOMM;

	public const int LOOHEDGKHJM = 2;

	private static readonly MapField<uint, NIEGLFOPNPO>.Codec CJJNONCDBME = new MapField<uint, NIEGLFOPNPO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NIEGLFOPNPO.IDHIIDONIOL), 18u);

	private readonly MapField<uint, NIEGLFOPNPO> EMFAHGLMCLL = new MapField<uint, NIEGLFOPNPO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JOFOLCBIJCJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(17);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NIEGLFOPNPO> NGNOGMOAOKE => EMFAHGLMCLL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JOFOLCBIJCJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IMIFHEPKEAK != 0)
			{
				IMIFHEPKEAK = FAGMGGJEEDO.IMIFHEPKEAK;
			}
			EMFAHGLMCLL.Add(FAGMGGJEEDO.EMFAHGLMCLL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOFOLCBIJCJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOFOLCBIJCJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IMIFHEPKEAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IMIFHEPKEAK);
		}
		EMFAHGLMCLL.WriteTo(ref PIDKCNDGKEF, CJJNONCDBME);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOFOLCBIJCJ Clone()
	{
		return new JOFOLCBIJCJ(this);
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
		num ^= NGNOGMOAOKE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
		num += EMFAHGLMCLL.CalculateSize(CJJNONCDBME);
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
	public bool Equals(JOFOLCBIJCJ FAGMGGJEEDO)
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
		if (!NGNOGMOAOKE.Equals(FAGMGGJEEDO.NGNOGMOAOKE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOFOLCBIJCJ(JOFOLCBIJCJ FAGMGGJEEDO)
		: this()
	{
		FMGMOHHMOMM = FAGMGGJEEDO.FMGMOHHMOMM;
		EMFAHGLMCLL = FAGMGGJEEDO.EMFAHGLMCLL.Clone();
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
				EMFAHGLMCLL.AddEntriesFrom(ref NJLELAOLJLP, CJJNONCDBME);
				break;
			}
		}
	}
}
