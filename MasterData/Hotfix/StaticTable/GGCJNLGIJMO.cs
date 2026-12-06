using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GGCJNLGIJMO : FNJFJGIKAEC, IMessage<GGCJNLGIJMO>, IMessage, IEquatable<GGCJNLGIJMO>, IDeepCloneable<GGCJNLGIJMO>
{
	private static readonly MessageParser<GGCJNLGIJMO> MMNJJHHIGGP = new MessageParser<GGCJNLGIJMO>(() => new GGCJNLGIJMO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NGHDIKCFPBL = 2;

	private uint GEHMFOFHNEJ;

	public const int KBAJMKKCCMG = 3;

	private JPKBLHJDOAI CBDOJOPDKDO;

	public const int MJIPKNECMMP = 4;

	private uint EGBGDFJANCH;

	public const int DOBONPOHPKE = 5;

	private long OLGEKMIJDJJ;

	public const int LJBIJJGOFLL = 6;

	private long OMAJABJDNOB;

	public const int HBGOFNHFGNK = 7;

	private string IJLNFFBALJC = "";

	public const int ENKEAJJFBOI = 8;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int LIJPCCEBKOM = 9;

	private uint FNALDIDKLLB;

	[DebuggerNonUserCode]
	public static MessageParser<GGCJNLGIJMO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarPhaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BLFOMAOJMAP
	{
		get
		{
			return GEHMFOFHNEJ;
		}
		set
		{
			GEHMFOFHNEJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NJBOBHLBANB
	{
		get
		{
			return CBDOJOPDKDO;
		}
		set
		{
			CBDOJOPDKDO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PDJPFLEJKNK
	{
		get
		{
			return EGBGDFJANCH;
		}
		set
		{
			EGBGDFJANCH = value;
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
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KGBMPGMDOHP
	{
		get
		{
			return FNALDIDKLLB;
		}
		set
		{
			FNALDIDKLLB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OEHOAGIEBKF => BLFOMAOJMAP;

	public JPKBLHJDOAI OFMPDOCELNF => NJBOBHLBANB;

	public uint BJIPADJCAAE => PDJPFLEJKNK;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	public long GINCOJIAGKC => OLHCEDOOEKK;

	public string HJANMMINPGN => GPCAEFFCAME;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint MMKGAHDNNPP => KGBMPGMDOHP;

	[DebuggerNonUserCode]
	public void MergeFrom(GGCJNLGIJMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BLFOMAOJMAP != 0)
		{
			BLFOMAOJMAP = FAGMGGJEEDO.BLFOMAOJMAP;
		}
		if (FAGMGGJEEDO.CBDOJOPDKDO != null)
		{
			if (CBDOJOPDKDO == null)
			{
				CBDOJOPDKDO = new JPKBLHJDOAI();
			}
			NJBOBHLBANB.MergeFrom(FAGMGGJEEDO.NJBOBHLBANB);
		}
		if (FAGMGGJEEDO.PDJPFLEJKNK != 0)
		{
			PDJPFLEJKNK = FAGMGGJEEDO.PDJPFLEJKNK;
		}
		if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
		{
			OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
		}
		if (FAGMGGJEEDO.OLHCEDOOEKK != 0L)
		{
			OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.KGBMPGMDOHP != 0)
		{
			KGBMPGMDOHP = FAGMGGJEEDO.KGBMPGMDOHP;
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
		if (BLFOMAOJMAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BLFOMAOJMAP);
		}
		if (CBDOJOPDKDO != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(NJBOBHLBANB);
		}
		if (PDJPFLEJKNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PDJPFLEJKNK);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(OLHCEDOOEKK);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (KGBMPGMDOHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(KGBMPGMDOHP);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GGCJNLGIJMO FAGMGGJEEDO)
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
		if (BLFOMAOJMAP != FAGMGGJEEDO.BLFOMAOJMAP)
		{
			return false;
		}
		if (!object.Equals(NJBOBHLBANB, FAGMGGJEEDO.NJBOBHLBANB))
		{
			return false;
		}
		if (PDJPFLEJKNK != FAGMGGJEEDO.PDJPFLEJKNK)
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
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (KGBMPGMDOHP != FAGMGGJEEDO.KGBMPGMDOHP)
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
		if (BLFOMAOJMAP != 0)
		{
			num ^= BLFOMAOJMAP.GetHashCode();
		}
		if (CBDOJOPDKDO != null)
		{
			num ^= NJBOBHLBANB.GetHashCode();
		}
		if (PDJPFLEJKNK != 0)
		{
			num ^= PDJPFLEJKNK.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (OLHCEDOOEKK != 0L)
		{
			num ^= OLHCEDOOEKK.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (KGBMPGMDOHP != 0)
		{
			num ^= KGBMPGMDOHP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BLFOMAOJMAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLFOMAOJMAP);
		}
		if (CBDOJOPDKDO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NJBOBHLBANB);
		}
		if (PDJPFLEJKNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PDJPFLEJKNK);
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLHCEDOOEKK);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (KGBMPGMDOHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGBMPGMDOHP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GGCJNLGIJMO(GGCJNLGIJMO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GEHMFOFHNEJ = FAGMGGJEEDO.GEHMFOFHNEJ;
		NJBOBHLBANB = ((FAGMGGJEEDO.CBDOJOPDKDO != null) ? FAGMGGJEEDO.NJBOBHLBANB.Clone() : null);
		EGBGDFJANCH = FAGMGGJEEDO.EGBGDFJANCH;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		FNALDIDKLLB = FAGMGGJEEDO.FNALDIDKLLB;
	}

	[DebuggerNonUserCode]
	public GGCJNLGIJMO()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GGCJNLGIJMO Clone()
	{
		return new GGCJNLGIJMO(this);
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
				BLFOMAOJMAP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (CBDOJOPDKDO == null)
				{
					CBDOJOPDKDO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBDOJOPDKDO);
				break;
			case 32u:
				PDJPFLEJKNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				OLHCEDOOEKK = NJLELAOLJLP.ReadInt64();
				break;
			case 58u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 72u:
				KGBMPGMDOHP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGCJNLGIJMO);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
