using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ILFGMIDOFMI : FNJFJGIKAEC, IMessage<ILFGMIDOFMI>, IMessage, IEquatable<ILFGMIDOFMI>, IDeepCloneable<ILFGMIDOFMI>
{
	private static readonly MessageParser<ILFGMIDOFMI> MMNJJHHIGGP = new MessageParser<ILFGMIDOFMI>(() => new ILFGMIDOFMI());

	public const int FJPAHNKCEKM = 1;

	private uint LNIPIJOHDJB;

	public const int BKBCBIKPEMG = 2;

	private uint ONDKGLPEBAL;

	public const int NMAICHABJIJ = 3;

	private JPKBLHJDOAI FELPLBCNCHF;

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int LLKCMLOGOJJ = 5;

	private string NBFCIDDEGOD = "";

	[DebuggerNonUserCode]
	public static MessageParser<ILFGMIDOFMI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEndgameScoreMainReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KMBNHIOOGNH
	{
		get
		{
			return LNIPIJOHDJB;
		}
		set
		{
			LNIPIJOHDJB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDKCAIEFJAH
	{
		get
		{
			return ONDKGLPEBAL;
		}
		set
		{
			ONDKGLPEBAL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GDOKCIKCLCJ
	{
		get
		{
			return FELPLBCNCHF;
		}
		set
		{
			FELPLBCNCHF = value;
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
	public string MJOAABAJNGP
	{
		get
		{
			return NBFCIDDEGOD;
		}
		set
		{
			NBFCIDDEGOD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint HBKGOOCHOOC => KMBNHIOOGNH;

	public uint HBFIKJJPAHL => LDKCAIEFJAH;

	public JPKBLHJDOAI JJOBIFGBEMI => GDOKCIKCLCJ;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string OHJFIOCNMOI => MJOAABAJNGP;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KMBNHIOOGNH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMBNHIOOGNH);
		}
		if (LDKCAIEFJAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDKCAIEFJAH);
		}
		if (FELPLBCNCHF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GDOKCIKCLCJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (MJOAABAJNGP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MJOAABAJNGP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(ILFGMIDOFMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KMBNHIOOGNH != FAGMGGJEEDO.KMBNHIOOGNH)
		{
			return false;
		}
		if (LDKCAIEFJAH != FAGMGGJEEDO.LDKCAIEFJAH)
		{
			return false;
		}
		if (!object.Equals(GDOKCIKCLCJ, FAGMGGJEEDO.GDOKCIKCLCJ))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (MJOAABAJNGP != FAGMGGJEEDO.MJOAABAJNGP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ILFGMIDOFMI(ILFGMIDOFMI FAGMGGJEEDO)
		: this()
	{
		LNIPIJOHDJB = FAGMGGJEEDO.LNIPIJOHDJB;
		ONDKGLPEBAL = FAGMGGJEEDO.ONDKGLPEBAL;
		GDOKCIKCLCJ = ((FAGMGGJEEDO.FELPLBCNCHF != null) ? FAGMGGJEEDO.GDOKCIKCLCJ.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		NBFCIDDEGOD = FAGMGGJEEDO.NBFCIDDEGOD;
	}

	[DebuggerNonUserCode]
	public ILFGMIDOFMI Clone()
	{
		return new ILFGMIDOFMI(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILFGMIDOFMI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KMBNHIOOGNH != 0)
		{
			num ^= KMBNHIOOGNH.GetHashCode();
		}
		if (LDKCAIEFJAH != 0)
		{
			num ^= LDKCAIEFJAH.GetHashCode();
		}
		if (FELPLBCNCHF != null)
		{
			num ^= GDOKCIKCLCJ.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (MJOAABAJNGP.Length != 0)
		{
			num ^= MJOAABAJNGP.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return KMBNHIOOGNH;
	}

	[DebuggerNonUserCode]
	public ILFGMIDOFMI()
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
				KMBNHIOOGNH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LDKCAIEFJAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (FELPLBCNCHF == null)
				{
					FELPLBCNCHF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FELPLBCNCHF);
				break;
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				MJOAABAJNGP = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ILFGMIDOFMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KMBNHIOOGNH != 0)
		{
			KMBNHIOOGNH = FAGMGGJEEDO.KMBNHIOOGNH;
		}
		if (FAGMGGJEEDO.LDKCAIEFJAH != 0)
		{
			LDKCAIEFJAH = FAGMGGJEEDO.LDKCAIEFJAH;
		}
		if (FAGMGGJEEDO.FELPLBCNCHF != null)
		{
			if (FELPLBCNCHF == null)
			{
				FELPLBCNCHF = new JPKBLHJDOAI();
			}
			GDOKCIKCLCJ.MergeFrom(FAGMGGJEEDO.GDOKCIKCLCJ);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.MJOAABAJNGP.Length != 0)
		{
			MJOAABAJNGP = FAGMGGJEEDO.MJOAABAJNGP;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KMBNHIOOGNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KMBNHIOOGNH);
		}
		if (LDKCAIEFJAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LDKCAIEFJAH);
		}
		if (FELPLBCNCHF != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GDOKCIKCLCJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (MJOAABAJNGP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(MJOAABAJNGP);
		}
	}
}
