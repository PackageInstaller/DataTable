using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class POEKPBOKCDI : IMessage<POEKPBOKCDI>, IMessage, IEquatable<POEKPBOKCDI>, IDeepCloneable<POEKPBOKCDI>, IBufferMessage
{
	private static readonly MessageParser<POEKPBOKCDI> MMNJJHHIGGP = new MessageParser<POEKPBOKCDI>(() => new POEKPBOKCDI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KJDGCMPNEGF = 2;

	private uint DLCJDMPHCIK;

	public const int OPBNPEGPNEE = 3;

	private static readonly FieldCodec<uint> BHMMGJMDODJ = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> MALFLMOGAON = new RepeatedField<uint>();

	public const int MAPKMMIKJBB = 4;

	private int EGIKDHJPDMN;

	public const int MINJMILMCNN = 5;

	private static readonly MapField<uint, bool>.Codec LIIGHJNMGCH = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 42u);

	private readonly MapField<uint, bool> ALNHIOMPPCL = new MapField<uint, bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<POEKPBOKCDI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public uint HPFJDJLMIGD
	{
		get
		{
			return DLCJDMPHCIK;
		}
		set
		{
			DLCJDMPHCIK = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ILFEDBKPEBC => MALFLMOGAON;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FABFCJJJIHG
	{
		get
		{
			return EGIKDHJPDMN;
		}
		set
		{
			EGIKDHJPDMN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> GPEEMNHOAIJ => ALNHIOMPPCL;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public POEKPBOKCDI Clone()
	{
		return new POEKPBOKCDI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POEKPBOKCDI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public POEKPBOKCDI(POEKPBOKCDI FAGMGGJEEDO)
		: this()
	{
		DLCJDMPHCIK = FAGMGGJEEDO.DLCJDMPHCIK;
		MALFLMOGAON = FAGMGGJEEDO.MALFLMOGAON.Clone();
		EGIKDHJPDMN = FAGMGGJEEDO.EGIKDHJPDMN;
		ALNHIOMPPCL = FAGMGGJEEDO.ALNHIOMPPCL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HPFJDJLMIGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HPFJDJLMIGD);
		}
		MALFLMOGAON.WriteTo(ref PIDKCNDGKEF, BHMMGJMDODJ);
		if (FABFCJJJIHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(FABFCJJJIHG);
		}
		ALNHIOMPPCL.WriteTo(ref PIDKCNDGKEF, LIIGHJNMGCH);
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 16u:
				HPFJDJLMIGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				MALFLMOGAON.AddEntriesFrom(ref NJLELAOLJLP, BHMMGJMDODJ);
				break;
			case 32u:
				FABFCJJJIHG = NJLELAOLJLP.ReadInt32();
				break;
			case 42u:
				ALNHIOMPPCL.AddEntriesFrom(ref NJLELAOLJLP, LIIGHJNMGCH);
				break;
			}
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
	public void MergeFrom(POEKPBOKCDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HPFJDJLMIGD != 0)
			{
				HPFJDJLMIGD = FAGMGGJEEDO.HPFJDJLMIGD;
			}
			MALFLMOGAON.Add(FAGMGGJEEDO.MALFLMOGAON);
			if (FAGMGGJEEDO.FABFCJJJIHG != 0)
			{
				FABFCJJJIHG = FAGMGGJEEDO.FABFCJJJIHG;
			}
			ALNHIOMPPCL.Add(FAGMGGJEEDO.ALNHIOMPPCL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(POEKPBOKCDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HPFJDJLMIGD != FAGMGGJEEDO.HPFJDJLMIGD)
		{
			return false;
		}
		if (!MALFLMOGAON.Equals(FAGMGGJEEDO.MALFLMOGAON))
		{
			return false;
		}
		if (FABFCJJJIHG != FAGMGGJEEDO.FABFCJJJIHG)
		{
			return false;
		}
		if (!GPEEMNHOAIJ.Equals(FAGMGGJEEDO.GPEEMNHOAIJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HPFJDJLMIGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPFJDJLMIGD);
		}
		num += MALFLMOGAON.CalculateSize(BHMMGJMDODJ);
		if (FABFCJJJIHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FABFCJJJIHG);
		}
		num += ALNHIOMPPCL.CalculateSize(LIIGHJNMGCH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public POEKPBOKCDI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HPFJDJLMIGD != 0)
		{
			num ^= HPFJDJLMIGD.GetHashCode();
		}
		num ^= MALFLMOGAON.GetHashCode();
		if (FABFCJJJIHG != 0)
		{
			num ^= FABFCJJJIHG.GetHashCode();
		}
		num ^= GPEEMNHOAIJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
