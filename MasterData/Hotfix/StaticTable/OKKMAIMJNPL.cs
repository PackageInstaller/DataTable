using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OKKMAIMJNPL : FNJFJGIKAEC, IMessage<OKKMAIMJNPL>, IMessage, IEquatable<OKKMAIMJNPL>, IDeepCloneable<OKKMAIMJNPL>
{
	private static readonly MessageParser<OKKMAIMJNPL> MMNJJHHIGGP = new MessageParser<OKKMAIMJNPL>(() => new OKKMAIMJNPL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OEDOIBJDOML = 2;

	private int MMKPDNGLIKJ;

	public const int EMFHGFMOPBK = 3;

	private static readonly FieldCodec<uint> JMALJLBBFCL = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> DBPDBDBKGKJ = new RepeatedField<uint>();

	public const int DNJFCCEFLGO = 4;

	private uint EMMHMAKDJEA;

	public const int CGEGNIEBHJC = 5;

	private int PPDKKCCNANE;

	public const int LLMJCBECOLP = 6;

	private uint EMCFGGHMOND;

	[DebuggerNonUserCode]
	public static MessageParser<OKKMAIMJNPL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleGodReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int OCDBEMKEIPD
	{
		get
		{
			return MMKPDNGLIKJ;
		}
		set
		{
			MMKPDNGLIKJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> INPCOFHJHIA => DBPDBDBKGKJ;

	[DebuggerNonUserCode]
	public uint CNKAPIOBDKI
	{
		get
		{
			return EMMHMAKDJEA;
		}
		set
		{
			EMMHMAKDJEA = value;
		}
	}

	[DebuggerNonUserCode]
	public int NCNPMJOGNDD
	{
		get
		{
			return PPDKKCCNANE;
		}
		set
		{
			PPDKKCCNANE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BGNGHDPGLFL
	{
		get
		{
			return EMCFGGHMOND;
		}
		set
		{
			EMCFGGHMOND = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int DNODFMAFGGN => OCDBEMKEIPD;

	public RepeatedField<uint> AFOODPIFHKD => INPCOFHJHIA;

	public uint EOOJNLOIJMP => CNKAPIOBDKI;

	public int IFKDLLGCALO => NCNPMJOGNDD;

	public uint FEEFMPNHIOM => BGNGHDPGLFL;

	[DebuggerNonUserCode]
	public OKKMAIMJNPL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OKKMAIMJNPL FAGMGGJEEDO)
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
		if (OCDBEMKEIPD != FAGMGGJEEDO.OCDBEMKEIPD)
		{
			return false;
		}
		if (!DBPDBDBKGKJ.Equals(FAGMGGJEEDO.DBPDBDBKGKJ))
		{
			return false;
		}
		if (CNKAPIOBDKI != FAGMGGJEEDO.CNKAPIOBDKI)
		{
			return false;
		}
		if (NCNPMJOGNDD != FAGMGGJEEDO.NCNPMJOGNDD)
		{
			return false;
		}
		if (BGNGHDPGLFL != FAGMGGJEEDO.BGNGHDPGLFL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OKKMAIMJNPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OCDBEMKEIPD != 0)
			{
				OCDBEMKEIPD = FAGMGGJEEDO.OCDBEMKEIPD;
			}
			DBPDBDBKGKJ.Add(FAGMGGJEEDO.DBPDBDBKGKJ);
			if (FAGMGGJEEDO.CNKAPIOBDKI != 0)
			{
				CNKAPIOBDKI = FAGMGGJEEDO.CNKAPIOBDKI;
			}
			if (FAGMGGJEEDO.NCNPMJOGNDD != 0)
			{
				NCNPMJOGNDD = FAGMGGJEEDO.NCNPMJOGNDD;
			}
			if (FAGMGGJEEDO.BGNGHDPGLFL != 0)
			{
				BGNGHDPGLFL = FAGMGGJEEDO.BGNGHDPGLFL;
			}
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
		if (OCDBEMKEIPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OCDBEMKEIPD);
		}
		num += DBPDBDBKGKJ.CalculateSize(JMALJLBBFCL);
		if (CNKAPIOBDKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNKAPIOBDKI);
		}
		if (NCNPMJOGNDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NCNPMJOGNDD);
		}
		if (BGNGHDPGLFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BGNGHDPGLFL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				OCDBEMKEIPD = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
			case 26u:
				DBPDBDBKGKJ.AddEntriesFrom(NJLELAOLJLP, JMALJLBBFCL);
				break;
			case 32u:
				CNKAPIOBDKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NCNPMJOGNDD = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				BGNGHDPGLFL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OKKMAIMJNPL(OKKMAIMJNPL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MMKPDNGLIKJ = FAGMGGJEEDO.MMKPDNGLIKJ;
		DBPDBDBKGKJ = FAGMGGJEEDO.DBPDBDBKGKJ.Clone();
		EMMHMAKDJEA = FAGMGGJEEDO.EMMHMAKDJEA;
		PPDKKCCNANE = FAGMGGJEEDO.PPDKKCCNANE;
		EMCFGGHMOND = FAGMGGJEEDO.EMCFGGHMOND;
	}

	[DebuggerNonUserCode]
	public OKKMAIMJNPL Clone()
	{
		return new OKKMAIMJNPL(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKKMAIMJNPL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OCDBEMKEIPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(OCDBEMKEIPD);
		}
		DBPDBDBKGKJ.WriteTo(PIDKCNDGKEF, JMALJLBBFCL);
		if (CNKAPIOBDKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CNKAPIOBDKI);
		}
		if (NCNPMJOGNDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(NCNPMJOGNDD);
		}
		if (BGNGHDPGLFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BGNGHDPGLFL);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OCDBEMKEIPD != 0)
		{
			num ^= OCDBEMKEIPD.GetHashCode();
		}
		num ^= DBPDBDBKGKJ.GetHashCode();
		if (CNKAPIOBDKI != 0)
		{
			num ^= CNKAPIOBDKI.GetHashCode();
		}
		if (NCNPMJOGNDD != 0)
		{
			num ^= NCNPMJOGNDD.GetHashCode();
		}
		if (BGNGHDPGLFL != 0)
		{
			num ^= BGNGHDPGLFL.GetHashCode();
		}
		return num;
	}
}
