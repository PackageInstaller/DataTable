using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class APFCNDMIIBI : IMessage<APFCNDMIIBI>, IMessage, IEquatable<APFCNDMIIBI>, IDeepCloneable<APFCNDMIIBI>, IBufferMessage
{
	private static readonly MessageParser<APFCNDMIIBI> MMNJJHHIGGP = new MessageParser<APFCNDMIIBI>(() => new APFCNDMIIBI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LCJHADMHILO = 4;

	private static readonly MapField<uint, MDBPMDKGCIF>.Codec BLAGNOBEKBC = new MapField<uint, MDBPMDKGCIF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, MDBPMDKGCIF.IDHIIDONIOL), 34u);

	private readonly MapField<uint, MDBPMDKGCIF> PPLACEEADCC = new MapField<uint, MDBPMDKGCIF>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<APFCNDMIIBI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(18);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, MDBPMDKGCIF> HJLODMHFGIA => PPLACEEADCC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PPLACEEADCC.WriteTo(ref PIDKCNDGKEF, BLAGNOBEKBC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HJLODMHFGIA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APFCNDMIIBI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PPLACEEADCC.CalculateSize(BLAGNOBEKBC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(APFCNDMIIBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PPLACEEADCC.Add(FAGMGGJEEDO.PPLACEEADCC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public APFCNDMIIBI Clone()
	{
		return new APFCNDMIIBI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 34)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				PPLACEEADCC.AddEntriesFrom(ref NJLELAOLJLP, BLAGNOBEKBC);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(APFCNDMIIBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HJLODMHFGIA.Equals(FAGMGGJEEDO.HJLODMHFGIA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public APFCNDMIIBI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public APFCNDMIIBI(APFCNDMIIBI FAGMGGJEEDO)
		: this()
	{
		PPLACEEADCC = FAGMGGJEEDO.PPLACEEADCC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
