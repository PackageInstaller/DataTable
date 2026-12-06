using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GBGABBAFHEK : FNJFJGIKAEC, IMessage<GBGABBAFHEK>, IMessage, IEquatable<GBGABBAFHEK>, IDeepCloneable<GBGABBAFHEK>
{
	private static readonly MessageParser<GBGABBAFHEK> MMNJJHHIGGP = new MessageParser<GBGABBAFHEK>(() => new GBGABBAFHEK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int NEFNFDJALIN = 5;

	private string KJPNKEBDNPE = "";

	public const int MBKDANLEPDK = 6;

	private uint GCMIOPOCHGH;

	public const int HFKBONBPDPO = 7;

	private uint DDNGNOBDDKD;

	public const int GGKFBHKANLA = 8;

	private uint ANIGEPFCIAD;

	public const int LCNFBILMEFM = 9;

	private static readonly FieldCodec<uint> MLBHICCOHAD = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> DFBJBAOKIKK = new RepeatedField<uint>();

	public const int POJBEMAJKLG = 10;

	private static readonly MapField<uint, uint>.Codec LPLGBGMAOCD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> GLIHLOALILF = new MapField<uint, uint>();

	public const int KCGNHHNOHCP = 11;

	private static readonly MapField<uint, uint>.Codec KKAFGKIMCOO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 90u);

	private readonly MapField<uint, uint> DBFPFCEBMKK = new MapField<uint, uint>();

	public const int OECCBMLCOCC = 12;

	private uint GFLNEHECNCD;

	public const int HCPALBPKEBK = 13;

	private uint JDLPGPBPABO;

	public const int GCDPNIAGFDI = 14;

	private uint OFPHJABODPE;

	public const int EPBPIDGGIEO = 15;

	private uint LNGEEMIIHLE;

	public const int MCPOLCKKPDN = 16;

	private uint KEMDCICHNPK;

	public const int ANNCADMMDPL = 17;

	private static readonly FieldCodec<uint> MNJLHFDMPGK = FieldCodec.ForUInt32(138u);

	private readonly RepeatedField<uint> PHDGFKOHKOA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GBGABBAFHEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarPointTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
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
	public string IENFAKKIPEM
	{
		get
		{
			return KJPNKEBDNPE;
		}
		set
		{
			KJPNKEBDNPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BDBNGBKKCDP
	{
		get
		{
			return DDNGNOBDDKD;
		}
		set
		{
			DDNGNOBDDKD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> EPBECEHDMKI => DFBJBAOKIKK;

	[DebuggerNonUserCode]
	public MapField<uint, uint> ENMDHOAFGID => GLIHLOALILF;

	[DebuggerNonUserCode]
	public MapField<uint, uint> EECBBJOOFAC => DBFPFCEBMKK;

	[DebuggerNonUserCode]
	public uint DDJEMGJKOEJ
	{
		get
		{
			return GFLNEHECNCD;
		}
		set
		{
			GFLNEHECNCD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMDOIKFEDDI
	{
		get
		{
			return JDLPGPBPABO;
		}
		set
		{
			JDLPGPBPABO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JBDFGNDGHGC
	{
		get
		{
			return LNGEEMIIHLE;
		}
		set
		{
			LNGEEMIIHLE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KHFMNGKDEIO
	{
		get
		{
			return KEMDCICHNPK;
		}
		set
		{
			KEMDCICHNPK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FBJGDKNNOHC => PHDGFKOHKOA;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string GMMOMGEMNBG => IENFAKKIPEM;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint NBALEHGAIMO => BDBNGBKKCDP;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public RepeatedField<uint> LOPPJMCIFOJ => EPBECEHDMKI;

	public MapField<uint, uint> IEKDPLGJJDA => ENMDHOAFGID;

	public MapField<uint, uint> KLBPMFNKIEI => EECBBJOOFAC;

	public uint LGDLFDMCEME => DDJEMGJKOEJ;

	public uint OPJCIJGPBFD => OMDOIKFEDDI;

	public uint DHFDLIIJLKP => BCOCAKLHABK;

	public uint EKAIBKCKGGJ => JBDFGNDGHGC;

	public uint NPKGPBKEKMF => KHFMNGKDEIO;

	public RepeatedField<uint> OGHALHHDJCG => FBJGDKNNOHC;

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
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				IENFAKKIPEM = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				BDBNGBKKCDP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				DFBJBAOKIKK.AddEntriesFrom(NJLELAOLJLP, MLBHICCOHAD);
				break;
			case 82u:
				GLIHLOALILF.AddEntriesFrom(NJLELAOLJLP, LPLGBGMAOCD);
				break;
			case 90u:
				DBFPFCEBMKK.AddEntriesFrom(NJLELAOLJLP, KKAFGKIMCOO);
				break;
			case 96u:
				DDJEMGJKOEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				OMDOIKFEDDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				BCOCAKLHABK = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				JBDFGNDGHGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				KHFMNGKDEIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
			case 138u:
				PHDGFKOHKOA.AddEntriesFrom(NJLELAOLJLP, MNJLHFDMPGK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GBGABBAFHEK FAGMGGJEEDO)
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
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (IENFAKKIPEM != FAGMGGJEEDO.IENFAKKIPEM)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (BDBNGBKKCDP != FAGMGGJEEDO.BDBNGBKKCDP)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!DFBJBAOKIKK.Equals(FAGMGGJEEDO.DFBJBAOKIKK))
		{
			return false;
		}
		if (!ENMDHOAFGID.Equals(FAGMGGJEEDO.ENMDHOAFGID))
		{
			return false;
		}
		if (!EECBBJOOFAC.Equals(FAGMGGJEEDO.EECBBJOOFAC))
		{
			return false;
		}
		if (DDJEMGJKOEJ != FAGMGGJEEDO.DDJEMGJKOEJ)
		{
			return false;
		}
		if (OMDOIKFEDDI != FAGMGGJEEDO.OMDOIKFEDDI)
		{
			return false;
		}
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		if (JBDFGNDGHGC != FAGMGGJEEDO.JBDFGNDGHGC)
		{
			return false;
		}
		if (KHFMNGKDEIO != FAGMGGJEEDO.KHFMNGKDEIO)
		{
			return false;
		}
		if (!PHDGFKOHKOA.Equals(FAGMGGJEEDO.PHDGFKOHKOA))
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
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num ^= IENFAKKIPEM.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BDBNGBKKCDP != 0)
		{
			num ^= BDBNGBKKCDP.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		num ^= DFBJBAOKIKK.GetHashCode();
		num ^= ENMDHOAFGID.GetHashCode();
		num ^= EECBBJOOFAC.GetHashCode();
		if (DDJEMGJKOEJ != 0)
		{
			num ^= DDJEMGJKOEJ.GetHashCode();
		}
		if (OMDOIKFEDDI != 0)
		{
			num ^= OMDOIKFEDDI.GetHashCode();
		}
		if (BCOCAKLHABK != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		if (JBDFGNDGHGC != 0)
		{
			num ^= JBDFGNDGHGC.GetHashCode();
		}
		if (KHFMNGKDEIO != 0)
		{
			num ^= KHFMNGKDEIO.GetHashCode();
		}
		return num ^ PHDGFKOHKOA.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GBGABBAFHEK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBGABBAFHEK);
	}

	[DebuggerNonUserCode]
	public GBGABBAFHEK Clone()
	{
		return new GBGABBAFHEK(this);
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
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IENFAKKIPEM);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (BDBNGBKKCDP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDBNGBKKCDP);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		num += DFBJBAOKIKK.CalculateSize(MLBHICCOHAD);
		num += GLIHLOALILF.CalculateSize(LPLGBGMAOCD);
		num += DBFPFCEBMKK.CalculateSize(KKAFGKIMCOO);
		if (DDJEMGJKOEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDJEMGJKOEJ);
		}
		if (OMDOIKFEDDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMDOIKFEDDI);
		}
		if (BCOCAKLHABK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCOCAKLHABK);
		}
		if (JBDFGNDGHGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBDFGNDGHGC);
		}
		if (KHFMNGKDEIO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KHFMNGKDEIO);
		}
		return num + PHDGFKOHKOA.CalculateSize(MNJLHFDMPGK);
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
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(IENFAKKIPEM);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (BDBNGBKKCDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BDBNGBKKCDP);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		DFBJBAOKIKK.WriteTo(PIDKCNDGKEF, MLBHICCOHAD);
		GLIHLOALILF.WriteTo(PIDKCNDGKEF, LPLGBGMAOCD);
		DBFPFCEBMKK.WriteTo(PIDKCNDGKEF, KKAFGKIMCOO);
		if (DDJEMGJKOEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(DDJEMGJKOEJ);
		}
		if (OMDOIKFEDDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(OMDOIKFEDDI);
		}
		if (BCOCAKLHABK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(BCOCAKLHABK);
		}
		if (JBDFGNDGHGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(JBDFGNDGHGC);
		}
		if (KHFMNGKDEIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(KHFMNGKDEIO);
		}
		PHDGFKOHKOA.WriteTo(PIDKCNDGKEF, MNJLHFDMPGK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GBGABBAFHEK FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.IENFAKKIPEM.Length != 0)
		{
			IENFAKKIPEM = FAGMGGJEEDO.IENFAKKIPEM;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.BDBNGBKKCDP != 0)
		{
			BDBNGBKKCDP = FAGMGGJEEDO.BDBNGBKKCDP;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		DFBJBAOKIKK.Add(FAGMGGJEEDO.DFBJBAOKIKK);
		GLIHLOALILF.Add(FAGMGGJEEDO.GLIHLOALILF);
		DBFPFCEBMKK.Add(FAGMGGJEEDO.DBFPFCEBMKK);
		if (FAGMGGJEEDO.DDJEMGJKOEJ != 0)
		{
			DDJEMGJKOEJ = FAGMGGJEEDO.DDJEMGJKOEJ;
		}
		if (FAGMGGJEEDO.OMDOIKFEDDI != 0)
		{
			OMDOIKFEDDI = FAGMGGJEEDO.OMDOIKFEDDI;
		}
		if (FAGMGGJEEDO.BCOCAKLHABK != 0)
		{
			BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
		}
		if (FAGMGGJEEDO.JBDFGNDGHGC != 0)
		{
			JBDFGNDGHGC = FAGMGGJEEDO.JBDFGNDGHGC;
		}
		if (FAGMGGJEEDO.KHFMNGKDEIO != 0)
		{
			KHFMNGKDEIO = FAGMGGJEEDO.KHFMNGKDEIO;
		}
		PHDGFKOHKOA.Add(FAGMGGJEEDO.PHDGFKOHKOA);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GBGABBAFHEK(GBGABBAFHEK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		KJPNKEBDNPE = FAGMGGJEEDO.KJPNKEBDNPE;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		DDNGNOBDDKD = FAGMGGJEEDO.DDNGNOBDDKD;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		DFBJBAOKIKK = FAGMGGJEEDO.DFBJBAOKIKK.Clone();
		GLIHLOALILF = FAGMGGJEEDO.GLIHLOALILF.Clone();
		DBFPFCEBMKK = FAGMGGJEEDO.DBFPFCEBMKK.Clone();
		GFLNEHECNCD = FAGMGGJEEDO.GFLNEHECNCD;
		JDLPGPBPABO = FAGMGGJEEDO.JDLPGPBPABO;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		LNGEEMIIHLE = FAGMGGJEEDO.LNGEEMIIHLE;
		KEMDCICHNPK = FAGMGGJEEDO.KEMDCICHNPK;
		PHDGFKOHKOA = FAGMGGJEEDO.PHDGFKOHKOA.Clone();
	}
}
