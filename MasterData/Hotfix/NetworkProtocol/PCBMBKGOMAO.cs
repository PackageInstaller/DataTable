using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PCBMBKGOMAO : IMessage<PCBMBKGOMAO>, IMessage, IEquatable<PCBMBKGOMAO>, IDeepCloneable<PCBMBKGOMAO>, IBufferMessage
{
	private static readonly MessageParser<PCBMBKGOMAO> MMNJJHHIGGP = new MessageParser<PCBMBKGOMAO>(() => new PCBMBKGOMAO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AKKEFFMBFKG = 1;

	private uint PPGIDNMIKCH;

	public const int MIEOHHEGMIH = 2;

	private long NAJBBPEDLOM;

	public const int EHGOONMNPLK = 3;

	private INMIOHIAHLM JGONLFGKABA;

	public const int EKJGPKJNHNK = 4;

	private long GIDFFFAAHIN;

	public const int GIMCMGBDADO = 5;

	private static readonly FieldCodec<CJHEBIFPAIF> JFDILEDIGHO = FieldCodec.ForMessage(42u, CJHEBIFPAIF.IDHIIDONIOL);

	private readonly RepeatedField<CJHEBIFPAIF> NAJGFJAGDGJ = new RepeatedField<CJHEBIFPAIF>();

	public const int BANNHEPKBCG = 7;

	private uint NFOFCJNMANE;

	public const int AIODJGAGFFF = 8;

	private static readonly FieldCodec<uint> IANOHNLEJIP = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> DFKCEDNOLIH = new RepeatedField<uint>();

	public const int FAOOEIOBGME = 17;

	private uint LJGFPHFLDDO;

	public const int LHJBCCHLLHB = 10;

	private int OABFILPBLDD;

	public const int CGFJNLJOGLE = 11;

	private int AFHEJLGIDKB;

	public const int PHIIKLAKEAI = 14;

	private uint AIAACPAMLNA;

	public const int EDACIBHIEPJ = 15;

	private uint MBGKLMICCGA;

	public const int IFPOPKIOLGK = 16;

	private bool INHFDOOGAAD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PCBMBKGOMAO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(22);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BLLGIOPEADJ
	{
		get
		{
			return PPGIDNMIKCH;
		}
		set
		{
			PPGIDNMIKCH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BJHIGAPDGBP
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
	[GeneratedCode("protoc", null)]
	public INMIOHIAHLM DEEHHMGDHMB
	{
		get
		{
			return JGONLFGKABA;
		}
		set
		{
			JGONLFGKABA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FMELAJJHIKJ
	{
		get
		{
			return GIDFFFAAHIN;
		}
		set
		{
			GIDFFFAAHIN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CJHEBIFPAIF> BEILDEGLDFI => NAJGFJAGDGJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ONCPBMPOKDG
	{
		get
		{
			return NFOFCJNMANE;
		}
		set
		{
			NFOFCJNMANE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CCMBFOHKBOK => DFKCEDNOLIH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JOHPHFFCBHP
	{
		get
		{
			return LJGFPHFLDDO;
		}
		set
		{
			LJGFPHFLDDO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ABJMHMEFHOE
	{
		get
		{
			return AFHEJLGIDKB;
		}
		set
		{
			AFHEJLGIDKB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PJMAGDIMLGE
	{
		get
		{
			return AIAACPAMLNA;
		}
		set
		{
			AIAACPAMLNA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BCGNDGLJCFK
	{
		get
		{
			return MBGKLMICCGA;
		}
		set
		{
			MBGKLMICCGA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LGIMDHHLABA
	{
		get
		{
			return INHFDOOGAAD;
		}
		set
		{
			INHFDOOGAAD = value;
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PCBMBKGOMAO(PCBMBKGOMAO FAGMGGJEEDO)
		: this()
	{
		PPGIDNMIKCH = FAGMGGJEEDO.PPGIDNMIKCH;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JGONLFGKABA = FAGMGGJEEDO.JGONLFGKABA;
		GIDFFFAAHIN = FAGMGGJEEDO.GIDFFFAAHIN;
		NAJGFJAGDGJ = FAGMGGJEEDO.NAJGFJAGDGJ.Clone();
		NFOFCJNMANE = FAGMGGJEEDO.NFOFCJNMANE;
		DFKCEDNOLIH = FAGMGGJEEDO.DFKCEDNOLIH.Clone();
		LJGFPHFLDDO = FAGMGGJEEDO.LJGFPHFLDDO;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		AFHEJLGIDKB = FAGMGGJEEDO.AFHEJLGIDKB;
		AIAACPAMLNA = FAGMGGJEEDO.AIAACPAMLNA;
		MBGKLMICCGA = FAGMGGJEEDO.MBGKLMICCGA;
		INHFDOOGAAD = FAGMGGJEEDO.INHFDOOGAAD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BLLGIOPEADJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLLGIOPEADJ);
		}
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BJHIGAPDGBP);
		}
		if (DEEHHMGDHMB != INMIOHIAHLM.Pve)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DEEHHMGDHMB);
		}
		if (FMELAJJHIKJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FMELAJJHIKJ);
		}
		num += NAJGFJAGDGJ.CalculateSize(JFDILEDIGHO);
		if (ONCPBMPOKDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ONCPBMPOKDG);
		}
		num += DFKCEDNOLIH.CalculateSize(IANOHNLEJIP);
		if (JOHPHFFCBHP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JOHPHFFCBHP);
		}
		if (BFNMHCFDELN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BFNMHCFDELN);
		}
		if (ABJMHMEFHOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ABJMHMEFHOE);
		}
		if (PJMAGDIMLGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PJMAGDIMLGE);
		}
		if (BCGNDGLJCFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCGNDGLJCFK);
		}
		if (LGIMDHHLABA)
		{
			num += 3;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PCBMBKGOMAO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PCBMBKGOMAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BLLGIOPEADJ != 0)
			{
				BLLGIOPEADJ = FAGMGGJEEDO.BLLGIOPEADJ;
			}
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DEEHHMGDHMB != INMIOHIAHLM.Pve)
			{
				DEEHHMGDHMB = FAGMGGJEEDO.DEEHHMGDHMB;
			}
			if (FAGMGGJEEDO.FMELAJJHIKJ != 0L)
			{
				FMELAJJHIKJ = FAGMGGJEEDO.FMELAJJHIKJ;
			}
			NAJGFJAGDGJ.Add(FAGMGGJEEDO.NAJGFJAGDGJ);
			if (FAGMGGJEEDO.ONCPBMPOKDG != 0)
			{
				ONCPBMPOKDG = FAGMGGJEEDO.ONCPBMPOKDG;
			}
			DFKCEDNOLIH.Add(FAGMGGJEEDO.DFKCEDNOLIH);
			if (FAGMGGJEEDO.JOHPHFFCBHP != 0)
			{
				JOHPHFFCBHP = FAGMGGJEEDO.JOHPHFFCBHP;
			}
			if (FAGMGGJEEDO.BFNMHCFDELN != 0)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			if (FAGMGGJEEDO.ABJMHMEFHOE != 0)
			{
				ABJMHMEFHOE = FAGMGGJEEDO.ABJMHMEFHOE;
			}
			if (FAGMGGJEEDO.PJMAGDIMLGE != 0)
			{
				PJMAGDIMLGE = FAGMGGJEEDO.PJMAGDIMLGE;
			}
			if (FAGMGGJEEDO.BCGNDGLJCFK != 0)
			{
				BCGNDGLJCFK = FAGMGGJEEDO.BCGNDGLJCFK;
			}
			if (FAGMGGJEEDO.LGIMDHHLABA)
			{
				LGIMDHHLABA = FAGMGGJEEDO.LGIMDHHLABA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PCBMBKGOMAO Clone()
	{
		return new PCBMBKGOMAO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PCBMBKGOMAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BLLGIOPEADJ != FAGMGGJEEDO.BLLGIOPEADJ)
		{
			return false;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (DEEHHMGDHMB != FAGMGGJEEDO.DEEHHMGDHMB)
		{
			return false;
		}
		if (FMELAJJHIKJ != FAGMGGJEEDO.FMELAJJHIKJ)
		{
			return false;
		}
		if (!NAJGFJAGDGJ.Equals(FAGMGGJEEDO.NAJGFJAGDGJ))
		{
			return false;
		}
		if (ONCPBMPOKDG != FAGMGGJEEDO.ONCPBMPOKDG)
		{
			return false;
		}
		if (!DFKCEDNOLIH.Equals(FAGMGGJEEDO.DFKCEDNOLIH))
		{
			return false;
		}
		if (JOHPHFFCBHP != FAGMGGJEEDO.JOHPHFFCBHP)
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (ABJMHMEFHOE != FAGMGGJEEDO.ABJMHMEFHOE)
		{
			return false;
		}
		if (PJMAGDIMLGE != FAGMGGJEEDO.PJMAGDIMLGE)
		{
			return false;
		}
		if (BCGNDGLJCFK != FAGMGGJEEDO.BCGNDGLJCFK)
		{
			return false;
		}
		if (LGIMDHHLABA != FAGMGGJEEDO.LGIMDHHLABA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BLLGIOPEADJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BLLGIOPEADJ);
		}
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(BJHIGAPDGBP);
		}
		if (DEEHHMGDHMB != INMIOHIAHLM.Pve)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)DEEHHMGDHMB);
		}
		if (FMELAJJHIKJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(FMELAJJHIKJ);
		}
		NAJGFJAGDGJ.WriteTo(ref PIDKCNDGKEF, JFDILEDIGHO);
		if (ONCPBMPOKDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ONCPBMPOKDG);
		}
		DFKCEDNOLIH.WriteTo(ref PIDKCNDGKEF, IANOHNLEJIP);
		if (BFNMHCFDELN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(BFNMHCFDELN);
		}
		if (ABJMHMEFHOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(ABJMHMEFHOE);
		}
		if (PJMAGDIMLGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(PJMAGDIMLGE);
		}
		if (BCGNDGLJCFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(BCGNDGLJCFK);
		}
		if (LGIMDHHLABA)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteBool(LGIMDHHLABA);
		}
		if (JOHPHFFCBHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(JOHPHFFCBHP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BLLGIOPEADJ != 0)
		{
			num ^= BLLGIOPEADJ.GetHashCode();
		}
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DEEHHMGDHMB != INMIOHIAHLM.Pve)
		{
			num ^= DEEHHMGDHMB.GetHashCode();
		}
		if (FMELAJJHIKJ != 0L)
		{
			num ^= FMELAJJHIKJ.GetHashCode();
		}
		num ^= NAJGFJAGDGJ.GetHashCode();
		if (ONCPBMPOKDG != 0)
		{
			num ^= ONCPBMPOKDG.GetHashCode();
		}
		num ^= DFKCEDNOLIH.GetHashCode();
		if (JOHPHFFCBHP != 0)
		{
			num ^= JOHPHFFCBHP.GetHashCode();
		}
		if (BFNMHCFDELN != 0)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (ABJMHMEFHOE != 0)
		{
			num ^= ABJMHMEFHOE.GetHashCode();
		}
		if (PJMAGDIMLGE != 0)
		{
			num ^= PJMAGDIMLGE.GetHashCode();
		}
		if (BCGNDGLJCFK != 0)
		{
			num ^= BCGNDGLJCFK.GetHashCode();
		}
		if (LGIMDHHLABA)
		{
			num ^= LGIMDHHLABA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PCBMBKGOMAO);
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
				BLLGIOPEADJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				DEEHHMGDHMB = (INMIOHIAHLM)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				FMELAJJHIKJ = NJLELAOLJLP.ReadInt64();
				break;
			case 42u:
				NAJGFJAGDGJ.AddEntriesFrom(ref NJLELAOLJLP, JFDILEDIGHO);
				break;
			case 56u:
				ONCPBMPOKDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				DFKCEDNOLIH.AddEntriesFrom(ref NJLELAOLJLP, IANOHNLEJIP);
				break;
			case 80u:
				BFNMHCFDELN = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				ABJMHMEFHOE = NJLELAOLJLP.ReadInt32();
				break;
			case 112u:
				PJMAGDIMLGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				BCGNDGLJCFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				LGIMDHHLABA = NJLELAOLJLP.ReadBool();
				break;
			case 136u:
				JOHPHFFCBHP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
