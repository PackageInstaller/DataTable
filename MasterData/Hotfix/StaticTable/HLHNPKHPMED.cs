using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HLHNPKHPMED : FNJFJGIKAEC, IMessage<HLHNPKHPMED>, IMessage, IEquatable<HLHNPKHPMED>, IDeepCloneable<HLHNPKHPMED>
{
	private static readonly MessageParser<HLHNPKHPMED> MMNJJHHIGGP = new MessageParser<HLHNPKHPMED>(() => new HLHNPKHPMED());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int FJPFEILNBEN = 3;

	private uint MJDGMALLNGP;

	public const int DLIDOPPJGDH = 4;

	private uint HCBJODBMHIK;

	public const int HICBBLDPKBD = 5;

	private int KDKPALPABEE;

	[DebuggerNonUserCode]
	public static MessageParser<HLHNPKHPMED> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTechUpgradeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JCLGBGHFCPC
	{
		get
		{
			return MJDGMALLNGP;
		}
		set
		{
			MJDGMALLNGP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
		}
	}

	[DebuggerNonUserCode]
	public int LPBELJFFCCI
	{
		get
		{
			return KDKPALPABEE;
		}
		set
		{
			KDKPALPABEE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint BLKGMOMMADI => JCLGBGHFCPC;

	public uint BLBAOLKJKLI => DDFILLABJKL;

	public int DGHEHAMJDCI => LPBELJFFCCI;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HLHNPKHPMED(HLHNPKHPMED FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		MJDGMALLNGP = FAGMGGJEEDO.MJDGMALLNGP;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
		KDKPALPABEE = FAGMGGJEEDO.KDKPALPABEE;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HLHNPKHPMED);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (JCLGBGHFCPC != 0)
		{
			num ^= JCLGBGHFCPC.GetHashCode();
		}
		if (DDFILLABJKL != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		if (LPBELJFFCCI != 0)
		{
			num ^= LPBELJFFCCI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (JCLGBGHFCPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCLGBGHFCPC);
		}
		if (DDFILLABJKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDFILLABJKL);
		}
		if (LPBELJFFCCI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LPBELJFFCCI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HLHNPKHPMED Clone()
	{
		return new HLHNPKHPMED(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HLHNPKHPMED()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (JCLGBGHFCPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JCLGBGHFCPC);
		}
		if (DDFILLABJKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DDFILLABJKL);
		}
		if (LPBELJFFCCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(LPBELJFFCCI);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HLHNPKHPMED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.JCLGBGHFCPC != 0)
			{
				JCLGBGHFCPC = FAGMGGJEEDO.JCLGBGHFCPC;
			}
			if (FAGMGGJEEDO.DDFILLABJKL != 0)
			{
				DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
			}
			if (FAGMGGJEEDO.LPBELJFFCCI != 0)
			{
				LPBELJFFCCI = FAGMGGJEEDO.LPBELJFFCCI;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HLHNPKHPMED FAGMGGJEEDO)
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
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (JCLGBGHFCPC != FAGMGGJEEDO.JCLGBGHFCPC)
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
		{
			return false;
		}
		if (LPBELJFFCCI != FAGMGGJEEDO.LPBELJFFCCI)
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JCLGBGHFCPC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DDFILLABJKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LPBELJFFCCI = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}
}
