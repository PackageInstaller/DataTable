using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LJKBBEJFMPI : FNJFJGIKAEC, IMessage<LJKBBEJFMPI>, IMessage, IEquatable<LJKBBEJFMPI>, IDeepCloneable<LJKBBEJFMPI>
{
	private static readonly MessageParser<LJKBBEJFMPI> MMNJJHHIGGP = new MessageParser<LJKBBEJFMPI>(() => new LJKBBEJFMPI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MBKDANLEPDK = 4;

	private uint GCMIOPOCHGH;

	public const int JHLAIMCBKGL = 5;

	private static readonly FieldCodec<uint> DIJCLNHGMMD = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> AAHFMNMBOEG = new RepeatedField<uint>();

	public const int OOBJMNGFJAO = 6;

	private static readonly FieldCodec<uint> ABCALDJHLLA = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> EHENKOPCJMB = new RepeatedField<uint>();

	public const int CKKJNFPOIEF = 7;

	private string DEMNKNDBLGH = "";

	public const int HBGOFNHFGNK = 8;

	private string IJLNFFBALJC = "";

	public const int JCNLKOMMJIL = 9;

	private uint PJEKBOPKADI;

	public const int PAPIMDBKJDM = 10;

	private JPKBLHJDOAI MEEGIHCALBM;

	public const int DOBONPOHPKE = 11;

	private long OLGEKMIJDJJ;

	public const int KAEMPGPFCEP = 12;

	private uint JDHECACKILM;

	[DebuggerNonUserCode]
	public static MessageParser<LJKBBEJFMPI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarStoryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> OMNBJDNCCBO => AAHFMNMBOEG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GDCIKCPBCDL => EHENKOPCJMB;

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
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IFMOHDAGFMB
	{
		get
		{
			return PJEKBOPKADI;
		}
		set
		{
			PJEKBOPKADI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PGKLPLIIFKJ
	{
		get
		{
			return MEEGIHCALBM;
		}
		set
		{
			MEEGIHCALBM = value;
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
	public uint MDDIGEMLIBC
	{
		get
		{
			return JDHECACKILM;
		}
		set
		{
			JDHECACKILM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> OKGKBFHAJIE => OMNBJDNCCBO;

	public RepeatedField<uint> NBLHJDLOIOB => GDCIKCPBCDL;

	public string FJPEDDJOIPP => AMAINBNGKAK;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint NACIJHEKJAI => IFMOHDAGFMB;

	public JPKBLHJDOAI CLHHKJKNECJ => PGKLPLIIFKJ;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	public uint NKPOOCKHIDF => MDDIGEMLIBC;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		AAHFMNMBOEG.WriteTo(PIDKCNDGKEF, DIJCLNHGMMD);
		EHENKOPCJMB.WriteTo(PIDKCNDGKEF, ABCALDJHLLA);
		if (AMAINBNGKAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(AMAINBNGKAK);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (IFMOHDAGFMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(IFMOHDAGFMB);
		}
		if (MEEGIHCALBM != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(PGKLPLIIFKJ);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (MDDIGEMLIBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(MDDIGEMLIBC);
		}
	}

	[DebuggerNonUserCode]
	public LJKBBEJFMPI Clone()
	{
		return new LJKBBEJFMPI(this);
	}

	[DebuggerNonUserCode]
	public LJKBBEJFMPI(LJKBBEJFMPI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		AAHFMNMBOEG = FAGMGGJEEDO.AAHFMNMBOEG.Clone();
		EHENKOPCJMB = FAGMGGJEEDO.EHENKOPCJMB.Clone();
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		PJEKBOPKADI = FAGMGGJEEDO.PJEKBOPKADI;
		PGKLPLIIFKJ = ((FAGMGGJEEDO.MEEGIHCALBM != null) ? FAGMGGJEEDO.PGKLPLIIFKJ.Clone() : null);
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		JDHECACKILM = FAGMGGJEEDO.JDHECACKILM;
	}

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
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= AAHFMNMBOEG.GetHashCode();
		num ^= EHENKOPCJMB.GetHashCode();
		if (AMAINBNGKAK.Length != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (IFMOHDAGFMB != 0)
		{
			num ^= IFMOHDAGFMB.GetHashCode();
		}
		if (MEEGIHCALBM != null)
		{
			num ^= PGKLPLIIFKJ.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (MDDIGEMLIBC != 0)
		{
			num ^= MDDIGEMLIBC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LJKBBEJFMPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		AAHFMNMBOEG.Add(FAGMGGJEEDO.AAHFMNMBOEG);
		EHENKOPCJMB.Add(FAGMGGJEEDO.EHENKOPCJMB);
		if (FAGMGGJEEDO.AMAINBNGKAK.Length != 0)
		{
			AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.IFMOHDAGFMB != 0)
		{
			IFMOHDAGFMB = FAGMGGJEEDO.IFMOHDAGFMB;
		}
		if (FAGMGGJEEDO.MEEGIHCALBM != null)
		{
			if (MEEGIHCALBM == null)
			{
				MEEGIHCALBM = new JPKBLHJDOAI();
			}
			PGKLPLIIFKJ.MergeFrom(FAGMGGJEEDO.PGKLPLIIFKJ);
		}
		if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
		{
			OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
		}
		if (FAGMGGJEEDO.MDDIGEMLIBC != 0)
		{
			MDDIGEMLIBC = FAGMGGJEEDO.MDDIGEMLIBC;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LJKBBEJFMPI FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!AAHFMNMBOEG.Equals(FAGMGGJEEDO.AAHFMNMBOEG))
		{
			return false;
		}
		if (!EHENKOPCJMB.Equals(FAGMGGJEEDO.EHENKOPCJMB))
		{
			return false;
		}
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (IFMOHDAGFMB != FAGMGGJEEDO.IFMOHDAGFMB)
		{
			return false;
		}
		if (!object.Equals(PGKLPLIIFKJ, FAGMGGJEEDO.PGKLPLIIFKJ))
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (MDDIGEMLIBC != FAGMGGJEEDO.MDDIGEMLIBC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += AAHFMNMBOEG.CalculateSize(DIJCLNHGMMD);
		num += EHENKOPCJMB.CalculateSize(ABCALDJHLLA);
		if (AMAINBNGKAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMAINBNGKAK);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (IFMOHDAGFMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFMOHDAGFMB);
		}
		if (MEEGIHCALBM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PGKLPLIIFKJ);
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (MDDIGEMLIBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDDIGEMLIBC);
		}
		return num;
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				AAHFMNMBOEG.AddEntriesFrom(NJLELAOLJLP, DIJCLNHGMMD);
				break;
			case 48u:
			case 50u:
				EHENKOPCJMB.AddEntriesFrom(NJLELAOLJLP, ABCALDJHLLA);
				break;
			case 58u:
				AMAINBNGKAK = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				IFMOHDAGFMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (MEEGIHCALBM == null)
				{
					MEEGIHCALBM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MEEGIHCALBM);
				break;
			case 88u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 96u:
				MDDIGEMLIBC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LJKBBEJFMPI()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJKBBEJFMPI);
	}
}
