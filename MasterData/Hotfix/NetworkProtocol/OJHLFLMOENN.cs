using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OJHLFLMOENN : IMessage<OJHLFLMOENN>, IMessage, IEquatable<OJHLFLMOENN>, IDeepCloneable<OJHLFLMOENN>, IBufferMessage
{
	private static readonly MessageParser<OJHLFLMOENN> MMNJJHHIGGP = new MessageParser<OJHLFLMOENN>(() => new OJHLFLMOENN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int ECLKOGFOPII = 2;

	private uint HFKKKJOOMBP;

	public const int DMKGJDFDNOI = 3;

	private uint EFJNGHFICPA;

	public const int KNPLGCJIAMO = 4;

	private long FNBDIEJNGMI;

	public const int PNOFBLHLOIM = 5;

	private bool ENGLNJNNAOJ;

	public const int LCEHGIOAGHE = 6;

	private uint CCPNOJPGNDI;

	public const int KJNALBGKCCI = 7;

	private uint NCFGMMONGKO;

	public const int HNPLJOENJAA = 8;

	private uint MJOPHPKNKNA;

	public const int MEKMJBFIBAE = 9;

	private uint ICMKLHLOBFI;

	public const int LPDMKABEHLJ = 10;

	private static readonly FieldCodec<uint> MNAIPCFIFFB = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> PPEKMLDDNND = new RepeatedField<uint>();

	public const int HCOHDKJEGLB = 11;

	private static readonly FieldCodec<uint> DIAIMPANCCB = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> KDMHOCADNGI = new RepeatedField<uint>();

	public const int FBPADALPFPP = 12;

	private static readonly FieldCodec<uint> IHHFJIDKEHI = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> HKPEGOJBPNI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OJHLFLMOENN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(148);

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public RepeatedField<uint> OMPKIALFHKL => PPEKMLDDNND;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> HHPLEHHLHJN => KDMHOCADNGI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AJKHBOMCIOD => HKPEGOJBPNI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OJHLFLMOENN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJHLFLMOENN Clone()
	{
		return new OJHLFLMOENN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (OFCHBADIANN)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(OFCHBADIANN);
		}
		if (PLBLCMNCHPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PLBLCMNCHPF);
		}
		if (FPOGFMCNBEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FPOGFMCNBEH);
		}
		if (JABEJLBIDIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JABEJLBIDIM);
		}
		if (KOIPPMIOJCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(KOIPPMIOJCC);
		}
		PPEKMLDDNND.WriteTo(ref PIDKCNDGKEF, MNAIPCFIFFB);
		KDMHOCADNGI.WriteTo(ref PIDKCNDGKEF, DIAIMPANCCB);
		HKPEGOJBPNI.WriteTo(ref PIDKCNDGKEF, IHHFJIDKEHI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJHLFLMOENN()
	{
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
		if (OFCHBADIANN)
		{
			num += 2;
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
		num += PPEKMLDDNND.CalculateSize(MNAIPCFIFFB);
		num += KDMHOCADNGI.CalculateSize(DIAIMPANCCB);
		num += HKPEGOJBPNI.CalculateSize(IHHFJIDKEHI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OJHLFLMOENN FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.OFCHBADIANN)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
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
			PPEKMLDDNND.Add(FAGMGGJEEDO.PPEKMLDDNND);
			KDMHOCADNGI.Add(FAGMGGJEEDO.KDMHOCADNGI);
			HKPEGOJBPNI.Add(FAGMGGJEEDO.HKPEGOJBPNI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OJHLFLMOENN FAGMGGJEEDO)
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
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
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
		if (!PPEKMLDDNND.Equals(FAGMGGJEEDO.PPEKMLDDNND))
		{
			return false;
		}
		if (!KDMHOCADNGI.Equals(FAGMGGJEEDO.KDMHOCADNGI))
		{
			return false;
		}
		if (!HKPEGOJBPNI.Equals(FAGMGGJEEDO.HKPEGOJBPNI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				OFCHBADIANN = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				PLBLCMNCHPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FPOGFMCNBEH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JABEJLBIDIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				KOIPPMIOJCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
			case 82u:
				PPEKMLDDNND.AddEntriesFrom(ref NJLELAOLJLP, MNAIPCFIFFB);
				break;
			case 88u:
			case 90u:
				KDMHOCADNGI.AddEntriesFrom(ref NJLELAOLJLP, DIAIMPANCCB);
				break;
			case 96u:
			case 98u:
				HKPEGOJBPNI.AddEntriesFrom(ref NJLELAOLJLP, IHHFJIDKEHI);
				break;
			}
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
	public OJHLFLMOENN(OJHLFLMOENN FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		EFJNGHFICPA = FAGMGGJEEDO.EFJNGHFICPA;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		CCPNOJPGNDI = FAGMGGJEEDO.CCPNOJPGNDI;
		NCFGMMONGKO = FAGMGGJEEDO.NCFGMMONGKO;
		MJOPHPKNKNA = FAGMGGJEEDO.MJOPHPKNKNA;
		ICMKLHLOBFI = FAGMGGJEEDO.ICMKLHLOBFI;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND.Clone();
		KDMHOCADNGI = FAGMGGJEEDO.KDMHOCADNGI.Clone();
		HKPEGOJBPNI = FAGMGGJEEDO.HKPEGOJBPNI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (OFCHBADIANN)
		{
			num ^= OFCHBADIANN.GetHashCode();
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
		num ^= PPEKMLDDNND.GetHashCode();
		num ^= KDMHOCADNGI.GetHashCode();
		num ^= HKPEGOJBPNI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
