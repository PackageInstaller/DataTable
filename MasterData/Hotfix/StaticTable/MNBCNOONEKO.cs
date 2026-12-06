using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MNBCNOONEKO : FNJFJGIKAEC, IMessage<MNBCNOONEKO>, IMessage, IEquatable<MNBCNOONEKO>, IDeepCloneable<MNBCNOONEKO>
{
	private static readonly MessageParser<MNBCNOONEKO> MMNJJHHIGGP = new MessageParser<MNBCNOONEKO>(() => new MNBCNOONEKO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OBBBDFLIJJC = 2;

	private static readonly MapField<uint, uint>.Codec HFNEEMDMFGE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> LNKLLFGEHMJ = new MapField<uint, uint>();

	public const int NFNFBABNKNG = 3;

	private static readonly MapField<uint, uint>.Codec DEKOEBKFBAA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> HAMMECCAALB = new MapField<uint, uint>();

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MFEIMPBPFDG = 5;

	private string DANNGMOMDMH = "";

	[DebuggerNonUserCode]
	public static MessageParser<MNBCNOONEKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModPowerEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, uint> IGODINGGGAD => LNKLLFGEHMJ;

	[DebuggerNonUserCode]
	public MapField<uint, uint> LHHBKPKOOAF => HAMMECCAALB;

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

	[DebuggerNonUserCode]
	public string CGGDBKDMMPF
	{
		get
		{
			return DANNGMOMDMH;
		}
		set
		{
			DANNGMOMDMH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MapField<uint, uint> HGDDJAGKGOF => IGODINGGGAD;

	public MapField<uint, uint> APBCANINJON => LHHBKPKOOAF;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string HOLIGFLIEDK => CGGDBKDMMPF;

	[DebuggerNonUserCode]
	public void MergeFrom(MNBCNOONEKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		LNKLLFGEHMJ.Add(FAGMGGJEEDO.LNKLLFGEHMJ);
		HAMMECCAALB.Add(FAGMGGJEEDO.HAMMECCAALB);
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.CGGDBKDMMPF.Length != 0)
		{
			CGGDBKDMMPF = FAGMGGJEEDO.CGGDBKDMMPF;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MNBCNOONEKO(MNBCNOONEKO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LNKLLFGEHMJ = FAGMGGJEEDO.LNKLLFGEHMJ.Clone();
		HAMMECCAALB = FAGMGGJEEDO.HAMMECCAALB.Clone();
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		DANNGMOMDMH = FAGMGGJEEDO.DANNGMOMDMH;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= IGODINGGGAD.GetHashCode();
		num ^= LHHBKPKOOAF.GetHashCode();
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num ^= CGGDBKDMMPF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MNBCNOONEKO Clone()
	{
		return new MNBCNOONEKO(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += LNKLLFGEHMJ.CalculateSize(HFNEEMDMFGE);
		num += HAMMECCAALB.CalculateSize(DEKOEBKFBAA);
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGGDBKDMMPF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNBCNOONEKO);
	}

	[DebuggerNonUserCode]
	public MNBCNOONEKO()
	{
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
			case 18u:
				LNKLLFGEHMJ.AddEntriesFrom(NJLELAOLJLP, HFNEEMDMFGE);
				break;
			case 26u:
				HAMMECCAALB.AddEntriesFrom(NJLELAOLJLP, DEKOEBKFBAA);
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				CGGDBKDMMPF = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(MNBCNOONEKO FAGMGGJEEDO)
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
		if (!IGODINGGGAD.Equals(FAGMGGJEEDO.IGODINGGGAD))
		{
			return false;
		}
		if (!LHHBKPKOOAF.Equals(FAGMGGJEEDO.LHHBKPKOOAF))
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (CGGDBKDMMPF != FAGMGGJEEDO.CGGDBKDMMPF)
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
		LNKLLFGEHMJ.WriteTo(PIDKCNDGKEF, HFNEEMDMFGE);
		HAMMECCAALB.WriteTo(PIDKCNDGKEF, DEKOEBKFBAA);
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(CGGDBKDMMPF);
		}
	}
}
