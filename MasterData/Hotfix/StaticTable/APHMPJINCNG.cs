using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class APHMPJINCNG : FNJFJGIKAEC, IMessage<APHMPJINCNG>, IMessage, IEquatable<APHMPJINCNG>, IDeepCloneable<APHMPJINCNG>
{
	private static readonly MessageParser<APHMPJINCNG> MMNJJHHIGGP = new MessageParser<APHMPJINCNG>(() => new APHMPJINCNG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ODABFKNGDHG = 2;

	private uint OGACNKIOIDD;

	public const int FHGPLJLDOKM = 3;

	private static readonly MapField<int, int>.Codec EMHFOCNGJKO = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> NFHKBFAEPKN = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<APHMPJINCNG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovEnemyAttributeGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GNFLAKLOADJ
	{
		get
		{
			return OGACNKIOIDD;
		}
		set
		{
			OGACNKIOIDD = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> NOMENHIKNNL => NFHKBFAEPKN;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FHMCBMCEDEF => GNFLAKLOADJ;

	public MapField<int, int> MNHPMADHOGL => NOMENHIKNNL;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GNFLAKLOADJ != 0)
		{
			num ^= GNFLAKLOADJ.GetHashCode();
		}
		return num ^ NOMENHIKNNL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(APHMPJINCNG FAGMGGJEEDO)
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
		if (GNFLAKLOADJ != FAGMGGJEEDO.GNFLAKLOADJ)
		{
			return false;
		}
		if (!NOMENHIKNNL.Equals(FAGMGGJEEDO.NOMENHIKNNL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GNFLAKLOADJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNFLAKLOADJ);
		}
		return num + NFHKBFAEPKN.CalculateSize(EMHFOCNGJKO);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APHMPJINCNG);
	}

	[DebuggerNonUserCode]
	public APHMPJINCNG(APHMPJINCNG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OGACNKIOIDD = FAGMGGJEEDO.OGACNKIOIDD;
		NFHKBFAEPKN = FAGMGGJEEDO.NFHKBFAEPKN.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GNFLAKLOADJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GNFLAKLOADJ);
		}
		NFHKBFAEPKN.WriteTo(PIDKCNDGKEF, EMHFOCNGJKO);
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
				GNFLAKLOADJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				NFHKBFAEPKN.AddEntriesFrom(NJLELAOLJLP, EMHFOCNGJKO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public APHMPJINCNG Clone()
	{
		return new APHMPJINCNG(this);
	}

	[DebuggerNonUserCode]
	public APHMPJINCNG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(APHMPJINCNG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GNFLAKLOADJ != 0)
			{
				GNFLAKLOADJ = FAGMGGJEEDO.GNFLAKLOADJ;
			}
			NFHKBFAEPKN.Add(FAGMGGJEEDO.NFHKBFAEPKN);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
