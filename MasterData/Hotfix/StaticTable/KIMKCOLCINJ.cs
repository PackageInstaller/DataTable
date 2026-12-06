using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KIMKCOLCINJ : FNJFJGIKAEC, IMessage<KIMKCOLCINJ>, IMessage, IEquatable<KIMKCOLCINJ>, IDeepCloneable<KIMKCOLCINJ>
{
	private static readonly MessageParser<KIMKCOLCINJ> MMNJJHHIGGP = new MessageParser<KIMKCOLCINJ>(() => new KIMKCOLCINJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int NIIONJHDINK = 3;

	private uint PAKHBKBAFBN;

	public const int APIEEDLDCHE = 4;

	private uint CFKGPDKNMIA;

	[DebuggerNonUserCode]
	public static MessageParser<KIMKCOLCINJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleTrackReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HLENHFPIGJE
	{
		get
		{
			return PAKHBKBAFBN;
		}
		set
		{
			PAKHBKBAFBN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MFFJBBCMHMP
	{
		get
		{
			return CFKGPDKNMIA;
		}
		set
		{
			CFKGPDKNMIA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint LMCOACNPLMM => HLENHFPIGJE;

	public uint LIHMGAABBDM => MFFJBBCMHMP;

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
		if (HLENHFPIGJE != 0)
		{
			num ^= HLENHFPIGJE.GetHashCode();
		}
		if (MFFJBBCMHMP != 0)
		{
			num ^= MFFJBBCMHMP.GetHashCode();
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HLENHFPIGJE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MFFJBBCMHMP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KIMKCOLCINJ Clone()
	{
		return new KIMKCOLCINJ(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KIMKCOLCINJ FAGMGGJEEDO)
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
		if (HLENHFPIGJE != FAGMGGJEEDO.HLENHFPIGJE)
		{
			return false;
		}
		if (MFFJBBCMHMP != FAGMGGJEEDO.MFFJBBCMHMP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KIMKCOLCINJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KIMKCOLCINJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KIMKCOLCINJ FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.HLENHFPIGJE != 0)
			{
				HLENHFPIGJE = FAGMGGJEEDO.HLENHFPIGJE;
			}
			if (FAGMGGJEEDO.MFFJBBCMHMP != 0)
			{
				MFFJBBCMHMP = FAGMGGJEEDO.MFFJBBCMHMP;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KIMKCOLCINJ(KIMKCOLCINJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		PAKHBKBAFBN = FAGMGGJEEDO.PAKHBKBAFBN;
		CFKGPDKNMIA = FAGMGGJEEDO.CFKGPDKNMIA;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (HLENHFPIGJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLENHFPIGJE);
		}
		if (MFFJBBCMHMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFFJBBCMHMP);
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
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (HLENHFPIGJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HLENHFPIGJE);
		}
		if (MFFJBBCMHMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MFFJBBCMHMP);
		}
	}
}
