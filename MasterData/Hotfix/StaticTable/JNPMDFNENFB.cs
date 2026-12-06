using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JNPMDFNENFB : FNJFJGIKAEC, IMessage<JNPMDFNENFB>, IMessage, IEquatable<JNPMDFNENFB>, IDeepCloneable<JNPMDFNENFB>
{
	private static readonly MessageParser<JNPMDFNENFB> MMNJJHHIGGP = new MessageParser<JNPMDFNENFB>(() => new JNPMDFNENFB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MJOJOCCODOF = 2;

	private uint OKCIGEFNANL;

	public const int LNDEGNHJEMG = 3;

	private int MFCGNIIGEAL;

	public const int DLGLBLBPFNP = 4;

	private uint HLOHLCDGMDN;

	[DebuggerNonUserCode]
	public static MessageParser<JNPMDFNENFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatMythicStageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MKFKIGOPDGB
	{
		get
		{
			return OKCIGEFNANL;
		}
		set
		{
			OKCIGEFNANL = value;
		}
	}

	[DebuggerNonUserCode]
	public int CHOCADJGAKM
	{
		get
		{
			return MFCGNIIGEAL;
		}
		set
		{
			MFCGNIIGEAL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FGFDEEDIBAO => MKFKIGOPDGB;

	public int ELOJJLILIPI => CHOCADJGAKM;

	public uint CNIAKPFKFJF => MMDABBJGEAC;

	[DebuggerNonUserCode]
	public JNPMDFNENFB()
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
		if (MKFKIGOPDGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKFKIGOPDGB);
		}
		if (CHOCADJGAKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CHOCADJGAKM);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMDABBJGEAC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(JNPMDFNENFB FAGMGGJEEDO)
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
		if (MKFKIGOPDGB != FAGMGGJEEDO.MKFKIGOPDGB)
		{
			return false;
		}
		if (CHOCADJGAKM != FAGMGGJEEDO.CHOCADJGAKM)
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				MKFKIGOPDGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CHOCADJGAKM = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				MMDABBJGEAC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JNPMDFNENFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MKFKIGOPDGB != 0)
			{
				MKFKIGOPDGB = FAGMGGJEEDO.MKFKIGOPDGB;
			}
			if (FAGMGGJEEDO.CHOCADJGAKM != 0)
			{
				CHOCADJGAKM = FAGMGGJEEDO.CHOCADJGAKM;
			}
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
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
		if (MKFKIGOPDGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MKFKIGOPDGB);
		}
		if (CHOCADJGAKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(CHOCADJGAKM);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MMDABBJGEAC);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MKFKIGOPDGB != 0)
		{
			num ^= MKFKIGOPDGB.GetHashCode();
		}
		if (CHOCADJGAKM != 0)
		{
			num ^= CHOCADJGAKM.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNPMDFNENFB);
	}

	[DebuggerNonUserCode]
	public JNPMDFNENFB Clone()
	{
		return new JNPMDFNENFB(this);
	}

	[DebuggerNonUserCode]
	public JNPMDFNENFB(JNPMDFNENFB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OKCIGEFNANL = FAGMGGJEEDO.OKCIGEFNANL;
		MFCGNIIGEAL = FAGMGGJEEDO.MFCGNIIGEAL;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
	}
}
