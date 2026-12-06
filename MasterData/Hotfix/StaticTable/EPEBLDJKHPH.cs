using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EPEBLDJKHPH : FNJFJGIKAEC, IMessage<EPEBLDJKHPH>, IMessage, IEquatable<EPEBLDJKHPH>, IDeepCloneable<EPEBLDJKHPH>
{
	private static readonly MessageParser<EPEBLDJKHPH> MMNJJHHIGGP = new MessageParser<EPEBLDJKHPH>(() => new EPEBLDJKHPH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OCOGDPOFJIB = 3;

	private JPKBLHJDOAI OOJLOAJKAPJ;

	public const int BDEDCELHFID = 4;

	private string CMDGFFPBJKP = "";

	public const int NLLEBEBBCIH = 5;

	private JPKBLHJDOAI DCBNKLMBKLN;

	public const int IEMOEOKDFID = 6;

	private JPKBLHJDOAI DIKFPJHFKLO;

	public const int GLEDFFJBBFN = 7;

	private static readonly FieldCodec<uint> AIADCIKLEAC = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> IBOBJLMOLDB = new RepeatedField<uint>();

	public const int PNEKALHEOEF = 8;

	private static readonly MapField<uint, uint>.Codec OIGLOJBOAOD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 66u);

	private readonly MapField<uint, uint> OBNDPEMCCLF = new MapField<uint, uint>();

	public const int GJHKIAENCBA = 9;

	private uint BJENCJABIBN;

	public const int PAKIFCLJNLG = 10;

	private string PBDLMMFNGDG = "";

	public const int FCENEJGCKID = 11;

	private uint AHIOIIBJLPN;

	public const int ELBNLJMFLMF = 12;

	private static readonly MapField<uint, int>.Codec MPLHCAIIBJK = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 98u);

	private readonly MapField<uint, int> NNELCPCNHKN = new MapField<uint, int>();

	public const int NNFIMDLNBHN = 13;

	private static readonly MapField<uint, int>.Codec GLPCLPAJOCI = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 106u);

	private readonly MapField<uint, int> MGMMPFICFLK = new MapField<uint, int>();

	public const int DAIBCMBEPIH = 14;

	private uint DFEHHJHGBPP;

	public const int DKEJDFJNMNK = 15;

	private static readonly FieldCodec<uint> NHFLLCKMHIJ = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> FGMOFAOMKNF = new RepeatedField<uint>();

	public const int CCANMMDPGJO = 16;

	private static readonly FieldCodec<uint> IIEDCDOHBMG = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> HEAFKHHILDC = new RepeatedField<uint>();

	public const int AOJIOANCPEK = 17;

	private static readonly FieldCodec<uint> AOAKFFEIJIM = FieldCodec.ForUInt32(138u);

	private readonly RepeatedField<uint> CAJABAPKJLJ = new RepeatedField<uint>();

	public const int LGMKLHMLCEJ = 18;

	private static readonly FieldCodec<uint> COPIMLMCHAD = FieldCodec.ForUInt32(146u);

	private readonly RepeatedField<uint> KOGAGLINMGF = new RepeatedField<uint>();

	public const int EHGOONMNPLK = 19;

	private static readonly FieldCodec<uint> HPHBNCPJIDC = FieldCodec.ForUInt32(154u);

	private readonly RepeatedField<uint> JGONLFGKABA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EPEBLDJKHPH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueLevelCofigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KOIMMNKCGEE
	{
		get
		{
			return OOJLOAJKAPJ;
		}
		set
		{
			OOJLOAJKAPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MHEOFPKFHEI
	{
		get
		{
			return CMDGFFPBJKP;
		}
		set
		{
			CMDGFFPBJKP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CCLGEJPLJPO
	{
		get
		{
			return DCBNKLMBKLN;
		}
		set
		{
			DCBNKLMBKLN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HGOEIKKKHLJ
	{
		get
		{
			return DIKFPJHFKLO;
		}
		set
		{
			DIKFPJHFKLO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JFMDAACLHAJ => IBOBJLMOLDB;

	[DebuggerNonUserCode]
	public MapField<uint, uint> LLGIOONMIEI => OBNDPEMCCLF;

	[DebuggerNonUserCode]
	public uint JAOCMFAIFJD
	{
		get
		{
			return BJENCJABIBN;
		}
		set
		{
			BJENCJABIBN = value;
		}
	}

	[DebuggerNonUserCode]
	public string MPLCMADFFKM
	{
		get
		{
			return PBDLMMFNGDG;
		}
		set
		{
			PBDLMMFNGDG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CPEHHNCNLEC
	{
		get
		{
			return AHIOIIBJLPN;
		}
		set
		{
			AHIOIIBJLPN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, int> DHJOBBELELA => NNELCPCNHKN;

	[DebuggerNonUserCode]
	public MapField<uint, int> HFFPNADAEEK => MGMMPFICFLK;

	[DebuggerNonUserCode]
	public uint FIHDHBAOFOG
	{
		get
		{
			return DFEHHJHGBPP;
		}
		set
		{
			DFEHHJHGBPP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NIPLMMCGNIO => FGMOFAOMKNF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HHCACODDHEG => HEAFKHHILDC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HCBBGKGIIPN => CAJABAPKJLJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> JFILODMCJDC => KOGAGLINMGF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> DEEHHMGDHMB => JGONLFGKABA;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI DDEBGGPJONC => KOIMMNKCGEE;

	public string BOBFHGFNCKJ => MHEOFPKFHEI;

	public JPKBLHJDOAI GAFBNHMAFII => CCLGEJPLJPO;

	public JPKBLHJDOAI GLEDNKJFJGJ => HGOEIKKKHLJ;

	public RepeatedField<uint> JAENHDAKOJB => JFMDAACLHAJ;

	public MapField<uint, uint> DPDCFKFMAKA => LLGIOONMIEI;

	public uint ELDHOOBCNJB => JAOCMFAIFJD;

	public string LOMNBNJAGNG => MPLCMADFFKM;

	public uint OIODMPALJOI => CPEHHNCNLEC;

	public MapField<uint, int> GCENACNFIOO => DHJOBBELELA;

	public MapField<uint, int> JLLJCCIIGJH => HFFPNADAEEK;

	public uint EGEPHNPGENP => FIHDHBAOFOG;

	public RepeatedField<uint> JPALFFHIAFP => NIPLMMCGNIO;

	public RepeatedField<uint> BADOMHJFDMC => HHCACODDHEG;

	public RepeatedField<uint> JHLPPPDNOCD => HCBBGKGIIPN;

	public RepeatedField<uint> KPDMFMELDAD => JFILODMCJDC;

	public RepeatedField<uint> BDJMJJMOJBK => DEEHHMGDHMB;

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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (OOJLOAJKAPJ == null)
				{
					OOJLOAJKAPJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OOJLOAJKAPJ);
				break;
			case 34u:
				MHEOFPKFHEI = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				if (DCBNKLMBKLN == null)
				{
					DCBNKLMBKLN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DCBNKLMBKLN);
				break;
			case 50u:
				if (DIKFPJHFKLO == null)
				{
					DIKFPJHFKLO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DIKFPJHFKLO);
				break;
			case 56u:
			case 58u:
				IBOBJLMOLDB.AddEntriesFrom(NJLELAOLJLP, AIADCIKLEAC);
				break;
			case 66u:
				OBNDPEMCCLF.AddEntriesFrom(NJLELAOLJLP, OIGLOJBOAOD);
				break;
			case 72u:
				JAOCMFAIFJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				MPLCMADFFKM = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				CPEHHNCNLEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				NNELCPCNHKN.AddEntriesFrom(NJLELAOLJLP, MPLHCAIIBJK);
				break;
			case 106u:
				MGMMPFICFLK.AddEntriesFrom(NJLELAOLJLP, GLPCLPAJOCI);
				break;
			case 112u:
				FIHDHBAOFOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
			case 122u:
				FGMOFAOMKNF.AddEntriesFrom(NJLELAOLJLP, NHFLLCKMHIJ);
				break;
			case 128u:
			case 130u:
				HEAFKHHILDC.AddEntriesFrom(NJLELAOLJLP, IIEDCDOHBMG);
				break;
			case 136u:
			case 138u:
				CAJABAPKJLJ.AddEntriesFrom(NJLELAOLJLP, AOAKFFEIJIM);
				break;
			case 144u:
			case 146u:
				KOGAGLINMGF.AddEntriesFrom(NJLELAOLJLP, COPIMLMCHAD);
				break;
			case 152u:
			case 154u:
				JGONLFGKABA.AddEntriesFrom(NJLELAOLJLP, HPHBNCPJIDC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EPEBLDJKHPH FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(KOIMMNKCGEE, FAGMGGJEEDO.KOIMMNKCGEE))
		{
			return false;
		}
		if (MHEOFPKFHEI != FAGMGGJEEDO.MHEOFPKFHEI)
		{
			return false;
		}
		if (!object.Equals(CCLGEJPLJPO, FAGMGGJEEDO.CCLGEJPLJPO))
		{
			return false;
		}
		if (!object.Equals(HGOEIKKKHLJ, FAGMGGJEEDO.HGOEIKKKHLJ))
		{
			return false;
		}
		if (!IBOBJLMOLDB.Equals(FAGMGGJEEDO.IBOBJLMOLDB))
		{
			return false;
		}
		if (!LLGIOONMIEI.Equals(FAGMGGJEEDO.LLGIOONMIEI))
		{
			return false;
		}
		if (JAOCMFAIFJD != FAGMGGJEEDO.JAOCMFAIFJD)
		{
			return false;
		}
		if (MPLCMADFFKM != FAGMGGJEEDO.MPLCMADFFKM)
		{
			return false;
		}
		if (CPEHHNCNLEC != FAGMGGJEEDO.CPEHHNCNLEC)
		{
			return false;
		}
		if (!DHJOBBELELA.Equals(FAGMGGJEEDO.DHJOBBELELA))
		{
			return false;
		}
		if (!HFFPNADAEEK.Equals(FAGMGGJEEDO.HFFPNADAEEK))
		{
			return false;
		}
		if (FIHDHBAOFOG != FAGMGGJEEDO.FIHDHBAOFOG)
		{
			return false;
		}
		if (!FGMOFAOMKNF.Equals(FAGMGGJEEDO.FGMOFAOMKNF))
		{
			return false;
		}
		if (!HEAFKHHILDC.Equals(FAGMGGJEEDO.HEAFKHHILDC))
		{
			return false;
		}
		if (!CAJABAPKJLJ.Equals(FAGMGGJEEDO.CAJABAPKJLJ))
		{
			return false;
		}
		if (!KOGAGLINMGF.Equals(FAGMGGJEEDO.KOGAGLINMGF))
		{
			return false;
		}
		if (!JGONLFGKABA.Equals(FAGMGGJEEDO.JGONLFGKABA))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPEBLDJKHPH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (OOJLOAJKAPJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(KOIMMNKCGEE);
		}
		if (MHEOFPKFHEI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MHEOFPKFHEI);
		}
		if (DCBNKLMBKLN != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(CCLGEJPLJPO);
		}
		if (DIKFPJHFKLO != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(HGOEIKKKHLJ);
		}
		IBOBJLMOLDB.WriteTo(PIDKCNDGKEF, AIADCIKLEAC);
		OBNDPEMCCLF.WriteTo(PIDKCNDGKEF, OIGLOJBOAOD);
		if (JAOCMFAIFJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JAOCMFAIFJD);
		}
		if (MPLCMADFFKM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(MPLCMADFFKM);
		}
		if (CPEHHNCNLEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(CPEHHNCNLEC);
		}
		NNELCPCNHKN.WriteTo(PIDKCNDGKEF, MPLHCAIIBJK);
		MGMMPFICFLK.WriteTo(PIDKCNDGKEF, GLPCLPAJOCI);
		if (FIHDHBAOFOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(FIHDHBAOFOG);
		}
		FGMOFAOMKNF.WriteTo(PIDKCNDGKEF, NHFLLCKMHIJ);
		HEAFKHHILDC.WriteTo(PIDKCNDGKEF, IIEDCDOHBMG);
		CAJABAPKJLJ.WriteTo(PIDKCNDGKEF, AOAKFFEIJIM);
		KOGAGLINMGF.WriteTo(PIDKCNDGKEF, COPIMLMCHAD);
		JGONLFGKABA.WriteTo(PIDKCNDGKEF, HPHBNCPJIDC);
	}

	[DebuggerNonUserCode]
	public EPEBLDJKHPH Clone()
	{
		return new EPEBLDJKHPH(this);
	}

	[DebuggerNonUserCode]
	public EPEBLDJKHPH()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (OOJLOAJKAPJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KOIMMNKCGEE);
		}
		if (MHEOFPKFHEI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MHEOFPKFHEI);
		}
		if (DCBNKLMBKLN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CCLGEJPLJPO);
		}
		if (DIKFPJHFKLO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HGOEIKKKHLJ);
		}
		num += IBOBJLMOLDB.CalculateSize(AIADCIKLEAC);
		num += OBNDPEMCCLF.CalculateSize(OIGLOJBOAOD);
		if (JAOCMFAIFJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAOCMFAIFJD);
		}
		if (MPLCMADFFKM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MPLCMADFFKM);
		}
		if (CPEHHNCNLEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPEHHNCNLEC);
		}
		num += NNELCPCNHKN.CalculateSize(MPLHCAIIBJK);
		num += MGMMPFICFLK.CalculateSize(GLPCLPAJOCI);
		if (FIHDHBAOFOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FIHDHBAOFOG);
		}
		num += FGMOFAOMKNF.CalculateSize(NHFLLCKMHIJ);
		num += HEAFKHHILDC.CalculateSize(IIEDCDOHBMG);
		num += CAJABAPKJLJ.CalculateSize(AOAKFFEIJIM);
		num += KOGAGLINMGF.CalculateSize(COPIMLMCHAD);
		return num + JGONLFGKABA.CalculateSize(HPHBNCPJIDC);
	}

	[DebuggerNonUserCode]
	public EPEBLDJKHPH(EPEBLDJKHPH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		KOIMMNKCGEE = ((FAGMGGJEEDO.OOJLOAJKAPJ != null) ? FAGMGGJEEDO.KOIMMNKCGEE.Clone() : null);
		CMDGFFPBJKP = FAGMGGJEEDO.CMDGFFPBJKP;
		CCLGEJPLJPO = ((FAGMGGJEEDO.DCBNKLMBKLN != null) ? FAGMGGJEEDO.CCLGEJPLJPO.Clone() : null);
		HGOEIKKKHLJ = ((FAGMGGJEEDO.DIKFPJHFKLO != null) ? FAGMGGJEEDO.HGOEIKKKHLJ.Clone() : null);
		IBOBJLMOLDB = FAGMGGJEEDO.IBOBJLMOLDB.Clone();
		OBNDPEMCCLF = FAGMGGJEEDO.OBNDPEMCCLF.Clone();
		BJENCJABIBN = FAGMGGJEEDO.BJENCJABIBN;
		PBDLMMFNGDG = FAGMGGJEEDO.PBDLMMFNGDG;
		AHIOIIBJLPN = FAGMGGJEEDO.AHIOIIBJLPN;
		NNELCPCNHKN = FAGMGGJEEDO.NNELCPCNHKN.Clone();
		MGMMPFICFLK = FAGMGGJEEDO.MGMMPFICFLK.Clone();
		DFEHHJHGBPP = FAGMGGJEEDO.DFEHHJHGBPP;
		FGMOFAOMKNF = FAGMGGJEEDO.FGMOFAOMKNF.Clone();
		HEAFKHHILDC = FAGMGGJEEDO.HEAFKHHILDC.Clone();
		CAJABAPKJLJ = FAGMGGJEEDO.CAJABAPKJLJ.Clone();
		KOGAGLINMGF = FAGMGGJEEDO.KOGAGLINMGF.Clone();
		JGONLFGKABA = FAGMGGJEEDO.JGONLFGKABA.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (OOJLOAJKAPJ != null)
		{
			num ^= KOIMMNKCGEE.GetHashCode();
		}
		if (MHEOFPKFHEI.Length != 0)
		{
			num ^= MHEOFPKFHEI.GetHashCode();
		}
		if (DCBNKLMBKLN != null)
		{
			num ^= CCLGEJPLJPO.GetHashCode();
		}
		if (DIKFPJHFKLO != null)
		{
			num ^= HGOEIKKKHLJ.GetHashCode();
		}
		num ^= IBOBJLMOLDB.GetHashCode();
		num ^= LLGIOONMIEI.GetHashCode();
		if (JAOCMFAIFJD != 0)
		{
			num ^= JAOCMFAIFJD.GetHashCode();
		}
		if (MPLCMADFFKM.Length != 0)
		{
			num ^= MPLCMADFFKM.GetHashCode();
		}
		if (CPEHHNCNLEC != 0)
		{
			num ^= CPEHHNCNLEC.GetHashCode();
		}
		num ^= DHJOBBELELA.GetHashCode();
		num ^= HFFPNADAEEK.GetHashCode();
		if (FIHDHBAOFOG != 0)
		{
			num ^= FIHDHBAOFOG.GetHashCode();
		}
		num ^= FGMOFAOMKNF.GetHashCode();
		num ^= HEAFKHHILDC.GetHashCode();
		num ^= CAJABAPKJLJ.GetHashCode();
		num ^= KOGAGLINMGF.GetHashCode();
		return num ^ JGONLFGKABA.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EPEBLDJKHPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.OOJLOAJKAPJ != null)
		{
			if (OOJLOAJKAPJ == null)
			{
				OOJLOAJKAPJ = new JPKBLHJDOAI();
			}
			KOIMMNKCGEE.MergeFrom(FAGMGGJEEDO.KOIMMNKCGEE);
		}
		if (FAGMGGJEEDO.MHEOFPKFHEI.Length != 0)
		{
			MHEOFPKFHEI = FAGMGGJEEDO.MHEOFPKFHEI;
		}
		if (FAGMGGJEEDO.DCBNKLMBKLN != null)
		{
			if (DCBNKLMBKLN == null)
			{
				DCBNKLMBKLN = new JPKBLHJDOAI();
			}
			CCLGEJPLJPO.MergeFrom(FAGMGGJEEDO.CCLGEJPLJPO);
		}
		if (FAGMGGJEEDO.DIKFPJHFKLO != null)
		{
			if (DIKFPJHFKLO == null)
			{
				DIKFPJHFKLO = new JPKBLHJDOAI();
			}
			HGOEIKKKHLJ.MergeFrom(FAGMGGJEEDO.HGOEIKKKHLJ);
		}
		IBOBJLMOLDB.Add(FAGMGGJEEDO.IBOBJLMOLDB);
		OBNDPEMCCLF.Add(FAGMGGJEEDO.OBNDPEMCCLF);
		if (FAGMGGJEEDO.JAOCMFAIFJD != 0)
		{
			JAOCMFAIFJD = FAGMGGJEEDO.JAOCMFAIFJD;
		}
		if (FAGMGGJEEDO.MPLCMADFFKM.Length != 0)
		{
			MPLCMADFFKM = FAGMGGJEEDO.MPLCMADFFKM;
		}
		if (FAGMGGJEEDO.CPEHHNCNLEC != 0)
		{
			CPEHHNCNLEC = FAGMGGJEEDO.CPEHHNCNLEC;
		}
		NNELCPCNHKN.Add(FAGMGGJEEDO.NNELCPCNHKN);
		MGMMPFICFLK.Add(FAGMGGJEEDO.MGMMPFICFLK);
		if (FAGMGGJEEDO.FIHDHBAOFOG != 0)
		{
			FIHDHBAOFOG = FAGMGGJEEDO.FIHDHBAOFOG;
		}
		FGMOFAOMKNF.Add(FAGMGGJEEDO.FGMOFAOMKNF);
		HEAFKHHILDC.Add(FAGMGGJEEDO.HEAFKHHILDC);
		CAJABAPKJLJ.Add(FAGMGGJEEDO.CAJABAPKJLJ);
		KOGAGLINMGF.Add(FAGMGGJEEDO.KOGAGLINMGF);
		JGONLFGKABA.Add(FAGMGGJEEDO.JGONLFGKABA);
	}
}
