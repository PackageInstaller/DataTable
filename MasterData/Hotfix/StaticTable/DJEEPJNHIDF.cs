using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DJEEPJNHIDF : FNJFJGIKAEC, IMessage<DJEEPJNHIDF>, IMessage, IEquatable<DJEEPJNHIDF>, IDeepCloneable<DJEEPJNHIDF>
{
	private static readonly MessageParser<DJEEPJNHIDF> MMNJJHHIGGP = new MessageParser<DJEEPJNHIDF>(() => new DJEEPJNHIDF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OMPMJHAMKDA = 3;

	private uint MHDBDPPPOCD;

	public const int KHJLDEGMBPK = 4;

	private uint NONADLJIBJH;

	public const int KODPJJEPFAD = 5;

	private static readonly FieldCodec<uint> CGNIKCJOJBD = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> HKCOBFLGPMC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DJEEPJNHIDF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarAreaGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CGEDDMCHJBL
	{
		get
		{
			return MHDBDPPPOCD;
		}
		set
		{
			MHDBDPPPOCD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IGANCIMPHNK => HKCOBFLGPMC;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint NOGENGNJOPL => CGEDDMCHJBL;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public RepeatedField<uint> FHPEIBHNCNJ => IGANCIMPHNK;

	[DebuggerNonUserCode]
	public DJEEPJNHIDF(DJEEPJNHIDF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		MHDBDPPPOCD = FAGMGGJEEDO.MHDBDPPPOCD;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		HKCOBFLGPMC = FAGMGGJEEDO.HKCOBFLGPMC.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (CGEDDMCHJBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CGEDDMCHJBL);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		HKCOBFLGPMC.WriteTo(PIDKCNDGKEF, CGNIKCJOJBD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DJEEPJNHIDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.CGEDDMCHJBL != 0)
		{
			CGEDDMCHJBL = FAGMGGJEEDO.CGEDDMCHJBL;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		HKCOBFLGPMC.Add(FAGMGGJEEDO.HKCOBFLGPMC);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (CGEDDMCHJBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGEDDMCHJBL);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		return num + HKCOBFLGPMC.CalculateSize(CGNIKCJOJBD);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJEEPJNHIDF);
	}

	[DebuggerNonUserCode]
	public DJEEPJNHIDF()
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				CGEDDMCHJBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				HKCOBFLGPMC.AddEntriesFrom(NJLELAOLJLP, CGNIKCJOJBD);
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
	public bool Equals(DJEEPJNHIDF FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (CGEDDMCHJBL != FAGMGGJEEDO.CGEDDMCHJBL)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (!HKCOBFLGPMC.Equals(FAGMGGJEEDO.HKCOBFLGPMC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DJEEPJNHIDF Clone()
	{
		return new DJEEPJNHIDF(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CGEDDMCHJBL != 0)
		{
			num ^= CGEDDMCHJBL.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		return num ^ HKCOBFLGPMC.GetHashCode();
	}
}
