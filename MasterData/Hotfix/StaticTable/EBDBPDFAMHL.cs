using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EBDBPDFAMHL : FNJFJGIKAEC, IMessage<EBDBPDFAMHL>, IMessage, IEquatable<EBDBPDFAMHL>, IDeepCloneable<EBDBPDFAMHL>
{
	private static readonly MessageParser<EBDBPDFAMHL> MMNJJHHIGGP = new MessageParser<EBDBPDFAMHL>(() => new EBDBPDFAMHL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int PPCFGPNJBPE = 3;

	private bool LADEDCCCDNI;

	public const int BPGHPFIOLFJ = 4;

	private uint BLGFJPIEIEI;

	public const int KNPLGCJIAMO = 5;

	private uint FNBDIEJNGMI;

	public const int GCDPNIAGFDI = 6;

	private string OFPHJABODPE = "";

	public const int IGHPDMJIMGE = 7;

	private uint BKHAMEGEKDM;

	public const int DGOOMCBIMKG = 8;

	private uint JNFMEJGKGBE;

	[DebuggerNonUserCode]
	public static MessageParser<EBDBPDFAMHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTutorialGunReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public bool KFGDGKBFAAB
	{
		get
		{
			return LADEDCCCDNI;
		}
		set
		{
			LADEDCCCDNI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEFEGJGGKMH
	{
		get
		{
			return BLGFJPIEIEI;
		}
		set
		{
			BLGFJPIEIEI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	public string BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint LPKHEECLCMA
	{
		get
		{
			return BKHAMEGEKDM;
		}
		set
		{
			BKHAMEGEKDM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CCDBPPIJCDF
	{
		get
		{
			return JNFMEJGKGBE;
		}
		set
		{
			JNFMEJGKGBE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public bool EPDAAMPCFFF => KFGDGKBFAAB;

	public uint ENJFAHGNLKK => IEFEGJGGKMH;

	public uint DFIEAENAOEP => IDCDOBMGOKG;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	public uint FIPEMHKGJEO => LPKHEECLCMA;

	public uint ELICMKOKKFL => CCDBPPIJCDF;

	[DebuggerNonUserCode]
	public EBDBPDFAMHL()
	{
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KFGDGKBFAAB = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				IEFEGJGGKMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				LPKHEECLCMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CCDBPPIJCDF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EBDBPDFAMHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.KFGDGKBFAAB)
			{
				KFGDGKBFAAB = FAGMGGJEEDO.KFGDGKBFAAB;
			}
			if (FAGMGGJEEDO.IEFEGJGGKMH != 0)
			{
				IEFEGJGGKMH = FAGMGGJEEDO.IEFEGJGGKMH;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
			{
				BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
			}
			if (FAGMGGJEEDO.LPKHEECLCMA != 0)
			{
				LPKHEECLCMA = FAGMGGJEEDO.LPKHEECLCMA;
			}
			if (FAGMGGJEEDO.CCDBPPIJCDF != 0)
			{
				CCDBPPIJCDF = FAGMGGJEEDO.CCDBPPIJCDF;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EBDBPDFAMHL Clone()
	{
		return new EBDBPDFAMHL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EBDBPDFAMHL FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (KFGDGKBFAAB != FAGMGGJEEDO.KFGDGKBFAAB)
		{
			return false;
		}
		if (IEFEGJGGKMH != FAGMGGJEEDO.IEFEGJGGKMH)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		if (LPKHEECLCMA != FAGMGGJEEDO.LPKHEECLCMA)
		{
			return false;
		}
		if (CCDBPPIJCDF != FAGMGGJEEDO.CCDBPPIJCDF)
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
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (KFGDGKBFAAB)
		{
			num += 2;
		}
		if (IEFEGJGGKMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEFEGJGGKMH);
		}
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		if (LPKHEECLCMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPKHEECLCMA);
		}
		if (CCDBPPIJCDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCDBPPIJCDF);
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
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (KFGDGKBFAAB)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(KFGDGKBFAAB);
		}
		if (IEFEGJGGKMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IEFEGJGGKMH);
		}
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
		}
		if (LPKHEECLCMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LPKHEECLCMA);
		}
		if (CCDBPPIJCDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CCDBPPIJCDF);
		}
	}

	[DebuggerNonUserCode]
	public EBDBPDFAMHL(EBDBPDFAMHL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		LADEDCCCDNI = FAGMGGJEEDO.LADEDCCCDNI;
		BLGFJPIEIEI = FAGMGGJEEDO.BLGFJPIEIEI;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		BKHAMEGEKDM = FAGMGGJEEDO.BKHAMEGEKDM;
		JNFMEJGKGBE = FAGMGGJEEDO.JNFMEJGKGBE;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (KFGDGKBFAAB)
		{
			num ^= KFGDGKBFAAB.GetHashCode();
		}
		if (IEFEGJGGKMH != 0)
		{
			num ^= IEFEGJGGKMH.GetHashCode();
		}
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		if (LPKHEECLCMA != 0)
		{
			num ^= LPKHEECLCMA.GetHashCode();
		}
		if (CCDBPPIJCDF != 0)
		{
			num ^= CCDBPPIJCDF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBDBPDFAMHL);
	}
}
