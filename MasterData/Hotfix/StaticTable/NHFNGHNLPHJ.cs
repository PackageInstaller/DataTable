using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NHFNGHNLPHJ : FNJFJGIKAEC, IMessage<NHFNGHNLPHJ>, IMessage, IEquatable<NHFNGHNLPHJ>, IDeepCloneable<NHFNGHNLPHJ>
{
	private static readonly MessageParser<NHFNGHNLPHJ> MMNJJHHIGGP = new MessageParser<NHFNGHNLPHJ>(() => new NHFNGHNLPHJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EOHEDGBLBHD = 2;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int NOBNAFHDAJJ = 3;

	private uint BFBJFDBPJJO;

	public const int EAOCPIOAAIL = 4;

	private uint BOMOCDMIHJH;

	[DebuggerNonUserCode]
	public static MessageParser<NHFNGHNLPHJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSeasonMothlyscoreReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public uint AHODKMPDNEP => OLCCKIFEKOG;

	public uint HIDMHKCBMGC => ECFJNJHLJDG;

	[DebuggerNonUserCode]
	public NHFNGHNLPHJ(NHFNGHNLPHJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		BFBJFDBPJJO = FAGMGGJEEDO.BFBJFDBPJJO;
		BOMOCDMIHJH = FAGMGGJEEDO.BOMOCDMIHJH;
	}

	[DebuggerNonUserCode]
	public bool Equals(NHFNGHNLPHJ FAGMGGJEEDO)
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
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		if (OLCCKIFEKOG != FAGMGGJEEDO.OLCCKIFEKOG)
		{
			return false;
		}
		if (ECFJNJHLJDG != FAGMGGJEEDO.ECFJNJHLJDG)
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
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (OLCCKIFEKOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLCCKIFEKOG);
		}
		if (ECFJNJHLJDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ECFJNJHLJDG);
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
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (OLCCKIFEKOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OLCCKIFEKOG);
		}
		if (ECFJNJHLJDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ECFJNJHLJDG);
		}
	}

	[DebuggerNonUserCode]
	public NHFNGHNLPHJ()
	{
	}

	[DebuggerNonUserCode]
	public NHFNGHNLPHJ Clone()
	{
		return new NHFNGHNLPHJ(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NHFNGHNLPHJ);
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
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (OLCCKIFEKOG != 0)
		{
			num ^= OLCCKIFEKOG.GetHashCode();
		}
		if (ECFJNJHLJDG != 0)
		{
			num ^= ECFJNJHLJDG.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 24u:
				OLCCKIFEKOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ECFJNJHLJDG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NHFNGHNLPHJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
		}
		if (FAGMGGJEEDO.OLCCKIFEKOG != 0)
		{
			OLCCKIFEKOG = FAGMGGJEEDO.OLCCKIFEKOG;
		}
		if (FAGMGGJEEDO.ECFJNJHLJDG != 0)
		{
			ECFJNJHLJDG = FAGMGGJEEDO.ECFJNJHLJDG;
		}
	}
}
