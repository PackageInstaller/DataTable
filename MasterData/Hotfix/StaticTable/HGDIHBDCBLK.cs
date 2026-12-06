using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HGDIHBDCBLK : FNJFJGIKAEC, IMessage<HGDIHBDCBLK>, IMessage, IEquatable<HGDIHBDCBLK>, IDeepCloneable<HGDIHBDCBLK>
{
	private static readonly MessageParser<HGDIHBDCBLK> MMNJJHHIGGP = new MessageParser<HGDIHBDCBLK>(() => new HGDIHBDCBLK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LKLGFFBMGNN = 2;

	private uint BLBHJKJBAKM;

	public const int OACILHPAIDM = 3;

	private uint HCGIBNHHAOG;

	public const int JCLLBNNNALI = 4;

	private static readonly FieldCodec<uint> NNDLEOHCJKE = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> CDKCJOGGPAJ = new RepeatedField<uint>();

	public const int HLBJHGAEALG = 5;

	private uint HCGMCGIAAGH;

	[DebuggerNonUserCode]
	public static MessageParser<HGDIHBDCBLK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleWeaponReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint AMOOGBFOCCJ
	{
		get
		{
			return BLBHJKJBAKM;
		}
		set
		{
			BLBHJKJBAKM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ICONEPBCJNA
	{
		get
		{
			return HCGIBNHHAOG;
		}
		set
		{
			HCGIBNHHAOG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IKKLAJMJNFA => CDKCJOGGPAJ;

	[DebuggerNonUserCode]
	public uint DPFGMDGAKHD
	{
		get
		{
			return HCGMCGIAAGH;
		}
		set
		{
			HCGMCGIAAGH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAICNDDONKG => AMOOGBFOCCJ;

	public uint PFKAGLDBEDL => ICONEPBCJNA;

	public RepeatedField<uint> HLAINECPEMA => IKKLAJMJNFA;

	public uint OCGNCPMIPCM => DPFGMDGAKHD;

	[DebuggerNonUserCode]
	public HGDIHBDCBLK(HGDIHBDCBLK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM;
		HCGIBNHHAOG = FAGMGGJEEDO.HCGIBNHHAOG;
		CDKCJOGGPAJ = FAGMGGJEEDO.CDKCJOGGPAJ.Clone();
		HCGMCGIAAGH = FAGMGGJEEDO.HCGMCGIAAGH;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HGDIHBDCBLK);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HGDIHBDCBLK Clone()
	{
		return new HGDIHBDCBLK(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AMOOGBFOCCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMOOGBFOCCJ);
		}
		if (ICONEPBCJNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICONEPBCJNA);
		}
		num += CDKCJOGGPAJ.CalculateSize(NNDLEOHCJKE);
		if (DPFGMDGAKHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPFGMDGAKHD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HGDIHBDCBLK()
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
			case 16u:
				AMOOGBFOCCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ICONEPBCJNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				CDKCJOGGPAJ.AddEntriesFrom(NJLELAOLJLP, NNDLEOHCJKE);
				break;
			case 40u:
				DPFGMDGAKHD = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (AMOOGBFOCCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AMOOGBFOCCJ);
		}
		if (ICONEPBCJNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ICONEPBCJNA);
		}
		CDKCJOGGPAJ.WriteTo(PIDKCNDGKEF, NNDLEOHCJKE);
		if (DPFGMDGAKHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DPFGMDGAKHD);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HGDIHBDCBLK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AMOOGBFOCCJ != 0)
			{
				AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ;
			}
			if (FAGMGGJEEDO.ICONEPBCJNA != 0)
			{
				ICONEPBCJNA = FAGMGGJEEDO.ICONEPBCJNA;
			}
			CDKCJOGGPAJ.Add(FAGMGGJEEDO.CDKCJOGGPAJ);
			if (FAGMGGJEEDO.DPFGMDGAKHD != 0)
			{
				DPFGMDGAKHD = FAGMGGJEEDO.DPFGMDGAKHD;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HGDIHBDCBLK FAGMGGJEEDO)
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
		if (AMOOGBFOCCJ != FAGMGGJEEDO.AMOOGBFOCCJ)
		{
			return false;
		}
		if (ICONEPBCJNA != FAGMGGJEEDO.ICONEPBCJNA)
		{
			return false;
		}
		if (!CDKCJOGGPAJ.Equals(FAGMGGJEEDO.CDKCJOGGPAJ))
		{
			return false;
		}
		if (DPFGMDGAKHD != FAGMGGJEEDO.DPFGMDGAKHD)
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
		if (AMOOGBFOCCJ != 0)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		if (ICONEPBCJNA != 0)
		{
			num ^= ICONEPBCJNA.GetHashCode();
		}
		num ^= CDKCJOGGPAJ.GetHashCode();
		if (DPFGMDGAKHD != 0)
		{
			num ^= DPFGMDGAKHD.GetHashCode();
		}
		return num;
	}
}
