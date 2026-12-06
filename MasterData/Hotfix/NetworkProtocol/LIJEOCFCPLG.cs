using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LIJEOCFCPLG : IMessage<LIJEOCFCPLG>, IMessage, IEquatable<LIJEOCFCPLG>, IDeepCloneable<LIJEOCFCPLG>, IBufferMessage
{
	private static readonly MessageParser<LIJEOCFCPLG> MMNJJHHIGGP = new MessageParser<LIJEOCFCPLG>(() => new LIJEOCFCPLG());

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

	public const int LPDMKABEHLJ = 9;

	private static readonly FieldCodec<uint> MNAIPCFIFFB = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> PPEKMLDDNND = new RepeatedField<uint>();

	public const int HCOHDKJEGLB = 10;

	private static readonly FieldCodec<uint> DIAIMPANCCB = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> KDMHOCADNGI = new RepeatedField<uint>();

	public const int FBPADALPFPP = 11;

	private static readonly FieldCodec<uint> IHHFJIDKEHI = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> HKPEGOJBPNI = new RepeatedField<uint>();

	public const int EOEDNLPKEPN = 12;

	private uint GDIMJDDPNKK;

	public const int IJKCDLCEPOO = 13;

	private uint LLGCCOMPFNC;

	public const int ANIBGPOIPIC = 14;

	private uint GIIAAPGDIME;

	public const int CIMMPHGJGBA = 15;

	private uint FPBODCHCDFF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LIJEOCFCPLG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(152);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> AJKHBOMCIOD => HKPEGOJBPNI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBCNKHDDCMM
	{
		get
		{
			return GDIMJDDPNKK;
		}
		set
		{
			GDIMJDDPNKK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EOLELPDJHFL
	{
		get
		{
			return LLGCCOMPFNC;
		}
		set
		{
			LLGCCOMPFNC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AJFKKEOIKJA
	{
		get
		{
			return GIIAAPGDIME;
		}
		set
		{
			GIIAAPGDIME = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DHAFFJNMHLN
	{
		get
		{
			return FPBODCHCDFF;
		}
		set
		{
			FPBODCHCDFF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIJEOCFCPLG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LIJEOCFCPLG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LIJEOCFCPLG FAGMGGJEEDO)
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
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (EOLELPDJHFL != FAGMGGJEEDO.EOLELPDJHFL)
		{
			return false;
		}
		if (AJFKKEOIKJA != FAGMGGJEEDO.AJFKKEOIKJA)
		{
			return false;
		}
		if (DHAFFJNMHLN != FAGMGGJEEDO.DHAFFJNMHLN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LIJEOCFCPLG FAGMGGJEEDO)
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
			PPEKMLDDNND.Add(FAGMGGJEEDO.PPEKMLDDNND);
			KDMHOCADNGI.Add(FAGMGGJEEDO.KDMHOCADNGI);
			HKPEGOJBPNI.Add(FAGMGGJEEDO.HKPEGOJBPNI);
			if (FAGMGGJEEDO.OBCNKHDDCMM != 0)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			if (FAGMGGJEEDO.EOLELPDJHFL != 0)
			{
				EOLELPDJHFL = FAGMGGJEEDO.EOLELPDJHFL;
			}
			if (FAGMGGJEEDO.AJFKKEOIKJA != 0)
			{
				AJFKKEOIKJA = FAGMGGJEEDO.AJFKKEOIKJA;
			}
			if (FAGMGGJEEDO.DHAFFJNMHLN != 0)
			{
				DHAFFJNMHLN = FAGMGGJEEDO.DHAFFJNMHLN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		num += PPEKMLDDNND.CalculateSize(MNAIPCFIFFB);
		num += KDMHOCADNGI.CalculateSize(DIAIMPANCCB);
		num += HKPEGOJBPNI.CalculateSize(IHHFJIDKEHI);
		if (OBCNKHDDCMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBCNKHDDCMM);
		}
		if (EOLELPDJHFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EOLELPDJHFL);
		}
		if (AJFKKEOIKJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJFKKEOIKJA);
		}
		if (DHAFFJNMHLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHAFFJNMHLN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		num ^= PPEKMLDDNND.GetHashCode();
		num ^= KDMHOCADNGI.GetHashCode();
		num ^= HKPEGOJBPNI.GetHashCode();
		if (OBCNKHDDCMM != 0)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		if (EOLELPDJHFL != 0)
		{
			num ^= EOLELPDJHFL.GetHashCode();
		}
		if (AJFKKEOIKJA != 0)
		{
			num ^= AJFKKEOIKJA.GetHashCode();
		}
		if (DHAFFJNMHLN != 0)
		{
			num ^= DHAFFJNMHLN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
		PPEKMLDDNND.WriteTo(ref PIDKCNDGKEF, MNAIPCFIFFB);
		KDMHOCADNGI.WriteTo(ref PIDKCNDGKEF, DIAIMPANCCB);
		HKPEGOJBPNI.WriteTo(ref PIDKCNDGKEF, IHHFJIDKEHI);
		if (OBCNKHDDCMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(OBCNKHDDCMM);
		}
		if (EOLELPDJHFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(EOLELPDJHFL);
		}
		if (AJFKKEOIKJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(AJFKKEOIKJA);
		}
		if (DHAFFJNMHLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(DHAFFJNMHLN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIJEOCFCPLG(LIJEOCFCPLG FAGMGGJEEDO)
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
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND.Clone();
		KDMHOCADNGI = FAGMGGJEEDO.KDMHOCADNGI.Clone();
		HKPEGOJBPNI = FAGMGGJEEDO.HKPEGOJBPNI.Clone();
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		LLGCCOMPFNC = FAGMGGJEEDO.LLGCCOMPFNC;
		GIIAAPGDIME = FAGMGGJEEDO.GIIAAPGDIME;
		FPBODCHCDFF = FAGMGGJEEDO.FPBODCHCDFF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIJEOCFCPLG Clone()
	{
		return new LIJEOCFCPLG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			case 74u:
				PPEKMLDDNND.AddEntriesFrom(ref NJLELAOLJLP, MNAIPCFIFFB);
				break;
			case 80u:
			case 82u:
				KDMHOCADNGI.AddEntriesFrom(ref NJLELAOLJLP, DIAIMPANCCB);
				break;
			case 88u:
			case 90u:
				HKPEGOJBPNI.AddEntriesFrom(ref NJLELAOLJLP, IHHFJIDKEHI);
				break;
			case 96u:
				OBCNKHDDCMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				EOLELPDJHFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				AJFKKEOIKJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				DHAFFJNMHLN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
