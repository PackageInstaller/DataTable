using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NCAOJAFHLNF : FNJFJGIKAEC, IMessage<NCAOJAFHLNF>, IMessage, IEquatable<NCAOJAFHLNF>, IDeepCloneable<NCAOJAFHLNF>
{
	private static readonly MessageParser<NCAOJAFHLNF> MMNJJHHIGGP = new MessageParser<NCAOJAFHLNF>(() => new NCAOJAFHLNF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BPCDEHOLMAG = 2;

	private uint OKCCKPNHEDM;

	[DebuggerNonUserCode]
	public static MessageParser<NCAOJAFHLNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoveTalentKeyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GFDOANFMECB
	{
		get
		{
			return OKCCKPNHEDM;
		}
		set
		{
			OKCCKPNHEDM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AIJFCOCOIDE => GFDOANFMECB;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NCAOJAFHLNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GFDOANFMECB != 0)
			{
				GFDOANFMECB = FAGMGGJEEDO.GFDOANFMECB;
			}
		}
	}

	[DebuggerNonUserCode]
	public NCAOJAFHLNF()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(NCAOJAFHLNF FAGMGGJEEDO)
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
		if (GFDOANFMECB != FAGMGGJEEDO.GFDOANFMECB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCAOJAFHLNF);
	}

	[DebuggerNonUserCode]
	public NCAOJAFHLNF(NCAOJAFHLNF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OKCCKPNHEDM = FAGMGGJEEDO.OKCCKPNHEDM;
	}

	[DebuggerNonUserCode]
	public NCAOJAFHLNF Clone()
	{
		return new NCAOJAFHLNF(this);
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
				GFDOANFMECB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GFDOANFMECB != 0)
		{
			num ^= GFDOANFMECB.GetHashCode();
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
		if (GFDOANFMECB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GFDOANFMECB);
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
		if (GFDOANFMECB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GFDOANFMECB);
		}
	}
}
