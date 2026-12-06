using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MCIAKABPFDC : IMessage<MCIAKABPFDC>, IMessage, IEquatable<MCIAKABPFDC>, IDeepCloneable<MCIAKABPFDC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MCIAKABPFDC> MMNJJHHIGGP = new MessageParser<MCIAKABPFDC>(() => new MCIAKABPFDC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KGFMHHHEPHK = 1;

	private static readonly MapField<uint, GHHEAGGPFBF>.Codec HICFIHJGACP = new MapField<uint, GHHEAGGPFBF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GHHEAGGPFBF.IDHIIDONIOL), 10u);

	private readonly MapField<uint, GHHEAGGPFBF> NJOGHFAIKPD = new MapField<uint, GHHEAGGPFBF>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MCIAKABPFDC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GHHEAGGPFBF> BCCAHLPLDKO => NJOGHFAIKPD;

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MCIAKABPFDC Clone()
	{
		return new MCIAKABPFDC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MCIAKABPFDC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCIAKABPFDC(MCIAKABPFDC FAGMGGJEEDO)
		: this()
	{
		NJOGHFAIKPD = FAGMGGJEEDO.NJOGHFAIKPD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MCIAKABPFDC FAGMGGJEEDO)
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

	public uint KGGCAEPMFHB()
	{
		return 10404u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MCIAKABPFDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NJOGHFAIKPD.Add(FAGMGGJEEDO.NJOGHFAIKPD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				NJOGHFAIKPD.AddEntriesFrom(ref NJLELAOLJLP, HICFIHJGACP);
			}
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
	public MCIAKABPFDC()
	{
	}
}
