using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EMJFPMAGENN : IMessage<EMJFPMAGENN>, IMessage, IEquatable<EMJFPMAGENN>, IDeepCloneable<EMJFPMAGENN>, IBufferMessage
{
	private static readonly MessageParser<EMJFPMAGENN> MMNJJHHIGGP = new MessageParser<EMJFPMAGENN>(() => new EMJFPMAGENN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int LGGHMEGCALN = 2;

	private uint MJLALMLBKDN;

	public const int DLGLBLBPFNP = 3;

	private uint HLOHLCDGMDN;

	public const int IIEEOEHMNHL = 4;

	private uint DGBMPPDGKIH;

	public const int PHEPMIPAJHA = 5;

	private string MKEKKLJAJKB = "";

	public const int CDAHHIHADID = 6;

	private uint KLAPBJBGOBM;

	public const int JFMBBKLNPKM = 7;

	private uint LDMPMAHEHBK;

	public const int KHOMLJOPOKG = 8;

	private string HNENLODHFGA = "";

	public const int MMPBLGKDLHA = 9;

	private uint HHFAFGNAAEA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EMJFPMAGENN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(190);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ACAMGOPNKFN
	{
		get
		{
			return DGBMPPDGKIH;
		}
		set
		{
			DGBMPPDGKIH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string EKOLLGLNBCO
	{
		get
		{
			return MKEKKLJAJKB;
		}
		set
		{
			MKEKKLJAJKB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CBPFKKPPOLD
	{
		get
		{
			return KLAPBJBGOBM;
		}
		set
		{
			KLAPBJBGOBM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GNIOBKHENIO
	{
		get
		{
			return LDMPMAHEHBK;
		}
		set
		{
			LDMPMAHEHBK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string CIPHCIOPKLJ
	{
		get
		{
			return HNENLODHFGA;
		}
		set
		{
			HNENLODHFGA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LCGHCJAJINF
	{
		get
		{
			return HHFAFGNAAEA;
		}
		set
		{
			HHFAFGNAAEA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EMJFPMAGENN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			if (FAGMGGJEEDO.ACAMGOPNKFN != 0)
			{
				ACAMGOPNKFN = FAGMGGJEEDO.ACAMGOPNKFN;
			}
			if (FAGMGGJEEDO.EKOLLGLNBCO.Length != 0)
			{
				EKOLLGLNBCO = FAGMGGJEEDO.EKOLLGLNBCO;
			}
			if (FAGMGGJEEDO.CBPFKKPPOLD != 0)
			{
				CBPFKKPPOLD = FAGMGGJEEDO.CBPFKKPPOLD;
			}
			if (FAGMGGJEEDO.GNIOBKHENIO != 0)
			{
				GNIOBKHENIO = FAGMGGJEEDO.GNIOBKHENIO;
			}
			if (FAGMGGJEEDO.CIPHCIOPKLJ.Length != 0)
			{
				CIPHCIOPKLJ = FAGMGGJEEDO.CIPHCIOPKLJ;
			}
			if (FAGMGGJEEDO.LCGHCJAJINF != 0)
			{
				LCGHCJAJINF = FAGMGGJEEDO.LCGHCJAJINF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMJFPMAGENN Clone()
	{
		return new EMJFPMAGENN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		if (ACAMGOPNKFN != 0)
		{
			num ^= ACAMGOPNKFN.GetHashCode();
		}
		if (EKOLLGLNBCO.Length != 0)
		{
			num ^= EKOLLGLNBCO.GetHashCode();
		}
		if (CBPFKKPPOLD != 0)
		{
			num ^= CBPFKKPPOLD.GetHashCode();
		}
		if (GNIOBKHENIO != 0)
		{
			num ^= GNIOBKHENIO.GetHashCode();
		}
		if (CIPHCIOPKLJ.Length != 0)
		{
			num ^= CIPHCIOPKLJ.GetHashCode();
		}
		if (LCGHCJAJINF != 0)
		{
			num ^= LCGHCJAJINF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMJFPMAGENN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MMDABBJGEAC);
		}
		if (ACAMGOPNKFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ACAMGOPNKFN);
		}
		if (EKOLLGLNBCO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(EKOLLGLNBCO);
		}
		if (CBPFKKPPOLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CBPFKKPPOLD);
		}
		if (GNIOBKHENIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GNIOBKHENIO);
		}
		if (CIPHCIOPKLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(CIPHCIOPKLJ);
		}
		if (LCGHCJAJINF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LCGHCJAJINF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MMDABBJGEAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ACAMGOPNKFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				EKOLLGLNBCO = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				CBPFKKPPOLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GNIOBKHENIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				CIPHCIOPKLJ = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				LCGHCJAJINF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMDABBJGEAC);
		}
		if (ACAMGOPNKFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACAMGOPNKFN);
		}
		if (EKOLLGLNBCO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EKOLLGLNBCO);
		}
		if (CBPFKKPPOLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBPFKKPPOLD);
		}
		if (GNIOBKHENIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNIOBKHENIO);
		}
		if (CIPHCIOPKLJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CIPHCIOPKLJ);
		}
		if (LCGHCJAJINF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCGHCJAJINF);
		}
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EMJFPMAGENN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (ACAMGOPNKFN != FAGMGGJEEDO.ACAMGOPNKFN)
		{
			return false;
		}
		if (EKOLLGLNBCO != FAGMGGJEEDO.EKOLLGLNBCO)
		{
			return false;
		}
		if (CBPFKKPPOLD != FAGMGGJEEDO.CBPFKKPPOLD)
		{
			return false;
		}
		if (GNIOBKHENIO != FAGMGGJEEDO.GNIOBKHENIO)
		{
			return false;
		}
		if (CIPHCIOPKLJ != FAGMGGJEEDO.CIPHCIOPKLJ)
		{
			return false;
		}
		if (LCGHCJAJINF != FAGMGGJEEDO.LCGHCJAJINF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMJFPMAGENN(EMJFPMAGENN FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		DGBMPPDGKIH = FAGMGGJEEDO.DGBMPPDGKIH;
		MKEKKLJAJKB = FAGMGGJEEDO.MKEKKLJAJKB;
		KLAPBJBGOBM = FAGMGGJEEDO.KLAPBJBGOBM;
		LDMPMAHEHBK = FAGMGGJEEDO.LDMPMAHEHBK;
		HNENLODHFGA = FAGMGGJEEDO.HNENLODHFGA;
		HHFAFGNAAEA = FAGMGGJEEDO.HHFAFGNAAEA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMJFPMAGENN()
	{
	}
}
