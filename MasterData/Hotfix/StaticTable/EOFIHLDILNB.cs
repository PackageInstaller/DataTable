using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EOFIHLDILNB : FNJFJGIKAEC, IMessage<EOFIHLDILNB>, IMessage, IEquatable<EOFIHLDILNB>, IDeepCloneable<EOFIHLDILNB>
{
	private static readonly MessageParser<EOFIHLDILNB> MMNJJHHIGGP = new MessageParser<EOFIHLDILNB>(() => new EOFIHLDILNB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ODABFKNGDHG = 2;

	private uint OGACNKIOIDD;

	public const int FHGPLJLDOKM = 3;

	private static readonly MapField<int, int>.Codec EMHFOCNGJKO = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> NFHKBFAEPKN = new MapField<int, int>();

	public const int KPFDBOJOKFP = 4;

	private static readonly MapField<int, int>.Codec IEHBLGMEBGH = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 34u);

	private readonly MapField<int, int> BIBDCJIOHCA = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<EOFIHLDILNB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovWeaponAttributeGroupReflection.Descriptor.MessageTypes.get_Item(0);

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

	[DebuggerNonUserCode]
	public MapField<int, int> CLFEOJOAPDG => BIBDCJIOHCA;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FHMCBMCEDEF => GNFLAKLOADJ;

	public MapField<int, int> MNHPMADHOGL => NOMENHIKNNL;

	public MapField<int, int> IBCKNHDOMOB => CLFEOJOAPDG;

	[DebuggerNonUserCode]
	public EOFIHLDILNB(EOFIHLDILNB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OGACNKIOIDD = FAGMGGJEEDO.OGACNKIOIDD;
		NFHKBFAEPKN = FAGMGGJEEDO.NFHKBFAEPKN.Clone();
		BIBDCJIOHCA = FAGMGGJEEDO.BIBDCJIOHCA.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(EOFIHLDILNB FAGMGGJEEDO)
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
		if (!CLFEOJOAPDG.Equals(FAGMGGJEEDO.CLFEOJOAPDG))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EOFIHLDILNB FAGMGGJEEDO)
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
			BIBDCJIOHCA.Add(FAGMGGJEEDO.BIBDCJIOHCA);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EOFIHLDILNB);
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
		BIBDCJIOHCA.WriteTo(PIDKCNDGKEF, IEHBLGMEBGH);
	}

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
		num ^= NOMENHIKNNL.GetHashCode();
		return num ^ CLFEOJOAPDG.GetHashCode();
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
				GNFLAKLOADJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				NFHKBFAEPKN.AddEntriesFrom(NJLELAOLJLP, EMHFOCNGJKO);
				break;
			case 34u:
				BIBDCJIOHCA.AddEntriesFrom(NJLELAOLJLP, IEHBLGMEBGH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EOFIHLDILNB()
	{
	}

	[DebuggerNonUserCode]
	public EOFIHLDILNB Clone()
	{
		return new EOFIHLDILNB(this);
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
		num += NFHKBFAEPKN.CalculateSize(EMHFOCNGJKO);
		return num + BIBDCJIOHCA.CalculateSize(IEHBLGMEBGH);
	}
}
