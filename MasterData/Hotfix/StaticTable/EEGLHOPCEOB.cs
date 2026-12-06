using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EEGLHOPCEOB : FNJFJGIKAEC, IMessage<EEGLHOPCEOB>, IMessage, IEquatable<EEGLHOPCEOB>, IDeepCloneable<EEGLHOPCEOB>
{
	private static readonly MessageParser<EEGLHOPCEOB> MMNJJHHIGGP = new MessageParser<EEGLHOPCEOB>(() => new EEGLHOPCEOB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BBNDEJANCFO = 2;

	private uint HDDKFCLKJNM;

	public const int LKMFBFFEDAK = 3;

	private uint JIBLHLBHOCC;

	public const int ILHNPOAEELI = 4;

	private JPKBLHJDOAI ONJLKMEMFEH;

	public const int CJMKILNKCHD = 5;

	private int OMCFOBMHAGM;

	public const int BFMIPOMKCLA = 6;

	private uint IHFMBNPIHDE;

	[DebuggerNonUserCode]
	public static MessageParser<EEGLHOPCEOB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageStepReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IHBGFLCFFBE
	{
		get
		{
			return HDDKFCLKJNM;
		}
		set
		{
			HDDKFCLKJNM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JHLFNEELAMH
	{
		get
		{
			return ONJLKMEMFEH;
		}
		set
		{
			ONJLKMEMFEH = value;
		}
	}

	[DebuggerNonUserCode]
	public int CDLHBMGEKAD
	{
		get
		{
			return OMCFOBMHAGM;
		}
		set
		{
			OMCFOBMHAGM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AICJDAFFBNB
	{
		get
		{
			return IHFMBNPIHDE;
		}
		set
		{
			IHFMBNPIHDE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LEDPGDLPMLE => IHBGFLCFFBE;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public JPKBLHJDOAI MKLKCIJMODH => JHLFNEELAMH;

	public int BIDPNOPFPGL => CDLHBMGEKAD;

	public uint MMFBODLGBOG => AICJDAFFBNB;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IHBGFLCFFBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IHBGFLCFFBE);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (ONJLKMEMFEH != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(JHLFNEELAMH);
		}
		if (CDLHBMGEKAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(CDLHBMGEKAD);
		}
		if (AICJDAFFBNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AICJDAFFBNB);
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
				IHBGFLCFFBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (ONJLKMEMFEH == null)
				{
					ONJLKMEMFEH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ONJLKMEMFEH);
				break;
			case 40u:
				CDLHBMGEKAD = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				AICJDAFFBNB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
		if (IHBGFLCFFBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHBGFLCFFBE);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (ONJLKMEMFEH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JHLFNEELAMH);
		}
		if (CDLHBMGEKAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CDLHBMGEKAD);
		}
		if (AICJDAFFBNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AICJDAFFBNB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EEGLHOPCEOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IHBGFLCFFBE != 0)
		{
			IHBGFLCFFBE = FAGMGGJEEDO.IHBGFLCFFBE;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.ONJLKMEMFEH != null)
		{
			if (ONJLKMEMFEH == null)
			{
				ONJLKMEMFEH = new JPKBLHJDOAI();
			}
			JHLFNEELAMH.MergeFrom(FAGMGGJEEDO.JHLFNEELAMH);
		}
		if (FAGMGGJEEDO.CDLHBMGEKAD != 0)
		{
			CDLHBMGEKAD = FAGMGGJEEDO.CDLHBMGEKAD;
		}
		if (FAGMGGJEEDO.AICJDAFFBNB != 0)
		{
			AICJDAFFBNB = FAGMGGJEEDO.AICJDAFFBNB;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EEGLHOPCEOB Clone()
	{
		return new EEGLHOPCEOB(this);
	}

	[DebuggerNonUserCode]
	public EEGLHOPCEOB()
	{
	}

	[DebuggerNonUserCode]
	public EEGLHOPCEOB(EEGLHOPCEOB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HDDKFCLKJNM = FAGMGGJEEDO.HDDKFCLKJNM;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		JHLFNEELAMH = ((FAGMGGJEEDO.ONJLKMEMFEH != null) ? FAGMGGJEEDO.JHLFNEELAMH.Clone() : null);
		OMCFOBMHAGM = FAGMGGJEEDO.OMCFOBMHAGM;
		IHFMBNPIHDE = FAGMGGJEEDO.IHFMBNPIHDE;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EEGLHOPCEOB);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IHBGFLCFFBE != 0)
		{
			num ^= IHBGFLCFFBE.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (ONJLKMEMFEH != null)
		{
			num ^= JHLFNEELAMH.GetHashCode();
		}
		if (CDLHBMGEKAD != 0)
		{
			num ^= CDLHBMGEKAD.GetHashCode();
		}
		if (AICJDAFFBNB != 0)
		{
			num ^= AICJDAFFBNB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(EEGLHOPCEOB FAGMGGJEEDO)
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
		if (IHBGFLCFFBE != FAGMGGJEEDO.IHBGFLCFFBE)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!object.Equals(JHLFNEELAMH, FAGMGGJEEDO.JHLFNEELAMH))
		{
			return false;
		}
		if (CDLHBMGEKAD != FAGMGGJEEDO.CDLHBMGEKAD)
		{
			return false;
		}
		if (AICJDAFFBNB != FAGMGGJEEDO.AICJDAFFBNB)
		{
			return false;
		}
		return true;
	}
}
