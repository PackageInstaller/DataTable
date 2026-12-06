using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FJOMJBJMJLB : FNJFJGIKAEC, IMessage<FJOMJBJMJLB>, IMessage, IEquatable<FJOMJBJMJLB>, IDeepCloneable<FJOMJBJMJLB>
{
	private static readonly MessageParser<FJOMJBJMJLB> MMNJJHHIGGP = new MessageParser<FJOMJBJMJLB>(() => new FJOMJBJMJLB());

	public const int GIMIGMCKJIG = 1;

	private uint BALMKAOKOCF;

	public const int GGCCBJCPKNA = 2;

	private string BPIMDINEKCP = "";

	public const int ONDBDMNBJLM = 3;

	private uint KJNLHPJOIAL;

	public const int DLIDOPPJGDH = 4;

	private string HCBJODBMHIK = "";

	public const int BEFICGPLLJB = 5;

	private string MMNBHONHEBI = "";

	public const int BHCKJLILJOH = 6;

	private uint LCEPNBKHNNL;

	[DebuggerNonUserCode]
	public static MessageParser<FJOMJBJMJLB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DialogOptionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CBJOFFMMNJP
	{
		get
		{
			return BALMKAOKOCF;
		}
		set
		{
			BALMKAOKOCF = value;
		}
	}

	[DebuggerNonUserCode]
	public string OKBCOBEAHGO
	{
		get
		{
			return BPIMDINEKCP;
		}
		set
		{
			BPIMDINEKCP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GIJACPNFDLI
	{
		get
		{
			return KJNLHPJOIAL;
		}
		set
		{
			KJNLHPJOIAL = value;
		}
	}

	[DebuggerNonUserCode]
	public string DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DELICBJCBLC
	{
		get
		{
			return MMNBHONHEBI;
		}
		set
		{
			MMNBHONHEBI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KAGLPGPKCOF
	{
		get
		{
			return LCEPNBKHNNL;
		}
		set
		{
			LCEPNBKHNNL = value;
		}
	}

	public uint MCJABGGPMHB => CBJOFFMMNJP;

	public string IDNKBMPLBGC => OKBCOBEAHGO;

	public uint AOILIMPLLND => GIJACPNFDLI;

	public string BLBAOLKJKLI => DDFILLABJKL;

	public string FINENFDIKFP => DELICBJCBLC;

	public uint NDAFGFIJEDL => KAGLPGPKCOF;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FJOMJBJMJLB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CBJOFFMMNJP != 0)
			{
				CBJOFFMMNJP = FAGMGGJEEDO.CBJOFFMMNJP;
			}
			if (FAGMGGJEEDO.OKBCOBEAHGO.Length != 0)
			{
				OKBCOBEAHGO = FAGMGGJEEDO.OKBCOBEAHGO;
			}
			if (FAGMGGJEEDO.GIJACPNFDLI != 0)
			{
				GIJACPNFDLI = FAGMGGJEEDO.GIJACPNFDLI;
			}
			if (FAGMGGJEEDO.DDFILLABJKL.Length != 0)
			{
				DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
			}
			if (FAGMGGJEEDO.DELICBJCBLC.Length != 0)
			{
				DELICBJCBLC = FAGMGGJEEDO.DELICBJCBLC;
			}
			if (FAGMGGJEEDO.KAGLPGPKCOF != 0)
			{
				KAGLPGPKCOF = FAGMGGJEEDO.KAGLPGPKCOF;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FJOMJBJMJLB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBJOFFMMNJP != FAGMGGJEEDO.CBJOFFMMNJP)
		{
			return false;
		}
		if (OKBCOBEAHGO != FAGMGGJEEDO.OKBCOBEAHGO)
		{
			return false;
		}
		if (GIJACPNFDLI != FAGMGGJEEDO.GIJACPNFDLI)
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
		{
			return false;
		}
		if (DELICBJCBLC != FAGMGGJEEDO.DELICBJCBLC)
		{
			return false;
		}
		if (KAGLPGPKCOF != FAGMGGJEEDO.KAGLPGPKCOF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBJOFFMMNJP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBJOFFMMNJP);
		}
		if (OKBCOBEAHGO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OKBCOBEAHGO);
		}
		if (GIJACPNFDLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIJACPNFDLI);
		}
		if (DDFILLABJKL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DDFILLABJKL);
		}
		if (DELICBJCBLC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DELICBJCBLC);
		}
		if (KAGLPGPKCOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAGLPGPKCOF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBJOFFMMNJP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBJOFFMMNJP);
		}
		if (OKBCOBEAHGO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OKBCOBEAHGO);
		}
		if (GIJACPNFDLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GIJACPNFDLI);
		}
		if (DDFILLABJKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DDFILLABJKL);
		}
		if (DELICBJCBLC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(DELICBJCBLC);
		}
		if (KAGLPGPKCOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KAGLPGPKCOF);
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
				CBJOFFMMNJP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				OKBCOBEAHGO = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				GIJACPNFDLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				DDFILLABJKL = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				DELICBJCBLC = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				KAGLPGPKCOF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FJOMJBJMJLB()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJOMJBJMJLB);
	}

	[DebuggerNonUserCode]
	public FJOMJBJMJLB Clone()
	{
		return new FJOMJBJMJLB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBJOFFMMNJP != 0)
		{
			num ^= CBJOFFMMNJP.GetHashCode();
		}
		if (OKBCOBEAHGO.Length != 0)
		{
			num ^= OKBCOBEAHGO.GetHashCode();
		}
		if (GIJACPNFDLI != 0)
		{
			num ^= GIJACPNFDLI.GetHashCode();
		}
		if (DDFILLABJKL.Length != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		if (DELICBJCBLC.Length != 0)
		{
			num ^= DELICBJCBLC.GetHashCode();
		}
		if (KAGLPGPKCOF != 0)
		{
			num ^= KAGLPGPKCOF.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return CBJOFFMMNJP;
	}

	[DebuggerNonUserCode]
	public FJOMJBJMJLB(FJOMJBJMJLB FAGMGGJEEDO)
		: this()
	{
		BALMKAOKOCF = FAGMGGJEEDO.BALMKAOKOCF;
		BPIMDINEKCP = FAGMGGJEEDO.BPIMDINEKCP;
		KJNLHPJOIAL = FAGMGGJEEDO.KJNLHPJOIAL;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
		MMNBHONHEBI = FAGMGGJEEDO.MMNBHONHEBI;
		LCEPNBKHNNL = FAGMGGJEEDO.LCEPNBKHNNL;
	}
}
