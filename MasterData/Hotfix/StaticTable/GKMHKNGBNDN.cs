using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GKMHKNGBNDN : FNJFJGIKAEC, IMessage<GKMHKNGBNDN>, IMessage, IEquatable<GKMHKNGBNDN>, IDeepCloneable<GKMHKNGBNDN>
{
	private static readonly MessageParser<GKMHKNGBNDN> MMNJJHHIGGP = new MessageParser<GKMHKNGBNDN>(() => new GKMHKNGBNDN());

	public const int LGGHMEGCALN = 1;

	private uint MJLALMLBKDN;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	[DebuggerNonUserCode]
	public static MessageParser<GKMHKNGBNDN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMapGroupLinkReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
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

	public uint DPDJMCJOHHP => OBABGIKACIM;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	[DebuggerNonUserCode]
	public bool Equals(GKMHKNGBNDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GKMHKNGBNDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKMHKNGBNDN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		return num;
	}

	public override long GetID()
	{
		return OBABGIKACIM;
	}

	[DebuggerNonUserCode]
	public GKMHKNGBNDN(GKMHKNGBNDN FAGMGGJEEDO)
		: this()
	{
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GKMHKNGBNDN()
	{
	}

	[DebuggerNonUserCode]
	public GKMHKNGBNDN Clone()
	{
		return new GKMHKNGBNDN(this);
	}
}
