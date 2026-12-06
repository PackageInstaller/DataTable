using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KJOJIJMDKDC : IMessage<KJOJIJMDKDC>, IMessage, IEquatable<KJOJIJMDKDC>, IDeepCloneable<KJOJIJMDKDC>, IBufferMessage
{
	private static readonly MessageParser<KJOJIJMDKDC> MMNJJHHIGGP = new MessageParser<KJOJIJMDKDC>(() => new KJOJIJMDKDC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IKMAALEJAJO = 1;

	private ulong FHNHHMKHFDL;

	public const int BDKDJLCIPKA = 2;

	private static readonly MapField<ulong, uint>.Codec ADBMEDBKMFA = new MapField<ulong, uint>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<ulong, uint> EODDDKENOOD = new MapField<ulong, uint>();

	public const int KEKKGEEIOMN = 3;

	private static readonly MapField<ulong, uint>.Codec JEMCGGGCEKI = new MapField<ulong, uint>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<ulong, uint> LOMCANNIADB = new MapField<ulong, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KJOJIJMDKDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong NCJEBBJBGDG
	{
		get
		{
			return FHNHHMKHFDL;
		}
		set
		{
			FHNHHMKHFDL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, uint> LEGEIGPMPAO => EODDDKENOOD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, uint> DJFLDIGDAMB => LOMCANNIADB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KJOJIJMDKDC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KJOJIJMDKDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NCJEBBJBGDG != FAGMGGJEEDO.NCJEBBJBGDG)
		{
			return false;
		}
		if (!LEGEIGPMPAO.Equals(FAGMGGJEEDO.LEGEIGPMPAO))
		{
			return false;
		}
		if (!DJFLDIGDAMB.Equals(FAGMGGJEEDO.DJFLDIGDAMB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KJOJIJMDKDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NCJEBBJBGDG != 0L)
			{
				NCJEBBJBGDG = FAGMGGJEEDO.NCJEBBJBGDG;
			}
			EODDDKENOOD.Add(FAGMGGJEEDO.EODDDKENOOD);
			LOMCANNIADB.Add(FAGMGGJEEDO.LOMCANNIADB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NCJEBBJBGDG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(NCJEBBJBGDG);
		}
		num += EODDDKENOOD.CalculateSize(ADBMEDBKMFA);
		num += LOMCANNIADB.CalculateSize(JEMCGGGCEKI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KJOJIJMDKDC(KJOJIJMDKDC FAGMGGJEEDO)
		: this()
	{
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL;
		EODDDKENOOD = FAGMGGJEEDO.EODDDKENOOD.Clone();
		LOMCANNIADB = FAGMGGJEEDO.LOMCANNIADB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				NCJEBBJBGDG = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				EODDDKENOOD.AddEntriesFrom(ref NJLELAOLJLP, ADBMEDBKMFA);
				break;
			case 26u:
				LOMCANNIADB.AddEntriesFrom(ref NJLELAOLJLP, JEMCGGGCEKI);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJOJIJMDKDC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NCJEBBJBGDG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(NCJEBBJBGDG);
		}
		EODDDKENOOD.WriteTo(ref PIDKCNDGKEF, ADBMEDBKMFA);
		LOMCANNIADB.WriteTo(ref PIDKCNDGKEF, JEMCGGGCEKI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NCJEBBJBGDG != 0L)
		{
			num ^= NCJEBBJBGDG.GetHashCode();
		}
		num ^= LEGEIGPMPAO.GetHashCode();
		num ^= DJFLDIGDAMB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KJOJIJMDKDC Clone()
	{
		return new KJOJIJMDKDC(this);
	}
}
