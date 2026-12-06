using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PHJLMNOALBH : FNJFJGIKAEC, IMessage<PHJLMNOALBH>, IMessage, IEquatable<PHJLMNOALBH>, IDeepCloneable<PHJLMNOALBH>
{
	private static readonly MessageParser<PHJLMNOALBH> MMNJJHHIGGP = new MessageParser<PHJLMNOALBH>(() => new PHJLMNOALBH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HOJBFLJHNCA = 2;

	private uint BEKKJMFMAEI;

	[DebuggerNonUserCode]
	public static MessageParser<PHJLMNOALBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAisysAssaultCommonReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PGEEMIEMJEP
	{
		get
		{
			return BEKKJMFMAEI;
		}
		set
		{
			BEKKJMFMAEI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EHAEEKKDCLO => PGEEMIEMJEP;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PGEEMIEMJEP != 0)
		{
			num ^= PGEEMIEMJEP.GetHashCode();
		}
		return num;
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
		if (PGEEMIEMJEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGEEMIEMJEP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PHJLMNOALBH(PHJLMNOALBH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BEKKJMFMAEI = FAGMGGJEEDO.BEKKJMFMAEI;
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
				PGEEMIEMJEP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PHJLMNOALBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PGEEMIEMJEP != 0)
			{
				PGEEMIEMJEP = FAGMGGJEEDO.PGEEMIEMJEP;
			}
		}
	}

	[DebuggerNonUserCode]
	public PHJLMNOALBH()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PGEEMIEMJEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PGEEMIEMJEP);
		}
	}

	[DebuggerNonUserCode]
	public PHJLMNOALBH Clone()
	{
		return new PHJLMNOALBH(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(PHJLMNOALBH FAGMGGJEEDO)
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
		if (PGEEMIEMJEP != FAGMGGJEEDO.PGEEMIEMJEP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PHJLMNOALBH);
	}
}
