using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DDCBKGMAOOF : FNJFJGIKAEC, IMessage<DDCBKGMAOOF>, IMessage, IEquatable<DDCBKGMAOOF>, IDeepCloneable<DDCBKGMAOOF>
{
	private static readonly MessageParser<DDCBKGMAOOF> MMNJJHHIGGP = new MessageParser<DDCBKGMAOOF>(() => new DDCBKGMAOOF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BFJAOHHGAIG = 2;

	private uint GCCFAODKBEC;

	public const int IPJALCGCCNN = 3;

	private uint MGFLFBDHIIC;

	public const int BMNMJGCPLLD = 4;

	private uint JICHCEHPBBN;

	public const int HGDPAEDOMCG = 5;

	private uint NPLJLMHKGDE;

	public const int CFIKHIBCKCI = 6;

	private uint LOJNGGLGEEC;

	public const int KDNDIOKOEIB = 7;

	private JHCFGJPMEPJ CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public static MessageParser<DDCBKGMAOOF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneRewardPoolReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OCHMKGPNKPK
	{
		get
		{
			return GCCFAODKBEC;
		}
		set
		{
			GCCFAODKBEC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OHFFKFNEOPP
	{
		get
		{
			return MGFLFBDHIIC;
		}
		set
		{
			MGFLFBDHIIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BDHJCNLOHKE
	{
		get
		{
			return JICHCEHPBBN;
		}
		set
		{
			JICHCEHPBBN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NAEJIDJEDKH
	{
		get
		{
			return LOJNGGLGEEC;
		}
		set
		{
			LOJNGGLGEEC = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ NLDIEBOKMDP
	{
		get
		{
			return CCBJIGCMCBH;
		}
		set
		{
			CCBJIGCMCBH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KJAMBGNNONE => OCHMKGPNKPK;

	public uint BNILCAFJPPH => OHFFKFNEOPP;

	public uint FLJJLKNIEMC => BDHJCNLOHKE;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public uint DEFOAMHMDLH => NAEJIDJEDKH;

	public JHCFGJPMEPJ AGIAEBKPEIM => NLDIEBOKMDP;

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
		if (OCHMKGPNKPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OCHMKGPNKPK);
		}
		if (OHFFKFNEOPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OHFFKFNEOPP);
		}
		if (BDHJCNLOHKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BDHJCNLOHKE);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (NAEJIDJEDKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NAEJIDJEDKH);
		}
		if (CCBJIGCMCBH != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(NLDIEBOKMDP);
		}
	}

	[DebuggerNonUserCode]
	public DDCBKGMAOOF()
	{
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
		if (OCHMKGPNKPK != 0)
		{
			num ^= OCHMKGPNKPK.GetHashCode();
		}
		if (OHFFKFNEOPP != 0)
		{
			num ^= OHFFKFNEOPP.GetHashCode();
		}
		if (BDHJCNLOHKE != 0)
		{
			num ^= BDHJCNLOHKE.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (NAEJIDJEDKH != 0)
		{
			num ^= NAEJIDJEDKH.GetHashCode();
		}
		if (CCBJIGCMCBH != null)
		{
			num ^= NLDIEBOKMDP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DDCBKGMAOOF(DDCBKGMAOOF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCCFAODKBEC = FAGMGGJEEDO.GCCFAODKBEC;
		MGFLFBDHIIC = FAGMGGJEEDO.MGFLFBDHIIC;
		JICHCEHPBBN = FAGMGGJEEDO.JICHCEHPBBN;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		LOJNGGLGEEC = FAGMGGJEEDO.LOJNGGLGEEC;
		NLDIEBOKMDP = ((FAGMGGJEEDO.CCBJIGCMCBH != null) ? FAGMGGJEEDO.NLDIEBOKMDP.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(DDCBKGMAOOF FAGMGGJEEDO)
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
		if (OCHMKGPNKPK != FAGMGGJEEDO.OCHMKGPNKPK)
		{
			return false;
		}
		if (OHFFKFNEOPP != FAGMGGJEEDO.OHFFKFNEOPP)
		{
			return false;
		}
		if (BDHJCNLOHKE != FAGMGGJEEDO.BDHJCNLOHKE)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
		{
			return false;
		}
		if (!object.Equals(NLDIEBOKMDP, FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OCHMKGPNKPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCHMKGPNKPK);
		}
		if (OHFFKFNEOPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHFFKFNEOPP);
		}
		if (BDHJCNLOHKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDHJCNLOHKE);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (NAEJIDJEDKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NAEJIDJEDKH);
		}
		if (CCBJIGCMCBH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLDIEBOKMDP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DDCBKGMAOOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OCHMKGPNKPK != 0)
		{
			OCHMKGPNKPK = FAGMGGJEEDO.OCHMKGPNKPK;
		}
		if (FAGMGGJEEDO.OHFFKFNEOPP != 0)
		{
			OHFFKFNEOPP = FAGMGGJEEDO.OHFFKFNEOPP;
		}
		if (FAGMGGJEEDO.BDHJCNLOHKE != 0)
		{
			BDHJCNLOHKE = FAGMGGJEEDO.BDHJCNLOHKE;
		}
		if (FAGMGGJEEDO.OIHOGHDOJED != 0)
		{
			OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
		}
		if (FAGMGGJEEDO.NAEJIDJEDKH != 0)
		{
			NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
		}
		if (FAGMGGJEEDO.CCBJIGCMCBH != null)
		{
			if (CCBJIGCMCBH == null)
			{
				CCBJIGCMCBH = new JHCFGJPMEPJ();
			}
			NLDIEBOKMDP.MergeFrom(FAGMGGJEEDO.NLDIEBOKMDP);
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
			case 16u:
				OCHMKGPNKPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OHFFKFNEOPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BDHJCNLOHKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NAEJIDJEDKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (CCBJIGCMCBH == null)
				{
					CCBJIGCMCBH = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(CCBJIGCMCBH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDCBKGMAOOF);
	}

	[DebuggerNonUserCode]
	public DDCBKGMAOOF Clone()
	{
		return new DDCBKGMAOOF(this);
	}
}
