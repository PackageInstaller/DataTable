using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JJOLILAMJBD : FNJFJGIKAEC, IMessage<JJOLILAMJBD>, IMessage, IEquatable<JJOLILAMJBD>, IDeepCloneable<JJOLILAMJBD>
{
	private static readonly MessageParser<JJOLILAMJBD> MMNJJHHIGGP = new MessageParser<JJOLILAMJBD>(() => new JJOLILAMJBD());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int ENKEAJJFBOI = 2;

	private string LMEHGECIPPP = "";

	public const int JJLMDDNPIKG = 3;

	private int IGPBMCCLFOI;

	public const int NIEPPNFDODP = 4;

	private string MEPJLDDBBBP = "";

	public const int OHDLDDKACKN = 5;

	private static readonly FieldCodec<int> ABKHCAMOHPO = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> OHEKKFEFIIN = new RepeatedField<int>();

	public const int MGELNDPDEPP = 6;

	private static readonly MapField<int, int>.Codec JHFHCCLIGJH = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 50u);

	private readonly MapField<int, int> CJKPJIEGBPM = new MapField<int, int>();

	public const int ECKECIBJHCI = 7;

	private double BJDMHGMOCKL;

	public const int HHBMKPECFJC = 8;

	private uint CLLNMGDDACI;

	public const int JPNPOLJLIGJ = 9;

	private string GCJFHLGCJEP = "";

	public const int ONDBDMNBJLM = 10;

	private static readonly FieldCodec<int> PFHLBPAOFLG = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> KJNLHPJOIAL = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<JJOLILAMJBD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsEnemyBuffReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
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
	public string LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BHJJHABHLIL
	{
		get
		{
			return IGPBMCCLFOI;
		}
		set
		{
			IGPBMCCLFOI = value;
		}
	}

	[DebuggerNonUserCode]
	public string PNOOLPOHLFB
	{
		get
		{
			return MEPJLDDBBBP;
		}
		set
		{
			MEPJLDDBBBP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> KMJFHKHIHJC => OHEKKFEFIIN;

	[DebuggerNonUserCode]
	public MapField<int, int> FJANBMCKOFI => CJKPJIEGBPM;

	[DebuggerNonUserCode]
	public double FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint APNJGHJGDPP
	{
		get
		{
			return CLLNMGDDACI;
		}
		set
		{
			CLLNMGDDACI = value;
		}
	}

	[DebuggerNonUserCode]
	public string FLCGMDDPFOL
	{
		get
		{
			return GCJFHLGCJEP;
		}
		set
		{
			GCJFHLGCJEP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GIJACPNFDLI => KJNLHPJOIAL;

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public int MGECHKNIMJO => BHJJHABHLIL;

	public string FKDELIJPIEH => PNOOLPOHLFB;

	public RepeatedField<int> PLDNADKNAIA => KMJFHKHIHJC;

	public MapField<int, int> BEMKALNIKBP => FJANBMCKOFI;

	public double LMPKNNDBFFF => FJGEBJEBPJG;

	public uint OHOKMCJHPDP => APNJGHJGDPP;

	public string NOBNKIMLHNG => FLCGMDDPFOL;

	public RepeatedField<int> AOILIMPLLND => GIJACPNFDLI;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JJOLILAMJBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
			{
				LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
			}
			if (FAGMGGJEEDO.BHJJHABHLIL != 0)
			{
				BHJJHABHLIL = FAGMGGJEEDO.BHJJHABHLIL;
			}
			if (FAGMGGJEEDO.PNOOLPOHLFB.Length != 0)
			{
				PNOOLPOHLFB = FAGMGGJEEDO.PNOOLPOHLFB;
			}
			OHEKKFEFIIN.Add(FAGMGGJEEDO.OHEKKFEFIIN);
			CJKPJIEGBPM.Add(FAGMGGJEEDO.CJKPJIEGBPM);
			if (FAGMGGJEEDO.FJGEBJEBPJG != 0.0)
			{
				FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
			}
			if (FAGMGGJEEDO.APNJGHJGDPP != 0)
			{
				APNJGHJGDPP = FAGMGGJEEDO.APNJGHJGDPP;
			}
			if (FAGMGGJEEDO.FLCGMDDPFOL.Length != 0)
			{
				FLCGMDDPFOL = FAGMGGJEEDO.FLCGMDDPFOL;
			}
			KJNLHPJOIAL.Add(FAGMGGJEEDO.KJNLHPJOIAL);
		}
	}

	[DebuggerNonUserCode]
	public JJOLILAMJBD(JJOLILAMJBD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		IGPBMCCLFOI = FAGMGGJEEDO.IGPBMCCLFOI;
		MEPJLDDBBBP = FAGMGGJEEDO.MEPJLDDBBBP;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN.Clone();
		CJKPJIEGBPM = FAGMGGJEEDO.CJKPJIEGBPM.Clone();
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		CLLNMGDDACI = FAGMGGJEEDO.CLLNMGDDACI;
		GCJFHLGCJEP = FAGMGGJEEDO.GCJFHLGCJEP;
		KJNLHPJOIAL = FAGMGGJEEDO.KJNLHPJOIAL.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (BHJJHABHLIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BHJJHABHLIL);
		}
		if (PNOOLPOHLFB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PNOOLPOHLFB);
		}
		num += OHEKKFEFIIN.CalculateSize(ABKHCAMOHPO);
		num += CJKPJIEGBPM.CalculateSize(JHFHCCLIGJH);
		if (FJGEBJEBPJG != 0.0)
		{
			num += 9;
		}
		if (APNJGHJGDPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APNJGHJGDPP);
		}
		if (FLCGMDDPFOL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FLCGMDDPFOL);
		}
		return num + KJNLHPJOIAL.CalculateSize(PFHLBPAOFLG);
	}

	[DebuggerNonUserCode]
	public bool Equals(JJOLILAMJBD FAGMGGJEEDO)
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
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (BHJJHABHLIL != FAGMGGJEEDO.BHJJHABHLIL)
		{
			return false;
		}
		if (PNOOLPOHLFB != FAGMGGJEEDO.PNOOLPOHLFB)
		{
			return false;
		}
		if (!OHEKKFEFIIN.Equals(FAGMGGJEEDO.OHEKKFEFIIN))
		{
			return false;
		}
		if (!FJANBMCKOFI.Equals(FAGMGGJEEDO.FJANBMCKOFI))
		{
			return false;
		}
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		if (APNJGHJGDPP != FAGMGGJEEDO.APNJGHJGDPP)
		{
			return false;
		}
		if (FLCGMDDPFOL != FAGMGGJEEDO.FLCGMDDPFOL)
		{
			return false;
		}
		if (!KJNLHPJOIAL.Equals(FAGMGGJEEDO.KJNLHPJOIAL))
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
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (BHJJHABHLIL != 0)
		{
			num ^= BHJJHABHLIL.GetHashCode();
		}
		if (PNOOLPOHLFB.Length != 0)
		{
			num ^= PNOOLPOHLFB.GetHashCode();
		}
		num ^= OHEKKFEFIIN.GetHashCode();
		num ^= FJANBMCKOFI.GetHashCode();
		if (FJGEBJEBPJG != 0.0)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		if (APNJGHJGDPP != 0)
		{
			num ^= APNJGHJGDPP.GetHashCode();
		}
		if (FLCGMDDPFOL.Length != 0)
		{
			num ^= FLCGMDDPFOL.GetHashCode();
		}
		return num ^ KJNLHPJOIAL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (BHJJHABHLIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(BHJJHABHLIL);
		}
		if (PNOOLPOHLFB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(PNOOLPOHLFB);
		}
		OHEKKFEFIIN.WriteTo(PIDKCNDGKEF, ABKHCAMOHPO);
		CJKPJIEGBPM.WriteTo(PIDKCNDGKEF, JHFHCCLIGJH);
		if (FJGEBJEBPJG != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(57);
			PIDKCNDGKEF.WriteDouble(FJGEBJEBPJG);
		}
		if (APNJGHJGDPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(APNJGHJGDPP);
		}
		if (FLCGMDDPFOL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(FLCGMDDPFOL);
		}
		KJNLHPJOIAL.WriteTo(PIDKCNDGKEF, PFHLBPAOFLG);
	}

	[DebuggerNonUserCode]
	public JJOLILAMJBD Clone()
	{
		return new JJOLILAMJBD(this);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				BHJJHABHLIL = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				PNOOLPOHLFB = NJLELAOLJLP.ReadString();
				break;
			case 40u:
			case 42u:
				OHEKKFEFIIN.AddEntriesFrom(NJLELAOLJLP, ABKHCAMOHPO);
				break;
			case 50u:
				CJKPJIEGBPM.AddEntriesFrom(NJLELAOLJLP, JHFHCCLIGJH);
				break;
			case 57u:
				FJGEBJEBPJG = NJLELAOLJLP.ReadDouble();
				break;
			case 64u:
				APNJGHJGDPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				FLCGMDDPFOL = NJLELAOLJLP.ReadString();
				break;
			case 80u:
			case 82u:
				KJNLHPJOIAL.AddEntriesFrom(NJLELAOLJLP, PFHLBPAOFLG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JJOLILAMJBD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJOLILAMJBD);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
