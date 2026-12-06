using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AKHBHEAOCBC : FNJFJGIKAEC, IMessage<AKHBHEAOCBC>, IMessage, IEquatable<AKHBHEAOCBC>, IDeepCloneable<AKHBHEAOCBC>
{
	private static readonly MessageParser<AKHBHEAOCBC> MMNJJHHIGGP = new MessageParser<AKHBHEAOCBC>(() => new AKHBHEAOCBC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDELAJOIECE = 2;

	private uint BFPNPOCNICF;

	public const int HLBHKMEJPIG = 3;

	private uint OLIBIAPBFOM;

	[DebuggerNonUserCode]
	public static MessageParser<AKHBHEAOCBC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsCatalogueSubReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FFAHJOPCPBL
	{
		get
		{
			return BFPNPOCNICF;
		}
		set
		{
			BFPNPOCNICF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JGADINCEKHB
	{
		get
		{
			return OLIBIAPBFOM;
		}
		set
		{
			OLIBIAPBFOM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PGBOJOIBNEE => FFAHJOPCPBL;

	public uint JPFCMHEDDEJ => JGADINCEKHB;

	[DebuggerNonUserCode]
	public AKHBHEAOCBC(AKHBHEAOCBC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BFPNPOCNICF = FAGMGGJEEDO.BFPNPOCNICF;
		OLIBIAPBFOM = FAGMGGJEEDO.OLIBIAPBFOM;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FFAHJOPCPBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FFAHJOPCPBL);
		}
		if (JGADINCEKHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JGADINCEKHB);
		}
	}

	[DebuggerNonUserCode]
	public AKHBHEAOCBC Clone()
	{
		return new AKHBHEAOCBC(this);
	}

	[DebuggerNonUserCode]
	public AKHBHEAOCBC()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FFAHJOPCPBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFAHJOPCPBL);
		}
		if (JGADINCEKHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGADINCEKHB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FFAHJOPCPBL != 0)
		{
			num ^= FFAHJOPCPBL.GetHashCode();
		}
		if (JGADINCEKHB != 0)
		{
			num ^= JGADINCEKHB.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKHBHEAOCBC);
	}

	[DebuggerNonUserCode]
	public bool Equals(AKHBHEAOCBC FAGMGGJEEDO)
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
		if (FFAHJOPCPBL != FAGMGGJEEDO.FFAHJOPCPBL)
		{
			return false;
		}
		if (JGADINCEKHB != FAGMGGJEEDO.JGADINCEKHB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AKHBHEAOCBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FFAHJOPCPBL != 0)
			{
				FFAHJOPCPBL = FAGMGGJEEDO.FFAHJOPCPBL;
			}
			if (FAGMGGJEEDO.JGADINCEKHB != 0)
			{
				JGADINCEKHB = FAGMGGJEEDO.JGADINCEKHB;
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
				FFAHJOPCPBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JGADINCEKHB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
