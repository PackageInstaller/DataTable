using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CANLPIKCEJD : IMessage<CANLPIKCEJD>, IMessage, IEquatable<CANLPIKCEJD>, IDeepCloneable<CANLPIKCEJD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CANLPIKCEJD> MMNJJHHIGGP = new MessageParser<CANLPIKCEJD>(() => new CANLPIKCEJD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LOOHEDGKHJM = 1;

	private static readonly MapField<uint, DAFJBIAPLNJ>.Codec CJJNONCDBME = new MapField<uint, DAFJBIAPLNJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DAFJBIAPLNJ.IDHIIDONIOL), 10u);

	private readonly MapField<uint, DAFJBIAPLNJ> EMFAHGLMCLL = new MapField<uint, DAFJBIAPLNJ>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CANLPIKCEJD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(198);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, DAFJBIAPLNJ> NGNOGMOAOKE => EMFAHGLMCLL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CANLPIKCEJD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CANLPIKCEJD Clone()
	{
		return new CANLPIKCEJD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CANLPIKCEJD()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += EMFAHGLMCLL.CalculateSize(CJJNONCDBME);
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
		num ^= NGNOGMOAOKE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CANLPIKCEJD(CANLPIKCEJD FAGMGGJEEDO)
		: this()
	{
		EMFAHGLMCLL = FAGMGGJEEDO.EMFAHGLMCLL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CANLPIKCEJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NGNOGMOAOKE.Equals(FAGMGGJEEDO.NGNOGMOAOKE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29413u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CANLPIKCEJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EMFAHGLMCLL.Add(FAGMGGJEEDO.EMFAHGLMCLL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				EMFAHGLMCLL.AddEntriesFrom(ref NJLELAOLJLP, CJJNONCDBME);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EMFAHGLMCLL.WriteTo(ref PIDKCNDGKEF, CJJNONCDBME);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
