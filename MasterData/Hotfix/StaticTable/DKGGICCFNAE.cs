using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DKGGICCFNAE : FNJFJGIKAEC, IMessage<DKGGICCFNAE>, IMessage, IEquatable<DKGGICCFNAE>, IDeepCloneable<DKGGICCFNAE>
{
	private static readonly MessageParser<DKGGICCFNAE> MMNJJHHIGGP = new MessageParser<DKGGICCFNAE>(() => new DKGGICCFNAE());

	public const int CAGBDCFIJBJ = 1;

	private uint HEJFCIHMCHG;

	public const int MFEIMPBPFDG = 2;

	private string DANNGMOMDMH = "";

	public const int PHNCBOKILEF = 3;

	private string ICEJGMCDNAD = "";

	public const int GGKFBHKANLA = 4;

	private uint ANIGEPFCIAD;

	public const int KOGPJNLPIAP = 5;

	private uint BCPDAICIHKG;

	public const int PNLKACKHHDF = 6;

	private uint AMKLAKCKKBB;

	public const int ACJOIOJCNFI = 7;

	private uint OHHNPFCDMGA;

	public const int GDKHBOOJABM = 8;

	private uint AGOIOPCCHFG;

	public const int FFHHJHKJKBE = 9;

	private uint BKGGHCECGGG;

	public const int DAICBDHDCJD = 10;

	private uint PDFKDOMIJCM;

	public const int DLMCKLNAOCI = 11;

	private uint DFOJMELNPCI;

	public const int IFDGBIKAIDP = 12;

	private uint ECGNGHNHPJI;

	public const int FCJDELAKHDE = 13;

	private uint MLBDNILPDKI;

	[DebuggerNonUserCode]
	public static MessageParser<DKGGICCFNAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalCardUnitReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FJBHLDKGPEO
	{
		get
		{
			return HEJFCIHMCHG;
		}
		set
		{
			HEJFCIHMCHG = value;
		}
	}

	[DebuggerNonUserCode]
	public string CGGDBKDMMPF
	{
		get
		{
			return DANNGMOMDMH;
		}
		set
		{
			DANNGMOMDMH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AEMIODFJKKJ
	{
		get
		{
			return ICEJGMCDNAD;
		}
		set
		{
			ICEJGMCDNAD = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint IOGPPMLPBDE
	{
		get
		{
			return BCPDAICIHKG;
		}
		set
		{
			BCPDAICIHKG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GJPJADKILHJ
	{
		get
		{
			return AMKLAKCKKBB;
		}
		set
		{
			AMKLAKCKKBB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JINKPHMFNAN
	{
		get
		{
			return OHHNPFCDMGA;
		}
		set
		{
			OHHNPFCDMGA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KLEBDILJHAF
	{
		get
		{
			return BKGGHCECGGG;
		}
		set
		{
			BKGGHCECGGG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BKAOMCCJJOL
	{
		get
		{
			return PDFKDOMIJCM;
		}
		set
		{
			PDFKDOMIJCM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CFAJJGMOCOK
	{
		get
		{
			return DFOJMELNPCI;
		}
		set
		{
			DFOJMELNPCI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OGMGGKHICJH
	{
		get
		{
			return MLBDNILPDKI;
		}
		set
		{
			MLBDNILPDKI = value;
		}
	}

	public uint KOBNLBNFJHA => FJBHLDKGPEO;

	public string HOLIGFLIEDK => CGGDBKDMMPF;

	public string FPGEFLMBLHH => AEMIODFJKKJ;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint FMDDONDECMJ => IOGPPMLPBDE;

	public uint BGBEDIHHILC => GJPJADKILHJ;

	public uint HJIEKEMOAPE => JINKPHMFNAN;

	public uint DFEOLOMNKLF => FNLEFMLEHNK;

	public uint PDAFHICGPFD => KLEBDILJHAF;

	public uint IEMBGKKIHJK => BKAOMCCJJOL;

	public uint KFDGOKAKMOG => CFAJJGMOCOK;

	public uint EOCGNKMMAPK => BOEJKPDMCBH;

	public uint BBOKPLCGEDH => OGMGGKHICJH;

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
				FJBHLDKGPEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				CGGDBKDMMPF = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				AEMIODFJKKJ = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IOGPPMLPBDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				GJPJADKILHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JINKPHMFNAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				KLEBDILJHAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				BKAOMCCJJOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				CFAJJGMOCOK = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				OGMGGKHICJH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DKGGICCFNAE()
	{
	}

	public override long GetID()
	{
		return FJBHLDKGPEO;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DKGGICCFNAE);
	}

	[DebuggerNonUserCode]
	public DKGGICCFNAE Clone()
	{
		return new DKGGICCFNAE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DKGGICCFNAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FJBHLDKGPEO != FAGMGGJEEDO.FJBHLDKGPEO)
		{
			return false;
		}
		if (CGGDBKDMMPF != FAGMGGJEEDO.CGGDBKDMMPF)
		{
			return false;
		}
		if (AEMIODFJKKJ != FAGMGGJEEDO.AEMIODFJKKJ)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (IOGPPMLPBDE != FAGMGGJEEDO.IOGPPMLPBDE)
		{
			return false;
		}
		if (GJPJADKILHJ != FAGMGGJEEDO.GJPJADKILHJ)
		{
			return false;
		}
		if (JINKPHMFNAN != FAGMGGJEEDO.JINKPHMFNAN)
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (KLEBDILJHAF != FAGMGGJEEDO.KLEBDILJHAF)
		{
			return false;
		}
		if (BKAOMCCJJOL != FAGMGGJEEDO.BKAOMCCJJOL)
		{
			return false;
		}
		if (CFAJJGMOCOK != FAGMGGJEEDO.CFAJJGMOCOK)
		{
			return false;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (OGMGGKHICJH != FAGMGGJEEDO.OGMGGKHICJH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FJBHLDKGPEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJBHLDKGPEO);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGGDBKDMMPF);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEMIODFJKKJ);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (IOGPPMLPBDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IOGPPMLPBDE);
		}
		if (GJPJADKILHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GJPJADKILHJ);
		}
		if (JINKPHMFNAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JINKPHMFNAN);
		}
		if (FNLEFMLEHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNLEFMLEHNK);
		}
		if (KLEBDILJHAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLEBDILJHAF);
		}
		if (BKAOMCCJJOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKAOMCCJJOL);
		}
		if (CFAJJGMOCOK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CFAJJGMOCOK);
		}
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (OGMGGKHICJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGMGGKHICJH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FJBHLDKGPEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FJBHLDKGPEO);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(CGGDBKDMMPF);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(AEMIODFJKKJ);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (IOGPPMLPBDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IOGPPMLPBDE);
		}
		if (GJPJADKILHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GJPJADKILHJ);
		}
		if (JINKPHMFNAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JINKPHMFNAN);
		}
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FNLEFMLEHNK);
		}
		if (KLEBDILJHAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(KLEBDILJHAF);
		}
		if (BKAOMCCJJOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(BKAOMCCJJOL);
		}
		if (CFAJJGMOCOK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(CFAJJGMOCOK);
		}
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (OGMGGKHICJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(OGMGGKHICJH);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FJBHLDKGPEO != 0)
		{
			num ^= FJBHLDKGPEO.GetHashCode();
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num ^= CGGDBKDMMPF.GetHashCode();
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (IOGPPMLPBDE != 0)
		{
			num ^= IOGPPMLPBDE.GetHashCode();
		}
		if (GJPJADKILHJ != 0)
		{
			num ^= GJPJADKILHJ.GetHashCode();
		}
		if (JINKPHMFNAN != 0)
		{
			num ^= JINKPHMFNAN.GetHashCode();
		}
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (KLEBDILJHAF != 0)
		{
			num ^= KLEBDILJHAF.GetHashCode();
		}
		if (BKAOMCCJJOL != 0)
		{
			num ^= BKAOMCCJJOL.GetHashCode();
		}
		if (CFAJJGMOCOK != 0)
		{
			num ^= CFAJJGMOCOK.GetHashCode();
		}
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (OGMGGKHICJH != 0)
		{
			num ^= OGMGGKHICJH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DKGGICCFNAE(DKGGICCFNAE FAGMGGJEEDO)
		: this()
	{
		HEJFCIHMCHG = FAGMGGJEEDO.HEJFCIHMCHG;
		DANNGMOMDMH = FAGMGGJEEDO.DANNGMOMDMH;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		BCPDAICIHKG = FAGMGGJEEDO.BCPDAICIHKG;
		AMKLAKCKKBB = FAGMGGJEEDO.AMKLAKCKKBB;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA;
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		BKGGHCECGGG = FAGMGGJEEDO.BKGGHCECGGG;
		PDFKDOMIJCM = FAGMGGJEEDO.PDFKDOMIJCM;
		DFOJMELNPCI = FAGMGGJEEDO.DFOJMELNPCI;
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		MLBDNILPDKI = FAGMGGJEEDO.MLBDNILPDKI;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DKGGICCFNAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FJBHLDKGPEO != 0)
			{
				FJBHLDKGPEO = FAGMGGJEEDO.FJBHLDKGPEO;
			}
			if (FAGMGGJEEDO.CGGDBKDMMPF.Length != 0)
			{
				CGGDBKDMMPF = FAGMGGJEEDO.CGGDBKDMMPF;
			}
			if (FAGMGGJEEDO.AEMIODFJKKJ.Length != 0)
			{
				AEMIODFJKKJ = FAGMGGJEEDO.AEMIODFJKKJ;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.IOGPPMLPBDE != 0)
			{
				IOGPPMLPBDE = FAGMGGJEEDO.IOGPPMLPBDE;
			}
			if (FAGMGGJEEDO.GJPJADKILHJ != 0)
			{
				GJPJADKILHJ = FAGMGGJEEDO.GJPJADKILHJ;
			}
			if (FAGMGGJEEDO.JINKPHMFNAN != 0)
			{
				JINKPHMFNAN = FAGMGGJEEDO.JINKPHMFNAN;
			}
			if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
			{
				FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
			}
			if (FAGMGGJEEDO.KLEBDILJHAF != 0)
			{
				KLEBDILJHAF = FAGMGGJEEDO.KLEBDILJHAF;
			}
			if (FAGMGGJEEDO.BKAOMCCJJOL != 0)
			{
				BKAOMCCJJOL = FAGMGGJEEDO.BKAOMCCJJOL;
			}
			if (FAGMGGJEEDO.CFAJJGMOCOK != 0)
			{
				CFAJJGMOCOK = FAGMGGJEEDO.CFAJJGMOCOK;
			}
			if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
			{
				BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
			}
			if (FAGMGGJEEDO.OGMGGKHICJH != 0)
			{
				OGMGGKHICJH = FAGMGGJEEDO.OGMGGKHICJH;
			}
		}
	}
}
