using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DNAENOMKKCH : FNJFJGIKAEC, IMessage<DNAENOMKKCH>, IMessage, IEquatable<DNAENOMKKCH>, IDeepCloneable<DNAENOMKKCH>
{
	private static readonly MessageParser<DNAENOMKKCH> MMNJJHHIGGP = new MessageParser<DNAENOMKKCH>(() => new DNAENOMKKCH());

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int PGDLIJDNDLH = 2;

	private uint NEBIKDFLBLC;

	public const int OBIJNEEFBCA = 3;

	private uint JOOMKMPGJND;

	public const int FDKHLMIMDFN = 4;

	private uint KNMOEHPGIFE;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int PPBGEAJIHPI = 6;

	private static readonly FieldCodec<uint> MDJBKOKPOLP = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> AGAAMJFANEK = new RepeatedField<uint>();

	public const int INKLHNEKGJF = 7;

	private int OJLBHDPDCIH;

	public const int GFKJOOKNJKC = 8;

	private string EDLANABCKCD = "";

	public const int GHBKFLNEAFE = 9;

	private string NIIGJMDKPII = "";

	public const int EPCLFLKDIKC = 10;

	private string OFAOGBFIHJJ = "";

	public const int FJNGLDIDGDO = 11;

	private uint IKDHPLHOPJL;

	public const int KOEJFPILIKN = 12;

	private uint JJGGLONDCBP;

	public const int CIHHEBMIMAN = 13;

	private uint MOPLCCJGFIO;

	[DebuggerNonUserCode]
	public static MessageParser<DNAENOMKKCH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AuditionStageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LOJILHMOOMC
	{
		get
		{
			return NEBIKDFLBLC;
		}
		set
		{
			NEBIKDFLBLC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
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
	public RepeatedField<uint> PLIAKHMANGH => AGAAMJFANEK;

	[DebuggerNonUserCode]
	public int DGDHLPECLNN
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
	public string NGNAMNGMGKE
	{
		get
		{
			return EDLANABCKCD;
		}
		set
		{
			EDLANABCKCD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FCCMDPEEAPL
	{
		get
		{
			return NIIGJMDKPII;
		}
		set
		{
			NIIGJMDKPII = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LBCGGMIOFAI
	{
		get
		{
			return OFAOGBFIHJJ;
		}
		set
		{
			OFAOGBFIHJJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IECJNDKOMGI
	{
		get
		{
			return IKDHPLHOPJL;
		}
		set
		{
			IKDHPLHOPJL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HCPPLFGBBAK
	{
		get
		{
			return JJGGLONDCBP;
		}
		set
		{
			JJGGLONDCBP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LONGGHLNLAA
	{
		get
		{
			return MOPLCCJGFIO;
		}
		set
		{
			MOPLCCJGFIO = value;
		}
	}

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint ONHBCDADION => LOJILHMOOMC;

	public uint AONOBFFFPFK => EAFGFACGJOP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<uint> IDECMBCPBOA => PLIAKHMANGH;

	public int AKAHFJHHCML => DGDHLPECLNN;

	public string MHKCDFLPPKK => NGNAMNGMGKE;

	public string OIFCMKHAPIE => FCCMDPEEAPL;

	public string PLEGHBGMCCG => LBCGGMIOFAI;

	public uint IOBBMONFGLN => IECJNDKOMGI;

	public uint PANOPKMGCCI => HCPPLFGBBAK;

	public uint KHBGCNEHCKJ => LONGGHLNLAA;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DNAENOMKKCH Clone()
	{
		return new DNAENOMKKCH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (LOJILHMOOMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LOJILHMOOMC);
		}
		if (EAFGFACGJOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EAFGFACGJOP);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		AGAAMJFANEK.WriteTo(PIDKCNDGKEF, MDJBKOKPOLP);
		if (DGDHLPECLNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(DGDHLPECLNN);
		}
		if (NGNAMNGMGKE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(NGNAMNGMGKE);
		}
		if (FCCMDPEEAPL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(FCCMDPEEAPL);
		}
		if (LBCGGMIOFAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(LBCGGMIOFAI);
		}
		if (IECJNDKOMGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(IECJNDKOMGI);
		}
		if (HCPPLFGBBAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(HCPPLFGBBAK);
		}
		if (LONGGHLNLAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(LONGGHLNLAA);
		}
	}

	[DebuggerNonUserCode]
	public DNAENOMKKCH(DNAENOMKKCH FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		NEBIKDFLBLC = FAGMGGJEEDO.NEBIKDFLBLC;
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		AGAAMJFANEK = FAGMGGJEEDO.AGAAMJFANEK.Clone();
		OJLBHDPDCIH = FAGMGGJEEDO.OJLBHDPDCIH;
		EDLANABCKCD = FAGMGGJEEDO.EDLANABCKCD;
		NIIGJMDKPII = FAGMGGJEEDO.NIIGJMDKPII;
		OFAOGBFIHJJ = FAGMGGJEEDO.OFAOGBFIHJJ;
		IKDHPLHOPJL = FAGMGGJEEDO.IKDHPLHOPJL;
		JJGGLONDCBP = FAGMGGJEEDO.JJGGLONDCBP;
		MOPLCCJGFIO = FAGMGGJEEDO.MOPLCCJGFIO;
	}

	public override long GetID()
	{
		return GICFPAGICGE;
	}

	[DebuggerNonUserCode]
	public bool Equals(DNAENOMKKCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (LOJILHMOOMC != FAGMGGJEEDO.LOJILHMOOMC)
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!AGAAMJFANEK.Equals(FAGMGGJEEDO.AGAAMJFANEK))
		{
			return false;
		}
		if (DGDHLPECLNN != FAGMGGJEEDO.DGDHLPECLNN)
		{
			return false;
		}
		if (NGNAMNGMGKE != FAGMGGJEEDO.NGNAMNGMGKE)
		{
			return false;
		}
		if (FCCMDPEEAPL != FAGMGGJEEDO.FCCMDPEEAPL)
		{
			return false;
		}
		if (LBCGGMIOFAI != FAGMGGJEEDO.LBCGGMIOFAI)
		{
			return false;
		}
		if (IECJNDKOMGI != FAGMGGJEEDO.IECJNDKOMGI)
		{
			return false;
		}
		if (HCPPLFGBBAK != FAGMGGJEEDO.HCPPLFGBBAK)
		{
			return false;
		}
		if (LONGGHLNLAA != FAGMGGJEEDO.LONGGHLNLAA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (LOJILHMOOMC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LOJILHMOOMC);
		}
		if (EAFGFACGJOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAFGFACGJOP);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		num += AGAAMJFANEK.CalculateSize(MDJBKOKPOLP);
		if (DGDHLPECLNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DGDHLPECLNN);
		}
		if (NGNAMNGMGKE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NGNAMNGMGKE);
		}
		if (FCCMDPEEAPL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FCCMDPEEAPL);
		}
		if (LBCGGMIOFAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LBCGGMIOFAI);
		}
		if (IECJNDKOMGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IECJNDKOMGI);
		}
		if (HCPPLFGBBAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HCPPLFGBBAK);
		}
		if (LONGGHLNLAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LONGGHLNLAA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DNAENOMKKCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.LOJILHMOOMC != 0)
		{
			LOJILHMOOMC = FAGMGGJEEDO.LOJILHMOOMC;
		}
		if (FAGMGGJEEDO.EAFGFACGJOP != 0)
		{
			EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		AGAAMJFANEK.Add(FAGMGGJEEDO.AGAAMJFANEK);
		if (FAGMGGJEEDO.DGDHLPECLNN != 0)
		{
			DGDHLPECLNN = FAGMGGJEEDO.DGDHLPECLNN;
		}
		if (FAGMGGJEEDO.NGNAMNGMGKE.Length != 0)
		{
			NGNAMNGMGKE = FAGMGGJEEDO.NGNAMNGMGKE;
		}
		if (FAGMGGJEEDO.FCCMDPEEAPL.Length != 0)
		{
			FCCMDPEEAPL = FAGMGGJEEDO.FCCMDPEEAPL;
		}
		if (FAGMGGJEEDO.LBCGGMIOFAI.Length != 0)
		{
			LBCGGMIOFAI = FAGMGGJEEDO.LBCGGMIOFAI;
		}
		if (FAGMGGJEEDO.IECJNDKOMGI != 0)
		{
			IECJNDKOMGI = FAGMGGJEEDO.IECJNDKOMGI;
		}
		if (FAGMGGJEEDO.HCPPLFGBBAK != 0)
		{
			HCPPLFGBBAK = FAGMGGJEEDO.HCPPLFGBBAK;
		}
		if (FAGMGGJEEDO.LONGGHLNLAA != 0)
		{
			LONGGHLNLAA = FAGMGGJEEDO.LONGGHLNLAA;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNAENOMKKCH);
	}

	[DebuggerNonUserCode]
	public DNAENOMKKCH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (LOJILHMOOMC != 0)
		{
			num ^= LOJILHMOOMC.GetHashCode();
		}
		if (EAFGFACGJOP != 0)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= AGAAMJFANEK.GetHashCode();
		if (DGDHLPECLNN != 0)
		{
			num ^= DGDHLPECLNN.GetHashCode();
		}
		if (NGNAMNGMGKE.Length != 0)
		{
			num ^= NGNAMNGMGKE.GetHashCode();
		}
		if (FCCMDPEEAPL.Length != 0)
		{
			num ^= FCCMDPEEAPL.GetHashCode();
		}
		if (LBCGGMIOFAI.Length != 0)
		{
			num ^= LBCGGMIOFAI.GetHashCode();
		}
		if (IECJNDKOMGI != 0)
		{
			num ^= IECJNDKOMGI.GetHashCode();
		}
		if (HCPPLFGBBAK != 0)
		{
			num ^= HCPPLFGBBAK.GetHashCode();
		}
		if (LONGGHLNLAA != 0)
		{
			num ^= LONGGHLNLAA.GetHashCode();
		}
		return num;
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LOJILHMOOMC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EAFGFACGJOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 48u:
			case 50u:
				AGAAMJFANEK.AddEntriesFrom(NJLELAOLJLP, MDJBKOKPOLP);
				break;
			case 56u:
				DGDHLPECLNN = NJLELAOLJLP.ReadInt32();
				break;
			case 66u:
				NGNAMNGMGKE = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				FCCMDPEEAPL = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				LBCGGMIOFAI = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				IECJNDKOMGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				HCPPLFGBBAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				LONGGHLNLAA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
