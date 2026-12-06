using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AOGGHLDHKLF : FNJFJGIKAEC, IMessage<AOGGHLDHKLF>, IMessage, IEquatable<AOGGHLDHKLF>, IDeepCloneable<AOGGHLDHKLF>
{
	private static readonly MessageParser<AOGGHLDHKLF> MMNJJHHIGGP = new MessageParser<AOGGHLDHKLF>(() => new AOGGHLDHKLF());

	public const int JBEJHFCMLMN = 1;

	private long MJCDHJFGGIO;

	public const int CGDKGKOBJIG = 2;

	private int ONDFOCDEIHM;

	public const int HPCHJACPFEB = 3;

	private static readonly FieldCodec<long> MHIPALOKAHL = FieldCodec.ForInt64(26u);

	private readonly RepeatedField<long> MGEECKPFKEA = new RepeatedField<long>();

	[DebuggerNonUserCode]
	public static MessageParser<AOGGHLDHKLF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SkillFrameConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int JBKOCGAADFA
	{
		get
		{
			return ONDFOCDEIHM;
		}
		set
		{
			ONDFOCDEIHM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<long> CNCOJIPMJAE => MGEECKPFKEA;

	public unsafe long EBPECFDFKJL
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xE4*/;
		}
	}

	public int PMPFKPHJBBP => JBKOCGAADFA;

	public RepeatedField<long> MBIFIDOGKPJ => CNCOJIPMJAE;

	[DebuggerNonUserCode]
	public AOGGHLDHKLF Clone()
	{
		return new AOGGHLDHKLF(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MEGFONCMLPG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MEGFONCMLPG);
		}
		if (JBKOCGAADFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JBKOCGAADFA);
		}
		return num + MGEECKPFKEA.CalculateSize(MHIPALOKAHL);
	}

	public unsafe override long GetID()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE4*/;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AOGGHLDHKLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MEGFONCMLPG != 0L)
			{
				MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
			}
			if (FAGMGGJEEDO.JBKOCGAADFA != 0)
			{
				JBKOCGAADFA = FAGMGGJEEDO.JBKOCGAADFA;
			}
			MGEECKPFKEA.Add(FAGMGGJEEDO.MGEECKPFKEA);
		}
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
				JBKOCGAADFA = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
			case 26u:
				MGEECKPFKEA.AddEntriesFrom(NJLELAOLJLP, MHIPALOKAHL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(AOGGHLDHKLF FAGMGGJEEDO)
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
		if (JBKOCGAADFA != FAGMGGJEEDO.JBKOCGAADFA)
		{
			return false;
		}
		if (!MGEECKPFKEA.Equals(FAGMGGJEEDO.MGEECKPFKEA))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AOGGHLDHKLF(AOGGHLDHKLF FAGMGGJEEDO)
		: this()
	{
		MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
		ONDFOCDEIHM = FAGMGGJEEDO.ONDFOCDEIHM;
		MGEECKPFKEA = FAGMGGJEEDO.MGEECKPFKEA.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MEGFONCMLPG != 0L)
		{
			num ^= MEGFONCMLPG.GetHashCode();
		}
		if (JBKOCGAADFA != 0)
		{
			num ^= JBKOCGAADFA.GetHashCode();
		}
		return num ^ MGEECKPFKEA.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AOGGHLDHKLF()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MEGFONCMLPG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(MEGFONCMLPG);
		}
		if (JBKOCGAADFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(JBKOCGAADFA);
		}
		MGEECKPFKEA.WriteTo(PIDKCNDGKEF, MHIPALOKAHL);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOGGHLDHKLF);
	}
}
