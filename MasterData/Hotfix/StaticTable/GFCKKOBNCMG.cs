using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GFCKKOBNCMG : FNJFJGIKAEC, IMessage<GFCKKOBNCMG>, IMessage, IEquatable<GFCKKOBNCMG>, IDeepCloneable<GFCKKOBNCMG>
{
	private static readonly MessageParser<GFCKKOBNCMG> MMNJJHHIGGP = new MessageParser<GFCKKOBNCMG>(() => new GFCKKOBNCMG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HKLELLBJJIJ = 2;

	private string EFNPLDPDBEL = "";

	[DebuggerNonUserCode]
	public static MessageParser<GFCKKOBNCMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneTalentNodeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OPPJLAANDMD
	{
		get
		{
			return EFNPLDPDBEL;
		}
		set
		{
			EFNPLDPDBEL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string EFKLPICPEEE => OPPJLAANDMD;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OPPJLAANDMD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OPPJLAANDMD);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GFCKKOBNCMG);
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
				OPPJLAANDMD = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GFCKKOBNCMG()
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
		if (OPPJLAANDMD.Length != 0)
		{
			num ^= OPPJLAANDMD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GFCKKOBNCMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OPPJLAANDMD.Length != 0)
			{
				OPPJLAANDMD = FAGMGGJEEDO.OPPJLAANDMD;
			}
		}
	}

	[DebuggerNonUserCode]
	public GFCKKOBNCMG Clone()
	{
		return new GFCKKOBNCMG(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(GFCKKOBNCMG FAGMGGJEEDO)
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
		if (OPPJLAANDMD != FAGMGGJEEDO.OPPJLAANDMD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GFCKKOBNCMG(GFCKKOBNCMG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EFNPLDPDBEL = FAGMGGJEEDO.EFNPLDPDBEL;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OPPJLAANDMD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OPPJLAANDMD);
		}
		return num;
	}
}
