using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JAJHFFPJOEK : FNJFJGIKAEC, IMessage<JAJHFFPJOEK>, IMessage, IEquatable<JAJHFFPJOEK>, IDeepCloneable<JAJHFFPJOEK>, OCKHJIPBLAO
{
	private static readonly MessageParser<JAJHFFPJOEK> MMNJJHHIGGP = new MessageParser<JAJHFFPJOEK>(() => new JAJHFFPJOEK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int PMNJFJBCPOF = 3;

	private static readonly MapField<uint, uint>.Codec DMNJOHLBONF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> GMAEGAGBNEP = new MapField<uint, uint>();

	public const int PMCFAKPFBLO = 4;

	private string KAHJPDECKEL = "";

	public List<MPCAEBJJGFD> OCOHELOCBIG;

	[DebuggerNonUserCode]
	public static MessageParser<JAJHFFPJOEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PrizeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GMNOFFPKLPG => GMAEGAGBNEP;

	[DebuggerNonUserCode]
	public string BDMPMGPJDOH
	{
		get
		{
			return KAHJPDECKEL;
		}
		set
		{
			KAHJPDECKEL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public MapField<uint, uint> JBLKLPGMHHM => GMNOFFPKLPG;

	public string HPIFBBHAPHL => BDMPMGPJDOH;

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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				GMAEGAGBNEP.AddEntriesFrom(NJLELAOLJLP, DMNJOHLBONF);
				break;
			case 34u:
				BDMPMGPJDOH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public void Init()
	{
		OCOHELOCBIG = NBMKIOOOKLH.MACAPDGEJFK(JBLKLPGMHHM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		num += GMAEGAGBNEP.CalculateSize(DMNJOHLBONF);
		if (BDMPMGPJDOH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BDMPMGPJDOH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JAJHFFPJOEK);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JAJHFFPJOEK(JAJHFFPJOEK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		GMAEGAGBNEP = FAGMGGJEEDO.GMAEGAGBNEP.Clone();
		KAHJPDECKEL = FAGMGGJEEDO.KAHJPDECKEL;
	}

	[DebuggerNonUserCode]
	public bool Equals(JAJHFFPJOEK FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (!GMNOFFPKLPG.Equals(FAGMGGJEEDO.GMNOFFPKLPG))
		{
			return false;
		}
		if (BDMPMGPJDOH != FAGMGGJEEDO.BDMPMGPJDOH)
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
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		GMAEGAGBNEP.WriteTo(PIDKCNDGKEF, DMNJOHLBONF);
		if (BDMPMGPJDOH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BDMPMGPJDOH);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JAJHFFPJOEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			GMAEGAGBNEP.Add(FAGMGGJEEDO.GMAEGAGBNEP);
			if (FAGMGGJEEDO.BDMPMGPJDOH.Length != 0)
			{
				BDMPMGPJDOH = FAGMGGJEEDO.BDMPMGPJDOH;
			}
		}
	}

	[DebuggerNonUserCode]
	public JAJHFFPJOEK Clone()
	{
		return new JAJHFFPJOEK(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= GMNOFFPKLPG.GetHashCode();
		if (BDMPMGPJDOH.Length != 0)
		{
			num ^= BDMPMGPJDOH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JAJHFFPJOEK()
	{
	}
}
