using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IGNLPDCKGJD : FNJFJGIKAEC, IMessage<IGNLPDCKGJD>, IMessage, IEquatable<IGNLPDCKGJD>, IDeepCloneable<IGNLPDCKGJD>
{
	private static readonly MessageParser<IGNLPDCKGJD> MMNJJHHIGGP = new MessageParser<IGNLPDCKGJD>(() => new IGNLPDCKGJD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EOHEDGBLBHD = 2;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int FOCNICEBONG = 3;

	private JPKBLHJDOAI FMKEBNGNMAD;

	[DebuggerNonUserCode]
	public static MessageParser<IGNLPDCKGJD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsGalleryWeaponReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI LMNOFIGBDMB
	{
		get
		{
			return FMKEBNGNMAD;
		}
		set
		{
			FMKEBNGNMAD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public JPKBLHJDOAI IBMCDMHDJNO => LMNOFIGBDMB;

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (FMKEBNGNMAD != null)
		{
			num ^= LMNOFIGBDMB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IGNLPDCKGJD Clone()
	{
		return new IGNLPDCKGJD(this);
	}

	[DebuggerNonUserCode]
	public IGNLPDCKGJD()
	{
	}

	[DebuggerNonUserCode]
	public IGNLPDCKGJD(IGNLPDCKGJD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		LMNOFIGBDMB = ((FAGMGGJEEDO.FMKEBNGNMAD != null) ? FAGMGGJEEDO.LMNOFIGBDMB.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IGNLPDCKGJD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IGNLPDCKGJD FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.FMKEBNGNMAD != null)
		{
			if (FMKEBNGNMAD == null)
			{
				FMKEBNGNMAD = new JPKBLHJDOAI();
			}
			LMNOFIGBDMB.MergeFrom(FAGMGGJEEDO.LMNOFIGBDMB);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IGNLPDCKGJD FAGMGGJEEDO)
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
		if (!object.Equals(LMNOFIGBDMB, FAGMGGJEEDO.LMNOFIGBDMB))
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
			case 18u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 26u:
				if (FMKEBNGNMAD == null)
				{
					FMKEBNGNMAD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FMKEBNGNMAD);
				break;
			}
		}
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
		if (FMKEBNGNMAD != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LMNOFIGBDMB);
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
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (FMKEBNGNMAD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LMNOFIGBDMB);
		}
		return num;
	}
}
