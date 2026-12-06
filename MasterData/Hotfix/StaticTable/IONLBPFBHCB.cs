using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IONLBPFBHCB : FNJFJGIKAEC, IMessage<IONLBPFBHCB>, IMessage, IEquatable<IONLBPFBHCB>, IDeepCloneable<IONLBPFBHCB>
{
	private static readonly MessageParser<IONLBPFBHCB> MMNJJHHIGGP = new MessageParser<IONLBPFBHCB>(() => new IONLBPFBHCB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ALLFMMKEGPC = 4;

	private long OLGJPOIBPMM;

	public const int PGMKJJLIDKN = 5;

	private long NCMKPEIOGBH;

	public const int HBGOFNHFGNK = 6;

	private string IJLNFFBALJC = "";

	public const int MJKOOOBKBDP = 7;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int KHLNEPBEFOI = 8;

	private JPKBLHJDOAI ENAMGGPIJLA;

	public const int HKIJJBNDHKO = 9;

	private string AFAGGBHAJIO = "";

	public const int HCLLKDMIALL = 10;

	private string LGFKGBCOFNK = "";

	public const int EPOFGGKLEOG = 11;

	private string AHIFCLBMMEB = "";

	public const int KHJLDEGMBPK = 12;

	private uint NONADLJIBJH;

	public const int KCOBCHPFOPB = 13;

	private uint POJKNBEDEFL;

	public const int MBJLBOIMBOD = 14;

	private uint DHGCKBCCPDD;

	public const int KPKNHBOFNKJ = 15;

	private static readonly FieldCodec<uint> MDGGMFNOPBC = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> ICBMAKDANBF = new RepeatedField<uint>();

	public const int PPOJOEMNOMB = 16;

	private string PIBIOACILCL = "";

	public const int NEGFBDAJMKO = 17;

	private string IDMNJJFKIMN = "";

	public const int GFLCMICMJEE = 18;

	private uint OGNNCPEGBLK;

	public const int CCBOBJKIHAN = 19;

	private uint HMELEGPDAPJ;

	[DebuggerNonUserCode]
	public static MessageParser<IONLBPFBHCB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityListReflection.Descriptor.MessageTypes.get_Item(0);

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
	public long INGKKACELNO
	{
		get
		{
			return OLGJPOIBPMM;
		}
		set
		{
			OLGJPOIBPMM = value;
		}
	}

	[DebuggerNonUserCode]
	public long ONICPOLHFEP
	{
		get
		{
			return NCMKPEIOGBH;
		}
		set
		{
			NCMKPEIOGBH = value;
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
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BKAHAMONNIH
	{
		get
		{
			return ENAMGGPIJLA;
		}
		set
		{
			ENAMGGPIJLA = value;
		}
	}

	[DebuggerNonUserCode]
	public string AENOJIHDIHG
	{
		get
		{
			return AFAGGBHAJIO;
		}
		set
		{
			AFAGGBHAJIO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DCKHJEPAPOG
	{
		get
		{
			return LGFKGBCOFNK;
		}
		set
		{
			LGFKGBCOFNK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CIJCPACCDMD
	{
		get
		{
			return AHIFCLBMMEB;
		}
		set
		{
			AHIFCLBMMEB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IPGIKIGDEIP
	{
		get
		{
			return POJKNBEDEFL;
		}
		set
		{
			POJKNBEDEFL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KHIJMKPBOGI
	{
		get
		{
			return DHGCKBCCPDD;
		}
		set
		{
			DHGCKBCCPDD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JJJJFNFNCAI => ICBMAKDANBF;

	[DebuggerNonUserCode]
	public string DGPOLLCHIAI
	{
		get
		{
			return PIBIOACILCL;
		}
		set
		{
			PIBIOACILCL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OJFMFJLEDPN
	{
		get
		{
			return IDMNJJFKIMN;
		}
		set
		{
			IDMNJJFKIMN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NDDMKBJGGBJ
	{
		get
		{
			return OGNNCPEGBLK;
		}
		set
		{
			OGNNCPEGBLK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PGFBCNEONGP
	{
		get
		{
			return HMELEGPDAPJ;
		}
		set
		{
			HMELEGPDAPJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public long PJGLDKEOBNI => INGKKACELNO;

	public long DPNEGCDHJHI => ONICPOLHFEP;

	public string HJANMMINPGN => GPCAEFFCAME;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public JPKBLHJDOAI ENJJKNKAPML => BKAHAMONNIH;

	public string IPKGNOECFHL => AENOJIHDIHG;

	public string BJCLDOAMCNB => DCKHJEPAPOG;

	public string BIHHIMKLKGC => CIJCPACCDMD;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public uint HBMLFNDPLMN => IPGIKIGDEIP;

	public uint JJKCHAGBLND => KHIJMKPBOGI;

	public RepeatedField<uint> FJOHFBDLKDH => JJJJFNFNCAI;

	public string NEFPHCKAMHC => DGPOLLCHIAI;

	public string IMIEEMKCOIF => OJFMFJLEDPN;

	public uint DODMIIGFGOI => NDDMKBJGGBJ;

	public uint BDOACHPHOKE => PGFBCNEONGP;

	[DebuggerNonUserCode]
	public void MergeFrom(IONLBPFBHCB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.INGKKACELNO != 0L)
		{
			INGKKACELNO = FAGMGGJEEDO.INGKKACELNO;
		}
		if (FAGMGGJEEDO.ONICPOLHFEP != 0L)
		{
			ONICPOLHFEP = FAGMGGJEEDO.ONICPOLHFEP;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.ENAMGGPIJLA != null)
		{
			if (ENAMGGPIJLA == null)
			{
				ENAMGGPIJLA = new JPKBLHJDOAI();
			}
			BKAHAMONNIH.MergeFrom(FAGMGGJEEDO.BKAHAMONNIH);
		}
		if (FAGMGGJEEDO.AENOJIHDIHG.Length != 0)
		{
			AENOJIHDIHG = FAGMGGJEEDO.AENOJIHDIHG;
		}
		if (FAGMGGJEEDO.DCKHJEPAPOG.Length != 0)
		{
			DCKHJEPAPOG = FAGMGGJEEDO.DCKHJEPAPOG;
		}
		if (FAGMGGJEEDO.CIJCPACCDMD.Length != 0)
		{
			CIJCPACCDMD = FAGMGGJEEDO.CIJCPACCDMD;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.IPGIKIGDEIP != 0)
		{
			IPGIKIGDEIP = FAGMGGJEEDO.IPGIKIGDEIP;
		}
		if (FAGMGGJEEDO.KHIJMKPBOGI != 0)
		{
			KHIJMKPBOGI = FAGMGGJEEDO.KHIJMKPBOGI;
		}
		ICBMAKDANBF.Add(FAGMGGJEEDO.ICBMAKDANBF);
		if (FAGMGGJEEDO.DGPOLLCHIAI.Length != 0)
		{
			DGPOLLCHIAI = FAGMGGJEEDO.DGPOLLCHIAI;
		}
		if (FAGMGGJEEDO.OJFMFJLEDPN.Length != 0)
		{
			OJFMFJLEDPN = FAGMGGJEEDO.OJFMFJLEDPN;
		}
		if (FAGMGGJEEDO.NDDMKBJGGBJ != 0)
		{
			NDDMKBJGGBJ = FAGMGGJEEDO.NDDMKBJGGBJ;
		}
		if (FAGMGGJEEDO.PGFBCNEONGP != 0)
		{
			PGFBCNEONGP = FAGMGGJEEDO.PGFBCNEONGP;
		}
	}

	[DebuggerNonUserCode]
	public IONLBPFBHCB Clone()
	{
		return new IONLBPFBHCB(this);
	}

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
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 32u:
				INGKKACELNO = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				ONICPOLHFEP = NJLELAOLJLP.ReadInt64();
				break;
			case 50u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 66u:
				if (ENAMGGPIJLA == null)
				{
					ENAMGGPIJLA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ENAMGGPIJLA);
				break;
			case 74u:
				AENOJIHDIHG = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				DCKHJEPAPOG = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				CIJCPACCDMD = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				IPGIKIGDEIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				KHIJMKPBOGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
			case 122u:
				ICBMAKDANBF.AddEntriesFrom(NJLELAOLJLP, MDGGMFNOPBC);
				break;
			case 130u:
				DGPOLLCHIAI = NJLELAOLJLP.ReadString();
				break;
			case 138u:
				OJFMFJLEDPN = NJLELAOLJLP.ReadString();
				break;
			case 144u:
				NDDMKBJGGBJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				PGFBCNEONGP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IONLBPFBHCB(IONLBPFBHCB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OLGJPOIBPMM = FAGMGGJEEDO.OLGJPOIBPMM;
		NCMKPEIOGBH = FAGMGGJEEDO.NCMKPEIOGBH;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		BKAHAMONNIH = ((FAGMGGJEEDO.ENAMGGPIJLA != null) ? FAGMGGJEEDO.BKAHAMONNIH.Clone() : null);
		AFAGGBHAJIO = FAGMGGJEEDO.AFAGGBHAJIO;
		LGFKGBCOFNK = FAGMGGJEEDO.LGFKGBCOFNK;
		AHIFCLBMMEB = FAGMGGJEEDO.AHIFCLBMMEB;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		POJKNBEDEFL = FAGMGGJEEDO.POJKNBEDEFL;
		DHGCKBCCPDD = FAGMGGJEEDO.DHGCKBCCPDD;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF.Clone();
		PIBIOACILCL = FAGMGGJEEDO.PIBIOACILCL;
		IDMNJJFKIMN = FAGMGGJEEDO.IDMNJJFKIMN;
		OGNNCPEGBLK = FAGMGGJEEDO.OGNNCPEGBLK;
		HMELEGPDAPJ = FAGMGGJEEDO.HMELEGPDAPJ;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (INGKKACELNO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(INGKKACELNO);
		}
		if (ONICPOLHFEP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ONICPOLHFEP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (ENAMGGPIJLA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BKAHAMONNIH);
		}
		if (AENOJIHDIHG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AENOJIHDIHG);
		}
		if (DCKHJEPAPOG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DCKHJEPAPOG);
		}
		if (CIJCPACCDMD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CIJCPACCDMD);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (IPGIKIGDEIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPGIKIGDEIP);
		}
		if (KHIJMKPBOGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHIJMKPBOGI);
		}
		num += ICBMAKDANBF.CalculateSize(MDGGMFNOPBC);
		if (DGPOLLCHIAI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DGPOLLCHIAI);
		}
		if (OJFMFJLEDPN.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(OJFMFJLEDPN);
		}
		if (NDDMKBJGGBJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NDDMKBJGGBJ);
		}
		if (PGFBCNEONGP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PGFBCNEONGP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IONLBPFBHCB);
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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (INGKKACELNO != 0L)
		{
			num ^= INGKKACELNO.GetHashCode();
		}
		if (ONICPOLHFEP != 0L)
		{
			num ^= ONICPOLHFEP.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (ENAMGGPIJLA != null)
		{
			num ^= BKAHAMONNIH.GetHashCode();
		}
		if (AENOJIHDIHG.Length != 0)
		{
			num ^= AENOJIHDIHG.GetHashCode();
		}
		if (DCKHJEPAPOG.Length != 0)
		{
			num ^= DCKHJEPAPOG.GetHashCode();
		}
		if (CIJCPACCDMD.Length != 0)
		{
			num ^= CIJCPACCDMD.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (IPGIKIGDEIP != 0)
		{
			num ^= IPGIKIGDEIP.GetHashCode();
		}
		if (KHIJMKPBOGI != 0)
		{
			num ^= KHIJMKPBOGI.GetHashCode();
		}
		num ^= ICBMAKDANBF.GetHashCode();
		if (DGPOLLCHIAI.Length != 0)
		{
			num ^= DGPOLLCHIAI.GetHashCode();
		}
		if (OJFMFJLEDPN.Length != 0)
		{
			num ^= OJFMFJLEDPN.GetHashCode();
		}
		if (NDDMKBJGGBJ != 0)
		{
			num ^= NDDMKBJGGBJ.GetHashCode();
		}
		if (PGFBCNEONGP != 0)
		{
			num ^= PGFBCNEONGP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (INGKKACELNO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(INGKKACELNO);
		}
		if (ONICPOLHFEP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(ONICPOLHFEP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (ENAMGGPIJLA != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(BKAHAMONNIH);
		}
		if (AENOJIHDIHG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(AENOJIHDIHG);
		}
		if (DCKHJEPAPOG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(DCKHJEPAPOG);
		}
		if (CIJCPACCDMD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(CIJCPACCDMD);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (IPGIKIGDEIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(IPGIKIGDEIP);
		}
		if (KHIJMKPBOGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(KHIJMKPBOGI);
		}
		ICBMAKDANBF.WriteTo(PIDKCNDGKEF, MDGGMFNOPBC);
		if (DGPOLLCHIAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(DGPOLLCHIAI);
		}
		if (OJFMFJLEDPN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(OJFMFJLEDPN);
		}
		if (NDDMKBJGGBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(NDDMKBJGGBJ);
		}
		if (PGFBCNEONGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(PGFBCNEONGP);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IONLBPFBHCB FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (INGKKACELNO != FAGMGGJEEDO.INGKKACELNO)
		{
			return false;
		}
		if (ONICPOLHFEP != FAGMGGJEEDO.ONICPOLHFEP)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (!object.Equals(BKAHAMONNIH, FAGMGGJEEDO.BKAHAMONNIH))
		{
			return false;
		}
		if (AENOJIHDIHG != FAGMGGJEEDO.AENOJIHDIHG)
		{
			return false;
		}
		if (DCKHJEPAPOG != FAGMGGJEEDO.DCKHJEPAPOG)
		{
			return false;
		}
		if (CIJCPACCDMD != FAGMGGJEEDO.CIJCPACCDMD)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (IPGIKIGDEIP != FAGMGGJEEDO.IPGIKIGDEIP)
		{
			return false;
		}
		if (KHIJMKPBOGI != FAGMGGJEEDO.KHIJMKPBOGI)
		{
			return false;
		}
		if (!ICBMAKDANBF.Equals(FAGMGGJEEDO.ICBMAKDANBF))
		{
			return false;
		}
		if (DGPOLLCHIAI != FAGMGGJEEDO.DGPOLLCHIAI)
		{
			return false;
		}
		if (OJFMFJLEDPN != FAGMGGJEEDO.OJFMFJLEDPN)
		{
			return false;
		}
		if (NDDMKBJGGBJ != FAGMGGJEEDO.NDDMKBJGGBJ)
		{
			return false;
		}
		if (PGFBCNEONGP != FAGMGGJEEDO.PGFBCNEONGP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IONLBPFBHCB()
	{
	}
}
