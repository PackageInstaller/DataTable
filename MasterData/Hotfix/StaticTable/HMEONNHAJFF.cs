using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HMEONNHAJFF : FNJFJGIKAEC, IMessage<HMEONNHAJFF>, IMessage, IEquatable<HMEONNHAJFF>, IDeepCloneable<HMEONNHAJFF>
{
	private static readonly MessageParser<HMEONNHAJFF> MMNJJHHIGGP = new MessageParser<HMEONNHAJFF>(() => new HMEONNHAJFF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KCOGKEFJKMI = 2;

	private string DCIMPHKBFGN = "";

	public const int GPGCJLCHHPJ = 3;

	private string HAEALDKLFMA = "";

	public const int DLIDOPPJGDH = 4;

	private string HCBJODBMHIK = "";

	public const int HGDPAEDOMCG = 5;

	private uint NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public static MessageParser<HMEONNHAJFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsModelEffectConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string EKDMGLNGIAK
	{
		get
		{
			return DCIMPHKBFGN;
		}
		set
		{
			DCIMPHKBFGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EPCDHEJKGPM
	{
		get
		{
			return HAEALDKLFMA;
		}
		set
		{
			HAEALDKLFMA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = ProtoPreconditions.CheckNotNull(value, "value");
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string CCDJMACGJPO => EKDMGLNGIAK;

	public string HPLDNBIBMEI => EPCDHEJKGPM;

	public string BLBAOLKJKLI => DDFILLABJKL;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	[DebuggerNonUserCode]
	public void MergeFrom(HMEONNHAJFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.EKDMGLNGIAK.Length != 0)
			{
				EKDMGLNGIAK = FAGMGGJEEDO.EKDMGLNGIAK;
			}
			if (FAGMGGJEEDO.EPCDHEJKGPM.Length != 0)
			{
				EPCDHEJKGPM = FAGMGGJEEDO.EPCDHEJKGPM;
			}
			if (FAGMGGJEEDO.DDFILLABJKL.Length != 0)
			{
				DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HMEONNHAJFF Clone()
	{
		return new HMEONNHAJFF(this);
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
		if (EKDMGLNGIAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EKDMGLNGIAK);
		}
		if (EPCDHEJKGPM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EPCDHEJKGPM);
		}
		if (DDFILLABJKL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DDFILLABJKL);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HMEONNHAJFF(HMEONNHAJFF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DCIMPHKBFGN = FAGMGGJEEDO.DCIMPHKBFGN;
		HAEALDKLFMA = FAGMGGJEEDO.HAEALDKLFMA;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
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
				EKDMGLNGIAK = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				EPCDHEJKGPM = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				DDFILLABJKL = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HMEONNHAJFF FAGMGGJEEDO)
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
		if (EKDMGLNGIAK != FAGMGGJEEDO.EKDMGLNGIAK)
		{
			return false;
		}
		if (EPCDHEJKGPM != FAGMGGJEEDO.EPCDHEJKGPM)
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HMEONNHAJFF()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMEONNHAJFF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EKDMGLNGIAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(EKDMGLNGIAK);
		}
		if (EPCDHEJKGPM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(EPCDHEJKGPM);
		}
		if (DDFILLABJKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DDFILLABJKL);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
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
		if (EKDMGLNGIAK.Length != 0)
		{
			num ^= EKDMGLNGIAK.GetHashCode();
		}
		if (EPCDHEJKGPM.Length != 0)
		{
			num ^= EPCDHEJKGPM.GetHashCode();
		}
		if (DDFILLABJKL.Length != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		return num;
	}
}
