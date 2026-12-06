using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AMPKLFJANDA : FNJFJGIKAEC, IMessage<AMPKLFJANDA>, IMessage, IEquatable<AMPKLFJANDA>, IDeepCloneable<AMPKLFJANDA>
{
	private static readonly MessageParser<AMPKLFJANDA> MMNJJHHIGGP = new MessageParser<AMPKLFJANDA>(() => new AMPKLFJANDA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int EEJIAIANDCM = 4;

	private uint OFIIOLANOMP;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HAKAPFAHLKF = 6;

	private static readonly FieldCodec<uint> KEMNOEAKAJE = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> BABHCLEGEBJ = new RepeatedField<uint>();

	public const int CPJIALNDAFJ = 7;

	private JPKBLHJDOAI NNLADGNGCNF;

	public const int BDEDCELHFID = 8;

	private string CMDGFFPBJKP = "";

	[DebuggerNonUserCode]
	public static MessageParser<AMPKLFJANDA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueBuffCofigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGMMJGIAPCA
	{
		get
		{
			return OFIIOLANOMP;
		}
		set
		{
			OFIIOLANOMP = value;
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
	public RepeatedField<uint> NPDIPFDFGOF => BABHCLEGEBJ;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GADINIEJECJ
	{
		get
		{
			return NNLADGNGCNF;
		}
		set
		{
			NNLADGNGCNF = value;
		}
	}

	[DebuggerNonUserCode]
	public string MHEOFPKFHEI
	{
		get
		{
			return CMDGFFPBJKP;
		}
		set
		{
			CMDGFFPBJKP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint MFMILBNKCPM => IGMMJGIAPCA;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<uint> IICDFPMHHKG => NPDIPFDFGOF;

	public JPKBLHJDOAI GBFCMCPIHAF => GADINIEJECJ;

	public string BOBFHGFNCKJ => MHEOFPKFHEI;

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
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IGMMJGIAPCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 48u:
			case 50u:
				BABHCLEGEBJ.AddEntriesFrom(NJLELAOLJLP, KEMNOEAKAJE);
				break;
			case 58u:
				if (NNLADGNGCNF == null)
				{
					NNLADGNGCNF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NNLADGNGCNF);
				break;
			case 66u:
				MHEOFPKFHEI = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AMPKLFJANDA()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMPKLFJANDA);
	}

	[DebuggerNonUserCode]
	public bool Equals(AMPKLFJANDA FAGMGGJEEDO)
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
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (IGMMJGIAPCA != FAGMGGJEEDO.IGMMJGIAPCA)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!BABHCLEGEBJ.Equals(FAGMGGJEEDO.BABHCLEGEBJ))
		{
			return false;
		}
		if (!object.Equals(GADINIEJECJ, FAGMGGJEEDO.GADINIEJECJ))
		{
			return false;
		}
		if (MHEOFPKFHEI != FAGMGGJEEDO.MHEOFPKFHEI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AMPKLFJANDA(AMPKLFJANDA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		OFIIOLANOMP = FAGMGGJEEDO.OFIIOLANOMP;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		BABHCLEGEBJ = FAGMGGJEEDO.BABHCLEGEBJ.Clone();
		GADINIEJECJ = ((FAGMGGJEEDO.NNLADGNGCNF != null) ? FAGMGGJEEDO.GADINIEJECJ.Clone() : null);
		CMDGFFPBJKP = FAGMGGJEEDO.CMDGFFPBJKP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMPKLFJANDA FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.IGMMJGIAPCA != 0)
		{
			IGMMJGIAPCA = FAGMGGJEEDO.IGMMJGIAPCA;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		BABHCLEGEBJ.Add(FAGMGGJEEDO.BABHCLEGEBJ);
		if (FAGMGGJEEDO.NNLADGNGCNF != null)
		{
			if (NNLADGNGCNF == null)
			{
				NNLADGNGCNF = new JPKBLHJDOAI();
			}
			GADINIEJECJ.MergeFrom(FAGMGGJEEDO.GADINIEJECJ);
		}
		if (FAGMGGJEEDO.MHEOFPKFHEI.Length != 0)
		{
			MHEOFPKFHEI = FAGMGGJEEDO.MHEOFPKFHEI;
		}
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
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (IGMMJGIAPCA != 0)
		{
			num ^= IGMMJGIAPCA.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= BABHCLEGEBJ.GetHashCode();
		if (NNLADGNGCNF != null)
		{
			num ^= GADINIEJECJ.GetHashCode();
		}
		if (MHEOFPKFHEI.Length != 0)
		{
			num ^= MHEOFPKFHEI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (IGMMJGIAPCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IGMMJGIAPCA);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		BABHCLEGEBJ.WriteTo(PIDKCNDGKEF, KEMNOEAKAJE);
		if (NNLADGNGCNF != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(GADINIEJECJ);
		}
		if (MHEOFPKFHEI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(MHEOFPKFHEI);
		}
	}

	[DebuggerNonUserCode]
	public AMPKLFJANDA Clone()
	{
		return new AMPKLFJANDA(this);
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
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (IGMMJGIAPCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGMMJGIAPCA);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		num += BABHCLEGEBJ.CalculateSize(KEMNOEAKAJE);
		if (NNLADGNGCNF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GADINIEJECJ);
		}
		if (MHEOFPKFHEI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MHEOFPKFHEI);
		}
		return num;
	}
}
