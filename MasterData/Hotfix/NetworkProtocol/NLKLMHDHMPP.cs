using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NLKLMHDHMPP : IMessage<NLKLMHDHMPP>, IMessage, IEquatable<NLKLMHDHMPP>, IDeepCloneable<NLKLMHDHMPP>, IBufferMessage
{
	private static readonly MessageParser<NLKLMHDHMPP> MMNJJHHIGGP = new MessageParser<NLKLMHDHMPP>(() => new NLKLMHDHMPP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OFICJEKPDAM = 1;

	private HHHLNCABPFA LBDOBJNNCDE;

	public const int POCHKKJMFGJ = 4;

	private MAGDFMNLPNB HPHLPDPNEDM;

	public const int ONMNMGKJLDF = 5;

	private KPKPBBCGINL PEKGOGBMAMH;

	public const int HLGEDAAHJKN = 6;

	private OBJCMDFCGJH NOOFFOOIIAM;

	public const int DLLMNLDNOOH = 7;

	private JBILIPOCDND DAAILHHPCOB;

	public const int KLLPKDGGMBG = 8;

	private MHEIKBCAMLJ GKDBOAJJJEE;

	public const int FOKGOEDIPEL = 9;

	private static readonly MapField<uint, JJNLKHHCPKL>.Codec IGJNNBEPIPP = new MapField<uint, JJNLKHHCPKL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JJNLKHHCPKL.IDHIIDONIOL), 74u);

	private readonly MapField<uint, JJNLKHHCPKL> JAJMAADJCNM = new MapField<uint, JJNLKHHCPKL>();

	public const int LCFLNOPMGAB = 10;

	private FHIFAENBOCN DECBHMNJLHC;

	public const int ENIIOIBIHBE = 11;

	private PHNHMKBMBGB DBKEKFOLBKL;

	public const int PDKJIPKFOCL = 12;

	private static readonly FieldCodec<EIOOJNIJIDC> KOBMLKKBKGM = FieldCodec.ForMessage(98u, EIOOJNIJIDC.IDHIIDONIOL);

	private readonly RepeatedField<EIOOJNIJIDC> CMGNECOGJLD = new RepeatedField<EIOOJNIJIDC>();

	public const int LKDOIDFODJH = 13;

	private MIKPAJLPGAL KEPPMFCJNKB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NLKLMHDHMPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HHHLNCABPFA NIKJMPBLDDE
	{
		get
		{
			return LBDOBJNNCDE;
		}
		set
		{
			LBDOBJNNCDE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public MAGDFMNLPNB KGMPFCFBLMO
	{
		get
		{
			return HPHLPDPNEDM;
		}
		set
		{
			HPHLPDPNEDM = value;
		}
	}

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KPKPBBCGINL EOIDLFPPKGL
	{
		get
		{
			return PEKGOGBMAMH;
		}
		set
		{
			PEKGOGBMAMH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OBJCMDFCGJH PNKGFDJGJON
	{
		get
		{
			return NOOFFOOIIAM;
		}
		set
		{
			NOOFFOOIIAM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBILIPOCDND FNMCNMGKOCC
	{
		get
		{
			return DAAILHHPCOB;
		}
		set
		{
			DAAILHHPCOB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHEIKBCAMLJ LGOHAHOBBLA
	{
		get
		{
			return GKDBOAJJJEE;
		}
		set
		{
			GKDBOAJJJEE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, JJNLKHHCPKL> OMKDHIICPAA => JAJMAADJCNM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FHIFAENBOCN CPIEEJFFOJO
	{
		get
		{
			return DECBHMNJLHC;
		}
		set
		{
			DECBHMNJLHC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHNHMKBMBGB KKEEBDMKNMM
	{
		get
		{
			return DBKEKFOLBKL;
		}
		set
		{
			DBKEKFOLBKL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<EIOOJNIJIDC> OJHEAGKCOIG => CMGNECOGJLD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MIKPAJLPGAL IKNOKABDNFE
	{
		get
		{
			return KEPPMFCJNKB;
		}
		set
		{
			KEPPMFCJNKB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NLKLMHDHMPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LBDOBJNNCDE != null)
		{
			if (LBDOBJNNCDE == null)
			{
				NIKJMPBLDDE = new HHHLNCABPFA();
			}
			NIKJMPBLDDE.MergeFrom(FAGMGGJEEDO.NIKJMPBLDDE);
		}
		if (FAGMGGJEEDO.HPHLPDPNEDM != null)
		{
			if (HPHLPDPNEDM == null)
			{
				KGMPFCFBLMO = new MAGDFMNLPNB();
			}
			KGMPFCFBLMO.MergeFrom(FAGMGGJEEDO.KGMPFCFBLMO);
		}
		if (FAGMGGJEEDO.PEKGOGBMAMH != null)
		{
			if (PEKGOGBMAMH == null)
			{
				EOIDLFPPKGL = new KPKPBBCGINL();
			}
			EOIDLFPPKGL.MergeFrom(FAGMGGJEEDO.EOIDLFPPKGL);
		}
		if (FAGMGGJEEDO.NOOFFOOIIAM != null)
		{
			if (NOOFFOOIIAM == null)
			{
				PNKGFDJGJON = new OBJCMDFCGJH();
			}
			PNKGFDJGJON.MergeFrom(FAGMGGJEEDO.PNKGFDJGJON);
		}
		if (FAGMGGJEEDO.DAAILHHPCOB != null)
		{
			if (DAAILHHPCOB == null)
			{
				FNMCNMGKOCC = new JBILIPOCDND();
			}
			FNMCNMGKOCC.MergeFrom(FAGMGGJEEDO.FNMCNMGKOCC);
		}
		if (FAGMGGJEEDO.GKDBOAJJJEE != null)
		{
			if (GKDBOAJJJEE == null)
			{
				LGOHAHOBBLA = new MHEIKBCAMLJ();
			}
			LGOHAHOBBLA.MergeFrom(FAGMGGJEEDO.LGOHAHOBBLA);
		}
		JAJMAADJCNM.Add(FAGMGGJEEDO.JAJMAADJCNM);
		if (FAGMGGJEEDO.DECBHMNJLHC != null)
		{
			if (DECBHMNJLHC == null)
			{
				CPIEEJFFOJO = new FHIFAENBOCN();
			}
			CPIEEJFFOJO.MergeFrom(FAGMGGJEEDO.CPIEEJFFOJO);
		}
		if (FAGMGGJEEDO.DBKEKFOLBKL != null)
		{
			if (DBKEKFOLBKL == null)
			{
				KKEEBDMKNMM = new PHNHMKBMBGB();
			}
			KKEEBDMKNMM.MergeFrom(FAGMGGJEEDO.KKEEBDMKNMM);
		}
		CMGNECOGJLD.Add(FAGMGGJEEDO.CMGNECOGJLD);
		if (FAGMGGJEEDO.KEPPMFCJNKB != null)
		{
			if (KEPPMFCJNKB == null)
			{
				IKNOKABDNFE = new MIKPAJLPGAL();
			}
			IKNOKABDNFE.MergeFrom(FAGMGGJEEDO.IKNOKABDNFE);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLKLMHDHMPP Clone()
	{
		return new NLKLMHDHMPP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLKLMHDHMPP(NLKLMHDHMPP FAGMGGJEEDO)
		: this()
	{
		LBDOBJNNCDE = ((FAGMGGJEEDO.LBDOBJNNCDE != null) ? FAGMGGJEEDO.LBDOBJNNCDE.Clone() : null);
		HPHLPDPNEDM = ((FAGMGGJEEDO.HPHLPDPNEDM != null) ? FAGMGGJEEDO.HPHLPDPNEDM.Clone() : null);
		PEKGOGBMAMH = ((FAGMGGJEEDO.PEKGOGBMAMH != null) ? FAGMGGJEEDO.PEKGOGBMAMH.Clone() : null);
		NOOFFOOIIAM = ((FAGMGGJEEDO.NOOFFOOIIAM != null) ? FAGMGGJEEDO.NOOFFOOIIAM.Clone() : null);
		DAAILHHPCOB = ((FAGMGGJEEDO.DAAILHHPCOB != null) ? FAGMGGJEEDO.DAAILHHPCOB.Clone() : null);
		GKDBOAJJJEE = ((FAGMGGJEEDO.GKDBOAJJJEE != null) ? FAGMGGJEEDO.GKDBOAJJJEE.Clone() : null);
		JAJMAADJCNM = FAGMGGJEEDO.JAJMAADJCNM.Clone();
		DECBHMNJLHC = ((FAGMGGJEEDO.DECBHMNJLHC != null) ? FAGMGGJEEDO.DECBHMNJLHC.Clone() : null);
		DBKEKFOLBKL = ((FAGMGGJEEDO.DBKEKFOLBKL != null) ? FAGMGGJEEDO.DBKEKFOLBKL.Clone() : null);
		CMGNECOGJLD = FAGMGGJEEDO.CMGNECOGJLD.Clone();
		KEPPMFCJNKB = ((FAGMGGJEEDO.KEPPMFCJNKB != null) ? FAGMGGJEEDO.KEPPMFCJNKB.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NLKLMHDHMPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(NIKJMPBLDDE, FAGMGGJEEDO.NIKJMPBLDDE))
		{
			return false;
		}
		if (!object.Equals(KGMPFCFBLMO, FAGMGGJEEDO.KGMPFCFBLMO))
		{
			return false;
		}
		if (!object.Equals(EOIDLFPPKGL, FAGMGGJEEDO.EOIDLFPPKGL))
		{
			return false;
		}
		if (!object.Equals(PNKGFDJGJON, FAGMGGJEEDO.PNKGFDJGJON))
		{
			return false;
		}
		if (!object.Equals(FNMCNMGKOCC, FAGMGGJEEDO.FNMCNMGKOCC))
		{
			return false;
		}
		if (!object.Equals(LGOHAHOBBLA, FAGMGGJEEDO.LGOHAHOBBLA))
		{
			return false;
		}
		if (!OMKDHIICPAA.Equals(FAGMGGJEEDO.OMKDHIICPAA))
		{
			return false;
		}
		if (!object.Equals(CPIEEJFFOJO, FAGMGGJEEDO.CPIEEJFFOJO))
		{
			return false;
		}
		if (!object.Equals(KKEEBDMKNMM, FAGMGGJEEDO.KKEEBDMKNMM))
		{
			return false;
		}
		if (!CMGNECOGJLD.Equals(FAGMGGJEEDO.CMGNECOGJLD))
		{
			return false;
		}
		if (!object.Equals(IKNOKABDNFE, FAGMGGJEEDO.IKNOKABDNFE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LBDOBJNNCDE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NIKJMPBLDDE);
		}
		if (HPHLPDPNEDM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KGMPFCFBLMO);
		}
		if (PEKGOGBMAMH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EOIDLFPPKGL);
		}
		if (NOOFFOOIIAM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PNKGFDJGJON);
		}
		if (DAAILHHPCOB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FNMCNMGKOCC);
		}
		if (GKDBOAJJJEE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LGOHAHOBBLA);
		}
		num += JAJMAADJCNM.CalculateSize(IGJNNBEPIPP);
		if (DECBHMNJLHC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CPIEEJFFOJO);
		}
		if (DBKEKFOLBKL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KKEEBDMKNMM);
		}
		num += CMGNECOGJLD.CalculateSize(KOBMLKKBKGM);
		if (KEPPMFCJNKB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IKNOKABDNFE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLKLMHDHMPP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LBDOBJNNCDE != null)
		{
			num ^= NIKJMPBLDDE.GetHashCode();
		}
		if (HPHLPDPNEDM != null)
		{
			num ^= KGMPFCFBLMO.GetHashCode();
		}
		if (PEKGOGBMAMH != null)
		{
			num ^= EOIDLFPPKGL.GetHashCode();
		}
		if (NOOFFOOIIAM != null)
		{
			num ^= PNKGFDJGJON.GetHashCode();
		}
		if (DAAILHHPCOB != null)
		{
			num ^= FNMCNMGKOCC.GetHashCode();
		}
		if (GKDBOAJJJEE != null)
		{
			num ^= LGOHAHOBBLA.GetHashCode();
		}
		num ^= OMKDHIICPAA.GetHashCode();
		if (DECBHMNJLHC != null)
		{
			num ^= CPIEEJFFOJO.GetHashCode();
		}
		if (DBKEKFOLBKL != null)
		{
			num ^= KKEEBDMKNMM.GetHashCode();
		}
		num ^= CMGNECOGJLD.GetHashCode();
		if (KEPPMFCJNKB != null)
		{
			num ^= IKNOKABDNFE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLKLMHDHMPP()
	{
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
			case 10u:
				if (LBDOBJNNCDE == null)
				{
					NIKJMPBLDDE = new HHHLNCABPFA();
				}
				NJLELAOLJLP.ReadMessage(NIKJMPBLDDE);
				break;
			case 34u:
				if (HPHLPDPNEDM == null)
				{
					KGMPFCFBLMO = new MAGDFMNLPNB();
				}
				NJLELAOLJLP.ReadMessage(KGMPFCFBLMO);
				break;
			case 42u:
				if (PEKGOGBMAMH == null)
				{
					EOIDLFPPKGL = new KPKPBBCGINL();
				}
				NJLELAOLJLP.ReadMessage(EOIDLFPPKGL);
				break;
			case 50u:
				if (NOOFFOOIIAM == null)
				{
					PNKGFDJGJON = new OBJCMDFCGJH();
				}
				NJLELAOLJLP.ReadMessage(PNKGFDJGJON);
				break;
			case 58u:
				if (DAAILHHPCOB == null)
				{
					FNMCNMGKOCC = new JBILIPOCDND();
				}
				NJLELAOLJLP.ReadMessage(FNMCNMGKOCC);
				break;
			case 66u:
				if (GKDBOAJJJEE == null)
				{
					LGOHAHOBBLA = new MHEIKBCAMLJ();
				}
				NJLELAOLJLP.ReadMessage(LGOHAHOBBLA);
				break;
			case 74u:
				JAJMAADJCNM.AddEntriesFrom(ref NJLELAOLJLP, IGJNNBEPIPP);
				break;
			case 82u:
				if (DECBHMNJLHC == null)
				{
					CPIEEJFFOJO = new FHIFAENBOCN();
				}
				NJLELAOLJLP.ReadMessage(CPIEEJFFOJO);
				break;
			case 90u:
				if (DBKEKFOLBKL == null)
				{
					KKEEBDMKNMM = new PHNHMKBMBGB();
				}
				NJLELAOLJLP.ReadMessage(KKEEBDMKNMM);
				break;
			case 98u:
				CMGNECOGJLD.AddEntriesFrom(ref NJLELAOLJLP, KOBMLKKBKGM);
				break;
			case 106u:
				if (KEPPMFCJNKB == null)
				{
					IKNOKABDNFE = new MIKPAJLPGAL();
				}
				NJLELAOLJLP.ReadMessage(IKNOKABDNFE);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LBDOBJNNCDE != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(NIKJMPBLDDE);
		}
		if (HPHLPDPNEDM != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(KGMPFCFBLMO);
		}
		if (PEKGOGBMAMH != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(EOIDLFPPKGL);
		}
		if (NOOFFOOIIAM != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(PNKGFDJGJON);
		}
		if (DAAILHHPCOB != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(FNMCNMGKOCC);
		}
		if (GKDBOAJJJEE != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(LGOHAHOBBLA);
		}
		JAJMAADJCNM.WriteTo(ref PIDKCNDGKEF, IGJNNBEPIPP);
		if (DECBHMNJLHC != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(CPIEEJFFOJO);
		}
		if (DBKEKFOLBKL != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(KKEEBDMKNMM);
		}
		CMGNECOGJLD.WriteTo(ref PIDKCNDGKEF, KOBMLKKBKGM);
		if (KEPPMFCJNKB != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(IKNOKABDNFE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
