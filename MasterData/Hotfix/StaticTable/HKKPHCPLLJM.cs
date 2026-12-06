using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HKKPHCPLLJM : FNJFJGIKAEC, IMessage<HKKPHCPLLJM>, IMessage, IEquatable<HKKPHCPLLJM>, IDeepCloneable<HKKPHCPLLJM>
{
	private static readonly MessageParser<HKKPHCPLLJM> MMNJJHHIGGP = new MessageParser<HKKPHCPLLJM>(() => new HKKPHCPLLJM());

	public const int FDKHLMIMDFN = 1;

	private uint KNMOEHPGIFE;

	public const int BMAMHMJOHBL = 2;

	private uint KEDGLHMJMIG;

	public const int LBGPDPGJEEP = 3;

	private static readonly FieldCodec<uint> ANBHMLNEENO = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> JGMBOHMPEFF = new RepeatedField<uint>();

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	[DebuggerNonUserCode]
	public static MessageParser<HKKPHCPLLJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSystemQuestGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public uint GKKGIDAEMFK
	{
		get
		{
			return KEDGLHMJMIG;
		}
		set
		{
			KEDGLHMJMIG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OFKMGJCHFII => JGMBOHMPEFF;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint MOCPBJJIDNB => GKKGIDAEMFK;

	public RepeatedField<uint> GIMNIJDMLAA => OFKMGJCHFII;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (GKKGIDAEMFK != 0)
		{
			num ^= GKKGIDAEMFK.GetHashCode();
		}
		num ^= JGMBOHMPEFF.GetHashCode();
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return NIGNAOPNOIE;
	}

	[DebuggerNonUserCode]
	public HKKPHCPLLJM Clone()
	{
		return new HKKPHCPLLJM(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (GKKGIDAEMFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GKKGIDAEMFK);
		}
		JGMBOHMPEFF.WriteTo(PIDKCNDGKEF, ANBHMLNEENO);
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (GKKGIDAEMFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKKGIDAEMFK);
		}
		num += JGMBOHMPEFF.CalculateSize(ANBHMLNEENO);
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(HKKPHCPLLJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (GKKGIDAEMFK != FAGMGGJEEDO.GKKGIDAEMFK)
		{
			return false;
		}
		if (!JGMBOHMPEFF.Equals(FAGMGGJEEDO.JGMBOHMPEFF))
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HKKPHCPLLJM(HKKPHCPLLJM FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		KEDGLHMJMIG = FAGMGGJEEDO.KEDGLHMJMIG;
		JGMBOHMPEFF = FAGMGGJEEDO.JGMBOHMPEFF.Clone();
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HKKPHCPLLJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.GKKGIDAEMFK != 0)
		{
			GKKGIDAEMFK = FAGMGGJEEDO.GKKGIDAEMFK;
		}
		JGMBOHMPEFF.Add(FAGMGGJEEDO.JGMBOHMPEFF);
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
	}

	[DebuggerNonUserCode]
	public HKKPHCPLLJM()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKKPHCPLLJM);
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GKKGIDAEMFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				JGMBOHMPEFF.AddEntriesFrom(NJLELAOLJLP, ANBHMLNEENO);
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			}
		}
	}
}
