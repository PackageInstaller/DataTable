using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EIGBJPFBEHD : FNJFJGIKAEC, IMessage<EIGBJPFBEHD>, IMessage, IEquatable<EIGBJPFBEHD>, IDeepCloneable<EIGBJPFBEHD>
{
	private static readonly MessageParser<EIGBJPFBEHD> MMNJJHHIGGP = new MessageParser<EIGBJPFBEHD>(() => new EIGBJPFBEHD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ADJBPFMOIBG = 2;

	private uint GKINFPBIHFL;

	public const int DLJPHHIFAEM = 3;

	private uint CGDKPIPLKMF;

	public const int HGDPAEDOMCG = 4;

	private uint NPLJLMHKGDE;

	public const int HOHNPMEEPCI = 5;

	private uint LLHICHBEACF;

	[DebuggerNonUserCode]
	public static MessageParser<EIGBJPFBEHD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2NodeRandomReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BNDEJBEBNNH
	{
		get
		{
			return GKINFPBIHFL;
		}
		set
		{
			GKINFPBIHFL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IHAAMANEKNM
	{
		get
		{
			return CGDKPIPLKMF;
		}
		set
		{
			CGDKPIPLKMF = value;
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

	[DebuggerNonUserCode]
	public uint PAFCOOAMNJC
	{
		get
		{
			return LLHICHBEACF;
		}
		set
		{
			LLHICHBEACF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OBEPKIONOOC => BNDEJBEBNNH;

	public uint MEOBLINMHAE => IHAAMANEKNM;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public uint KFCIDDNGOFM => PAFCOOAMNJC;

	[DebuggerNonUserCode]
	public EIGBJPFBEHD(EIGBJPFBEHD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GKINFPBIHFL = FAGMGGJEEDO.GKINFPBIHFL;
		CGDKPIPLKMF = FAGMGGJEEDO.CGDKPIPLKMF;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		LLHICHBEACF = FAGMGGJEEDO.LLHICHBEACF;
	}

	[DebuggerNonUserCode]
	public bool Equals(EIGBJPFBEHD FAGMGGJEEDO)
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
		if (BNDEJBEBNNH != FAGMGGJEEDO.BNDEJBEBNNH)
		{
			return false;
		}
		if (IHAAMANEKNM != FAGMGGJEEDO.IHAAMANEKNM)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (PAFCOOAMNJC != FAGMGGJEEDO.PAFCOOAMNJC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EIGBJPFBEHD()
	{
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
				BNDEJBEBNNH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IHAAMANEKNM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PAFCOOAMNJC = NJLELAOLJLP.ReadUInt32();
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
		if (BNDEJBEBNNH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNDEJBEBNNH);
		}
		if (IHAAMANEKNM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHAAMANEKNM);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (PAFCOOAMNJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PAFCOOAMNJC);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EIGBJPFBEHD Clone()
	{
		return new EIGBJPFBEHD(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EIGBJPFBEHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BNDEJBEBNNH != 0)
			{
				BNDEJBEBNNH = FAGMGGJEEDO.BNDEJBEBNNH;
			}
			if (FAGMGGJEEDO.IHAAMANEKNM != 0)
			{
				IHAAMANEKNM = FAGMGGJEEDO.IHAAMANEKNM;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
			if (FAGMGGJEEDO.PAFCOOAMNJC != 0)
			{
				PAFCOOAMNJC = FAGMGGJEEDO.PAFCOOAMNJC;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BNDEJBEBNNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BNDEJBEBNNH);
		}
		if (IHAAMANEKNM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IHAAMANEKNM);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (PAFCOOAMNJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PAFCOOAMNJC);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EIGBJPFBEHD);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BNDEJBEBNNH != 0)
		{
			num ^= BNDEJBEBNNH.GetHashCode();
		}
		if (IHAAMANEKNM != 0)
		{
			num ^= IHAAMANEKNM.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (PAFCOOAMNJC != 0)
		{
			num ^= PAFCOOAMNJC.GetHashCode();
		}
		return num;
	}
}
