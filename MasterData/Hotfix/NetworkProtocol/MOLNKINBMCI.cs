using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MOLNKINBMCI : IMessage<MOLNKINBMCI>, IMessage, IEquatable<MOLNKINBMCI>, IDeepCloneable<MOLNKINBMCI>, IBufferMessage
{
	private static readonly MessageParser<MOLNKINBMCI> MMNJJHHIGGP = new MessageParser<MOLNKINBMCI>(() => new MOLNKINBMCI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KEOIKNKOFNC = 1;

	private ulong FNPMLEMHJGL;

	public const int ENGEFBLEPOA = 2;

	private uint GGFMOJOJDPO;

	public const int LGJGEALGIBK = 3;

	private uint JCGGNJMJEHE;

	public const int BCAGMBNHOFL = 4;

	private uint ELBJDDJNDPJ;

	public const int LKLGFFBMGNN = 5;

	private uint BLBHJKJBAKM;

	public const int PDCMFOGFFMG = 6;

	private long FCJGJEGHJEF;

	public const int PAIMCPPOHAI = 7;

	private ulong BCMPLBCHPBF;

	public const int OLFJFEPIEDJ = 8;

	private static readonly FieldCodec<OLDBDCEEIDB> KMHKJILKGAG = FieldCodec.ForMessage(66u, OLDBDCEEIDB.IDHIIDONIOL);

	private readonly RepeatedField<OLDBDCEEIDB> ACJEFEGGNED = new RepeatedField<OLDBDCEEIDB>();

	public const int MGFBHAMEFGN = 9;

	private uint JFNCNLLOBAA;

	public const int NMKFFPANJED = 10;

	private uint PGGFODNCOAD;

	public const int DOBONPOHPKE = 11;

	private long OLGEKMIJDJJ;

	public const int HEMKJHOEEHB = 12;

	private static readonly FieldCodec<uint> INBOLBKADMG = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> PKAKCOLHKHI = new RepeatedField<uint>();

	public const int IBJKJIOECAF = 13;

	private static readonly FieldCodec<uint> EPLKAEJFEBG = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> CKGOKHCINOG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MOLNKINBMCI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IEPCHPLIGJL
	{
		get
		{
			return FNPMLEMHJGL;
		}
		set
		{
			FNPMLEMHJGL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MFLABPHCKND
	{
		get
		{
			return GGFMOJOJDPO;
		}
		set
		{
			GGFMOJOJDPO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HMLOCELPAKD
	{
		get
		{
			return ELBJDDJNDPJ;
		}
		set
		{
			ELBJDDJNDPJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AMOOGBFOCCJ
	{
		get
		{
			return BLBHJKJBAKM;
		}
		set
		{
			BLBHJKJBAKM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long KBHCBAHHAOO
	{
		get
		{
			return FCJGJEGHJEF;
		}
		set
		{
			FCJGJEGHJEF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public RepeatedField<OLDBDCEEIDB> AIHNOHMJAKL => ACJEFEGGNED;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JNOOCBHKNPD
	{
		get
		{
			return PGGFODNCOAD;
		}
		set
		{
			PGGFODNCOAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FLIHNEFIFAA => PKAKCOLHKHI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PJOFGPJCPND => CKGOKHCINOG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IEPCHPLIGJL != 0L)
		{
			num ^= IEPCHPLIGJL.GetHashCode();
		}
		if (MFLABPHCKND != 0)
		{
			num ^= MFLABPHCKND.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (HMLOCELPAKD != 0)
		{
			num ^= HMLOCELPAKD.GetHashCode();
		}
		if (AMOOGBFOCCJ != 0)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		if (KBHCBAHHAOO != 0L)
		{
			num ^= KBHCBAHHAOO.GetHashCode();
		}
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		num ^= ACJEFEGGNED.GetHashCode();
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (JNOOCBHKNPD != 0)
		{
			num ^= JNOOCBHKNPD.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		num ^= PKAKCOLHKHI.GetHashCode();
		num ^= CKGOKHCINOG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IEPCHPLIGJL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(IEPCHPLIGJL);
		}
		if (MFLABPHCKND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MFLABPHCKND);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (HMLOCELPAKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HMLOCELPAKD);
		}
		if (AMOOGBFOCCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AMOOGBFOCCJ);
		}
		if (KBHCBAHHAOO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(KBHCBAHHAOO);
		}
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		ACJEFEGGNED.WriteTo(ref PIDKCNDGKEF, KMHKJILKGAG);
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		if (JNOOCBHKNPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JNOOCBHKNPD);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		PKAKCOLHKHI.WriteTo(ref PIDKCNDGKEF, INBOLBKADMG);
		CKGOKHCINOG.WriteTo(ref PIDKCNDGKEF, EPLKAEJFEBG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				IEPCHPLIGJL = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				MFLABPHCKND = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HMLOCELPAKD = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				AMOOGBFOCCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KBHCBAHHAOO = NJLELAOLJLP.ReadInt64();
				break;
			case 56u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 66u:
				ACJEFEGGNED.AddEntriesFrom(ref NJLELAOLJLP, KMHKJILKGAG);
				break;
			case 72u:
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				JNOOCBHKNPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 96u:
			case 98u:
				PKAKCOLHKHI.AddEntriesFrom(ref NJLELAOLJLP, INBOLBKADMG);
				break;
			case 104u:
			case 106u:
				CKGOKHCINOG.AddEntriesFrom(ref NJLELAOLJLP, EPLKAEJFEBG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MOLNKINBMCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IEPCHPLIGJL != FAGMGGJEEDO.IEPCHPLIGJL)
		{
			return false;
		}
		if (MFLABPHCKND != FAGMGGJEEDO.MFLABPHCKND)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (HMLOCELPAKD != FAGMGGJEEDO.HMLOCELPAKD)
		{
			return false;
		}
		if (AMOOGBFOCCJ != FAGMGGJEEDO.AMOOGBFOCCJ)
		{
			return false;
		}
		if (KBHCBAHHAOO != FAGMGGJEEDO.KBHCBAHHAOO)
		{
			return false;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (!ACJEFEGGNED.Equals(FAGMGGJEEDO.ACJEFEGGNED))
		{
			return false;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (JNOOCBHKNPD != FAGMGGJEEDO.JNOOCBHKNPD)
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (!PKAKCOLHKHI.Equals(FAGMGGJEEDO.PKAKCOLHKHI))
		{
			return false;
		}
		if (!CKGOKHCINOG.Equals(FAGMGGJEEDO.CKGOKHCINOG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MOLNKINBMCI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MOLNKINBMCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IEPCHPLIGJL != 0L)
			{
				IEPCHPLIGJL = FAGMGGJEEDO.IEPCHPLIGJL;
			}
			if (FAGMGGJEEDO.MFLABPHCKND != 0)
			{
				MFLABPHCKND = FAGMGGJEEDO.MFLABPHCKND;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.HMLOCELPAKD != 0)
			{
				HMLOCELPAKD = FAGMGGJEEDO.HMLOCELPAKD;
			}
			if (FAGMGGJEEDO.AMOOGBFOCCJ != 0)
			{
				AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ;
			}
			if (FAGMGGJEEDO.KBHCBAHHAOO != 0L)
			{
				KBHCBAHHAOO = FAGMGGJEEDO.KBHCBAHHAOO;
			}
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			ACJEFEGGNED.Add(FAGMGGJEEDO.ACJEFEGGNED);
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			if (FAGMGGJEEDO.JNOOCBHKNPD != 0)
			{
				JNOOCBHKNPD = FAGMGGJEEDO.JNOOCBHKNPD;
			}
			if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
			{
				OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
			}
			PKAKCOLHKHI.Add(FAGMGGJEEDO.PKAKCOLHKHI);
			CKGOKHCINOG.Add(FAGMGGJEEDO.CKGOKHCINOG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MOLNKINBMCI(MOLNKINBMCI FAGMGGJEEDO)
		: this()
	{
		FNPMLEMHJGL = FAGMGGJEEDO.FNPMLEMHJGL;
		GGFMOJOJDPO = FAGMGGJEEDO.GGFMOJOJDPO;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		ELBJDDJNDPJ = FAGMGGJEEDO.ELBJDDJNDPJ;
		BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM;
		FCJGJEGHJEF = FAGMGGJEEDO.FCJGJEGHJEF;
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		ACJEFEGGNED = FAGMGGJEEDO.ACJEFEGGNED.Clone();
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		PGGFODNCOAD = FAGMGGJEEDO.PGGFODNCOAD;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		PKAKCOLHKHI = FAGMGGJEEDO.PKAKCOLHKHI.Clone();
		CKGOKHCINOG = FAGMGGJEEDO.CKGOKHCINOG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MOLNKINBMCI Clone()
	{
		return new MOLNKINBMCI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IEPCHPLIGJL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IEPCHPLIGJL);
		}
		if (MFLABPHCKND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFLABPHCKND);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (HMLOCELPAKD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMLOCELPAKD);
		}
		if (AMOOGBFOCCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMOOGBFOCCJ);
		}
		if (KBHCBAHHAOO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KBHCBAHHAOO);
		}
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		num += ACJEFEGGNED.CalculateSize(KMHKJILKGAG);
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (JNOOCBHKNPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNOOCBHKNPD);
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		num += PKAKCOLHKHI.CalculateSize(INBOLBKADMG);
		num += CKGOKHCINOG.CalculateSize(EPLKAEJFEBG);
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
		return Equals(FAGMGGJEEDO as MOLNKINBMCI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
