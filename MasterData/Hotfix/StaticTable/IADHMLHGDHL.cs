using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IADHMLHGDHL : FNJFJGIKAEC, IMessage<IADHMLHGDHL>, IMessage, IEquatable<IADHMLHGDHL>, IDeepCloneable<IADHMLHGDHL>
{
	private static readonly MessageParser<IADHMLHGDHL> MMNJJHHIGGP = new MessageParser<IADHMLHGDHL>(() => new IADHMLHGDHL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OIOIAIJKDPD = 2;

	private uint PBIAOLFIJOP;

	public const int NIEDNMCBEID = 3;

	private uint HFAKAOFCGGP;

	public const int IFMHKNBNMJK = 4;

	private uint BDILPOIONID;

	public const int HGDPAEDOMCG = 5;

	private uint NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public static MessageParser<IADHMLHGDHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CandycatchItemDropReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CMPFBMAGEAL
	{
		get
		{
			return HFAKAOFCGGP;
		}
		set
		{
			HFAKAOFCGGP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FGAKPHNLNMP
	{
		get
		{
			return BDILPOIONID;
		}
		set
		{
			BDILPOIONID = value;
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

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint DMANGDCIMGF => CMPFBMAGEAL;

	public uint PHMPHBLCBPO => FGAKPHNLNMP;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	[DebuggerNonUserCode]
	public IADHMLHGDHL Clone()
	{
		return new IADHMLHGDHL(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (CMPFBMAGEAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CMPFBMAGEAL);
		}
		if (FGAKPHNLNMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FGAKPHNLNMP);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IADHMLHGDHL);
	}

	[DebuggerNonUserCode]
	public IADHMLHGDHL(IADHMLHGDHL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		HFAKAOFCGGP = FAGMGGJEEDO.HFAKAOFCGGP;
		BDILPOIONID = FAGMGGJEEDO.BDILPOIONID;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
	}

	[DebuggerNonUserCode]
	public bool Equals(IADHMLHGDHL FAGMGGJEEDO)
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
		if (CMPFBMAGEAL != FAGMGGJEEDO.CMPFBMAGEAL)
		{
			return false;
		}
		if (FGAKPHNLNMP != FAGMGGJEEDO.FGAKPHNLNMP)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public IADHMLHGDHL()
	{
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
		if (CMPFBMAGEAL != 0)
		{
			num ^= CMPFBMAGEAL.GetHashCode();
		}
		if (FGAKPHNLNMP != 0)
		{
			num ^= FGAKPHNLNMP.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IADHMLHGDHL FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.CMPFBMAGEAL != 0)
			{
				CMPFBMAGEAL = FAGMGGJEEDO.CMPFBMAGEAL;
			}
			if (FAGMGGJEEDO.FGAKPHNLNMP != 0)
			{
				FGAKPHNLNMP = FAGMGGJEEDO.FGAKPHNLNMP;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CMPFBMAGEAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FGAKPHNLNMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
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
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (CMPFBMAGEAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMPFBMAGEAL);
		}
		if (FGAKPHNLNMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGAKPHNLNMP);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		return num;
	}
}
