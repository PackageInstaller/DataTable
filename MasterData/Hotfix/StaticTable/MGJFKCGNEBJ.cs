using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MGJFKCGNEBJ : FNJFJGIKAEC, IMessage<MGJFKCGNEBJ>, IMessage, IEquatable<MGJFKCGNEBJ>, IDeepCloneable<MGJFKCGNEBJ>
{
	private static readonly MessageParser<MGJFKCGNEBJ> MMNJJHHIGGP = new MessageParser<MGJFKCGNEBJ>(() => new MGJFKCGNEBJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DOBONPOHPKE = 3;

	private long OLGEKMIJDJJ;

	public const int LJBIJJGOFLL = 4;

	private long OMAJABJDNOB;

	public const int DOKJJJDIAMJ = 5;

	private uint EIANOHHJNDE;

	public const int BIFFFIGGPII = 6;

	private static readonly FieldCodec<uint> LKNIMCEILHF = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> FEABMOIMBLM = new RepeatedField<uint>();

	public const int GPBNEOGBKMJ = 7;

	private uint GNNEPEMFNOO;

	public const int GCOHOMKBFPN = 8;

	private static readonly FieldCodec<uint> NJEOJPMPLNE = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> HNPKPNOIEAG = new RepeatedField<uint>();

	public const int HEDDOBKEACK = 9;

	private uint GHEAIGKBLMF;

	public const int BEBJKLIDEML = 10;

	private static readonly FieldCodec<uint> IHCLNLBGCLE = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> EIHLPOEJFEN = new RepeatedField<uint>();

	public const int HFNEDOLDPOE = 11;

	private uint JCJCNHJNLHA;

	[DebuggerNonUserCode]
	public static MessageParser<MGJFKCGNEBJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarGuildquestDairyReflection.Descriptor.MessageTypes.get_Item(0);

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	public long GINCOJIAGKC => OLHCEDOOEKK;

	public uint CFCAMLPFFJL => AOEPOOEEAIO;

	public RepeatedField<uint> NCJHKNKJBHM => AIOLKOMIAOG;

	public uint AOGDNDDDPNH => OLKKJAKJEDL;

	public RepeatedField<uint> BANHFBBHMNO => BPDDAEJMHNM;

	public uint BFLHKFNMEIK => DIFAHCJDPHE;

	public RepeatedField<uint> GHOBLLJJPPA => AJAMMIPEFGM;

	public uint NLNIODAMACF => BJHCINKIEBB;

	[DebuggerNonUserCode]
	public MGJFKCGNEBJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGJFKCGNEBJ);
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
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(OLHCEDOOEKK);
		}
		if (AOEPOOEEAIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AOEPOOEEAIO);
		}
		FEABMOIMBLM.WriteTo(PIDKCNDGKEF, LKNIMCEILHF);
		if (OLKKJAKJEDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OLKKJAKJEDL);
		}
		HNPKPNOIEAG.WriteTo(PIDKCNDGKEF, NJEOJPMPLNE);
		if (DIFAHCJDPHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DIFAHCJDPHE);
		}
		EIHLPOEJFEN.WriteTo(PIDKCNDGKEF, IHCLNLBGCLE);
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
	}

	[DebuggerNonUserCode]
	public MGJFKCGNEBJ(MGJFKCGNEBJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
		EIANOHHJNDE = FAGMGGJEEDO.EIANOHHJNDE;
		FEABMOIMBLM = FAGMGGJEEDO.FEABMOIMBLM.Clone();
		GNNEPEMFNOO = FAGMGGJEEDO.GNNEPEMFNOO;
		HNPKPNOIEAG = FAGMGGJEEDO.HNPKPNOIEAG.Clone();
		GHEAIGKBLMF = FAGMGGJEEDO.GHEAIGKBLMF;
		EIHLPOEJFEN = FAGMGGJEEDO.EIHLPOEJFEN.Clone();
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
	}

	[DebuggerNonUserCode]
	public bool Equals(MGJFKCGNEBJ FAGMGGJEEDO)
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
		if (OLKKJAKJEDL != FAGMGGJEEDO.OLKKJAKJEDL)
		{
			return false;
		}
		if (!HNPKPNOIEAG.Equals(FAGMGGJEEDO.HNPKPNOIEAG))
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		return true;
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
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				OLHCEDOOEKK = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				AOEPOOEEAIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				FEABMOIMBLM.AddEntriesFrom(NJLELAOLJLP, LKNIMCEILHF);
				break;
			case 56u:
				OLKKJAKJEDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				HNPKPNOIEAG.AddEntriesFrom(NJLELAOLJLP, NJEOJPMPLNE);
				break;
			case 72u:
				DIFAHCJDPHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
			case 82u:
				EIHLPOEJFEN.AddEntriesFrom(NJLELAOLJLP, IHCLNLBGCLE);
				break;
			case 88u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (OLKKJAKJEDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLKKJAKJEDL);
		}
		num += HNPKPNOIEAG.CalculateSize(NJEOJPMPLNE);
		if (DIFAHCJDPHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIFAHCJDPHE);
		}
		num += EIHLPOEJFEN.CalculateSize(IHCLNLBGCLE);
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		return num;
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
		if (OLKKJAKJEDL != 0)
		{
			num ^= OLKKJAKJEDL.GetHashCode();
		}
		num ^= HNPKPNOIEAG.GetHashCode();
		if (DIFAHCJDPHE != 0)
		{
			num ^= DIFAHCJDPHE.GetHashCode();
		}
		num ^= EIHLPOEJFEN.GetHashCode();
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MGJFKCGNEBJ FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.OLKKJAKJEDL != 0)
		{
			OLKKJAKJEDL = FAGMGGJEEDO.OLKKJAKJEDL;
		}
		HNPKPNOIEAG.Add(FAGMGGJEEDO.HNPKPNOIEAG);
		if (FAGMGGJEEDO.DIFAHCJDPHE != 0)
		{
			DIFAHCJDPHE = FAGMGGJEEDO.DIFAHCJDPHE;
		}
		EIHLPOEJFEN.Add(FAGMGGJEEDO.EIHLPOEJFEN);
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
	}

	[DebuggerNonUserCode]
	public MGJFKCGNEBJ Clone()
	{
		return new MGJFKCGNEBJ(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
