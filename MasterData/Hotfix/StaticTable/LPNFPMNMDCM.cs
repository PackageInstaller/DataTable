using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LPNFPMNMDCM : FNJFJGIKAEC, IMessage<LPNFPMNMDCM>, IMessage, IEquatable<LPNFPMNMDCM>, IDeepCloneable<LPNFPMNMDCM>
{
	private static readonly MessageParser<LPNFPMNMDCM> MMNJJHHIGGP = new MessageParser<LPNFPMNMDCM>(() => new LPNFPMNMDCM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JPAMGCGFLCP = 2;

	private uint PHOKLJMPBMO;

	public const int KHLLKGABKOE = 3;

	private uint DCAHDIFBIOI;

	public const int HGDPAEDOMCG = 4;

	private uint NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public static MessageParser<LPNFPMNMDCM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeShopPoolReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DCCFMHOILIF
	{
		get
		{
			return PHOKLJMPBMO;
		}
		set
		{
			PHOKLJMPBMO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLFJFHKMJDB
	{
		get
		{
			return DCAHDIFBIOI;
		}
		set
		{
			DCAHDIFBIOI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EKMKFFBEBDG => DCCFMHOILIF;

	public uint HEBFFNLBPHH => NLFJFHKMJDB;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LPNFPMNMDCM);
	}

	[DebuggerNonUserCode]
	public bool Equals(LPNFPMNMDCM FAGMGGJEEDO)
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
		if (DCCFMHOILIF != FAGMGGJEEDO.DCCFMHOILIF)
		{
			return false;
		}
		if (NLFJFHKMJDB != FAGMGGJEEDO.NLFJFHKMJDB)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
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
		if (DCCFMHOILIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCCFMHOILIF);
		}
		if (NLFJFHKMJDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLFJFHKMJDB);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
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
			case 16u:
				DCCFMHOILIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLFJFHKMJDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LPNFPMNMDCM()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LPNFPMNMDCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DCCFMHOILIF != 0)
			{
				DCCFMHOILIF = FAGMGGJEEDO.DCCFMHOILIF;
			}
			if (FAGMGGJEEDO.NLFJFHKMJDB != 0)
			{
				NLFJFHKMJDB = FAGMGGJEEDO.NLFJFHKMJDB;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
		}
	}

	[DebuggerNonUserCode]
	public LPNFPMNMDCM(LPNFPMNMDCM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PHOKLJMPBMO = FAGMGGJEEDO.PHOKLJMPBMO;
		DCAHDIFBIOI = FAGMGGJEEDO.DCAHDIFBIOI;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DCCFMHOILIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DCCFMHOILIF);
		}
		if (NLFJFHKMJDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLFJFHKMJDB);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
	}

	[DebuggerNonUserCode]
	public LPNFPMNMDCM Clone()
	{
		return new LPNFPMNMDCM(this);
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
		if (DCCFMHOILIF != 0)
		{
			num ^= DCCFMHOILIF.GetHashCode();
		}
		if (NLFJFHKMJDB != 0)
		{
			num ^= NLFJFHKMJDB.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		return num;
	}
}
