using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ABIKKKHAJBD : FNJFJGIKAEC, IMessage<ABIKKKHAJBD>, IMessage, IEquatable<ABIKKKHAJBD>, IDeepCloneable<ABIKKKHAJBD>, OCKHJIPBLAO
{
	private static readonly MessageParser<ABIKKKHAJBD> MMNJJHHIGGP = new MessageParser<ABIKKKHAJBD>(() => new ABIKKKHAJBD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CKKJNFPOIEF = 2;

	private string DEMNKNDBLGH = "";

	public const int HBMIPMKNBGH = 3;

	private string GNBNPLPFOKN = "";

	public const int PHNCBOKILEF = 4;

	private string ICEJGMCDNAD = "";

	private DKKCLPNLJGG NGDNEDIHLNP;

	[DebuggerNonUserCode]
	public static MessageParser<ABIKKKHAJBD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleEffectConditionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string AMAINBNGKAK
	{
		get
		{
			return DEMNKNDBLGH;
		}
		set
		{
			DEMNKNDBLGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EOHBKAJBJOF
	{
		get
		{
			return GNBNPLPFOKN;
		}
		set
		{
			GNBNPLPFOKN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AEMIODFJKKJ
	{
		get
		{
			return ICEJGMCDNAD;
		}
		set
		{
			ICEJGMCDNAD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FJPEDDJOIPP => AMAINBNGKAK;

	public string KOCPCLDBBOI => EOHBKAJBJOF;

	public string FPGEFLMBLHH => AEMIODFJKKJ;

	public DKKCLPNLJGG MLGAODMLFIH
	{
		get
		{
			if (NGDNEDIHLNP == null)
			{
				NGDNEDIHLNP = DKKCLPNLJGG.CPHAJOBJLKL(AMAINBNGKAK);
			}
			return NGDNEDIHLNP;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(AMAINBNGKAK);
		}
		if (EOHBKAJBJOF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(EOHBKAJBJOF);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(AEMIODFJKKJ);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ABIKKKHAJBD);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ABIKKKHAJBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AMAINBNGKAK.Length != 0)
			{
				AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
			}
			if (FAGMGGJEEDO.EOHBKAJBJOF.Length != 0)
			{
				EOHBKAJBJOF = FAGMGGJEEDO.EOHBKAJBJOF;
			}
			if (FAGMGGJEEDO.AEMIODFJKKJ.Length != 0)
			{
				AEMIODFJKKJ = FAGMGGJEEDO.AEMIODFJKKJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ABIKKKHAJBD FAGMGGJEEDO)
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
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		if (EOHBKAJBJOF != FAGMGGJEEDO.EOHBKAJBJOF)
		{
			return false;
		}
		if (AEMIODFJKKJ != FAGMGGJEEDO.AEMIODFJKKJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMAINBNGKAK);
		}
		if (EOHBKAJBJOF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EOHBKAJBJOF);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEMIODFJKKJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ABIKKKHAJBD()
	{
	}

	[DebuggerNonUserCode]
	public ABIKKKHAJBD Clone()
	{
		return new ABIKKKHAJBD(this);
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
				AMAINBNGKAK = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				EOHBKAJBJOF = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				AEMIODFJKKJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ABIKKKHAJBD(ABIKKKHAJBD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
		GNBNPLPFOKN = FAGMGGJEEDO.GNBNPLPFOKN;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
	}

	public void Init()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		if (EOHBKAJBJOF.Length != 0)
		{
			num ^= EOHBKAJBJOF.GetHashCode();
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		return num;
	}
}
