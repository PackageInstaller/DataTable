using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OAPAMHPIAOH : FNJFJGIKAEC, IMessage<OAPAMHPIAOH>, IMessage, IEquatable<OAPAMHPIAOH>, IDeepCloneable<OAPAMHPIAOH>
{
	private static readonly MessageParser<OAPAMHPIAOH> MMNJJHHIGGP = new MessageParser<OAPAMHPIAOH>(() => new OAPAMHPIAOH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PHNCBOKILEF = 2;

	private string ICEJGMCDNAD = "";

	public const int LBCOHOHLAIF = 3;

	private uint NADGKPJMGLO;

	public const int OCDBDFEIDAL = 4;

	private uint FGGAPIDLEFG;

	public const int GOAAKKGHJAH = 5;

	private string KEIPEDNIKOO = "";

	[DebuggerNonUserCode]
	public static MessageParser<OAPAMHPIAOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SummonedModelLgpReflection.Descriptor.MessageTypes.get_Item(0);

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

	[DebuggerNonUserCode]
	public uint OIFBAKHPBMN
	{
		get
		{
			return NADGKPJMGLO;
		}
		set
		{
			NADGKPJMGLO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HMGHBBIAACK
	{
		get
		{
			return FGGAPIDLEFG;
		}
		set
		{
			FGGAPIDLEFG = value;
		}
	}

	[DebuggerNonUserCode]
	public string BLLHJOOEFDC
	{
		get
		{
			return KEIPEDNIKOO;
		}
		set
		{
			KEIPEDNIKOO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FPGEFLMBLHH => AEMIODFJKKJ;

	public uint MOPNJLPPHFE => OIFBAKHPBMN;

	public uint FIELCEGMCNI => HMGHBBIAACK;

	public string MMOIDFJDFAI => BLLHJOOEFDC;

	[DebuggerNonUserCode]
	public OAPAMHPIAOH(OAPAMHPIAOH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
		NADGKPJMGLO = FAGMGGJEEDO.NADGKPJMGLO;
		FGGAPIDLEFG = FAGMGGJEEDO.FGGAPIDLEFG;
		KEIPEDNIKOO = FAGMGGJEEDO.KEIPEDNIKOO;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OAPAMHPIAOH);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		if (OIFBAKHPBMN != 0)
		{
			num ^= OIFBAKHPBMN.GetHashCode();
		}
		if (HMGHBBIAACK != 0)
		{
			num ^= HMGHBBIAACK.GetHashCode();
		}
		if (BLLHJOOEFDC.Length != 0)
		{
			num ^= BLLHJOOEFDC.GetHashCode();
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
				AEMIODFJKKJ = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				OIFBAKHPBMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HMGHBBIAACK = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				BLLHJOOEFDC = NJLELAOLJLP.ReadString();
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
		if (AEMIODFJKKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEMIODFJKKJ);
		}
		if (OIFBAKHPBMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIFBAKHPBMN);
		}
		if (HMGHBBIAACK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMGHBBIAACK);
		}
		if (BLLHJOOEFDC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BLLHJOOEFDC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(AEMIODFJKKJ);
		}
		if (OIFBAKHPBMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OIFBAKHPBMN);
		}
		if (HMGHBBIAACK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HMGHBBIAACK);
		}
		if (BLLHJOOEFDC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BLLHJOOEFDC);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OAPAMHPIAOH FAGMGGJEEDO)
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
		if (AEMIODFJKKJ != FAGMGGJEEDO.AEMIODFJKKJ)
		{
			return false;
		}
		if (OIFBAKHPBMN != FAGMGGJEEDO.OIFBAKHPBMN)
		{
			return false;
		}
		if (HMGHBBIAACK != FAGMGGJEEDO.HMGHBBIAACK)
		{
			return false;
		}
		if (BLLHJOOEFDC != FAGMGGJEEDO.BLLHJOOEFDC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OAPAMHPIAOH()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public OAPAMHPIAOH Clone()
	{
		return new OAPAMHPIAOH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OAPAMHPIAOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AEMIODFJKKJ.Length != 0)
			{
				AEMIODFJKKJ = FAGMGGJEEDO.AEMIODFJKKJ;
			}
			if (FAGMGGJEEDO.OIFBAKHPBMN != 0)
			{
				OIFBAKHPBMN = FAGMGGJEEDO.OIFBAKHPBMN;
			}
			if (FAGMGGJEEDO.HMGHBBIAACK != 0)
			{
				HMGHBBIAACK = FAGMGGJEEDO.HMGHBBIAACK;
			}
			if (FAGMGGJEEDO.BLLHJOOEFDC.Length != 0)
			{
				BLLHJOOEFDC = FAGMGGJEEDO.BLLHJOOEFDC;
			}
		}
	}
}
