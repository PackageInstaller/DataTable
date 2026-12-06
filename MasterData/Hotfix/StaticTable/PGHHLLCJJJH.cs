using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PGHHLLCJJJH : FNJFJGIKAEC, IMessage<PGHHLLCJJJH>, IMessage, IEquatable<PGHHLLCJJJH>, IDeepCloneable<PGHHLLCJJJH>
{
	private static readonly MessageParser<PGHHLLCJJJH> MMNJJHHIGGP = new MessageParser<PGHHLLCJJJH>(() => new PGHHLLCJJJH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 3;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int HFOEIADPFPG = 4;

	private string DBNFABEGFGN = "";

	public const int BFFELCGFJJH = 5;

	private string KIIJDINCHPE = "";

	public const int AEDKMPELGIA = 6;

	private static readonly MapField<uint, string>.Codec NEENGKGOBLE = new MapField<uint, string>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForString(18u), 50u);

	private readonly MapField<uint, string> DJNNBJNLGCJ = new MapField<uint, string>();

	public const int OBGOBIAOCGC = 7;

	private uint DLKPCPLCCGM;

	public const int KEPIOODAHCG = 8;

	private uint JHEPIDBNELK;

	public const int GCFJPLNBDID = 9;

	private static readonly FieldCodec<uint> DONGJNIINLM = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> MKKDBLEIKIF = new RepeatedField<uint>();

	public const int KOODDEPJDEM = 10;

	private uint ADJEOJFFKPB;

	public const int DOEJNINOEAA = 11;

	private uint NAMKMBKNAJE;

	public const int INKLHNEKGJF = 12;

	private uint OJLBHDPDCIH;

	public const int BGOMFAIJMEA = 13;

	private uint HDBDLAJGABM;

	public const int PAEKIGJDCKP = 14;

	private uint AHDBIJENIDO;

	public const int ODOMCHAAOOH = 15;

	private uint ANAKIKOABPD;

	public const int CPFLENHNDOM = 16;

	private static readonly FieldCodec<uint> LDDDLAFJALC = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> DAOJEODKBHE = new RepeatedField<uint>();

	public const int OOAMAJOGANI = 17;

	private string MOFOHCBKKOB = "";

	public const int GAJEOBHHKKF = 18;

	private string JGPNKJKLKDA = "";

	public const int PCAJHBBLFFC = 19;

	private string HLMECCGOJFJ = "";

	public const int ADJBPFMOIBG = 20;

	private uint GKINFPBIHFL;

	[DebuggerNonUserCode]
	public static MessageParser<PGHHLLCJJJH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPartyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OAHHPBPBHIC
	{
		get
		{
			return DBNFABEGFGN;
		}
		set
		{
			DBNFABEGFGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JHBHBAINNCP
	{
		get
		{
			return KIIJDINCHPE;
		}
		set
		{
			KIIJDINCHPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, string> FOAHKIPMAFM => DJNNBJNLGCJ;

	[DebuggerNonUserCode]
	public uint NGGNBCMPAHC
	{
		get
		{
			return DLKPCPLCCGM;
		}
		set
		{
			DLKPCPLCCGM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KFONHAGKEMM
	{
		get
		{
			return JHEPIDBNELK;
		}
		set
		{
			JHEPIDBNELK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ODNCPBIPDNK => MKKDBLEIKIF;

	[DebuggerNonUserCode]
	public uint EADNNFNFOLH
	{
		get
		{
			return ADJEOJFFKPB;
		}
		set
		{
			ADJEOJFFKPB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KBGGNOBOFFE
	{
		get
		{
			return NAMKMBKNAJE;
		}
		set
		{
			NAMKMBKNAJE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DGDHLPECLNN
	{
		get
		{
			return OJLBHDPDCIH;
		}
		set
		{
			OJLBHDPDCIH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KMKLNPFKCGJ
	{
		get
		{
			return HDBDLAJGABM;
		}
		set
		{
			HDBDLAJGABM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFFANBPOHJN
	{
		get
		{
			return AHDBIJENIDO;
		}
		set
		{
			AHDBIJENIDO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEOGOEGIOGD
	{
		get
		{
			return ANAKIKOABPD;
		}
		set
		{
			ANAKIKOABPD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KIAKHBJJPAP => DAOJEODKBHE;

	[DebuggerNonUserCode]
	public string LKLHCPGINHP
	{
		get
		{
			return MOFOHCBKKOB;
		}
		set
		{
			MOFOHCBKKOB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AJGGEMOIKHO
	{
		get
		{
			return JGPNKJKLKDA;
		}
		set
		{
			JGPNKJKLKDA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DCMNMPCPEFH
	{
		get
		{
			return HLMECCGOJFJ;
		}
		set
		{
			HLMECCGOJFJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BNDEJBEBNNH
	{
		get
		{
			return GKINFPBIHFL;
		}
		set
		{
			GKINFPBIHFL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public string KOEOHACHIOF => OAHHPBPBHIC;

	public string DJHKCIMONGH => JHBHBAINNCP;

	public MapField<uint, string> NJDNNCLCLDD => FOAHKIPMAFM;

	public uint MILDAHJLCEO => NGGNBCMPAHC;

	public uint HBAMABIFEIL => KFONHAGKEMM;

	public RepeatedField<uint> MHPJKALLJHA => ODNCPBIPDNK;

	public uint LEAELIFHDEE => EADNNFNFOLH;

	public uint IKBJMEFIFAN => KBGGNOBOFFE;

	public uint AKAHFJHHCML => DGDHLPECLNN;

	public uint OFDEJPEODKG => KMKLNPFKCGJ;

	public uint LINDEKJLODC => HFFANBPOHJN;

	public uint DKLEGBBCFDO => IEOGOEGIOGD;

	public RepeatedField<uint> EOHAPEACFNA => KIAKHBJJPAP;

	public string MJAIBEPKPJB => LKLHCPGINHP;

	public string FPLOIOMFLBJ => AJGGEMOIKHO;

	public string KHKKMFEKMCP => DCMNMPCPEFH;

	public uint OBEPKIONOOC => BNDEJBEBNNH;

	[DebuggerNonUserCode]
	public PGHHLLCJJJH()
	{
	}

	[DebuggerNonUserCode]
	public PGHHLLCJJJH Clone()
	{
		return new PGHHLLCJJJH(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PGHHLLCJJJH FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.OAHHPBPBHIC.Length != 0)
		{
			OAHHPBPBHIC = FAGMGGJEEDO.OAHHPBPBHIC;
		}
		if (FAGMGGJEEDO.JHBHBAINNCP.Length != 0)
		{
			JHBHBAINNCP = FAGMGGJEEDO.JHBHBAINNCP;
		}
		DJNNBJNLGCJ.Add(FAGMGGJEEDO.DJNNBJNLGCJ);
		if (FAGMGGJEEDO.NGGNBCMPAHC != 0)
		{
			NGGNBCMPAHC = FAGMGGJEEDO.NGGNBCMPAHC;
		}
		if (FAGMGGJEEDO.KFONHAGKEMM != 0)
		{
			KFONHAGKEMM = FAGMGGJEEDO.KFONHAGKEMM;
		}
		MKKDBLEIKIF.Add(FAGMGGJEEDO.MKKDBLEIKIF);
		if (FAGMGGJEEDO.EADNNFNFOLH != 0)
		{
			EADNNFNFOLH = FAGMGGJEEDO.EADNNFNFOLH;
		}
		if (FAGMGGJEEDO.KBGGNOBOFFE != 0)
		{
			KBGGNOBOFFE = FAGMGGJEEDO.KBGGNOBOFFE;
		}
		if (FAGMGGJEEDO.DGDHLPECLNN != 0)
		{
			DGDHLPECLNN = FAGMGGJEEDO.DGDHLPECLNN;
		}
		if (FAGMGGJEEDO.KMKLNPFKCGJ != 0)
		{
			KMKLNPFKCGJ = FAGMGGJEEDO.KMKLNPFKCGJ;
		}
		if (FAGMGGJEEDO.HFFANBPOHJN != 0)
		{
			HFFANBPOHJN = FAGMGGJEEDO.HFFANBPOHJN;
		}
		if (FAGMGGJEEDO.IEOGOEGIOGD != 0)
		{
			IEOGOEGIOGD = FAGMGGJEEDO.IEOGOEGIOGD;
		}
		DAOJEODKBHE.Add(FAGMGGJEEDO.DAOJEODKBHE);
		if (FAGMGGJEEDO.LKLHCPGINHP.Length != 0)
		{
			LKLHCPGINHP = FAGMGGJEEDO.LKLHCPGINHP;
		}
		if (FAGMGGJEEDO.AJGGEMOIKHO.Length != 0)
		{
			AJGGEMOIKHO = FAGMGGJEEDO.AJGGEMOIKHO;
		}
		if (FAGMGGJEEDO.DCMNMPCPEFH.Length != 0)
		{
			DCMNMPCPEFH = FAGMGGJEEDO.DCMNMPCPEFH;
		}
		if (FAGMGGJEEDO.BNDEJBEBNNH != 0)
		{
			BNDEJBEBNNH = FAGMGGJEEDO.BNDEJBEBNNH;
		}
	}

	[DebuggerNonUserCode]
	public PGHHLLCJJJH(PGHHLLCJJJH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		DBNFABEGFGN = FAGMGGJEEDO.DBNFABEGFGN;
		KIIJDINCHPE = FAGMGGJEEDO.KIIJDINCHPE;
		DJNNBJNLGCJ = FAGMGGJEEDO.DJNNBJNLGCJ.Clone();
		DLKPCPLCCGM = FAGMGGJEEDO.DLKPCPLCCGM;
		JHEPIDBNELK = FAGMGGJEEDO.JHEPIDBNELK;
		MKKDBLEIKIF = FAGMGGJEEDO.MKKDBLEIKIF.Clone();
		ADJEOJFFKPB = FAGMGGJEEDO.ADJEOJFFKPB;
		NAMKMBKNAJE = FAGMGGJEEDO.NAMKMBKNAJE;
		OJLBHDPDCIH = FAGMGGJEEDO.OJLBHDPDCIH;
		HDBDLAJGABM = FAGMGGJEEDO.HDBDLAJGABM;
		AHDBIJENIDO = FAGMGGJEEDO.AHDBIJENIDO;
		ANAKIKOABPD = FAGMGGJEEDO.ANAKIKOABPD;
		DAOJEODKBHE = FAGMGGJEEDO.DAOJEODKBHE.Clone();
		MOFOHCBKKOB = FAGMGGJEEDO.MOFOHCBKKOB;
		JGPNKJKLKDA = FAGMGGJEEDO.JGPNKJKLKDA;
		HLMECCGOJFJ = FAGMGGJEEDO.HLMECCGOJFJ;
		GKINFPBIHFL = FAGMGGJEEDO.GKINFPBIHFL;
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
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OAHHPBPBHIC);
		}
		if (JHBHBAINNCP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JHBHBAINNCP);
		}
		DJNNBJNLGCJ.WriteTo(PIDKCNDGKEF, NEENGKGOBLE);
		if (NGGNBCMPAHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NGGNBCMPAHC);
		}
		if (KFONHAGKEMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KFONHAGKEMM);
		}
		MKKDBLEIKIF.WriteTo(PIDKCNDGKEF, DONGJNIINLM);
		if (EADNNFNFOLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(EADNNFNFOLH);
		}
		if (KBGGNOBOFFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(KBGGNOBOFFE);
		}
		if (DGDHLPECLNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(DGDHLPECLNN);
		}
		if (KMKLNPFKCGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(KMKLNPFKCGJ);
		}
		if (HFFANBPOHJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(HFFANBPOHJN);
		}
		if (IEOGOEGIOGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(IEOGOEGIOGD);
		}
		DAOJEODKBHE.WriteTo(PIDKCNDGKEF, LDDDLAFJALC);
		if (LKLHCPGINHP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(LKLHCPGINHP);
		}
		if (AJGGEMOIKHO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(AJGGEMOIKHO);
		}
		if (DCMNMPCPEFH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteString(DCMNMPCPEFH);
		}
		if (BNDEJBEBNNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(BNDEJBEBNNH);
		}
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 34u:
				OAHHPBPBHIC = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				JHBHBAINNCP = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				DJNNBJNLGCJ.AddEntriesFrom(NJLELAOLJLP, NEENGKGOBLE);
				break;
			case 56u:
				NGGNBCMPAHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				KFONHAGKEMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				MKKDBLEIKIF.AddEntriesFrom(NJLELAOLJLP, DONGJNIINLM);
				break;
			case 80u:
				EADNNFNFOLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				KBGGNOBOFFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				DGDHLPECLNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				KMKLNPFKCGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				HFFANBPOHJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				IEOGOEGIOGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
			case 130u:
				DAOJEODKBHE.AddEntriesFrom(NJLELAOLJLP, LDDDLAFJALC);
				break;
			case 138u:
				LKLHCPGINHP = NJLELAOLJLP.ReadString();
				break;
			case 146u:
				AJGGEMOIKHO = NJLELAOLJLP.ReadString();
				break;
			case 154u:
				DCMNMPCPEFH = NJLELAOLJLP.ReadString();
				break;
			case 160u:
				BNDEJBEBNNH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OAHHPBPBHIC);
		}
		if (JHBHBAINNCP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JHBHBAINNCP);
		}
		num += DJNNBJNLGCJ.CalculateSize(NEENGKGOBLE);
		if (NGGNBCMPAHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGGNBCMPAHC);
		}
		if (KFONHAGKEMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KFONHAGKEMM);
		}
		num += MKKDBLEIKIF.CalculateSize(DONGJNIINLM);
		if (EADNNFNFOLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EADNNFNFOLH);
		}
		if (KBGGNOBOFFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KBGGNOBOFFE);
		}
		if (DGDHLPECLNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGDHLPECLNN);
		}
		if (KMKLNPFKCGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMKLNPFKCGJ);
		}
		if (HFFANBPOHJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFFANBPOHJN);
		}
		if (IEOGOEGIOGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEOGOEGIOGD);
		}
		num += DAOJEODKBHE.CalculateSize(LDDDLAFJALC);
		if (LKLHCPGINHP.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(LKLHCPGINHP);
		}
		if (AJGGEMOIKHO.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AJGGEMOIKHO);
		}
		if (DCMNMPCPEFH.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DCMNMPCPEFH);
		}
		if (BNDEJBEBNNH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BNDEJBEBNNH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGHHLLCJJJH);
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
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			num ^= OAHHPBPBHIC.GetHashCode();
		}
		if (JHBHBAINNCP.Length != 0)
		{
			num ^= JHBHBAINNCP.GetHashCode();
		}
		num ^= FOAHKIPMAFM.GetHashCode();
		if (NGGNBCMPAHC != 0)
		{
			num ^= NGGNBCMPAHC.GetHashCode();
		}
		if (KFONHAGKEMM != 0)
		{
			num ^= KFONHAGKEMM.GetHashCode();
		}
		num ^= MKKDBLEIKIF.GetHashCode();
		if (EADNNFNFOLH != 0)
		{
			num ^= EADNNFNFOLH.GetHashCode();
		}
		if (KBGGNOBOFFE != 0)
		{
			num ^= KBGGNOBOFFE.GetHashCode();
		}
		if (DGDHLPECLNN != 0)
		{
			num ^= DGDHLPECLNN.GetHashCode();
		}
		if (KMKLNPFKCGJ != 0)
		{
			num ^= KMKLNPFKCGJ.GetHashCode();
		}
		if (HFFANBPOHJN != 0)
		{
			num ^= HFFANBPOHJN.GetHashCode();
		}
		if (IEOGOEGIOGD != 0)
		{
			num ^= IEOGOEGIOGD.GetHashCode();
		}
		num ^= DAOJEODKBHE.GetHashCode();
		if (LKLHCPGINHP.Length != 0)
		{
			num ^= LKLHCPGINHP.GetHashCode();
		}
		if (AJGGEMOIKHO.Length != 0)
		{
			num ^= AJGGEMOIKHO.GetHashCode();
		}
		if (DCMNMPCPEFH.Length != 0)
		{
			num ^= DCMNMPCPEFH.GetHashCode();
		}
		if (BNDEJBEBNNH != 0)
		{
			num ^= BNDEJBEBNNH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PGHHLLCJJJH FAGMGGJEEDO)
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
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (OAHHPBPBHIC != FAGMGGJEEDO.OAHHPBPBHIC)
		{
			return false;
		}
		if (JHBHBAINNCP != FAGMGGJEEDO.JHBHBAINNCP)
		{
			return false;
		}
		if (!FOAHKIPMAFM.Equals(FAGMGGJEEDO.FOAHKIPMAFM))
		{
			return false;
		}
		if (NGGNBCMPAHC != FAGMGGJEEDO.NGGNBCMPAHC)
		{
			return false;
		}
		if (KFONHAGKEMM != FAGMGGJEEDO.KFONHAGKEMM)
		{
			return false;
		}
		if (!MKKDBLEIKIF.Equals(FAGMGGJEEDO.MKKDBLEIKIF))
		{
			return false;
		}
		if (EADNNFNFOLH != FAGMGGJEEDO.EADNNFNFOLH)
		{
			return false;
		}
		if (KBGGNOBOFFE != FAGMGGJEEDO.KBGGNOBOFFE)
		{
			return false;
		}
		if (DGDHLPECLNN != FAGMGGJEEDO.DGDHLPECLNN)
		{
			return false;
		}
		if (KMKLNPFKCGJ != FAGMGGJEEDO.KMKLNPFKCGJ)
		{
			return false;
		}
		if (HFFANBPOHJN != FAGMGGJEEDO.HFFANBPOHJN)
		{
			return false;
		}
		if (IEOGOEGIOGD != FAGMGGJEEDO.IEOGOEGIOGD)
		{
			return false;
		}
		if (!DAOJEODKBHE.Equals(FAGMGGJEEDO.DAOJEODKBHE))
		{
			return false;
		}
		if (LKLHCPGINHP != FAGMGGJEEDO.LKLHCPGINHP)
		{
			return false;
		}
		if (AJGGEMOIKHO != FAGMGGJEEDO.AJGGEMOIKHO)
		{
			return false;
		}
		if (DCMNMPCPEFH != FAGMGGJEEDO.DCMNMPCPEFH)
		{
			return false;
		}
		if (BNDEJBEBNNH != FAGMGGJEEDO.BNDEJBEBNNH)
		{
			return false;
		}
		return true;
	}
}
