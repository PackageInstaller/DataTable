using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PMOGLJBMKBB : FNJFJGIKAEC, IMessage<PMOGLJBMKBB>, IMessage, IEquatable<PMOGLJBMKBB>, IDeepCloneable<PMOGLJBMKBB>
{
	private static readonly MessageParser<PMOGLJBMKBB> MMNJJHHIGGP = new MessageParser<PMOGLJBMKBB>(() => new PMOGLJBMKBB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GBDHDCOKKAH = 2;

	private uint HCOJDKJBFPP;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int JMGNMPKKPIC = 4;

	private JPKBLHJDOAI POJIIGACOCO;

	public const int ELLPACDMBCJ = 5;

	private JPKBLHJDOAI ADINFIKCFEL;

	public const int HMPDEHOLOLG = 6;

	private JPKBLHJDOAI MGIOEKEDFIA;

	public const int KEOHOFFAGML = 7;

	private uint IGHDLKEMOPI;

	[DebuggerNonUserCode]
	public static MessageParser<PMOGLJBMKBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSystemQuestAchievementReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EGMMPPMFOHG
	{
		get
		{
			return HCOJDKJBFPP;
		}
		set
		{
			HCOJDKJBFPP = value;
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
	public JPKBLHJDOAI OCFGMBHFMNC
	{
		get
		{
			return POJIIGACOCO;
		}
		set
		{
			POJIIGACOCO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ANJCEOMLNNJ
	{
		get
		{
			return ADINFIKCFEL;
		}
		set
		{
			ADINFIKCFEL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FKEEFAPCCMK
	{
		get
		{
			return MGIOEKEDFIA;
		}
		set
		{
			MGIOEKEDFIA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DPIEMOMHFCK
	{
		get
		{
			return IGHDLKEMOPI;
		}
		set
		{
			IGHDLKEMOPI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EAHLKOBOILN => EGMMPPMFOHG;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI DKABCNAEKCG => OCFGMBHFMNC;

	public JPKBLHJDOAI KBAMPPCDABH => ANJCEOMLNNJ;

	public JPKBLHJDOAI FJAGNMDBGLK => FKEEFAPCCMK;

	public uint FKBFAFLKBPB => DPIEMOMHFCK;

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
				EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (POJIIGACOCO == null)
				{
					POJIIGACOCO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(POJIIGACOCO);
				break;
			case 42u:
				if (ADINFIKCFEL == null)
				{
					ADINFIKCFEL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ADINFIKCFEL);
				break;
			case 50u:
				if (MGIOEKEDFIA == null)
				{
					MGIOEKEDFIA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MGIOEKEDFIA);
				break;
			case 56u:
				DPIEMOMHFCK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PMOGLJBMKBB FAGMGGJEEDO)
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
		if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(OCFGMBHFMNC, FAGMGGJEEDO.OCFGMBHFMNC))
		{
			return false;
		}
		if (!object.Equals(ANJCEOMLNNJ, FAGMGGJEEDO.ANJCEOMLNNJ))
		{
			return false;
		}
		if (!object.Equals(FKEEFAPCCMK, FAGMGGJEEDO.FKEEFAPCCMK))
		{
			return false;
		}
		if (DPIEMOMHFCK != FAGMGGJEEDO.DPIEMOMHFCK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PMOGLJBMKBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
		{
			EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.POJIIGACOCO != null)
		{
			if (POJIIGACOCO == null)
			{
				POJIIGACOCO = new JPKBLHJDOAI();
			}
			OCFGMBHFMNC.MergeFrom(FAGMGGJEEDO.OCFGMBHFMNC);
		}
		if (FAGMGGJEEDO.ADINFIKCFEL != null)
		{
			if (ADINFIKCFEL == null)
			{
				ADINFIKCFEL = new JPKBLHJDOAI();
			}
			ANJCEOMLNNJ.MergeFrom(FAGMGGJEEDO.ANJCEOMLNNJ);
		}
		if (FAGMGGJEEDO.MGIOEKEDFIA != null)
		{
			if (MGIOEKEDFIA == null)
			{
				MGIOEKEDFIA = new JPKBLHJDOAI();
			}
			FKEEFAPCCMK.MergeFrom(FAGMGGJEEDO.FKEEFAPCCMK);
		}
		if (FAGMGGJEEDO.DPIEMOMHFCK != 0)
		{
			DPIEMOMHFCK = FAGMGGJEEDO.DPIEMOMHFCK;
		}
	}

	[DebuggerNonUserCode]
	public PMOGLJBMKBB Clone()
	{
		return new PMOGLJBMKBB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (EGMMPPMFOHG != 0)
		{
			num ^= EGMMPPMFOHG.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (POJIIGACOCO != null)
		{
			num ^= OCFGMBHFMNC.GetHashCode();
		}
		if (ADINFIKCFEL != null)
		{
			num ^= ANJCEOMLNNJ.GetHashCode();
		}
		if (MGIOEKEDFIA != null)
		{
			num ^= FKEEFAPCCMK.GetHashCode();
		}
		if (DPIEMOMHFCK != 0)
		{
			num ^= DPIEMOMHFCK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PMOGLJBMKBB(PMOGLJBMKBB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		OCFGMBHFMNC = ((FAGMGGJEEDO.POJIIGACOCO != null) ? FAGMGGJEEDO.OCFGMBHFMNC.Clone() : null);
		ANJCEOMLNNJ = ((FAGMGGJEEDO.ADINFIKCFEL != null) ? FAGMGGJEEDO.ANJCEOMLNNJ.Clone() : null);
		FKEEFAPCCMK = ((FAGMGGJEEDO.MGIOEKEDFIA != null) ? FAGMGGJEEDO.FKEEFAPCCMK.Clone() : null);
		IGHDLKEMOPI = FAGMGGJEEDO.IGHDLKEMOPI;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EGMMPPMFOHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (POJIIGACOCO != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(OCFGMBHFMNC);
		}
		if (ADINFIKCFEL != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(ANJCEOMLNNJ);
		}
		if (MGIOEKEDFIA != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(FKEEFAPCCMK);
		}
		if (DPIEMOMHFCK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(DPIEMOMHFCK);
		}
	}

	[DebuggerNonUserCode]
	public PMOGLJBMKBB()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PMOGLJBMKBB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EGMMPPMFOHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (POJIIGACOCO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OCFGMBHFMNC);
		}
		if (ADINFIKCFEL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ANJCEOMLNNJ);
		}
		if (MGIOEKEDFIA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FKEEFAPCCMK);
		}
		if (DPIEMOMHFCK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPIEMOMHFCK);
		}
		return num;
	}
}
