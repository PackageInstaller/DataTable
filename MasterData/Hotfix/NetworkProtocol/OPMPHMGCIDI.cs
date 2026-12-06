using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class OPMPHMGCIDI : IMessage<OPMPHMGCIDI>, IMessage, IEquatable<OPMPHMGCIDI>, IDeepCloneable<OPMPHMGCIDI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OPMPHMGCIDI> MMNJJHHIGGP = new MessageParser<OPMPHMGCIDI>(() => new OPMPHMGCIDI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MMCAKNIDBMO = 1;

	private static readonly MapField<uint, KDLAEFGBEME>.Codec JNPKJEDFGEC = new MapField<uint, KDLAEFGBEME>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KDLAEFGBEME.IDHIIDONIOL), 10u);

	private readonly MapField<uint, KDLAEFGBEME> EDIEBLJIPBJ = new MapField<uint, KDLAEFGBEME>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OPMPHMGCIDI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(207);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, KDLAEFGBEME> EDMIOPNCBFG => EDIEBLJIPBJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EDMIOPNCBFG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EDIEBLJIPBJ.WriteTo(ref PIDKCNDGKEF, JNPKJEDFGEC);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OPMPHMGCIDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EDIEBLJIPBJ.Add(FAGMGGJEEDO.EDIEBLJIPBJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OPMPHMGCIDI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OPMPHMGCIDI Clone()
	{
		return new OPMPHMGCIDI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OPMPHMGCIDI(OPMPHMGCIDI FAGMGGJEEDO)
		: this()
	{
		EDIEBLJIPBJ = FAGMGGJEEDO.EDIEBLJIPBJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OPMPHMGCIDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EDMIOPNCBFG.Equals(FAGMGGJEEDO.EDMIOPNCBFG))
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
		num += EDIEBLJIPBJ.CalculateSize(JNPKJEDFGEC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OPMPHMGCIDI()
	{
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
				EDIEBLJIPBJ.AddEntriesFrom(ref NJLELAOLJLP, JNPKJEDFGEC);
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29425u;
	}
}
