using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BIAFAFLLPDA : IMessage<BIAFAFLLPDA>, IMessage, IEquatable<BIAFAFLLPDA>, IDeepCloneable<BIAFAFLLPDA>, IBufferMessage
{
	private static readonly MessageParser<BIAFAFLLPDA> MMNJJHHIGGP = new MessageParser<BIAFAFLLPDA>(() => new BIAFAFLLPDA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int PNKEKGFDOFI = 2;

	private LIPACBGJBON EPGFJHKJODJ;

	public const int BIIGEENOFGJ = 3;

	private long EGOECEKAAKF;

	public const int GPEOHJHDALF = 4;

	private uint EJILDLBHBHD;

	public const int AICINMIMEBJ = 5;

	private uint IPEHGPKJDNI;

	public const int HKKJGKJLOCO = 6;

	private uint IIELOHJILDO;

	public const int AOELHFIGHAK = 7;

	private uint LOLHAMLIKIJ;

	public const int PLLCHPNEMBG = 8;

	private long HCGLGGAJMLE;

	public const int MCKJFGMELCJ = 9;

	private uint PDGGBLMLMIL;

	public const int FCHMFCNDIGC = 10;

	private bool KMMPPKIPNKE;

	public const int IFEFILMIDCC = 11;

	private long LOHKMCJFEME;

	public const int FHDNCOAMHEK = 12;

	private uint OOCCGAHJHCM;

	public const int GBPEFEAOJMJ = 13;

	private uint MGGILPOKGDM;

	public const int JEOOLOGJFFE = 14;

	private uint ANMFMBJAFBA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BIAFAFLLPDA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LIPACBGJBON AHPPPHNPKEJ
	{
		get
		{
			return EPGFJHKJODJ;
		}
		set
		{
			EPGFJHKJODJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GDLOCDHCFKN
	{
		get
		{
			return EGOECEKAAKF;
		}
		set
		{
			EGOECEKAAKF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IMKAMHENCMK
	{
		get
		{
			return EJILDLBHBHD;
		}
		set
		{
			EJILDLBHBHD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GNALGAMAGIF
	{
		get
		{
			return IPEHGPKJDNI;
		}
		set
		{
			IPEHGPKJDNI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JPLDLDFPHNI
	{
		get
		{
			return IIELOHJILDO;
		}
		set
		{
			IIELOHJILDO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PMBIIAEIJFH
	{
		get
		{
			return LOLHAMLIKIJ;
		}
		set
		{
			LOLHAMLIKIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GFHAIGNPKOP
	{
		get
		{
			return HCGLGGAJMLE;
		}
		set
		{
			HCGLGGAJMLE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BHNHGHMEJOD
	{
		get
		{
			return PDGGBLMLMIL;
		}
		set
		{
			PDGGBLMLMIL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KACEHGJNFHL
	{
		get
		{
			return KMMPPKIPNKE;
		}
		set
		{
			KMMPPKIPNKE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long LFEMLGBDKOC
	{
		get
		{
			return LOHKMCJFEME;
		}
		set
		{
			LOHKMCJFEME = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KLIGCBFHOHF
	{
		get
		{
			return OOCCGAHJHCM;
		}
		set
		{
			OOCCGAHJHCM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DKNCJEPGFOG
	{
		get
		{
			return MGGILPOKGDM;
		}
		set
		{
			MGGILPOKGDM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FACMIBLKGMI
	{
		get
		{
			return ANMFMBJAFBA;
		}
		set
		{
			ANMFMBJAFBA = value;
		}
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				AHPPPHNPKEJ = (LIPACBGJBON)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				GDLOCDHCFKN = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				IMKAMHENCMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GNALGAMAGIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JPLDLDFPHNI = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				PMBIIAEIJFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				GFHAIGNPKOP = NJLELAOLJLP.ReadInt64();
				break;
			case 72u:
				BHNHGHMEJOD = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				KACEHGJNFHL = NJLELAOLJLP.ReadBool();
				break;
			case 88u:
				LFEMLGBDKOC = NJLELAOLJLP.ReadInt64();
				break;
			case 96u:
				KLIGCBFHOHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				DKNCJEPGFOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				FACMIBLKGMI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (AHPPPHNPKEJ != LIPACBGJBON.JobNone)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)AHPPPHNPKEJ);
		}
		if (GDLOCDHCFKN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(GDLOCDHCFKN);
		}
		if (IMKAMHENCMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IMKAMHENCMK);
		}
		if (GNALGAMAGIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GNALGAMAGIF);
		}
		if (JPLDLDFPHNI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JPLDLDFPHNI);
		}
		if (PMBIIAEIJFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PMBIIAEIJFH);
		}
		if (GFHAIGNPKOP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(GFHAIGNPKOP);
		}
		if (BHNHGHMEJOD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BHNHGHMEJOD);
		}
		if (KACEHGJNFHL)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(KACEHGJNFHL);
		}
		if (LFEMLGBDKOC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt64(LFEMLGBDKOC);
		}
		if (KLIGCBFHOHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(KLIGCBFHOHF);
		}
		if (DKNCJEPGFOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(DKNCJEPGFOG);
		}
		if (FACMIBLKGMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(FACMIBLKGMI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BIAFAFLLPDA(BIAFAFLLPDA FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		EPGFJHKJODJ = FAGMGGJEEDO.EPGFJHKJODJ;
		EGOECEKAAKF = FAGMGGJEEDO.EGOECEKAAKF;
		EJILDLBHBHD = FAGMGGJEEDO.EJILDLBHBHD;
		IPEHGPKJDNI = FAGMGGJEEDO.IPEHGPKJDNI;
		IIELOHJILDO = FAGMGGJEEDO.IIELOHJILDO;
		LOLHAMLIKIJ = FAGMGGJEEDO.LOLHAMLIKIJ;
		HCGLGGAJMLE = FAGMGGJEEDO.HCGLGGAJMLE;
		PDGGBLMLMIL = FAGMGGJEEDO.PDGGBLMLMIL;
		KMMPPKIPNKE = FAGMGGJEEDO.KMMPPKIPNKE;
		LOHKMCJFEME = FAGMGGJEEDO.LOHKMCJFEME;
		OOCCGAHJHCM = FAGMGGJEEDO.OOCCGAHJHCM;
		MGGILPOKGDM = FAGMGGJEEDO.MGGILPOKGDM;
		ANMFMBJAFBA = FAGMGGJEEDO.ANMFMBJAFBA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (AHPPPHNPKEJ != LIPACBGJBON.JobNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AHPPPHNPKEJ);
		}
		if (GDLOCDHCFKN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GDLOCDHCFKN);
		}
		if (IMKAMHENCMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMKAMHENCMK);
		}
		if (GNALGAMAGIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNALGAMAGIF);
		}
		if (JPLDLDFPHNI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPLDLDFPHNI);
		}
		if (PMBIIAEIJFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMBIIAEIJFH);
		}
		if (GFHAIGNPKOP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GFHAIGNPKOP);
		}
		if (BHNHGHMEJOD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHNHGHMEJOD);
		}
		if (KACEHGJNFHL)
		{
			num += 2;
		}
		if (LFEMLGBDKOC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LFEMLGBDKOC);
		}
		if (KLIGCBFHOHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLIGCBFHOHF);
		}
		if (DKNCJEPGFOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DKNCJEPGFOG);
		}
		if (FACMIBLKGMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FACMIBLKGMI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BIAFAFLLPDA()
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
	public void MergeFrom(BIAFAFLLPDA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.AHPPPHNPKEJ != LIPACBGJBON.JobNone)
			{
				AHPPPHNPKEJ = FAGMGGJEEDO.AHPPPHNPKEJ;
			}
			if (FAGMGGJEEDO.GDLOCDHCFKN != 0L)
			{
				GDLOCDHCFKN = FAGMGGJEEDO.GDLOCDHCFKN;
			}
			if (FAGMGGJEEDO.IMKAMHENCMK != 0)
			{
				IMKAMHENCMK = FAGMGGJEEDO.IMKAMHENCMK;
			}
			if (FAGMGGJEEDO.GNALGAMAGIF != 0)
			{
				GNALGAMAGIF = FAGMGGJEEDO.GNALGAMAGIF;
			}
			if (FAGMGGJEEDO.JPLDLDFPHNI != 0)
			{
				JPLDLDFPHNI = FAGMGGJEEDO.JPLDLDFPHNI;
			}
			if (FAGMGGJEEDO.PMBIIAEIJFH != 0)
			{
				PMBIIAEIJFH = FAGMGGJEEDO.PMBIIAEIJFH;
			}
			if (FAGMGGJEEDO.GFHAIGNPKOP != 0L)
			{
				GFHAIGNPKOP = FAGMGGJEEDO.GFHAIGNPKOP;
			}
			if (FAGMGGJEEDO.BHNHGHMEJOD != 0)
			{
				BHNHGHMEJOD = FAGMGGJEEDO.BHNHGHMEJOD;
			}
			if (FAGMGGJEEDO.KACEHGJNFHL)
			{
				KACEHGJNFHL = FAGMGGJEEDO.KACEHGJNFHL;
			}
			if (FAGMGGJEEDO.LFEMLGBDKOC != 0L)
			{
				LFEMLGBDKOC = FAGMGGJEEDO.LFEMLGBDKOC;
			}
			if (FAGMGGJEEDO.KLIGCBFHOHF != 0)
			{
				KLIGCBFHOHF = FAGMGGJEEDO.KLIGCBFHOHF;
			}
			if (FAGMGGJEEDO.DKNCJEPGFOG != 0)
			{
				DKNCJEPGFOG = FAGMGGJEEDO.DKNCJEPGFOG;
			}
			if (FAGMGGJEEDO.FACMIBLKGMI != 0)
			{
				FACMIBLKGMI = FAGMGGJEEDO.FACMIBLKGMI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BIAFAFLLPDA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (AHPPPHNPKEJ != FAGMGGJEEDO.AHPPPHNPKEJ)
		{
			return false;
		}
		if (GDLOCDHCFKN != FAGMGGJEEDO.GDLOCDHCFKN)
		{
			return false;
		}
		if (IMKAMHENCMK != FAGMGGJEEDO.IMKAMHENCMK)
		{
			return false;
		}
		if (GNALGAMAGIF != FAGMGGJEEDO.GNALGAMAGIF)
		{
			return false;
		}
		if (JPLDLDFPHNI != FAGMGGJEEDO.JPLDLDFPHNI)
		{
			return false;
		}
		if (PMBIIAEIJFH != FAGMGGJEEDO.PMBIIAEIJFH)
		{
			return false;
		}
		if (GFHAIGNPKOP != FAGMGGJEEDO.GFHAIGNPKOP)
		{
			return false;
		}
		if (BHNHGHMEJOD != FAGMGGJEEDO.BHNHGHMEJOD)
		{
			return false;
		}
		if (KACEHGJNFHL != FAGMGGJEEDO.KACEHGJNFHL)
		{
			return false;
		}
		if (LFEMLGBDKOC != FAGMGGJEEDO.LFEMLGBDKOC)
		{
			return false;
		}
		if (KLIGCBFHOHF != FAGMGGJEEDO.KLIGCBFHOHF)
		{
			return false;
		}
		if (DKNCJEPGFOG != FAGMGGJEEDO.DKNCJEPGFOG)
		{
			return false;
		}
		if (FACMIBLKGMI != FAGMGGJEEDO.FACMIBLKGMI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIAFAFLLPDA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (AHPPPHNPKEJ != LIPACBGJBON.JobNone)
		{
			num ^= AHPPPHNPKEJ.GetHashCode();
		}
		if (GDLOCDHCFKN != 0L)
		{
			num ^= GDLOCDHCFKN.GetHashCode();
		}
		if (IMKAMHENCMK != 0)
		{
			num ^= IMKAMHENCMK.GetHashCode();
		}
		if (GNALGAMAGIF != 0)
		{
			num ^= GNALGAMAGIF.GetHashCode();
		}
		if (JPLDLDFPHNI != 0)
		{
			num ^= JPLDLDFPHNI.GetHashCode();
		}
		if (PMBIIAEIJFH != 0)
		{
			num ^= PMBIIAEIJFH.GetHashCode();
		}
		if (GFHAIGNPKOP != 0L)
		{
			num ^= GFHAIGNPKOP.GetHashCode();
		}
		if (BHNHGHMEJOD != 0)
		{
			num ^= BHNHGHMEJOD.GetHashCode();
		}
		if (KACEHGJNFHL)
		{
			num ^= KACEHGJNFHL.GetHashCode();
		}
		if (LFEMLGBDKOC != 0L)
		{
			num ^= LFEMLGBDKOC.GetHashCode();
		}
		if (KLIGCBFHOHF != 0)
		{
			num ^= KLIGCBFHOHF.GetHashCode();
		}
		if (DKNCJEPGFOG != 0)
		{
			num ^= DKNCJEPGFOG.GetHashCode();
		}
		if (FACMIBLKGMI != 0)
		{
			num ^= FACMIBLKGMI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BIAFAFLLPDA Clone()
	{
		return new BIAFAFLLPDA(this);
	}
}
