using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EKABPNKABPJ : FNJFJGIKAEC, IMessage<EKABPNKABPJ>, IMessage, IEquatable<EKABPNKABPJ>, IDeepCloneable<EKABPNKABPJ>
{
	private static readonly MessageParser<EKABPNKABPJ> MMNJJHHIGGP = new MessageParser<EKABPNKABPJ>(() => new EKABPNKABPJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HFNEDOLDPOE = 3;

	private uint JCJCNHJNLHA;

	public const int MBKDANLEPDK = 4;

	private uint GCMIOPOCHGH;

	public const int ENKEAJJFBOI = 5;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int CKKJNFPOIEF = 6;

	private string DEMNKNDBLGH = "";

	public const int OEJGECFMCOE = 7;

	private uint ACOGPALPAFG;

	public const int PAPIMDBKJDM = 8;

	private JPKBLHJDOAI MEEGIHCALBM;

	[DebuggerNonUserCode]
	public static MessageParser<EKABPNKABPJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarInformationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PBOAIIHLMIN
	{
		get
		{
			return ACOGPALPAFG;
		}
		set
		{
			ACOGPALPAFG = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string FJPEDDJOIPP => AMAINBNGKAK;

	public uint OLHOLPKHIEI => PBOAIIHLMIN;

	public JPKBLHJDOAI CLHHKJKNECJ => PGKLPLIIFKJ;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKABPNKABPJ);
	}

	[DebuggerNonUserCode]
	public EKABPNKABPJ(EKABPNKABPJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
		ACOGPALPAFG = FAGMGGJEEDO.ACOGPALPAFG;
		PGKLPLIIFKJ = ((FAGMGGJEEDO.MEEGIHCALBM != null) ? FAGMGGJEEDO.PGKLPLIIFKJ.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EKABPNKABPJ FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.AMAINBNGKAK.Length != 0)
		{
			AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
		}
		if (FAGMGGJEEDO.PBOAIIHLMIN != 0)
		{
			PBOAIIHLMIN = FAGMGGJEEDO.PBOAIIHLMIN;
		}
		if (FAGMGGJEEDO.MEEGIHCALBM != null)
		{
			if (MEEGIHCALBM == null)
			{
				MEEGIHCALBM = new JPKBLHJDOAI();
			}
			PGKLPLIIFKJ.MergeFrom(FAGMGGJEEDO.PGKLPLIIFKJ);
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(AMAINBNGKAK);
		}
		if (PBOAIIHLMIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PBOAIIHLMIN);
		}
		if (MEEGIHCALBM != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(PGKLPLIIFKJ);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EKABPNKABPJ()
	{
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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		if (PBOAIIHLMIN != 0)
		{
			num ^= PBOAIIHLMIN.GetHashCode();
		}
		if (MEEGIHCALBM != null)
		{
			num ^= PGKLPLIIFKJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(EKABPNKABPJ FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		if (PBOAIIHLMIN != FAGMGGJEEDO.PBOAIIHLMIN)
		{
			return false;
		}
		if (!object.Equals(PGKLPLIIFKJ, FAGMGGJEEDO.PGKLPLIIFKJ))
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 50u:
				AMAINBNGKAK = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				PBOAIIHLMIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (MEEGIHCALBM == null)
				{
					MEEGIHCALBM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MEEGIHCALBM);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EKABPNKABPJ Clone()
	{
		return new EKABPNKABPJ(this);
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMAINBNGKAK);
		}
		if (PBOAIIHLMIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBOAIIHLMIN);
		}
		if (MEEGIHCALBM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PGKLPLIIFKJ);
		}
		return num;
	}
}
