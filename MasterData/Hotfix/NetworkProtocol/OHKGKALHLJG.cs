using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OHKGKALHLJG : IMessage<OHKGKALHLJG>, IMessage, IEquatable<OHKGKALHLJG>, IDeepCloneable<OHKGKALHLJG>, IBufferMessage
{
	private static readonly MessageParser<OHKGKALHLJG> MMNJJHHIGGP = new MessageParser<OHKGKALHLJG>(() => new OHKGKALHLJG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OJKJICMFCAN = 1;

	private uint KAPGPGMAAPL;

	public const int KGHJNDCFKGA = 3;

	private static readonly MapField<uint, FOJOOBLJPJM>.Codec LAPKHNEGPJE = new MapField<uint, FOJOOBLJPJM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FOJOOBLJPJM.IDHIIDONIOL), 26u);

	private readonly MapField<uint, FOJOOBLJPJM> ANOENNKMKHE = new MapField<uint, FOJOOBLJPJM>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OHKGKALHLJG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MIABIJBFLBE
	{
		get
		{
			return KAPGPGMAAPL;
		}
		set
		{
			KAPGPGMAAPL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, FOJOOBLJPJM> BCCOMKBMHIJ => ANOENNKMKHE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MIABIJBFLBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MIABIJBFLBE);
		}
		ANOENNKMKHE.WriteTo(ref PIDKCNDGKEF, LAPKHNEGPJE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OHKGKALHLJG Clone()
	{
		return new OHKGKALHLJG(this);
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
				MIABIJBFLBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				ANOENNKMKHE.AddEntriesFrom(ref NJLELAOLJLP, LAPKHNEGPJE);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OHKGKALHLJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MIABIJBFLBE != FAGMGGJEEDO.MIABIJBFLBE)
		{
			return false;
		}
		if (!BCCOMKBMHIJ.Equals(FAGMGGJEEDO.BCCOMKBMHIJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHKGKALHLJG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OHKGKALHLJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MIABIJBFLBE != 0)
			{
				MIABIJBFLBE = FAGMGGJEEDO.MIABIJBFLBE;
			}
			ANOENNKMKHE.Add(FAGMGGJEEDO.ANOENNKMKHE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MIABIJBFLBE != 0)
		{
			num ^= MIABIJBFLBE.GetHashCode();
		}
		num ^= BCCOMKBMHIJ.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHKGKALHLJG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MIABIJBFLBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIABIJBFLBE);
		}
		num += ANOENNKMKHE.CalculateSize(LAPKHNEGPJE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHKGKALHLJG(OHKGKALHLJG FAGMGGJEEDO)
		: this()
	{
		KAPGPGMAAPL = FAGMGGJEEDO.KAPGPGMAAPL;
		ANOENNKMKHE = FAGMGGJEEDO.ANOENNKMKHE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
