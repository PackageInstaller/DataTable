using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PJIKADDAKLL : FNJFJGIKAEC, IMessage<PJIKADDAKLL>, IMessage, IEquatable<PJIKADDAKLL>, IDeepCloneable<PJIKADDAKLL>
{
	private static readonly MessageParser<PJIKADDAKLL> MMNJJHHIGGP = new MessageParser<PJIKADDAKLL>(() => new PJIKADDAKLL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GEONDMGMIOK = 2;

	private static readonly FieldCodec<uint> DHLLLMJIMMF = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LCAGEDJBDMO = new RepeatedField<uint>();

	public const int DFLNHCPFHJM = 3;

	private uint NBHMKBBDOFB;

	public const int BPCDEHOLMAG = 4;

	private static readonly FieldCodec<uint> LEAIINMCLBJ = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> OKCCKPNHEDM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PJIKADDAKLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEthnicInformationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> NBGJBKAKGMN => LCAGEDJBDMO;

	[DebuggerNonUserCode]
	public uint LDAODLJIFGB
	{
		get
		{
			return NBHMKBBDOFB;
		}
		set
		{
			NBHMKBBDOFB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GFDOANFMECB => OKCCKPNHEDM;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> CAGJEAGFFID => NBGJBKAKGMN;

	public uint IGBLKJHGLPM => LDAODLJIFGB;

	public RepeatedField<uint> AIJFCOCOIDE => GFDOANFMECB;

	[DebuggerNonUserCode]
	public PJIKADDAKLL Clone()
	{
		return new PJIKADDAKLL(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PJIKADDAKLL);
	}

	[DebuggerNonUserCode]
	public PJIKADDAKLL(PJIKADDAKLL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LCAGEDJBDMO = FAGMGGJEEDO.LCAGEDJBDMO.Clone();
		NBHMKBBDOFB = FAGMGGJEEDO.NBHMKBBDOFB;
		OKCCKPNHEDM = FAGMGGJEEDO.OKCCKPNHEDM.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += LCAGEDJBDMO.CalculateSize(DHLLLMJIMMF);
		if (LDAODLJIFGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDAODLJIFGB);
		}
		return num + OKCCKPNHEDM.CalculateSize(LEAIINMCLBJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		LCAGEDJBDMO.WriteTo(PIDKCNDGKEF, DHLLLMJIMMF);
		if (LDAODLJIFGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LDAODLJIFGB);
		}
		OKCCKPNHEDM.WriteTo(PIDKCNDGKEF, LEAIINMCLBJ);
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
			case 18u:
				LCAGEDJBDMO.AddEntriesFrom(NJLELAOLJLP, DHLLLMJIMMF);
				break;
			case 24u:
				LDAODLJIFGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				OKCCKPNHEDM.AddEntriesFrom(NJLELAOLJLP, LEAIINMCLBJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public PJIKADDAKLL()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PJIKADDAKLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			LCAGEDJBDMO.Add(FAGMGGJEEDO.LCAGEDJBDMO);
			if (FAGMGGJEEDO.LDAODLJIFGB != 0)
			{
				LDAODLJIFGB = FAGMGGJEEDO.LDAODLJIFGB;
			}
			OKCCKPNHEDM.Add(FAGMGGJEEDO.OKCCKPNHEDM);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PJIKADDAKLL FAGMGGJEEDO)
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
		if (!LCAGEDJBDMO.Equals(FAGMGGJEEDO.LCAGEDJBDMO))
		{
			return false;
		}
		if (LDAODLJIFGB != FAGMGGJEEDO.LDAODLJIFGB)
		{
			return false;
		}
		if (!OKCCKPNHEDM.Equals(FAGMGGJEEDO.OKCCKPNHEDM))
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
		num ^= LCAGEDJBDMO.GetHashCode();
		if (LDAODLJIFGB != 0)
		{
			num ^= LDAODLJIFGB.GetHashCode();
		}
		return num ^ OKCCKPNHEDM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
