using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OOGCEMJDKHA : FNJFJGIKAEC, IMessage<OOGCEMJDKHA>, IMessage, IEquatable<OOGCEMJDKHA>, IDeepCloneable<OOGCEMJDKHA>
{
	private static readonly MessageParser<OOGCEMJDKHA> MMNJJHHIGGP = new MessageParser<OOGCEMJDKHA>(() => new OOGCEMJDKHA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OCMIDOLJJOO = 2;

	private JPKBLHJDOAI OHGHBPDONFA;

	public const int CHDOHOGNPCF = 3;

	private string EIPBMPPCBML = "";

	public const int LBOOPPOADAI = 4;

	private uint MOKPMAIODLP;

	public const int ADCFMNAHBMK = 5;

	private JPKBLHJDOAI EPLICEGMBOE;

	public const int ICPNFFPJFIF = 6;

	private uint BIMPBKMBHCH;

	[DebuggerNonUserCode]
	public static MessageParser<OOGCEMJDKHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonEnemyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI AGPLMNMAPKE
	{
		get
		{
			return OHGHBPDONFA;
		}
		set
		{
			OHGHBPDONFA = value;
		}
	}

	[DebuggerNonUserCode]
	public string EIBCBJCHNMN
	{
		get
		{
			return EIPBMPPCBML;
		}
		set
		{
			EIPBMPPCBML = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DCDGOJAGMAF
	{
		get
		{
			return MOKPMAIODLP;
		}
		set
		{
			MOKPMAIODLP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PGKCGGGNDMM
	{
		get
		{
			return EPLICEGMBOE;
		}
		set
		{
			EPLICEGMBOE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AHKOPNPDABI
	{
		get
		{
			return BIMPBKMBHCH;
		}
		set
		{
			BIMPBKMBHCH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI PEGGPCFLEEN => AGPLMNMAPKE;

	public string HHGCHBFGACM => EIBCBJCHNMN;

	public uint OGIDNFAPCJC => DCDGOJAGMAF;

	public JPKBLHJDOAI MCAFHGPEPKF => PGKCGGGNDMM;

	public uint FCHHFMMOIML => AHKOPNPDABI;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OHGHBPDONFA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(AGPLMNMAPKE);
		}
		if (EIBCBJCHNMN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(EIBCBJCHNMN);
		}
		if (DCDGOJAGMAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DCDGOJAGMAF);
		}
		if (EPLICEGMBOE != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(PGKCGGGNDMM);
		}
		if (AHKOPNPDABI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AHKOPNPDABI);
		}
	}

	[DebuggerNonUserCode]
	public OOGCEMJDKHA()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OOGCEMJDKHA FAGMGGJEEDO)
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
		if (!object.Equals(AGPLMNMAPKE, FAGMGGJEEDO.AGPLMNMAPKE))
		{
			return false;
		}
		if (EIBCBJCHNMN != FAGMGGJEEDO.EIBCBJCHNMN)
		{
			return false;
		}
		if (DCDGOJAGMAF != FAGMGGJEEDO.DCDGOJAGMAF)
		{
			return false;
		}
		if (!object.Equals(PGKCGGGNDMM, FAGMGGJEEDO.PGKCGGGNDMM))
		{
			return false;
		}
		if (AHKOPNPDABI != FAGMGGJEEDO.AHKOPNPDABI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOGCEMJDKHA);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OHGHBPDONFA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AGPLMNMAPKE);
		}
		if (EIBCBJCHNMN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EIBCBJCHNMN);
		}
		if (DCDGOJAGMAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCDGOJAGMAF);
		}
		if (EPLICEGMBOE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PGKCGGGNDMM);
		}
		if (AHKOPNPDABI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHKOPNPDABI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OOGCEMJDKHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OHGHBPDONFA != null)
		{
			if (OHGHBPDONFA == null)
			{
				OHGHBPDONFA = new JPKBLHJDOAI();
			}
			AGPLMNMAPKE.MergeFrom(FAGMGGJEEDO.AGPLMNMAPKE);
		}
		if (FAGMGGJEEDO.EIBCBJCHNMN.Length != 0)
		{
			EIBCBJCHNMN = FAGMGGJEEDO.EIBCBJCHNMN;
		}
		if (FAGMGGJEEDO.DCDGOJAGMAF != 0)
		{
			DCDGOJAGMAF = FAGMGGJEEDO.DCDGOJAGMAF;
		}
		if (FAGMGGJEEDO.EPLICEGMBOE != null)
		{
			if (EPLICEGMBOE == null)
			{
				EPLICEGMBOE = new JPKBLHJDOAI();
			}
			PGKCGGGNDMM.MergeFrom(FAGMGGJEEDO.PGKCGGGNDMM);
		}
		if (FAGMGGJEEDO.AHKOPNPDABI != 0)
		{
			AHKOPNPDABI = FAGMGGJEEDO.AHKOPNPDABI;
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
				if (OHGHBPDONFA == null)
				{
					OHGHBPDONFA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OHGHBPDONFA);
				break;
			case 26u:
				EIBCBJCHNMN = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				DCDGOJAGMAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (EPLICEGMBOE == null)
				{
					EPLICEGMBOE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EPLICEGMBOE);
				break;
			case 48u:
				AHKOPNPDABI = NJLELAOLJLP.ReadUInt32();
				break;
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OHGHBPDONFA != null)
		{
			num ^= AGPLMNMAPKE.GetHashCode();
		}
		if (EIBCBJCHNMN.Length != 0)
		{
			num ^= EIBCBJCHNMN.GetHashCode();
		}
		if (DCDGOJAGMAF != 0)
		{
			num ^= DCDGOJAGMAF.GetHashCode();
		}
		if (EPLICEGMBOE != null)
		{
			num ^= PGKCGGGNDMM.GetHashCode();
		}
		if (AHKOPNPDABI != 0)
		{
			num ^= AHKOPNPDABI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OOGCEMJDKHA(OOGCEMJDKHA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AGPLMNMAPKE = ((FAGMGGJEEDO.OHGHBPDONFA != null) ? FAGMGGJEEDO.AGPLMNMAPKE.Clone() : null);
		EIPBMPPCBML = FAGMGGJEEDO.EIPBMPPCBML;
		MOKPMAIODLP = FAGMGGJEEDO.MOKPMAIODLP;
		PGKCGGGNDMM = ((FAGMGGJEEDO.EPLICEGMBOE != null) ? FAGMGGJEEDO.PGKCGGGNDMM.Clone() : null);
		BIMPBKMBHCH = FAGMGGJEEDO.BIMPBKMBHCH;
	}

	[DebuggerNonUserCode]
	public OOGCEMJDKHA Clone()
	{
		return new OOGCEMJDKHA(this);
	}
}
