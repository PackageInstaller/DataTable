using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JEIKLAEFOEM : FNJFJGIKAEC, IMessage<JEIKLAEFOEM>, IMessage, IEquatable<JEIKLAEFOEM>, IDeepCloneable<JEIKLAEFOEM>
{
	private static readonly MessageParser<JEIKLAEFOEM> MMNJJHHIGGP = new MessageParser<JEIKLAEFOEM>(() => new JEIKLAEFOEM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int LGJGEALGIBK = 4;

	private uint JCGGNJMJEHE;

	public const int PCKADDHIOPD = 5;

	private uint AEBKPGKDMMC;

	public const int JINEFPGPIIK = 6;

	private uint FPLFHCFDGCF;

	[DebuggerNonUserCode]
	public static MessageParser<JEIKLAEFOEM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventLandReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HKLEHDCGJPI
	{
		get
		{
			return AEBKPGKDMMC;
		}
		set
		{
			AEBKPGKDMMC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LIHAPFMLMLL
	{
		get
		{
			return FPLFHCFDGCF;
		}
		set
		{
			FPLFHCFDGCF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint CFPDINLKEEA => OOPCDMFNNIE;

	public uint MJIAHKDKDDI => HKLEHDCGJPI;

	public uint AGPAHNIFMMA => LIHAPFMLMLL;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JEIKLAEFOEM);
	}

	[DebuggerNonUserCode]
	public JEIKLAEFOEM Clone()
	{
		return new JEIKLAEFOEM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (HKLEHDCGJPI != 0)
		{
			num ^= HKLEHDCGJPI.GetHashCode();
		}
		if (LIHAPFMLMLL != 0)
		{
			num ^= LIHAPFMLMLL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(JEIKLAEFOEM FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (HKLEHDCGJPI != FAGMGGJEEDO.HKLEHDCGJPI)
		{
			return false;
		}
		if (LIHAPFMLMLL != FAGMGGJEEDO.LIHAPFMLMLL)
		{
			return false;
		}
		return true;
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HKLEHDCGJPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LIHAPFMLMLL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JEIKLAEFOEM(JEIKLAEFOEM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		AEBKPGKDMMC = FAGMGGJEEDO.AEBKPGKDMMC;
		FPLFHCFDGCF = FAGMGGJEEDO.FPLFHCFDGCF;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (HKLEHDCGJPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HKLEHDCGJPI);
		}
		if (LIHAPFMLMLL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIHAPFMLMLL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JEIKLAEFOEM()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JEIKLAEFOEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.HKLEHDCGJPI != 0)
			{
				HKLEHDCGJPI = FAGMGGJEEDO.HKLEHDCGJPI;
			}
			if (FAGMGGJEEDO.LIHAPFMLMLL != 0)
			{
				LIHAPFMLMLL = FAGMGGJEEDO.LIHAPFMLMLL;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (HKLEHDCGJPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HKLEHDCGJPI);
		}
		if (LIHAPFMLMLL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LIHAPFMLMLL);
		}
	}
}
