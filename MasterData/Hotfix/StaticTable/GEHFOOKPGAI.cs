using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GEHFOOKPGAI : FNJFJGIKAEC, IMessage<GEHFOOKPGAI>, IMessage, IEquatable<GEHFOOKPGAI>, IDeepCloneable<GEHFOOKPGAI>
{
	private static readonly MessageParser<GEHFOOKPGAI> MMNJJHHIGGP = new MessageParser<GEHFOOKPGAI>(() => new GEHFOOKPGAI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HFNEDOLDPOE = 3;

	private uint JCJCNHJNLHA;

	public const int DOBONPOHPKE = 4;

	private long OLGEKMIJDJJ;

	public const int LJBIJJGOFLL = 5;

	private long OMAJABJDNOB;

	public const int DOKJJJDIAMJ = 6;

	private uint EIANOHHJNDE;

	public const int BIFFFIGGPII = 7;

	private static readonly FieldCodec<uint> LKNIMCEILHF = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> FEABMOIMBLM = new RepeatedField<uint>();

	public const int CEHCHIEJOAG = 8;

	private static readonly FieldCodec<uint> BGADIFOMFGN = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> FGDKPCJNBOB = new RepeatedField<uint>();

	public const int GPBNEOGBKMJ = 9;

	private uint GNNEPEMFNOO;

	public const int GCOHOMKBFPN = 10;

	private static readonly FieldCodec<uint> NJEOJPMPLNE = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> HNPKPNOIEAG = new RepeatedField<uint>();

	public const int GAMAMKEDPKC = 11;

	private static readonly FieldCodec<uint> GKDBDLLLAEL = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> AENIMMLPNCA = new RepeatedField<uint>();

	public const int HEDDOBKEACK = 12;

	private uint GHEAIGKBLMF;

	public const int BEBJKLIDEML = 13;

	private static readonly FieldCodec<uint> IHCLNLBGCLE = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> EIHLPOEJFEN = new RepeatedField<uint>();

	public const int ILOIACDJECF = 14;

	private static readonly FieldCodec<uint> OMDGJLLLMKN = FieldCodec.ForUInt32(114u);

	private readonly RepeatedField<uint> DOJGPIMEIAD = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GEHFOOKPGAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarSinglequestDailyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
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
	public long OLHCEDOOEKK
	{
		get
		{
			return OMAJABJDNOB;
		}
		set
		{
			OMAJABJDNOB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AOEPOOEEAIO
	{
		get
		{
			return EIANOHHJNDE;
		}
		set
		{
			EIANOHHJNDE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AIOLKOMIAOG => FEABMOIMBLM;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CBOAHKDGCCK => FGDKPCJNBOB;

	[DebuggerNonUserCode]
	public uint OLKKJAKJEDL
	{
		get
		{
			return GNNEPEMFNOO;
		}
		set
		{
			GNNEPEMFNOO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BPDDAEJMHNM => HNPKPNOIEAG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BBNBNLCBLON => AENIMMLPNCA;

	[DebuggerNonUserCode]
	public uint DIFAHCJDPHE
	{
		get
		{
			return GHEAIGKBLMF;
		}
		set
		{
			GHEAIGKBLMF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AJAMMIPEFGM => EIHLPOEJFEN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> DFDCPENGJMF => DOJGPIMEIAD;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	public long GINCOJIAGKC => OLHCEDOOEKK;

	public uint CFCAMLPFFJL => AOEPOOEEAIO;

	public RepeatedField<uint> NCJHKNKJBHM => AIOLKOMIAOG;

	public RepeatedField<uint> OEDOCMAMKFP => CBOAHKDGCCK;

	public uint AOGDNDDDPNH => OLKKJAKJEDL;

	public RepeatedField<uint> BANHFBBHMNO => BPDDAEJMHNM;

	public RepeatedField<uint> MGBFPHFKDCM => BBNBNLCBLON;

	public uint BFLHKFNMEIK => DIFAHCJDPHE;

	public RepeatedField<uint> GHOBLLJJPPA => AJAMMIPEFGM;

	public RepeatedField<uint> PBGBGOLGEPL => DFDCPENGJMF;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (OLHCEDOOEKK != 0L)
		{
			num ^= OLHCEDOOEKK.GetHashCode();
		}
		if (AOEPOOEEAIO != 0)
		{
			num ^= AOEPOOEEAIO.GetHashCode();
		}
		num ^= FEABMOIMBLM.GetHashCode();
		num ^= FGDKPCJNBOB.GetHashCode();
		if (OLKKJAKJEDL != 0)
		{
			num ^= OLKKJAKJEDL.GetHashCode();
		}
		num ^= HNPKPNOIEAG.GetHashCode();
		num ^= AENIMMLPNCA.GetHashCode();
		if (DIFAHCJDPHE != 0)
		{
			num ^= DIFAHCJDPHE.GetHashCode();
		}
		num ^= EIHLPOEJFEN.GetHashCode();
		return num ^ DOJGPIMEIAD.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(GEHFOOKPGAI FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (OLHCEDOOEKK != FAGMGGJEEDO.OLHCEDOOEKK)
		{
			return false;
		}
		if (AOEPOOEEAIO != FAGMGGJEEDO.AOEPOOEEAIO)
		{
			return false;
		}
		if (!FEABMOIMBLM.Equals(FAGMGGJEEDO.FEABMOIMBLM))
		{
			return false;
		}
		if (!FGDKPCJNBOB.Equals(FAGMGGJEEDO.FGDKPCJNBOB))
		{
			return false;
		}
		if (OLKKJAKJEDL != FAGMGGJEEDO.OLKKJAKJEDL)
		{
			return false;
		}
		if (!HNPKPNOIEAG.Equals(FAGMGGJEEDO.HNPKPNOIEAG))
		{
			return false;
		}
		if (!AENIMMLPNCA.Equals(FAGMGGJEEDO.AENIMMLPNCA))
		{
			return false;
		}
		if (DIFAHCJDPHE != FAGMGGJEEDO.DIFAHCJDPHE)
		{
			return false;
		}
		if (!EIHLPOEJFEN.Equals(FAGMGGJEEDO.EIHLPOEJFEN))
		{
			return false;
		}
		if (!DOJGPIMEIAD.Equals(FAGMGGJEEDO.DOJGPIMEIAD))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(OLHCEDOOEKK);
		}
		if (AOEPOOEEAIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AOEPOOEEAIO);
		}
		FEABMOIMBLM.WriteTo(PIDKCNDGKEF, LKNIMCEILHF);
		FGDKPCJNBOB.WriteTo(PIDKCNDGKEF, BGADIFOMFGN);
		if (OLKKJAKJEDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OLKKJAKJEDL);
		}
		HNPKPNOIEAG.WriteTo(PIDKCNDGKEF, NJEOJPMPLNE);
		AENIMMLPNCA.WriteTo(PIDKCNDGKEF, GKDBDLLLAEL);
		if (DIFAHCJDPHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(DIFAHCJDPHE);
		}
		EIHLPOEJFEN.WriteTo(PIDKCNDGKEF, IHCLNLBGCLE);
		DOJGPIMEIAD.WriteTo(PIDKCNDGKEF, OMDGJLLLMKN);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GEHFOOKPGAI);
	}

	[DebuggerNonUserCode]
	public GEHFOOKPGAI Clone()
	{
		return new GEHFOOKPGAI(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLHCEDOOEKK);
		}
		if (AOEPOOEEAIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOEPOOEEAIO);
		}
		num += FEABMOIMBLM.CalculateSize(LKNIMCEILHF);
		num += FGDKPCJNBOB.CalculateSize(BGADIFOMFGN);
		if (OLKKJAKJEDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLKKJAKJEDL);
		}
		num += HNPKPNOIEAG.CalculateSize(NJEOJPMPLNE);
		num += AENIMMLPNCA.CalculateSize(GKDBDLLLAEL);
		if (DIFAHCJDPHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIFAHCJDPHE);
		}
		num += EIHLPOEJFEN.CalculateSize(IHCLNLBGCLE);
		return num + DOJGPIMEIAD.CalculateSize(OMDGJLLLMKN);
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				OLHCEDOOEKK = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				AOEPOOEEAIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				FEABMOIMBLM.AddEntriesFrom(NJLELAOLJLP, LKNIMCEILHF);
				break;
			case 64u:
			case 66u:
				FGDKPCJNBOB.AddEntriesFrom(NJLELAOLJLP, BGADIFOMFGN);
				break;
			case 72u:
				OLKKJAKJEDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
			case 82u:
				HNPKPNOIEAG.AddEntriesFrom(NJLELAOLJLP, NJEOJPMPLNE);
				break;
			case 88u:
			case 90u:
				AENIMMLPNCA.AddEntriesFrom(NJLELAOLJLP, GKDBDLLLAEL);
				break;
			case 96u:
				DIFAHCJDPHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
			case 106u:
				EIHLPOEJFEN.AddEntriesFrom(NJLELAOLJLP, IHCLNLBGCLE);
				break;
			case 112u:
			case 114u:
				DOJGPIMEIAD.AddEntriesFrom(NJLELAOLJLP, OMDGJLLLMKN);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GEHFOOKPGAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
		{
			OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
		}
		if (FAGMGGJEEDO.OLHCEDOOEKK != 0L)
		{
			OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
		}
		if (FAGMGGJEEDO.AOEPOOEEAIO != 0)
		{
			AOEPOOEEAIO = FAGMGGJEEDO.AOEPOOEEAIO;
		}
		FEABMOIMBLM.Add(FAGMGGJEEDO.FEABMOIMBLM);
		FGDKPCJNBOB.Add(FAGMGGJEEDO.FGDKPCJNBOB);
		if (FAGMGGJEEDO.OLKKJAKJEDL != 0)
		{
			OLKKJAKJEDL = FAGMGGJEEDO.OLKKJAKJEDL;
		}
		HNPKPNOIEAG.Add(FAGMGGJEEDO.HNPKPNOIEAG);
		AENIMMLPNCA.Add(FAGMGGJEEDO.AENIMMLPNCA);
		if (FAGMGGJEEDO.DIFAHCJDPHE != 0)
		{
			DIFAHCJDPHE = FAGMGGJEEDO.DIFAHCJDPHE;
		}
		EIHLPOEJFEN.Add(FAGMGGJEEDO.EIHLPOEJFEN);
		DOJGPIMEIAD.Add(FAGMGGJEEDO.DOJGPIMEIAD);
	}

	[DebuggerNonUserCode]
	public GEHFOOKPGAI()
	{
	}

	[DebuggerNonUserCode]
	public GEHFOOKPGAI(GEHFOOKPGAI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
		EIANOHHJNDE = FAGMGGJEEDO.EIANOHHJNDE;
		FEABMOIMBLM = FAGMGGJEEDO.FEABMOIMBLM.Clone();
		FGDKPCJNBOB = FAGMGGJEEDO.FGDKPCJNBOB.Clone();
		GNNEPEMFNOO = FAGMGGJEEDO.GNNEPEMFNOO;
		HNPKPNOIEAG = FAGMGGJEEDO.HNPKPNOIEAG.Clone();
		AENIMMLPNCA = FAGMGGJEEDO.AENIMMLPNCA.Clone();
		GHEAIGKBLMF = FAGMGGJEEDO.GHEAIGKBLMF;
		EIHLPOEJFEN = FAGMGGJEEDO.EIHLPOEJFEN.Clone();
		DOJGPIMEIAD = FAGMGGJEEDO.DOJGPIMEIAD.Clone();
	}
}
