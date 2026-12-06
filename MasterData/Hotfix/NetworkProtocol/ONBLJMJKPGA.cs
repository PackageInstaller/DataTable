using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ONBLJMJKPGA : IMessage<ONBLJMJKPGA>, IMessage, IEquatable<ONBLJMJKPGA>, IDeepCloneable<ONBLJMJKPGA>, IBufferMessage
{
	private static readonly MessageParser<ONBLJMJKPGA> MMNJJHHIGGP = new MessageParser<ONBLJMJKPGA>(() => new ONBLJMJKPGA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int NOMLOFEHAPB = 2;

	private ulong FHNHJIAGHHC;

	public const int KHNKGAIBBEF = 3;

	private static readonly FieldCodec<ulong> EKCMHFFEMKL = FieldCodec.ForUInt64(26u);

	private readonly RepeatedField<ulong> FPAFEEAPIID = new RepeatedField<ulong>();

	public const int AFHLNIIMNFG = 4;

	private static readonly FieldCodec<uint> FDLDPBDCBFE = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> KDFJDIMCIEF = new RepeatedField<uint>();

	public const int LPLDGGHEHMC = 5;

	private static readonly FieldCodec<uint> OMMMMBOKNMF = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> EAMJFCBJNPJ = new RepeatedField<uint>();

	public const int NDDOFEOIJLE = 6;

	private static readonly FieldCodec<ulong> DIMDHMCGKNO = FieldCodec.ForUInt64(50u);

	private readonly RepeatedField<ulong> CMLFJAELPNA = new RepeatedField<ulong>();

	public const int ENCHJHJPBEM = 7;

	private FFEFCPKIPME OCDEKFDBKJN;

	public const int AHKFCPIALFF = 8;

	private IICHMKNFKGC CDCGHPMLMNA;

	public const int DNHHAOJJCKJ = 9;

	private static readonly FieldCodec<ulong> HDCPIIINPHE = FieldCodec.ForUInt64(74u);

	private readonly RepeatedField<ulong> APHJDIEHNFI = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ONBLJMJKPGA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BarrackReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public ulong HOHEFNPLCLH
	{
		get
		{
			return FHNHJIAGHHC;
		}
		set
		{
			FHNHJIAGHHC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> PPBLDKLONID => FPAFEEAPIID;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> IPBAKPFEIOL => KDFJDIMCIEF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> FMJKKLNJBLA => EAMJFCBJNPJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> MICIAEFKDCO => CMLFJAELPNA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FFEFCPKIPME EOGBFAENNOG
	{
		get
		{
			return OCDEKFDBKJN;
		}
		set
		{
			OCDEKFDBKJN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IICHMKNFKGC GCIOIBPMONH
	{
		get
		{
			return CDCGHPMLMNA;
		}
		set
		{
			CDCGHPMLMNA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> LMKMLHHMKJL => APHJDIEHNFI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (HOHEFNPLCLH != 0L)
		{
			num ^= HOHEFNPLCLH.GetHashCode();
		}
		num ^= FPAFEEAPIID.GetHashCode();
		num ^= KDFJDIMCIEF.GetHashCode();
		num ^= EAMJFCBJNPJ.GetHashCode();
		num ^= CMLFJAELPNA.GetHashCode();
		if (OCDEKFDBKJN != null)
		{
			num ^= EOGBFAENNOG.GetHashCode();
		}
		if (CDCGHPMLMNA != null)
		{
			num ^= GCIOIBPMONH.GetHashCode();
		}
		num ^= APHJDIEHNFI.GetHashCode();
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
		return Equals(FAGMGGJEEDO as ONBLJMJKPGA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ONBLJMJKPGA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (HOHEFNPLCLH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(HOHEFNPLCLH);
		}
		FPAFEEAPIID.WriteTo(ref PIDKCNDGKEF, EKCMHFFEMKL);
		KDFJDIMCIEF.WriteTo(ref PIDKCNDGKEF, FDLDPBDCBFE);
		EAMJFCBJNPJ.WriteTo(ref PIDKCNDGKEF, OMMMMBOKNMF);
		CMLFJAELPNA.WriteTo(ref PIDKCNDGKEF, DIMDHMCGKNO);
		if (OCDEKFDBKJN != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(EOGBFAENNOG);
		}
		if (CDCGHPMLMNA != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(GCIOIBPMONH);
		}
		APHJDIEHNFI.WriteTo(ref PIDKCNDGKEF, HDCPIIINPHE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ONBLJMJKPGA Clone()
	{
		return new ONBLJMJKPGA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ONBLJMJKPGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (HOHEFNPLCLH != FAGMGGJEEDO.HOHEFNPLCLH)
		{
			return false;
		}
		if (!FPAFEEAPIID.Equals(FAGMGGJEEDO.FPAFEEAPIID))
		{
			return false;
		}
		if (!KDFJDIMCIEF.Equals(FAGMGGJEEDO.KDFJDIMCIEF))
		{
			return false;
		}
		if (!EAMJFCBJNPJ.Equals(FAGMGGJEEDO.EAMJFCBJNPJ))
		{
			return false;
		}
		if (!CMLFJAELPNA.Equals(FAGMGGJEEDO.CMLFJAELPNA))
		{
			return false;
		}
		if (!object.Equals(EOGBFAENNOG, FAGMGGJEEDO.EOGBFAENNOG))
		{
			return false;
		}
		if (!object.Equals(GCIOIBPMONH, FAGMGGJEEDO.GCIOIBPMONH))
		{
			return false;
		}
		if (!APHJDIEHNFI.Equals(FAGMGGJEEDO.APHJDIEHNFI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HOHEFNPLCLH = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
			case 26u:
				FPAFEEAPIID.AddEntriesFrom(ref NJLELAOLJLP, EKCMHFFEMKL);
				break;
			case 32u:
			case 34u:
				KDFJDIMCIEF.AddEntriesFrom(ref NJLELAOLJLP, FDLDPBDCBFE);
				break;
			case 40u:
			case 42u:
				EAMJFCBJNPJ.AddEntriesFrom(ref NJLELAOLJLP, OMMMMBOKNMF);
				break;
			case 48u:
			case 50u:
				CMLFJAELPNA.AddEntriesFrom(ref NJLELAOLJLP, DIMDHMCGKNO);
				break;
			case 58u:
				if (OCDEKFDBKJN == null)
				{
					EOGBFAENNOG = new FFEFCPKIPME();
				}
				NJLELAOLJLP.ReadMessage(EOGBFAENNOG);
				break;
			case 66u:
				if (CDCGHPMLMNA == null)
				{
					GCIOIBPMONH = new IICHMKNFKGC();
				}
				NJLELAOLJLP.ReadMessage(GCIOIBPMONH);
				break;
			case 72u:
			case 74u:
				APHJDIEHNFI.AddEntriesFrom(ref NJLELAOLJLP, HDCPIIINPHE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ONBLJMJKPGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.HOHEFNPLCLH != 0L)
		{
			HOHEFNPLCLH = FAGMGGJEEDO.HOHEFNPLCLH;
		}
		FPAFEEAPIID.Add(FAGMGGJEEDO.FPAFEEAPIID);
		KDFJDIMCIEF.Add(FAGMGGJEEDO.KDFJDIMCIEF);
		EAMJFCBJNPJ.Add(FAGMGGJEEDO.EAMJFCBJNPJ);
		CMLFJAELPNA.Add(FAGMGGJEEDO.CMLFJAELPNA);
		if (FAGMGGJEEDO.OCDEKFDBKJN != null)
		{
			if (OCDEKFDBKJN == null)
			{
				EOGBFAENNOG = new FFEFCPKIPME();
			}
			EOGBFAENNOG.MergeFrom(FAGMGGJEEDO.EOGBFAENNOG);
		}
		if (FAGMGGJEEDO.CDCGHPMLMNA != null)
		{
			if (CDCGHPMLMNA == null)
			{
				GCIOIBPMONH = new IICHMKNFKGC();
			}
			GCIOIBPMONH.MergeFrom(FAGMGGJEEDO.GCIOIBPMONH);
		}
		APHJDIEHNFI.Add(FAGMGGJEEDO.APHJDIEHNFI);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ONBLJMJKPGA(ONBLJMJKPGA FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
		FPAFEEAPIID = FAGMGGJEEDO.FPAFEEAPIID.Clone();
		KDFJDIMCIEF = FAGMGGJEEDO.KDFJDIMCIEF.Clone();
		EAMJFCBJNPJ = FAGMGGJEEDO.EAMJFCBJNPJ.Clone();
		CMLFJAELPNA = FAGMGGJEEDO.CMLFJAELPNA.Clone();
		OCDEKFDBKJN = ((FAGMGGJEEDO.OCDEKFDBKJN != null) ? FAGMGGJEEDO.OCDEKFDBKJN.Clone() : null);
		CDCGHPMLMNA = ((FAGMGGJEEDO.CDCGHPMLMNA != null) ? FAGMGGJEEDO.CDCGHPMLMNA.Clone() : null);
		APHJDIEHNFI = FAGMGGJEEDO.APHJDIEHNFI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (HOHEFNPLCLH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(HOHEFNPLCLH);
		}
		num += FPAFEEAPIID.CalculateSize(EKCMHFFEMKL);
		num += KDFJDIMCIEF.CalculateSize(FDLDPBDCBFE);
		num += EAMJFCBJNPJ.CalculateSize(OMMMMBOKNMF);
		num += CMLFJAELPNA.CalculateSize(DIMDHMCGKNO);
		if (OCDEKFDBKJN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EOGBFAENNOG);
		}
		if (CDCGHPMLMNA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GCIOIBPMONH);
		}
		num += APHJDIEHNFI.CalculateSize(HDCPIIINPHE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
