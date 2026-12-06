using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EEPOMNDIFLL : IMessage<EEPOMNDIFLL>, IMessage, IEquatable<EEPOMNDIFLL>, IDeepCloneable<EEPOMNDIFLL>, IBufferMessage
{
	private static readonly MessageParser<EEPOMNDIFLL> MMNJJHHIGGP = new MessageParser<EEPOMNDIFLL>(() => new EEPOMNDIFLL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int KFFMBDJNKKP = 2;

	private uint EACCAJKCJAG;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int MGOBGABJPAH = 4;

	private uint ECDFHGINCPC;

	public const int CGJDLECFNMG = 5;

	private long JAJJDGPKCFK;

	public const int KDLLBIIFKEC = 9;

	private static readonly FieldCodec<uint> KJPMOCAGAAE = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> OPIIMLCPDJH = new RepeatedField<uint>();

	public const int JNCMKOEFAHA = 10;

	private static readonly FieldCodec<uint> FLPJGNFPCPL = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> PMIKHPJFPHG = new RepeatedField<uint>();

	public const int BKPKBAJKEBJ = 11;

	private static readonly FieldCodec<uint> AMEPPDPKJGK = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> CDENKKJICPH = new RepeatedField<uint>();

	public const int KKJGICIJFBH = 12;

	private static readonly FieldCodec<uint> EKIJEFJENLA = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> KEMACHENKHI = new RepeatedField<uint>();

	public const int KIAKMIKCHMP = 13;

	private static readonly FieldCodec<uint> GNPHABDLGPE = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> JNCEDCCPGCI = new RepeatedField<uint>();

	public const int DLGLBLBPFNP = 15;

	private uint HLOHLCDGMDN;

	public const int OLFJFEPIEDJ = 16;

	private static readonly FieldCodec<FBGCLIOMHED> KMHKJILKGAG = FieldCodec.ForMessage(130u, FBGCLIOMHED.IDHIIDONIOL);

	private readonly RepeatedField<FBGCLIOMHED> ACJEFEGGNED = new RepeatedField<FBGCLIOMHED>();

	public const int BOLIIJGLOBE = 17;

	private static readonly FieldCodec<uint> DJOJHOBEDDH = FieldCodec.ForUInt32(138u);

	private readonly RepeatedField<uint> DGCCAKFDIIN = new RepeatedField<uint>();

	public const int HCOHDKJEGLB = 18;

	private uint KDMHOCADNGI;

	public const int NJBGOKOOLHL = 19;

	private bool LFOFPFNAJCP;

	public const int AKOHPBIMGBI = 20;

	private long HEGGMIAFPMB;

	public const int AIEOAICIPCG = 21;

	private uint IHOIGNDBDLI;

	public const int DGJAKHFDKCH = 22;

	private static readonly FieldCodec<uint> AKMCCBFCACM = FieldCodec.ForUInt32(178u);

	private readonly RepeatedField<uint> AGLEFKFJLEL = new RepeatedField<uint>();

	public const int DMENMMKBHEJ = 23;

	private uint GHPAGGNHGME;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EEPOMNDIFLL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[GeneratedCode("protoc", null)]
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
	[GeneratedCode("protoc", null)]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LMFMNLLOOPJ
	{
		get
		{
			return JAJJDGPKCFK;
		}
		set
		{
			JAJJDGPKCFK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MHBLLJFFIAP => OPIIMLCPDJH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> LDDMGHHIEPM => PMIKHPJFPHG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> AFCJNMJPIJP => CDENKKJICPH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> EOKNMNJNLHK => KEMACHENKHI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> BDAAMKBLNPL => JNCEDCCPGCI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FBGCLIOMHED> AIHNOHMJAKL => ACJEFEGGNED;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IEOHIKGAEDG => DGCCAKFDIIN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HHPLEHHLHJN
	{
		get
		{
			return KDMHOCADNGI;
		}
		set
		{
			KDMHOCADNGI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CFEHACEFBBE
	{
		get
		{
			return LFOFPFNAJCP;
		}
		set
		{
			LFOFPFNAJCP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long LFCAABDMJFE
	{
		get
		{
			return HEGGMIAFPMB;
		}
		set
		{
			HEGGMIAFPMB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LDEGNFOOOEG
	{
		get
		{
			return IHOIGNDBDLI;
		}
		set
		{
			IHOIGNDBDLI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> KJDBDFMIKFD => AGLEFKFJLEL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GOLIPCFPFGL
	{
		get
		{
			return GHPAGGNHGME;
		}
		set
		{
			GHPAGGNHGME = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EEPOMNDIFLL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EEPOMNDIFLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			if (FAGMGGJEEDO.LMFMNLLOOPJ != 0L)
			{
				LMFMNLLOOPJ = FAGMGGJEEDO.LMFMNLLOOPJ;
			}
			OPIIMLCPDJH.Add(FAGMGGJEEDO.OPIIMLCPDJH);
			PMIKHPJFPHG.Add(FAGMGGJEEDO.PMIKHPJFPHG);
			CDENKKJICPH.Add(FAGMGGJEEDO.CDENKKJICPH);
			KEMACHENKHI.Add(FAGMGGJEEDO.KEMACHENKHI);
			JNCEDCCPGCI.Add(FAGMGGJEEDO.JNCEDCCPGCI);
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			ACJEFEGGNED.Add(FAGMGGJEEDO.ACJEFEGGNED);
			DGCCAKFDIIN.Add(FAGMGGJEEDO.DGCCAKFDIIN);
			if (FAGMGGJEEDO.HHPLEHHLHJN != 0)
			{
				HHPLEHHLHJN = FAGMGGJEEDO.HHPLEHHLHJN;
			}
			if (FAGMGGJEEDO.CFEHACEFBBE)
			{
				CFEHACEFBBE = FAGMGGJEEDO.CFEHACEFBBE;
			}
			if (FAGMGGJEEDO.LFCAABDMJFE != 0L)
			{
				LFCAABDMJFE = FAGMGGJEEDO.LFCAABDMJFE;
			}
			if (FAGMGGJEEDO.LDEGNFOOOEG != 0)
			{
				LDEGNFOOOEG = FAGMGGJEEDO.LDEGNFOOOEG;
			}
			AGLEFKFJLEL.Add(FAGMGGJEEDO.AGLEFKFJLEL);
			if (FAGMGGJEEDO.GOLIPCFPFGL != 0)
			{
				GOLIPCFPFGL = FAGMGGJEEDO.GOLIPCFPFGL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LMFMNLLOOPJ = NJLELAOLJLP.ReadInt64();
				break;
			case 72u:
			case 74u:
				OPIIMLCPDJH.AddEntriesFrom(ref NJLELAOLJLP, KJPMOCAGAAE);
				break;
			case 80u:
			case 82u:
				PMIKHPJFPHG.AddEntriesFrom(ref NJLELAOLJLP, FLPJGNFPCPL);
				break;
			case 88u:
			case 90u:
				CDENKKJICPH.AddEntriesFrom(ref NJLELAOLJLP, AMEPPDPKJGK);
				break;
			case 96u:
			case 98u:
				KEMACHENKHI.AddEntriesFrom(ref NJLELAOLJLP, EKIJEFJENLA);
				break;
			case 104u:
			case 106u:
				JNCEDCCPGCI.AddEntriesFrom(ref NJLELAOLJLP, GNPHABDLGPE);
				break;
			case 120u:
				MMDABBJGEAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 130u:
				ACJEFEGGNED.AddEntriesFrom(ref NJLELAOLJLP, KMHKJILKGAG);
				break;
			case 136u:
			case 138u:
				DGCCAKFDIIN.AddEntriesFrom(ref NJLELAOLJLP, DJOJHOBEDDH);
				break;
			case 144u:
				HHPLEHHLHJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				CFEHACEFBBE = NJLELAOLJLP.ReadBool();
				break;
			case 160u:
				LFCAABDMJFE = NJLELAOLJLP.ReadInt64();
				break;
			case 168u:
				LDEGNFOOOEG = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
			case 178u:
				AGLEFKFJLEL.AddEntriesFrom(ref NJLELAOLJLP, AKMCCBFCACM);
				break;
			case 184u:
				GOLIPCFPFGL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EEPOMNDIFLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (LMFMNLLOOPJ != FAGMGGJEEDO.LMFMNLLOOPJ)
		{
			return false;
		}
		if (!OPIIMLCPDJH.Equals(FAGMGGJEEDO.OPIIMLCPDJH))
		{
			return false;
		}
		if (!PMIKHPJFPHG.Equals(FAGMGGJEEDO.PMIKHPJFPHG))
		{
			return false;
		}
		if (!CDENKKJICPH.Equals(FAGMGGJEEDO.CDENKKJICPH))
		{
			return false;
		}
		if (!KEMACHENKHI.Equals(FAGMGGJEEDO.KEMACHENKHI))
		{
			return false;
		}
		if (!JNCEDCCPGCI.Equals(FAGMGGJEEDO.JNCEDCCPGCI))
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (!ACJEFEGGNED.Equals(FAGMGGJEEDO.ACJEFEGGNED))
		{
			return false;
		}
		if (!DGCCAKFDIIN.Equals(FAGMGGJEEDO.DGCCAKFDIIN))
		{
			return false;
		}
		if (HHPLEHHLHJN != FAGMGGJEEDO.HHPLEHHLHJN)
		{
			return false;
		}
		if (CFEHACEFBBE != FAGMGGJEEDO.CFEHACEFBBE)
		{
			return false;
		}
		if (LFCAABDMJFE != FAGMGGJEEDO.LFCAABDMJFE)
		{
			return false;
		}
		if (LDEGNFOOOEG != FAGMGGJEEDO.LDEGNFOOOEG)
		{
			return false;
		}
		if (!AGLEFKFJLEL.Equals(FAGMGGJEEDO.AGLEFKFJLEL))
		{
			return false;
		}
		if (GOLIPCFPFGL != FAGMGGJEEDO.GOLIPCFPFGL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (LMFMNLLOOPJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(LMFMNLLOOPJ);
		}
		OPIIMLCPDJH.WriteTo(ref PIDKCNDGKEF, KJPMOCAGAAE);
		PMIKHPJFPHG.WriteTo(ref PIDKCNDGKEF, FLPJGNFPCPL);
		CDENKKJICPH.WriteTo(ref PIDKCNDGKEF, AMEPPDPKJGK);
		KEMACHENKHI.WriteTo(ref PIDKCNDGKEF, EKIJEFJENLA);
		JNCEDCCPGCI.WriteTo(ref PIDKCNDGKEF, GNPHABDLGPE);
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(MMDABBJGEAC);
		}
		ACJEFEGGNED.WriteTo(ref PIDKCNDGKEF, KMHKJILKGAG);
		DGCCAKFDIIN.WriteTo(ref PIDKCNDGKEF, DJOJHOBEDDH);
		if (HHPLEHHLHJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(HHPLEHHLHJN);
		}
		if (CFEHACEFBBE)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteBool(CFEHACEFBBE);
		}
		if (LFCAABDMJFE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteInt64(LFCAABDMJFE);
		}
		if (LDEGNFOOOEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(LDEGNFOOOEG);
		}
		AGLEFKFJLEL.WriteTo(ref PIDKCNDGKEF, AKMCCBFCACM);
		if (GOLIPCFPFGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(GOLIPCFPFGL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (LMFMNLLOOPJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LMFMNLLOOPJ);
		}
		num += OPIIMLCPDJH.CalculateSize(KJPMOCAGAAE);
		num += PMIKHPJFPHG.CalculateSize(FLPJGNFPCPL);
		num += CDENKKJICPH.CalculateSize(AMEPPDPKJGK);
		num += KEMACHENKHI.CalculateSize(EKIJEFJENLA);
		num += JNCEDCCPGCI.CalculateSize(GNPHABDLGPE);
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMDABBJGEAC);
		}
		num += ACJEFEGGNED.CalculateSize(KMHKJILKGAG);
		num += DGCCAKFDIIN.CalculateSize(DJOJHOBEDDH);
		if (HHPLEHHLHJN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HHPLEHHLHJN);
		}
		if (CFEHACEFBBE)
		{
			num += 3;
		}
		if (LFCAABDMJFE != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LFCAABDMJFE);
		}
		if (LDEGNFOOOEG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LDEGNFOOOEG);
		}
		num += AGLEFKFJLEL.CalculateSize(AKMCCBFCACM);
		if (GOLIPCFPFGL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GOLIPCFPFGL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EEPOMNDIFLL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EEPOMNDIFLL Clone()
	{
		return new EEPOMNDIFLL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (LMFMNLLOOPJ != 0L)
		{
			num ^= LMFMNLLOOPJ.GetHashCode();
		}
		num ^= OPIIMLCPDJH.GetHashCode();
		num ^= PMIKHPJFPHG.GetHashCode();
		num ^= CDENKKJICPH.GetHashCode();
		num ^= KEMACHENKHI.GetHashCode();
		num ^= JNCEDCCPGCI.GetHashCode();
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		num ^= ACJEFEGGNED.GetHashCode();
		num ^= DGCCAKFDIIN.GetHashCode();
		if (HHPLEHHLHJN != 0)
		{
			num ^= HHPLEHHLHJN.GetHashCode();
		}
		if (CFEHACEFBBE)
		{
			num ^= CFEHACEFBBE.GetHashCode();
		}
		if (LFCAABDMJFE != 0L)
		{
			num ^= LFCAABDMJFE.GetHashCode();
		}
		if (LDEGNFOOOEG != 0)
		{
			num ^= LDEGNFOOOEG.GetHashCode();
		}
		num ^= AGLEFKFJLEL.GetHashCode();
		if (GOLIPCFPFGL != 0)
		{
			num ^= GOLIPCFPFGL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EEPOMNDIFLL(EEPOMNDIFLL FAGMGGJEEDO)
		: this()
	{
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		JAJJDGPKCFK = FAGMGGJEEDO.JAJJDGPKCFK;
		OPIIMLCPDJH = FAGMGGJEEDO.OPIIMLCPDJH.Clone();
		PMIKHPJFPHG = FAGMGGJEEDO.PMIKHPJFPHG.Clone();
		CDENKKJICPH = FAGMGGJEEDO.CDENKKJICPH.Clone();
		KEMACHENKHI = FAGMGGJEEDO.KEMACHENKHI.Clone();
		JNCEDCCPGCI = FAGMGGJEEDO.JNCEDCCPGCI.Clone();
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		ACJEFEGGNED = FAGMGGJEEDO.ACJEFEGGNED.Clone();
		DGCCAKFDIIN = FAGMGGJEEDO.DGCCAKFDIIN.Clone();
		KDMHOCADNGI = FAGMGGJEEDO.KDMHOCADNGI;
		LFOFPFNAJCP = FAGMGGJEEDO.LFOFPFNAJCP;
		HEGGMIAFPMB = FAGMGGJEEDO.HEGGMIAFPMB;
		IHOIGNDBDLI = FAGMGGJEEDO.IHOIGNDBDLI;
		AGLEFKFJLEL = FAGMGGJEEDO.AGLEFKFJLEL.Clone();
		GHPAGGNHGME = FAGMGGJEEDO.GHPAGGNHGME;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
