using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IFLKMHAFDKA : FNJFJGIKAEC, IMessage<IFLKMHAFDKA>, IMessage, IEquatable<IFLKMHAFDKA>, IDeepCloneable<IFLKMHAFDKA>
{
	private static readonly MessageParser<IFLKMHAFDKA> MMNJJHHIGGP = new MessageParser<IFLKMHAFDKA>(() => new IFLKMHAFDKA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ONAJEMGHMNN = 2;

	private int DFKMCPNONJB;

	public const int GFNCIIICHOI = 3;

	private int JFOKAGEMIMF;

	public const int DEBCNDIMCBB = 4;

	private int JKENLFKJKJH;

	public const int JGJKCEBNDPM = 5;

	private uint FPIEANMBFDO;

	public const int FKLBADINLKP = 6;

	private NLMMECKPEND FPILIKHNNMG;

	public const int NEJFBAPMKKK = 7;

	private JPKBLHJDOAI EOMKFOKPBJF;

	public const int LMHNBENIMOA = 8;

	private JPKBLHJDOAI KABEHNJOBBD;

	public const int ACAKLIFDEFH = 9;

	private JPKBLHJDOAI PLLDIJEPKFM;

	public const int CKHKPMONEOM = 10;

	private string EPBPBEAIOFG = "";

	[DebuggerNonUserCode]
	public static MessageParser<IFLKMHAFDKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TerrainConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NNKGPEHDJGC
	{
		get
		{
			return DFKMCPNONJB;
		}
		set
		{
			DFKMCPNONJB = value;
		}
	}

	[DebuggerNonUserCode]
	public int ANFLIECNCDB
	{
		get
		{
			return JFOKAGEMIMF;
		}
		set
		{
			JFOKAGEMIMF = value;
		}
	}

	[DebuggerNonUserCode]
	public int FCAMOPMIPOP
	{
		get
		{
			return JKENLFKJKJH;
		}
		set
		{
			JKENLFKJKJH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MPGODDEOAMI
	{
		get
		{
			return FPIEANMBFDO;
		}
		set
		{
			FPIEANMBFDO = value;
		}
	}

	[DebuggerNonUserCode]
	public NLMMECKPEND AIGDBNJGJDA
	{
		get
		{
			return FPILIKHNNMG;
		}
		set
		{
			FPILIKHNNMG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KAMLOCICGHG
	{
		get
		{
			return EOMKFOKPBJF;
		}
		set
		{
			EOMKFOKPBJF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NLDLKDOANHA
	{
		get
		{
			return KABEHNJOBBD;
		}
		set
		{
			KABEHNJOBBD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI COBBIJLOAJA
	{
		get
		{
			return PLLDIJEPKFM;
		}
		set
		{
			PLLDIJEPKFM = value;
		}
	}

	[DebuggerNonUserCode]
	public string LAKOEMEBJPK
	{
		get
		{
			return EPBPBEAIOFG;
		}
		set
		{
			EPBPBEAIOFG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int FNLFPFAGJPJ => NNKGPEHDJGC;

	public int BNHBIDOJAJD => ANFLIECNCDB;

	public int KNBHDFAMENA => FCAMOPMIPOP;

	public uint IMODDPIJOCE => MPGODDEOAMI;

	public NLMMECKPEND BHGNFEAOCDD => AIGDBNJGJDA;

	public JPKBLHJDOAI GPOAIEPIBKJ => KAMLOCICGHG;

	public JPKBLHJDOAI OKJODNIMLCJ => NLDLKDOANHA;

	public JPKBLHJDOAI CAMEJFPLJNJ => COBBIJLOAJA;

	public string KEEKEICNDKJ => LAKOEMEBJPK;

	[DebuggerNonUserCode]
	public IFLKMHAFDKA Clone()
	{
		return new IFLKMHAFDKA(this);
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
				NNKGPEHDJGC = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				ANFLIECNCDB = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				FCAMOPMIPOP = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				MPGODDEOAMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FPILIKHNNMG = (NLMMECKPEND)NJLELAOLJLP.ReadEnum();
				break;
			case 58u:
				if (EOMKFOKPBJF == null)
				{
					EOMKFOKPBJF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EOMKFOKPBJF);
				break;
			case 66u:
				if (KABEHNJOBBD == null)
				{
					KABEHNJOBBD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KABEHNJOBBD);
				break;
			case 74u:
				if (PLLDIJEPKFM == null)
				{
					PLLDIJEPKFM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PLLDIJEPKFM);
				break;
			case 82u:
				LAKOEMEBJPK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IFLKMHAFDKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NNKGPEHDJGC != 0)
		{
			NNKGPEHDJGC = FAGMGGJEEDO.NNKGPEHDJGC;
		}
		if (FAGMGGJEEDO.ANFLIECNCDB != 0)
		{
			ANFLIECNCDB = FAGMGGJEEDO.ANFLIECNCDB;
		}
		if (FAGMGGJEEDO.FCAMOPMIPOP != 0)
		{
			FCAMOPMIPOP = FAGMGGJEEDO.FCAMOPMIPOP;
		}
		if (FAGMGGJEEDO.MPGODDEOAMI != 0)
		{
			MPGODDEOAMI = FAGMGGJEEDO.MPGODDEOAMI;
		}
		if (FAGMGGJEEDO.AIGDBNJGJDA != NLMMECKPEND.None)
		{
			AIGDBNJGJDA = FAGMGGJEEDO.AIGDBNJGJDA;
		}
		if (FAGMGGJEEDO.EOMKFOKPBJF != null)
		{
			if (EOMKFOKPBJF == null)
			{
				EOMKFOKPBJF = new JPKBLHJDOAI();
			}
			KAMLOCICGHG.MergeFrom(FAGMGGJEEDO.KAMLOCICGHG);
		}
		if (FAGMGGJEEDO.KABEHNJOBBD != null)
		{
			if (KABEHNJOBBD == null)
			{
				KABEHNJOBBD = new JPKBLHJDOAI();
			}
			NLDLKDOANHA.MergeFrom(FAGMGGJEEDO.NLDLKDOANHA);
		}
		if (FAGMGGJEEDO.PLLDIJEPKFM != null)
		{
			if (PLLDIJEPKFM == null)
			{
				PLLDIJEPKFM = new JPKBLHJDOAI();
			}
			COBBIJLOAJA.MergeFrom(FAGMGGJEEDO.COBBIJLOAJA);
		}
		if (FAGMGGJEEDO.LAKOEMEBJPK.Length != 0)
		{
			LAKOEMEBJPK = FAGMGGJEEDO.LAKOEMEBJPK;
		}
	}

	[DebuggerNonUserCode]
	public IFLKMHAFDKA()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NNKGPEHDJGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NNKGPEHDJGC);
		}
		if (ANFLIECNCDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ANFLIECNCDB);
		}
		if (FCAMOPMIPOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FCAMOPMIPOP);
		}
		if (MPGODDEOAMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MPGODDEOAMI);
		}
		if (AIGDBNJGJDA != NLMMECKPEND.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AIGDBNJGJDA);
		}
		if (EOMKFOKPBJF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KAMLOCICGHG);
		}
		if (KABEHNJOBBD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLDLKDOANHA);
		}
		if (PLLDIJEPKFM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(COBBIJLOAJA);
		}
		if (LAKOEMEBJPK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LAKOEMEBJPK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IFLKMHAFDKA(IFLKMHAFDKA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DFKMCPNONJB = FAGMGGJEEDO.DFKMCPNONJB;
		JFOKAGEMIMF = FAGMGGJEEDO.JFOKAGEMIMF;
		JKENLFKJKJH = FAGMGGJEEDO.JKENLFKJKJH;
		FPIEANMBFDO = FAGMGGJEEDO.FPIEANMBFDO;
		FPILIKHNNMG = FAGMGGJEEDO.FPILIKHNNMG;
		KAMLOCICGHG = ((FAGMGGJEEDO.EOMKFOKPBJF != null) ? FAGMGGJEEDO.KAMLOCICGHG.Clone() : null);
		NLDLKDOANHA = ((FAGMGGJEEDO.KABEHNJOBBD != null) ? FAGMGGJEEDO.NLDLKDOANHA.Clone() : null);
		COBBIJLOAJA = ((FAGMGGJEEDO.PLLDIJEPKFM != null) ? FAGMGGJEEDO.COBBIJLOAJA.Clone() : null);
		EPBPBEAIOFG = FAGMGGJEEDO.EPBPBEAIOFG;
	}

	[DebuggerNonUserCode]
	public bool Equals(IFLKMHAFDKA FAGMGGJEEDO)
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
		if (NNKGPEHDJGC != FAGMGGJEEDO.NNKGPEHDJGC)
		{
			return false;
		}
		if (ANFLIECNCDB != FAGMGGJEEDO.ANFLIECNCDB)
		{
			return false;
		}
		if (FCAMOPMIPOP != FAGMGGJEEDO.FCAMOPMIPOP)
		{
			return false;
		}
		if (MPGODDEOAMI != FAGMGGJEEDO.MPGODDEOAMI)
		{
			return false;
		}
		if (AIGDBNJGJDA != FAGMGGJEEDO.AIGDBNJGJDA)
		{
			return false;
		}
		if (!object.Equals(KAMLOCICGHG, FAGMGGJEEDO.KAMLOCICGHG))
		{
			return false;
		}
		if (!object.Equals(NLDLKDOANHA, FAGMGGJEEDO.NLDLKDOANHA))
		{
			return false;
		}
		if (!object.Equals(COBBIJLOAJA, FAGMGGJEEDO.COBBIJLOAJA))
		{
			return false;
		}
		if (LAKOEMEBJPK != FAGMGGJEEDO.LAKOEMEBJPK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NNKGPEHDJGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(NNKGPEHDJGC);
		}
		if (ANFLIECNCDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(ANFLIECNCDB);
		}
		if (FCAMOPMIPOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(FCAMOPMIPOP);
		}
		if (MPGODDEOAMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MPGODDEOAMI);
		}
		if (AIGDBNJGJDA != NLMMECKPEND.None)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteEnum((int)AIGDBNJGJDA);
		}
		if (EOMKFOKPBJF != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(KAMLOCICGHG);
		}
		if (KABEHNJOBBD != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(NLDLKDOANHA);
		}
		if (PLLDIJEPKFM != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(COBBIJLOAJA);
		}
		if (LAKOEMEBJPK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(LAKOEMEBJPK);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFLKMHAFDKA);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NNKGPEHDJGC != 0)
		{
			num ^= NNKGPEHDJGC.GetHashCode();
		}
		if (ANFLIECNCDB != 0)
		{
			num ^= ANFLIECNCDB.GetHashCode();
		}
		if (FCAMOPMIPOP != 0)
		{
			num ^= FCAMOPMIPOP.GetHashCode();
		}
		if (MPGODDEOAMI != 0)
		{
			num ^= MPGODDEOAMI.GetHashCode();
		}
		if (AIGDBNJGJDA != NLMMECKPEND.None)
		{
			num ^= AIGDBNJGJDA.GetHashCode();
		}
		if (EOMKFOKPBJF != null)
		{
			num ^= KAMLOCICGHG.GetHashCode();
		}
		if (KABEHNJOBBD != null)
		{
			num ^= NLDLKDOANHA.GetHashCode();
		}
		if (PLLDIJEPKFM != null)
		{
			num ^= COBBIJLOAJA.GetHashCode();
		}
		if (LAKOEMEBJPK.Length != 0)
		{
			num ^= LAKOEMEBJPK.GetHashCode();
		}
		return num;
	}
}
