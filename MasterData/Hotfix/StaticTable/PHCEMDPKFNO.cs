using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PHCEMDPKFNO : FNJFJGIKAEC, IMessage<PHCEMDPKFNO>, IMessage, IEquatable<PHCEMDPKFNO>, IDeepCloneable<PHCEMDPKFNO>
{
	private static readonly MessageParser<PHCEMDPKFNO> MMNJJHHIGGP = new MessageParser<PHCEMDPKFNO>(() => new PHCEMDPKFNO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HCDNCLMFJHB = 2;

	private string HMFNOMPBFAL = "";

	[DebuggerNonUserCode]
	public static MessageParser<PHCEMDPKFNO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEmojiGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BKCMIIAHHBL
	{
		get
		{
			return HMFNOMPBFAL;
		}
		set
		{
			HMFNOMPBFAL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string CHLEKDFJPNO => BKCMIIAHHBL;

	[DebuggerNonUserCode]
	public PHCEMDPKFNO Clone()
	{
		return new PHCEMDPKFNO(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PHCEMDPKFNO()
	{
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
			case 18u:
				BKCMIIAHHBL = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PHCEMDPKFNO);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PHCEMDPKFNO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BKCMIIAHHBL.Length != 0)
			{
				BKCMIIAHHBL = FAGMGGJEEDO.BKCMIIAHHBL;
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
		if (BKCMIIAHHBL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BKCMIIAHHBL);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PHCEMDPKFNO FAGMGGJEEDO)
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
		if (BKCMIIAHHBL != FAGMGGJEEDO.BKCMIIAHHBL)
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
		if (BKCMIIAHHBL.Length != 0)
		{
			num ^= BKCMIIAHHBL.GetHashCode();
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
		if (BKCMIIAHHBL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BKCMIIAHHBL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PHCEMDPKFNO(PHCEMDPKFNO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HMFNOMPBFAL = FAGMGGJEEDO.HMFNOMPBFAL;
	}
}
