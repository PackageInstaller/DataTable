using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IGPMLGODBEM : FNJFJGIKAEC, IMessage<IGPMLGODBEM>, IMessage, IEquatable<IGPMLGODBEM>, IDeepCloneable<IGPMLGODBEM>
{
	private static readonly MessageParser<IGPMLGODBEM> MMNJJHHIGGP = new MessageParser<IGPMLGODBEM>(() => new IGPMLGODBEM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int EAJCDMEKCHK = 3;

	private uint EGFDIKNJEAB;

	public const int PEIIKENJKFB = 4;

	private ulong DHJHBOOKGGJ;

	[DebuggerNonUserCode]
	public static MessageParser<IGPMLGODBEM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossHpFormulaReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AACGEKCJNAB
	{
		get
		{
			return EGFDIKNJEAB;
		}
		set
		{
			EGFDIKNJEAB = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong MMEEKIOMPOL
	{
		get
		{
			return DHJHBOOKGGJ;
		}
		set
		{
			DHJHBOOKGGJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint CHELPAKEKJD => AACGEKCJNAB;

	public ulong GCPJKAMBJDJ => MMEEKIOMPOL;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (AACGEKCJNAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AACGEKCJNAB);
		}
		if (MMEEKIOMPOL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MMEEKIOMPOL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (AACGEKCJNAB != 0)
		{
			num ^= AACGEKCJNAB.GetHashCode();
		}
		if (MMEEKIOMPOL != 0L)
		{
			num ^= MMEEKIOMPOL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(IGPMLGODBEM FAGMGGJEEDO)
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
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (AACGEKCJNAB != FAGMGGJEEDO.AACGEKCJNAB)
		{
			return false;
		}
		if (MMEEKIOMPOL != FAGMGGJEEDO.MMEEKIOMPOL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IGPMLGODBEM()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IGPMLGODBEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.AACGEKCJNAB != 0)
			{
				AACGEKCJNAB = FAGMGGJEEDO.AACGEKCJNAB;
			}
			if (FAGMGGJEEDO.MMEEKIOMPOL != 0L)
			{
				MMEEKIOMPOL = FAGMGGJEEDO.MMEEKIOMPOL;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IGPMLGODBEM);
	}

	[DebuggerNonUserCode]
	public IGPMLGODBEM(IGPMLGODBEM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		EGFDIKNJEAB = FAGMGGJEEDO.EGFDIKNJEAB;
		DHJHBOOKGGJ = FAGMGGJEEDO.DHJHBOOKGGJ;
	}

	[DebuggerNonUserCode]
	public IGPMLGODBEM Clone()
	{
		return new IGPMLGODBEM(this);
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AACGEKCJNAB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MMEEKIOMPOL = NJLELAOLJLP.ReadUInt64();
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
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (AACGEKCJNAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AACGEKCJNAB);
		}
		if (MMEEKIOMPOL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(MMEEKIOMPOL);
		}
	}
}
