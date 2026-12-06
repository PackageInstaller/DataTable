using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HDOBDCIDCPP : FNJFJGIKAEC, IMessage<HDOBDCIDCPP>, IMessage, IEquatable<HDOBDCIDCPP>, IDeepCloneable<HDOBDCIDCPP>
{
	private static readonly MessageParser<HDOBDCIDCPP> MMNJJHHIGGP = new MessageParser<HDOBDCIDCPP>(() => new HDOBDCIDCPP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CHJLIEMIOEH = 2;

	private uint GNNCFECACID;

	[DebuggerNonUserCode]
	public static MessageParser<HDOBDCIDCPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ProductRecommendByProductReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FPLAAHCJOOB
	{
		get
		{
			return GNNCFECACID;
		}
		set
		{
			GNNCFECACID = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LNBOMMMIEAB => FPLAAHCJOOB;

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
				FPLAAHCJOOB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HDOBDCIDCPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FPLAAHCJOOB != 0)
			{
				FPLAAHCJOOB = FAGMGGJEEDO.FPLAAHCJOOB;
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
		if (FPLAAHCJOOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPLAAHCJOOB);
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
		if (FPLAAHCJOOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FPLAAHCJOOB);
		}
	}

	[DebuggerNonUserCode]
	public HDOBDCIDCPP(HDOBDCIDCPP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GNNCFECACID = FAGMGGJEEDO.GNNCFECACID;
	}

	[DebuggerNonUserCode]
	public bool Equals(HDOBDCIDCPP FAGMGGJEEDO)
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
		if (FPLAAHCJOOB != FAGMGGJEEDO.FPLAAHCJOOB)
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

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HDOBDCIDCPP Clone()
	{
		return new HDOBDCIDCPP(this);
	}

	[DebuggerNonUserCode]
	public HDOBDCIDCPP()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FPLAAHCJOOB != 0)
		{
			num ^= FPLAAHCJOOB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HDOBDCIDCPP);
	}
}
