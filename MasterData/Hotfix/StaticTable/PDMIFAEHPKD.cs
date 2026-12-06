using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PDMIFAEHPKD : FNJFJGIKAEC, IMessage<PDMIFAEHPKD>, IMessage, IEquatable<PDMIFAEHPKD>, IDeepCloneable<PDMIFAEHPKD>
{
	private static readonly MessageParser<PDMIFAEHPKD> MMNJJHHIGGP = new MessageParser<PDMIFAEHPKD>(() => new PDMIFAEHPKD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KNPGACBOEAD = 2;

	private uint PPPMIHDINGK;

	public const int BIAPNPODBNG = 3;

	private uint PMPEEOFMHOI;

	public const int BMDOOPKDAFN = 4;

	private uint ICBCMBHKONA;

	public const int MFKHNIDDHAO = 5;

	private uint EGDFNIGBJFH;

	public const int MPLMOJAPAPO = 6;

	private string EPCAMGGMEBH = "";

	public const int LENCAJJJHFM = 7;

	private string NKHPKEEPKEE = "";

	public const int FKLJOAFBEBI = 8;

	private string IAFOIHFLNCJ = "";

	public const int ECAMFPIEKLH = 9;

	private uint OHAMBHDECEH;

	[DebuggerNonUserCode]
	public static MessageParser<PDMIFAEHPKD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleTrapReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NMPPIHMHCHF
	{
		get
		{
			return PPPMIHDINGK;
		}
		set
		{
			PPPMIHDINGK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EEOOMPJLFLN
	{
		get
		{
			return PMPEEOFMHOI;
		}
		set
		{
			PMPEEOFMHOI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AJAHIMOEONH
	{
		get
		{
			return ICBCMBHKONA;
		}
		set
		{
			ICBCMBHKONA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OPLGEDKHLAJ
	{
		get
		{
			return EGDFNIGBJFH;
		}
		set
		{
			EGDFNIGBJFH = value;
		}
	}

	[DebuggerNonUserCode]
	public string GEBOKPBHPEG
	{
		get
		{
			return EPCAMGGMEBH;
		}
		set
		{
			EPCAMGGMEBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CEHODLMADNB
	{
		get
		{
			return NKHPKEEPKEE;
		}
		set
		{
			NKHPKEEPKEE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IEJOCHOKBLD
	{
		get
		{
			return IAFOIHFLNCJ;
		}
		set
		{
			IAFOIHFLNCJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint HAAIPHNEGLK
	{
		get
		{
			return OHAMBHDECEH;
		}
		set
		{
			OHAMBHDECEH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EDPBBNNPHKP => NMPPIHMHCHF;

	public uint HKJOAMPINFL => EEOOMPJLFLN;

	public uint CJFCGMINAJH => AJAHIMOEONH;

	public uint AECEECKHPLE => OPLGEDKHLAJ;

	public string PNCEEJFJPPN => GEBOKPBHPEG;

	public string CPGADMGNLJK => CEHODLMADNB;

	public string FGHCJECFDIB => IEJOCHOKBLD;

	public uint KAMKEEKOFNL => HAAIPHNEGLK;

	[DebuggerNonUserCode]
	public PDMIFAEHPKD(PDMIFAEHPKD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPPMIHDINGK = FAGMGGJEEDO.PPPMIHDINGK;
		PMPEEOFMHOI = FAGMGGJEEDO.PMPEEOFMHOI;
		ICBCMBHKONA = FAGMGGJEEDO.ICBCMBHKONA;
		EGDFNIGBJFH = FAGMGGJEEDO.EGDFNIGBJFH;
		EPCAMGGMEBH = FAGMGGJEEDO.EPCAMGGMEBH;
		NKHPKEEPKEE = FAGMGGJEEDO.NKHPKEEPKEE;
		IAFOIHFLNCJ = FAGMGGJEEDO.IAFOIHFLNCJ;
		OHAMBHDECEH = FAGMGGJEEDO.OHAMBHDECEH;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NMPPIHMHCHF != 0)
		{
			num ^= NMPPIHMHCHF.GetHashCode();
		}
		if (EEOOMPJLFLN != 0)
		{
			num ^= EEOOMPJLFLN.GetHashCode();
		}
		if (AJAHIMOEONH != 0)
		{
			num ^= AJAHIMOEONH.GetHashCode();
		}
		if (OPLGEDKHLAJ != 0)
		{
			num ^= OPLGEDKHLAJ.GetHashCode();
		}
		if (GEBOKPBHPEG.Length != 0)
		{
			num ^= GEBOKPBHPEG.GetHashCode();
		}
		if (CEHODLMADNB.Length != 0)
		{
			num ^= CEHODLMADNB.GetHashCode();
		}
		if (IEJOCHOKBLD.Length != 0)
		{
			num ^= IEJOCHOKBLD.GetHashCode();
		}
		if (HAAIPHNEGLK != 0)
		{
			num ^= HAAIPHNEGLK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NMPPIHMHCHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NMPPIHMHCHF);
		}
		if (EEOOMPJLFLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EEOOMPJLFLN);
		}
		if (AJAHIMOEONH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AJAHIMOEONH);
		}
		if (OPLGEDKHLAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OPLGEDKHLAJ);
		}
		if (GEBOKPBHPEG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GEBOKPBHPEG);
		}
		if (CEHODLMADNB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(CEHODLMADNB);
		}
		if (IEJOCHOKBLD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(IEJOCHOKBLD);
		}
		if (HAAIPHNEGLK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HAAIPHNEGLK);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PDMIFAEHPKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NMPPIHMHCHF != 0)
			{
				NMPPIHMHCHF = FAGMGGJEEDO.NMPPIHMHCHF;
			}
			if (FAGMGGJEEDO.EEOOMPJLFLN != 0)
			{
				EEOOMPJLFLN = FAGMGGJEEDO.EEOOMPJLFLN;
			}
			if (FAGMGGJEEDO.AJAHIMOEONH != 0)
			{
				AJAHIMOEONH = FAGMGGJEEDO.AJAHIMOEONH;
			}
			if (FAGMGGJEEDO.OPLGEDKHLAJ != 0)
			{
				OPLGEDKHLAJ = FAGMGGJEEDO.OPLGEDKHLAJ;
			}
			if (FAGMGGJEEDO.GEBOKPBHPEG.Length != 0)
			{
				GEBOKPBHPEG = FAGMGGJEEDO.GEBOKPBHPEG;
			}
			if (FAGMGGJEEDO.CEHODLMADNB.Length != 0)
			{
				CEHODLMADNB = FAGMGGJEEDO.CEHODLMADNB;
			}
			if (FAGMGGJEEDO.IEJOCHOKBLD.Length != 0)
			{
				IEJOCHOKBLD = FAGMGGJEEDO.IEJOCHOKBLD;
			}
			if (FAGMGGJEEDO.HAAIPHNEGLK != 0)
			{
				HAAIPHNEGLK = FAGMGGJEEDO.HAAIPHNEGLK;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PDMIFAEHPKD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NMPPIHMHCHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMPPIHMHCHF);
		}
		if (EEOOMPJLFLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEOOMPJLFLN);
		}
		if (AJAHIMOEONH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJAHIMOEONH);
		}
		if (OPLGEDKHLAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPLGEDKHLAJ);
		}
		if (GEBOKPBHPEG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GEBOKPBHPEG);
		}
		if (CEHODLMADNB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CEHODLMADNB);
		}
		if (IEJOCHOKBLD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IEJOCHOKBLD);
		}
		if (HAAIPHNEGLK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAAIPHNEGLK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				NMPPIHMHCHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EEOOMPJLFLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AJAHIMOEONH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OPLGEDKHLAJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				GEBOKPBHPEG = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				CEHODLMADNB = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				IEJOCHOKBLD = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				HAAIPHNEGLK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PDMIFAEHPKD FAGMGGJEEDO)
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
		if (NMPPIHMHCHF != FAGMGGJEEDO.NMPPIHMHCHF)
		{
			return false;
		}
		if (EEOOMPJLFLN != FAGMGGJEEDO.EEOOMPJLFLN)
		{
			return false;
		}
		if (AJAHIMOEONH != FAGMGGJEEDO.AJAHIMOEONH)
		{
			return false;
		}
		if (OPLGEDKHLAJ != FAGMGGJEEDO.OPLGEDKHLAJ)
		{
			return false;
		}
		if (GEBOKPBHPEG != FAGMGGJEEDO.GEBOKPBHPEG)
		{
			return false;
		}
		if (CEHODLMADNB != FAGMGGJEEDO.CEHODLMADNB)
		{
			return false;
		}
		if (IEJOCHOKBLD != FAGMGGJEEDO.IEJOCHOKBLD)
		{
			return false;
		}
		if (HAAIPHNEGLK != FAGMGGJEEDO.HAAIPHNEGLK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PDMIFAEHPKD Clone()
	{
		return new PDMIFAEHPKD(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PDMIFAEHPKD()
	{
	}
}
