using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JDEBPHNNPBC : FNJFJGIKAEC, IMessage<JDEBPHNNPBC>, IMessage, IEquatable<JDEBPHNNPBC>, IDeepCloneable<JDEBPHNNPBC>
{
	private static readonly MessageParser<JDEBPHNNPBC> MMNJJHHIGGP = new MessageParser<JDEBPHNNPBC>(() => new JDEBPHNNPBC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int FEJEFIAEJJN = 3;

	private JHCFGJPMEPJ ENNMICDJHMJ;

	public const int LBBCNFJBOJJ = 4;

	private uint HEIMIDCOCLD;

	public const int CAJGAFIGGEN = 5;

	private static readonly MapField<uint, uint>.Codec OCNOFNHPNAP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> CPJBKHEBDIO = new MapField<uint, uint>();

	public const int GGKFBHKANLA = 6;

	private uint ANIGEPFCIAD;

	public const int GGOECJMOCLC = 7;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MNEHGKLCFNA = 8;

	private string IJPAENLAOPI = "";

	[DebuggerNonUserCode]
	public static MessageParser<JDEBPHNNPBC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightAutoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JHCFGJPMEPJ MEKJKBDHJDG
	{
		get
		{
			return ENNMICDJHMJ;
		}
		set
		{
			ENNMICDJHMJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AJHCLIPHIDA
	{
		get
		{
			return HEIMIDCOCLD;
		}
		set
		{
			HEIMIDCOCLD = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> HNGACEDKJOA => CPJBKHEBDIO;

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
	public string APEDLPOOPNA
	{
		get
		{
			return IJPAENLAOPI;
		}
		set
		{
			IJPAENLAOPI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public JHCFGJPMEPJ DJJEEANGLAA => MEKJKBDHJDG;

	public uint GDNPOLGECJG => AJHCLIPHIDA;

	public MapField<uint, uint> DKFIMLKHMJN => HNGACEDKJOA;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string IHGCLHLMLHI => APEDLPOOPNA;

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
			case 26u:
				if (ENNMICDJHMJ == null)
				{
					ENNMICDJHMJ = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(ENNMICDJHMJ);
				break;
			case 32u:
				AJHCLIPHIDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				CPJBKHEBDIO.AddEntriesFrom(NJLELAOLJLP, OCNOFNHPNAP);
				break;
			case 48u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 66u:
				APEDLPOOPNA = NJLELAOLJLP.ReadString();
				break;
			}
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
		if (ENNMICDJHMJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MEKJKBDHJDG);
		}
		if (AJHCLIPHIDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJHCLIPHIDA);
		}
		num += CPJBKHEBDIO.CalculateSize(OCNOFNHPNAP);
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (APEDLPOOPNA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(APEDLPOOPNA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JDEBPHNNPBC Clone()
	{
		return new JDEBPHNNPBC(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JDEBPHNNPBC);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JDEBPHNNPBC(JDEBPHNNPBC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		MEKJKBDHJDG = ((FAGMGGJEEDO.ENNMICDJHMJ != null) ? FAGMGGJEEDO.MEKJKBDHJDG.Clone() : null);
		HEIMIDCOCLD = FAGMGGJEEDO.HEIMIDCOCLD;
		CPJBKHEBDIO = FAGMGGJEEDO.CPJBKHEBDIO.Clone();
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		IJPAENLAOPI = FAGMGGJEEDO.IJPAENLAOPI;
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
		if (ENNMICDJHMJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MEKJKBDHJDG);
		}
		if (AJHCLIPHIDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AJHCLIPHIDA);
		}
		CPJBKHEBDIO.WriteTo(PIDKCNDGKEF, OCNOFNHPNAP);
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (APEDLPOOPNA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(APEDLPOOPNA);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JDEBPHNNPBC FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.ENNMICDJHMJ != null)
		{
			if (ENNMICDJHMJ == null)
			{
				ENNMICDJHMJ = new JHCFGJPMEPJ();
			}
			MEKJKBDHJDG.MergeFrom(FAGMGGJEEDO.MEKJKBDHJDG);
		}
		if (FAGMGGJEEDO.AJHCLIPHIDA != 0)
		{
			AJHCLIPHIDA = FAGMGGJEEDO.AJHCLIPHIDA;
		}
		CPJBKHEBDIO.Add(FAGMGGJEEDO.CPJBKHEBDIO);
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.APEDLPOOPNA.Length != 0)
		{
			APEDLPOOPNA = FAGMGGJEEDO.APEDLPOOPNA;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JDEBPHNNPBC FAGMGGJEEDO)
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
		if (!object.Equals(MEKJKBDHJDG, FAGMGGJEEDO.MEKJKBDHJDG))
		{
			return false;
		}
		if (AJHCLIPHIDA != FAGMGGJEEDO.AJHCLIPHIDA)
		{
			return false;
		}
		if (!HNGACEDKJOA.Equals(FAGMGGJEEDO.HNGACEDKJOA))
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (APEDLPOOPNA != FAGMGGJEEDO.APEDLPOOPNA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JDEBPHNNPBC()
	{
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
		if (ENNMICDJHMJ != null)
		{
			num ^= MEKJKBDHJDG.GetHashCode();
		}
		if (AJHCLIPHIDA != 0)
		{
			num ^= AJHCLIPHIDA.GetHashCode();
		}
		num ^= HNGACEDKJOA.GetHashCode();
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (APEDLPOOPNA.Length != 0)
		{
			num ^= APEDLPOOPNA.GetHashCode();
		}
		return num;
	}
}
