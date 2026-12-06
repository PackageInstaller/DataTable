using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MJEFAGEGNDM : IMessage<MJEFAGEGNDM>, IMessage, IEquatable<MJEFAGEGNDM>, IDeepCloneable<MJEFAGEGNDM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MJEFAGEGNDM> MMNJJHHIGGP = new MessageParser<MJEFAGEGNDM>(() => new MJEFAGEGNDM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int JCJOABIDPPM = 2;

	private uint ILKIBLGFBHE;

	public const int LHBPAEGLLKL = 3;

	private static readonly FieldCodec<FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA> KHPEEABBNAL = FieldCodec.ForMessage(26u, FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA.IDHIIDONIOL);

	private readonly RepeatedField<FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA> LGCLAAGFCJI = new RepeatedField<FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA>();

	public const int HLBAODPAFKL = 4;

	private long BKCOGPJPJMM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MJEFAGEGNDM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(50);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DLEKOMJHMGP
	{
		get
		{
			return ILKIBLGFBHE;
		}
		set
		{
			ILKIBLGFBHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA> GNDLPDGPEAF => LGCLAAGFCJI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PMBNHFBBLDJ
	{
		get
		{
			return BKCOGPJPJMM;
		}
		set
		{
			BKCOGPJPJMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MJEFAGEGNDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (DLEKOMJHMGP != FAGMGGJEEDO.DLEKOMJHMGP)
		{
			return false;
		}
		if (!LGCLAAGFCJI.Equals(FAGMGGJEEDO.LGCLAAGFCJI))
		{
			return false;
		}
		if (PMBNHFBBLDJ != FAGMGGJEEDO.PMBNHFBBLDJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 10434u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (DLEKOMJHMGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLEKOMJHMGP);
		}
		num += LGCLAAGFCJI.CalculateSize(KHPEEABBNAL);
		if (PMBNHFBBLDJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PMBNHFBBLDJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MJEFAGEGNDM()
	{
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
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (DLEKOMJHMGP != 0)
		{
			num ^= DLEKOMJHMGP.GetHashCode();
		}
		num ^= LGCLAAGFCJI.GetHashCode();
		if (PMBNHFBBLDJ != 0L)
		{
			num ^= PMBNHFBBLDJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
			case 8u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DLEKOMJHMGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				LGCLAAGFCJI.AddEntriesFrom(ref NJLELAOLJLP, KHPEEABBNAL);
				break;
			case 32u:
				PMBNHFBBLDJ = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MJEFAGEGNDM(MJEFAGEGNDM FAGMGGJEEDO)
		: this()
	{
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		ILKIBLGFBHE = FAGMGGJEEDO.ILKIBLGFBHE;
		LGCLAAGFCJI = FAGMGGJEEDO.LGCLAAGFCJI.Clone();
		BKCOGPJPJMM = FAGMGGJEEDO.BKCOGPJPJMM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (DLEKOMJHMGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DLEKOMJHMGP);
		}
		LGCLAAGFCJI.WriteTo(ref PIDKCNDGKEF, KHPEEABBNAL);
		if (PMBNHFBBLDJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(PMBNHFBBLDJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJEFAGEGNDM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MJEFAGEGNDM Clone()
	{
		return new MJEFAGEGNDM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MJEFAGEGNDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			if (FAGMGGJEEDO.DLEKOMJHMGP != 0)
			{
				DLEKOMJHMGP = FAGMGGJEEDO.DLEKOMJHMGP;
			}
			LGCLAAGFCJI.Add(FAGMGGJEEDO.LGCLAAGFCJI);
			if (FAGMGGJEEDO.PMBNHFBBLDJ != 0L)
			{
				PMBNHFBBLDJ = FAGMGGJEEDO.PMBNHFBBLDJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
