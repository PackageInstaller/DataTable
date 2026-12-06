using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PAANJAKFGPN : FNJFJGIKAEC, IMessage<PAANJAKFGPN>, IMessage, IEquatable<PAANJAKFGPN>, IDeepCloneable<PAANJAKFGPN>
{
	private static readonly MessageParser<PAANJAKFGPN> MMNJJHHIGGP = new MessageParser<PAANJAKFGPN>(() => new PAANJAKFGPN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LKMPNAKCDDJ = 2;

	private uint AGCGBIDMPDI;

	public const int PPEIFAPPEEM = 3;

	private uint PHAAEPMJBEJ;

	public const int HIGBFOKAONK = 4;

	private uint BHFBGIDPECK;

	public const int BBMLAFACMJB = 5;

	private JHCFGJPMEPJ HEDPJNNGNAG;

	[DebuggerNonUserCode]
	public static MessageParser<PAANJAKFGPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MerchantLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IJDPPLOPAIJ
	{
		get
		{
			return AGCGBIDMPDI;
		}
		set
		{
			AGCGBIDMPDI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FLBLMOMFOPP
	{
		get
		{
			return PHAAEPMJBEJ;
		}
		set
		{
			PHAAEPMJBEJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PEJKBCECHLO
	{
		get
		{
			return BHFBGIDPECK;
		}
		set
		{
			BHFBGIDPECK = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ JPDJMIBFIKI
	{
		get
		{
			return HEDPJNNGNAG;
		}
		set
		{
			HEDPJNNGNAG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JDKHJCKFCGL => IJDPPLOPAIJ;

	public uint LGJIOAFMIFH => FLBLMOMFOPP;

	public uint LDKEEPCMIEO => PEJKBCECHLO;

	public JHCFGJPMEPJ KIEOKGHMCDE => JPDJMIBFIKI;

	[DebuggerNonUserCode]
	public void MergeFrom(PAANJAKFGPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IJDPPLOPAIJ != 0)
		{
			IJDPPLOPAIJ = FAGMGGJEEDO.IJDPPLOPAIJ;
		}
		if (FAGMGGJEEDO.FLBLMOMFOPP != 0)
		{
			FLBLMOMFOPP = FAGMGGJEEDO.FLBLMOMFOPP;
		}
		if (FAGMGGJEEDO.PEJKBCECHLO != 0)
		{
			PEJKBCECHLO = FAGMGGJEEDO.PEJKBCECHLO;
		}
		if (FAGMGGJEEDO.HEDPJNNGNAG != null)
		{
			if (HEDPJNNGNAG == null)
			{
				HEDPJNNGNAG = new JHCFGJPMEPJ();
			}
			JPDJMIBFIKI.MergeFrom(FAGMGGJEEDO.JPDJMIBFIKI);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PAANJAKFGPN);
	}

	[DebuggerNonUserCode]
	public bool Equals(PAANJAKFGPN FAGMGGJEEDO)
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
		if (IJDPPLOPAIJ != FAGMGGJEEDO.IJDPPLOPAIJ)
		{
			return false;
		}
		if (FLBLMOMFOPP != FAGMGGJEEDO.FLBLMOMFOPP)
		{
			return false;
		}
		if (PEJKBCECHLO != FAGMGGJEEDO.PEJKBCECHLO)
		{
			return false;
		}
		if (!object.Equals(JPDJMIBFIKI, FAGMGGJEEDO.JPDJMIBFIKI))
		{
			return false;
		}
		return true;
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
				IJDPPLOPAIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FLBLMOMFOPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PEJKBCECHLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (HEDPJNNGNAG == null)
				{
					HEDPJNNGNAG = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(HEDPJNNGNAG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public PAANJAKFGPN Clone()
	{
		return new PAANJAKFGPN(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IJDPPLOPAIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IJDPPLOPAIJ);
		}
		if (FLBLMOMFOPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FLBLMOMFOPP);
		}
		if (PEJKBCECHLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PEJKBCECHLO);
		}
		if (HEDPJNNGNAG != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(JPDJMIBFIKI);
		}
	}

	[DebuggerNonUserCode]
	public PAANJAKFGPN(PAANJAKFGPN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AGCGBIDMPDI = FAGMGGJEEDO.AGCGBIDMPDI;
		PHAAEPMJBEJ = FAGMGGJEEDO.PHAAEPMJBEJ;
		BHFBGIDPECK = FAGMGGJEEDO.BHFBGIDPECK;
		JPDJMIBFIKI = ((FAGMGGJEEDO.HEDPJNNGNAG != null) ? FAGMGGJEEDO.JPDJMIBFIKI.Clone() : null);
	}

	[DebuggerNonUserCode]
	public PAANJAKFGPN()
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
		if (IJDPPLOPAIJ != 0)
		{
			num ^= IJDPPLOPAIJ.GetHashCode();
		}
		if (FLBLMOMFOPP != 0)
		{
			num ^= FLBLMOMFOPP.GetHashCode();
		}
		if (PEJKBCECHLO != 0)
		{
			num ^= PEJKBCECHLO.GetHashCode();
		}
		if (HEDPJNNGNAG != null)
		{
			num ^= JPDJMIBFIKI.GetHashCode();
		}
		return num;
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
		if (IJDPPLOPAIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJDPPLOPAIJ);
		}
		if (FLBLMOMFOPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLBLMOMFOPP);
		}
		if (PEJKBCECHLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEJKBCECHLO);
		}
		if (HEDPJNNGNAG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JPDJMIBFIKI);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
