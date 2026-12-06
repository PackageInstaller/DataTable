using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FPKJKNCBJOL : FNJFJGIKAEC, IMessage<FPKJKNCBJOL>, IMessage, IEquatable<FPKJKNCBJOL>, IDeepCloneable<FPKJKNCBJOL>
{
	private static readonly MessageParser<FPKJKNCBJOL> MMNJJHHIGGP = new MessageParser<FPKJKNCBJOL>(() => new FPKJKNCBJOL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OIOIAIJKDPD = 2;

	private uint PBIAOLFIJOP;

	public const int LPEKPOFFHHE = 3;

	private string LPHOHAIHMPN = "";

	public const int NEFAKGLHODB = 4;

	private string EPKHCPMMPJP = "";

	[DebuggerNonUserCode]
	public static MessageParser<FPKJKNCBJOL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GenderItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public string HDNBBEBKMCF
	{
		get
		{
			return LPHOHAIHMPN;
		}
		set
		{
			LPHOHAIHMPN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NELFPIEJFNI
	{
		get
		{
			return EPKHCPMMPJP;
		}
		set
		{
			EPKHCPMMPJP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public string KLDCPADPDLH => HDNBBEBKMCF;

	public string JJFOMLMDIKM => NELFPIEJFNI;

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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				HDNBBEBKMCF = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				NELFPIEJFNI = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FPKJKNCBJOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.HDNBBEBKMCF.Length != 0)
			{
				HDNBBEBKMCF = FAGMGGJEEDO.HDNBBEBKMCF;
			}
			if (FAGMGGJEEDO.NELFPIEJFNI.Length != 0)
			{
				NELFPIEJFNI = FAGMGGJEEDO.NELFPIEJFNI;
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
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (HDNBBEBKMCF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HDNBBEBKMCF);
		}
		if (NELFPIEJFNI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NELFPIEJFNI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPKJKNCBJOL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (HDNBBEBKMCF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HDNBBEBKMCF);
		}
		if (NELFPIEJFNI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(NELFPIEJFNI);
		}
	}

	[DebuggerNonUserCode]
	public FPKJKNCBJOL Clone()
	{
		return new FPKJKNCBJOL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FPKJKNCBJOL FAGMGGJEEDO)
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
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (HDNBBEBKMCF != FAGMGGJEEDO.HDNBBEBKMCF)
		{
			return false;
		}
		if (NELFPIEJFNI != FAGMGGJEEDO.NELFPIEJFNI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (HDNBBEBKMCF.Length != 0)
		{
			num ^= HDNBBEBKMCF.GetHashCode();
		}
		if (NELFPIEJFNI.Length != 0)
		{
			num ^= NELFPIEJFNI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FPKJKNCBJOL()
	{
	}

	[DebuggerNonUserCode]
	public FPKJKNCBJOL(FPKJKNCBJOL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		LPHOHAIHMPN = FAGMGGJEEDO.LPHOHAIHMPN;
		EPKHCPMMPJP = FAGMGGJEEDO.EPKHCPMMPJP;
	}
}
