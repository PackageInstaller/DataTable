using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DFCCBHAKAFM : FNJFJGIKAEC, IMessage<DFCCBHAKAFM>, IMessage, IEquatable<DFCCBHAKAFM>, IDeepCloneable<DFCCBHAKAFM>
{
	private static readonly MessageParser<DFCCBHAKAFM> MMNJJHHIGGP = new MessageParser<DFCCBHAKAFM>(() => new DFCCBHAKAFM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NFNFBABNKNG = 2;

	private uint HAMMECCAALB;

	public const int LAJALFJENKH = 3;

	private uint PIHDDFKBLJN;

	public const int MBKDANLEPDK = 4;

	private static readonly FieldCodec<uint> ACDMCCKALPC = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> GCMIOPOCHGH = new RepeatedField<uint>();

	public const int GPIBEKJAAII = 5;

	private static readonly FieldCodec<int> GIDKHGKBFDE = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> IHDAKMHFECJ = new RepeatedField<int>();

	public const int DDDPOPKIADJ = 6;

	private uint IMMBDABMOCH;

	public const int GGKFBHKANLA = 7;

	private uint ANIGEPFCIAD;

	public const int BPFHBNEFGNO = 8;

	private double LGAAFAJPLEE;

	[DebuggerNonUserCode]
	public static MessageParser<DFCCBHAKAFM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PowerSkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LHHBKPKOOAF
	{
		get
		{
			return HAMMECCAALB;
		}
		set
		{
			HAMMECCAALB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NLCEOGLCJCH => GCMIOPOCHGH;

	[DebuggerNonUserCode]
	public RepeatedField<int> APIGJNKPBLN => IHDAKMHFECJ;

	[DebuggerNonUserCode]
	public uint LOICNIAFPPM
	{
		get
		{
			return IMMBDABMOCH;
		}
		set
		{
			IMMBDABMOCH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public double OIONPMGFGGK
	{
		get
		{
			return LGAAFAJPLEE;
		}
		set
		{
			LGAAFAJPLEE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint APBCANINJON => LHHBKPKOOAF;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public RepeatedField<uint> PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<int> FBNKEMMANKE => APIGJNKPBLN;

	public uint AFDHBHLGDBO => LOICNIAFPPM;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public double HGBFLAPDKOG => OIONPMGFGGK;

	[DebuggerNonUserCode]
	public DFCCBHAKAFM(DFCCBHAKAFM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HAMMECCAALB = FAGMGGJEEDO.HAMMECCAALB;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH.Clone();
		IHDAKMHFECJ = FAGMGGJEEDO.IHDAKMHFECJ.Clone();
		IMMBDABMOCH = FAGMGGJEEDO.IMMBDABMOCH;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		LGAAFAJPLEE = FAGMGGJEEDO.LGAAFAJPLEE;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LHHBKPKOOAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHHBKPKOOAF);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		num += GCMIOPOCHGH.CalculateSize(ACDMCCKALPC);
		num += IHDAKMHFECJ.CalculateSize(GIDKHGKBFDE);
		if (LOICNIAFPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LOICNIAFPPM);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (OIONPMGFGGK != 0.0)
		{
			num += 9;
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
				LHHBKPKOOAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				GCMIOPOCHGH.AddEntriesFrom(NJLELAOLJLP, ACDMCCKALPC);
				break;
			case 40u:
			case 42u:
				IHDAKMHFECJ.AddEntriesFrom(NJLELAOLJLP, GIDKHGKBFDE);
				break;
			case 48u:
				LOICNIAFPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 65u:
				OIONPMGFGGK = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFCCBHAKAFM);
	}

	[DebuggerNonUserCode]
	public DFCCBHAKAFM()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LHHBKPKOOAF != 0)
		{
			num ^= LHHBKPKOOAF.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		num ^= GCMIOPOCHGH.GetHashCode();
		num ^= IHDAKMHFECJ.GetHashCode();
		if (LOICNIAFPPM != 0)
		{
			num ^= LOICNIAFPPM.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (OIONPMGFGGK != 0.0)
		{
			num ^= OIONPMGFGGK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DFCCBHAKAFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LHHBKPKOOAF != 0)
			{
				LHHBKPKOOAF = FAGMGGJEEDO.LHHBKPKOOAF;
			}
			if (FAGMGGJEEDO.IILPPJKCLIO != 0)
			{
				IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
			}
			GCMIOPOCHGH.Add(FAGMGGJEEDO.GCMIOPOCHGH);
			IHDAKMHFECJ.Add(FAGMGGJEEDO.IHDAKMHFECJ);
			if (FAGMGGJEEDO.LOICNIAFPPM != 0)
			{
				LOICNIAFPPM = FAGMGGJEEDO.LOICNIAFPPM;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.OIONPMGFGGK != 0.0)
			{
				OIONPMGFGGK = FAGMGGJEEDO.OIONPMGFGGK;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DFCCBHAKAFM FAGMGGJEEDO)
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
		if (LHHBKPKOOAF != FAGMGGJEEDO.LHHBKPKOOAF)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (!GCMIOPOCHGH.Equals(FAGMGGJEEDO.GCMIOPOCHGH))
		{
			return false;
		}
		if (!IHDAKMHFECJ.Equals(FAGMGGJEEDO.IHDAKMHFECJ))
		{
			return false;
		}
		if (LOICNIAFPPM != FAGMGGJEEDO.LOICNIAFPPM)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (OIONPMGFGGK != FAGMGGJEEDO.OIONPMGFGGK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DFCCBHAKAFM Clone()
	{
		return new DFCCBHAKAFM(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LHHBKPKOOAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LHHBKPKOOAF);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		GCMIOPOCHGH.WriteTo(PIDKCNDGKEF, ACDMCCKALPC);
		IHDAKMHFECJ.WriteTo(PIDKCNDGKEF, GIDKHGKBFDE);
		if (LOICNIAFPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LOICNIAFPPM);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (OIONPMGFGGK != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(65);
			PIDKCNDGKEF.WriteDouble(OIONPMGFGGK);
		}
	}
}
