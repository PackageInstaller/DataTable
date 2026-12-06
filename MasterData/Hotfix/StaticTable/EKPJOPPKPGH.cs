using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EKPJOPPKPGH : FNJFJGIKAEC, IMessage<EKPJOPPKPGH>, IMessage, IEquatable<EKPJOPPKPGH>, IDeepCloneable<EKPJOPPKPGH>
{
	private static readonly MessageParser<EKPJOPPKPGH> MMNJJHHIGGP = new MessageParser<EKPJOPPKPGH>(() => new EKPJOPPKPGH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EAOCPIOAAIL = 2;

	private uint BOMOCDMIHJH;

	public const int NOBNAFHDAJJ = 3;

	private uint BFBJFDBPJJO;

	public const int KDNDIOKOEIB = 4;

	private JHCFGJPMEPJ CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public static MessageParser<EKPJOPPKPGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxBossRankRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ECFJNJHLJDG
	{
		get
		{
			return BOMOCDMIHJH;
		}
		set
		{
			BOMOCDMIHJH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OLCCKIFEKOG
	{
		get
		{
			return BFBJFDBPJJO;
		}
		set
		{
			BFBJFDBPJJO = value;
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

	public uint HIDMHKCBMGC => ECFJNJHLJDG;

	public uint AHODKMPDNEP => OLCCKIFEKOG;

	public JHCFGJPMEPJ AGIAEBKPEIM => NLDIEBOKMDP;

	[DebuggerNonUserCode]
	public void MergeFrom(EKPJOPPKPGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.ECFJNJHLJDG != 0)
		{
			ECFJNJHLJDG = FAGMGGJEEDO.ECFJNJHLJDG;
		}
		if (FAGMGGJEEDO.OLCCKIFEKOG != 0)
		{
			OLCCKIFEKOG = FAGMGGJEEDO.OLCCKIFEKOG;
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ECFJNJHLJDG != 0)
		{
			num ^= ECFJNJHLJDG.GetHashCode();
		}
		if (OLCCKIFEKOG != 0)
		{
			num ^= OLCCKIFEKOG.GetHashCode();
		}
		if (CCBJIGCMCBH != null)
		{
			num ^= NLDIEBOKMDP.GetHashCode();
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
			case 16u:
				ECFJNJHLJDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OLCCKIFEKOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EKPJOPPKPGH Clone()
	{
		return new EKPJOPPKPGH(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ECFJNJHLJDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ECFJNJHLJDG);
		}
		if (OLCCKIFEKOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLCCKIFEKOG);
		}
		if (CCBJIGCMCBH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLDIEBOKMDP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(EKPJOPPKPGH FAGMGGJEEDO)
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
		if (ECFJNJHLJDG != FAGMGGJEEDO.ECFJNJHLJDG)
		{
			return false;
		}
		if (OLCCKIFEKOG != FAGMGGJEEDO.OLCCKIFEKOG)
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
	public EKPJOPPKPGH(EKPJOPPKPGH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BOMOCDMIHJH = FAGMGGJEEDO.BOMOCDMIHJH;
		BFBJFDBPJJO = FAGMGGJEEDO.BFBJFDBPJJO;
		NLDIEBOKMDP = ((FAGMGGJEEDO.CCBJIGCMCBH != null) ? FAGMGGJEEDO.NLDIEBOKMDP.Clone() : null);
	}

	[DebuggerNonUserCode]
	public EKPJOPPKPGH()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKPJOPPKPGH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ECFJNJHLJDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ECFJNJHLJDG);
		}
		if (OLCCKIFEKOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OLCCKIFEKOG);
		}
		if (CCBJIGCMCBH != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NLDIEBOKMDP);
		}
	}
}
