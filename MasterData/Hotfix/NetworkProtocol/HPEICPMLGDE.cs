using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HPEICPMLGDE : IMessage<HPEICPMLGDE>, IMessage, IEquatable<HPEICPMLGDE>, IDeepCloneable<HPEICPMLGDE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HPEICPMLGDE> MMNJJHHIGGP = new MessageParser<HPEICPMLGDE>(() => new HPEICPMLGDE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MMIOOCALNIF = 1;

	private LHLOIAGEOLL ALFEOMJDEJL;

	public const int JOLNGDMHPNB = 2;

	private static readonly MapField<uint, uint>.Codec INFKLIECCEK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> HBDLGPGFIIF = new MapField<uint, uint>();

	public const int HOACFIIJANL = 3;

	private uint IFDIDKAAOJG;

	public const int JHDGKFEMHEJ = 4;

	private bool IPNPMIGFKFD;

	public const int NKFAFMFLEEP = 5;

	private static readonly MapField<uint, uint>.Codec EGPLJCGILJC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> CKABFGPNHFF = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HPEICPMLGDE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(127);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LHLOIAGEOLL LJDLEPMJMDL
	{
		get
		{
			return ALFEOMJDEJL;
		}
		set
		{
			ALFEOMJDEJL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> LKBIHLPMBJG => HBDLGPGFIIF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MAAHNFPPCKM
	{
		get
		{
			return IFDIDKAAOJG;
		}
		set
		{
			IFDIDKAAOJG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool BBCJBCFDLPG
	{
		get
		{
			return IPNPMIGFKFD;
		}
		set
		{
			IPNPMIGFKFD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> OLGAJHEJIHC => CKABFGPNHFF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HPEICPMLGDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(LJDLEPMJMDL, FAGMGGJEEDO.LJDLEPMJMDL))
		{
			return false;
		}
		if (!LKBIHLPMBJG.Equals(FAGMGGJEEDO.LKBIHLPMBJG))
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		if (BBCJBCFDLPG != FAGMGGJEEDO.BBCJBCFDLPG)
		{
			return false;
		}
		if (!OLGAJHEJIHC.Equals(FAGMGGJEEDO.OLGAJHEJIHC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ALFEOMJDEJL != null)
		{
			num ^= LJDLEPMJMDL.GetHashCode();
		}
		num ^= LKBIHLPMBJG.GetHashCode();
		if (MAAHNFPPCKM != 0)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (BBCJBCFDLPG)
		{
			num ^= BBCJBCFDLPG.GetHashCode();
		}
		num ^= OLGAJHEJIHC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPEICPMLGDE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HPEICPMLGDE Clone()
	{
		return new HPEICPMLGDE(this);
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
				if (ALFEOMJDEJL == null)
				{
					LJDLEPMJMDL = new LHLOIAGEOLL();
				}
				NJLELAOLJLP.ReadMessage(LJDLEPMJMDL);
				break;
			case 18u:
				HBDLGPGFIIF.AddEntriesFrom(ref NJLELAOLJLP, INFKLIECCEK);
				break;
			case 24u:
				MAAHNFPPCKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BBCJBCFDLPG = NJLELAOLJLP.ReadBool();
				break;
			case 42u:
				CKABFGPNHFF.AddEntriesFrom(ref NJLELAOLJLP, EGPLJCGILJC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HPEICPMLGDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ALFEOMJDEJL != null)
		{
			if (ALFEOMJDEJL == null)
			{
				LJDLEPMJMDL = new LHLOIAGEOLL();
			}
			LJDLEPMJMDL.MergeFrom(FAGMGGJEEDO.LJDLEPMJMDL);
		}
		HBDLGPGFIIF.Add(FAGMGGJEEDO.HBDLGPGFIIF);
		if (FAGMGGJEEDO.MAAHNFPPCKM != 0)
		{
			MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
		}
		if (FAGMGGJEEDO.BBCJBCFDLPG)
		{
			BBCJBCFDLPG = FAGMGGJEEDO.BBCJBCFDLPG;
		}
		CKABFGPNHFF.Add(FAGMGGJEEDO.CKABFGPNHFF);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29210u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ALFEOMJDEJL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LJDLEPMJMDL);
		}
		num += HBDLGPGFIIF.CalculateSize(INFKLIECCEK);
		if (MAAHNFPPCKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAAHNFPPCKM);
		}
		if (BBCJBCFDLPG)
		{
			num += 2;
		}
		num += CKABFGPNHFF.CalculateSize(EGPLJCGILJC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ALFEOMJDEJL != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(LJDLEPMJMDL);
		}
		HBDLGPGFIIF.WriteTo(ref PIDKCNDGKEF, INFKLIECCEK);
		if (MAAHNFPPCKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MAAHNFPPCKM);
		}
		if (BBCJBCFDLPG)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(BBCJBCFDLPG);
		}
		CKABFGPNHFF.WriteTo(ref PIDKCNDGKEF, EGPLJCGILJC);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPEICPMLGDE(HPEICPMLGDE FAGMGGJEEDO)
		: this()
	{
		ALFEOMJDEJL = ((FAGMGGJEEDO.ALFEOMJDEJL != null) ? FAGMGGJEEDO.ALFEOMJDEJL.Clone() : null);
		HBDLGPGFIIF = FAGMGGJEEDO.HBDLGPGFIIF.Clone();
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		IPNPMIGFKFD = FAGMGGJEEDO.IPNPMIGFKFD;
		CKABFGPNHFF = FAGMGGJEEDO.CKABFGPNHFF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPEICPMLGDE()
	{
	}
}
