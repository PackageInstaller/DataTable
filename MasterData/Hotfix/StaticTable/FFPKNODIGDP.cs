using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FFPKNODIGDP : FNJFJGIKAEC, IMessage<FFPKNODIGDP>, IMessage, IEquatable<FFPKNODIGDP>, IDeepCloneable<FFPKNODIGDP>
{
	private static readonly MessageParser<FFPKNODIGDP> MMNJJHHIGGP = new MessageParser<FFPKNODIGDP>(() => new FFPKNODIGDP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FHJKBCIEDLG = 2;

	private uint CJHDCGMEFHH;

	[DebuggerNonUserCode]
	public static MessageParser<FFPKNODIGDP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TimingTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MCEJNNKAPCH
	{
		get
		{
			return CJHDCGMEFHH;
		}
		set
		{
			CJHDCGMEFHH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PKEGLMIMGBJ => MCEJNNKAPCH;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FFPKNODIGDP()
	{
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
		if (MCEJNNKAPCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCEJNNKAPCH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FFPKNODIGDP Clone()
	{
		return new FFPKNODIGDP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FFPKNODIGDP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MCEJNNKAPCH != 0)
			{
				MCEJNNKAPCH = FAGMGGJEEDO.MCEJNNKAPCH;
			}
		}
	}

	[DebuggerNonUserCode]
	public FFPKNODIGDP(FFPKNODIGDP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CJHDCGMEFHH = FAGMGGJEEDO.CJHDCGMEFHH;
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
				MCEJNNKAPCH = NJLELAOLJLP.ReadUInt32();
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
		if (MCEJNNKAPCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCEJNNKAPCH);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FFPKNODIGDP FAGMGGJEEDO)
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
		if (MCEJNNKAPCH != FAGMGGJEEDO.MCEJNNKAPCH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MCEJNNKAPCH != 0)
		{
			num ^= MCEJNNKAPCH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFPKNODIGDP);
	}
}
