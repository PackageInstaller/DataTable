using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LHLBMOADPAM : IMessage<LHLBMOADPAM>, IMessage, IEquatable<LHLBMOADPAM>, IDeepCloneable<LHLBMOADPAM>, IBufferMessage
{
	private static readonly MessageParser<LHLBMOADPAM> MMNJJHHIGGP = new MessageParser<LHLBMOADPAM>(() => new LHLBMOADPAM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KGFMHHHEPHK = 1;

	private static readonly MapField<uint, GHHEAGGPFBF>.Codec HICFIHJGACP = new MapField<uint, GHHEAGGPFBF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GHHEAGGPFBF.IDHIIDONIOL), 10u);

	private readonly MapField<uint, GHHEAGGPFBF> NJOGHFAIKPD = new MapField<uint, GHHEAGGPFBF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LHLBMOADPAM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NoticeReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GHHEAGGPFBF> BCCAHLPLDKO => NJOGHFAIKPD;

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
				NJOGHFAIKPD.AddEntriesFrom(ref NJLELAOLJLP, HICFIHJGACP);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NJOGHFAIKPD.WriteTo(ref PIDKCNDGKEF, HICFIHJGACP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += NJOGHFAIKPD.CalculateSize(HICFIHJGACP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHLBMOADPAM(LHLBMOADPAM FAGMGGJEEDO)
		: this()
	{
		NJOGHFAIKPD = FAGMGGJEEDO.NJOGHFAIKPD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LHLBMOADPAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NJOGHFAIKPD.Add(FAGMGGJEEDO.NJOGHFAIKPD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LHLBMOADPAM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHLBMOADPAM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BCCAHLPLDKO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LHLBMOADPAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BCCAHLPLDKO.Equals(FAGMGGJEEDO.BCCAHLPLDKO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHLBMOADPAM Clone()
	{
		return new LHLBMOADPAM(this);
	}
}
