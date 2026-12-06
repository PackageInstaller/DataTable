using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KFCFAKPNHCD : FNJFJGIKAEC, IMessage<KFCFAKPNHCD>, IMessage, IEquatable<KFCFAKPNHCD>, IDeepCloneable<KFCFAKPNHCD>
{
	private static readonly MessageParser<KFCFAKPNHCD> MMNJJHHIGGP = new MessageParser<KFCFAKPNHCD>(() => new KFCFAKPNHCD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int IICKFJMAJPL = 3;

	private string LBCLLGCEHPF = "";

	public const int BJKFHJLCHOH = 4;

	private uint GLCDEGHAMHF;

	public const int JAPKKNGKEEL = 5;

	private bool HBNEHGDAOLG;

	public const int ELNOFIKKIAG = 6;

	private string CIIMHBMNLHC = "";

	[DebuggerNonUserCode]
	public static MessageParser<KFCFAKPNHCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessAttributeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string IIGFHPBHOCL
	{
		get
		{
			return LBCLLGCEHPF;
		}
		set
		{
			LBCLLGCEHPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint AEFBLOOHDLJ
	{
		get
		{
			return GLCDEGHAMHF;
		}
		set
		{
			GLCDEGHAMHF = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DAMAFFHJCHG
	{
		get
		{
			return HBNEHGDAOLG;
		}
		set
		{
			HBNEHGDAOLG = value;
		}
	}

	[DebuggerNonUserCode]
	public string HHFFFELNHFH
	{
		get
		{
			return CIIMHBMNLHC;
		}
		set
		{
			CIIMHBMNLHC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public uint LCOOAKNPFFE => AEFBLOOHDLJ;

	public bool AAIBFNNFLFD => DAMAFFHJCHG;

	public string NOEFMOIEJAD => HHFFFELNHFH;

	[DebuggerNonUserCode]
	public KFCFAKPNHCD()
	{
	}

	[DebuggerNonUserCode]
	public KFCFAKPNHCD(KFCFAKPNHCD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		GLCDEGHAMHF = FAGMGGJEEDO.GLCDEGHAMHF;
		HBNEHGDAOLG = FAGMGGJEEDO.HBNEHGDAOLG;
		CIIMHBMNLHC = FAGMGGJEEDO.CIIMHBMNLHC;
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
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (AEFBLOOHDLJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AEFBLOOHDLJ);
		}
		if (DAMAFFHJCHG)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(DAMAFFHJCHG);
		}
		if (HHFFFELNHFH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(HHFFFELNHFH);
		}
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
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (AEFBLOOHDLJ != 0)
		{
			num ^= AEFBLOOHDLJ.GetHashCode();
		}
		if (DAMAFFHJCHG)
		{
			num ^= DAMAFFHJCHG.GetHashCode();
		}
		if (HHFFFELNHFH.Length != 0)
		{
			num ^= HHFFFELNHFH.GetHashCode();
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
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				AEFBLOOHDLJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DAMAFFHJCHG = NJLELAOLJLP.ReadBool();
				break;
			case 50u:
				HHFFFELNHFH = NJLELAOLJLP.ReadString();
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
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (AEFBLOOHDLJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEFBLOOHDLJ);
		}
		if (DAMAFFHJCHG)
		{
			num += 2;
		}
		if (HHFFFELNHFH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HHFFFELNHFH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFCFAKPNHCD);
	}

	[DebuggerNonUserCode]
	public bool Equals(KFCFAKPNHCD FAGMGGJEEDO)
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
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (AEFBLOOHDLJ != FAGMGGJEEDO.AEFBLOOHDLJ)
		{
			return false;
		}
		if (DAMAFFHJCHG != FAGMGGJEEDO.DAMAFFHJCHG)
		{
			return false;
		}
		if (HHFFFELNHFH != FAGMGGJEEDO.HHFFFELNHFH)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KFCFAKPNHCD FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
		{
			IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
		}
		if (FAGMGGJEEDO.AEFBLOOHDLJ != 0)
		{
			AEFBLOOHDLJ = FAGMGGJEEDO.AEFBLOOHDLJ;
		}
		if (FAGMGGJEEDO.DAMAFFHJCHG)
		{
			DAMAFFHJCHG = FAGMGGJEEDO.DAMAFFHJCHG;
		}
		if (FAGMGGJEEDO.HHFFFELNHFH.Length != 0)
		{
			HHFFFELNHFH = FAGMGGJEEDO.HHFFFELNHFH;
		}
	}

	[DebuggerNonUserCode]
	public KFCFAKPNHCD Clone()
	{
		return new KFCFAKPNHCD(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
