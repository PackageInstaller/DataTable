using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GGCEMAGIBCC : FNJFJGIKAEC, IMessage<GGCEMAGIBCC>, IMessage, IEquatable<GGCEMAGIBCC>, IDeepCloneable<GGCEMAGIBCC>
{
	private static readonly MessageParser<GGCEMAGIBCC> MMNJJHHIGGP = new MessageParser<GGCEMAGIBCC>(() => new GGCEMAGIBCC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CGDDCGPLKOD = 2;

	private uint AMCDDDJBMLH;

	public const int HGDPAEDOMCG = 3;

	private uint NPLJLMHKGDE;

	public const int FADODLOEOIN = 4;

	private uint HMJHMPMPDAM;

	public const int IBAICMHJCFG = 5;

	private uint DBJLDKNEIEK;

	public const int OPOHMACJLAP = 6;

	private uint CHEDMKLEJMF;

	[DebuggerNonUserCode]
	public static MessageParser<GGCEMAGIBCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BasicAffixIdReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MLAMNJDJEGI
	{
		get
		{
			return AMCDDDJBMLH;
		}
		set
		{
			AMCDDDJBMLH = value;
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
	public uint GOFPBKICKMB
	{
		get
		{
			return HMJHMPMPDAM;
		}
		set
		{
			HMJHMPMPDAM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OGDIJDKKCHA
	{
		get
		{
			return DBJLDKNEIEK;
		}
		set
		{
			DBJLDKNEIEK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EABCNPHHAGM
	{
		get
		{
			return CHEDMKLEJMF;
		}
		set
		{
			CHEDMKLEJMF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DHCMOEMPPIF => MLAMNJDJEGI;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public uint HFBJJOCAMEA => GOFPBKICKMB;

	public uint KBOHCINNMIM => OGDIJDKKCHA;

	public uint HPHEIMFMACA => EABCNPHHAGM;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GGCEMAGIBCC(GGCEMAGIBCC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AMCDDDJBMLH = FAGMGGJEEDO.AMCDDDJBMLH;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		HMJHMPMPDAM = FAGMGGJEEDO.HMJHMPMPDAM;
		DBJLDKNEIEK = FAGMGGJEEDO.DBJLDKNEIEK;
		CHEDMKLEJMF = FAGMGGJEEDO.CHEDMKLEJMF;
	}

	[DebuggerNonUserCode]
	public GGCEMAGIBCC()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MLAMNJDJEGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MLAMNJDJEGI);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (GOFPBKICKMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GOFPBKICKMB);
		}
		if (OGDIJDKKCHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGDIJDKKCHA);
		}
		if (EABCNPHHAGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EABCNPHHAGM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GGCEMAGIBCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MLAMNJDJEGI != 0)
			{
				MLAMNJDJEGI = FAGMGGJEEDO.MLAMNJDJEGI;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
			if (FAGMGGJEEDO.GOFPBKICKMB != 0)
			{
				GOFPBKICKMB = FAGMGGJEEDO.GOFPBKICKMB;
			}
			if (FAGMGGJEEDO.OGDIJDKKCHA != 0)
			{
				OGDIJDKKCHA = FAGMGGJEEDO.OGDIJDKKCHA;
			}
			if (FAGMGGJEEDO.EABCNPHHAGM != 0)
			{
				EABCNPHHAGM = FAGMGGJEEDO.EABCNPHHAGM;
			}
		}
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
			case 16u:
				MLAMNJDJEGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GOFPBKICKMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OGDIJDKKCHA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				EABCNPHHAGM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGCEMAGIBCC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MLAMNJDJEGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MLAMNJDJEGI);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (GOFPBKICKMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GOFPBKICKMB);
		}
		if (OGDIJDKKCHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OGDIJDKKCHA);
		}
		if (EABCNPHHAGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(EABCNPHHAGM);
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
		if (MLAMNJDJEGI != 0)
		{
			num ^= MLAMNJDJEGI.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (GOFPBKICKMB != 0)
		{
			num ^= GOFPBKICKMB.GetHashCode();
		}
		if (OGDIJDKKCHA != 0)
		{
			num ^= OGDIJDKKCHA.GetHashCode();
		}
		if (EABCNPHHAGM != 0)
		{
			num ^= EABCNPHHAGM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GGCEMAGIBCC Clone()
	{
		return new GGCEMAGIBCC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(GGCEMAGIBCC FAGMGGJEEDO)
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
		if (MLAMNJDJEGI != FAGMGGJEEDO.MLAMNJDJEGI)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (GOFPBKICKMB != FAGMGGJEEDO.GOFPBKICKMB)
		{
			return false;
		}
		if (OGDIJDKKCHA != FAGMGGJEEDO.OGDIJDKKCHA)
		{
			return false;
		}
		if (EABCNPHHAGM != FAGMGGJEEDO.EABCNPHHAGM)
		{
			return false;
		}
		return true;
	}
}
