using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class POHANAFGAHE : FNJFJGIKAEC, IMessage<POHANAFGAHE>, IMessage, IEquatable<POHANAFGAHE>, IDeepCloneable<POHANAFGAHE>
{
	private static readonly MessageParser<POHANAFGAHE> MMNJJHHIGGP = new MessageParser<POHANAFGAHE>(() => new POHANAFGAHE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JOAFKFJJCGG = 2;

	private string FMGCIAGBCCH = "";

	[DebuggerNonUserCode]
	public static MessageParser<POHANAFGAHE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GoogleAchievementReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string KMHOLMCHMEO
	{
		get
		{
			return FMGCIAGBCCH;
		}
		set
		{
			FMGCIAGBCCH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string PODOJACIOPM => KMHOLMCHMEO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POHANAFGAHE);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KMHOLMCHMEO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(KMHOLMCHMEO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(POHANAFGAHE FAGMGGJEEDO)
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
		if (KMHOLMCHMEO != FAGMGGJEEDO.KMHOLMCHMEO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KMHOLMCHMEO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KMHOLMCHMEO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public POHANAFGAHE(POHANAFGAHE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FMGCIAGBCCH = FAGMGGJEEDO.FMGCIAGBCCH;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KMHOLMCHMEO.Length != 0)
		{
			num ^= KMHOLMCHMEO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public POHANAFGAHE Clone()
	{
		return new POHANAFGAHE(this);
	}

	[DebuggerNonUserCode]
	public POHANAFGAHE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(POHANAFGAHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KMHOLMCHMEO.Length != 0)
			{
				KMHOLMCHMEO = FAGMGGJEEDO.KMHOLMCHMEO;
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
			case 18u:
				KMHOLMCHMEO = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
