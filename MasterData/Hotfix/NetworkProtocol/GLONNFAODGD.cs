using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GLONNFAODGD : IMessage<GLONNFAODGD>, IMessage, IEquatable<GLONNFAODGD>, IDeepCloneable<GLONNFAODGD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GLONNFAODGD> MMNJJHHIGGP = new MessageParser<GLONNFAODGD>(() => new GLONNFAODGD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LOOHEDGKHJM = 1;

	private static readonly MapField<uint, NIEGLFOPNPO>.Codec CJJNONCDBME = new MapField<uint, NIEGLFOPNPO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NIEGLFOPNPO.IDHIIDONIOL), 10u);

	private readonly MapField<uint, NIEGLFOPNPO> EMFAHGLMCLL = new MapField<uint, NIEGLFOPNPO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GLONNFAODGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(231);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, NIEGLFOPNPO> NGNOGMOAOKE => EMFAHGLMCLL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EMFAHGLMCLL.WriteTo(ref PIDKCNDGKEF, CJJNONCDBME);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GLONNFAODGD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GLONNFAODGD FAGMGGJEEDO)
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
	public GLONNFAODGD Clone()
	{
		return new GLONNFAODGD(this);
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
	public GLONNFAODGD(GLONNFAODGD FAGMGGJEEDO)
		: this()
	{
		EMFAHGLMCLL = FAGMGGJEEDO.EMFAHGLMCLL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GLONNFAODGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EMFAHGLMCLL.Add(FAGMGGJEEDO.EMFAHGLMCLL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLONNFAODGD()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	public uint KGGCAEPMFHB()
	{
		return 29461u;
	}
}
