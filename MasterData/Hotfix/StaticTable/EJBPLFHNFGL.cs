using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EJBPLFHNFGL : FNJFJGIKAEC, IMessage<EJBPLFHNFGL>, IMessage, IEquatable<EJBPLFHNFGL>, IDeepCloneable<EJBPLFHNFGL>
{
	private static readonly MessageParser<EJBPLFHNFGL> MMNJJHHIGGP = new MessageParser<EJBPLFHNFGL>(() => new EJBPLFHNFGL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int BOCKHDJANGI = 3;

	private uint NOEHOGFAKBI;

	public const int MOBAAKKDEON = 4;

	private static readonly FieldCodec<uint> CHIKMIPKHIF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> KOGICPIGJAP = new RepeatedField<uint>();

	public const int LGJGEALGIBK = 5;

	private uint JCGGNJMJEHE;

	public const int HCLLKDMIALL = 6;

	private static readonly FieldCodec<uint> JPFILJPBINO = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> LGFKGBCOFNK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EJBPLFHNFGL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEthnicRewardGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PMNANBIIMHC
	{
		get
		{
			return NOEHOGFAKBI;
		}
		set
		{
			NOEHOGFAKBI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JPCAPOGHLJK => KOGICPIGJAP;

	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DCKHJEPAPOG => LGFKGBCOFNK;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint GDDDMEGJKGE => PMNANBIIMHC;

	public RepeatedField<uint> IKEOICAJDBK => JPCAPOGHLJK;

	public uint CFPDINLKEEA => OOPCDMFNNIE;

	public RepeatedField<uint> BJCLDOAMCNB => DCKHJEPAPOG;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (PMNANBIIMHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMNANBIIMHC);
		}
		num += KOGICPIGJAP.CalculateSize(CHIKMIPKHIF);
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		return num + LGFKGBCOFNK.CalculateSize(JPFILJPBINO);
	}

	[DebuggerNonUserCode]
	public EJBPLFHNFGL Clone()
	{
		return new EJBPLFHNFGL(this);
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PMNANBIIMHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				KOGICPIGJAP.AddEntriesFrom(NJLELAOLJLP, CHIKMIPKHIF);
				break;
			case 40u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				LGFKGBCOFNK.AddEntriesFrom(NJLELAOLJLP, JPFILJPBINO);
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
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (PMNANBIIMHC != 0)
		{
			num ^= PMNANBIIMHC.GetHashCode();
		}
		num ^= KOGICPIGJAP.GetHashCode();
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		return num ^ LGFKGBCOFNK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EJBPLFHNFGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.PMNANBIIMHC != 0)
			{
				PMNANBIIMHC = FAGMGGJEEDO.PMNANBIIMHC;
			}
			KOGICPIGJAP.Add(FAGMGGJEEDO.KOGICPIGJAP);
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			LGFKGBCOFNK.Add(FAGMGGJEEDO.LGFKGBCOFNK);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EJBPLFHNFGL FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (PMNANBIIMHC != FAGMGGJEEDO.PMNANBIIMHC)
		{
			return false;
		}
		if (!KOGICPIGJAP.Equals(FAGMGGJEEDO.KOGICPIGJAP))
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (!LGFKGBCOFNK.Equals(FAGMGGJEEDO.LGFKGBCOFNK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EJBPLFHNFGL(EJBPLFHNFGL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		NOEHOGFAKBI = FAGMGGJEEDO.NOEHOGFAKBI;
		KOGICPIGJAP = FAGMGGJEEDO.KOGICPIGJAP.Clone();
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		LGFKGBCOFNK = FAGMGGJEEDO.LGFKGBCOFNK.Clone();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EJBPLFHNFGL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (PMNANBIIMHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PMNANBIIMHC);
		}
		KOGICPIGJAP.WriteTo(PIDKCNDGKEF, CHIKMIPKHIF);
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		LGFKGBCOFNK.WriteTo(PIDKCNDGKEF, JPFILJPBINO);
	}

	[DebuggerNonUserCode]
	public EJBPLFHNFGL()
	{
	}
}
