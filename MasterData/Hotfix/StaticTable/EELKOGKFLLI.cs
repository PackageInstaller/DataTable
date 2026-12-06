using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EELKOGKFLLI : FNJFJGIKAEC, IMessage<EELKOGKFLLI>, IMessage, IEquatable<EELKOGKFLLI>, IDeepCloneable<EELKOGKFLLI>
{
	private static readonly MessageParser<EELKOGKFLLI> MMNJJHHIGGP = new MessageParser<EELKOGKFLLI>(() => new EELKOGKFLLI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KFFMBDJNKKP = 2;

	private uint EACCAJKCJAG;

	public const int NMEJHFOEFIG = 3;

	private uint PHHKBLAPOLN;

	public const int GFMCFFIBJAO = 4;

	private string GJMLECLOIOD = "";

	[DebuggerNonUserCode]
	public static MessageParser<EELKOGKFLLI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SeasonColorReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PCHJHNEAPGG
	{
		get
		{
			return PHHKBLAPOLN;
		}
		set
		{
			PHHKBLAPOLN = value;
		}
	}

	[DebuggerNonUserCode]
	public string LFPLAOOIIHC
	{
		get
		{
			return GJMLECLOIOD;
		}
		set
		{
			GJMLECLOIOD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DJGPNFNMKKD => NEHAAJCANMG;

	public uint LGBKMADJNPD => PCHJHNEAPGG;

	public string DEMILDDLMBN => LFPLAOOIIHC;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EELKOGKFLLI(EELKOGKFLLI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		PHHKBLAPOLN = FAGMGGJEEDO.PHHKBLAPOLN;
		GJMLECLOIOD = FAGMGGJEEDO.GJMLECLOIOD;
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PCHJHNEAPGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				LFPLAOOIIHC = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EELKOGKFLLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.PCHJHNEAPGG != 0)
			{
				PCHJHNEAPGG = FAGMGGJEEDO.PCHJHNEAPGG;
			}
			if (FAGMGGJEEDO.LFPLAOOIIHC.Length != 0)
			{
				LFPLAOOIIHC = FAGMGGJEEDO.LFPLAOOIIHC;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EELKOGKFLLI FAGMGGJEEDO)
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
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (PCHJHNEAPGG != FAGMGGJEEDO.PCHJHNEAPGG)
		{
			return false;
		}
		if (LFPLAOOIIHC != FAGMGGJEEDO.LFPLAOOIIHC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EELKOGKFLLI);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (PCHJHNEAPGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PCHJHNEAPGG);
		}
		if (LFPLAOOIIHC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(LFPLAOOIIHC);
		}
	}

	[DebuggerNonUserCode]
	public EELKOGKFLLI()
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
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (PCHJHNEAPGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCHJHNEAPGG);
		}
		if (LFPLAOOIIHC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFPLAOOIIHC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EELKOGKFLLI Clone()
	{
		return new EELKOGKFLLI(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (PCHJHNEAPGG != 0)
		{
			num ^= PCHJHNEAPGG.GetHashCode();
		}
		if (LFPLAOOIIHC.Length != 0)
		{
			num ^= LFPLAOOIIHC.GetHashCode();
		}
		return num;
	}
}
