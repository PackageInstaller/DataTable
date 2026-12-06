using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HADAAECEBKH : FNJFJGIKAEC, IMessage<HADAAECEBKH>, IMessage, IEquatable<HADAAECEBKH>, IDeepCloneable<HADAAECEBKH>
{
	private static readonly MessageParser<HADAAECEBKH> MMNJJHHIGGP = new MessageParser<HADAAECEBKH>(() => new HADAAECEBKH());

	public const int IENAGMOFHMJ = 1;

	private uint MFMAMAEONKN;

	public const int DKCFNHKNGNO = 2;

	private uint IFMLDEINKPI;

	public const int FGOBALFKMFD = 3;

	private uint MDDIKBIEEPH;

	[DebuggerNonUserCode]
	public static MessageParser<HADAAECEBKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HandmadeConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MACDHOKOAPG
	{
		get
		{
			return MFMAMAEONKN;
		}
		set
		{
			MFMAMAEONKN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KNEAHGFHHEF
	{
		get
		{
			return IFMLDEINKPI;
		}
		set
		{
			IFMLDEINKPI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PFCBDIIMFFP
	{
		get
		{
			return MDDIKBIEEPH;
		}
		set
		{
			MDDIKBIEEPH = value;
		}
	}

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public HADAAECEBKH(HADAAECEBKH FAGMGGJEEDO)
		: this()
	{
		MFMAMAEONKN = FAGMGGJEEDO.MFMAMAEONKN;
		IFMLDEINKPI = FAGMGGJEEDO.IFMLDEINKPI;
		MDDIKBIEEPH = FAGMGGJEEDO.MDDIKBIEEPH;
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
		if (MACDHOKOAPG != 0)
		{
			num ^= MACDHOKOAPG.GetHashCode();
		}
		if (KNEAHGFHHEF != 0)
		{
			num ^= KNEAHGFHHEF.GetHashCode();
		}
		if (PFCBDIIMFFP != 0)
		{
			num ^= PFCBDIIMFFP.GetHashCode();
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
				MACDHOKOAPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KNEAHGFHHEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PFCBDIIMFFP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HADAAECEBKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MACDHOKOAPG != 0)
			{
				MACDHOKOAPG = FAGMGGJEEDO.MACDHOKOAPG;
			}
			if (FAGMGGJEEDO.KNEAHGFHHEF != 0)
			{
				KNEAHGFHHEF = FAGMGGJEEDO.KNEAHGFHHEF;
			}
			if (FAGMGGJEEDO.PFCBDIIMFFP != 0)
			{
				PFCBDIIMFFP = FAGMGGJEEDO.PFCBDIIMFFP;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MACDHOKOAPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MACDHOKOAPG);
		}
		if (KNEAHGFHHEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KNEAHGFHHEF);
		}
		if (PFCBDIIMFFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PFCBDIIMFFP);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HADAAECEBKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MACDHOKOAPG != FAGMGGJEEDO.MACDHOKOAPG)
		{
			return false;
		}
		if (KNEAHGFHHEF != FAGMGGJEEDO.KNEAHGFHHEF)
		{
			return false;
		}
		if (PFCBDIIMFFP != FAGMGGJEEDO.PFCBDIIMFFP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HADAAECEBKH);
	}

	[DebuggerNonUserCode]
	public HADAAECEBKH()
	{
	}

	[DebuggerNonUserCode]
	public HADAAECEBKH Clone()
	{
		return new HADAAECEBKH(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MACDHOKOAPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MACDHOKOAPG);
		}
		if (KNEAHGFHHEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNEAHGFHHEF);
		}
		if (PFCBDIIMFFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFCBDIIMFFP);
		}
		return num;
	}
}
