using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EOIMNHKIGBG : FNJFJGIKAEC, IMessage<EOIMNHKIGBG>, IMessage, IEquatable<EOIMNHKIGBG>, IDeepCloneable<EOIMNHKIGBG>
{
	private static readonly MessageParser<EOIMNHKIGBG> MMNJJHHIGGP = new MessageParser<EOIMNHKIGBG>(() => new EOIMNHKIGBG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int DAMDMHFOPGI = 3;

	private static readonly FieldCodec<double> JILJILAAKPA = FieldCodec.ForDouble(26u);

	private readonly RepeatedField<double> EECAEMBGEMC = new RepeatedField<double>();

	public const int CECIDJLONNK = 4;

	private static readonly FieldCodec<double> JCJIKHBLCHB = FieldCodec.ForDouble(34u);

	private readonly RepeatedField<double> LBJHFHLNIEH = new RepeatedField<double>();

	public const int NGKEJCPKLNA = 5;

	private bool MOMCJGHKPLM;

	public const int ALCFMDHPEMH = 6;

	private static readonly FieldCodec<double> DMGOFIFNIGE = FieldCodec.ForDouble(50u);

	private readonly RepeatedField<double> NONFGEMGMMA = new RepeatedField<double>();

	public const int MAPLKIKNIJC = 7;

	private string LEDLPDCINEG = "";

	public const int LCCLBNMNGDF = 8;

	private double IKKGHJOGPJP;

	public const int DODJIEMDEJD = 9;

	private double IFOGOCHCJIE;

	public const int FCMMJPIBFAI = 10;

	private double AABGIKKGNNN;

	public const int HPPNEBIEJJH = 11;

	private static readonly FieldCodec<double> AKLDCCMNCLI = FieldCodec.ForDouble(90u);

	private readonly RepeatedField<double> MIJHNBMACGI = new RepeatedField<double>();

	public const int FHCOFBNMDMC = 12;

	private static readonly FieldCodec<double> KBLDAAJEOAH = FieldCodec.ForDouble(98u);

	private readonly RepeatedField<double> NIGPNNIDGJD = new RepeatedField<double>();

	[DebuggerNonUserCode]
	public static MessageParser<EOIMNHKIGBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoungeGlobalSeatReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> KDCOPNOLBGO => EECAEMBGEMC;

	[DebuggerNonUserCode]
	public RepeatedField<double> FACDFLCKONF => LBJHFHLNIEH;

	[DebuggerNonUserCode]
	public bool ICGJFCDLLFG
	{
		get
		{
			return MOMCJGHKPLM;
		}
		set
		{
			MOMCJGHKPLM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> CNFELGKHOBB => NONFGEMGMMA;

	[DebuggerNonUserCode]
	public string CJKKJGLFIJP
	{
		get
		{
			return LEDLPDCINEG;
		}
		set
		{
			LEDLPDCINEG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double EMKAHBGLMBE
	{
		get
		{
			return IKKGHJOGPJP;
		}
		set
		{
			IKKGHJOGPJP = value;
		}
	}

	[DebuggerNonUserCode]
	public double GLCPEGBKNJG
	{
		get
		{
			return IFOGOCHCJIE;
		}
		set
		{
			IFOGOCHCJIE = value;
		}
	}

	[DebuggerNonUserCode]
	public double IJKDDOLFDNI
	{
		get
		{
			return AABGIKKGNNN;
		}
		set
		{
			AABGIKKGNNN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> FIAOHMLPACH => MIJHNBMACGI;

	[DebuggerNonUserCode]
	public RepeatedField<double> KAPBDBDHDNE => NIGPNNIDGJD;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<double> KCPBOMINHNL => KDCOPNOLBGO;

	public RepeatedField<double> BFPHNJEIIGL => FACDFLCKONF;

	public bool GBFEEPIPEDI => ICGJFCDLLFG;

	public RepeatedField<double> FNJBOODDPEK => CNFELGKHOBB;

	public string IOFINOLDIJM => CJKKJGLFIJP;

	public double KGEOKOINEAO => EMKAHBGLMBE;

	public double BOAPILAOGJA => GLCPEGBKNJG;

	public double AHCAJHKPAHI => IJKDDOLFDNI;

	public RepeatedField<double> ONOPODEFPEB => FIAOHMLPACH;

	public RepeatedField<double> NIOOJAEMMEO => KAPBDBDHDNE;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 25u:
			case 26u:
				EECAEMBGEMC.AddEntriesFrom(NJLELAOLJLP, JILJILAAKPA);
				break;
			case 33u:
			case 34u:
				LBJHFHLNIEH.AddEntriesFrom(NJLELAOLJLP, JCJIKHBLCHB);
				break;
			case 40u:
				ICGJFCDLLFG = NJLELAOLJLP.ReadBool();
				break;
			case 49u:
			case 50u:
				NONFGEMGMMA.AddEntriesFrom(NJLELAOLJLP, DMGOFIFNIGE);
				break;
			case 58u:
				CJKKJGLFIJP = NJLELAOLJLP.ReadString();
				break;
			case 65u:
				EMKAHBGLMBE = NJLELAOLJLP.ReadDouble();
				break;
			case 73u:
				GLCPEGBKNJG = NJLELAOLJLP.ReadDouble();
				break;
			case 81u:
				IJKDDOLFDNI = NJLELAOLJLP.ReadDouble();
				break;
			case 89u:
			case 90u:
				MIJHNBMACGI.AddEntriesFrom(NJLELAOLJLP, AKLDCCMNCLI);
				break;
			case 97u:
			case 98u:
				NIGPNNIDGJD.AddEntriesFrom(NJLELAOLJLP, KBLDAAJEOAH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EOIMNHKIGBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			EECAEMBGEMC.Add(FAGMGGJEEDO.EECAEMBGEMC);
			LBJHFHLNIEH.Add(FAGMGGJEEDO.LBJHFHLNIEH);
			if (FAGMGGJEEDO.ICGJFCDLLFG)
			{
				ICGJFCDLLFG = FAGMGGJEEDO.ICGJFCDLLFG;
			}
			NONFGEMGMMA.Add(FAGMGGJEEDO.NONFGEMGMMA);
			if (FAGMGGJEEDO.CJKKJGLFIJP.Length != 0)
			{
				CJKKJGLFIJP = FAGMGGJEEDO.CJKKJGLFIJP;
			}
			if (FAGMGGJEEDO.EMKAHBGLMBE != 0.0)
			{
				EMKAHBGLMBE = FAGMGGJEEDO.EMKAHBGLMBE;
			}
			if (FAGMGGJEEDO.GLCPEGBKNJG != 0.0)
			{
				GLCPEGBKNJG = FAGMGGJEEDO.GLCPEGBKNJG;
			}
			if (FAGMGGJEEDO.IJKDDOLFDNI != 0.0)
			{
				IJKDDOLFDNI = FAGMGGJEEDO.IJKDDOLFDNI;
			}
			MIJHNBMACGI.Add(FAGMGGJEEDO.MIJHNBMACGI);
			NIGPNNIDGJD.Add(FAGMGGJEEDO.NIGPNNIDGJD);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= EECAEMBGEMC.GetHashCode();
		num ^= LBJHFHLNIEH.GetHashCode();
		if (ICGJFCDLLFG)
		{
			num ^= ICGJFCDLLFG.GetHashCode();
		}
		num ^= NONFGEMGMMA.GetHashCode();
		if (CJKKJGLFIJP.Length != 0)
		{
			num ^= CJKKJGLFIJP.GetHashCode();
		}
		if (EMKAHBGLMBE != 0.0)
		{
			num ^= EMKAHBGLMBE.GetHashCode();
		}
		if (GLCPEGBKNJG != 0.0)
		{
			num ^= GLCPEGBKNJG.GetHashCode();
		}
		if (IJKDDOLFDNI != 0.0)
		{
			num ^= IJKDDOLFDNI.GetHashCode();
		}
		num ^= MIJHNBMACGI.GetHashCode();
		return num ^ NIGPNNIDGJD.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EOIMNHKIGBG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		EECAEMBGEMC.WriteTo(PIDKCNDGKEF, JILJILAAKPA);
		LBJHFHLNIEH.WriteTo(PIDKCNDGKEF, JCJIKHBLCHB);
		if (ICGJFCDLLFG)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(ICGJFCDLLFG);
		}
		NONFGEMGMMA.WriteTo(PIDKCNDGKEF, DMGOFIFNIGE);
		if (CJKKJGLFIJP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(CJKKJGLFIJP);
		}
		if (EMKAHBGLMBE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(65);
			PIDKCNDGKEF.WriteDouble(EMKAHBGLMBE);
		}
		if (GLCPEGBKNJG != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(73);
			PIDKCNDGKEF.WriteDouble(GLCPEGBKNJG);
		}
		if (IJKDDOLFDNI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(81);
			PIDKCNDGKEF.WriteDouble(IJKDDOLFDNI);
		}
		MIJHNBMACGI.WriteTo(PIDKCNDGKEF, AKLDCCMNCLI);
		NIGPNNIDGJD.WriteTo(PIDKCNDGKEF, KBLDAAJEOAH);
	}

	[DebuggerNonUserCode]
	public EOIMNHKIGBG Clone()
	{
		return new EOIMNHKIGBG(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		num += EECAEMBGEMC.CalculateSize(JILJILAAKPA);
		num += LBJHFHLNIEH.CalculateSize(JCJIKHBLCHB);
		if (ICGJFCDLLFG)
		{
			num += 2;
		}
		num += NONFGEMGMMA.CalculateSize(DMGOFIFNIGE);
		if (CJKKJGLFIJP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CJKKJGLFIJP);
		}
		if (EMKAHBGLMBE != 0.0)
		{
			num += 9;
		}
		if (GLCPEGBKNJG != 0.0)
		{
			num += 9;
		}
		if (IJKDDOLFDNI != 0.0)
		{
			num += 9;
		}
		num += MIJHNBMACGI.CalculateSize(AKLDCCMNCLI);
		return num + NIGPNNIDGJD.CalculateSize(KBLDAAJEOAH);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EOIMNHKIGBG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(EOIMNHKIGBG FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (!EECAEMBGEMC.Equals(FAGMGGJEEDO.EECAEMBGEMC))
		{
			return false;
		}
		if (!LBJHFHLNIEH.Equals(FAGMGGJEEDO.LBJHFHLNIEH))
		{
			return false;
		}
		if (ICGJFCDLLFG != FAGMGGJEEDO.ICGJFCDLLFG)
		{
			return false;
		}
		if (!NONFGEMGMMA.Equals(FAGMGGJEEDO.NONFGEMGMMA))
		{
			return false;
		}
		if (CJKKJGLFIJP != FAGMGGJEEDO.CJKKJGLFIJP)
		{
			return false;
		}
		if (EMKAHBGLMBE != FAGMGGJEEDO.EMKAHBGLMBE)
		{
			return false;
		}
		if (GLCPEGBKNJG != FAGMGGJEEDO.GLCPEGBKNJG)
		{
			return false;
		}
		if (IJKDDOLFDNI != FAGMGGJEEDO.IJKDDOLFDNI)
		{
			return false;
		}
		if (!MIJHNBMACGI.Equals(FAGMGGJEEDO.MIJHNBMACGI))
		{
			return false;
		}
		if (!NIGPNNIDGJD.Equals(FAGMGGJEEDO.NIGPNNIDGJD))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EOIMNHKIGBG(EOIMNHKIGBG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		EECAEMBGEMC = FAGMGGJEEDO.EECAEMBGEMC.Clone();
		LBJHFHLNIEH = FAGMGGJEEDO.LBJHFHLNIEH.Clone();
		MOMCJGHKPLM = FAGMGGJEEDO.MOMCJGHKPLM;
		NONFGEMGMMA = FAGMGGJEEDO.NONFGEMGMMA.Clone();
		LEDLPDCINEG = FAGMGGJEEDO.LEDLPDCINEG;
		IKKGHJOGPJP = FAGMGGJEEDO.IKKGHJOGPJP;
		IFOGOCHCJIE = FAGMGGJEEDO.IFOGOCHCJIE;
		AABGIKKGNNN = FAGMGGJEEDO.AABGIKKGNNN;
		MIJHNBMACGI = FAGMGGJEEDO.MIJHNBMACGI.Clone();
		NIGPNNIDGJD = FAGMGGJEEDO.NIGPNNIDGJD.Clone();
	}
}
