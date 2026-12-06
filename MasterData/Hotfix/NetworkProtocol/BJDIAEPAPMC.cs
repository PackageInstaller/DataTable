using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BJDIAEPAPMC : IMessage<BJDIAEPAPMC>, IMessage, IEquatable<BJDIAEPAPMC>, IDeepCloneable<BJDIAEPAPMC>, IBufferMessage
{
	private static readonly MessageParser<BJDIAEPAPMC> MMNJJHHIGGP = new MessageParser<BJDIAEPAPMC>(() => new BJDIAEPAPMC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AKFOFPLFNGK = 1;

	private uint JLHBDOIDILC;

	public const int IBDANEAIKPI = 2;

	private uint JFCMEMECAFO;

	public const int MGOBGABJPAH = 3;

	private uint ECDFHGINCPC;

	public const int FPKJGMFJIID = 4;

	private uint PJKNLKLMBEO;

	public const int FCHDLLLODDC = 5;

	private uint KKHBFAHPPBL;

	public const int OJDCOKMPPKL = 6;

	private bool EPJFADKBJEJ;

	public const int ABAPGACIMID = 7;

	private long PHIHNMPDJDJ;

	public const int FMBKCCHNCDK = 8;

	private bool IHLMPEJOJKL;

	public const int KNPLGCJIAMO = 9;

	private int FNBDIEJNGMI;

	public const int IGAOCAMOAAK = 10;

	private static readonly FieldCodec<uint> MJKOOFEIIDA = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> DDHCGJHJMBD = new RepeatedField<uint>();

	public const int ICJGMCNJMIE = 11;

	private uint NJJOFGIKBHE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BJDIAEPAPMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KDLGOFFHGDH
	{
		get
		{
			return JLHBDOIDILC;
		}
		set
		{
			JLHBDOIDILC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JENMMJFKBCO
	{
		get
		{
			return JFCMEMECAFO;
		}
		set
		{
			JFCMEMECAFO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JIPCCPADALL
	{
		get
		{
			return PJKNLKLMBEO;
		}
		set
		{
			PJKNLKLMBEO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBIJLPDNDIA
	{
		get
		{
			return KKHBFAHPPBL;
		}
		set
		{
			KKHBFAHPPBL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool JPJDKCENFOM
	{
		get
		{
			return EPJFADKBJEJ;
		}
		set
		{
			EPJFADKBJEJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long JCNCAPNCKAC
	{
		get
		{
			return PHIHNMPDJDJ;
		}
		set
		{
			PHIHNMPDJDJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool PKCIPKKJBOH
	{
		get
		{
			return IHLMPEJOJKL;
		}
		set
		{
			IHLMPEJOJKL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DPOFEFNKBDA => DDHCGJHJMBD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NBIAPIJPCMO
	{
		get
		{
			return NJJOFGIKBHE;
		}
		set
		{
			NJJOFGIKBHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJDIAEPAPMC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJDIAEPAPMC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KDLGOFFHGDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KDLGOFFHGDH);
		}
		if (JENMMJFKBCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JENMMJFKBCO);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (JIPCCPADALL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIPCCPADALL);
		}
		if (OBIJLPDNDIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBIJLPDNDIA);
		}
		if (JPJDKCENFOM)
		{
			num += 2;
		}
		if (JCNCAPNCKAC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JCNCAPNCKAC);
		}
		if (PKCIPKKJBOH)
		{
			num += 2;
		}
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IDCDOBMGOKG);
		}
		num += DDHCGJHJMBD.CalculateSize(MJKOOFEIIDA);
		if (NBIAPIJPCMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NBIAPIJPCMO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BJDIAEPAPMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KDLGOFFHGDH != FAGMGGJEEDO.KDLGOFFHGDH)
		{
			return false;
		}
		if (JENMMJFKBCO != FAGMGGJEEDO.JENMMJFKBCO)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (JIPCCPADALL != FAGMGGJEEDO.JIPCCPADALL)
		{
			return false;
		}
		if (OBIJLPDNDIA != FAGMGGJEEDO.OBIJLPDNDIA)
		{
			return false;
		}
		if (JPJDKCENFOM != FAGMGGJEEDO.JPJDKCENFOM)
		{
			return false;
		}
		if (JCNCAPNCKAC != FAGMGGJEEDO.JCNCAPNCKAC)
		{
			return false;
		}
		if (PKCIPKKJBOH != FAGMGGJEEDO.PKCIPKKJBOH)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (!DDHCGJHJMBD.Equals(FAGMGGJEEDO.DDHCGJHJMBD))
		{
			return false;
		}
		if (NBIAPIJPCMO != FAGMGGJEEDO.NBIAPIJPCMO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJDIAEPAPMC Clone()
	{
		return new BJDIAEPAPMC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BJDIAEPAPMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KDLGOFFHGDH != 0)
			{
				KDLGOFFHGDH = FAGMGGJEEDO.KDLGOFFHGDH;
			}
			if (FAGMGGJEEDO.JENMMJFKBCO != 0)
			{
				JENMMJFKBCO = FAGMGGJEEDO.JENMMJFKBCO;
			}
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			if (FAGMGGJEEDO.JIPCCPADALL != 0)
			{
				JIPCCPADALL = FAGMGGJEEDO.JIPCCPADALL;
			}
			if (FAGMGGJEEDO.OBIJLPDNDIA != 0)
			{
				OBIJLPDNDIA = FAGMGGJEEDO.OBIJLPDNDIA;
			}
			if (FAGMGGJEEDO.JPJDKCENFOM)
			{
				JPJDKCENFOM = FAGMGGJEEDO.JPJDKCENFOM;
			}
			if (FAGMGGJEEDO.JCNCAPNCKAC != 0L)
			{
				JCNCAPNCKAC = FAGMGGJEEDO.JCNCAPNCKAC;
			}
			if (FAGMGGJEEDO.PKCIPKKJBOH)
			{
				PKCIPKKJBOH = FAGMGGJEEDO.PKCIPKKJBOH;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			DDHCGJHJMBD.Add(FAGMGGJEEDO.DDHCGJHJMBD);
			if (FAGMGGJEEDO.NBIAPIJPCMO != 0)
			{
				NBIAPIJPCMO = FAGMGGJEEDO.NBIAPIJPCMO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KDLGOFFHGDH != 0)
		{
			num ^= KDLGOFFHGDH.GetHashCode();
		}
		if (JENMMJFKBCO != 0)
		{
			num ^= JENMMJFKBCO.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (JIPCCPADALL != 0)
		{
			num ^= JIPCCPADALL.GetHashCode();
		}
		if (OBIJLPDNDIA != 0)
		{
			num ^= OBIJLPDNDIA.GetHashCode();
		}
		if (JPJDKCENFOM)
		{
			num ^= JPJDKCENFOM.GetHashCode();
		}
		if (JCNCAPNCKAC != 0L)
		{
			num ^= JCNCAPNCKAC.GetHashCode();
		}
		if (PKCIPKKJBOH)
		{
			num ^= PKCIPKKJBOH.GetHashCode();
		}
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		num ^= DDHCGJHJMBD.GetHashCode();
		if (NBIAPIJPCMO != 0)
		{
			num ^= NBIAPIJPCMO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				KDLGOFFHGDH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JENMMJFKBCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JIPCCPADALL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OBIJLPDNDIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JPJDKCENFOM = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				JCNCAPNCKAC = NJLELAOLJLP.ReadInt64();
				break;
			case 64u:
				PKCIPKKJBOH = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadInt32();
				break;
			case 80u:
			case 82u:
				DDHCGJHJMBD.AddEntriesFrom(ref NJLELAOLJLP, MJKOOFEIIDA);
				break;
			case 88u:
				NBIAPIJPCMO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJDIAEPAPMC(BJDIAEPAPMC FAGMGGJEEDO)
		: this()
	{
		JLHBDOIDILC = FAGMGGJEEDO.JLHBDOIDILC;
		JFCMEMECAFO = FAGMGGJEEDO.JFCMEMECAFO;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		PJKNLKLMBEO = FAGMGGJEEDO.PJKNLKLMBEO;
		KKHBFAHPPBL = FAGMGGJEEDO.KKHBFAHPPBL;
		EPJFADKBJEJ = FAGMGGJEEDO.EPJFADKBJEJ;
		PHIHNMPDJDJ = FAGMGGJEEDO.PHIHNMPDJDJ;
		IHLMPEJOJKL = FAGMGGJEEDO.IHLMPEJOJKL;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		DDHCGJHJMBD = FAGMGGJEEDO.DDHCGJHJMBD.Clone();
		NJJOFGIKBHE = FAGMGGJEEDO.NJJOFGIKBHE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KDLGOFFHGDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KDLGOFFHGDH);
		}
		if (JENMMJFKBCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JENMMJFKBCO);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (JIPCCPADALL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JIPCCPADALL);
		}
		if (OBIJLPDNDIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OBIJLPDNDIA);
		}
		if (JPJDKCENFOM)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(JPJDKCENFOM);
		}
		if (JCNCAPNCKAC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt64(JCNCAPNCKAC);
		}
		if (PKCIPKKJBOH)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(PKCIPKKJBOH);
		}
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(IDCDOBMGOKG);
		}
		DDHCGJHJMBD.WriteTo(ref PIDKCNDGKEF, MJKOOFEIIDA);
		if (NBIAPIJPCMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(NBIAPIJPCMO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
