using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LCEEHEILKCH : FNJFJGIKAEC, IMessage<LCEEHEILKCH>, IMessage, IEquatable<LCEEHEILKCH>, IDeepCloneable<LCEEHEILKCH>
{
	private static readonly MessageParser<LCEEHEILKCH> MMNJJHHIGGP = new MessageParser<LCEEHEILKCH>(() => new LCEEHEILKCH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int PACPDJECJAL = 3;

	private uint EDIDEDGJCGF;

	public const int PEIIKENJKFB = 4;

	private uint DHJHBOOKGGJ;

	public const int LGJGEALGIBK = 5;

	private uint JCGGNJMJEHE;

	public const int LAJALFJENKH = 6;

	private uint PIHDDFKBLJN;

	public const int OFAAMBFHANO = 7;

	private JPKBLHJDOAI FHPPELNGFKO;

	[DebuggerNonUserCode]
	public static MessageParser<LCEEHEILKCH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootEvaluationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LBPJKPPNHCF
	{
		get
		{
			return EDIDEDGJCGF;
		}
		set
		{
			EDIDEDGJCGF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MMEEKIOMPOL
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
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MPJMIECEDNM
	{
		get
		{
			return FHPPELNGFKO;
		}
		set
		{
			FHPPELNGFKO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint PBCLAAODMFO => LBPJKPPNHCF;

	public uint GCPJKAMBJDJ => MMEEKIOMPOL;

	public uint CFPDINLKEEA => OOPCDMFNNIE;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public JPKBLHJDOAI NJLPJEPKELD => MPJMIECEDNM;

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
				LBPJKPPNHCF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MMEEKIOMPOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (FHPPELNGFKO == null)
				{
					FHPPELNGFKO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FHPPELNGFKO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LCEEHEILKCH Clone()
	{
		return new LCEEHEILKCH(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LCEEHEILKCH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LCEEHEILKCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.LBPJKPPNHCF != 0)
		{
			LBPJKPPNHCF = FAGMGGJEEDO.LBPJKPPNHCF;
		}
		if (FAGMGGJEEDO.MMEEKIOMPOL != 0)
		{
			MMEEKIOMPOL = FAGMGGJEEDO.MMEEKIOMPOL;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.FHPPELNGFKO != null)
		{
			if (FHPPELNGFKO == null)
			{
				FHPPELNGFKO = new JPKBLHJDOAI();
			}
			MPJMIECEDNM.MergeFrom(FAGMGGJEEDO.MPJMIECEDNM);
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
		if (LBPJKPPNHCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LBPJKPPNHCF);
		}
		if (MMEEKIOMPOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MMEEKIOMPOL);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (FHPPELNGFKO != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(MPJMIECEDNM);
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
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (LBPJKPPNHCF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBPJKPPNHCF);
		}
		if (MMEEKIOMPOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMEEKIOMPOL);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (FHPPELNGFKO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MPJMIECEDNM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LCEEHEILKCH()
	{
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
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (LBPJKPPNHCF != 0)
		{
			num ^= LBPJKPPNHCF.GetHashCode();
		}
		if (MMEEKIOMPOL != 0)
		{
			num ^= MMEEKIOMPOL.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (FHPPELNGFKO != null)
		{
			num ^= MPJMIECEDNM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LCEEHEILKCH(LCEEHEILKCH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		EDIDEDGJCGF = FAGMGGJEEDO.EDIDEDGJCGF;
		DHJHBOOKGGJ = FAGMGGJEEDO.DHJHBOOKGGJ;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		MPJMIECEDNM = ((FAGMGGJEEDO.FHPPELNGFKO != null) ? FAGMGGJEEDO.MPJMIECEDNM.Clone() : null);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(LCEEHEILKCH FAGMGGJEEDO)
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
		if (LBPJKPPNHCF != FAGMGGJEEDO.LBPJKPPNHCF)
		{
			return false;
		}
		if (MMEEKIOMPOL != FAGMGGJEEDO.MMEEKIOMPOL)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (!object.Equals(MPJMIECEDNM, FAGMGGJEEDO.MPJMIECEDNM))
		{
			return false;
		}
		return true;
	}
}
