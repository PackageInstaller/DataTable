using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JFAAHOMLJBK : FNJFJGIKAEC, IMessage<JFAAHOMLJBK>, IMessage, IEquatable<JFAAHOMLJBK>, IDeepCloneable<JFAAHOMLJBK>
{
	private static readonly MessageParser<JFAAHOMLJBK> MMNJJHHIGGP = new MessageParser<JFAAHOMLJBK>(() => new JFAAHOMLJBK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int GJIINPACIGJ = 3;

	private uint NJKAPIGDONI;

	[DebuggerNonUserCode]
	public static MessageParser<JFAAHOMLJBK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LovePropertyGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ECHJCDHMGHK
	{
		get
		{
			return NJKAPIGDONI;
		}
		set
		{
			NJKAPIGDONI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint FKHILEHKBOL => ECHJCDHMGHK;

	[DebuggerNonUserCode]
	public JFAAHOMLJBK()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (ECHJCDHMGHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ECHJCDHMGHK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JFAAHOMLJBK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.ECHJCDHMGHK != 0)
			{
				ECHJCDHMGHK = FAGMGGJEEDO.ECHJCDHMGHK;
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
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (ECHJCDHMGHK != 0)
		{
			num ^= ECHJCDHMGHK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JFAAHOMLJBK Clone()
	{
		return new JFAAHOMLJBK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JFAAHOMLJBK FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (ECHJCDHMGHK != FAGMGGJEEDO.ECHJCDHMGHK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JFAAHOMLJBK(JFAAHOMLJBK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		NJKAPIGDONI = FAGMGGJEEDO.NJKAPIGDONI;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (ECHJCDHMGHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ECHJCDHMGHK);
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
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ECHJCDHMGHK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFAAHOMLJBK);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
