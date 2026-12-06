using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MCIHNGKIJOG : FNJFJGIKAEC, IMessage<MCIHNGKIJOG>, IMessage, IEquatable<MCIHNGKIJOG>, IDeepCloneable<MCIHNGKIJOG>
{
	private static readonly MessageParser<MCIHNGKIJOG> MMNJJHHIGGP = new MessageParser<MCIHNGKIJOG>(() => new MCIHNGKIJOG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ODMLCPHIJOB = 2;

	private uint GBKLACOMLBN;

	public const int LAJALFJENKH = 3;

	private uint PIHDDFKBLJN;

	public const int JCPFIHABGJF = 4;

	private uint EBCFFIJJPBG;

	public const int DPFDPANKCPK = 5;

	private JHCFGJPMEPJ HJBDMFEPMLA;

	public const int FLADAEKBCMH = 6;

	private JPKBLHJDOAI BKCNHGHAKCB;

	[DebuggerNonUserCode]
	public static MessageParser<MCIHNGKIJOG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimTaskRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GBJCGLDIBON
	{
		get
		{
			return GBKLACOMLBN;
		}
		set
		{
			GBKLACOMLBN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ IEJMHKIGCLA
	{
		get
		{
			return HJBDMFEPMLA;
		}
		set
		{
			HJBDMFEPMLA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HJOKPHHKMIH
	{
		get
		{
			return BKCNHGHAKCB;
		}
		set
		{
			BKCNHGHAKCB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NNOIDBNBAEH => GBJCGLDIBON;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint PLBJLNMMDCI => FMGBEOFMIDM;

	public JHCFGJPMEPJ INKFIDIJJPN => IEJMHKIGCLA;

	public JPKBLHJDOAI MFPFPPNJBCF => HJOKPHHKMIH;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MCIHNGKIJOG);
	}

	[DebuggerNonUserCode]
	public MCIHNGKIJOG Clone()
	{
		return new MCIHNGKIJOG(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MCIHNGKIJOG()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GBJCGLDIBON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GBJCGLDIBON);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		if (HJBDMFEPMLA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IEJMHKIGCLA);
		}
		if (BKCNHGHAKCB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HJOKPHHKMIH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MCIHNGKIJOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GBJCGLDIBON != 0)
		{
			GBJCGLDIBON = FAGMGGJEEDO.GBJCGLDIBON;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
		{
			FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
		}
		if (FAGMGGJEEDO.HJBDMFEPMLA != null)
		{
			if (HJBDMFEPMLA == null)
			{
				HJBDMFEPMLA = new JHCFGJPMEPJ();
			}
			IEJMHKIGCLA.MergeFrom(FAGMGGJEEDO.IEJMHKIGCLA);
		}
		if (FAGMGGJEEDO.BKCNHGHAKCB != null)
		{
			if (BKCNHGHAKCB == null)
			{
				BKCNHGHAKCB = new JPKBLHJDOAI();
			}
			HJOKPHHKMIH.MergeFrom(FAGMGGJEEDO.HJOKPHHKMIH);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GBJCGLDIBON != 0)
		{
			num ^= GBJCGLDIBON.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		if (HJBDMFEPMLA != null)
		{
			num ^= IEJMHKIGCLA.GetHashCode();
		}
		if (BKCNHGHAKCB != null)
		{
			num ^= HJOKPHHKMIH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(MCIHNGKIJOG FAGMGGJEEDO)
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
		if (GBJCGLDIBON != FAGMGGJEEDO.GBJCGLDIBON)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (!object.Equals(IEJMHKIGCLA, FAGMGGJEEDO.IEJMHKIGCLA))
		{
			return false;
		}
		if (!object.Equals(HJOKPHHKMIH, FAGMGGJEEDO.HJOKPHHKMIH))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GBJCGLDIBON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GBJCGLDIBON);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		if (HJBDMFEPMLA != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(IEJMHKIGCLA);
		}
		if (BKCNHGHAKCB != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(HJOKPHHKMIH);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GBJCGLDIBON = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (HJBDMFEPMLA == null)
				{
					HJBDMFEPMLA = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(HJBDMFEPMLA);
				break;
			case 50u:
				if (BKCNHGHAKCB == null)
				{
					BKCNHGHAKCB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BKCNHGHAKCB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MCIHNGKIJOG(MCIHNGKIJOG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GBKLACOMLBN = FAGMGGJEEDO.GBKLACOMLBN;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		IEJMHKIGCLA = ((FAGMGGJEEDO.HJBDMFEPMLA != null) ? FAGMGGJEEDO.IEJMHKIGCLA.Clone() : null);
		HJOKPHHKMIH = ((FAGMGGJEEDO.BKCNHGHAKCB != null) ? FAGMGGJEEDO.HJOKPHHKMIH.Clone() : null);
	}
}
