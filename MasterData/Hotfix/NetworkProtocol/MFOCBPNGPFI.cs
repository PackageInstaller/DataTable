using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MFOCBPNGPFI : IMessage<MFOCBPNGPFI>, IMessage, IEquatable<MFOCBPNGPFI>, IDeepCloneable<MFOCBPNGPFI>, IBufferMessage
{
	private static readonly MessageParser<MFOCBPNGPFI> MMNJJHHIGGP = new MessageParser<MFOCBPNGPFI>(() => new MFOCBPNGPFI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HHHBFDMGLKC = 1;

	private static readonly FieldCodec<LJNCEJKJECM> JLOIDPPNONH = FieldCodec.ForMessage(10u, LJNCEJKJECM.IDHIIDONIOL);

	private readonly RepeatedField<LJNCEJKJECM> FAMPOOOOBCJ = new RepeatedField<LJNCEJKJECM>();

	public const int PLJKBCGBMME = 2;

	private bool FBAADHFONOL;

	public const int MIEOHHEGMIH = 3;

	private ulong NAJBBPEDLOM;

	public const int OAGMJJIGLHF = 4;

	private uint EMPOALIKOMG;

	public const int LOIGHAHBPJG = 5;

	private uint NPKEBGHPIPD;

	public const int FILIPIAAIKE = 6;

	private bool JKIGDGDNFLK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MFOCBPNGPFI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LJNCEJKJECM> IPNBFOLHHMJ => FAMPOOOOBCJ;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JFJGMMKALLB
	{
		get
		{
			return FBAADHFONOL;
		}
		set
		{
			FBAADHFONOL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BDOGLAMLBCD
	{
		get
		{
			return NPKEBGHPIPD;
		}
		set
		{
			NPKEBGHPIPD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool PNCJJFELCCE
	{
		get
		{
			return JKIGDGDNFLK;
		}
		set
		{
			JKIGDGDNFLK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FAMPOOOOBCJ.WriteTo(ref PIDKCNDGKEF, JLOIDPPNONH);
		if (JFJGMMKALLB)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(JFJGMMKALLB);
		}
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (BDOGLAMLBCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BDOGLAMLBCD);
		}
		if (PNCJJFELCCE)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(PNCJJFELCCE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFOCBPNGPFI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MFOCBPNGPFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FAMPOOOOBCJ.Equals(FAGMGGJEEDO.FAMPOOOOBCJ))
		{
			return false;
		}
		if (JFJGMMKALLB != FAGMGGJEEDO.JFJGMMKALLB)
		{
			return false;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (BDOGLAMLBCD != FAGMGGJEEDO.BDOGLAMLBCD)
		{
			return false;
		}
		if (PNCJJFELCCE != FAGMGGJEEDO.PNCJJFELCCE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FAMPOOOOBCJ.GetHashCode();
		if (JFJGMMKALLB)
		{
			num ^= JFJGMMKALLB.GetHashCode();
		}
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (BDOGLAMLBCD != 0)
		{
			num ^= BDOGLAMLBCD.GetHashCode();
		}
		if (PNCJJFELCCE)
		{
			num ^= PNCJJFELCCE.GetHashCode();
		}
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
		num += FAMPOOOOBCJ.CalculateSize(JLOIDPPNONH);
		if (JFJGMMKALLB)
		{
			num += 2;
		}
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (BDOGLAMLBCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDOGLAMLBCD);
		}
		if (PNCJJFELCCE)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MFOCBPNGPFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FAMPOOOOBCJ.Add(FAGMGGJEEDO.FAMPOOOOBCJ);
			if (FAGMGGJEEDO.JFJGMMKALLB)
			{
				JFJGMMKALLB = FAGMGGJEEDO.JFJGMMKALLB;
			}
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			if (FAGMGGJEEDO.BDOGLAMLBCD != 0)
			{
				BDOGLAMLBCD = FAGMGGJEEDO.BDOGLAMLBCD;
			}
			if (FAGMGGJEEDO.PNCJJFELCCE)
			{
				PNCJJFELCCE = FAGMGGJEEDO.PNCJJFELCCE;
			}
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 10u:
				FAMPOOOOBCJ.AddEntriesFrom(ref NJLELAOLJLP, JLOIDPPNONH);
				break;
			case 16u:
				JFJGMMKALLB = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 32u:
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BDOGLAMLBCD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PNCJJFELCCE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFOCBPNGPFI(MFOCBPNGPFI FAGMGGJEEDO)
		: this()
	{
		FAMPOOOOBCJ = FAGMGGJEEDO.FAMPOOOOBCJ.Clone();
		FBAADHFONOL = FAGMGGJEEDO.FBAADHFONOL;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		NPKEBGHPIPD = FAGMGGJEEDO.NPKEBGHPIPD;
		JKIGDGDNFLK = FAGMGGJEEDO.JKIGDGDNFLK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFOCBPNGPFI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFOCBPNGPFI Clone()
	{
		return new MFOCBPNGPFI(this);
	}
}
