using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DCBFDFCJPGM : FNJFJGIKAEC, IMessage<DCBFDFCJPGM>, IMessage, IEquatable<DCBFDFCJPGM>, IDeepCloneable<DCBFDFCJPGM>
{
	private static readonly MessageParser<DCBFDFCJPGM> MMNJJHHIGGP = new MessageParser<DCBFDFCJPGM>(() => new DCBFDFCJPGM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int GAGMCFHJBAI = 3;

	private string KNFOHMNDLGC = "";

	public const int KODPJJEPFAD = 4;

	private uint HKCOBFLGPMC;

	public const int KCKONBBNMJN = 5;

	private string OPMHAAHKKDB = "";

	public const int MBKDANLEPDK = 6;

	private string GCMIOPOCHGH = "";

	public const int HBGOFNHFGNK = 7;

	private string IJLNFFBALJC = "";

	public const int JDGOKMEDHIB = 8;

	private uint JDOIJKKGALL;

	public const int EGNGEMHCMBB = 9;

	private uint PLFCLLKMDDB;

	public const int GOOHNGFLOHM = 10;

	private uint ECGNMEDMOOP;

	public const int ODILPNLOJND = 11;

	private uint FHJLMKNICAB;

	[DebuggerNonUserCode]
	public static MessageParser<DCBFDFCJPGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormDecorationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NJKICLLCCPP
	{
		get
		{
			return KNFOHMNDLGC;
		}
		set
		{
			KNFOHMNDLGC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IGANCIMPHNK
	{
		get
		{
			return HKCOBFLGPMC;
		}
		set
		{
			HKCOBFLGPMC = value;
		}
	}

	[DebuggerNonUserCode]
	public string DMNFLGOJGPC
	{
		get
		{
			return OPMHAAHKKDB;
		}
		set
		{
			OPMHAAHKKDB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint GOBDIDFJGEH
	{
		get
		{
			return JDOIJKKGALL;
		}
		set
		{
			JDOIJKKGALL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LJDCDLNDFIP
	{
		get
		{
			return PLFCLLKMDDB;
		}
		set
		{
			PLFCLLKMDDB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MOPGLHDMGFG
	{
		get
		{
			return ECGNMEDMOOP;
		}
		set
		{
			ECGNMEDMOOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FMIJNLKPMNG
	{
		get
		{
			return FHJLMKNICAB;
		}
		set
		{
			FHJLMKNICAB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string JIBFNADAGBP => NJKICLLCCPP;

	public uint FHPEIBHNCNJ => IGANCIMPHNK;

	public string LIIAEDJDEMG => DMNFLGOJGPC;

	public string PAPJDGEPNMB => NLCEOGLCJCH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint CIJKFABIAHM => GOBDIDFJGEH;

	public uint DKCCCEBJICB => LJDCDLNDFIP;

	public uint DKAFLJHGLKC => MOPGLHDMGFG;

	public uint FJIHKMNEKIM => FMIJNLKPMNG;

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
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (NJKICLLCCPP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NJKICLLCCPP);
		}
		if (IGANCIMPHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IGANCIMPHNK);
		}
		if (DMNFLGOJGPC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(DMNFLGOJGPC);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(NLCEOGLCJCH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (GOBDIDFJGEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(GOBDIDFJGEH);
		}
		if (LJDCDLNDFIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LJDCDLNDFIP);
		}
		if (MOPGLHDMGFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(MOPGLHDMGFG);
		}
		if (FMIJNLKPMNG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(FMIJNLKPMNG);
		}
	}

	[DebuggerNonUserCode]
	public DCBFDFCJPGM Clone()
	{
		return new DCBFDFCJPGM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DCBFDFCJPGM FAGMGGJEEDO)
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
		if (NJKICLLCCPP != FAGMGGJEEDO.NJKICLLCCPP)
		{
			return false;
		}
		if (IGANCIMPHNK != FAGMGGJEEDO.IGANCIMPHNK)
		{
			return false;
		}
		if (DMNFLGOJGPC != FAGMGGJEEDO.DMNFLGOJGPC)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (GOBDIDFJGEH != FAGMGGJEEDO.GOBDIDFJGEH)
		{
			return false;
		}
		if (LJDCDLNDFIP != FAGMGGJEEDO.LJDCDLNDFIP)
		{
			return false;
		}
		if (MOPGLHDMGFG != FAGMGGJEEDO.MOPGLHDMGFG)
		{
			return false;
		}
		if (FMIJNLKPMNG != FAGMGGJEEDO.FMIJNLKPMNG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DCBFDFCJPGM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DCBFDFCJPGM FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.NJKICLLCCPP.Length != 0)
			{
				NJKICLLCCPP = FAGMGGJEEDO.NJKICLLCCPP;
			}
			if (FAGMGGJEEDO.IGANCIMPHNK != 0)
			{
				IGANCIMPHNK = FAGMGGJEEDO.IGANCIMPHNK;
			}
			if (FAGMGGJEEDO.DMNFLGOJGPC.Length != 0)
			{
				DMNFLGOJGPC = FAGMGGJEEDO.DMNFLGOJGPC;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH.Length != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
			if (FAGMGGJEEDO.GOBDIDFJGEH != 0)
			{
				GOBDIDFJGEH = FAGMGGJEEDO.GOBDIDFJGEH;
			}
			if (FAGMGGJEEDO.LJDCDLNDFIP != 0)
			{
				LJDCDLNDFIP = FAGMGGJEEDO.LJDCDLNDFIP;
			}
			if (FAGMGGJEEDO.MOPGLHDMGFG != 0)
			{
				MOPGLHDMGFG = FAGMGGJEEDO.MOPGLHDMGFG;
			}
			if (FAGMGGJEEDO.FMIJNLKPMNG != 0)
			{
				FMIJNLKPMNG = FAGMGGJEEDO.FMIJNLKPMNG;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DCBFDFCJPGM(DCBFDFCJPGM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		KNFOHMNDLGC = FAGMGGJEEDO.KNFOHMNDLGC;
		HKCOBFLGPMC = FAGMGGJEEDO.HKCOBFLGPMC;
		OPMHAAHKKDB = FAGMGGJEEDO.OPMHAAHKKDB;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		JDOIJKKGALL = FAGMGGJEEDO.JDOIJKKGALL;
		PLFCLLKMDDB = FAGMGGJEEDO.PLFCLLKMDDB;
		ECGNMEDMOOP = FAGMGGJEEDO.ECGNMEDMOOP;
		FHJLMKNICAB = FAGMGGJEEDO.FHJLMKNICAB;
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
		if (NJKICLLCCPP.Length != 0)
		{
			num ^= NJKICLLCCPP.GetHashCode();
		}
		if (IGANCIMPHNK != 0)
		{
			num ^= IGANCIMPHNK.GetHashCode();
		}
		if (DMNFLGOJGPC.Length != 0)
		{
			num ^= DMNFLGOJGPC.GetHashCode();
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (GOBDIDFJGEH != 0)
		{
			num ^= GOBDIDFJGEH.GetHashCode();
		}
		if (LJDCDLNDFIP != 0)
		{
			num ^= LJDCDLNDFIP.GetHashCode();
		}
		if (MOPGLHDMGFG != 0)
		{
			num ^= MOPGLHDMGFG.GetHashCode();
		}
		if (FMIJNLKPMNG != 0)
		{
			num ^= FMIJNLKPMNG.GetHashCode();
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (NJKICLLCCPP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NJKICLLCCPP);
		}
		if (IGANCIMPHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGANCIMPHNK);
		}
		if (DMNFLGOJGPC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DMNFLGOJGPC);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NLCEOGLCJCH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (GOBDIDFJGEH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GOBDIDFJGEH);
		}
		if (LJDCDLNDFIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJDCDLNDFIP);
		}
		if (MOPGLHDMGFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOPGLHDMGFG);
		}
		if (FMIJNLKPMNG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMIJNLKPMNG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DCBFDFCJPGM()
	{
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
			case 26u:
				NJKICLLCCPP = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				IGANCIMPHNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				DMNFLGOJGPC = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				GOBDIDFJGEH = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				LJDCDLNDFIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				MOPGLHDMGFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				FMIJNLKPMNG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
