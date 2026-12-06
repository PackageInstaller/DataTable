using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CLGINJLDFFL : IMessage<CLGINJLDFFL>, IMessage, IEquatable<CLGINJLDFFL>, IDeepCloneable<CLGINJLDFFL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CLGINJLDFFL> MMNJJHHIGGP = new MessageParser<CLGINJLDFFL>(() => new CLGINJLDFFL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KKGGGEHMLJF = 1;

	private static readonly MapField<uint, CJFLKAICPHL>.Codec IPGFHHHJADO = new MapField<uint, CJFLKAICPHL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CJFLKAICPHL.IDHIIDONIOL), 10u);

	private readonly MapField<uint, CJFLKAICPHL> MFJPJAPCKEP = new MapField<uint, CJFLKAICPHL>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CLGINJLDFFL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(38);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CJFLKAICPHL> HIBJAEBKMLM => MFJPJAPCKEP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HIBJAEBKMLM.GetHashCode();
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
	public int CalculateSize()
	{
		int num = 0;
		num += MFJPJAPCKEP.CalculateSize(IPGFHHHJADO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MFJPJAPCKEP.WriteTo(ref PIDKCNDGKEF, IPGFHHHJADO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				MFJPJAPCKEP.AddEntriesFrom(ref NJLELAOLJLP, IPGFHHHJADO);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CLGINJLDFFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HIBJAEBKMLM.Equals(FAGMGGJEEDO.HIBJAEBKMLM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CLGINJLDFFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MFJPJAPCKEP.Add(FAGMGGJEEDO.MFJPJAPCKEP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CLGINJLDFFL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLGINJLDFFL(CLGINJLDFFL FAGMGGJEEDO)
		: this()
	{
		MFJPJAPCKEP = FAGMGGJEEDO.MFJPJAPCKEP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12565u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLGINJLDFFL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLGINJLDFFL Clone()
	{
		return new CLGINJLDFFL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
