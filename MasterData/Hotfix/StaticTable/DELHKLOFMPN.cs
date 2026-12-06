using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DELHKLOFMPN : FNJFJGIKAEC, IMessage<DELHKLOFMPN>, IMessage, IEquatable<DELHKLOFMPN>, IDeepCloneable<DELHKLOFMPN>
{
	private static readonly MessageParser<DELHKLOFMPN> MMNJJHHIGGP = new MessageParser<DELHKLOFMPN>(() => new DELHKLOFMPN());

	public const int JBEJHFCMLMN = 1;

	private long MJCDHJFGGIO;

	public const int GGOECJMOCLC = 2;

	private BPCALALJMBN BIEBIKNGKIC;

	public const int OCGHPKAEPFL = 3;

	private string AADOIBGMNHK = "";

	[DebuggerNonUserCode]
	public static MessageParser<DELHKLOFMPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SkillEventParamReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public long MEGFONCMLPG
	{
		get
		{
			return MJCDHJFGGIO;
		}
		set
		{
			MJCDHJFGGIO = value;
		}
	}

	[DebuggerNonUserCode]
	public BPCALALJMBN MOLMKCBPIAH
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
	public string DNKINNAGKKE
	{
		get
		{
			return AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public long EBPECFDFKJL
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xB2*/;
		}
	}

	public BPCALALJMBN LOFOELMBDBM => MOLMKCBPIAH;

	public string IMBDBDFDNLH => DNKINNAGKKE;

	[DebuggerNonUserCode]
	public bool Equals(DELHKLOFMPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MEGFONCMLPG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MEGFONCMLPG);
		}
		if (MOLMKCBPIAH != BPCALALJMBN.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MOLMKCBPIAH);
		}
		if (DNKINNAGKKE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DNKINNAGKKE);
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
				MEGFONCMLPG = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				BIEBIKNGKIC = (BPCALALJMBN)NJLELAOLJLP.ReadEnum();
				break;
			case 26u:
				DNKINNAGKKE = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DELHKLOFMPN(DELHKLOFMPN FAGMGGJEEDO)
		: this()
	{
		MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DELHKLOFMPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MEGFONCMLPG != 0L)
			{
				MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH != BPCALALJMBN.None)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.DNKINNAGKKE.Length != 0)
			{
				DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DELHKLOFMPN);
	}

	public override long GetID()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
	}

	[DebuggerNonUserCode]
	public DELHKLOFMPN()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MEGFONCMLPG != 0L)
		{
			num ^= MEGFONCMLPG.GetHashCode();
		}
		if (MOLMKCBPIAH != BPCALALJMBN.None)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (DNKINNAGKKE.Length != 0)
		{
			num ^= DNKINNAGKKE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DELHKLOFMPN Clone()
	{
		return new DELHKLOFMPN(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MEGFONCMLPG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(MEGFONCMLPG);
		}
		if (MOLMKCBPIAH != BPCALALJMBN.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)MOLMKCBPIAH);
		}
		if (DNKINNAGKKE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(DNKINNAGKKE);
		}
	}
}
