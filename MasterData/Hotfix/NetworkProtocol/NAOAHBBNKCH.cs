using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NAOAHBBNKCH : IMessage<NAOAHBBNKCH>, IMessage, IEquatable<NAOAHBBNKCH>, IDeepCloneable<NAOAHBBNKCH>, IBufferMessage
{
	private static readonly MessageParser<NAOAHBBNKCH> MMNJJHHIGGP = new MessageParser<NAOAHBBNKCH>(() => new NAOAHBBNKCH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int AKKEFFMBFKG = 2;

	private uint PPGIDNMIKCH;

	public const int BANNHEPKBCG = 3;

	private uint NFOFCJNMANE;

	public const int EKJGPKJNHNK = 4;

	private long GIDFFFAAHIN;

	public const int GFFKMDNFIBN = 8;

	private static readonly FieldCodec<LNEJFFICLIN> AFAHOKMMKID = FieldCodec.ForMessage(66u, LNEJFFICLIN.IDHIIDONIOL);

	private readonly RepeatedField<LNEJFFICLIN> AILMACHBHLC = new RepeatedField<LNEJFFICLIN>();

	public const int GPJEPLFONCK = 9;

	private static readonly FieldCodec<FCLLMKKDFJD> EGHMBJMBMMF = FieldCodec.ForMessage(74u, FCLLMKKDFJD.IDHIIDONIOL);

	private readonly RepeatedField<FCLLMKKDFJD> JKOEMAPLCDB = new RepeatedField<FCLLMKKDFJD>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NAOAHBBNKCH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BLLGIOPEADJ
	{
		get
		{
			return PPGIDNMIKCH;
		}
		set
		{
			PPGIDNMIKCH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ONCPBMPOKDG
	{
		get
		{
			return NFOFCJNMANE;
		}
		set
		{
			NFOFCJNMANE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FMELAJJHIKJ
	{
		get
		{
			return GIDFFFAAHIN;
		}
		set
		{
			GIDFFFAAHIN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<LNEJFFICLIN> FDADICAIGDD => AILMACHBHLC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FCLLMKKDFJD> CLBLMBFDPFI => JKOEMAPLCDB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NAOAHBBNKCH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NAOAHBBNKCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BLLGIOPEADJ != 0)
			{
				BLLGIOPEADJ = FAGMGGJEEDO.BLLGIOPEADJ;
			}
			if (FAGMGGJEEDO.ONCPBMPOKDG != 0)
			{
				ONCPBMPOKDG = FAGMGGJEEDO.ONCPBMPOKDG;
			}
			if (FAGMGGJEEDO.FMELAJJHIKJ != 0L)
			{
				FMELAJJHIKJ = FAGMGGJEEDO.FMELAJJHIKJ;
			}
			AILMACHBHLC.Add(FAGMGGJEEDO.AILMACHBHLC);
			JKOEMAPLCDB.Add(FAGMGGJEEDO.JKOEMAPLCDB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NAOAHBBNKCH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (BLLGIOPEADJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BLLGIOPEADJ);
		}
		if (ONCPBMPOKDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ONCPBMPOKDG);
		}
		if (FMELAJJHIKJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(FMELAJJHIKJ);
		}
		AILMACHBHLC.WriteTo(ref PIDKCNDGKEF, AFAHOKMMKID);
		JKOEMAPLCDB.WriteTo(ref PIDKCNDGKEF, EGHMBJMBMMF);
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
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BLLGIOPEADJ != 0)
		{
			num ^= BLLGIOPEADJ.GetHashCode();
		}
		if (ONCPBMPOKDG != 0)
		{
			num ^= ONCPBMPOKDG.GetHashCode();
		}
		if (FMELAJJHIKJ != 0L)
		{
			num ^= FMELAJJHIKJ.GetHashCode();
		}
		num ^= AILMACHBHLC.GetHashCode();
		num ^= JKOEMAPLCDB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (BLLGIOPEADJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLLGIOPEADJ);
		}
		if (ONCPBMPOKDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ONCPBMPOKDG);
		}
		if (FMELAJJHIKJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FMELAJJHIKJ);
		}
		num += AILMACHBHLC.CalculateSize(AFAHOKMMKID);
		num += JKOEMAPLCDB.CalculateSize(EGHMBJMBMMF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NAOAHBBNKCH(NAOAHBBNKCH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPGIDNMIKCH = FAGMGGJEEDO.PPGIDNMIKCH;
		NFOFCJNMANE = FAGMGGJEEDO.NFOFCJNMANE;
		GIDFFFAAHIN = FAGMGGJEEDO.GIDFFFAAHIN;
		AILMACHBHLC = FAGMGGJEEDO.AILMACHBHLC.Clone();
		JKOEMAPLCDB = FAGMGGJEEDO.JKOEMAPLCDB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				BLLGIOPEADJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ONCPBMPOKDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FMELAJJHIKJ = NJLELAOLJLP.ReadInt64();
				break;
			case 66u:
				AILMACHBHLC.AddEntriesFrom(ref NJLELAOLJLP, AFAHOKMMKID);
				break;
			case 74u:
				JKOEMAPLCDB.AddEntriesFrom(ref NJLELAOLJLP, EGHMBJMBMMF);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NAOAHBBNKCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (BLLGIOPEADJ != FAGMGGJEEDO.BLLGIOPEADJ)
		{
			return false;
		}
		if (ONCPBMPOKDG != FAGMGGJEEDO.ONCPBMPOKDG)
		{
			return false;
		}
		if (FMELAJJHIKJ != FAGMGGJEEDO.FMELAJJHIKJ)
		{
			return false;
		}
		if (!AILMACHBHLC.Equals(FAGMGGJEEDO.AILMACHBHLC))
		{
			return false;
		}
		if (!JKOEMAPLCDB.Equals(FAGMGGJEEDO.JKOEMAPLCDB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NAOAHBBNKCH Clone()
	{
		return new NAOAHBBNKCH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
