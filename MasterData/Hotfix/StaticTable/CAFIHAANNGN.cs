using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CAFIHAANNGN : FNJFJGIKAEC, IMessage<CAFIHAANNGN>, IMessage, IEquatable<CAFIHAANNGN>, IDeepCloneable<CAFIHAANNGN>
{
	private static readonly MessageParser<CAFIHAANNGN> MMNJJHHIGGP = new MessageParser<CAFIHAANNGN>(() => new CAFIHAANNGN());

	public const int HPNIODLGAOG = 1;

	private uint BMPMAPIDJFC;

	public const int BCMOPBGHFIP = 2;

	private uint IOFKHBHHCFI;

	public const int CJFMDKKHNMC = 3;

	private string EFHFLEPFFPD = "";

	[DebuggerNonUserCode]
	public static MessageParser<CAFIHAANNGN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PolarityAffixReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OPCMPLDLBAO
	{
		get
		{
			return BMPMAPIDJFC;
		}
		set
		{
			BMPMAPIDJFC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ALANNAHGEMD
	{
		get
		{
			return IOFKHBHHCFI;
		}
		set
		{
			IOFKHBHHCFI = value;
		}
	}

	[DebuggerNonUserCode]
	public string JCHCLFFNDMP
	{
		get
		{
			return EFHFLEPFFPD;
		}
		set
		{
			EFHFLEPFFPD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint HPICMCINAHB => OPCMPLDLBAO;

	public uint EAPFDAKKLIM => ALANNAHGEMD;

	public string POMDFPFOHMK => JCHCLFFNDMP;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OPCMPLDLBAO != 0)
		{
			num ^= OPCMPLDLBAO.GetHashCode();
		}
		if (ALANNAHGEMD != 0)
		{
			num ^= ALANNAHGEMD.GetHashCode();
		}
		if (JCHCLFFNDMP.Length != 0)
		{
			num ^= JCHCLFFNDMP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CAFIHAANNGN(CAFIHAANNGN FAGMGGJEEDO)
		: this()
	{
		BMPMAPIDJFC = FAGMGGJEEDO.BMPMAPIDJFC;
		IOFKHBHHCFI = FAGMGGJEEDO.IOFKHBHHCFI;
		EFHFLEPFFPD = FAGMGGJEEDO.EFHFLEPFFPD;
	}

	[DebuggerNonUserCode]
	public bool Equals(CAFIHAANNGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OPCMPLDLBAO != FAGMGGJEEDO.OPCMPLDLBAO)
		{
			return false;
		}
		if (ALANNAHGEMD != FAGMGGJEEDO.ALANNAHGEMD)
		{
			return false;
		}
		if (JCHCLFFNDMP != FAGMGGJEEDO.JCHCLFFNDMP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public CAFIHAANNGN Clone()
	{
		return new CAFIHAANNGN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CAFIHAANNGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OPCMPLDLBAO != 0)
			{
				OPCMPLDLBAO = FAGMGGJEEDO.OPCMPLDLBAO;
			}
			if (FAGMGGJEEDO.ALANNAHGEMD != 0)
			{
				ALANNAHGEMD = FAGMGGJEEDO.ALANNAHGEMD;
			}
			if (FAGMGGJEEDO.JCHCLFFNDMP.Length != 0)
			{
				JCHCLFFNDMP = FAGMGGJEEDO.JCHCLFFNDMP;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CAFIHAANNGN);
	}

	[DebuggerNonUserCode]
	public CAFIHAANNGN()
	{
	}

	public override long GetID()
	{
		return OPCMPLDLBAO;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OPCMPLDLBAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPCMPLDLBAO);
		}
		if (ALANNAHGEMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ALANNAHGEMD);
		}
		if (JCHCLFFNDMP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JCHCLFFNDMP);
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
				OPCMPLDLBAO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ALANNAHGEMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				JCHCLFFNDMP = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OPCMPLDLBAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OPCMPLDLBAO);
		}
		if (ALANNAHGEMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ALANNAHGEMD);
		}
		if (JCHCLFFNDMP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(JCHCLFFNDMP);
		}
	}
}
