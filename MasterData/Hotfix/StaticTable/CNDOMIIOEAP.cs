using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CNDOMIIOEAP : FNJFJGIKAEC, IMessage<CNDOMIIOEAP>, IMessage, IEquatable<CNDOMIIOEAP>, IDeepCloneable<CNDOMIIOEAP>
{
	private static readonly MessageParser<CNDOMIIOEAP> MMNJJHHIGGP = new MessageParser<CNDOMIIOEAP>(() => new CNDOMIIOEAP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OFADHNBDPJG = 2;

	private uint JNICIMIGKBB;

	public const int GGOECJMOCLC = 3;

	private string BIEBIKNGKIC = "";

	public const int ECKECIBJHCI = 4;

	private uint BJDMHGMOCKL;

	public const int OKBMBGDGEBG = 5;

	private uint FFDEMHFDIDE;

	public const int KILCHKOENDB = 6;

	private uint DGMFFAPLPKA;

	public const int LOBPAPFCOFE = 7;

	private uint COHNNKGDBCM;

	public const int KMGBMKGPPMF = 8;

	private uint DDKDHJMMAPL;

	public const int EMKNAOMPNFH = 9;

	private uint FCEDFFOHJMJ;

	public const int BIAOBCNDMGM = 10;

	private uint MKMEFLOCOJA;

	public const int LKBJIOKHGDL = 11;

	private uint FEAGPJOMFEL;

	[DebuggerNonUserCode]
	public static MessageParser<CNDOMIIOEAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InvitationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LGBMOCKHPPK
	{
		get
		{
			return JNICIMIGKBB;
		}
		set
		{
			JNICIMIGKBB = value;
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
	public uint FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HDEPLCOHLKM
	{
		get
		{
			return FFDEMHFDIDE;
		}
		set
		{
			FFDEMHFDIDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PGLEMOPJHMP
	{
		get
		{
			return DGMFFAPLPKA;
		}
		set
		{
			DGMFFAPLPKA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BFEEGEHDIKM
	{
		get
		{
			return COHNNKGDBCM;
		}
		set
		{
			COHNNKGDBCM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CJOJECKHIDL
	{
		get
		{
			return DDKDHJMMAPL;
		}
		set
		{
			DDKDHJMMAPL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PDEOKKEIGPC
	{
		get
		{
			return FCEDFFOHJMJ;
		}
		set
		{
			FCEDFFOHJMJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AMNBAGNKNPB
	{
		get
		{
			return MKMEFLOCOJA;
		}
		set
		{
			MKMEFLOCOJA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OHNMMOEDKCL
	{
		get
		{
			return FEAGPJOMFEL;
		}
		set
		{
			FEAGPJOMFEL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FOGDIBMDJPB => LGBMOCKHPPK;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public uint LMPKNNDBFFF => FJGEBJEBPJG;

	public uint CJLDFLGBEMG => HDEPLCOHLKM;

	public uint NKJBBEONPOC => PGLEMOPJHMP;

	public uint ANBNHIFPCDG => BFEEGEHDIKM;

	public uint MMNHIIDFMIO => CJOJECKHIDL;

	public uint PEOOOPCIBKM => PDEOKKEIGPC;

	public uint LGKEHJFEBDN => AMNBAGNKNPB;

	public uint OPMAKEOAIPD => OHNMMOEDKCL;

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
				LGBMOCKHPPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				FJGEBJEBPJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HDEPLCOHLKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PGLEMOPJHMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				BFEEGEHDIKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CJOJECKHIDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				PDEOKKEIGPC = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				AMNBAGNKNPB = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				OHNMMOEDKCL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNDOMIIOEAP);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LGBMOCKHPPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LGBMOCKHPPK);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (FJGEBJEBPJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FJGEBJEBPJG);
		}
		if (HDEPLCOHLKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HDEPLCOHLKM);
		}
		if (PGLEMOPJHMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PGLEMOPJHMP);
		}
		if (BFEEGEHDIKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BFEEGEHDIKM);
		}
		if (CJOJECKHIDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CJOJECKHIDL);
		}
		if (PDEOKKEIGPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(PDEOKKEIGPC);
		}
		if (AMNBAGNKNPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(AMNBAGNKNPB);
		}
		if (OHNMMOEDKCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(OHNMMOEDKCL);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNDOMIIOEAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LGBMOCKHPPK != 0)
			{
				LGBMOCKHPPK = FAGMGGJEEDO.LGBMOCKHPPK;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.FJGEBJEBPJG != 0)
			{
				FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
			}
			if (FAGMGGJEEDO.HDEPLCOHLKM != 0)
			{
				HDEPLCOHLKM = FAGMGGJEEDO.HDEPLCOHLKM;
			}
			if (FAGMGGJEEDO.PGLEMOPJHMP != 0)
			{
				PGLEMOPJHMP = FAGMGGJEEDO.PGLEMOPJHMP;
			}
			if (FAGMGGJEEDO.BFEEGEHDIKM != 0)
			{
				BFEEGEHDIKM = FAGMGGJEEDO.BFEEGEHDIKM;
			}
			if (FAGMGGJEEDO.CJOJECKHIDL != 0)
			{
				CJOJECKHIDL = FAGMGGJEEDO.CJOJECKHIDL;
			}
			if (FAGMGGJEEDO.PDEOKKEIGPC != 0)
			{
				PDEOKKEIGPC = FAGMGGJEEDO.PDEOKKEIGPC;
			}
			if (FAGMGGJEEDO.AMNBAGNKNPB != 0)
			{
				AMNBAGNKNPB = FAGMGGJEEDO.AMNBAGNKNPB;
			}
			if (FAGMGGJEEDO.OHNMMOEDKCL != 0)
			{
				OHNMMOEDKCL = FAGMGGJEEDO.OHNMMOEDKCL;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CNDOMIIOEAP FAGMGGJEEDO)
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
		if (LGBMOCKHPPK != FAGMGGJEEDO.LGBMOCKHPPK)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		if (HDEPLCOHLKM != FAGMGGJEEDO.HDEPLCOHLKM)
		{
			return false;
		}
		if (PGLEMOPJHMP != FAGMGGJEEDO.PGLEMOPJHMP)
		{
			return false;
		}
		if (BFEEGEHDIKM != FAGMGGJEEDO.BFEEGEHDIKM)
		{
			return false;
		}
		if (CJOJECKHIDL != FAGMGGJEEDO.CJOJECKHIDL)
		{
			return false;
		}
		if (PDEOKKEIGPC != FAGMGGJEEDO.PDEOKKEIGPC)
		{
			return false;
		}
		if (AMNBAGNKNPB != FAGMGGJEEDO.AMNBAGNKNPB)
		{
			return false;
		}
		if (OHNMMOEDKCL != FAGMGGJEEDO.OHNMMOEDKCL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public CNDOMIIOEAP Clone()
	{
		return new CNDOMIIOEAP(this);
	}

	[DebuggerNonUserCode]
	public CNDOMIIOEAP()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LGBMOCKHPPK != 0)
		{
			num ^= LGBMOCKHPPK.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (FJGEBJEBPJG != 0)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		if (HDEPLCOHLKM != 0)
		{
			num ^= HDEPLCOHLKM.GetHashCode();
		}
		if (PGLEMOPJHMP != 0)
		{
			num ^= PGLEMOPJHMP.GetHashCode();
		}
		if (BFEEGEHDIKM != 0)
		{
			num ^= BFEEGEHDIKM.GetHashCode();
		}
		if (CJOJECKHIDL != 0)
		{
			num ^= CJOJECKHIDL.GetHashCode();
		}
		if (PDEOKKEIGPC != 0)
		{
			num ^= PDEOKKEIGPC.GetHashCode();
		}
		if (AMNBAGNKNPB != 0)
		{
			num ^= AMNBAGNKNPB.GetHashCode();
		}
		if (OHNMMOEDKCL != 0)
		{
			num ^= OHNMMOEDKCL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LGBMOCKHPPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LGBMOCKHPPK);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (FJGEBJEBPJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJGEBJEBPJG);
		}
		if (HDEPLCOHLKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDEPLCOHLKM);
		}
		if (PGLEMOPJHMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGLEMOPJHMP);
		}
		if (BFEEGEHDIKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BFEEGEHDIKM);
		}
		if (CJOJECKHIDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CJOJECKHIDL);
		}
		if (PDEOKKEIGPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PDEOKKEIGPC);
		}
		if (AMNBAGNKNPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMNBAGNKNPB);
		}
		if (OHNMMOEDKCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHNMMOEDKCL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CNDOMIIOEAP(CNDOMIIOEAP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JNICIMIGKBB = FAGMGGJEEDO.JNICIMIGKBB;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		FFDEMHFDIDE = FAGMGGJEEDO.FFDEMHFDIDE;
		DGMFFAPLPKA = FAGMGGJEEDO.DGMFFAPLPKA;
		COHNNKGDBCM = FAGMGGJEEDO.COHNNKGDBCM;
		DDKDHJMMAPL = FAGMGGJEEDO.DDKDHJMMAPL;
		FCEDFFOHJMJ = FAGMGGJEEDO.FCEDFFOHJMJ;
		MKMEFLOCOJA = FAGMGGJEEDO.MKMEFLOCOJA;
		FEAGPJOMFEL = FAGMGGJEEDO.FEAGPJOMFEL;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
