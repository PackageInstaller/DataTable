using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EDCMLGMBCFE : FNJFJGIKAEC, IMessage<EDCMLGMBCFE>, IMessage, IEquatable<EDCMLGMBCFE>, IDeepCloneable<EDCMLGMBCFE>
{
	private static readonly MessageParser<EDCMLGMBCFE> MMNJJHHIGGP = new MessageParser<EDCMLGMBCFE>(() => new EDCMLGMBCFE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CDHAHFHMKMJ = 2;

	private string KAEDFKPDEKH = "";

	public const int LEGMKHHNIPP = 3;

	private int DGPBFFFCLIK;

	public const int BEPHEGOPNLN = 4;

	private int KFNHOFPDADN;

	public const int JLAOFCJHAFA = 5;

	private int KEMICILAAJJ;

	public const int KKOMPCNADMC = 6;

	private static readonly FieldCodec<int> JNELPMMPEPD = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> GBMIEMFFMLF = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<EDCMLGMBCFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEquipAffixEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OJBADDCFKGM
	{
		get
		{
			return KAEDFKPDEKH;
		}
		set
		{
			KAEDFKPDEKH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int CNLIJINIKGK
	{
		get
		{
			return DGPBFFFCLIK;
		}
		set
		{
			DGPBFFFCLIK = value;
		}
	}

	[DebuggerNonUserCode]
	public int FEJDIFPNLOP
	{
		get
		{
			return KFNHOFPDADN;
		}
		set
		{
			KFNHOFPDADN = value;
		}
	}

	[DebuggerNonUserCode]
	public int ADNDKOHNGEG
	{
		get
		{
			return KEMICILAAJJ;
		}
		set
		{
			KEMICILAAJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> JEOOIECEMAO => GBMIEMFFMLF;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string OEHBJHOIKDN => OJBADDCFKGM;

	public int HFHAAGJKHCP => CNLIJINIKGK;

	public int BHHHEMEGFNE => FEJDIFPNLOP;

	public int FCCEGKFLKCH => ADNDKOHNGEG;

	public RepeatedField<int> ADMFKLMEHJJ => JEOOIECEMAO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJBADDCFKGM);
		}
		if (CNLIJINIKGK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CNLIJINIKGK);
		}
		if (FEJDIFPNLOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FEJDIFPNLOP);
		}
		if (ADNDKOHNGEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ADNDKOHNGEG);
		}
		return num + GBMIEMFFMLF.CalculateSize(JNELPMMPEPD);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EDCMLGMBCFE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EDCMLGMBCFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OJBADDCFKGM.Length != 0)
			{
				OJBADDCFKGM = FAGMGGJEEDO.OJBADDCFKGM;
			}
			if (FAGMGGJEEDO.CNLIJINIKGK != 0)
			{
				CNLIJINIKGK = FAGMGGJEEDO.CNLIJINIKGK;
			}
			if (FAGMGGJEEDO.FEJDIFPNLOP != 0)
			{
				FEJDIFPNLOP = FAGMGGJEEDO.FEJDIFPNLOP;
			}
			if (FAGMGGJEEDO.ADNDKOHNGEG != 0)
			{
				ADNDKOHNGEG = FAGMGGJEEDO.ADNDKOHNGEG;
			}
			GBMIEMFFMLF.Add(FAGMGGJEEDO.GBMIEMFFMLF);
		}
	}

	[DebuggerNonUserCode]
	public EDCMLGMBCFE(EDCMLGMBCFE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KAEDFKPDEKH = FAGMGGJEEDO.KAEDFKPDEKH;
		DGPBFFFCLIK = FAGMGGJEEDO.DGPBFFFCLIK;
		KFNHOFPDADN = FAGMGGJEEDO.KFNHOFPDADN;
		KEMICILAAJJ = FAGMGGJEEDO.KEMICILAAJJ;
		GBMIEMFFMLF = FAGMGGJEEDO.GBMIEMFFMLF.Clone();
	}

	[DebuggerNonUserCode]
	public EDCMLGMBCFE Clone()
	{
		return new EDCMLGMBCFE(this);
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
				OJBADDCFKGM = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				CNLIJINIKGK = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				FEJDIFPNLOP = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				ADNDKOHNGEG = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
			case 50u:
				GBMIEMFFMLF.AddEntriesFrom(NJLELAOLJLP, JNELPMMPEPD);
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
		if (OJBADDCFKGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OJBADDCFKGM);
		}
		if (CNLIJINIKGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(CNLIJINIKGK);
		}
		if (FEJDIFPNLOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(FEJDIFPNLOP);
		}
		if (ADNDKOHNGEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(ADNDKOHNGEG);
		}
		GBMIEMFFMLF.WriteTo(PIDKCNDGKEF, JNELPMMPEPD);
	}

	[DebuggerNonUserCode]
	public bool Equals(EDCMLGMBCFE FAGMGGJEEDO)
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
		if (OJBADDCFKGM != FAGMGGJEEDO.OJBADDCFKGM)
		{
			return false;
		}
		if (CNLIJINIKGK != FAGMGGJEEDO.CNLIJINIKGK)
		{
			return false;
		}
		if (FEJDIFPNLOP != FAGMGGJEEDO.FEJDIFPNLOP)
		{
			return false;
		}
		if (ADNDKOHNGEG != FAGMGGJEEDO.ADNDKOHNGEG)
		{
			return false;
		}
		if (!GBMIEMFFMLF.Equals(FAGMGGJEEDO.GBMIEMFFMLF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EDCMLGMBCFE()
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
		if (OJBADDCFKGM.Length != 0)
		{
			num ^= OJBADDCFKGM.GetHashCode();
		}
		if (CNLIJINIKGK != 0)
		{
			num ^= CNLIJINIKGK.GetHashCode();
		}
		if (FEJDIFPNLOP != 0)
		{
			num ^= FEJDIFPNLOP.GetHashCode();
		}
		if (ADNDKOHNGEG != 0)
		{
			num ^= ADNDKOHNGEG.GetHashCode();
		}
		return num ^ GBMIEMFFMLF.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
