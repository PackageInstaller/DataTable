using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DAELDFPNEOE : FNJFJGIKAEC, IMessage<DAELDFPNEOE>, IMessage, IEquatable<DAELDFPNEOE>, IDeepCloneable<DAELDFPNEOE>
{
	private static readonly MessageParser<DAELDFPNEOE> MMNJJHHIGGP = new MessageParser<DAELDFPNEOE>(() => new DAELDFPNEOE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HIBKJHLILPE = 2;

	private uint GMHKEPJKMIJ;

	public const int MGIBGLOFMKE = 3;

	private int GEJKHBKFOBA;

	public const int MPGMFAECONF = 4;

	private uint LFEBDCIHCLK;

	public const int ALODGGAHKGK = 5;

	private uint DCFJIMINKBC;

	[DebuggerNonUserCode]
	public static MessageParser<DAELDFPNEOE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAttachmentAttrbuteReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint AHJPDMPGKDO
	{
		get
		{
			return GMHKEPJKMIJ;
		}
		set
		{
			GMHKEPJKMIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int JCAAHICMBED
	{
		get
		{
			return GEJKHBKFOBA;
		}
		set
		{
			GEJKHBKFOBA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EPNLOMLHANN
	{
		get
		{
			return LFEBDCIHCLK;
		}
		set
		{
			LFEBDCIHCLK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GILJCABHHDL
	{
		get
		{
			return DCFJIMINKBC;
		}
		set
		{
			DCFJIMINKBC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OJJCJLIKPDE => AHJPDMPGKDO;

	public int FOILHCPIHLD => JCAAHICMBED;

	public uint LFCJNICELOF => EPNLOMLHANN;

	public uint LAHLKNPGAEJ => GILJCABHHDL;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DAELDFPNEOE Clone()
	{
		return new DAELDFPNEOE(this);
	}

	[DebuggerNonUserCode]
	public DAELDFPNEOE()
	{
	}

	[DebuggerNonUserCode]
	public DAELDFPNEOE(DAELDFPNEOE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GMHKEPJKMIJ = FAGMGGJEEDO.GMHKEPJKMIJ;
		GEJKHBKFOBA = FAGMGGJEEDO.GEJKHBKFOBA;
		LFEBDCIHCLK = FAGMGGJEEDO.LFEBDCIHCLK;
		DCFJIMINKBC = FAGMGGJEEDO.DCFJIMINKBC;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AHJPDMPGKDO != 0)
		{
			num ^= AHJPDMPGKDO.GetHashCode();
		}
		if (JCAAHICMBED != 0)
		{
			num ^= JCAAHICMBED.GetHashCode();
		}
		if (EPNLOMLHANN != 0)
		{
			num ^= EPNLOMLHANN.GetHashCode();
		}
		if (GILJCABHHDL != 0)
		{
			num ^= GILJCABHHDL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DAELDFPNEOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AHJPDMPGKDO != 0)
			{
				AHJPDMPGKDO = FAGMGGJEEDO.AHJPDMPGKDO;
			}
			if (FAGMGGJEEDO.JCAAHICMBED != 0)
			{
				JCAAHICMBED = FAGMGGJEEDO.JCAAHICMBED;
			}
			if (FAGMGGJEEDO.EPNLOMLHANN != 0)
			{
				EPNLOMLHANN = FAGMGGJEEDO.EPNLOMLHANN;
			}
			if (FAGMGGJEEDO.GILJCABHHDL != 0)
			{
				GILJCABHHDL = FAGMGGJEEDO.GILJCABHHDL;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DAELDFPNEOE FAGMGGJEEDO)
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
		if (AHJPDMPGKDO != FAGMGGJEEDO.AHJPDMPGKDO)
		{
			return false;
		}
		if (JCAAHICMBED != FAGMGGJEEDO.JCAAHICMBED)
		{
			return false;
		}
		if (EPNLOMLHANN != FAGMGGJEEDO.EPNLOMLHANN)
		{
			return false;
		}
		if (GILJCABHHDL != FAGMGGJEEDO.GILJCABHHDL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AHJPDMPGKDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHJPDMPGKDO);
		}
		if (JCAAHICMBED != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JCAAHICMBED);
		}
		if (EPNLOMLHANN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPNLOMLHANN);
		}
		if (GILJCABHHDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GILJCABHHDL);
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
		if (AHJPDMPGKDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AHJPDMPGKDO);
		}
		if (JCAAHICMBED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(JCAAHICMBED);
		}
		if (EPNLOMLHANN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EPNLOMLHANN);
		}
		if (GILJCABHHDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GILJCABHHDL);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				AHJPDMPGKDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JCAAHICMBED = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				EPNLOMLHANN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GILJCABHHDL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DAELDFPNEOE);
	}
}
