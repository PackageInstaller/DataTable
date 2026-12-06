using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MAGALIHEEOD : FNJFJGIKAEC, IMessage<MAGALIHEEOD>, IMessage, IEquatable<MAGALIHEEOD>, IDeepCloneable<MAGALIHEEOD>
{
	private static readonly MessageParser<MAGALIHEEOD> MMNJJHHIGGP = new MessageParser<MAGALIHEEOD>(() => new MAGALIHEEOD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ODKOJNGEOPC = 2;

	private uint MHBENLJHMCO;

	[DebuggerNonUserCode]
	public static MessageParser<MAGALIHEEOD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreSidetagNewLabelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EICEDDJLIED
	{
		get
		{
			return MHBENLJHMCO;
		}
		set
		{
			MHBENLJHMCO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MDDMEIPDLPC => EICEDDJLIED;

	[DebuggerNonUserCode]
	public MAGALIHEEOD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MAGALIHEEOD);
	}

	[DebuggerNonUserCode]
	public bool Equals(MAGALIHEEOD FAGMGGJEEDO)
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
		if (EICEDDJLIED != FAGMGGJEEDO.EICEDDJLIED)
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
		if (EICEDDJLIED != 0)
		{
			num ^= EICEDDJLIED.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				EICEDDJLIED = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MAGALIHEEOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.EICEDDJLIED != 0)
			{
				EICEDDJLIED = FAGMGGJEEDO.EICEDDJLIED;
			}
		}
	}

	[DebuggerNonUserCode]
	public MAGALIHEEOD(MAGALIHEEOD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MHBENLJHMCO = FAGMGGJEEDO.MHBENLJHMCO;
	}

	[DebuggerNonUserCode]
	public MAGALIHEEOD Clone()
	{
		return new MAGALIHEEOD(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EICEDDJLIED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EICEDDJLIED);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EICEDDJLIED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EICEDDJLIED);
		}
	}
}
