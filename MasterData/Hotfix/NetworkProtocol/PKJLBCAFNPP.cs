using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PKJLBCAFNPP : IMessage<PKJLBCAFNPP>, IMessage, IEquatable<PKJLBCAFNPP>, IDeepCloneable<PKJLBCAFNPP>, IBufferMessage
{
	private static readonly MessageParser<PKJLBCAFNPP> MMNJJHHIGGP = new MessageParser<PKJLBCAFNPP>(() => new PKJLBCAFNPP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ECLKOGFOPII = 1;

	private uint HFKKKJOOMBP;

	public const int EDMOKIKPGGK = 2;

	private uint KPJGKHJOJKB;

	public const int LPDMKABEHLJ = 3;

	private uint PPEKMLDDNND;

	public const int IBNGPAEIDAC = 4;

	private bool ANHFKNEHEPO;

	public const int KEHCMPGADPE = 5;

	private uint OLEFDDHDKAI;

	public const int DNOFFIMNANN = 6;

	private static readonly MapField<uint, uint>.Codec LLAOABKDENA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> LDDAJOANOFE = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PKJLBCAFNPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(172);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BAOEPAKCDLP
	{
		get
		{
			return HFKKKJOOMBP;
		}
		set
		{
			HFKKKJOOMBP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JCGILBILHAN
	{
		get
		{
			return KPJGKHJOJKB;
		}
		set
		{
			KPJGKHJOJKB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OADKOHBGDPE
	{
		get
		{
			return ANHFKNEHEPO;
		}
		set
		{
			ANHFKNEHEPO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MNHJFBHPPPD
	{
		get
		{
			return OLEFDDHDKAI;
		}
		set
		{
			OLEFDDHDKAI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> ANDJIDGGKCO => LDDAJOANOFE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BAOEPAKCDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (JCGILBILHAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCGILBILHAN);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (OADKOHBGDPE)
		{
			num += 2;
		}
		if (MNHJFBHPPPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MNHJFBHPPPD);
		}
		num += LDDAJOANOFE.CalculateSize(LLAOABKDENA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PKJLBCAFNPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		if (JCGILBILHAN != FAGMGGJEEDO.JCGILBILHAN)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (OADKOHBGDPE != FAGMGGJEEDO.OADKOHBGDPE)
		{
			return false;
		}
		if (MNHJFBHPPPD != FAGMGGJEEDO.MNHJFBHPPPD)
		{
			return false;
		}
		if (!ANDJIDGGKCO.Equals(FAGMGGJEEDO.ANDJIDGGKCO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PKJLBCAFNPP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PKJLBCAFNPP Clone()
	{
		return new PKJLBCAFNPP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PKJLBCAFNPP(PKJLBCAFNPP FAGMGGJEEDO)
		: this()
	{
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		KPJGKHJOJKB = FAGMGGJEEDO.KPJGKHJOJKB;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		ANHFKNEHEPO = FAGMGGJEEDO.ANHFKNEHEPO;
		OLEFDDHDKAI = FAGMGGJEEDO.OLEFDDHDKAI;
		LDDAJOANOFE = FAGMGGJEEDO.LDDAJOANOFE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PKJLBCAFNPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
			{
				BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
			}
			if (FAGMGGJEEDO.JCGILBILHAN != 0)
			{
				JCGILBILHAN = FAGMGGJEEDO.JCGILBILHAN;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.OADKOHBGDPE)
			{
				OADKOHBGDPE = FAGMGGJEEDO.OADKOHBGDPE;
			}
			if (FAGMGGJEEDO.MNHJFBHPPPD != 0)
			{
				MNHJFBHPPPD = FAGMGGJEEDO.MNHJFBHPPPD;
			}
			LDDAJOANOFE.Add(FAGMGGJEEDO.LDDAJOANOFE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 8u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JCGILBILHAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OADKOHBGDPE = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				MNHJFBHPPPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				LDDAJOANOFE.AddEntriesFrom(ref NJLELAOLJLP, LLAOABKDENA);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (JCGILBILHAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JCGILBILHAN);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (OADKOHBGDPE)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(OADKOHBGDPE);
		}
		if (MNHJFBHPPPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MNHJFBHPPPD);
		}
		LDDAJOANOFE.WriteTo(ref PIDKCNDGKEF, LLAOABKDENA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKJLBCAFNPP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (JCGILBILHAN != 0)
		{
			num ^= JCGILBILHAN.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (OADKOHBGDPE)
		{
			num ^= OADKOHBGDPE.GetHashCode();
		}
		if (MNHJFBHPPPD != 0)
		{
			num ^= MNHJFBHPPPD.GetHashCode();
		}
		num ^= ANDJIDGGKCO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
