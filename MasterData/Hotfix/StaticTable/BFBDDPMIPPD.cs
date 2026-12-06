using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BFBDDPMIPPD : FNJFJGIKAEC, IMessage<BFBDDPMIPPD>, IMessage, IEquatable<BFBDDPMIPPD>, IDeepCloneable<BFBDDPMIPPD>
{
	private static readonly MessageParser<BFBDDPMIPPD> MMNJJHHIGGP = new MessageParser<BFBDDPMIPPD>(() => new BFBDDPMIPPD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PIIEBEMDEMH = 2;

	private uint EGPFIMGONIF;

	public const int DAMIIFLNKAH = 3;

	private uint OAKCAMDHIFP;

	public const int BBAJLOLIKEJ = 4;

	private string DNCGMMMAEPI = "";

	public const int JNEBMEPMGJE = 5;

	private string FNIAFHGMPKE = "";

	public const int HFBJEJGIBKD = 6;

	private string LFNCMOIHFMN = "";

	[DebuggerNonUserCode]
	public static MessageParser<BFBDDPMIPPD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovPoiDepotReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PLELINGNBKM
	{
		get
		{
			return EGPFIMGONIF;
		}
		set
		{
			EGPFIMGONIF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BHCAFDBINDE
	{
		get
		{
			return OAKCAMDHIFP;
		}
		set
		{
			OAKCAMDHIFP = value;
		}
	}

	[DebuggerNonUserCode]
	public string CMPBLLLLJFC
	{
		get
		{
			return DNCGMMMAEPI;
		}
		set
		{
			DNCGMMMAEPI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DNNOHGOLPOH
	{
		get
		{
			return FNIAFHGMPKE;
		}
		set
		{
			FNIAFHGMPKE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DHHDCBFEGND
	{
		get
		{
			return LFNCMOIHFMN;
		}
		set
		{
			LFNCMOIHFMN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GLIHMAIJMIF => PLELINGNBKM;

	public uint KIFFGOBMDIN => BHCAFDBINDE;

	public string JFBFPEFLJPM => CMPBLLLLJFC;

	public string PJAELKDPLOM => DNNOHGOLPOH;

	public string BMBDADADLDO => DHHDCBFEGND;

	[DebuggerNonUserCode]
	public void MergeFrom(BFBDDPMIPPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PLELINGNBKM != 0)
			{
				PLELINGNBKM = FAGMGGJEEDO.PLELINGNBKM;
			}
			if (FAGMGGJEEDO.BHCAFDBINDE != 0)
			{
				BHCAFDBINDE = FAGMGGJEEDO.BHCAFDBINDE;
			}
			if (FAGMGGJEEDO.CMPBLLLLJFC.Length != 0)
			{
				CMPBLLLLJFC = FAGMGGJEEDO.CMPBLLLLJFC;
			}
			if (FAGMGGJEEDO.DNNOHGOLPOH.Length != 0)
			{
				DNNOHGOLPOH = FAGMGGJEEDO.DNNOHGOLPOH;
			}
			if (FAGMGGJEEDO.DHHDCBFEGND.Length != 0)
			{
				DHHDCBFEGND = FAGMGGJEEDO.DHHDCBFEGND;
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
		if (PLELINGNBKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLELINGNBKM);
		}
		if (BHCAFDBINDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHCAFDBINDE);
		}
		if (CMPBLLLLJFC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CMPBLLLLJFC);
		}
		if (DNNOHGOLPOH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DNNOHGOLPOH);
		}
		if (DHHDCBFEGND.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DHHDCBFEGND);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFBDDPMIPPD);
	}

	[DebuggerNonUserCode]
	public bool Equals(BFBDDPMIPPD FAGMGGJEEDO)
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
		if (PLELINGNBKM != FAGMGGJEEDO.PLELINGNBKM)
		{
			return false;
		}
		if (BHCAFDBINDE != FAGMGGJEEDO.BHCAFDBINDE)
		{
			return false;
		}
		if (CMPBLLLLJFC != FAGMGGJEEDO.CMPBLLLLJFC)
		{
			return false;
		}
		if (DNNOHGOLPOH != FAGMGGJEEDO.DNNOHGOLPOH)
		{
			return false;
		}
		if (DHHDCBFEGND != FAGMGGJEEDO.DHHDCBFEGND)
		{
			return false;
		}
		return true;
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
		if (PLELINGNBKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PLELINGNBKM);
		}
		if (BHCAFDBINDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BHCAFDBINDE);
		}
		if (CMPBLLLLJFC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(CMPBLLLLJFC);
		}
		if (DNNOHGOLPOH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(DNNOHGOLPOH);
		}
		if (DHHDCBFEGND.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(DHHDCBFEGND);
		}
	}

	[DebuggerNonUserCode]
	public BFBDDPMIPPD Clone()
	{
		return new BFBDDPMIPPD(this);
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
			case 16u:
				PLELINGNBKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BHCAFDBINDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				CMPBLLLLJFC = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				DNNOHGOLPOH = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				DHHDCBFEGND = NJLELAOLJLP.ReadString();
				break;
			}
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
		if (PLELINGNBKM != 0)
		{
			num ^= PLELINGNBKM.GetHashCode();
		}
		if (BHCAFDBINDE != 0)
		{
			num ^= BHCAFDBINDE.GetHashCode();
		}
		if (CMPBLLLLJFC.Length != 0)
		{
			num ^= CMPBLLLLJFC.GetHashCode();
		}
		if (DNNOHGOLPOH.Length != 0)
		{
			num ^= DNNOHGOLPOH.GetHashCode();
		}
		if (DHHDCBFEGND.Length != 0)
		{
			num ^= DHHDCBFEGND.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BFBDDPMIPPD()
	{
	}

	[DebuggerNonUserCode]
	public BFBDDPMIPPD(BFBDDPMIPPD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EGPFIMGONIF = FAGMGGJEEDO.EGPFIMGONIF;
		OAKCAMDHIFP = FAGMGGJEEDO.OAKCAMDHIFP;
		DNCGMMMAEPI = FAGMGGJEEDO.DNCGMMMAEPI;
		FNIAFHGMPKE = FAGMGGJEEDO.FNIAFHGMPKE;
		LFNCMOIHFMN = FAGMGGJEEDO.LFNCMOIHFMN;
	}
}
