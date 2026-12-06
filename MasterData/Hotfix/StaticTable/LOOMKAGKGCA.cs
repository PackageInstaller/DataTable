using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LOOMKAGKGCA : FNJFJGIKAEC, IMessage<LOOMKAGKGCA>, IMessage, IEquatable<LOOMKAGKGCA>, IDeepCloneable<LOOMKAGKGCA>
{
	private static readonly MessageParser<LOOMKAGKGCA> MMNJJHHIGGP = new MessageParser<LOOMKAGKGCA>(() => new LOOMKAGKGCA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CDHAHFHMKMJ = 2;

	private string KAEDFKPDEKH = "";

	public const int BLPCLJOMIFF = 3;

	private string GOANGODKIFA = "";

	public const int JELOKNAMLKP = 4;

	private string JNKPGIMBBOI = "";

	[DebuggerNonUserCode]
	public static MessageParser<LOOMKAGKGCA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BehaviorCallReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OJBADDCFKGM
	{
		get
		{
			return KAEDFKPDEKH;
		}
		set
		{
			KAEDFKPDEKH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JODMODJEBCG
	{
		get
		{
			return GOANGODKIFA;
		}
		set
		{
			GOANGODKIFA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BJPEHPBPKOM
	{
		get
		{
			return JNKPGIMBBOI;
		}
		set
		{
			JNKPGIMBBOI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string OEHBJHOIKDN => OJBADDCFKGM;

	public string EJEAFLAIJLG => JODMODJEBCG;

	public string JCEIECIHNLE => BJPEHPBPKOM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJBADDCFKGM);
		}
		if (JODMODJEBCG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JODMODJEBCG);
		}
		if (BJPEHPBPKOM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJPEHPBPKOM);
		}
		return num;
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
				OJBADDCFKGM = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				JODMODJEBCG = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				BJPEHPBPKOM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LOOMKAGKGCA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LOOMKAGKGCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OJBADDCFKGM.Length != 0)
			{
				OJBADDCFKGM = FAGMGGJEEDO.OJBADDCFKGM;
			}
			if (FAGMGGJEEDO.JODMODJEBCG.Length != 0)
			{
				JODMODJEBCG = FAGMGGJEEDO.JODMODJEBCG;
			}
			if (FAGMGGJEEDO.BJPEHPBPKOM.Length != 0)
			{
				BJPEHPBPKOM = FAGMGGJEEDO.BJPEHPBPKOM;
			}
		}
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
		if (OJBADDCFKGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OJBADDCFKGM);
		}
		if (JODMODJEBCG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(JODMODJEBCG);
		}
		if (BJPEHPBPKOM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BJPEHPBPKOM);
		}
	}

	[DebuggerNonUserCode]
	public LOOMKAGKGCA(LOOMKAGKGCA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KAEDFKPDEKH = FAGMGGJEEDO.KAEDFKPDEKH;
		GOANGODKIFA = FAGMGGJEEDO.GOANGODKIFA;
		JNKPGIMBBOI = FAGMGGJEEDO.JNKPGIMBBOI;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num ^= OJBADDCFKGM.GetHashCode();
		}
		if (JODMODJEBCG.Length != 0)
		{
			num ^= JODMODJEBCG.GetHashCode();
		}
		if (BJPEHPBPKOM.Length != 0)
		{
			num ^= BJPEHPBPKOM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LOOMKAGKGCA()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(LOOMKAGKGCA FAGMGGJEEDO)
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
		if (OJBADDCFKGM != FAGMGGJEEDO.OJBADDCFKGM)
		{
			return false;
		}
		if (JODMODJEBCG != FAGMGGJEEDO.JODMODJEBCG)
		{
			return false;
		}
		if (BJPEHPBPKOM != FAGMGGJEEDO.BJPEHPBPKOM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LOOMKAGKGCA Clone()
	{
		return new LOOMKAGKGCA(this);
	}
}
