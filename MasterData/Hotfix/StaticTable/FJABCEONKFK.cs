using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FJABCEONKFK : FNJFJGIKAEC, IMessage<FJABCEONKFK>, IMessage, IEquatable<FJABCEONKFK>, IDeepCloneable<FJABCEONKFK>
{
	private static readonly MessageParser<FJABCEONKFK> MMNJJHHIGGP = new MessageParser<FJABCEONKFK>(() => new FJABCEONKFK());

	public const int NPLOJGLIMPJ = 1;

	private uint BPBFDECJNGD;

	public const int PHNCBOKILEF = 2;

	private string ICEJGMCDNAD = "";

	[DebuggerNonUserCode]
	public static MessageParser<FJABCEONKFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MNgameBicycleSettingReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HILHMKMPPIO
	{
		get
		{
			return BPBFDECJNGD;
		}
		set
		{
			BPBFDECJNGD = value;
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

	public uint GMIPMGAEFIL => HILHMKMPPIO;

	public string FPGEFLMBLHH => AEMIODFJKKJ;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HILHMKMPPIO != 0)
		{
			num ^= HILHMKMPPIO.GetHashCode();
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FJABCEONKFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HILHMKMPPIO != 0)
			{
				HILHMKMPPIO = FAGMGGJEEDO.HILHMKMPPIO;
			}
			if (FAGMGGJEEDO.AEMIODFJKKJ.Length != 0)
			{
				AEMIODFJKKJ = FAGMGGJEEDO.AEMIODFJKKJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HILHMKMPPIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HILHMKMPPIO);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEMIODFJKKJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FJABCEONKFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HILHMKMPPIO != FAGMGGJEEDO.HILHMKMPPIO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJABCEONKFK);
	}

	[DebuggerNonUserCode]
	public FJABCEONKFK(FJABCEONKFK FAGMGGJEEDO)
		: this()
	{
		BPBFDECJNGD = FAGMGGJEEDO.BPBFDECJNGD;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
	}

	public override long GetID()
	{
		return HILHMKMPPIO;
	}

	[DebuggerNonUserCode]
	public FJABCEONKFK()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HILHMKMPPIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HILHMKMPPIO);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(AEMIODFJKKJ);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				HILHMKMPPIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				AEMIODFJKKJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FJABCEONKFK Clone()
	{
		return new FJABCEONKFK(this);
	}
}
