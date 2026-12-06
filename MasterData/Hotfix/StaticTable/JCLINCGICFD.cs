using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JCLINCGICFD : FNJFJGIKAEC, IMessage<JCLINCGICFD>, IMessage, IEquatable<JCLINCGICFD>, IDeepCloneable<JCLINCGICFD>
{
	private static readonly MessageParser<JCLINCGICFD> MMNJJHHIGGP = new MessageParser<JCLINCGICFD>(() => new JCLINCGICFD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HOHNPMEEPCI = 2;

	private uint LLHICHBEACF;

	public const int PJMDAACLLLI = 3;

	private uint BOIFIBIGJHD;

	public const int POMDEBMIKJI = 4;

	private uint NKLKEKAAOHG;

	public const int HGDPAEDOMCG = 5;

	private uint NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public static MessageParser<JCLINCGICFD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeChipPoolReflection.Descriptor.MessageTypes.get_Item(0);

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

	[DebuggerNonUserCode]
	public uint CDMPNDFNAMH
	{
		get
		{
			return BOIFIBIGJHD;
		}
		set
		{
			BOIFIBIGJHD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CGKEMBLGKIA
	{
		get
		{
			return NKLKEKAAOHG;
		}
		set
		{
			NKLKEKAAOHG = value;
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

	public uint KFCIDDNGOFM => PAFCOOAMNJC;

	public uint EJPAFNHIGIC => CDMPNDFNAMH;

	public uint MFCEICGKLFP => CGKEMBLGKIA;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PAFCOOAMNJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PAFCOOAMNJC);
		}
		if (CDMPNDFNAMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CDMPNDFNAMH);
		}
		if (CGKEMBLGKIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CGKEMBLGKIA);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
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
		if (PAFCOOAMNJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PAFCOOAMNJC);
		}
		if (CDMPNDFNAMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDMPNDFNAMH);
		}
		if (CGKEMBLGKIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGKEMBLGKIA);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(JCLINCGICFD FAGMGGJEEDO)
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
		if (PAFCOOAMNJC != FAGMGGJEEDO.PAFCOOAMNJC)
		{
			return false;
		}
		if (CDMPNDFNAMH != FAGMGGJEEDO.CDMPNDFNAMH)
		{
			return false;
		}
		if (CGKEMBLGKIA != FAGMGGJEEDO.CGKEMBLGKIA)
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
				PAFCOOAMNJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CDMPNDFNAMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CGKEMBLGKIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JCLINCGICFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PAFCOOAMNJC != 0)
			{
				PAFCOOAMNJC = FAGMGGJEEDO.PAFCOOAMNJC;
			}
			if (FAGMGGJEEDO.CDMPNDFNAMH != 0)
			{
				CDMPNDFNAMH = FAGMGGJEEDO.CDMPNDFNAMH;
			}
			if (FAGMGGJEEDO.CGKEMBLGKIA != 0)
			{
				CGKEMBLGKIA = FAGMGGJEEDO.CGKEMBLGKIA;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
		}
	}

	[DebuggerNonUserCode]
	public JCLINCGICFD Clone()
	{
		return new JCLINCGICFD(this);
	}

	[DebuggerNonUserCode]
	public JCLINCGICFD(JCLINCGICFD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LLHICHBEACF = FAGMGGJEEDO.LLHICHBEACF;
		BOIFIBIGJHD = FAGMGGJEEDO.BOIFIBIGJHD;
		NKLKEKAAOHG = FAGMGGJEEDO.NKLKEKAAOHG;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JCLINCGICFD()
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
		if (PAFCOOAMNJC != 0)
		{
			num ^= PAFCOOAMNJC.GetHashCode();
		}
		if (CDMPNDFNAMH != 0)
		{
			num ^= CDMPNDFNAMH.GetHashCode();
		}
		if (CGKEMBLGKIA != 0)
		{
			num ^= CGKEMBLGKIA.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JCLINCGICFD);
	}
}
