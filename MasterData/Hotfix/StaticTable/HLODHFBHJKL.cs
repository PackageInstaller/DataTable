using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HLODHFBHJKL : FNJFJGIKAEC, IMessage<HLODHFBHJKL>, IMessage, IEquatable<HLODHFBHJKL>, IDeepCloneable<HLODHFBHJKL>
{
	private static readonly MessageParser<HLODHFBHJKL> MMNJJHHIGGP = new MessageParser<HLODHFBHJKL>(() => new HLODHFBHJKL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CJNAAJNBDDD = 2;

	private uint NIIEPDKCAGH;

	public const int ODOLINAMFIA = 3;

	private string KLFBOGNEFBM = "";

	public const int MCBPKLDJDDB = 4;

	private string IGNAEICMLDE = "";

	public const int FPELGAEIKFG = 5;

	private static readonly FieldCodec<uint> PDECDOONJLI = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> BFFNJGLDAKN = new RepeatedField<uint>();

	public const int OFLDFOMFJOO = 6;

	private static readonly FieldCodec<uint> DCFOJOHBECP = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> OIIFMJMCOKP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HLODHFBHJKL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EntryPropertReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JIIEFKICIIB
	{
		get
		{
			return NIIEPDKCAGH;
		}
		set
		{
			NIIEPDKCAGH = value;
		}
	}

	[DebuggerNonUserCode]
	public string NJOJPMADGME
	{
		get
		{
			return KLFBOGNEFBM;
		}
		set
		{
			KLFBOGNEFBM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EJGFIFOCLFH
	{
		get
		{
			return IGNAEICMLDE;
		}
		set
		{
			IGNAEICMLDE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DNCCLHDBHHF => BFFNJGLDAKN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> JAKEHKLPLAC => OIIFMJMCOKP;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FIFDALEFCLO => JIIEFKICIIB;

	public string FNCPCBDIIOM => NJOJPMADGME;

	public string CKHLCHPFDEM => EJGFIFOCLFH;

	public RepeatedField<uint> BLFHMGDGECJ => DNCCLHDBHHF;

	public RepeatedField<uint> EDDGDFHHNHI => JAKEHKLPLAC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HLODHFBHJKL);
	}

	[DebuggerNonUserCode]
	public HLODHFBHJKL(HLODHFBHJKL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NIIEPDKCAGH = FAGMGGJEEDO.NIIEPDKCAGH;
		KLFBOGNEFBM = FAGMGGJEEDO.KLFBOGNEFBM;
		IGNAEICMLDE = FAGMGGJEEDO.IGNAEICMLDE;
		BFFNJGLDAKN = FAGMGGJEEDO.BFFNJGLDAKN.Clone();
		OIIFMJMCOKP = FAGMGGJEEDO.OIIFMJMCOKP.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(HLODHFBHJKL FAGMGGJEEDO)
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
		if (JIIEFKICIIB != FAGMGGJEEDO.JIIEFKICIIB)
		{
			return false;
		}
		if (NJOJPMADGME != FAGMGGJEEDO.NJOJPMADGME)
		{
			return false;
		}
		if (EJGFIFOCLFH != FAGMGGJEEDO.EJGFIFOCLFH)
		{
			return false;
		}
		if (!BFFNJGLDAKN.Equals(FAGMGGJEEDO.BFFNJGLDAKN))
		{
			return false;
		}
		if (!OIIFMJMCOKP.Equals(FAGMGGJEEDO.OIIFMJMCOKP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JIIEFKICIIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JIIEFKICIIB);
		}
		if (NJOJPMADGME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NJOJPMADGME);
		}
		if (EJGFIFOCLFH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(EJGFIFOCLFH);
		}
		BFFNJGLDAKN.WriteTo(PIDKCNDGKEF, PDECDOONJLI);
		OIIFMJMCOKP.WriteTo(PIDKCNDGKEF, DCFOJOHBECP);
	}

	[DebuggerNonUserCode]
	public HLODHFBHJKL Clone()
	{
		return new HLODHFBHJKL(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JIIEFKICIIB != 0)
		{
			num ^= JIIEFKICIIB.GetHashCode();
		}
		if (NJOJPMADGME.Length != 0)
		{
			num ^= NJOJPMADGME.GetHashCode();
		}
		if (EJGFIFOCLFH.Length != 0)
		{
			num ^= EJGFIFOCLFH.GetHashCode();
		}
		num ^= BFFNJGLDAKN.GetHashCode();
		return num ^ OIIFMJMCOKP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HLODHFBHJKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JIIEFKICIIB != 0)
			{
				JIIEFKICIIB = FAGMGGJEEDO.JIIEFKICIIB;
			}
			if (FAGMGGJEEDO.NJOJPMADGME.Length != 0)
			{
				NJOJPMADGME = FAGMGGJEEDO.NJOJPMADGME;
			}
			if (FAGMGGJEEDO.EJGFIFOCLFH.Length != 0)
			{
				EJGFIFOCLFH = FAGMGGJEEDO.EJGFIFOCLFH;
			}
			BFFNJGLDAKN.Add(FAGMGGJEEDO.BFFNJGLDAKN);
			OIIFMJMCOKP.Add(FAGMGGJEEDO.OIIFMJMCOKP);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JIIEFKICIIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIIEFKICIIB);
		}
		if (NJOJPMADGME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NJOJPMADGME);
		}
		if (EJGFIFOCLFH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EJGFIFOCLFH);
		}
		num += BFFNJGLDAKN.CalculateSize(PDECDOONJLI);
		return num + OIIFMJMCOKP.CalculateSize(DCFOJOHBECP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HLODHFBHJKL()
	{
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
				JIIEFKICIIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				NJOJPMADGME = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				EJGFIFOCLFH = NJLELAOLJLP.ReadString();
				break;
			case 40u:
			case 42u:
				BFFNJGLDAKN.AddEntriesFrom(NJLELAOLJLP, PDECDOONJLI);
				break;
			case 48u:
			case 50u:
				OIIFMJMCOKP.AddEntriesFrom(NJLELAOLJLP, DCFOJOHBECP);
				break;
			}
		}
	}
}
