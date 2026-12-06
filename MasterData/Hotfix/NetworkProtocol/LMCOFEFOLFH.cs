using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LMCOFEFOLFH : IMessage<LMCOFEFOLFH>, IMessage, IEquatable<LMCOFEFOLFH>, IDeepCloneable<LMCOFEFOLFH>, IBufferMessage
{
	private static readonly MessageParser<LMCOFEFOLFH> MMNJJHHIGGP = new MessageParser<LMCOFEFOLFH>(() => new LMCOFEFOLFH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AJPFJDFEEGI = 1;

	private uint FMGMOHHMOMM;

	public const int LOOHEDGKHJM = 2;

	private static readonly MapField<uint, DAFJBIAPLNJ>.Codec CJJNONCDBME = new MapField<uint, DAFJBIAPLNJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DAFJBIAPLNJ.IDHIIDONIOL), 18u);

	private readonly MapField<uint, DAFJBIAPLNJ> EMFAHGLMCLL = new MapField<uint, DAFJBIAPLNJ>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LMCOFEFOLFH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public MapField<uint, DAFJBIAPLNJ> NGNOGMOAOKE => EMFAHGLMCLL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LMCOFEFOLFH FAGMGGJEEDO)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LMCOFEFOLFH FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMCOFEFOLFH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMCOFEFOLFH);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LMCOFEFOLFH(LMCOFEFOLFH FAGMGGJEEDO)
		: this()
	{
		FMGMOHHMOMM = FAGMGGJEEDO.FMGMOHHMOMM;
		EMFAHGLMCLL = FAGMGGJEEDO.EMFAHGLMCLL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				IMIFHEPKEAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				EMFAHGLMCLL.AddEntriesFrom(ref NJLELAOLJLP, CJJNONCDBME);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMCOFEFOLFH Clone()
	{
		return new LMCOFEFOLFH(this);
	}
}
