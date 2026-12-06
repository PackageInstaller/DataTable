using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OIGKOIMDAHL : IMessage<OIGKOIMDAHL>, IMessage, IEquatable<OIGKOIMDAHL>, IDeepCloneable<OIGKOIMDAHL>, IBufferMessage
{
	private static readonly MessageParser<OIGKOIMDAHL> MMNJJHHIGGP = new MessageParser<OIGKOIMDAHL>(() => new OIGKOIMDAHL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int AHPCCAMPION = 2;

	private int FGKHLDKKLJL;

	public const int LAJALFJENKH = 3;

	private uint PIHDDFKBLJN;

	public const int NKBJNDINGMF = 4;

	private PFCECAIELKH JBHFBMJKOAA;

	public const int OHKJDJEEEDB = 5;

	private long BPCJPHKELAE;

	public const int ODOOEMKBGLE = 6;

	private uint NKOELBDJGAJ;

	public const int KCBLCNMJMCK = 7;

	private uint LGAAPBGIABB;

	public const int FGLAKELPNEH = 8;

	private bool CAAHGDDGGMM;

	public const int PNGKIOKKIIF = 9;

	private ulong HPBLPLMJEAA;

	public const int KHIIFLNIHHE = 10;

	private uint OHMPFBOPDNL;

	public const int PNCHKPPKELJ = 11;

	private uint HJEHMHNOMIE;

	public const int FCHOHNKPIGE = 12;

	private uint NCDAMNACFAG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OIGKOIMDAHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IJKEAFKNBND
	{
		get
		{
			return FGKHLDKKLJL;
		}
		set
		{
			FGKHLDKKLJL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PFCECAIELKH GEJBAENMGKD
	{
		get
		{
			return JBHFBMJKOAA;
		}
		set
		{
			JBHFBMJKOAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GCCNBBBEKBI
	{
		get
		{
			return BPCJPHKELAE;
		}
		set
		{
			BPCJPHKELAE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MCGNBCBJBIM
	{
		get
		{
			return NKOELBDJGAJ;
		}
		set
		{
			NKOELBDJGAJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GMDGHFNEPHP
	{
		get
		{
			return LGAAPBGIABB;
		}
		set
		{
			LGAAPBGIABB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool NMJFNMDGAEL
	{
		get
		{
			return CAAHGDDGGMM;
		}
		set
		{
			CAAHGDDGGMM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong KLJEKBDFNPG
	{
		get
		{
			return HPBLPLMJEAA;
		}
		set
		{
			HPBLPLMJEAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CFADDMOJGCF
	{
		get
		{
			return OHMPFBOPDNL;
		}
		set
		{
			OHMPFBOPDNL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OKHPOJEJIEA
	{
		get
		{
			return HJEHMHNOMIE;
		}
		set
		{
			HJEHMHNOMIE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JBIIMFFCJFN
	{
		get
		{
			return NCDAMNACFAG;
		}
		set
		{
			NCDAMNACFAG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (IJKEAFKNBND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(IJKEAFKNBND);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (JBHFBMJKOAA != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GEJBAENMGKD);
		}
		if (GCCNBBBEKBI != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(GCCNBBBEKBI);
		}
		if (MCGNBCBJBIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MCGNBCBJBIM);
		}
		if (GMDGHFNEPHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GMDGHFNEPHP);
		}
		if (NMJFNMDGAEL)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(NMJFNMDGAEL);
		}
		if (KLJEKBDFNPG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt64(KLJEKBDFNPG);
		}
		if (CFADDMOJGCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(CFADDMOJGCF);
		}
		if (OKHPOJEJIEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(OKHPOJEJIEA);
		}
		if (JBIIMFFCJFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(JBIIMFFCJFN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (IJKEAFKNBND != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IJKEAFKNBND);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (JBHFBMJKOAA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GEJBAENMGKD);
		}
		if (GCCNBBBEKBI != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GCCNBBBEKBI);
		}
		if (MCGNBCBJBIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGNBCBJBIM);
		}
		if (GMDGHFNEPHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMDGHFNEPHP);
		}
		if (NMJFNMDGAEL)
		{
			num += 2;
		}
		if (KLJEKBDFNPG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(KLJEKBDFNPG);
		}
		if (CFADDMOJGCF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CFADDMOJGCF);
		}
		if (OKHPOJEJIEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKHPOJEJIEA);
		}
		if (JBIIMFFCJFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBIIMFFCJFN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OIGKOIMDAHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (IJKEAFKNBND != FAGMGGJEEDO.IJKEAFKNBND)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (!object.Equals(GEJBAENMGKD, FAGMGGJEEDO.GEJBAENMGKD))
		{
			return false;
		}
		if (GCCNBBBEKBI != FAGMGGJEEDO.GCCNBBBEKBI)
		{
			return false;
		}
		if (MCGNBCBJBIM != FAGMGGJEEDO.MCGNBCBJBIM)
		{
			return false;
		}
		if (GMDGHFNEPHP != FAGMGGJEEDO.GMDGHFNEPHP)
		{
			return false;
		}
		if (NMJFNMDGAEL != FAGMGGJEEDO.NMJFNMDGAEL)
		{
			return false;
		}
		if (KLJEKBDFNPG != FAGMGGJEEDO.KLJEKBDFNPG)
		{
			return false;
		}
		if (CFADDMOJGCF != FAGMGGJEEDO.CFADDMOJGCF)
		{
			return false;
		}
		if (OKHPOJEJIEA != FAGMGGJEEDO.OKHPOJEJIEA)
		{
			return false;
		}
		if (JBIIMFFCJFN != FAGMGGJEEDO.JBIIMFFCJFN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OIGKOIMDAHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.IJKEAFKNBND != 0)
		{
			IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.JBHFBMJKOAA != null)
		{
			if (JBHFBMJKOAA == null)
			{
				GEJBAENMGKD = new PFCECAIELKH();
			}
			GEJBAENMGKD.MergeFrom(FAGMGGJEEDO.GEJBAENMGKD);
		}
		if (FAGMGGJEEDO.GCCNBBBEKBI != 0L)
		{
			GCCNBBBEKBI = FAGMGGJEEDO.GCCNBBBEKBI;
		}
		if (FAGMGGJEEDO.MCGNBCBJBIM != 0)
		{
			MCGNBCBJBIM = FAGMGGJEEDO.MCGNBCBJBIM;
		}
		if (FAGMGGJEEDO.GMDGHFNEPHP != 0)
		{
			GMDGHFNEPHP = FAGMGGJEEDO.GMDGHFNEPHP;
		}
		if (FAGMGGJEEDO.NMJFNMDGAEL)
		{
			NMJFNMDGAEL = FAGMGGJEEDO.NMJFNMDGAEL;
		}
		if (FAGMGGJEEDO.KLJEKBDFNPG != 0L)
		{
			KLJEKBDFNPG = FAGMGGJEEDO.KLJEKBDFNPG;
		}
		if (FAGMGGJEEDO.CFADDMOJGCF != 0)
		{
			CFADDMOJGCF = FAGMGGJEEDO.CFADDMOJGCF;
		}
		if (FAGMGGJEEDO.OKHPOJEJIEA != 0)
		{
			OKHPOJEJIEA = FAGMGGJEEDO.OKHPOJEJIEA;
		}
		if (FAGMGGJEEDO.JBIIMFFCJFN != 0)
		{
			JBIIMFFCJFN = FAGMGGJEEDO.JBIIMFFCJFN;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIGKOIMDAHL Clone()
	{
		return new OIGKOIMDAHL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				IJKEAFKNBND = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (JBHFBMJKOAA == null)
				{
					GEJBAENMGKD = new PFCECAIELKH();
				}
				NJLELAOLJLP.ReadMessage(GEJBAENMGKD);
				break;
			case 40u:
				GCCNBBBEKBI = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				MCGNBCBJBIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GMDGHFNEPHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				NMJFNMDGAEL = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				KLJEKBDFNPG = NJLELAOLJLP.ReadUInt64();
				break;
			case 80u:
				CFADDMOJGCF = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				OKHPOJEJIEA = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				JBIIMFFCJFN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIGKOIMDAHL(OIGKOIMDAHL FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		JBHFBMJKOAA = ((FAGMGGJEEDO.JBHFBMJKOAA != null) ? FAGMGGJEEDO.JBHFBMJKOAA.Clone() : null);
		BPCJPHKELAE = FAGMGGJEEDO.BPCJPHKELAE;
		NKOELBDJGAJ = FAGMGGJEEDO.NKOELBDJGAJ;
		LGAAPBGIABB = FAGMGGJEEDO.LGAAPBGIABB;
		CAAHGDDGGMM = FAGMGGJEEDO.CAAHGDDGGMM;
		HPBLPLMJEAA = FAGMGGJEEDO.HPBLPLMJEAA;
		OHMPFBOPDNL = FAGMGGJEEDO.OHMPFBOPDNL;
		HJEHMHNOMIE = FAGMGGJEEDO.HJEHMHNOMIE;
		NCDAMNACFAG = FAGMGGJEEDO.NCDAMNACFAG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIGKOIMDAHL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (IJKEAFKNBND != 0)
		{
			num ^= IJKEAFKNBND.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (JBHFBMJKOAA != null)
		{
			num ^= GEJBAENMGKD.GetHashCode();
		}
		if (GCCNBBBEKBI != 0L)
		{
			num ^= GCCNBBBEKBI.GetHashCode();
		}
		if (MCGNBCBJBIM != 0)
		{
			num ^= MCGNBCBJBIM.GetHashCode();
		}
		if (GMDGHFNEPHP != 0)
		{
			num ^= GMDGHFNEPHP.GetHashCode();
		}
		if (NMJFNMDGAEL)
		{
			num ^= NMJFNMDGAEL.GetHashCode();
		}
		if (KLJEKBDFNPG != 0L)
		{
			num ^= KLJEKBDFNPG.GetHashCode();
		}
		if (CFADDMOJGCF != 0)
		{
			num ^= CFADDMOJGCF.GetHashCode();
		}
		if (OKHPOJEJIEA != 0)
		{
			num ^= OKHPOJEJIEA.GetHashCode();
		}
		if (JBIIMFFCJFN != 0)
		{
			num ^= JBIIMFFCJFN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OIGKOIMDAHL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
