using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CMPBBPJLIAE : FNJFJGIKAEC, IMessage<CMPBBPJLIAE>, IMessage, IEquatable<CMPBBPJLIAE>, IDeepCloneable<CMPBBPJLIAE>
{
	private static readonly MessageParser<CMPBBPJLIAE> MMNJJHHIGGP = new MessageParser<CMPBBPJLIAE>(() => new CMPBBPJLIAE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ODABFKNGDHG = 2;

	private uint OGACNKIOIDD;

	public const int FHGPLJLDOKM = 3;

	private BNCGODHBJKK NFHKBFAEPKN;

	public const int KPFDBOJOKFP = 4;

	private static readonly MapField<int, int>.Codec IEHBLGMEBGH = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 34u);

	private readonly MapField<int, int> BIBDCJIOHCA = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<CMPBBPJLIAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ExclusiveWeaponAttachmentAttributeGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BNCGODHBJKK NOMENHIKNNL
	{
		get
		{
			return NFHKBFAEPKN;
		}
		set
		{
			NFHKBFAEPKN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> CLFEOJOAPDG => BIBDCJIOHCA;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FHMCBMCEDEF => GNFLAKLOADJ;

	public BNCGODHBJKK MNHPMADHOGL => NOMENHIKNNL;

	public MapField<int, int> IBCKNHDOMOB => CLFEOJOAPDG;

	[DebuggerNonUserCode]
	public void MergeFrom(CMPBBPJLIAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GNFLAKLOADJ != 0)
		{
			GNFLAKLOADJ = FAGMGGJEEDO.GNFLAKLOADJ;
		}
		if (FAGMGGJEEDO.NFHKBFAEPKN != null)
		{
			if (NFHKBFAEPKN == null)
			{
				NFHKBFAEPKN = new BNCGODHBJKK();
			}
			NOMENHIKNNL.MergeFrom(FAGMGGJEEDO.NOMENHIKNNL);
		}
		BIBDCJIOHCA.Add(FAGMGGJEEDO.BIBDCJIOHCA);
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
		if (NFHKBFAEPKN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(NOMENHIKNNL);
		}
		BIBDCJIOHCA.WriteTo(PIDKCNDGKEF, IEHBLGMEBGH);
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
		if (NFHKBFAEPKN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NOMENHIKNNL);
		}
		return num + BIBDCJIOHCA.CalculateSize(IEHBLGMEBGH);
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
				if (NFHKBFAEPKN == null)
				{
					NFHKBFAEPKN = new BNCGODHBJKK();
				}
				NJLELAOLJLP.ReadMessage(NFHKBFAEPKN);
				break;
			case 34u:
				BIBDCJIOHCA.AddEntriesFrom(NJLELAOLJLP, IEHBLGMEBGH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CMPBBPJLIAE()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (NFHKBFAEPKN != null)
		{
			num ^= NOMENHIKNNL.GetHashCode();
		}
		return num ^ CLFEOJOAPDG.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(CMPBBPJLIAE FAGMGGJEEDO)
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
		if (!object.Equals(NOMENHIKNNL, FAGMGGJEEDO.NOMENHIKNNL))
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
	public CMPBBPJLIAE(CMPBBPJLIAE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OGACNKIOIDD = FAGMGGJEEDO.OGACNKIOIDD;
		NOMENHIKNNL = ((FAGMGGJEEDO.NFHKBFAEPKN != null) ? FAGMGGJEEDO.NOMENHIKNNL.Clone() : null);
		BIBDCJIOHCA = FAGMGGJEEDO.BIBDCJIOHCA.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CMPBBPJLIAE);
	}

	[DebuggerNonUserCode]
	public CMPBBPJLIAE Clone()
	{
		return new CMPBBPJLIAE(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
