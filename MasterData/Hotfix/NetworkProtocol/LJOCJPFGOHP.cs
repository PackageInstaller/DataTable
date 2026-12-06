using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LJOCJPFGOHP : IMessage<LJOCJPFGOHP>, IMessage, IEquatable<LJOCJPFGOHP>, IDeepCloneable<LJOCJPFGOHP>, IBufferMessage
{
	public enum FGMFACLMDNO
	{
		None = 0,
		Player = 2,
		Product = 3,
		Level = 4,
		Activity = 5,
		Time = 6,
		Number = 7,
		Store = 8,
		StoreDesc = 9,
		WorldBossRank = 11,
		WorldBossGun = 12,
		WorldBossGunRank = 13,
		EndlessTowerRank = 14
	}

	private static readonly MessageParser<LJOCJPFGOHP> MMNJJHHIGGP = new MessageParser<LJOCJPFGOHP>(() => new LJOCJPFGOHP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PFCIBKOOFAB = 1;

	private uint CAAEGJDDJPP;

	public const int NOFOOCMELHL = 2;

	public const int AKCPNPLAHEI = 3;

	public const int GGKFBHKANLA = 4;

	public const int NPJACPKEOBM = 5;

	public const int ECKECIBJHCI = 6;

	public const int NMEJHFOEFIG = 7;

	public const int JJKDANJPDPL = 8;

	public const int HFHGGLKOHHM = 9;

	public const int ENGEKKIGHCD = 11;

	public const int PBLKLPJPMAN = 12;

	public const int MFNEOMNCMCN = 13;

	public const int AKOGOGGDGHB = 14;

	private object HCBJODBMHIK;

	private FGMFACLMDNO NOAPHPOPBCF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LJOCJPFGOHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MailReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ENIKHDDOFPL
	{
		get
		{
			return CAAEGJDDJPP;
		}
		set
		{
			CAAEGJDDJPP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KHCFDNJJHLG NEPGIDBICHN
	{
		get
		{
			if (NOAPHPOPBCF != FGMFACLMDNO.Player)
			{
				return null;
			}
			return (KHCFDNJJHLG)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? FGMFACLMDNO.Player : FGMFACLMDNO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJNMCLEBACG NGOFOILKMMH
	{
		get
		{
			if (NOAPHPOPBCF != FGMFACLMDNO.Product)
			{
				return null;
			}
			return (BJNMCLEBACG)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? FGMFACLMDNO.Product : FGMFACLMDNO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NEIEJHINLGF CBLHHMLLKCE
	{
		get
		{
			if (NOAPHPOPBCF != FGMFACLMDNO.Level)
			{
				return null;
			}
			return (NEIEJHINLGF)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? FGMFACLMDNO.Level : FGMFACLMDNO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNKEJDAMNJI JEDGIMGJCPF
	{
		get
		{
			if (NOAPHPOPBCF != FGMFACLMDNO.Activity)
			{
				return null;
			}
			return (HNKEJDAMNJI)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? FGMFACLMDNO.Activity : FGMFACLMDNO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AGOPKFCAICB FJGEBJEBPJG
	{
		get
		{
			if (NOAPHPOPBCF != FGMFACLMDNO.Time)
			{
				return null;
			}
			return (AGOPKFCAICB)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? FGMFACLMDNO.Time : FGMFACLMDNO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NBDLCDEIHLK PCHJHNEAPGG
	{
		get
		{
			if (NOAPHPOPBCF != FGMFACLMDNO.Number)
			{
				return null;
			}
			return (NBDLCDEIHLK)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? FGMFACLMDNO.Number : FGMFACLMDNO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NNNBBHECDPD AOMCNIGLHCH
	{
		get
		{
			if (NOAPHPOPBCF != FGMFACLMDNO.Store)
			{
				return null;
			}
			return (NNNBBHECDPD)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? FGMFACLMDNO.Store : FGMFACLMDNO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PCLAGDKMJGI ILCPLOBEBAO
	{
		get
		{
			if (NOAPHPOPBCF != FGMFACLMDNO.StoreDesc)
			{
				return null;
			}
			return (PCLAGDKMJGI)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? FGMFACLMDNO.StoreDesc : FGMFACLMDNO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EMJMJCFGMJI FBKKAOGNIKF
	{
		get
		{
			if (NOAPHPOPBCF != FGMFACLMDNO.WorldBossRank)
			{
				return null;
			}
			return (EMJMJCFGMJI)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? FGMFACLMDNO.WorldBossRank : FGMFACLMDNO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CCMNIHPFNDF IDDDIIGPMJD
	{
		get
		{
			if (NOAPHPOPBCF != FGMFACLMDNO.WorldBossGun)
			{
				return null;
			}
			return (CCMNIHPFNDF)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? FGMFACLMDNO.WorldBossGun : FGMFACLMDNO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMKJOMIOOBL LHFACBJPFCK
	{
		get
		{
			if (NOAPHPOPBCF != FGMFACLMDNO.WorldBossGunRank)
			{
				return null;
			}
			return (NMKJOMIOOBL)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? FGMFACLMDNO.WorldBossGunRank : FGMFACLMDNO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PODMEDKDDPD JHONGOEEMCL
	{
		get
		{
			if (NOAPHPOPBCF != FGMFACLMDNO.EndlessTowerRank)
			{
				return null;
			}
			return (PODMEDKDDPD)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? FGMFACLMDNO.EndlessTowerRank : FGMFACLMDNO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGMFACLMDNO LGIKIKHMCCN => NOAPHPOPBCF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJOCJPFGOHP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJOCJPFGOHP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJOCJPFGOHP(LJOCJPFGOHP FAGMGGJEEDO)
		: this()
	{
		CAAEGJDDJPP = FAGMGGJEEDO.CAAEGJDDJPP;
		switch (FAGMGGJEEDO.LGIKIKHMCCN)
		{
		case FGMFACLMDNO.Player:
			NEPGIDBICHN = FAGMGGJEEDO.NEPGIDBICHN.Clone();
			break;
		case FGMFACLMDNO.Product:
			NGOFOILKMMH = FAGMGGJEEDO.NGOFOILKMMH.Clone();
			break;
		case FGMFACLMDNO.Level:
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE.Clone();
			break;
		case FGMFACLMDNO.Activity:
			JEDGIMGJCPF = FAGMGGJEEDO.JEDGIMGJCPF.Clone();
			break;
		case FGMFACLMDNO.Time:
			FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG.Clone();
			break;
		case FGMFACLMDNO.Number:
			PCHJHNEAPGG = FAGMGGJEEDO.PCHJHNEAPGG.Clone();
			break;
		case FGMFACLMDNO.Store:
			AOMCNIGLHCH = FAGMGGJEEDO.AOMCNIGLHCH.Clone();
			break;
		case FGMFACLMDNO.StoreDesc:
			ILCPLOBEBAO = FAGMGGJEEDO.ILCPLOBEBAO.Clone();
			break;
		case FGMFACLMDNO.WorldBossRank:
			FBKKAOGNIKF = FAGMGGJEEDO.FBKKAOGNIKF.Clone();
			break;
		case FGMFACLMDNO.WorldBossGun:
			IDDDIIGPMJD = FAGMGGJEEDO.IDDDIIGPMJD.Clone();
			break;
		case FGMFACLMDNO.WorldBossGunRank:
			LHFACBJPFCK = FAGMGGJEEDO.LHFACBJPFCK.Clone();
			break;
		case FGMFACLMDNO.EndlessTowerRank:
			JHONGOEEMCL = FAGMGGJEEDO.JHONGOEEMCL.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ENIKHDDOFPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ENIKHDDOFPL);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Player)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NEPGIDBICHN);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Product)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(NGOFOILKMMH);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Level)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(CBLHHMLLKCE);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Activity)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(JEDGIMGJCPF);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Time)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(FJGEBJEBPJG);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Number)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(PCHJHNEAPGG);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Store)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(AOMCNIGLHCH);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.StoreDesc)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(ILCPLOBEBAO);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.WorldBossRank)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(FBKKAOGNIKF);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.WorldBossGun)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(IDDDIIGPMJD);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.WorldBossGunRank)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(LHFACBJPFCK);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.EndlessTowerRank)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(JHONGOEEMCL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ENIKHDDOFPL != 0)
		{
			num ^= ENIKHDDOFPL.GetHashCode();
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Player)
		{
			num ^= NEPGIDBICHN.GetHashCode();
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Product)
		{
			num ^= NGOFOILKMMH.GetHashCode();
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Level)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Activity)
		{
			num ^= JEDGIMGJCPF.GetHashCode();
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Time)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Number)
		{
			num ^= PCHJHNEAPGG.GetHashCode();
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Store)
		{
			num ^= AOMCNIGLHCH.GetHashCode();
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.StoreDesc)
		{
			num ^= ILCPLOBEBAO.GetHashCode();
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.WorldBossRank)
		{
			num ^= FBKKAOGNIKF.GetHashCode();
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.WorldBossGun)
		{
			num ^= IDDDIIGPMJD.GetHashCode();
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.WorldBossGunRank)
		{
			num ^= LHFACBJPFCK.GetHashCode();
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.EndlessTowerRank)
		{
			num ^= JHONGOEEMCL.GetHashCode();
		}
		num ^= (int)NOAPHPOPBCF;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ONJGFLAHJLG()
	{
		NOAPHPOPBCF = FGMFACLMDNO.None;
		HCBJODBMHIK = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ENIKHDDOFPL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ENIKHDDOFPL);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Player)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NEPGIDBICHN);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Product)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NGOFOILKMMH);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Level)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBLHHMLLKCE);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Activity)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JEDGIMGJCPF);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Time)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FJGEBJEBPJG);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Number)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PCHJHNEAPGG);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.Store)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AOMCNIGLHCH);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.StoreDesc)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ILCPLOBEBAO);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.WorldBossRank)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FBKKAOGNIKF);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.WorldBossGun)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IDDDIIGPMJD);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.WorldBossGunRank)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LHFACBJPFCK);
		}
		if (NOAPHPOPBCF == FGMFACLMDNO.EndlessTowerRank)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JHONGOEEMCL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJOCJPFGOHP Clone()
	{
		return new LJOCJPFGOHP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LJOCJPFGOHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ENIKHDDOFPL != 0)
		{
			ENIKHDDOFPL = FAGMGGJEEDO.ENIKHDDOFPL;
		}
		switch (FAGMGGJEEDO.LGIKIKHMCCN)
		{
		case FGMFACLMDNO.Player:
			if (NEPGIDBICHN == null)
			{
				NEPGIDBICHN = new KHCFDNJJHLG();
			}
			NEPGIDBICHN.MergeFrom(FAGMGGJEEDO.NEPGIDBICHN);
			break;
		case FGMFACLMDNO.Product:
			if (NGOFOILKMMH == null)
			{
				NGOFOILKMMH = new BJNMCLEBACG();
			}
			NGOFOILKMMH.MergeFrom(FAGMGGJEEDO.NGOFOILKMMH);
			break;
		case FGMFACLMDNO.Level:
			if (CBLHHMLLKCE == null)
			{
				CBLHHMLLKCE = new NEIEJHINLGF();
			}
			CBLHHMLLKCE.MergeFrom(FAGMGGJEEDO.CBLHHMLLKCE);
			break;
		case FGMFACLMDNO.Activity:
			if (JEDGIMGJCPF == null)
			{
				JEDGIMGJCPF = new HNKEJDAMNJI();
			}
			JEDGIMGJCPF.MergeFrom(FAGMGGJEEDO.JEDGIMGJCPF);
			break;
		case FGMFACLMDNO.Time:
			if (FJGEBJEBPJG == null)
			{
				FJGEBJEBPJG = new AGOPKFCAICB();
			}
			FJGEBJEBPJG.MergeFrom(FAGMGGJEEDO.FJGEBJEBPJG);
			break;
		case FGMFACLMDNO.Number:
			if (PCHJHNEAPGG == null)
			{
				PCHJHNEAPGG = new NBDLCDEIHLK();
			}
			PCHJHNEAPGG.MergeFrom(FAGMGGJEEDO.PCHJHNEAPGG);
			break;
		case FGMFACLMDNO.Store:
			if (AOMCNIGLHCH == null)
			{
				AOMCNIGLHCH = new NNNBBHECDPD();
			}
			AOMCNIGLHCH.MergeFrom(FAGMGGJEEDO.AOMCNIGLHCH);
			break;
		case FGMFACLMDNO.StoreDesc:
			if (ILCPLOBEBAO == null)
			{
				ILCPLOBEBAO = new PCLAGDKMJGI();
			}
			ILCPLOBEBAO.MergeFrom(FAGMGGJEEDO.ILCPLOBEBAO);
			break;
		case FGMFACLMDNO.WorldBossRank:
			if (FBKKAOGNIKF == null)
			{
				FBKKAOGNIKF = new EMJMJCFGMJI();
			}
			FBKKAOGNIKF.MergeFrom(FAGMGGJEEDO.FBKKAOGNIKF);
			break;
		case FGMFACLMDNO.WorldBossGun:
			if (IDDDIIGPMJD == null)
			{
				IDDDIIGPMJD = new CCMNIHPFNDF();
			}
			IDDDIIGPMJD.MergeFrom(FAGMGGJEEDO.IDDDIIGPMJD);
			break;
		case FGMFACLMDNO.WorldBossGunRank:
			if (LHFACBJPFCK == null)
			{
				LHFACBJPFCK = new NMKJOMIOOBL();
			}
			LHFACBJPFCK.MergeFrom(FAGMGGJEEDO.LHFACBJPFCK);
			break;
		case FGMFACLMDNO.EndlessTowerRank:
			if (JHONGOEEMCL == null)
			{
				JHONGOEEMCL = new PODMEDKDDPD();
			}
			JHONGOEEMCL.MergeFrom(FAGMGGJEEDO.JHONGOEEMCL);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LJOCJPFGOHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ENIKHDDOFPL != FAGMGGJEEDO.ENIKHDDOFPL)
		{
			return false;
		}
		if (!object.Equals(NEPGIDBICHN, FAGMGGJEEDO.NEPGIDBICHN))
		{
			return false;
		}
		if (!object.Equals(NGOFOILKMMH, FAGMGGJEEDO.NGOFOILKMMH))
		{
			return false;
		}
		if (!object.Equals(CBLHHMLLKCE, FAGMGGJEEDO.CBLHHMLLKCE))
		{
			return false;
		}
		if (!object.Equals(JEDGIMGJCPF, FAGMGGJEEDO.JEDGIMGJCPF))
		{
			return false;
		}
		if (!object.Equals(FJGEBJEBPJG, FAGMGGJEEDO.FJGEBJEBPJG))
		{
			return false;
		}
		if (!object.Equals(PCHJHNEAPGG, FAGMGGJEEDO.PCHJHNEAPGG))
		{
			return false;
		}
		if (!object.Equals(AOMCNIGLHCH, FAGMGGJEEDO.AOMCNIGLHCH))
		{
			return false;
		}
		if (!object.Equals(ILCPLOBEBAO, FAGMGGJEEDO.ILCPLOBEBAO))
		{
			return false;
		}
		if (!object.Equals(FBKKAOGNIKF, FAGMGGJEEDO.FBKKAOGNIKF))
		{
			return false;
		}
		if (!object.Equals(IDDDIIGPMJD, FAGMGGJEEDO.IDDDIIGPMJD))
		{
			return false;
		}
		if (!object.Equals(LHFACBJPFCK, FAGMGGJEEDO.LHFACBJPFCK))
		{
			return false;
		}
		if (!object.Equals(JHONGOEEMCL, FAGMGGJEEDO.JHONGOEEMCL))
		{
			return false;
		}
		if (LGIKIKHMCCN != FAGMGGJEEDO.LGIKIKHMCCN)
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
				ENIKHDDOFPL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
			{
				KHCFDNJJHLG kHCFDNJJHLG = new KHCFDNJJHLG();
				if (NOAPHPOPBCF == FGMFACLMDNO.Player)
				{
					kHCFDNJJHLG.MergeFrom(NEPGIDBICHN);
				}
				NJLELAOLJLP.ReadMessage(kHCFDNJJHLG);
				NEPGIDBICHN = kHCFDNJJHLG;
				break;
			}
			case 26u:
			{
				BJNMCLEBACG bJNMCLEBACG = new BJNMCLEBACG();
				if (NOAPHPOPBCF == FGMFACLMDNO.Product)
				{
					bJNMCLEBACG.MergeFrom(NGOFOILKMMH);
				}
				NJLELAOLJLP.ReadMessage(bJNMCLEBACG);
				NGOFOILKMMH = bJNMCLEBACG;
				break;
			}
			case 34u:
			{
				NEIEJHINLGF nEIEJHINLGF = new NEIEJHINLGF();
				if (NOAPHPOPBCF == FGMFACLMDNO.Level)
				{
					nEIEJHINLGF.MergeFrom(CBLHHMLLKCE);
				}
				NJLELAOLJLP.ReadMessage(nEIEJHINLGF);
				CBLHHMLLKCE = nEIEJHINLGF;
				break;
			}
			case 42u:
			{
				HNKEJDAMNJI hNKEJDAMNJI = new HNKEJDAMNJI();
				if (NOAPHPOPBCF == FGMFACLMDNO.Activity)
				{
					hNKEJDAMNJI.MergeFrom(JEDGIMGJCPF);
				}
				NJLELAOLJLP.ReadMessage(hNKEJDAMNJI);
				JEDGIMGJCPF = hNKEJDAMNJI;
				break;
			}
			case 50u:
			{
				AGOPKFCAICB aGOPKFCAICB = new AGOPKFCAICB();
				if (NOAPHPOPBCF == FGMFACLMDNO.Time)
				{
					aGOPKFCAICB.MergeFrom(FJGEBJEBPJG);
				}
				NJLELAOLJLP.ReadMessage(aGOPKFCAICB);
				FJGEBJEBPJG = aGOPKFCAICB;
				break;
			}
			case 58u:
			{
				NBDLCDEIHLK nBDLCDEIHLK = new NBDLCDEIHLK();
				if (NOAPHPOPBCF == FGMFACLMDNO.Number)
				{
					nBDLCDEIHLK.MergeFrom(PCHJHNEAPGG);
				}
				NJLELAOLJLP.ReadMessage(nBDLCDEIHLK);
				PCHJHNEAPGG = nBDLCDEIHLK;
				break;
			}
			case 66u:
			{
				NNNBBHECDPD nNNBBHECDPD = new NNNBBHECDPD();
				if (NOAPHPOPBCF == FGMFACLMDNO.Store)
				{
					nNNBBHECDPD.MergeFrom(AOMCNIGLHCH);
				}
				NJLELAOLJLP.ReadMessage(nNNBBHECDPD);
				AOMCNIGLHCH = nNNBBHECDPD;
				break;
			}
			case 74u:
			{
				PCLAGDKMJGI pCLAGDKMJGI = new PCLAGDKMJGI();
				if (NOAPHPOPBCF == FGMFACLMDNO.StoreDesc)
				{
					pCLAGDKMJGI.MergeFrom(ILCPLOBEBAO);
				}
				NJLELAOLJLP.ReadMessage(pCLAGDKMJGI);
				ILCPLOBEBAO = pCLAGDKMJGI;
				break;
			}
			case 90u:
			{
				EMJMJCFGMJI eMJMJCFGMJI = new EMJMJCFGMJI();
				if (NOAPHPOPBCF == FGMFACLMDNO.WorldBossRank)
				{
					eMJMJCFGMJI.MergeFrom(FBKKAOGNIKF);
				}
				NJLELAOLJLP.ReadMessage(eMJMJCFGMJI);
				FBKKAOGNIKF = eMJMJCFGMJI;
				break;
			}
			case 98u:
			{
				CCMNIHPFNDF cCMNIHPFNDF = new CCMNIHPFNDF();
				if (NOAPHPOPBCF == FGMFACLMDNO.WorldBossGun)
				{
					cCMNIHPFNDF.MergeFrom(IDDDIIGPMJD);
				}
				NJLELAOLJLP.ReadMessage(cCMNIHPFNDF);
				IDDDIIGPMJD = cCMNIHPFNDF;
				break;
			}
			case 106u:
			{
				NMKJOMIOOBL nMKJOMIOOBL = new NMKJOMIOOBL();
				if (NOAPHPOPBCF == FGMFACLMDNO.WorldBossGunRank)
				{
					nMKJOMIOOBL.MergeFrom(LHFACBJPFCK);
				}
				NJLELAOLJLP.ReadMessage(nMKJOMIOOBL);
				LHFACBJPFCK = nMKJOMIOOBL;
				break;
			}
			case 114u:
			{
				PODMEDKDDPD pODMEDKDDPD = new PODMEDKDDPD();
				if (NOAPHPOPBCF == FGMFACLMDNO.EndlessTowerRank)
				{
					pODMEDKDDPD.MergeFrom(JHONGOEEMCL);
				}
				NJLELAOLJLP.ReadMessage(pODMEDKDDPD);
				JHONGOEEMCL = pODMEDKDDPD;
				break;
			}
			}
		}
	}
}
