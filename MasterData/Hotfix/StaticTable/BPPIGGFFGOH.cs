using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BPPIGGFFGOH : FNJFJGIKAEC, IMessage<BPPIGGFFGOH>, IMessage, IEquatable<BPPIGGFFGOH>, IDeepCloneable<BPPIGGFFGOH>
{
	private static readonly MessageParser<BPPIGGFFGOH> MMNJJHHIGGP = new MessageParser<BPPIGGFFGOH>(() => new BPPIGGFFGOH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CCBNAFCODNB = 2;

	private uint EAGHOAJIIFB;

	public const int IKMAALEJAJO = 3;

	private uint FHNHHMKHFDL;

	public const int NFOEPJJFJCH = 4;

	private JPKBLHJDOAI FHGFEBPCHNJ;

	public const int LHJHACECOLI = 5;

	private JPKBLHJDOAI LHHAJFIJJEM;

	public const int HEJDNPFJAJD = 6;

	private JHCFGJPMEPJ OMGJGEFHFGD;

	public const int KLMBHFGGBGL = 7;

	private uint ILMJGEDPJPN;

	[DebuggerNonUserCode]
	public static MessageParser<BPPIGGFFGOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonTaskReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NCJEBBJBGDG
	{
		get
		{
			return FHNHHMKHFDL;
		}
		set
		{
			FHNHHMKHFDL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JFOIFGNFLPH
	{
		get
		{
			return FHGFEBPCHNJ;
		}
		set
		{
			FHGFEBPCHNJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MCBCOCPFDOG
	{
		get
		{
			return LHHAJFIJJEM;
		}
		set
		{
			LHHAJFIJJEM = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ BAAFFGEDLBK
	{
		get
		{
			return OMGJGEFHFGD;
		}
		set
		{
			OMGJGEFHFGD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JANBCAGKDBA
	{
		get
		{
			return ILMJGEDPJPN;
		}
		set
		{
			ILMJGEDPJPN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public uint BGDKPFLMGCN => NCJEBBJBGDG;

	public JPKBLHJDOAI FHJMHENOOOG => JFOIFGNFLPH;

	public JPKBLHJDOAI PNPJOMIPCBD => MCBCOCPFDOG;

	public JHCFGJPMEPJ EMPMEEGDDMO => BAAFFGEDLBK;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		if (NCJEBBJBGDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCJEBBJBGDG);
		}
		if (FHGFEBPCHNJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JFOIFGNFLPH);
		}
		if (LHHAJFIJJEM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCBCOCPFDOG);
		}
		if (OMGJGEFHFGD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BAAFFGEDLBK);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BPPIGGFFGOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
		}
		if (FAGMGGJEEDO.NCJEBBJBGDG != 0)
		{
			NCJEBBJBGDG = FAGMGGJEEDO.NCJEBBJBGDG;
		}
		if (FAGMGGJEEDO.FHGFEBPCHNJ != null)
		{
			if (FHGFEBPCHNJ == null)
			{
				FHGFEBPCHNJ = new JPKBLHJDOAI();
			}
			JFOIFGNFLPH.MergeFrom(FAGMGGJEEDO.JFOIFGNFLPH);
		}
		if (FAGMGGJEEDO.LHHAJFIJJEM != null)
		{
			if (LHHAJFIJJEM == null)
			{
				LHHAJFIJJEM = new JPKBLHJDOAI();
			}
			MCBCOCPFDOG.MergeFrom(FAGMGGJEEDO.MCBCOCPFDOG);
		}
		if (FAGMGGJEEDO.OMGJGEFHFGD != null)
		{
			if (OMGJGEFHFGD == null)
			{
				OMGJGEFHFGD = new JHCFGJPMEPJ();
			}
			BAAFFGEDLBK.MergeFrom(FAGMGGJEEDO.BAAFFGEDLBK);
		}
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BPPIGGFFGOH FAGMGGJEEDO)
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
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (NCJEBBJBGDG != FAGMGGJEEDO.NCJEBBJBGDG)
		{
			return false;
		}
		if (!object.Equals(JFOIFGNFLPH, FAGMGGJEEDO.JFOIFGNFLPH))
		{
			return false;
		}
		if (!object.Equals(MCBCOCPFDOG, FAGMGGJEEDO.MCBCOCPFDOG))
		{
			return false;
		}
		if (!object.Equals(BAAFFGEDLBK, FAGMGGJEEDO.BAAFFGEDLBK))
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BPPIGGFFGOH Clone()
	{
		return new BPPIGGFFGOH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		if (NCJEBBJBGDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NCJEBBJBGDG);
		}
		if (FHGFEBPCHNJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(JFOIFGNFLPH);
		}
		if (LHHAJFIJJEM != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MCBCOCPFDOG);
		}
		if (OMGJGEFHFGD != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(BAAFFGEDLBK);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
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
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		if (NCJEBBJBGDG != 0)
		{
			num ^= NCJEBBJBGDG.GetHashCode();
		}
		if (FHGFEBPCHNJ != null)
		{
			num ^= JFOIFGNFLPH.GetHashCode();
		}
		if (LHHAJFIJJEM != null)
		{
			num ^= MCBCOCPFDOG.GetHashCode();
		}
		if (OMGJGEFHFGD != null)
		{
			num ^= BAAFFGEDLBK.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BPPIGGFFGOH()
	{
	}

	[DebuggerNonUserCode]
	public BPPIGGFFGOH(BPPIGGFFGOH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL;
		JFOIFGNFLPH = ((FAGMGGJEEDO.FHGFEBPCHNJ != null) ? FAGMGGJEEDO.JFOIFGNFLPH.Clone() : null);
		MCBCOCPFDOG = ((FAGMGGJEEDO.LHHAJFIJJEM != null) ? FAGMGGJEEDO.MCBCOCPFDOG.Clone() : null);
		BAAFFGEDLBK = ((FAGMGGJEEDO.OMGJGEFHFGD != null) ? FAGMGGJEEDO.BAAFFGEDLBK.Clone() : null);
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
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
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NCJEBBJBGDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (FHGFEBPCHNJ == null)
				{
					FHGFEBPCHNJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FHGFEBPCHNJ);
				break;
			case 42u:
				if (LHHAJFIJJEM == null)
				{
					LHHAJFIJJEM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LHHAJFIJJEM);
				break;
			case 50u:
				if (OMGJGEFHFGD == null)
				{
					OMGJGEFHFGD = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(OMGJGEFHFGD);
				break;
			case 56u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPPIGGFFGOH);
	}
}
