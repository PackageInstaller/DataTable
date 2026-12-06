using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FCPMDGCFGBM : FNJFJGIKAEC, IMessage<FCPMDGCFGBM>, IMessage, IEquatable<FCPMDGCFGBM>, IDeepCloneable<FCPMDGCFGBM>
{
	private static readonly MessageParser<FCPMDGCFGBM> MMNJJHHIGGP = new MessageParser<FCPMDGCFGBM>(() => new FCPMDGCFGBM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HJGAMILCFKD = 2;

	private uint PHKICILMGIO;

	public const int FPKJGMFJIID = 3;

	private uint PJKNLKLMBEO;

	public const int KDNDIOKOEIB = 4;

	private JHCFGJPMEPJ CCBJIGCMCBH;

	public const int LJDIGCPOLIJ = 5;

	private bool CPLONJBABBD;

	public const int AKJNFJMFPNM = 6;

	private string GPIACIHCNIA = "";

	[DebuggerNonUserCode]
	public static MessageParser<FCPMDGCFGBM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackActivityPaidSignReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NGLFBDAEJCB
	{
		get
		{
			return PHKICILMGIO;
		}
		set
		{
			PHKICILMGIO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JIPCCPADALL
	{
		get
		{
			return PJKNLKLMBEO;
		}
		set
		{
			PJKNLKLMBEO = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ NLDIEBOKMDP
	{
		get
		{
			return CCBJIGCMCBH;
		}
		set
		{
			CCBJIGCMCBH = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FDLGLAJABDG
	{
		get
		{
			return CPLONJBABBD;
		}
		set
		{
			CPLONJBABBD = value;
		}
	}

	[DebuggerNonUserCode]
	public string CNPCBMAIIGG
	{
		get
		{
			return GPIACIHCNIA;
		}
		set
		{
			GPIACIHCNIA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BBHADLCJJBB => NGLFBDAEJCB;

	public uint NPFIMMGKEMM => JIPCCPADALL;

	public JHCFGJPMEPJ AGIAEBKPEIM => NLDIEBOKMDP;

	public bool JECGHOPJDOF => FDLGLAJABDG;

	public string AMAOCFJCGKA => CNPCBMAIIGG;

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
				NGLFBDAEJCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JIPCCPADALL = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (CCBJIGCMCBH == null)
				{
					CCBJIGCMCBH = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(CCBJIGCMCBH);
				break;
			case 40u:
				FDLGLAJABDG = NJLELAOLJLP.ReadBool();
				break;
			case 50u:
				CNPCBMAIIGG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FCPMDGCFGBM()
	{
	}

	[DebuggerNonUserCode]
	public FCPMDGCFGBM Clone()
	{
		return new FCPMDGCFGBM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCPMDGCFGBM);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FCPMDGCFGBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NGLFBDAEJCB != 0)
		{
			NGLFBDAEJCB = FAGMGGJEEDO.NGLFBDAEJCB;
		}
		if (FAGMGGJEEDO.JIPCCPADALL != 0)
		{
			JIPCCPADALL = FAGMGGJEEDO.JIPCCPADALL;
		}
		if (FAGMGGJEEDO.CCBJIGCMCBH != null)
		{
			if (CCBJIGCMCBH == null)
			{
				CCBJIGCMCBH = new JHCFGJPMEPJ();
			}
			NLDIEBOKMDP.MergeFrom(FAGMGGJEEDO.NLDIEBOKMDP);
		}
		if (FAGMGGJEEDO.FDLGLAJABDG)
		{
			FDLGLAJABDG = FAGMGGJEEDO.FDLGLAJABDG;
		}
		if (FAGMGGJEEDO.CNPCBMAIIGG.Length != 0)
		{
			CNPCBMAIIGG = FAGMGGJEEDO.CNPCBMAIIGG;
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
		if (NGLFBDAEJCB != 0)
		{
			num ^= NGLFBDAEJCB.GetHashCode();
		}
		if (JIPCCPADALL != 0)
		{
			num ^= JIPCCPADALL.GetHashCode();
		}
		if (CCBJIGCMCBH != null)
		{
			num ^= NLDIEBOKMDP.GetHashCode();
		}
		if (FDLGLAJABDG)
		{
			num ^= FDLGLAJABDG.GetHashCode();
		}
		if (CNPCBMAIIGG.Length != 0)
		{
			num ^= CNPCBMAIIGG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NGLFBDAEJCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGLFBDAEJCB);
		}
		if (JIPCCPADALL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIPCCPADALL);
		}
		if (CCBJIGCMCBH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLDIEBOKMDP);
		}
		if (FDLGLAJABDG)
		{
			num += 2;
		}
		if (CNPCBMAIIGG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CNPCBMAIIGG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FCPMDGCFGBM(FCPMDGCFGBM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PHKICILMGIO = FAGMGGJEEDO.PHKICILMGIO;
		PJKNLKLMBEO = FAGMGGJEEDO.PJKNLKLMBEO;
		NLDIEBOKMDP = ((FAGMGGJEEDO.CCBJIGCMCBH != null) ? FAGMGGJEEDO.NLDIEBOKMDP.Clone() : null);
		CPLONJBABBD = FAGMGGJEEDO.CPLONJBABBD;
		GPIACIHCNIA = FAGMGGJEEDO.GPIACIHCNIA;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NGLFBDAEJCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NGLFBDAEJCB);
		}
		if (JIPCCPADALL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JIPCCPADALL);
		}
		if (CCBJIGCMCBH != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NLDIEBOKMDP);
		}
		if (FDLGLAJABDG)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(FDLGLAJABDG);
		}
		if (CNPCBMAIIGG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(CNPCBMAIIGG);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(FCPMDGCFGBM FAGMGGJEEDO)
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
		if (NGLFBDAEJCB != FAGMGGJEEDO.NGLFBDAEJCB)
		{
			return false;
		}
		if (JIPCCPADALL != FAGMGGJEEDO.JIPCCPADALL)
		{
			return false;
		}
		if (!object.Equals(NLDIEBOKMDP, FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (FDLGLAJABDG != FAGMGGJEEDO.FDLGLAJABDG)
		{
			return false;
		}
		if (CNPCBMAIIGG != FAGMGGJEEDO.CNPCBMAIIGG)
		{
			return false;
		}
		return true;
	}
}
