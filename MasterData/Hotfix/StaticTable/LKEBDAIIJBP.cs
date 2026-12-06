using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LKEBDAIIJBP : FNJFJGIKAEC, IMessage<LKEBDAIIJBP>, IMessage, IEquatable<LKEBDAIIJBP>, IDeepCloneable<LKEBDAIIJBP>
{
	private static readonly MessageParser<LKEBDAIIJBP> MMNJJHHIGGP = new MessageParser<LKEBDAIIJBP>(() => new LKEBDAIIJBP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IJOHHPAKNAH = 2;

	private uint CIDOELBLMKE;

	public const int MKJKNFNAMOF = 3;

	private uint PNJPANECDMI;

	public const int DDNOOFPIBPB = 4;

	private uint GOEPJGEDFHL;

	[DebuggerNonUserCode]
	public static MessageParser<LKEBDAIIJBP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructureStaffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JDENBCGBGMD
	{
		get
		{
			return CIDOELBLMKE;
		}
		set
		{
			CIDOELBLMKE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JDGMGGDMBBP
	{
		get
		{
			return PNJPANECDMI;
		}
		set
		{
			PNJPANECDMI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ODAIENNLODI
	{
		get
		{
			return GOEPJGEDFHL;
		}
		set
		{
			GOEPJGEDFHL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LCMCHJLEIDE => JDENBCGBGMD;

	public uint FOJNFBJPGNN => JDGMGGDMBBP;

	public uint GLLBFJCICLG => ODAIENNLODI;

	[DebuggerNonUserCode]
	public LKEBDAIIJBP(LKEBDAIIJBP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CIDOELBLMKE = FAGMGGJEEDO.CIDOELBLMKE;
		PNJPANECDMI = FAGMGGJEEDO.PNJPANECDMI;
		GOEPJGEDFHL = FAGMGGJEEDO.GOEPJGEDFHL;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JDENBCGBGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JDENBCGBGMD);
		}
		if (JDGMGGDMBBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JDGMGGDMBBP);
		}
		if (ODAIENNLODI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ODAIENNLODI);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(LKEBDAIIJBP FAGMGGJEEDO)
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
		if (JDENBCGBGMD != FAGMGGJEEDO.JDENBCGBGMD)
		{
			return false;
		}
		if (JDGMGGDMBBP != FAGMGGJEEDO.JDGMGGDMBBP)
		{
			return false;
		}
		if (ODAIENNLODI != FAGMGGJEEDO.ODAIENNLODI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LKEBDAIIJBP Clone()
	{
		return new LKEBDAIIJBP(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JDENBCGBGMD != 0)
		{
			num ^= JDENBCGBGMD.GetHashCode();
		}
		if (JDGMGGDMBBP != 0)
		{
			num ^= JDGMGGDMBBP.GetHashCode();
		}
		if (ODAIENNLODI != 0)
		{
			num ^= ODAIENNLODI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LKEBDAIIJBP()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LKEBDAIIJBP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JDENBCGBGMD != 0)
			{
				JDENBCGBGMD = FAGMGGJEEDO.JDENBCGBGMD;
			}
			if (FAGMGGJEEDO.JDGMGGDMBBP != 0)
			{
				JDGMGGDMBBP = FAGMGGJEEDO.JDGMGGDMBBP;
			}
			if (FAGMGGJEEDO.ODAIENNLODI != 0)
			{
				ODAIENNLODI = FAGMGGJEEDO.ODAIENNLODI;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKEBDAIIJBP);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JDENBCGBGMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JDGMGGDMBBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ODAIENNLODI = NJLELAOLJLP.ReadUInt32();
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
		if (JDENBCGBGMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JDENBCGBGMD);
		}
		if (JDGMGGDMBBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JDGMGGDMBBP);
		}
		if (ODAIENNLODI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODAIENNLODI);
		}
		return num;
	}
}
