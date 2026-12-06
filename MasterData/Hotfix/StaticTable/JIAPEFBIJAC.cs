using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JIAPEFBIJAC : FNJFJGIKAEC, IMessage<JIAPEFBIJAC>, IMessage, IEquatable<JIAPEFBIJAC>, IDeepCloneable<JIAPEFBIJAC>
{
	private static readonly MessageParser<JIAPEFBIJAC> MMNJJHHIGGP = new MessageParser<JIAPEFBIJAC>(() => new JIAPEFBIJAC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CGNNEPFCHOO = 2;

	private int KCLFNBNBGPJ;

	public const int EHJLGLJHIFM = 3;

	private JPKBLHJDOAI ENCHIEIIEPG;

	public const int IMFGCKJMDNH = 4;

	private JPKBLHJDOAI GKCBDHHBHBG;

	public const int EHOCPPFDKOG = 5;

	private JPKBLHJDOAI EMMPNKLLHMN;

	[DebuggerNonUserCode]
	public static MessageParser<JIAPEFBIJAC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NKFCJKEFDIC
	{
		get
		{
			return KCLFNBNBGPJ;
		}
		set
		{
			KCLFNBNBGPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CJHHMFPOHGD
	{
		get
		{
			return ENCHIEIIEPG;
		}
		set
		{
			ENCHIEIIEPG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI EFMHCFOKCIL
	{
		get
		{
			return GKCBDHHBHBG;
		}
		set
		{
			GKCBDHHBHBG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLFJGOOBHC
	{
		get
		{
			return EMMPNKLLHMN;
		}
		set
		{
			EMMPNKLLHMN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int EMLDFNOFMEA => NKFCJKEFDIC;

	public JPKBLHJDOAI EAJAOJPAMGL => CJHHMFPOHGD;

	public JPKBLHJDOAI AKJNIFOJDAB => EFMHCFOKCIL;

	public JPKBLHJDOAI PLEPNHLPONK => GOLFJGOOBHC;

	[DebuggerNonUserCode]
	public JIAPEFBIJAC(JIAPEFBIJAC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KCLFNBNBGPJ = FAGMGGJEEDO.KCLFNBNBGPJ;
		CJHHMFPOHGD = ((FAGMGGJEEDO.ENCHIEIIEPG != null) ? FAGMGGJEEDO.CJHHMFPOHGD.Clone() : null);
		EFMHCFOKCIL = ((FAGMGGJEEDO.GKCBDHHBHBG != null) ? FAGMGGJEEDO.EFMHCFOKCIL.Clone() : null);
		GOLFJGOOBHC = ((FAGMGGJEEDO.EMMPNKLLHMN != null) ? FAGMGGJEEDO.GOLFJGOOBHC.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JIAPEFBIJAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NKFCJKEFDIC != 0)
		{
			NKFCJKEFDIC = FAGMGGJEEDO.NKFCJKEFDIC;
		}
		if (FAGMGGJEEDO.ENCHIEIIEPG != null)
		{
			if (ENCHIEIIEPG == null)
			{
				ENCHIEIIEPG = new JPKBLHJDOAI();
			}
			CJHHMFPOHGD.MergeFrom(FAGMGGJEEDO.CJHHMFPOHGD);
		}
		if (FAGMGGJEEDO.GKCBDHHBHBG != null)
		{
			if (GKCBDHHBHBG == null)
			{
				GKCBDHHBHBG = new JPKBLHJDOAI();
			}
			EFMHCFOKCIL.MergeFrom(FAGMGGJEEDO.EFMHCFOKCIL);
		}
		if (FAGMGGJEEDO.EMMPNKLLHMN != null)
		{
			if (EMMPNKLLHMN == null)
			{
				EMMPNKLLHMN = new JPKBLHJDOAI();
			}
			GOLFJGOOBHC.MergeFrom(FAGMGGJEEDO.GOLFJGOOBHC);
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
				NKFCJKEFDIC = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				if (ENCHIEIIEPG == null)
				{
					ENCHIEIIEPG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ENCHIEIIEPG);
				break;
			case 34u:
				if (GKCBDHHBHBG == null)
				{
					GKCBDHHBHBG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GKCBDHHBHBG);
				break;
			case 42u:
				if (EMMPNKLLHMN == null)
				{
					EMMPNKLLHMN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EMMPNKLLHMN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIAPEFBIJAC);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JIAPEFBIJAC()
	{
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
		if (NKFCJKEFDIC != 0)
		{
			num ^= NKFCJKEFDIC.GetHashCode();
		}
		if (ENCHIEIIEPG != null)
		{
			num ^= CJHHMFPOHGD.GetHashCode();
		}
		if (GKCBDHHBHBG != null)
		{
			num ^= EFMHCFOKCIL.GetHashCode();
		}
		if (EMMPNKLLHMN != null)
		{
			num ^= GOLFJGOOBHC.GetHashCode();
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
		if (NKFCJKEFDIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(NKFCJKEFDIC);
		}
		if (ENCHIEIIEPG != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CJHHMFPOHGD);
		}
		if (GKCBDHHBHBG != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(EFMHCFOKCIL);
		}
		if (EMMPNKLLHMN != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(GOLFJGOOBHC);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JIAPEFBIJAC FAGMGGJEEDO)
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
		if (NKFCJKEFDIC != FAGMGGJEEDO.NKFCJKEFDIC)
		{
			return false;
		}
		if (!object.Equals(CJHHMFPOHGD, FAGMGGJEEDO.CJHHMFPOHGD))
		{
			return false;
		}
		if (!object.Equals(EFMHCFOKCIL, FAGMGGJEEDO.EFMHCFOKCIL))
		{
			return false;
		}
		if (!object.Equals(GOLFJGOOBHC, FAGMGGJEEDO.GOLFJGOOBHC))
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
		if (NKFCJKEFDIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NKFCJKEFDIC);
		}
		if (ENCHIEIIEPG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CJHHMFPOHGD);
		}
		if (GKCBDHHBHBG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EFMHCFOKCIL);
		}
		if (EMMPNKLLHMN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLFJGOOBHC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JIAPEFBIJAC Clone()
	{
		return new JIAPEFBIJAC(this);
	}
}
