using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KKPPFFMNPJP : IMessage<KKPPFFMNPJP>, IMessage, IEquatable<KKPPFFMNPJP>, IDeepCloneable<KKPPFFMNPJP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KKPPFFMNPJP> MMNJJHHIGGP = new MessageParser<KKPPFFMNPJP>(() => new KKPPFFMNPJP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LAJNCPNDJBO = 1;

	private static readonly MapField<uint, CEHEJLLMLCN>.Codec GFHMAELEIKN = new MapField<uint, CEHEJLLMLCN>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CEHEJLLMLCN.IDHIIDONIOL), 10u);

	private readonly MapField<uint, CEHEJLLMLCN> AMFGNFGKONI = new MapField<uint, CEHEJLLMLCN>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KKPPFFMNPJP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(101);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, CEHEJLLMLCN> AKEFGDNLCMF => AMFGNFGKONI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKPPFFMNPJP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AMFGNFGKONI.WriteTo(ref PIDKCNDGKEF, GFHMAELEIKN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKPPFFMNPJP(KKPPFFMNPJP FAGMGGJEEDO)
		: this()
	{
		AMFGNFGKONI = FAGMGGJEEDO.AMFGNFGKONI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += AMFGNFGKONI.CalculateSize(GFHMAELEIKN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				AMFGNFGKONI.AddEntriesFrom(ref NJLELAOLJLP, GFHMAELEIKN);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKPPFFMNPJP Clone()
	{
		return new KKPPFFMNPJP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KKPPFFMNPJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AKEFGDNLCMF.Equals(FAGMGGJEEDO.AKEFGDNLCMF))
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
	public void MergeFrom(KKPPFFMNPJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AMFGNFGKONI.Add(FAGMGGJEEDO.AMFGNFGKONI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10440u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKPPFFMNPJP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AKEFGDNLCMF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
