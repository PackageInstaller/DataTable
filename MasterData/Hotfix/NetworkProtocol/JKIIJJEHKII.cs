using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JKIIJJEHKII : IMessage<JKIIJJEHKII>, IMessage, IEquatable<JKIIJJEHKII>, IDeepCloneable<JKIIJJEHKII>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JKIIJJEHKII> MMNJJHHIGGP = new MessageParser<JKIIJJEHKII>(() => new JKIIJJEHKII());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KAMPGOGCHHA = 1;

	private static readonly MapField<uint, NDNNJNFBIOM>.Codec OOHBFEJGBIF = new MapField<uint, NDNNJNFBIOM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NDNNJNFBIOM.IDHIIDONIOL), 10u);

	private readonly MapField<uint, NDNNJNFBIOM> NAGJKPGKNNL = new MapField<uint, NDNNJNFBIOM>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JKIIJJEHKII> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(203);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NDNNJNFBIOM> DFGMFOHMBBI => NAGJKPGKNNL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JKIIJJEHKII Clone()
	{
		return new JKIIJJEHKII(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JKIIJJEHKII()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DFGMFOHMBBI.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JKIIJJEHKII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DFGMFOHMBBI.Equals(FAGMGGJEEDO.DFGMFOHMBBI))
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
		num += NAGJKPGKNNL.CalculateSize(OOHBFEJGBIF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 12656u;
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
		NAGJKPGKNNL.WriteTo(ref PIDKCNDGKEF, OOHBFEJGBIF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKIIJJEHKII);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JKIIJJEHKII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NAGJKPGKNNL.Add(FAGMGGJEEDO.NAGJKPGKNNL);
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
	public JKIIJJEHKII(JKIIJJEHKII FAGMGGJEEDO)
		: this()
	{
		NAGJKPGKNNL = FAGMGGJEEDO.NAGJKPGKNNL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				NAGJKPGKNNL.AddEntriesFrom(ref NJLELAOLJLP, OOHBFEJGBIF);
			}
		}
	}
}
