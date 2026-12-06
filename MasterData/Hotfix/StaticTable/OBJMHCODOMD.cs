using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBJMHCODOMD : FNJFJGIKAEC, IMessage<OBJMHCODOMD>, IMessage, IEquatable<OBJMHCODOMD>, IDeepCloneable<OBJMHCODOMD>
{
	private static readonly MessageParser<OBJMHCODOMD> MMNJJHHIGGP = new MessageParser<OBJMHCODOMD>(() => new OBJMHCODOMD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int NCINFPFKICI = 3;

	private static readonly FieldCodec<int> IPCOLLPEHEB = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> JIOBJNKOKNA = new RepeatedField<int>();

	public const int CHBGNCLIIPG = 4;

	private uint FAGICACLFGG;

	public const int PCEHKLELHJP = 5;

	private string MPNCHGCMOLJ = "";

	[DebuggerNonUserCode]
	public static MessageParser<OBJMHCODOMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzMonsterDepotReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BMPKMJAHGJB => JIOBJNKOKNA;

	[DebuggerNonUserCode]
	public uint PHNNPEPJKEF
	{
		get
		{
			return FAGICACLFGG;
		}
		set
		{
			FAGICACLFGG = value;
		}
	}

	[DebuggerNonUserCode]
	public string DBEECNGBIJJ
	{
		get
		{
			return MPNCHGCMOLJ;
		}
		set
		{
			MPNCHGCMOLJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<int> OPADFCOKLIM => BMPKMJAHGJB;

	public uint MPCKMCNKPOI => PHNNPEPJKEF;

	public string FIMHBNAPICJ => DBEECNGBIJJ;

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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				JIOBJNKOKNA.AddEntriesFrom(NJLELAOLJLP, IPCOLLPEHEB);
				break;
			case 32u:
				PHNNPEPJKEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				DBEECNGBIJJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBJMHCODOMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			JIOBJNKOKNA.Add(FAGMGGJEEDO.JIOBJNKOKNA);
			if (FAGMGGJEEDO.PHNNPEPJKEF != 0)
			{
				PHNNPEPJKEF = FAGMGGJEEDO.PHNNPEPJKEF;
			}
			if (FAGMGGJEEDO.DBEECNGBIJJ.Length != 0)
			{
				DBEECNGBIJJ = FAGMGGJEEDO.DBEECNGBIJJ;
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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= JIOBJNKOKNA.GetHashCode();
		if (PHNNPEPJKEF != 0)
		{
			num ^= PHNNPEPJKEF.GetHashCode();
		}
		if (DBEECNGBIJJ.Length != 0)
		{
			num ^= DBEECNGBIJJ.GetHashCode();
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += JIOBJNKOKNA.CalculateSize(IPCOLLPEHEB);
		if (PHNNPEPJKEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHNNPEPJKEF);
		}
		if (DBEECNGBIJJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DBEECNGBIJJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBJMHCODOMD);
	}

	[DebuggerNonUserCode]
	public OBJMHCODOMD()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		JIOBJNKOKNA.WriteTo(PIDKCNDGKEF, IPCOLLPEHEB);
		if (PHNNPEPJKEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PHNNPEPJKEF);
		}
		if (DBEECNGBIJJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(DBEECNGBIJJ);
		}
	}

	[DebuggerNonUserCode]
	public OBJMHCODOMD Clone()
	{
		return new OBJMHCODOMD(this);
	}

	[DebuggerNonUserCode]
	public OBJMHCODOMD(OBJMHCODOMD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA.Clone();
		FAGICACLFGG = FAGMGGJEEDO.FAGICACLFGG;
		MPNCHGCMOLJ = FAGMGGJEEDO.MPNCHGCMOLJ;
	}

	[DebuggerNonUserCode]
	public bool Equals(OBJMHCODOMD FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!JIOBJNKOKNA.Equals(FAGMGGJEEDO.JIOBJNKOKNA))
		{
			return false;
		}
		if (PHNNPEPJKEF != FAGMGGJEEDO.PHNNPEPJKEF)
		{
			return false;
		}
		if (DBEECNGBIJJ != FAGMGGJEEDO.DBEECNGBIJJ)
		{
			return false;
		}
		return true;
	}
}
