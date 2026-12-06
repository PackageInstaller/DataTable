using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BAKDEEOMEOF : FNJFJGIKAEC, IMessage<BAKDEEOMEOF>, IMessage, IEquatable<BAKDEEOMEOF>, IDeepCloneable<BAKDEEOMEOF>
{
	private static readonly MessageParser<BAKDEEOMEOF> MMNJJHHIGGP = new MessageParser<BAKDEEOMEOF>(() => new BAKDEEOMEOF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HBGOFNHFGNK = 3;

	private string IJLNFFBALJC = "";

	public const int NKNFFIHLHEP = 4;

	private string JCCHPCLKLPK = "";

	public const int MJKOOOBKBDP = 5;

	private JPKBLHJDOAI KCBCLDAGKAK;

	[DebuggerNonUserCode]
	public static MessageParser<BAKDEEOMEOF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeChipBuildReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HJODIAIEPCJ
	{
		get
		{
			return JCCHPCLKLPK;
		}
		set
		{
			JCCHPCLKLPK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string DBCFOPGIJNN => HJODIAIEPCJ;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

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
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (HJODIAIEPCJ.Length != 0)
		{
			num ^= HJODIAIEPCJ.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BAKDEEOMEOF()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (HJODIAIEPCJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HJODIAIEPCJ);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (HJODIAIEPCJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(HJODIAIEPCJ);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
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
			case 26u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				HJODIAIEPCJ = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BAKDEEOMEOF(BAKDEEOMEOF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		JCCHPCLKLPK = FAGMGGJEEDO.JCCHPCLKLPK;
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(BAKDEEOMEOF FAGMGGJEEDO)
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
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (HJODIAIEPCJ != FAGMGGJEEDO.HJODIAIEPCJ)
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BAKDEEOMEOF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BAKDEEOMEOF FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.HJODIAIEPCJ.Length != 0)
		{
			HJODIAIEPCJ = FAGMGGJEEDO.HJODIAIEPCJ;
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
	}

	[DebuggerNonUserCode]
	public BAKDEEOMEOF Clone()
	{
		return new BAKDEEOMEOF(this);
	}
}
