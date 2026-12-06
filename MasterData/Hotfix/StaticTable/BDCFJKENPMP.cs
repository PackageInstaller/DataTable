using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BDCFJKENPMP : FNJFJGIKAEC, IMessage<BDCFJKENPMP>, IMessage, IEquatable<BDCFJKENPMP>, IDeepCloneable<BDCFJKENPMP>
{
	private static readonly MessageParser<BDCFJKENPMP> MMNJJHHIGGP = new MessageParser<BDCFJKENPMP>(() => new BDCFJKENPMP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HOHNPMEEPCI = 2;

	private uint LLHICHBEACF;

	public const int HCOHDKJEGLB = 3;

	private uint KDMHOCADNGI;

	public const int POMDEBMIKJI = 4;

	private uint NKLKEKAAOHG;

	public const int HGDPAEDOMCG = 5;

	private uint NPLJLMHKGDE;

	public const int LAJALFJENKH = 6;

	private uint PIHDDFKBLJN;

	[DebuggerNonUserCode]
	public static MessageParser<BDCFJKENPMP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeRandomPoolReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HHPLEHHLHJN
	{
		get
		{
			return KDMHOCADNGI;
		}
		set
		{
			KDMHOCADNGI = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KFCIDDNGOFM => PAFCOOAMNJC;

	public uint OFKJHKMEIFI => HHPLEHHLHJN;

	public uint MFCEICGKLFP => CGKEMBLGKIA;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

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
		if (HHPLEHHLHJN != 0)
		{
			num ^= HHPLEHHLHJN.GetHashCode();
		}
		if (CGKEMBLGKIA != 0)
		{
			num ^= CGKEMBLGKIA.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(BDCFJKENPMP FAGMGGJEEDO)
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
		if (HHPLEHHLHJN != FAGMGGJEEDO.HHPLEHHLHJN)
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
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDCFJKENPMP);
	}

	[DebuggerNonUserCode]
	public BDCFJKENPMP(BDCFJKENPMP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LLHICHBEACF = FAGMGGJEEDO.LLHICHBEACF;
		KDMHOCADNGI = FAGMGGJEEDO.KDMHOCADNGI;
		NKLKEKAAOHG = FAGMGGJEEDO.NKLKEKAAOHG;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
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
		if (HHPLEHHLHJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHPLEHHLHJN);
		}
		if (CGKEMBLGKIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGKEMBLGKIA);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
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
		if (PAFCOOAMNJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PAFCOOAMNJC);
		}
		if (HHPLEHHLHJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HHPLEHHLHJN);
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
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
	}

	[DebuggerNonUserCode]
	public BDCFJKENPMP Clone()
	{
		return new BDCFJKENPMP(this);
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
				HHPLEHHLHJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CGKEMBLGKIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BDCFJKENPMP FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.HHPLEHHLHJN != 0)
			{
				HHPLEHHLHJN = FAGMGGJEEDO.HHPLEHHLHJN;
			}
			if (FAGMGGJEEDO.CGKEMBLGKIA != 0)
			{
				CGKEMBLGKIA = FAGMGGJEEDO.CGKEMBLGKIA;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
			if (FAGMGGJEEDO.IILPPJKCLIO != 0)
			{
				IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
			}
		}
	}

	[DebuggerNonUserCode]
	public BDCFJKENPMP()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
