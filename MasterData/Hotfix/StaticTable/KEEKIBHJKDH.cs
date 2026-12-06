using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KEEKIBHJKDH : FNJFJGIKAEC, IMessage<KEEKIBHJKDH>, IMessage, IEquatable<KEEKIBHJKDH>, IDeepCloneable<KEEKIBHJKDH>
{
	private static readonly MessageParser<KEEKIBHJKDH> MMNJJHHIGGP = new MessageParser<KEEKIBHJKDH>(() => new KEEKIBHJKDH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MGOBGABJPAH = 2;

	private uint ECDFHGINCPC;

	public const int FECAFGKABCD = 3;

	private uint PPNJPJKPFON;

	[DebuggerNonUserCode]
	public static MessageParser<KEEKIBHJKDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NHKILHANDGM
	{
		get
		{
			return PPNJPJKPFON;
		}
		set
		{
			PPNJPJKPFON = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public uint MLFBMALCFLC => NHKILHANDGM;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (NHKILHANDGM != 0)
		{
			num ^= NHKILHANDGM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KEEKIBHJKDH(KEEKIBHJKDH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		PPNJPJKPFON = FAGMGGJEEDO.PPNJPJKPFON;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEEKIBHJKDH);
	}

	[DebuggerNonUserCode]
	public KEEKIBHJKDH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KEEKIBHJKDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			if (FAGMGGJEEDO.NHKILHANDGM != 0)
			{
				NHKILHANDGM = FAGMGGJEEDO.NHKILHANDGM;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KEEKIBHJKDH Clone()
	{
		return new KEEKIBHJKDH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (NHKILHANDGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NHKILHANDGM);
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
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NHKILHANDGM = NJLELAOLJLP.ReadUInt32();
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
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (NHKILHANDGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHKILHANDGM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KEEKIBHJKDH FAGMGGJEEDO)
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
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (NHKILHANDGM != FAGMGGJEEDO.NHKILHANDGM)
		{
			return false;
		}
		return true;
	}
}
