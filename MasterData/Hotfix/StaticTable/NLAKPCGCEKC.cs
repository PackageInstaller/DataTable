using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NLAKPCGCEKC : FNJFJGIKAEC, IMessage<NLAKPCGCEKC>, IMessage, IEquatable<NLAKPCGCEKC>, IDeepCloneable<NLAKPCGCEKC>
{
	private static readonly MessageParser<NLAKPCGCEKC> MMNJJHHIGGP = new MessageParser<NLAKPCGCEKC>(() => new NLAKPCGCEKC());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int MLGGJLNGCBE = 2;

	private uint MHAOJEJGENI;

	public const int MACMHBNHJHP = 3;

	private static readonly FieldCodec<uint> EHOBMAPHCLN = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> MHNMBPNKJEA = new RepeatedField<uint>();

	public const int IKNNOOAKEED = 4;

	private uint ELHNAMJENGA;

	public const int GDMCDEHCMHJ = 5;

	private uint HEBBBGBDJHK;

	[DebuggerNonUserCode]
	public static MessageParser<NLAKPCGCEKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunPresetErrorCheckReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public uint KBHMMAECKOB
	{
		get
		{
			return MHAOJEJGENI;
		}
		set
		{
			MHAOJEJGENI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> EKONEFPNCHA => MHNMBPNKJEA;

	[DebuggerNonUserCode]
	public uint HBHFKCHJGOK
	{
		get
		{
			return ELHNAMJENGA;
		}
		set
		{
			ELHNAMJENGA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ONGACGBOMPF
	{
		get
		{
			return HEBBBGBDJHK;
		}
		set
		{
			HEBBBGBDJHK = value;
		}
	}

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint OMDAJJBFJHM => KBHMMAECKOB;

	public RepeatedField<uint> COOBHGPIKBJ => EKONEFPNCHA;

	public uint BOEJAMKHIJG => HBHFKCHJGOK;

	public uint GILHLPKMOLG => ONGACGBOMPF;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLAKPCGCEKC);
	}

	[DebuggerNonUserCode]
	public NLAKPCGCEKC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NLAKPCGCEKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.KBHMMAECKOB != 0)
			{
				KBHMMAECKOB = FAGMGGJEEDO.KBHMMAECKOB;
			}
			MHNMBPNKJEA.Add(FAGMGGJEEDO.MHNMBPNKJEA);
			if (FAGMGGJEEDO.HBHFKCHJGOK != 0)
			{
				HBHFKCHJGOK = FAGMGGJEEDO.HBHFKCHJGOK;
			}
			if (FAGMGGJEEDO.ONGACGBOMPF != 0)
			{
				ONGACGBOMPF = FAGMGGJEEDO.ONGACGBOMPF;
			}
		}
	}

	[DebuggerNonUserCode]
	public NLAKPCGCEKC(NLAKPCGCEKC FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MHAOJEJGENI = FAGMGGJEEDO.MHAOJEJGENI;
		MHNMBPNKJEA = FAGMGGJEEDO.MHNMBPNKJEA.Clone();
		ELHNAMJENGA = FAGMGGJEEDO.ELHNAMJENGA;
		HEBBBGBDJHK = FAGMGGJEEDO.HEBBBGBDJHK;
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KBHMMAECKOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				MHNMBPNKJEA.AddEntriesFrom(NJLELAOLJLP, EHOBMAPHCLN);
				break;
			case 32u:
				HBHFKCHJGOK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				ONGACGBOMPF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (KBHMMAECKOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KBHMMAECKOB);
		}
		MHNMBPNKJEA.WriteTo(PIDKCNDGKEF, EHOBMAPHCLN);
		if (HBHFKCHJGOK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HBHFKCHJGOK);
		}
		if (ONGACGBOMPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(ONGACGBOMPF);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NLAKPCGCEKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (KBHMMAECKOB != FAGMGGJEEDO.KBHMMAECKOB)
		{
			return false;
		}
		if (!MHNMBPNKJEA.Equals(FAGMGGJEEDO.MHNMBPNKJEA))
		{
			return false;
		}
		if (HBHFKCHJGOK != FAGMGGJEEDO.HBHFKCHJGOK)
		{
			return false;
		}
		if (ONGACGBOMPF != FAGMGGJEEDO.ONGACGBOMPF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NLAKPCGCEKC Clone()
	{
		return new NLAKPCGCEKC(this);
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
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (KBHMMAECKOB != 0)
		{
			num ^= KBHMMAECKOB.GetHashCode();
		}
		num ^= MHNMBPNKJEA.GetHashCode();
		if (HBHFKCHJGOK != 0)
		{
			num ^= HBHFKCHJGOK.GetHashCode();
		}
		if (ONGACGBOMPF != 0)
		{
			num ^= ONGACGBOMPF.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (KBHMMAECKOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KBHMMAECKOB);
		}
		num += MHNMBPNKJEA.CalculateSize(EHOBMAPHCLN);
		if (HBHFKCHJGOK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBHFKCHJGOK);
		}
		if (ONGACGBOMPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ONGACGBOMPF);
		}
		return num;
	}
}
