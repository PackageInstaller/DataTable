using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ICHBHMKEHGC : IMessage<ICHBHMKEHGC>, IMessage, IEquatable<ICHBHMKEHGC>, IDeepCloneable<ICHBHMKEHGC>, IBufferMessage
{
	private static readonly MessageParser<ICHBHMKEHGC> MMNJJHHIGGP = new MessageParser<ICHBHMKEHGC>(() => new ICHBHMKEHGC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int ECLKOGFOPII = 2;

	private uint HFKKKJOOMBP;

	public const int DMKGJDFDNOI = 3;

	private uint EFJNGHFICPA;

	public const int KNPLGCJIAMO = 4;

	private long FNBDIEJNGMI;

	public const int LCEHGIOAGHE = 5;

	private uint CCPNOJPGNDI;

	public const int KJNALBGKCCI = 6;

	private uint NCFGMMONGKO;

	public const int HNPLJOENJAA = 7;

	private uint MJOPHPKNKNA;

	public const int MEKMJBFIBAE = 8;

	private uint ICMKLHLOBFI;

	public const int POMDEBMIKJI = 9;

	private uint NKLKEKAAOHG;

	public const int EFMIIMBDKLM = 10;

	private uint FACFNNJHDAG;

	public const int NCJLKLBFOPC = 11;

	private static readonly FieldCodec<uint> HJMDLMPPDML = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> KAAPIHBOBHM = new RepeatedField<uint>();

	public const int PHHCHHIFHAB = 12;

	private uint BEGCMAMKMAL;

	public const int DCNPDKEDLIF = 13;

	private static readonly FieldCodec<uint> CLIJHNMBBIJ = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> IBOFMBCBDJO = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ICHBHMKEHGC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(155);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IONKBGEEMKD
	{
		get
		{
			return EFJNGHFICPA;
		}
		set
		{
			EFJNGHFICPA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long IDCDOBMGOKG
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PLBLCMNCHPF
	{
		get
		{
			return CCPNOJPGNDI;
		}
		set
		{
			CCPNOJPGNDI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FPOGFMCNBEH
	{
		get
		{
			return NCFGMMONGKO;
		}
		set
		{
			NCFGMMONGKO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JABEJLBIDIM
	{
		get
		{
			return MJOPHPKNKNA;
		}
		set
		{
			MJOPHPKNKNA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KOIPPMIOJCC
	{
		get
		{
			return ICMKLHLOBFI;
		}
		set
		{
			ICMKLHLOBFI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CGKEMBLGKIA
	{
		get
		{
			return NKLKEKAAOHG;
		}
		set
		{
			NKLKEKAAOHG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IKKFIHEJIJM
	{
		get
		{
			return FACFNNJHDAG;
		}
		set
		{
			FACFNNJHDAG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GDLFPACHOLN => KAAPIHBOBHM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NIPMJEHDAKL
	{
		get
		{
			return BEGCMAMKMAL;
		}
		set
		{
			BEGCMAMKMAL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FBCHIGNNOIG => IBOFMBCBDJO;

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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (IONKBGEEMKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IONKBGEEMKD);
		}
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(IDCDOBMGOKG);
		}
		if (PLBLCMNCHPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PLBLCMNCHPF);
		}
		if (FPOGFMCNBEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FPOGFMCNBEH);
		}
		if (JABEJLBIDIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JABEJLBIDIM);
		}
		if (KOIPPMIOJCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KOIPPMIOJCC);
		}
		if (CGKEMBLGKIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(CGKEMBLGKIA);
		}
		if (IKKFIHEJIJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IKKFIHEJIJM);
		}
		KAAPIHBOBHM.WriteTo(ref PIDKCNDGKEF, HJMDLMPPDML);
		if (NIPMJEHDAKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(NIPMJEHDAKL);
		}
		IBOFMBCBDJO.WriteTo(ref PIDKCNDGKEF, CLIJHNMBBIJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ICHBHMKEHGC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (IONKBGEEMKD != 0)
		{
			num ^= IONKBGEEMKD.GetHashCode();
		}
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (PLBLCMNCHPF != 0)
		{
			num ^= PLBLCMNCHPF.GetHashCode();
		}
		if (FPOGFMCNBEH != 0)
		{
			num ^= FPOGFMCNBEH.GetHashCode();
		}
		if (JABEJLBIDIM != 0)
		{
			num ^= JABEJLBIDIM.GetHashCode();
		}
		if (KOIPPMIOJCC != 0)
		{
			num ^= KOIPPMIOJCC.GetHashCode();
		}
		if (CGKEMBLGKIA != 0)
		{
			num ^= CGKEMBLGKIA.GetHashCode();
		}
		if (IKKFIHEJIJM != 0)
		{
			num ^= IKKFIHEJIJM.GetHashCode();
		}
		num ^= KAAPIHBOBHM.GetHashCode();
		if (NIPMJEHDAKL != 0)
		{
			num ^= NIPMJEHDAKL.GetHashCode();
		}
		num ^= IBOFMBCBDJO.GetHashCode();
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
		return Equals(FAGMGGJEEDO as ICHBHMKEHGC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICHBHMKEHGC(ICHBHMKEHGC FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		EFJNGHFICPA = FAGMGGJEEDO.EFJNGHFICPA;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		CCPNOJPGNDI = FAGMGGJEEDO.CCPNOJPGNDI;
		NCFGMMONGKO = FAGMGGJEEDO.NCFGMMONGKO;
		MJOPHPKNKNA = FAGMGGJEEDO.MJOPHPKNKNA;
		ICMKLHLOBFI = FAGMGGJEEDO.ICMKLHLOBFI;
		NKLKEKAAOHG = FAGMGGJEEDO.NKLKEKAAOHG;
		FACFNNJHDAG = FAGMGGJEEDO.FACFNNJHDAG;
		KAAPIHBOBHM = FAGMGGJEEDO.KAAPIHBOBHM.Clone();
		BEGCMAMKMAL = FAGMGGJEEDO.BEGCMAMKMAL;
		IBOFMBCBDJO = FAGMGGJEEDO.IBOFMBCBDJO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICHBHMKEHGC Clone()
	{
		return new ICHBHMKEHGC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ICHBHMKEHGC FAGMGGJEEDO)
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
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		if (IONKBGEEMKD != FAGMGGJEEDO.IONKBGEEMKD)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (PLBLCMNCHPF != FAGMGGJEEDO.PLBLCMNCHPF)
		{
			return false;
		}
		if (FPOGFMCNBEH != FAGMGGJEEDO.FPOGFMCNBEH)
		{
			return false;
		}
		if (JABEJLBIDIM != FAGMGGJEEDO.JABEJLBIDIM)
		{
			return false;
		}
		if (KOIPPMIOJCC != FAGMGGJEEDO.KOIPPMIOJCC)
		{
			return false;
		}
		if (CGKEMBLGKIA != FAGMGGJEEDO.CGKEMBLGKIA)
		{
			return false;
		}
		if (IKKFIHEJIJM != FAGMGGJEEDO.IKKFIHEJIJM)
		{
			return false;
		}
		if (!KAAPIHBOBHM.Equals(FAGMGGJEEDO.KAAPIHBOBHM))
		{
			return false;
		}
		if (NIPMJEHDAKL != FAGMGGJEEDO.NIPMJEHDAKL)
		{
			return false;
		}
		if (!IBOFMBCBDJO.Equals(FAGMGGJEEDO.IBOFMBCBDJO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ICHBHMKEHGC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
			{
				BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
			}
			if (FAGMGGJEEDO.IONKBGEEMKD != 0)
			{
				IONKBGEEMKD = FAGMGGJEEDO.IONKBGEEMKD;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.PLBLCMNCHPF != 0)
			{
				PLBLCMNCHPF = FAGMGGJEEDO.PLBLCMNCHPF;
			}
			if (FAGMGGJEEDO.FPOGFMCNBEH != 0)
			{
				FPOGFMCNBEH = FAGMGGJEEDO.FPOGFMCNBEH;
			}
			if (FAGMGGJEEDO.JABEJLBIDIM != 0)
			{
				JABEJLBIDIM = FAGMGGJEEDO.JABEJLBIDIM;
			}
			if (FAGMGGJEEDO.KOIPPMIOJCC != 0)
			{
				KOIPPMIOJCC = FAGMGGJEEDO.KOIPPMIOJCC;
			}
			if (FAGMGGJEEDO.CGKEMBLGKIA != 0)
			{
				CGKEMBLGKIA = FAGMGGJEEDO.CGKEMBLGKIA;
			}
			if (FAGMGGJEEDO.IKKFIHEJIJM != 0)
			{
				IKKFIHEJIJM = FAGMGGJEEDO.IKKFIHEJIJM;
			}
			KAAPIHBOBHM.Add(FAGMGGJEEDO.KAAPIHBOBHM);
			if (FAGMGGJEEDO.NIPMJEHDAKL != 0)
			{
				NIPMJEHDAKL = FAGMGGJEEDO.NIPMJEHDAKL;
			}
			IBOFMBCBDJO.Add(FAGMGGJEEDO.IBOFMBCBDJO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (BAOEPAKCDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (IONKBGEEMKD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IONKBGEEMKD);
		}
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IDCDOBMGOKG);
		}
		if (PLBLCMNCHPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLBLCMNCHPF);
		}
		if (FPOGFMCNBEH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPOGFMCNBEH);
		}
		if (JABEJLBIDIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JABEJLBIDIM);
		}
		if (KOIPPMIOJCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOIPPMIOJCC);
		}
		if (CGKEMBLGKIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGKEMBLGKIA);
		}
		if (IKKFIHEJIJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKKFIHEJIJM);
		}
		num += KAAPIHBOBHM.CalculateSize(HJMDLMPPDML);
		if (NIPMJEHDAKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIPMJEHDAKL);
		}
		num += IBOFMBCBDJO.CalculateSize(CLIJHNMBBIJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IONKBGEEMKD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				PLBLCMNCHPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FPOGFMCNBEH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JABEJLBIDIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				KOIPPMIOJCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				CGKEMBLGKIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				IKKFIHEJIJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
			case 90u:
				KAAPIHBOBHM.AddEntriesFrom(ref NJLELAOLJLP, HJMDLMPPDML);
				break;
			case 96u:
				NIPMJEHDAKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
			case 106u:
				IBOFMBCBDJO.AddEntriesFrom(ref NJLELAOLJLP, CLIJHNMBBIJ);
				break;
			}
		}
	}
}
