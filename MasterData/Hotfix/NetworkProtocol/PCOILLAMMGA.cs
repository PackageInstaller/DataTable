using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PCOILLAMMGA : IMessage<PCOILLAMMGA>, IMessage, IEquatable<PCOILLAMMGA>, IDeepCloneable<PCOILLAMMGA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PCOILLAMMGA> MMNJJHHIGGP = new MessageParser<PCOILLAMMGA>(() => new PCOILLAMMGA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int MCNDBJMKOHK = 9;

	private EGAHAJMOIEO OAKDMEFCGPN;

	public const int HKANJKAKOHF = 10;

	private uint GAEJEHKFFKP;

	public const int LJKKDAMJHLJ = 11;

	private uint APBFHBEPPOB;

	public const int DBEALHFOAMD = 12;

	private StageOther AEKNKJDKBNE;

	public const int HBOIJCGJOFL = 5;

	private static readonly FieldCodec<PGCEMCDNEJI> NGCEBLMGHOE = FieldCodec.ForMessage(42u, PGCEMCDNEJI.IDHIIDONIOL);

	private readonly RepeatedField<PGCEMCDNEJI> FAHOCHBDBDH = new RepeatedField<PGCEMCDNEJI>();

	public const int LNBJKKBABMK = 6;

	private static readonly FieldCodec<PGCEMCDNEJI> PDNPKPIHEJK = FieldCodec.ForMessage(50u, PGCEMCDNEJI.IDHIIDONIOL);

	private readonly RepeatedField<PGCEMCDNEJI> IPJPLPIKMHD = new RepeatedField<PGCEMCDNEJI>();

	public const int NAGJEAEKJCH = 7;

	private static readonly FieldCodec<PGCEMCDNEJI> LGNCMEGDEMB = FieldCodec.ForMessage(58u, PGCEMCDNEJI.IDHIIDONIOL);

	private readonly RepeatedField<PGCEMCDNEJI> OOJMMPIAPHL = new RepeatedField<PGCEMCDNEJI>();

	public const int GJEINLEGGCH = 8;

	private EMCBPBHKLKF LCMECKLNNCK;

	public const int KAABEHBNFBM = 13;

	private FGFAMDNEEPK MLACDNBDHJI;

	public const int LODPDPAGAEL = 15;

	private LBMCDLFGLAE HCDEEJNNPCL;

	public const int CFIKHIBCKCI = 16;

	private uint LOJNGGLGEEC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PCOILLAMMGA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(32);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EGAHAJMOIEO AKKIOHAPEMJ
	{
		get
		{
			return OAKDMEFCGPN;
		}
		set
		{
			OAKDMEFCGPN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AONPJCJAGLE
	{
		get
		{
			return GAEJEHKFFKP;
		}
		set
		{
			GAEJEHKFFKP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GMNPLHOACOL
	{
		get
		{
			return APBFHBEPPOB;
		}
		set
		{
			APBFHBEPPOB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageOther HANLLKICLBO
	{
		get
		{
			return AEKNKJDKBNE;
		}
		set
		{
			AEKNKJDKBNE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PGCEMCDNEJI> EOMELKALGDE => FAHOCHBDBDH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<PGCEMCDNEJI> HECEPHGNKBN => IPJPLPIKMHD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<PGCEMCDNEJI> ICEAAHMCNGM => OOJMMPIAPHL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EMCBPBHKLKF BGOBEEDFHOL
	{
		get
		{
			return LCMECKLNNCK;
		}
		set
		{
			LCMECKLNNCK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGFAMDNEEPK GGGKHFFLNAH
	{
		get
		{
			return MLACDNBDHJI;
		}
		set
		{
			MLACDNBDHJI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LBMCDLFGLAE JIFHNBIEFDF
	{
		get
		{
			return HCDEEJNNPCL;
		}
		set
		{
			HCDEEJNNPCL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NAEJIDJEDKH
	{
		get
		{
			return LOJNGGLGEEC;
		}
		set
		{
			LOJNGGLGEEC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 10311u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PCOILLAMMGA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PCOILLAMMGA(PCOILLAMMGA FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		OAKDMEFCGPN = FAGMGGJEEDO.OAKDMEFCGPN;
		GAEJEHKFFKP = FAGMGGJEEDO.GAEJEHKFFKP;
		APBFHBEPPOB = FAGMGGJEEDO.APBFHBEPPOB;
		AEKNKJDKBNE = ((FAGMGGJEEDO.AEKNKJDKBNE != null) ? FAGMGGJEEDO.AEKNKJDKBNE.Clone() : null);
		FAHOCHBDBDH = FAGMGGJEEDO.FAHOCHBDBDH.Clone();
		IPJPLPIKMHD = FAGMGGJEEDO.IPJPLPIKMHD.Clone();
		OOJMMPIAPHL = FAGMGGJEEDO.OOJMMPIAPHL.Clone();
		LCMECKLNNCK = ((FAGMGGJEEDO.LCMECKLNNCK != null) ? FAGMGGJEEDO.LCMECKLNNCK.Clone() : null);
		MLACDNBDHJI = ((FAGMGGJEEDO.MLACDNBDHJI != null) ? FAGMGGJEEDO.MLACDNBDHJI.Clone() : null);
		HCDEEJNNPCL = FAGMGGJEEDO.HCDEEJNNPCL;
		LOJNGGLGEEC = FAGMGGJEEDO.LOJNGGLGEEC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PCOILLAMMGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.AKKIOHAPEMJ != EGAHAJMOIEO.None)
		{
			AKKIOHAPEMJ = FAGMGGJEEDO.AKKIOHAPEMJ;
		}
		if (FAGMGGJEEDO.AONPJCJAGLE != 0)
		{
			AONPJCJAGLE = FAGMGGJEEDO.AONPJCJAGLE;
		}
		if (FAGMGGJEEDO.GMNPLHOACOL != 0)
		{
			GMNPLHOACOL = FAGMGGJEEDO.GMNPLHOACOL;
		}
		if (FAGMGGJEEDO.AEKNKJDKBNE != null)
		{
			if (AEKNKJDKBNE == null)
			{
				HANLLKICLBO = new StageOther();
			}
			HANLLKICLBO.MergeFrom(FAGMGGJEEDO.HANLLKICLBO);
		}
		FAHOCHBDBDH.Add(FAGMGGJEEDO.FAHOCHBDBDH);
		IPJPLPIKMHD.Add(FAGMGGJEEDO.IPJPLPIKMHD);
		OOJMMPIAPHL.Add(FAGMGGJEEDO.OOJMMPIAPHL);
		if (FAGMGGJEEDO.LCMECKLNNCK != null)
		{
			if (LCMECKLNNCK == null)
			{
				BGOBEEDFHOL = new EMCBPBHKLKF();
			}
			BGOBEEDFHOL.MergeFrom(FAGMGGJEEDO.BGOBEEDFHOL);
		}
		if (FAGMGGJEEDO.MLACDNBDHJI != null)
		{
			if (MLACDNBDHJI == null)
			{
				GGGKHFFLNAH = new FGFAMDNEEPK();
			}
			GGGKHFFLNAH.MergeFrom(FAGMGGJEEDO.GGGKHFFLNAH);
		}
		if (FAGMGGJEEDO.JIFHNBIEFDF != LBMCDLFGLAE.Win)
		{
			JIFHNBIEFDF = FAGMGGJEEDO.JIFHNBIEFDF;
		}
		if (FAGMGGJEEDO.NAEJIDJEDKH != 0)
		{
			NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PCOILLAMMGA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (AKKIOHAPEMJ != EGAHAJMOIEO.None)
		{
			num ^= AKKIOHAPEMJ.GetHashCode();
		}
		if (AONPJCJAGLE != 0)
		{
			num ^= AONPJCJAGLE.GetHashCode();
		}
		if (GMNPLHOACOL != 0)
		{
			num ^= GMNPLHOACOL.GetHashCode();
		}
		if (AEKNKJDKBNE != null)
		{
			num ^= HANLLKICLBO.GetHashCode();
		}
		num ^= FAHOCHBDBDH.GetHashCode();
		num ^= IPJPLPIKMHD.GetHashCode();
		num ^= OOJMMPIAPHL.GetHashCode();
		if (LCMECKLNNCK != null)
		{
			num ^= BGOBEEDFHOL.GetHashCode();
		}
		if (MLACDNBDHJI != null)
		{
			num ^= GGGKHFFLNAH.GetHashCode();
		}
		if (JIFHNBIEFDF != LBMCDLFGLAE.Win)
		{
			num ^= JIFHNBIEFDF.GetHashCode();
		}
		if (NAEJIDJEDKH != 0)
		{
			num ^= NAEJIDJEDKH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				FAHOCHBDBDH.AddEntriesFrom(ref NJLELAOLJLP, NGCEBLMGHOE);
				break;
			case 50u:
				IPJPLPIKMHD.AddEntriesFrom(ref NJLELAOLJLP, PDNPKPIHEJK);
				break;
			case 58u:
				OOJMMPIAPHL.AddEntriesFrom(ref NJLELAOLJLP, LGNCMEGDEMB);
				break;
			case 66u:
				if (LCMECKLNNCK == null)
				{
					BGOBEEDFHOL = new EMCBPBHKLKF();
				}
				NJLELAOLJLP.ReadMessage(BGOBEEDFHOL);
				break;
			case 72u:
				AKKIOHAPEMJ = (EGAHAJMOIEO)NJLELAOLJLP.ReadEnum();
				break;
			case 80u:
				AONPJCJAGLE = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				GMNPLHOACOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				if (AEKNKJDKBNE == null)
				{
					HANLLKICLBO = new StageOther();
				}
				NJLELAOLJLP.ReadMessage(HANLLKICLBO);
				break;
			case 106u:
				if (MLACDNBDHJI == null)
				{
					GGGKHFFLNAH = new FGFAMDNEEPK();
				}
				NJLELAOLJLP.ReadMessage(GGGKHFFLNAH);
				break;
			case 120u:
				JIFHNBIEFDF = (LBMCDLFGLAE)NJLELAOLJLP.ReadEnum();
				break;
			case 128u:
				NAEJIDJEDKH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PCOILLAMMGA Clone()
	{
		return new PCOILLAMMGA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PCOILLAMMGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (AKKIOHAPEMJ != FAGMGGJEEDO.AKKIOHAPEMJ)
		{
			return false;
		}
		if (AONPJCJAGLE != FAGMGGJEEDO.AONPJCJAGLE)
		{
			return false;
		}
		if (GMNPLHOACOL != FAGMGGJEEDO.GMNPLHOACOL)
		{
			return false;
		}
		if (!object.Equals(HANLLKICLBO, FAGMGGJEEDO.HANLLKICLBO))
		{
			return false;
		}
		if (!FAHOCHBDBDH.Equals(FAGMGGJEEDO.FAHOCHBDBDH))
		{
			return false;
		}
		if (!IPJPLPIKMHD.Equals(FAGMGGJEEDO.IPJPLPIKMHD))
		{
			return false;
		}
		if (!OOJMMPIAPHL.Equals(FAGMGGJEEDO.OOJMMPIAPHL))
		{
			return false;
		}
		if (!object.Equals(BGOBEEDFHOL, FAGMGGJEEDO.BGOBEEDFHOL))
		{
			return false;
		}
		if (!object.Equals(GGGKHFFLNAH, FAGMGGJEEDO.GGGKHFFLNAH))
		{
			return false;
		}
		if (JIFHNBIEFDF != FAGMGGJEEDO.JIFHNBIEFDF)
		{
			return false;
		}
		if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		FAHOCHBDBDH.WriteTo(ref PIDKCNDGKEF, NGCEBLMGHOE);
		IPJPLPIKMHD.WriteTo(ref PIDKCNDGKEF, PDNPKPIHEJK);
		OOJMMPIAPHL.WriteTo(ref PIDKCNDGKEF, LGNCMEGDEMB);
		if (LCMECKLNNCK != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(BGOBEEDFHOL);
		}
		if (AKKIOHAPEMJ != EGAHAJMOIEO.None)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteEnum((int)AKKIOHAPEMJ);
		}
		if (AONPJCJAGLE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(AONPJCJAGLE);
		}
		if (GMNPLHOACOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(GMNPLHOACOL);
		}
		if (AEKNKJDKBNE != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(HANLLKICLBO);
		}
		if (MLACDNBDHJI != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(GGGKHFFLNAH);
		}
		if (JIFHNBIEFDF != LBMCDLFGLAE.Win)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteEnum((int)JIFHNBIEFDF);
		}
		if (NAEJIDJEDKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(NAEJIDJEDKH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (AKKIOHAPEMJ != EGAHAJMOIEO.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AKKIOHAPEMJ);
		}
		if (AONPJCJAGLE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AONPJCJAGLE);
		}
		if (GMNPLHOACOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMNPLHOACOL);
		}
		if (AEKNKJDKBNE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HANLLKICLBO);
		}
		num += FAHOCHBDBDH.CalculateSize(NGCEBLMGHOE);
		num += IPJPLPIKMHD.CalculateSize(PDNPKPIHEJK);
		num += OOJMMPIAPHL.CalculateSize(LGNCMEGDEMB);
		if (LCMECKLNNCK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BGOBEEDFHOL);
		}
		if (MLACDNBDHJI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GGGKHFFLNAH);
		}
		if (JIFHNBIEFDF != LBMCDLFGLAE.Win)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JIFHNBIEFDF);
		}
		if (NAEJIDJEDKH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NAEJIDJEDKH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
