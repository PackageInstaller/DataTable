using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JPAAKEKGGFK : FNJFJGIKAEC, IMessage<JPAAKEKGGFK>, IMessage, IEquatable<JPAAKEKGGFK>, IDeepCloneable<JPAAKEKGGFK>
{
	private static readonly MessageParser<JPAAKEKGGFK> MMNJJHHIGGP = new MessageParser<JPAAKEKGGFK>(() => new JPAAKEKGGFK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OINIJKCCAOC = 2;

	private string HGGBCBMHKGE = "";

	public const int BBLFMMOJFGB = 3;

	private JPKBLHJDOAI DKLIGADJMCL;

	[DebuggerNonUserCode]
	public static MessageParser<JPAAKEKGGFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PublicAnimationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BHHGAOODPKH
	{
		get
		{
			return HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NMBKOAHJKPN
	{
		get
		{
			return DKLIGADJMCL;
		}
		set
		{
			DKLIGADJMCL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string EKKHGACDHMG => BHHGAOODPKH;

	public JPKBLHJDOAI CMEGDKFJNDL => NMBKOAHJKPN;

	[DebuggerNonUserCode]
	public JPAAKEKGGFK Clone()
	{
		return new JPAAKEKGGFK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JPAAKEKGGFK FAGMGGJEEDO)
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
		if (BHHGAOODPKH != FAGMGGJEEDO.BHHGAOODPKH)
		{
			return false;
		}
		if (!object.Equals(NMBKOAHJKPN, FAGMGGJEEDO.NMBKOAHJKPN))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JPAAKEKGGFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BHHGAOODPKH.Length != 0)
		{
			BHHGAOODPKH = FAGMGGJEEDO.BHHGAOODPKH;
		}
		if (FAGMGGJEEDO.DKLIGADJMCL != null)
		{
			if (DKLIGADJMCL == null)
			{
				DKLIGADJMCL = new JPKBLHJDOAI();
			}
			NMBKOAHJKPN.MergeFrom(FAGMGGJEEDO.NMBKOAHJKPN);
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
		if (BHHGAOODPKH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BHHGAOODPKH);
		}
		if (DKLIGADJMCL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NMBKOAHJKPN);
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
				BHHGAOODPKH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (DKLIGADJMCL == null)
				{
					DKLIGADJMCL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DKLIGADJMCL);
				break;
			}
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
		if (BHHGAOODPKH.Length != 0)
		{
			num ^= BHHGAOODPKH.GetHashCode();
		}
		if (DKLIGADJMCL != null)
		{
			num ^= NMBKOAHJKPN.GetHashCode();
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
		if (BHHGAOODPKH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BHHGAOODPKH);
		}
		if (DKLIGADJMCL != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(NMBKOAHJKPN);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPAAKEKGGFK);
	}

	[DebuggerNonUserCode]
	public JPAAKEKGGFK()
	{
	}

	[DebuggerNonUserCode]
	public JPAAKEKGGFK(JPAAKEKGGFK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HGGBCBMHKGE = FAGMGGJEEDO.HGGBCBMHKGE;
		NMBKOAHJKPN = ((FAGMGGJEEDO.DKLIGADJMCL != null) ? FAGMGGJEEDO.NMBKOAHJKPN.Clone() : null);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
