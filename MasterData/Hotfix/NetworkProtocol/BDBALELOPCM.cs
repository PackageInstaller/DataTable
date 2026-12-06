using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BDBALELOPCM : IMessage<BDBALELOPCM>, IMessage, IEquatable<BDBALELOPCM>, IDeepCloneable<BDBALELOPCM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BDBALELOPCM> MMNJJHHIGGP = new MessageParser<BDBALELOPCM>(() => new BDBALELOPCM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAHJGJKJEAO = 1;

	private static readonly MapField<uint, HEHAKFLNIJG>.Codec AGBMMPFBGPC = new MapField<uint, HEHAKFLNIJG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HEHAKFLNIJG.IDHIIDONIOL), 10u);

	private readonly MapField<uint, HEHAKFLNIJG> KDKDCJEPJPN = new MapField<uint, HEHAKFLNIJG>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BDBALELOPCM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(70);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HEHAKFLNIJG> KPOBJBNKLJP => KDKDCJEPJPN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDBALELOPCM(BDBALELOPCM FAGMGGJEEDO)
		: this()
	{
		KDKDCJEPJPN = FAGMGGJEEDO.KDKDCJEPJPN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDBALELOPCM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BDBALELOPCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KPOBJBNKLJP.Equals(FAGMGGJEEDO.KPOBJBNKLJP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDBALELOPCM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDBALELOPCM Clone()
	{
		return new BDBALELOPCM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 12567u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BDBALELOPCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KDKDCJEPJPN.Add(FAGMGGJEEDO.KDKDCJEPJPN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KDKDCJEPJPN.WriteTo(ref PIDKCNDGKEF, AGBMMPFBGPC);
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
				KDKDCJEPJPN.AddEntriesFrom(ref NJLELAOLJLP, AGBMMPFBGPC);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KPOBJBNKLJP.GetHashCode();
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
		num += KDKDCJEPJPN.CalculateSize(AGBMMPFBGPC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
