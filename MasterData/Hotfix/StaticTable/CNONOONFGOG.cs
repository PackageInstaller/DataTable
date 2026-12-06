using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CNONOONFGOG : FNJFJGIKAEC, IMessage<CNONOONFGOG>, IMessage, IEquatable<CNONOONFGOG>, IDeepCloneable<CNONOONFGOG>
{
	private static readonly MessageParser<CNONOONFGOG> MMNJJHHIGGP = new MessageParser<CNONOONFGOG>(() => new CNONOONFGOG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private JPKBLHJDOAI GCMIOPOCHGH;

	public const int LDEFFPKEJPF = 3;

	private JPKBLHJDOAI HHHDJJEHJAA;

	public const int JNLMBFCNNLI = 4;

	private uint IEJINBIPDOP;

	public const int COFKAKMLFGO = 5;

	private uint PBJMDGGFMAC;

	[DebuggerNonUserCode]
	public static MessageParser<CNONOONFGOG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneDutyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PNFAMLODCCC
	{
		get
		{
			return HHHDJJEHJAA;
		}
		set
		{
			HHHDJJEHJAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FLPJGEBEKOJ
	{
		get
		{
			return IEJINBIPDOP;
		}
		set
		{
			IEJINBIPDOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PPKCPCNMHNA
	{
		get
		{
			return PBJMDGGFMAC;
		}
		set
		{
			PBJMDGGFMAC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI LPGGDAGEACI => PNFAMLODCCC;

	public uint CJEEBPIAIHK => FLPJGEBEKOJ;

	public uint JLBPPCKLMMJ => PPKCPCNMHNA;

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
				if (GCMIOPOCHGH == null)
				{
					GCMIOPOCHGH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GCMIOPOCHGH);
				break;
			case 26u:
				if (HHHDJJEHJAA == null)
				{
					HHHDJJEHJAA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HHHDJJEHJAA);
				break;
			case 32u:
				FLPJGEBEKOJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PPKCPCNMHNA = NJLELAOLJLP.ReadUInt32();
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
		if (GCMIOPOCHGH != null)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (HHHDJJEHJAA != null)
		{
			num ^= PNFAMLODCCC.GetHashCode();
		}
		if (FLPJGEBEKOJ != 0)
		{
			num ^= FLPJGEBEKOJ.GetHashCode();
		}
		if (PPKCPCNMHNA != 0)
		{
			num ^= PPKCPCNMHNA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CNONOONFGOG()
	{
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
		if (GCMIOPOCHGH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLCEOGLCJCH);
		}
		if (HHHDJJEHJAA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PNFAMLODCCC);
		}
		if (FLPJGEBEKOJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLPJGEBEKOJ);
		}
		if (PPKCPCNMHNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPKCPCNMHNA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CNONOONFGOG Clone()
	{
		return new CNONOONFGOG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNONOONFGOG);
	}

	[DebuggerNonUserCode]
	public bool Equals(CNONOONFGOG FAGMGGJEEDO)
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
		if (!object.Equals(NLCEOGLCJCH, FAGMGGJEEDO.NLCEOGLCJCH))
		{
			return false;
		}
		if (!object.Equals(PNFAMLODCCC, FAGMGGJEEDO.PNFAMLODCCC))
		{
			return false;
		}
		if (FLPJGEBEKOJ != FAGMGGJEEDO.FLPJGEBEKOJ)
		{
			return false;
		}
		if (PPKCPCNMHNA != FAGMGGJEEDO.PPKCPCNMHNA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public CNONOONFGOG(CNONOONFGOG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NLCEOGLCJCH = ((FAGMGGJEEDO.GCMIOPOCHGH != null) ? FAGMGGJEEDO.NLCEOGLCJCH.Clone() : null);
		PNFAMLODCCC = ((FAGMGGJEEDO.HHHDJJEHJAA != null) ? FAGMGGJEEDO.PNFAMLODCCC.Clone() : null);
		IEJINBIPDOP = FAGMGGJEEDO.IEJINBIPDOP;
		PBJMDGGFMAC = FAGMGGJEEDO.PBJMDGGFMAC;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GCMIOPOCHGH != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NLCEOGLCJCH);
		}
		if (HHHDJJEHJAA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(PNFAMLODCCC);
		}
		if (FLPJGEBEKOJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FLPJGEBEKOJ);
		}
		if (PPKCPCNMHNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PPKCPCNMHNA);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNONOONFGOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GCMIOPOCHGH != null)
		{
			if (GCMIOPOCHGH == null)
			{
				GCMIOPOCHGH = new JPKBLHJDOAI();
			}
			NLCEOGLCJCH.MergeFrom(FAGMGGJEEDO.NLCEOGLCJCH);
		}
		if (FAGMGGJEEDO.HHHDJJEHJAA != null)
		{
			if (HHHDJJEHJAA == null)
			{
				HHHDJJEHJAA = new JPKBLHJDOAI();
			}
			PNFAMLODCCC.MergeFrom(FAGMGGJEEDO.PNFAMLODCCC);
		}
		if (FAGMGGJEEDO.FLPJGEBEKOJ != 0)
		{
			FLPJGEBEKOJ = FAGMGGJEEDO.FLPJGEBEKOJ;
		}
		if (FAGMGGJEEDO.PPKCPCNMHNA != 0)
		{
			PPKCPCNMHNA = FAGMGGJEEDO.PPKCPCNMHNA;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
