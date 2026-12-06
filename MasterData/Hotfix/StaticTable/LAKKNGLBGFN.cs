using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LAKKNGLBGFN : FNJFJGIKAEC, IMessage<LAKKNGLBGFN>, IMessage, IEquatable<LAKKNGLBGFN>, IDeepCloneable<LAKKNGLBGFN>
{
	private static readonly MessageParser<LAKKNGLBGFN> MMNJJHHIGGP = new MessageParser<LAKKNGLBGFN>(() => new LAKKNGLBGFN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DLJPHHIFAEM = 2;

	private uint CGDKPIPLKMF;

	public const int CPHKEINOPMA = 3;

	private JPKBLHJDOAI NBHPKCKFIOI;

	public const int JGBKCDDACBN = 4;

	private uint IABHDFGEIKK;

	public const int ANGBBDKCHBG = 5;

	private string DNNOMFEMBLD = "";

	public const int COOCALLNAJN = 6;

	private string DBNEBOAKDFD = "";

	public const int DNOFFIMNANN = 7;

	private static readonly MapField<uint, uint>.Codec LLAOABKDENA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> LDDAJOANOFE = new MapField<uint, uint>();

	public const int BKPHLGDFPCH = 8;

	private uint MJJOHABAGBH;

	public const int EMLFAAHFNDO = 9;

	private uint OJJFOHLBBNK;

	public const int COKEFKMAEED = 10;

	private string INHKHJHLFGH = "";

	public const int CHDNMLDBLOC = 11;

	private uint HMOBFOEIENF;

	public const int LIINCCILJFA = 12;

	private uint BADCBNDIPEH;

	public const int MHCJOJIKCNA = 13;

	private string PLFIAOIHLJK = "";

	[DebuggerNonUserCode]
	public static MessageParser<LAKKNGLBGFN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeneralTalentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IHAAMANEKNM
	{
		get
		{
			return CGDKPIPLKMF;
		}
		set
		{
			CGDKPIPLKMF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BPDBEANFOED
	{
		get
		{
			return NBHPKCKFIOI;
		}
		set
		{
			NBHPKCKFIOI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OJCCLPHJJGB
	{
		get
		{
			return IABHDFGEIKK;
		}
		set
		{
			IABHDFGEIKK = value;
		}
	}

	[DebuggerNonUserCode]
	public string JENGONLLMDN
	{
		get
		{
			return DNNOMFEMBLD;
		}
		set
		{
			DNNOMFEMBLD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DLOMCPNPKPL
	{
		get
		{
			return DBNEBOAKDFD;
		}
		set
		{
			DBNEBOAKDFD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> ANDJIDGGKCO => LDDAJOANOFE;

	[DebuggerNonUserCode]
	public uint LBMALCOBPLO
	{
		get
		{
			return MJJOHABAGBH;
		}
		set
		{
			MJJOHABAGBH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LHOJDIFLNIM
	{
		get
		{
			return OJJFOHLBBNK;
		}
		set
		{
			OJJFOHLBBNK = value;
		}
	}

	[DebuggerNonUserCode]
	public string EKKGFNKMKEH
	{
		get
		{
			return INHKHJHLFGH;
		}
		set
		{
			INHKHJHLFGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OPHHLFEIINH
	{
		get
		{
			return HMOBFOEIENF;
		}
		set
		{
			HMOBFOEIENF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FOHCLKLAAFH
	{
		get
		{
			return BADCBNDIPEH;
		}
		set
		{
			BADCBNDIPEH = value;
		}
	}

	[DebuggerNonUserCode]
	public string MEAPJJCNAMJ
	{
		get
		{
			return PLFIAOIHLJK;
		}
		set
		{
			PLFIAOIHLJK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HFBGFMCKKFO => IHAAMANEKNM;

	public JPKBLHJDOAI HMBHHBPCHIP => BPDBEANFOED;

	public uint ICMBLMOGINJ => OJCCLPHJJGB;

	public string FEMLEAMMCEG => JENGONLLMDN;

	public string GHBEIHIBKEA => DLOMCPNPKPL;

	public MapField<uint, uint> BPIMMMILAEC => ANDJIDGGKCO;

	public uint DOOMPPCCIDO => LBMALCOBPLO;

	public uint NGMKFKOODNE => LHOJDIFLNIM;

	public string AEBKKCMDGII => EKKGFNKMKEH;

	public uint JHKALBHFGFN => OPHHLFEIINH;

	public uint NMMAOCKAJHG => FOHCLKLAAFH;

	public string IIINOMNLMOI => MEAPJJCNAMJ;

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
				IHAAMANEKNM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (NBHPKCKFIOI == null)
				{
					NBHPKCKFIOI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NBHPKCKFIOI);
				break;
			case 32u:
				OJCCLPHJJGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				JENGONLLMDN = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				DLOMCPNPKPL = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				LDDAJOANOFE.AddEntriesFrom(NJLELAOLJLP, LLAOABKDENA);
				break;
			case 64u:
				LBMALCOBPLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				LHOJDIFLNIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				EKKGFNKMKEH = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				OPHHLFEIINH = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				FOHCLKLAAFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				MEAPJJCNAMJ = NJLELAOLJLP.ReadString();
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
		if (IHAAMANEKNM != 0)
		{
			num ^= IHAAMANEKNM.GetHashCode();
		}
		if (NBHPKCKFIOI != null)
		{
			num ^= BPDBEANFOED.GetHashCode();
		}
		if (OJCCLPHJJGB != 0)
		{
			num ^= OJCCLPHJJGB.GetHashCode();
		}
		if (JENGONLLMDN.Length != 0)
		{
			num ^= JENGONLLMDN.GetHashCode();
		}
		if (DLOMCPNPKPL.Length != 0)
		{
			num ^= DLOMCPNPKPL.GetHashCode();
		}
		num ^= ANDJIDGGKCO.GetHashCode();
		if (LBMALCOBPLO != 0)
		{
			num ^= LBMALCOBPLO.GetHashCode();
		}
		if (LHOJDIFLNIM != 0)
		{
			num ^= LHOJDIFLNIM.GetHashCode();
		}
		if (EKKGFNKMKEH.Length != 0)
		{
			num ^= EKKGFNKMKEH.GetHashCode();
		}
		if (OPHHLFEIINH != 0)
		{
			num ^= OPHHLFEIINH.GetHashCode();
		}
		if (FOHCLKLAAFH != 0)
		{
			num ^= FOHCLKLAAFH.GetHashCode();
		}
		if (MEAPJJCNAMJ.Length != 0)
		{
			num ^= MEAPJJCNAMJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LAKKNGLBGFN);
	}

	[DebuggerNonUserCode]
	public LAKKNGLBGFN Clone()
	{
		return new LAKKNGLBGFN(this);
	}

	[DebuggerNonUserCode]
	public LAKKNGLBGFN(LAKKNGLBGFN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CGDKPIPLKMF = FAGMGGJEEDO.CGDKPIPLKMF;
		BPDBEANFOED = ((FAGMGGJEEDO.NBHPKCKFIOI != null) ? FAGMGGJEEDO.BPDBEANFOED.Clone() : null);
		IABHDFGEIKK = FAGMGGJEEDO.IABHDFGEIKK;
		DNNOMFEMBLD = FAGMGGJEEDO.DNNOMFEMBLD;
		DBNEBOAKDFD = FAGMGGJEEDO.DBNEBOAKDFD;
		LDDAJOANOFE = FAGMGGJEEDO.LDDAJOANOFE.Clone();
		MJJOHABAGBH = FAGMGGJEEDO.MJJOHABAGBH;
		OJJFOHLBBNK = FAGMGGJEEDO.OJJFOHLBBNK;
		INHKHJHLFGH = FAGMGGJEEDO.INHKHJHLFGH;
		HMOBFOEIENF = FAGMGGJEEDO.HMOBFOEIENF;
		BADCBNDIPEH = FAGMGGJEEDO.BADCBNDIPEH;
		PLFIAOIHLJK = FAGMGGJEEDO.PLFIAOIHLJK;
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
		if (IHAAMANEKNM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHAAMANEKNM);
		}
		if (NBHPKCKFIOI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BPDBEANFOED);
		}
		if (OJCCLPHJJGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJCCLPHJJGB);
		}
		if (JENGONLLMDN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JENGONLLMDN);
		}
		if (DLOMCPNPKPL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DLOMCPNPKPL);
		}
		num += LDDAJOANOFE.CalculateSize(LLAOABKDENA);
		if (LBMALCOBPLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBMALCOBPLO);
		}
		if (LHOJDIFLNIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHOJDIFLNIM);
		}
		if (EKKGFNKMKEH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EKKGFNKMKEH);
		}
		if (OPHHLFEIINH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPHHLFEIINH);
		}
		if (FOHCLKLAAFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FOHCLKLAAFH);
		}
		if (MEAPJJCNAMJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MEAPJJCNAMJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LAKKNGLBGFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IHAAMANEKNM != 0)
		{
			IHAAMANEKNM = FAGMGGJEEDO.IHAAMANEKNM;
		}
		if (FAGMGGJEEDO.NBHPKCKFIOI != null)
		{
			if (NBHPKCKFIOI == null)
			{
				NBHPKCKFIOI = new JPKBLHJDOAI();
			}
			BPDBEANFOED.MergeFrom(FAGMGGJEEDO.BPDBEANFOED);
		}
		if (FAGMGGJEEDO.OJCCLPHJJGB != 0)
		{
			OJCCLPHJJGB = FAGMGGJEEDO.OJCCLPHJJGB;
		}
		if (FAGMGGJEEDO.JENGONLLMDN.Length != 0)
		{
			JENGONLLMDN = FAGMGGJEEDO.JENGONLLMDN;
		}
		if (FAGMGGJEEDO.DLOMCPNPKPL.Length != 0)
		{
			DLOMCPNPKPL = FAGMGGJEEDO.DLOMCPNPKPL;
		}
		LDDAJOANOFE.Add(FAGMGGJEEDO.LDDAJOANOFE);
		if (FAGMGGJEEDO.LBMALCOBPLO != 0)
		{
			LBMALCOBPLO = FAGMGGJEEDO.LBMALCOBPLO;
		}
		if (FAGMGGJEEDO.LHOJDIFLNIM != 0)
		{
			LHOJDIFLNIM = FAGMGGJEEDO.LHOJDIFLNIM;
		}
		if (FAGMGGJEEDO.EKKGFNKMKEH.Length != 0)
		{
			EKKGFNKMKEH = FAGMGGJEEDO.EKKGFNKMKEH;
		}
		if (FAGMGGJEEDO.OPHHLFEIINH != 0)
		{
			OPHHLFEIINH = FAGMGGJEEDO.OPHHLFEIINH;
		}
		if (FAGMGGJEEDO.FOHCLKLAAFH != 0)
		{
			FOHCLKLAAFH = FAGMGGJEEDO.FOHCLKLAAFH;
		}
		if (FAGMGGJEEDO.MEAPJJCNAMJ.Length != 0)
		{
			MEAPJJCNAMJ = FAGMGGJEEDO.MEAPJJCNAMJ;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LAKKNGLBGFN FAGMGGJEEDO)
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
		if (IHAAMANEKNM != FAGMGGJEEDO.IHAAMANEKNM)
		{
			return false;
		}
		if (!object.Equals(BPDBEANFOED, FAGMGGJEEDO.BPDBEANFOED))
		{
			return false;
		}
		if (OJCCLPHJJGB != FAGMGGJEEDO.OJCCLPHJJGB)
		{
			return false;
		}
		if (JENGONLLMDN != FAGMGGJEEDO.JENGONLLMDN)
		{
			return false;
		}
		if (DLOMCPNPKPL != FAGMGGJEEDO.DLOMCPNPKPL)
		{
			return false;
		}
		if (!ANDJIDGGKCO.Equals(FAGMGGJEEDO.ANDJIDGGKCO))
		{
			return false;
		}
		if (LBMALCOBPLO != FAGMGGJEEDO.LBMALCOBPLO)
		{
			return false;
		}
		if (LHOJDIFLNIM != FAGMGGJEEDO.LHOJDIFLNIM)
		{
			return false;
		}
		if (EKKGFNKMKEH != FAGMGGJEEDO.EKKGFNKMKEH)
		{
			return false;
		}
		if (OPHHLFEIINH != FAGMGGJEEDO.OPHHLFEIINH)
		{
			return false;
		}
		if (FOHCLKLAAFH != FAGMGGJEEDO.FOHCLKLAAFH)
		{
			return false;
		}
		if (MEAPJJCNAMJ != FAGMGGJEEDO.MEAPJJCNAMJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LAKKNGLBGFN()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IHAAMANEKNM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IHAAMANEKNM);
		}
		if (NBHPKCKFIOI != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BPDBEANFOED);
		}
		if (OJCCLPHJJGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OJCCLPHJJGB);
		}
		if (JENGONLLMDN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JENGONLLMDN);
		}
		if (DLOMCPNPKPL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(DLOMCPNPKPL);
		}
		LDDAJOANOFE.WriteTo(PIDKCNDGKEF, LLAOABKDENA);
		if (LBMALCOBPLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LBMALCOBPLO);
		}
		if (LHOJDIFLNIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LHOJDIFLNIM);
		}
		if (EKKGFNKMKEH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(EKKGFNKMKEH);
		}
		if (OPHHLFEIINH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(OPHHLFEIINH);
		}
		if (FOHCLKLAAFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(FOHCLKLAAFH);
		}
		if (MEAPJJCNAMJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(MEAPJJCNAMJ);
		}
	}
}
