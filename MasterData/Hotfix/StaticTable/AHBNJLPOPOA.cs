using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AHBNJLPOPOA : FNJFJGIKAEC, IMessage<AHBNJLPOPOA>, IMessage, IEquatable<AHBNJLPOPOA>, IDeepCloneable<AHBNJLPOPOA>
{
	private static readonly MessageParser<AHBNJLPOPOA> MMNJJHHIGGP = new MessageParser<AHBNJLPOPOA>(() => new AHBNJLPOPOA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int LPDMKABEHLJ = 3;

	private uint PPEKMLDDNND;

	public const int AGCNLBKJHEE = 4;

	private uint IHFLPJIBIAA;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int CKKJNFPOIEF = 6;

	private uint DEMNKNDBLGH;

	public const int KLGAHKOFEPM = 7;

	private uint NHBLLLNIHPJ;

	public const int OOBIBKBABLB = 8;

	private string KIDKPOGECOD = "";

	[DebuggerNonUserCode]
	public static MessageParser<AHBNJLPOPOA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoveAvgReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PJIJMMODBJA
	{
		get
		{
			return IHFLPJIBIAA;
		}
		set
		{
			IHFLPJIBIAA = value;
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
	public uint AMAINBNGKAK
	{
		get
		{
			return DEMNKNDBLGH;
		}
		set
		{
			DEMNKNDBLGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EIPOJCHHEAN
	{
		get
		{
			return NHBLLLNIHPJ;
		}
		set
		{
			NHBLLLNIHPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MELMINKECEM
	{
		get
		{
			return KIDKPOGECOD;
		}
		set
		{
			KIDKPOGECOD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint LLDNGHMDOKF => PJIJMMODBJA;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint FJPEDDJOIPP => AMAINBNGKAK;

	public uint OAGMJOBOMEP => EIPOJCHHEAN;

	public string FOLBFGGBDAM => MELMINKECEM;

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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PJIJMMODBJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 48u:
				AMAINBNGKAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				EIPOJCHHEAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				MELMINKECEM = NJLELAOLJLP.ReadString();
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
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (PJIJMMODBJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PJIJMMODBJA);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (AMAINBNGKAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AMAINBNGKAK);
		}
		if (EIPOJCHHEAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EIPOJCHHEAN);
		}
		if (MELMINKECEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(MELMINKECEM);
		}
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
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (PJIJMMODBJA != 0)
		{
			num ^= PJIJMMODBJA.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (AMAINBNGKAK != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		if (EIPOJCHHEAN != 0)
		{
			num ^= EIPOJCHHEAN.GetHashCode();
		}
		if (MELMINKECEM.Length != 0)
		{
			num ^= MELMINKECEM.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(AHBNJLPOPOA FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (PJIJMMODBJA != FAGMGGJEEDO.PJIJMMODBJA)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		if (EIPOJCHHEAN != FAGMGGJEEDO.EIPOJCHHEAN)
		{
			return false;
		}
		if (MELMINKECEM != FAGMGGJEEDO.MELMINKECEM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AHBNJLPOPOA()
	{
	}

	[DebuggerNonUserCode]
	public AHBNJLPOPOA Clone()
	{
		return new AHBNJLPOPOA(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AHBNJLPOPOA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AHBNJLPOPOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.PJIJMMODBJA != 0)
		{
			PJIJMMODBJA = FAGMGGJEEDO.PJIJMMODBJA;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.AMAINBNGKAK != 0)
		{
			AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
		}
		if (FAGMGGJEEDO.EIPOJCHHEAN != 0)
		{
			EIPOJCHHEAN = FAGMGGJEEDO.EIPOJCHHEAN;
		}
		if (FAGMGGJEEDO.MELMINKECEM.Length != 0)
		{
			MELMINKECEM = FAGMGGJEEDO.MELMINKECEM;
		}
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
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (PJIJMMODBJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PJIJMMODBJA);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (AMAINBNGKAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMAINBNGKAK);
		}
		if (EIPOJCHHEAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIPOJCHHEAN);
		}
		if (MELMINKECEM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MELMINKECEM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AHBNJLPOPOA(AHBNJLPOPOA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		IHFLPJIBIAA = FAGMGGJEEDO.IHFLPJIBIAA;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
		NHBLLLNIHPJ = FAGMGGJEEDO.NHBLLLNIHPJ;
		KIDKPOGECOD = FAGMGGJEEDO.KIDKPOGECOD;
	}
}
