using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LBDHNDFDMIG : FNJFJGIKAEC, IMessage<LBDHNDFDMIG>, IMessage, IEquatable<LBDHNDFDMIG>, IDeepCloneable<LBDHNDFDMIG>
{
	private static readonly MessageParser<LBDHNDFDMIG> MMNJJHHIGGP = new MessageParser<LBDHNDFDMIG>(() => new LBDHNDFDMIG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GFGGCOFOEFD = 2;

	private uint LECBPAAJMLB;

	public const int FDELAJOIECE = 3;

	private uint BFPNPOCNICF;

	public const int NJFHLJJMGCG = 4;

	private static readonly FieldCodec<uint> OIHELKEBMDM = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> KLIAOIPJDMD = new RepeatedField<uint>();

	public const int DBNJFIOEOHM = 5;

	private JPKBLHJDOAI COCDJNFBPDF;

	public const int COPPCPLECKF = 6;

	private JPKBLHJDOAI IHPEBMFCJKG;

	public const int LGKJBIHCOIE = 7;

	private JPKBLHJDOAI CNODBGNPJAA;

	public const int HBGOFNHFGNK = 8;

	private string IJLNFFBALJC = "";

	public const int EGPMJIECIOF = 9;

	private static readonly MapField<uint, uint>.Codec KGGIPLDCONP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> EMNGOANFCNN = new MapField<uint, uint>();

	public const int IIKELDLOOFM = 10;

	private static readonly FieldCodec<uint> NHAOMPPICKB = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> IHHBEMMENOH = new RepeatedField<uint>();

	public const int ANOIFKFAHCL = 11;

	private static readonly MapField<uint, uint>.Codec DDPBPKLIKLL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 90u);

	private readonly MapField<uint, uint> CDPOKOCOBPH = new MapField<uint, uint>();

	public const int NJJKKGFHHHB = 12;

	private JPKBLHJDOAI IGLOPHALBEO;

	public const int AEIJOOOOEBN = 13;

	private JPKBLHJDOAI OIGEINMKKIE;

	public const int GGKFBHKANLA = 14;

	private string ANIGEPFCIAD = "";

	public const int KEBJCBEAMAJ = 15;

	private uint PAFLALKNNGJ;

	public const int NFMHJADACJO = 16;

	private static readonly FieldCodec<string> ICONKIHDAAO = FieldCodec.ForString(130u);

	private readonly RepeatedField<string> NMIAEDBLAEN = new RepeatedField<string>();

	public const int ECJGJNJIDIN = 17;

	private bool ADNBGFLDDON;

	[DebuggerNonUserCode]
	public static MessageParser<LBDHNDFDMIG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSystemEndlessReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JPBCIDJEJIH
	{
		get
		{
			return LECBPAAJMLB;
		}
		set
		{
			LECBPAAJMLB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FFAHJOPCPBL
	{
		get
		{
			return BFPNPOCNICF;
		}
		set
		{
			BFPNPOCNICF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BEDJOLJIKMF => KLIAOIPJDMD;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OHHGAADLIMC
	{
		get
		{
			return COCDJNFBPDF;
		}
		set
		{
			COCDJNFBPDF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ACKBJCHJADL
	{
		get
		{
			return IHPEBMFCJKG;
		}
		set
		{
			IHPEBMFCJKG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CPLHFGELPCP
	{
		get
		{
			return CNODBGNPJAA;
		}
		set
		{
			CNODBGNPJAA = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> DCKOBNKKBMK => EMNGOANFCNN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> IDHNKHMOEHN => IHHBEMMENOH;

	[DebuggerNonUserCode]
	public MapField<uint, uint> AMGOCKEDBDE => CDPOKOCOBPH;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBJDALBBPGD
	{
		get
		{
			return IGLOPHALBEO;
		}
		set
		{
			IGLOPHALBEO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IAOOEMHIOJE
	{
		get
		{
			return OIGEINMKKIE;
		}
		set
		{
			OIGEINMKKIE = value;
		}
	}

	[DebuggerNonUserCode]
	public string CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint AHKKAIMABBA
	{
		get
		{
			return PAFLALKNNGJ;
		}
		set
		{
			PAFLALKNNGJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> KOMHGPPJCFN => NMIAEDBLAEN;

	[DebuggerNonUserCode]
	public bool NGNIICJHAGL
	{
		get
		{
			return ADNBGFLDDON;
		}
		set
		{
			ADNBGFLDDON = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KBCJCGAFNKB => JPBCIDJEJIH;

	public uint PGBOJOIBNEE => FFAHJOPCPBL;

	public RepeatedField<uint> DLDHMHEMMJO => BEDJOLJIKMF;

	public JPKBLHJDOAI ABKMHLCNAGL => OHHGAADLIMC;

	public JPKBLHJDOAI JBMFNALODFH => ACKBJCHJADL;

	public JPKBLHJDOAI OBDHOKANHFJ => CPLHFGELPCP;

	public string HJANMMINPGN => GPCAEFFCAME;

	public MapField<uint, uint> HJABEMGELHJ => DCKOBNKKBMK;

	public RepeatedField<uint> AKJFLNJEBCF => IDHNKHMOEHN;

	public MapField<uint, uint> EPLGFLLACCI => AMGOCKEDBDE;

	public JPKBLHJDOAI GIJJAKIBKHF => CBJDALBBPGD;

	public JPKBLHJDOAI NHJJNFHNLLK => IAOOEMHIOJE;

	public string JJDBINEHHEK => CBLHHMLLKCE;

	public uint BNOBEJCKJFA => AHKKAIMABBA;

	public RepeatedField<string> NGKCDCLLKAL => KOMHGPPJCFN;

	public bool GBGIGJENIDF => NGNIICJHAGL;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JPBCIDJEJIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPBCIDJEJIH);
		}
		if (FFAHJOPCPBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFAHJOPCPBL);
		}
		num += KLIAOIPJDMD.CalculateSize(OIHELKEBMDM);
		if (COCDJNFBPDF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OHHGAADLIMC);
		}
		if (IHPEBMFCJKG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACKBJCHJADL);
		}
		if (CNODBGNPJAA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CPLHFGELPCP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		num += EMNGOANFCNN.CalculateSize(KGGIPLDCONP);
		num += IHHBEMMENOH.CalculateSize(NHAOMPPICKB);
		num += CDPOKOCOBPH.CalculateSize(DDPBPKLIKLL);
		if (IGLOPHALBEO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBJDALBBPGD);
		}
		if (OIGEINMKKIE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IAOOEMHIOJE);
		}
		if (CBLHHMLLKCE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBLHHMLLKCE);
		}
		if (AHKKAIMABBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHKKAIMABBA);
		}
		num += NMIAEDBLAEN.CalculateSize(ICONKIHDAAO);
		if (NGNIICJHAGL)
		{
			num += 3;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LBDHNDFDMIG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LBDHNDFDMIG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.JPBCIDJEJIH != 0)
		{
			JPBCIDJEJIH = FAGMGGJEEDO.JPBCIDJEJIH;
		}
		if (FAGMGGJEEDO.FFAHJOPCPBL != 0)
		{
			FFAHJOPCPBL = FAGMGGJEEDO.FFAHJOPCPBL;
		}
		KLIAOIPJDMD.Add(FAGMGGJEEDO.KLIAOIPJDMD);
		if (FAGMGGJEEDO.COCDJNFBPDF != null)
		{
			if (COCDJNFBPDF == null)
			{
				COCDJNFBPDF = new JPKBLHJDOAI();
			}
			OHHGAADLIMC.MergeFrom(FAGMGGJEEDO.OHHGAADLIMC);
		}
		if (FAGMGGJEEDO.IHPEBMFCJKG != null)
		{
			if (IHPEBMFCJKG == null)
			{
				IHPEBMFCJKG = new JPKBLHJDOAI();
			}
			ACKBJCHJADL.MergeFrom(FAGMGGJEEDO.ACKBJCHJADL);
		}
		if (FAGMGGJEEDO.CNODBGNPJAA != null)
		{
			if (CNODBGNPJAA == null)
			{
				CNODBGNPJAA = new JPKBLHJDOAI();
			}
			CPLHFGELPCP.MergeFrom(FAGMGGJEEDO.CPLHFGELPCP);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		EMNGOANFCNN.Add(FAGMGGJEEDO.EMNGOANFCNN);
		IHHBEMMENOH.Add(FAGMGGJEEDO.IHHBEMMENOH);
		CDPOKOCOBPH.Add(FAGMGGJEEDO.CDPOKOCOBPH);
		if (FAGMGGJEEDO.IGLOPHALBEO != null)
		{
			if (IGLOPHALBEO == null)
			{
				IGLOPHALBEO = new JPKBLHJDOAI();
			}
			CBJDALBBPGD.MergeFrom(FAGMGGJEEDO.CBJDALBBPGD);
		}
		if (FAGMGGJEEDO.OIGEINMKKIE != null)
		{
			if (OIGEINMKKIE == null)
			{
				OIGEINMKKIE = new JPKBLHJDOAI();
			}
			IAOOEMHIOJE.MergeFrom(FAGMGGJEEDO.IAOOEMHIOJE);
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE.Length != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.AHKKAIMABBA != 0)
		{
			AHKKAIMABBA = FAGMGGJEEDO.AHKKAIMABBA;
		}
		NMIAEDBLAEN.Add(FAGMGGJEEDO.NMIAEDBLAEN);
		if (FAGMGGJEEDO.NGNIICJHAGL)
		{
			NGNIICJHAGL = FAGMGGJEEDO.NGNIICJHAGL;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LBDHNDFDMIG FAGMGGJEEDO)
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
		if (JPBCIDJEJIH != FAGMGGJEEDO.JPBCIDJEJIH)
		{
			return false;
		}
		if (FFAHJOPCPBL != FAGMGGJEEDO.FFAHJOPCPBL)
		{
			return false;
		}
		if (!KLIAOIPJDMD.Equals(FAGMGGJEEDO.KLIAOIPJDMD))
		{
			return false;
		}
		if (!object.Equals(OHHGAADLIMC, FAGMGGJEEDO.OHHGAADLIMC))
		{
			return false;
		}
		if (!object.Equals(ACKBJCHJADL, FAGMGGJEEDO.ACKBJCHJADL))
		{
			return false;
		}
		if (!object.Equals(CPLHFGELPCP, FAGMGGJEEDO.CPLHFGELPCP))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!DCKOBNKKBMK.Equals(FAGMGGJEEDO.DCKOBNKKBMK))
		{
			return false;
		}
		if (!IHHBEMMENOH.Equals(FAGMGGJEEDO.IHHBEMMENOH))
		{
			return false;
		}
		if (!AMGOCKEDBDE.Equals(FAGMGGJEEDO.AMGOCKEDBDE))
		{
			return false;
		}
		if (!object.Equals(CBJDALBBPGD, FAGMGGJEEDO.CBJDALBBPGD))
		{
			return false;
		}
		if (!object.Equals(IAOOEMHIOJE, FAGMGGJEEDO.IAOOEMHIOJE))
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (AHKKAIMABBA != FAGMGGJEEDO.AHKKAIMABBA)
		{
			return false;
		}
		if (!NMIAEDBLAEN.Equals(FAGMGGJEEDO.NMIAEDBLAEN))
		{
			return false;
		}
		if (NGNIICJHAGL != FAGMGGJEEDO.NGNIICJHAGL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LBDHNDFDMIG Clone()
	{
		return new LBDHNDFDMIG(this);
	}

	[DebuggerNonUserCode]
	public LBDHNDFDMIG(LBDHNDFDMIG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LECBPAAJMLB = FAGMGGJEEDO.LECBPAAJMLB;
		BFPNPOCNICF = FAGMGGJEEDO.BFPNPOCNICF;
		KLIAOIPJDMD = FAGMGGJEEDO.KLIAOIPJDMD.Clone();
		OHHGAADLIMC = ((FAGMGGJEEDO.COCDJNFBPDF != null) ? FAGMGGJEEDO.OHHGAADLIMC.Clone() : null);
		ACKBJCHJADL = ((FAGMGGJEEDO.IHPEBMFCJKG != null) ? FAGMGGJEEDO.ACKBJCHJADL.Clone() : null);
		CPLHFGELPCP = ((FAGMGGJEEDO.CNODBGNPJAA != null) ? FAGMGGJEEDO.CPLHFGELPCP.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		EMNGOANFCNN = FAGMGGJEEDO.EMNGOANFCNN.Clone();
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH.Clone();
		CDPOKOCOBPH = FAGMGGJEEDO.CDPOKOCOBPH.Clone();
		CBJDALBBPGD = ((FAGMGGJEEDO.IGLOPHALBEO != null) ? FAGMGGJEEDO.CBJDALBBPGD.Clone() : null);
		IAOOEMHIOJE = ((FAGMGGJEEDO.OIGEINMKKIE != null) ? FAGMGGJEEDO.IAOOEMHIOJE.Clone() : null);
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		PAFLALKNNGJ = FAGMGGJEEDO.PAFLALKNNGJ;
		NMIAEDBLAEN = FAGMGGJEEDO.NMIAEDBLAEN.Clone();
		ADNBGFLDDON = FAGMGGJEEDO.ADNBGFLDDON;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JPBCIDJEJIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JPBCIDJEJIH);
		}
		if (FFAHJOPCPBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FFAHJOPCPBL);
		}
		KLIAOIPJDMD.WriteTo(PIDKCNDGKEF, OIHELKEBMDM);
		if (COCDJNFBPDF != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(OHHGAADLIMC);
		}
		if (IHPEBMFCJKG != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(ACKBJCHJADL);
		}
		if (CNODBGNPJAA != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(CPLHFGELPCP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		EMNGOANFCNN.WriteTo(PIDKCNDGKEF, KGGIPLDCONP);
		IHHBEMMENOH.WriteTo(PIDKCNDGKEF, NHAOMPPICKB);
		CDPOKOCOBPH.WriteTo(PIDKCNDGKEF, DDPBPKLIKLL);
		if (IGLOPHALBEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(CBJDALBBPGD);
		}
		if (OIGEINMKKIE != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(IAOOEMHIOJE);
		}
		if (CBLHHMLLKCE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(CBLHHMLLKCE);
		}
		if (AHKKAIMABBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(AHKKAIMABBA);
		}
		NMIAEDBLAEN.WriteTo(PIDKCNDGKEF, ICONKIHDAAO);
		if (NGNIICJHAGL)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteBool(NGNIICJHAGL);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBDHNDFDMIG);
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
			case 16u:
				JPBCIDJEJIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FFAHJOPCPBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				KLIAOIPJDMD.AddEntriesFrom(NJLELAOLJLP, OIHELKEBMDM);
				break;
			case 42u:
				if (COCDJNFBPDF == null)
				{
					COCDJNFBPDF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(COCDJNFBPDF);
				break;
			case 50u:
				if (IHPEBMFCJKG == null)
				{
					IHPEBMFCJKG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IHPEBMFCJKG);
				break;
			case 58u:
				if (CNODBGNPJAA == null)
				{
					CNODBGNPJAA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CNODBGNPJAA);
				break;
			case 66u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				EMNGOANFCNN.AddEntriesFrom(NJLELAOLJLP, KGGIPLDCONP);
				break;
			case 80u:
			case 82u:
				IHHBEMMENOH.AddEntriesFrom(NJLELAOLJLP, NHAOMPPICKB);
				break;
			case 90u:
				CDPOKOCOBPH.AddEntriesFrom(NJLELAOLJLP, DDPBPKLIKLL);
				break;
			case 98u:
				if (IGLOPHALBEO == null)
				{
					IGLOPHALBEO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IGLOPHALBEO);
				break;
			case 106u:
				if (OIGEINMKKIE == null)
				{
					OIGEINMKKIE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OIGEINMKKIE);
				break;
			case 114u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadString();
				break;
			case 120u:
				AHKKAIMABBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 130u:
				NMIAEDBLAEN.AddEntriesFrom(NJLELAOLJLP, ICONKIHDAAO);
				break;
			case 136u:
				NGNIICJHAGL = NJLELAOLJLP.ReadBool();
				break;
			}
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
		if (JPBCIDJEJIH != 0)
		{
			num ^= JPBCIDJEJIH.GetHashCode();
		}
		if (FFAHJOPCPBL != 0)
		{
			num ^= FFAHJOPCPBL.GetHashCode();
		}
		num ^= KLIAOIPJDMD.GetHashCode();
		if (COCDJNFBPDF != null)
		{
			num ^= OHHGAADLIMC.GetHashCode();
		}
		if (IHPEBMFCJKG != null)
		{
			num ^= ACKBJCHJADL.GetHashCode();
		}
		if (CNODBGNPJAA != null)
		{
			num ^= CPLHFGELPCP.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		num ^= DCKOBNKKBMK.GetHashCode();
		num ^= IHHBEMMENOH.GetHashCode();
		num ^= AMGOCKEDBDE.GetHashCode();
		if (IGLOPHALBEO != null)
		{
			num ^= CBJDALBBPGD.GetHashCode();
		}
		if (OIGEINMKKIE != null)
		{
			num ^= IAOOEMHIOJE.GetHashCode();
		}
		if (CBLHHMLLKCE.Length != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (AHKKAIMABBA != 0)
		{
			num ^= AHKKAIMABBA.GetHashCode();
		}
		num ^= NMIAEDBLAEN.GetHashCode();
		if (NGNIICJHAGL)
		{
			num ^= NGNIICJHAGL.GetHashCode();
		}
		return num;
	}
}
