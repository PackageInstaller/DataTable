using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KOAOMHEHHKJ : FNJFJGIKAEC, IMessage<KOAOMHEHHKJ>, IMessage, IEquatable<KOAOMHEHHKJ>, IDeepCloneable<KOAOMHEHHKJ>
{
	private static readonly MessageParser<KOAOMHEHHKJ> MMNJJHHIGGP = new MessageParser<KOAOMHEHHKJ>(() => new KOAOMHEHHKJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PJLHPANDILH = 2;

	private uint EDLGCCBPIED;

	public const int MGDLMHHOBGP = 3;

	private uint LKGHFLLBAKO;

	public const int INANPBNPMFL = 4;

	private uint PHLDPNANOMC;

	[DebuggerNonUserCode]
	public static MessageParser<KOAOMHEHHKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookProficiencyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JPBDNHPFPIA
	{
		get
		{
			return EDLGCCBPIED;
		}
		set
		{
			EDLGCCBPIED = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PJFNGJCKGNO
	{
		get
		{
			return LKGHFLLBAKO;
		}
		set
		{
			LKGHFLLBAKO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AFADMONGFLN
	{
		get
		{
			return PHLDPNANOMC;
		}
		set
		{
			PHLDPNANOMC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KKLANKLOFEM => JPBDNHPFPIA;

	public uint KGANJAHCBAI => PJFNGJCKGNO;

	public uint BBEGFEDNHJP => AFADMONGFLN;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KOAOMHEHHKJ);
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
		if (JPBDNHPFPIA != 0)
		{
			num ^= JPBDNHPFPIA.GetHashCode();
		}
		if (PJFNGJCKGNO != 0)
		{
			num ^= PJFNGJCKGNO.GetHashCode();
		}
		if (AFADMONGFLN != 0)
		{
			num ^= AFADMONGFLN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KOAOMHEHHKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JPBDNHPFPIA != 0)
			{
				JPBDNHPFPIA = FAGMGGJEEDO.JPBDNHPFPIA;
			}
			if (FAGMGGJEEDO.PJFNGJCKGNO != 0)
			{
				PJFNGJCKGNO = FAGMGGJEEDO.PJFNGJCKGNO;
			}
			if (FAGMGGJEEDO.AFADMONGFLN != 0)
			{
				AFADMONGFLN = FAGMGGJEEDO.AFADMONGFLN;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KOAOMHEHHKJ FAGMGGJEEDO)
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
		if (JPBDNHPFPIA != FAGMGGJEEDO.JPBDNHPFPIA)
		{
			return false;
		}
		if (PJFNGJCKGNO != FAGMGGJEEDO.PJFNGJCKGNO)
		{
			return false;
		}
		if (AFADMONGFLN != FAGMGGJEEDO.AFADMONGFLN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KOAOMHEHHKJ Clone()
	{
		return new KOAOMHEHHKJ(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JPBDNHPFPIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPBDNHPFPIA);
		}
		if (PJFNGJCKGNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PJFNGJCKGNO);
		}
		if (AFADMONGFLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AFADMONGFLN);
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
				JPBDNHPFPIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PJFNGJCKGNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AFADMONGFLN = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (JPBDNHPFPIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JPBDNHPFPIA);
		}
		if (PJFNGJCKGNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PJFNGJCKGNO);
		}
		if (AFADMONGFLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AFADMONGFLN);
		}
	}

	[DebuggerNonUserCode]
	public KOAOMHEHHKJ(KOAOMHEHHKJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EDLGCCBPIED = FAGMGGJEEDO.EDLGCCBPIED;
		LKGHFLLBAKO = FAGMGGJEEDO.LKGHFLLBAKO;
		PHLDPNANOMC = FAGMGGJEEDO.PHLDPNANOMC;
	}

	[DebuggerNonUserCode]
	public KOAOMHEHHKJ()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
