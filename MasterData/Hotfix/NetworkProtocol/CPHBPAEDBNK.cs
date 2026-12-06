using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CPHBPAEDBNK : IMessage<CPHBPAEDBNK>, IMessage, IEquatable<CPHBPAEDBNK>, IDeepCloneable<CPHBPAEDBNK>, IBufferMessage
{
	private static readonly MessageParser<CPHBPAEDBNK> MMNJJHHIGGP = new MessageParser<CPHBPAEDBNK>(() => new CPHBPAEDBNK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CJKNAADOOHC = 1;

	private uint MEOKILPIJBK;

	public const int HLBAODPAFKL = 2;

	private long BKCOGPJPJMM;

	public const int OINIJKCCAOC = 3;

	private static readonly FieldCodec<MEEAPLAMAPD> LMAHHLNGOLG = FieldCodec.ForMessage(26u, MEEAPLAMAPD.IDHIIDONIOL);

	private readonly RepeatedField<MEEAPLAMAPD> HGGBCBMHKGE = new RepeatedField<MEEAPLAMAPD>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CPHBPAEDBNK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCombatReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ACIBPBNJPFD
	{
		get
		{
			return MEOKILPIJBK;
		}
		set
		{
			MEOKILPIJBK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MEEAPLAMAPD> BHHGAOODPKH => HGGBCBMHKGE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CPHBPAEDBNK(CPHBPAEDBNK FAGMGGJEEDO)
		: this()
	{
		MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
		BKCOGPJPJMM = FAGMGGJEEDO.BKCOGPJPJMM;
		HGGBCBMHKGE = FAGMGGJEEDO.HGGBCBMHKGE.Clone();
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
				ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PMBNHFBBLDJ = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
				HGGBCBMHKGE.AddEntriesFrom(ref NJLELAOLJLP, LMAHHLNGOLG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CPHBPAEDBNK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CPHBPAEDBNK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
		{
			return false;
		}
		if (PMBNHFBBLDJ != FAGMGGJEEDO.PMBNHFBBLDJ)
		{
			return false;
		}
		if (!HGGBCBMHKGE.Equals(FAGMGGJEEDO.HGGBCBMHKGE))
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
		if (ACIBPBNJPFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
		}
		if (PMBNHFBBLDJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PMBNHFBBLDJ);
		}
		num += HGGBCBMHKGE.CalculateSize(LMAHHLNGOLG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public CPHBPAEDBNK Clone()
	{
		return new CPHBPAEDBNK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CPHBPAEDBNK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
			{
				ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
			}
			if (FAGMGGJEEDO.PMBNHFBBLDJ != 0L)
			{
				PMBNHFBBLDJ = FAGMGGJEEDO.PMBNHFBBLDJ;
			}
			HGGBCBMHKGE.Add(FAGMGGJEEDO.HGGBCBMHKGE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CPHBPAEDBNK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ACIBPBNJPFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
		}
		if (PMBNHFBBLDJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(PMBNHFBBLDJ);
		}
		HGGBCBMHKGE.WriteTo(ref PIDKCNDGKEF, LMAHHLNGOLG);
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
		if (ACIBPBNJPFD != 0)
		{
			num ^= ACIBPBNJPFD.GetHashCode();
		}
		if (PMBNHFBBLDJ != 0L)
		{
			num ^= PMBNHFBBLDJ.GetHashCode();
		}
		num ^= HGGBCBMHKGE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
