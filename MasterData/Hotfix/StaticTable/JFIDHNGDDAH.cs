using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JFIDHNGDDAH : FNJFJGIKAEC, IMessage<JFIDHNGDDAH>, IMessage, IEquatable<JFIDHNGDDAH>, IDeepCloneable<JFIDHNGDDAH>, OCKHJIPBLAO, IMMGBGDNGKH
{
	public enum ANDPHFCJFCL
	{
		Enemy = 1,
		Teammate
	}

	private static readonly MessageParser<JFIDHNGDDAH> MMNJJHHIGGP = new MessageParser<JFIDHNGDDAH>(() => new JFIDHNGDDAH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int DMNLHNDMPEE = 3;

	private static readonly FieldCodec<int> DJGOOFPGLGO = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> OBEHFIEPMOH = new RepeatedField<int>();

	public const int MHMKHLLBLAG = 4;

	private int BBFMEGMPIEK;

	public const int CKKJNFPOIEF = 5;

	private string DEMNKNDBLGH = "";

	public const int KNKFJLDGBFD = 6;

	private string FFNNDOPIAON = "";

	public const int FFEKICIOAAD = 7;

	private string FCHDDMIMMJL = "";

	public const int EEFHEJLNBCF = 8;

	private uint LMLLBLBBLMH;

	public const int KMHNIMGIKFF = 9;

	private string IHOMPNCPDDG = "";

	public const int CIBMDIGCJHP = 10;

	private int NNDNGPNDLOC;

	public const int HBBOAEAOOCK = 11;

	private int KJOOGKKDJIO;

	public const int PPDNJLBPKLD = 12;

	private uint OOGFCBCMEHD;

	private bool NGCMLDOJGDH;

	[CompilerGenerated]
	private readonly BOMJLJFMICM[] IHKFPKKFFPA__BackingField;

	private DKKCLPNLJGG NGDNEDIHLNP;

	[DebuggerNonUserCode]
	public static MessageParser<JFIDHNGDDAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleTransmitReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GCMPOAKJKEI => OBEHFIEPMOH;

	[DebuggerNonUserCode]
	public int KKGEHCPMFDC
	{
		get
		{
			return BBFMEGMPIEK;
		}
		set
		{
			BBFMEGMPIEK = value;
		}
	}

	[DebuggerNonUserCode]
	public string AMAINBNGKAK
	{
		get
		{
			return DEMNKNDBLGH;
		}
		set
		{
			DEMNKNDBLGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GOJFIJNGOMF
	{
		get
		{
			return FFNNDOPIAON;
		}
		set
		{
			FFNNDOPIAON = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EBKDHJHBNGH
	{
		get
		{
			return FCHDDMIMMJL;
		}
		set
		{
			FCHDDMIMMJL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BBCNCHNBAPG
	{
		get
		{
			return LMLLBLBBLMH;
		}
		set
		{
			LMLLBLBBLMH = value;
		}
	}

	[DebuggerNonUserCode]
	public string GGIBGHNPAFB
	{
		get
		{
			return IHOMPNCPDDG;
		}
		set
		{
			IHOMPNCPDDG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int DIDNDBCDLOF
	{
		get
		{
			return NNDNGPNDLOC;
		}
		set
		{
			NNDNGPNDLOC = value;
		}
	}

	[DebuggerNonUserCode]
	public int ACAGGMJBFCJ
	{
		get
		{
			return KJOOGKKDJIO;
		}
		set
		{
			KJOOGKKDJIO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PEFMPLOIPOC
	{
		get
		{
			return OOGFCBCMEHD;
		}
		set
		{
			OOGFCBCMEHD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<int> AKBCMAECIMG => GCMPOAKJKEI;

	public int IEELGIJIDAL => KKGEHCPMFDC;

	public string FJPEDDJOIPP => AMAINBNGKAK;

	public string IEDAMDAMBEH => GOJFIJNGOMF;

	public string GINPCFLPHKM => EBKDHJHBNGH;

	public uint FJMKOLJKGNO => BBCNCHNBAPG;

	public string PLHKGBKIHEK => GGIBGHNPAFB;

	public int CBADIOFPHKA => DIDNDBCDLOF;

	public int GJIIGKEAEAM => ACAGGMJBFCJ;

	public uint DNLOLEAEFGM => PEFMPLOIPOC;

	public BOMJLJFMICM[] JJJJFNFNCAI
	{
		[CompilerGenerated]
		get
		{
			return IHKFPKKFFPA__BackingField;
		}
	}

	public bool GEGBBEHOGAB => (IEELGIJIDAL & 1) != 0;

	public bool LIIKCLJGIPC => (IEELGIJIDAL & 2) != 0;

	public DKKCLPNLJGG MLGAODMLFIH
	{
		get
		{
			if (NGDNEDIHLNP == null)
			{
				NGDNEDIHLNP = DKKCLPNLJGG.CPHAJOBJLKL(AMAINBNGKAK);
			}
			return NGDNEDIHLNP;
		}
	}

	[DebuggerNonUserCode]
	public JFIDHNGDDAH()
	{
	}

	public void Init()
	{
		LKPKEOCIFAI.GJIEJHPBHKJ(JJJJFNFNCAI, PLHKGBKIHEK);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += OBEHFIEPMOH.CalculateSize(DJGOOFPGLGO);
		if (KKGEHCPMFDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KKGEHCPMFDC);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMAINBNGKAK);
		}
		if (GOJFIJNGOMF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GOJFIJNGOMF);
		}
		if (EBKDHJHBNGH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EBKDHJHBNGH);
		}
		if (BBCNCHNBAPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBCNCHNBAPG);
		}
		if (GGIBGHNPAFB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GGIBGHNPAFB);
		}
		if (DIDNDBCDLOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DIDNDBCDLOF);
		}
		if (ACAGGMJBFCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ACAGGMJBFCJ);
		}
		if (PEFMPLOIPOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEFMPLOIPOC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JFIDHNGDDAH Clone()
	{
		return new JFIDHNGDDAH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JFIDHNGDDAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			OBEHFIEPMOH.Add(FAGMGGJEEDO.OBEHFIEPMOH);
			if (FAGMGGJEEDO.KKGEHCPMFDC != 0)
			{
				KKGEHCPMFDC = FAGMGGJEEDO.KKGEHCPMFDC;
			}
			if (FAGMGGJEEDO.AMAINBNGKAK.Length != 0)
			{
				AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
			}
			if (FAGMGGJEEDO.GOJFIJNGOMF.Length != 0)
			{
				GOJFIJNGOMF = FAGMGGJEEDO.GOJFIJNGOMF;
			}
			if (FAGMGGJEEDO.EBKDHJHBNGH.Length != 0)
			{
				EBKDHJHBNGH = FAGMGGJEEDO.EBKDHJHBNGH;
			}
			if (FAGMGGJEEDO.BBCNCHNBAPG != 0)
			{
				BBCNCHNBAPG = FAGMGGJEEDO.BBCNCHNBAPG;
			}
			if (FAGMGGJEEDO.GGIBGHNPAFB.Length != 0)
			{
				GGIBGHNPAFB = FAGMGGJEEDO.GGIBGHNPAFB;
			}
			if (FAGMGGJEEDO.DIDNDBCDLOF != 0)
			{
				DIDNDBCDLOF = FAGMGGJEEDO.DIDNDBCDLOF;
			}
			if (FAGMGGJEEDO.ACAGGMJBFCJ != 0)
			{
				ACAGGMJBFCJ = FAGMGGJEEDO.ACAGGMJBFCJ;
			}
			if (FAGMGGJEEDO.PEFMPLOIPOC != 0)
			{
				PEFMPLOIPOC = FAGMGGJEEDO.PEFMPLOIPOC;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFIDHNGDDAH);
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				OBEHFIEPMOH.AddEntriesFrom(NJLELAOLJLP, DJGOOFPGLGO);
				break;
			case 32u:
				KKGEHCPMFDC = NJLELAOLJLP.ReadInt32();
				break;
			case 42u:
				AMAINBNGKAK = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				GOJFIJNGOMF = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				EBKDHJHBNGH = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				BBCNCHNBAPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				GGIBGHNPAFB = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				DIDNDBCDLOF = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				ACAGGMJBFCJ = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				PEFMPLOIPOC = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		OBEHFIEPMOH.WriteTo(PIDKCNDGKEF, DJGOOFPGLGO);
		if (KKGEHCPMFDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(KKGEHCPMFDC);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(AMAINBNGKAK);
		}
		if (GOJFIJNGOMF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GOJFIJNGOMF);
		}
		if (EBKDHJHBNGH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(EBKDHJHBNGH);
		}
		if (BBCNCHNBAPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BBCNCHNBAPG);
		}
		if (GGIBGHNPAFB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(GGIBGHNPAFB);
		}
		if (DIDNDBCDLOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(DIDNDBCDLOF);
		}
		if (ACAGGMJBFCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(ACAGGMJBFCJ);
		}
		if (PEFMPLOIPOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(PEFMPLOIPOC);
		}
	}

	[DebuggerNonUserCode]
	public JFIDHNGDDAH(JFIDHNGDDAH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		OBEHFIEPMOH = FAGMGGJEEDO.OBEHFIEPMOH.Clone();
		BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK;
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
		FFNNDOPIAON = FAGMGGJEEDO.FFNNDOPIAON;
		FCHDDMIMMJL = FAGMGGJEEDO.FCHDDMIMMJL;
		LMLLBLBBLMH = FAGMGGJEEDO.LMLLBLBBLMH;
		IHOMPNCPDDG = FAGMGGJEEDO.IHOMPNCPDDG;
		NNDNGPNDLOC = FAGMGGJEEDO.NNDNGPNDLOC;
		KJOOGKKDJIO = FAGMGGJEEDO.KJOOGKKDJIO;
		OOGFCBCMEHD = FAGMGGJEEDO.OOGFCBCMEHD;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(JFIDHNGDDAH FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!OBEHFIEPMOH.Equals(FAGMGGJEEDO.OBEHFIEPMOH))
		{
			return false;
		}
		if (KKGEHCPMFDC != FAGMGGJEEDO.KKGEHCPMFDC)
		{
			return false;
		}
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		if (GOJFIJNGOMF != FAGMGGJEEDO.GOJFIJNGOMF)
		{
			return false;
		}
		if (EBKDHJHBNGH != FAGMGGJEEDO.EBKDHJHBNGH)
		{
			return false;
		}
		if (BBCNCHNBAPG != FAGMGGJEEDO.BBCNCHNBAPG)
		{
			return false;
		}
		if (GGIBGHNPAFB != FAGMGGJEEDO.GGIBGHNPAFB)
		{
			return false;
		}
		if (DIDNDBCDLOF != FAGMGGJEEDO.DIDNDBCDLOF)
		{
			return false;
		}
		if (ACAGGMJBFCJ != FAGMGGJEEDO.ACAGGMJBFCJ)
		{
			return false;
		}
		if (PEFMPLOIPOC != FAGMGGJEEDO.PEFMPLOIPOC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= OBEHFIEPMOH.GetHashCode();
		if (KKGEHCPMFDC != 0)
		{
			num ^= KKGEHCPMFDC.GetHashCode();
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		if (GOJFIJNGOMF.Length != 0)
		{
			num ^= GOJFIJNGOMF.GetHashCode();
		}
		if (EBKDHJHBNGH.Length != 0)
		{
			num ^= EBKDHJHBNGH.GetHashCode();
		}
		if (BBCNCHNBAPG != 0)
		{
			num ^= BBCNCHNBAPG.GetHashCode();
		}
		if (GGIBGHNPAFB.Length != 0)
		{
			num ^= GGIBGHNPAFB.GetHashCode();
		}
		if (DIDNDBCDLOF != 0)
		{
			num ^= DIDNDBCDLOF.GetHashCode();
		}
		if (ACAGGMJBFCJ != 0)
		{
			num ^= ACAGGMJBFCJ.GetHashCode();
		}
		if (PEFMPLOIPOC != 0)
		{
			num ^= PEFMPLOIPOC.GetHashCode();
		}
		return num;
	}
}
