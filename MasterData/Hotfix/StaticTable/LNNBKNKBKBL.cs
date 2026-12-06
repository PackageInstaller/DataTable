using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LNNBKNKBKBL : FNJFJGIKAEC, IMessage<LNNBKNKBKBL>, IMessage, IEquatable<LNNBKNKBKBL>, IDeepCloneable<LNNBKNKBKBL>
{
	private static readonly MessageParser<LNNBKNKBKBL> MMNJJHHIGGP = new MessageParser<LNNBKNKBKBL>(() => new LNNBKNKBKBL());

	public const int IBBIHMDJMON = 1;

	private uint PCFPMIJGFPO;

	public const int HBGOFNHFGNK = 2;

	private string IJLNFFBALJC = "";

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int BAMMLKCMLEO = 4;

	private string EPBNOFLLJNB = "";

	[DebuggerNonUserCode]
	public static MessageParser<LNNBKNKBKBL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PropertyDescReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NJAPFKJDJBP
	{
		get
		{
			return PCFPMIJGFPO;
		}
		set
		{
			PCFPMIJGFPO = value;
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
	public string PBHIOAJHIOJ
	{
		get
		{
			return EPBNOFLLJNB;
		}
		set
		{
			EPBNOFLLJNB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint FOFDDIEMHCJ => NJAPFKJDJBP;

	public string HJANMMINPGN => GPCAEFFCAME;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string EAJJPJJFFDO => PBHIOAJHIOJ;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NJAPFKJDJBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NJAPFKJDJBP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (PBHIOAJHIOJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(PBHIOAJHIOJ);
		}
	}

	[DebuggerNonUserCode]
	public LNNBKNKBKBL Clone()
	{
		return new LNNBKNKBKBL(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NJAPFKJDJBP != 0)
		{
			num ^= NJAPFKJDJBP.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (PBHIOAJHIOJ.Length != 0)
		{
			num ^= PBHIOAJHIOJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LNNBKNKBKBL()
	{
	}

	[DebuggerNonUserCode]
	public LNNBKNKBKBL(LNNBKNKBKBL FAGMGGJEEDO)
		: this()
	{
		PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		EPBNOFLLJNB = FAGMGGJEEDO.EPBNOFLLJNB;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return NJAPFKJDJBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LNNBKNKBKBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NJAPFKJDJBP != 0)
		{
			NJAPFKJDJBP = FAGMGGJEEDO.NJAPFKJDJBP;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.PBHIOAJHIOJ.Length != 0)
		{
			PBHIOAJHIOJ = FAGMGGJEEDO.PBHIOAJHIOJ;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LNNBKNKBKBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NJAPFKJDJBP != FAGMGGJEEDO.NJAPFKJDJBP)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (PBHIOAJHIOJ != FAGMGGJEEDO.PBHIOAJHIOJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNNBKNKBKBL);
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
				NJAPFKJDJBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				PBHIOAJHIOJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NJAPFKJDJBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJAPFKJDJBP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (PBHIOAJHIOJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PBHIOAJHIOJ);
		}
		return num;
	}
}
