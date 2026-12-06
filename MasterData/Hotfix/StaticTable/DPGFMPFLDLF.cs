using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DPGFMPFLDLF : FNJFJGIKAEC, IMessage<DPGFMPFLDLF>, IMessage, IEquatable<DPGFMPFLDLF>, IDeepCloneable<DPGFMPFLDLF>
{
	private static readonly MessageParser<DPGFMPFLDLF> MMNJJHHIGGP = new MessageParser<DPGFMPFLDLF>(() => new DPGFMPFLDLF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FBLJBNNMIIL = 2;

	private uint OJHOHEHJIEN;

	public const int LPCGNPDJLBH = 3;

	private uint PDCBFKPLMGO;

	public const int JIMPCCKMHPJ = 4;

	private uint JFONCAMFGHJ;

	public const int MCFPMAHMAKH = 5;

	private uint HBJDACHNJHB;

	public const int IGAGNKGOAJO = 6;

	private int NDKAIFKAAFO;

	public const int IGKLEEMCHGB = 7;

	private string NCKMCENLPLH = "";

	[DebuggerNonUserCode]
	public static MessageParser<DPGFMPFLDLF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageMapReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CNCBAKJHHPB
	{
		get
		{
			return OJHOHEHJIEN;
		}
		set
		{
			OJHOHEHJIEN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDIKMHBFCAO
	{
		get
		{
			return PDCBFKPLMGO;
		}
		set
		{
			PDCBFKPLMGO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NCJJDEBHCFP
	{
		get
		{
			return JFONCAMFGHJ;
		}
		set
		{
			JFONCAMFGHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MHKHLMINOGC
	{
		get
		{
			return HBJDACHNJHB;
		}
		set
		{
			HBJDACHNJHB = value;
		}
	}

	[DebuggerNonUserCode]
	public int NIGKAKJPCEH
	{
		get
		{
			return NDKAIFKAAFO;
		}
		set
		{
			NDKAIFKAAFO = value;
		}
	}

	[DebuggerNonUserCode]
	public string IAHMFILCCKA
	{
		get
		{
			return NCKMCENLPLH;
		}
		set
		{
			NCKMCENLPLH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GLCHINFPFJJ => CNCBAKJHHPB;

	public uint PCPDBNHLMCE => LDIKMHBFCAO;

	public uint AMMFOBCFMHN => NCJJDEBHCFP;

	public uint OBKKACPJKOF => MHKHLMINOGC;

	public int NBFHKGFCKLL => NIGKAKJPCEH;

	public string PILIGAEJIGP => IAHMFILCCKA;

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
				CNCBAKJHHPB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LDIKMHBFCAO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NCJJDEBHCFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MHKHLMINOGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NIGKAKJPCEH = NJLELAOLJLP.ReadInt32();
				break;
			case 58u:
				IAHMFILCCKA = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DPGFMPFLDLF()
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
		if (CNCBAKJHHPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNCBAKJHHPB);
		}
		if (LDIKMHBFCAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDIKMHBFCAO);
		}
		if (NCJJDEBHCFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCJJDEBHCFP);
		}
		if (MHKHLMINOGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHKHLMINOGC);
		}
		if (NIGKAKJPCEH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NIGKAKJPCEH);
		}
		if (IAHMFILCCKA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IAHMFILCCKA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DPGFMPFLDLF);
	}

	[DebuggerNonUserCode]
	public DPGFMPFLDLF(DPGFMPFLDLF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OJHOHEHJIEN = FAGMGGJEEDO.OJHOHEHJIEN;
		PDCBFKPLMGO = FAGMGGJEEDO.PDCBFKPLMGO;
		JFONCAMFGHJ = FAGMGGJEEDO.JFONCAMFGHJ;
		HBJDACHNJHB = FAGMGGJEEDO.HBJDACHNJHB;
		NDKAIFKAAFO = FAGMGGJEEDO.NDKAIFKAAFO;
		NCKMCENLPLH = FAGMGGJEEDO.NCKMCENLPLH;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DPGFMPFLDLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CNCBAKJHHPB != 0)
			{
				CNCBAKJHHPB = FAGMGGJEEDO.CNCBAKJHHPB;
			}
			if (FAGMGGJEEDO.LDIKMHBFCAO != 0)
			{
				LDIKMHBFCAO = FAGMGGJEEDO.LDIKMHBFCAO;
			}
			if (FAGMGGJEEDO.NCJJDEBHCFP != 0)
			{
				NCJJDEBHCFP = FAGMGGJEEDO.NCJJDEBHCFP;
			}
			if (FAGMGGJEEDO.MHKHLMINOGC != 0)
			{
				MHKHLMINOGC = FAGMGGJEEDO.MHKHLMINOGC;
			}
			if (FAGMGGJEEDO.NIGKAKJPCEH != 0)
			{
				NIGKAKJPCEH = FAGMGGJEEDO.NIGKAKJPCEH;
			}
			if (FAGMGGJEEDO.IAHMFILCCKA.Length != 0)
			{
				IAHMFILCCKA = FAGMGGJEEDO.IAHMFILCCKA;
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
		if (CNCBAKJHHPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CNCBAKJHHPB);
		}
		if (LDIKMHBFCAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LDIKMHBFCAO);
		}
		if (NCJJDEBHCFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NCJJDEBHCFP);
		}
		if (MHKHLMINOGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MHKHLMINOGC);
		}
		if (NIGKAKJPCEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(NIGKAKJPCEH);
		}
		if (IAHMFILCCKA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(IAHMFILCCKA);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DPGFMPFLDLF FAGMGGJEEDO)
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
		if (CNCBAKJHHPB != FAGMGGJEEDO.CNCBAKJHHPB)
		{
			return false;
		}
		if (LDIKMHBFCAO != FAGMGGJEEDO.LDIKMHBFCAO)
		{
			return false;
		}
		if (NCJJDEBHCFP != FAGMGGJEEDO.NCJJDEBHCFP)
		{
			return false;
		}
		if (MHKHLMINOGC != FAGMGGJEEDO.MHKHLMINOGC)
		{
			return false;
		}
		if (NIGKAKJPCEH != FAGMGGJEEDO.NIGKAKJPCEH)
		{
			return false;
		}
		if (IAHMFILCCKA != FAGMGGJEEDO.IAHMFILCCKA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DPGFMPFLDLF Clone()
	{
		return new DPGFMPFLDLF(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CNCBAKJHHPB != 0)
		{
			num ^= CNCBAKJHHPB.GetHashCode();
		}
		if (LDIKMHBFCAO != 0)
		{
			num ^= LDIKMHBFCAO.GetHashCode();
		}
		if (NCJJDEBHCFP != 0)
		{
			num ^= NCJJDEBHCFP.GetHashCode();
		}
		if (MHKHLMINOGC != 0)
		{
			num ^= MHKHLMINOGC.GetHashCode();
		}
		if (NIGKAKJPCEH != 0)
		{
			num ^= NIGKAKJPCEH.GetHashCode();
		}
		if (IAHMFILCCKA.Length != 0)
		{
			num ^= IAHMFILCCKA.GetHashCode();
		}
		return num;
	}
}
