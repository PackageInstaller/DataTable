using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CLJIABELBPG : FNJFJGIKAEC, IMessage<CLJIABELBPG>, IMessage, IEquatable<CLJIABELBPG>, IDeepCloneable<CLJIABELBPG>
{
	private static readonly MessageParser<CLJIABELBPG> MMNJJHHIGGP = new MessageParser<CLJIABELBPG>(() => new CLJIABELBPG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LBBAPIDIKFJ = 2;

	private DPFGJCBFJKE JCNHCMKECFK;

	public const int DGPJMMGHEIJ = 3;

	private static readonly FieldCodec<uint> JIEKOCCGNGO = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> HIAFIFJEOBG = new RepeatedField<uint>();

	public const int AIPJNEGCBHF = 4;

	private static readonly FieldCodec<uint> NEFFAKMFJGI = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> IGJNBIAOABJ = new RepeatedField<uint>();

	public const int KBFMKLNAMII = 5;

	private static readonly FieldCodec<uint> GIOEOJDGBBD = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> LJENLHMGNCG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CLJIABELBPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageFeatureAbilityReflection.Descriptor.MessageTypes.get_Item(0);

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
	public DPFGJCBFJKE DHBLKFADFEN
	{
		get
		{
			return JCNHCMKECFK;
		}
		set
		{
			JCNHCMKECFK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GNCCKJFNHBO => HIAFIFJEOBG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ENKOJMFNEPM => IGJNBIAOABJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> OMFHPCBLGAA => LJENLHMGNCG;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public DPFGJCBFJKE LPAHIBBBAIO => DHBLKFADFEN;

	public RepeatedField<uint> FEJINKKCBKH => GNCCKJFNHBO;

	public RepeatedField<uint> OAOFMEMAOHB => ENKOJMFNEPM;

	public RepeatedField<uint> ECOAIAMODHN => OMFHPCBLGAA;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DHBLKFADFEN != DPFGJCBFJKE.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DHBLKFADFEN);
		}
		num += HIAFIFJEOBG.CalculateSize(JIEKOCCGNGO);
		num += IGJNBIAOABJ.CalculateSize(NEFFAKMFJGI);
		return num + LJENLHMGNCG.CalculateSize(GIOEOJDGBBD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				JCNHCMKECFK = (DPFGJCBFJKE)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
			case 26u:
				HIAFIFJEOBG.AddEntriesFrom(NJLELAOLJLP, JIEKOCCGNGO);
				break;
			case 32u:
			case 34u:
				IGJNBIAOABJ.AddEntriesFrom(NJLELAOLJLP, NEFFAKMFJGI);
				break;
			case 40u:
			case 42u:
				LJENLHMGNCG.AddEntriesFrom(NJLELAOLJLP, GIOEOJDGBBD);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(CLJIABELBPG FAGMGGJEEDO)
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
		if (DHBLKFADFEN != FAGMGGJEEDO.DHBLKFADFEN)
		{
			return false;
		}
		if (!HIAFIFJEOBG.Equals(FAGMGGJEEDO.HIAFIFJEOBG))
		{
			return false;
		}
		if (!IGJNBIAOABJ.Equals(FAGMGGJEEDO.IGJNBIAOABJ))
		{
			return false;
		}
		if (!LJENLHMGNCG.Equals(FAGMGGJEEDO.LJENLHMGNCG))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public CLJIABELBPG Clone()
	{
		return new CLJIABELBPG(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DHBLKFADFEN != DPFGJCBFJKE.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)DHBLKFADFEN);
		}
		HIAFIFJEOBG.WriteTo(PIDKCNDGKEF, JIEKOCCGNGO);
		IGJNBIAOABJ.WriteTo(PIDKCNDGKEF, NEFFAKMFJGI);
		LJENLHMGNCG.WriteTo(PIDKCNDGKEF, GIOEOJDGBBD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CLJIABELBPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DHBLKFADFEN != DPFGJCBFJKE.None)
			{
				DHBLKFADFEN = FAGMGGJEEDO.DHBLKFADFEN;
			}
			HIAFIFJEOBG.Add(FAGMGGJEEDO.HIAFIFJEOBG);
			IGJNBIAOABJ.Add(FAGMGGJEEDO.IGJNBIAOABJ);
			LJENLHMGNCG.Add(FAGMGGJEEDO.LJENLHMGNCG);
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
		if (DHBLKFADFEN != DPFGJCBFJKE.None)
		{
			num ^= DHBLKFADFEN.GetHashCode();
		}
		num ^= HIAFIFJEOBG.GetHashCode();
		num ^= IGJNBIAOABJ.GetHashCode();
		return num ^ LJENLHMGNCG.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLJIABELBPG);
	}

	[DebuggerNonUserCode]
	public CLJIABELBPG(CLJIABELBPG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCNHCMKECFK = FAGMGGJEEDO.JCNHCMKECFK;
		HIAFIFJEOBG = FAGMGGJEEDO.HIAFIFJEOBG.Clone();
		IGJNBIAOABJ = FAGMGGJEEDO.IGJNBIAOABJ.Clone();
		LJENLHMGNCG = FAGMGGJEEDO.LJENLHMGNCG.Clone();
	}

	[DebuggerNonUserCode]
	public CLJIABELBPG()
	{
	}
}
