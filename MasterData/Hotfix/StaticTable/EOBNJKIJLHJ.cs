using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EOBNJKIJLHJ : FNJFJGIKAEC, IMessage<EOBNJKIJLHJ>, IMessage, IEquatable<EOBNJKIJLHJ>, IDeepCloneable<EOBNJKIJLHJ>
{
	private static readonly MessageParser<EOBNJKIJLHJ> MMNJJHHIGGP = new MessageParser<EOBNJKIJLHJ>(() => new EOBNJKIJLHJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int CCBNAFCODNB = 3;

	private uint EAGHOAJIIFB;

	public const int PDPACJBHOPE = 4;

	private uint BEPKGOFGBAF;

	public const int LPDMKABEHLJ = 5;

	private static readonly FieldCodec<uint> MNAIPCFIFFB = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> PPEKMLDDNND = new RepeatedField<uint>();

	public const int IDDCCEEDIKK = 6;

	private uint JMGDKMOLFMP;

	[DebuggerNonUserCode]
	public static MessageParser<EOBNJKIJLHJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessMainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IHJOJEDAKMH
	{
		get
		{
			return BEPKGOFGBAF;
		}
		set
		{
			BEPKGOFGBAF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OMPKIALFHKL => PPEKMLDDNND;

	[DebuggerNonUserCode]
	public uint BNNPIGHEGDI
	{
		get
		{
			return JMGDKMOLFMP;
		}
		set
		{
			JMGDKMOLFMP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public uint MIMIPLKFPGN => IHJOJEDAKMH;

	public RepeatedField<uint> KOPEKKOAHAD => OMPKIALFHKL;

	public uint MLDLIHPEINM => BNNPIGHEGDI;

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
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		if (IHJOJEDAKMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IHJOJEDAKMH);
		}
		PPEKMLDDNND.WriteTo(PIDKCNDGKEF, MNAIPCFIFFB);
		if (BNNPIGHEGDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BNNPIGHEGDI);
		}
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
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IHJOJEDAKMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				PPEKMLDDNND.AddEntriesFrom(NJLELAOLJLP, MNAIPCFIFFB);
				break;
			case 48u:
				BNNPIGHEGDI = NJLELAOLJLP.ReadUInt32();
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		if (IHJOJEDAKMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHJOJEDAKMH);
		}
		num += PPEKMLDDNND.CalculateSize(MNAIPCFIFFB);
		if (BNNPIGHEGDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNNPIGHEGDI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(EOBNJKIJLHJ FAGMGGJEEDO)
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
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (IHJOJEDAKMH != FAGMGGJEEDO.IHJOJEDAKMH)
		{
			return false;
		}
		if (!PPEKMLDDNND.Equals(FAGMGGJEEDO.PPEKMLDDNND))
		{
			return false;
		}
		if (BNNPIGHEGDI != FAGMGGJEEDO.BNNPIGHEGDI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EOBNJKIJLHJ);
	}

	[DebuggerNonUserCode]
	public EOBNJKIJLHJ()
	{
	}

	[DebuggerNonUserCode]
	public EOBNJKIJLHJ(EOBNJKIJLHJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		BEPKGOFGBAF = FAGMGGJEEDO.BEPKGOFGBAF;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND.Clone();
		JMGDKMOLFMP = FAGMGGJEEDO.JMGDKMOLFMP;
	}

	[DebuggerNonUserCode]
	public EOBNJKIJLHJ Clone()
	{
		return new EOBNJKIJLHJ(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EOBNJKIJLHJ FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
		}
		if (FAGMGGJEEDO.IHJOJEDAKMH != 0)
		{
			IHJOJEDAKMH = FAGMGGJEEDO.IHJOJEDAKMH;
		}
		PPEKMLDDNND.Add(FAGMGGJEEDO.PPEKMLDDNND);
		if (FAGMGGJEEDO.BNNPIGHEGDI != 0)
		{
			BNNPIGHEGDI = FAGMGGJEEDO.BNNPIGHEGDI;
		}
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
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		if (IHJOJEDAKMH != 0)
		{
			num ^= IHJOJEDAKMH.GetHashCode();
		}
		num ^= PPEKMLDDNND.GetHashCode();
		if (BNNPIGHEGDI != 0)
		{
			num ^= BNNPIGHEGDI.GetHashCode();
		}
		return num;
	}
}
