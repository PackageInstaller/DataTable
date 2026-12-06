using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LKABKKBJFDM : FNJFJGIKAEC, IMessage<LKABKKBJFDM>, IMessage, IEquatable<LKABKKBJFDM>, IDeepCloneable<LKABKKBJFDM>
{
	private static readonly MessageParser<LKABKKBJFDM> MMNJJHHIGGP = new MessageParser<LKABKKBJFDM>(() => new LKABKKBJFDM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int EBBJPDBBFPL = 4;

	private static readonly FieldCodec<uint> LKNOMPECEBA = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> PBMCNJAFJFJ = new RepeatedField<uint>();

	public const int MBKDANLEPDK = 5;

	private uint GCMIOPOCHGH;

	public const int IFDGBIKAIDP = 6;

	private uint ECGNGHNHPJI;

	public const int EHJKECKCPCP = 7;

	private uint IEEGLALKCEP;

	public const int GGBEFGFMHLC = 8;

	private uint HEOOEMCMGLM;

	[DebuggerNonUserCode]
	public static MessageParser<LKABKKBJFDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MasterEntryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> PKCGOFDNHPM => PBMCNJAFJFJ;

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
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EIBILALLMAF
	{
		get
		{
			return IEEGLALKCEP;
		}
		set
		{
			IEEGLALKCEP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PMIPILNEJPJ
	{
		get
		{
			return HEOOEMCMGLM;
		}
		set
		{
			HEOOEMCMGLM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public RepeatedField<uint> LHJCAHEMOJK => PKCGOFDNHPM;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint EOCGNKMMAPK => BOEJKPDMCBH;

	public uint BLJABADIBLL => EIBILALLMAF;

	public uint JGICGAIJKKI => PMIPILNEJPJ;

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
			case 26u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 32u:
			case 34u:
				PBMCNJAFJFJ.AddEntriesFrom(NJLELAOLJLP, LKNOMPECEBA);
				break;
			case 40u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				EIBILALLMAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				PMIPILNEJPJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKABKKBJFDM);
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
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		num ^= PBMCNJAFJFJ.GetHashCode();
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (EIBILALLMAF != 0)
		{
			num ^= EIBILALLMAF.GetHashCode();
		}
		if (PMIPILNEJPJ != 0)
		{
			num ^= PMIPILNEJPJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LKABKKBJFDM()
	{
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
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		num += PBMCNJAFJFJ.CalculateSize(LKNOMPECEBA);
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (EIBILALLMAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIBILALLMAF);
		}
		if (PMIPILNEJPJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMIPILNEJPJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LKABKKBJFDM FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		PBMCNJAFJFJ.Add(FAGMGGJEEDO.PBMCNJAFJFJ);
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
		{
			BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
		}
		if (FAGMGGJEEDO.EIBILALLMAF != 0)
		{
			EIBILALLMAF = FAGMGGJEEDO.EIBILALLMAF;
		}
		if (FAGMGGJEEDO.PMIPILNEJPJ != 0)
		{
			PMIPILNEJPJ = FAGMGGJEEDO.PMIPILNEJPJ;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LKABKKBJFDM(LKABKKBJFDM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		PBMCNJAFJFJ = FAGMGGJEEDO.PBMCNJAFJFJ.Clone();
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		IEEGLALKCEP = FAGMGGJEEDO.IEEGLALKCEP;
		HEOOEMCMGLM = FAGMGGJEEDO.HEOOEMCMGLM;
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
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		PBMCNJAFJFJ.WriteTo(PIDKCNDGKEF, LKNOMPECEBA);
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (EIBILALLMAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EIBILALLMAF);
		}
		if (PMIPILNEJPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PMIPILNEJPJ);
		}
	}

	[DebuggerNonUserCode]
	public LKABKKBJFDM Clone()
	{
		return new LKABKKBJFDM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LKABKKBJFDM FAGMGGJEEDO)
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
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (!PBMCNJAFJFJ.Equals(FAGMGGJEEDO.PBMCNJAFJFJ))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (EIBILALLMAF != FAGMGGJEEDO.EIBILALLMAF)
		{
			return false;
		}
		if (PMIPILNEJPJ != FAGMGGJEEDO.PMIPILNEJPJ)
		{
			return false;
		}
		return true;
	}
}
