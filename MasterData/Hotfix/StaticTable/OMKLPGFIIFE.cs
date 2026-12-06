using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OMKLPGFIIFE : FNJFJGIKAEC, IMessage<OMKLPGFIIFE>, IMessage, IEquatable<OMKLPGFIIFE>, IDeepCloneable<OMKLPGFIIFE>
{
	private static readonly MessageParser<OMKLPGFIIFE> MMNJJHHIGGP = new MessageParser<OMKLPGFIIFE>(() => new OMKLPGFIIFE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OFJJDDOEBAP = 2;

	private uint HJPHIGGLCOB;

	public const int JKDIFLCEFCE = 3;

	private uint AJCAOLCPKLJ;

	public const int HFPIDAEOCLJ = 4;

	private uint PLDEOKLBNKJ;

	public const int AHJEKCEANEL = 5;

	private string AOEAMMBCGIJ = "";

	public const int JMLDLAJCMGC = 6;

	private string DHINIKIKJCL = "";

	public const int JOICBJOMAPM = 7;

	private string ACLFDNLMKJE = "";

	public const int MLHIFPCKNOK = 8;

	private string CNKJOAOBECL = "";

	[DebuggerNonUserCode]
	public static MessageParser<OMKLPGFIIFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormRoomskinReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BANDPFPIJAN
	{
		get
		{
			return HJPHIGGLCOB;
		}
		set
		{
			HJPHIGGLCOB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BDFOCHGIHLA
	{
		get
		{
			return AJCAOLCPKLJ;
		}
		set
		{
			AJCAOLCPKLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OCCIMDDLKPD
	{
		get
		{
			return PLDEOKLBNKJ;
		}
		set
		{
			PLDEOKLBNKJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string JOIKMLLLAEF
	{
		get
		{
			return AOEAMMBCGIJ;
		}
		set
		{
			AOEAMMBCGIJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JJAFCNKNKDJ
	{
		get
		{
			return DHINIKIKJCL;
		}
		set
		{
			DHINIKIKJCL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NBANNKLOMKB
	{
		get
		{
			return ACLFDNLMKJE;
		}
		set
		{
			ACLFDNLMKJE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EMCLNEAGEIO
	{
		get
		{
			return CNKJOAOBECL;
		}
		set
		{
			CNKJOAOBECL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HDBIFGGEIDB => BANDPFPIJAN;

	public uint FDDMBOMMIPI => BDFOCHGIHLA;

	public uint GKALLAHBKGF => OCCIMDDLKPD;

	public string NHAEAEKJOCF => JOIKMLLLAEF;

	public string JDFDGHPFPKE => JJAFCNKNKDJ;

	public string BCMCGIJJJAI => NBANNKLOMKB;

	public string PHNCGIODPGD => EMCLNEAGEIO;

	[DebuggerNonUserCode]
	public OMKLPGFIIFE(OMKLPGFIIFE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HJPHIGGLCOB = FAGMGGJEEDO.HJPHIGGLCOB;
		AJCAOLCPKLJ = FAGMGGJEEDO.AJCAOLCPKLJ;
		PLDEOKLBNKJ = FAGMGGJEEDO.PLDEOKLBNKJ;
		AOEAMMBCGIJ = FAGMGGJEEDO.AOEAMMBCGIJ;
		DHINIKIKJCL = FAGMGGJEEDO.DHINIKIKJCL;
		ACLFDNLMKJE = FAGMGGJEEDO.ACLFDNLMKJE;
		CNKJOAOBECL = FAGMGGJEEDO.CNKJOAOBECL;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMKLPGFIIFE);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BANDPFPIJAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BANDPFPIJAN);
		}
		if (BDFOCHGIHLA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDFOCHGIHLA);
		}
		if (OCCIMDDLKPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCCIMDDLKPD);
		}
		if (JOIKMLLLAEF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JOIKMLLLAEF);
		}
		if (JJAFCNKNKDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJAFCNKNKDJ);
		}
		if (NBANNKLOMKB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NBANNKLOMKB);
		}
		if (EMCLNEAGEIO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EMCLNEAGEIO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OMKLPGFIIFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BANDPFPIJAN != 0)
			{
				BANDPFPIJAN = FAGMGGJEEDO.BANDPFPIJAN;
			}
			if (FAGMGGJEEDO.BDFOCHGIHLA != 0)
			{
				BDFOCHGIHLA = FAGMGGJEEDO.BDFOCHGIHLA;
			}
			if (FAGMGGJEEDO.OCCIMDDLKPD != 0)
			{
				OCCIMDDLKPD = FAGMGGJEEDO.OCCIMDDLKPD;
			}
			if (FAGMGGJEEDO.JOIKMLLLAEF.Length != 0)
			{
				JOIKMLLLAEF = FAGMGGJEEDO.JOIKMLLLAEF;
			}
			if (FAGMGGJEEDO.JJAFCNKNKDJ.Length != 0)
			{
				JJAFCNKNKDJ = FAGMGGJEEDO.JJAFCNKNKDJ;
			}
			if (FAGMGGJEEDO.NBANNKLOMKB.Length != 0)
			{
				NBANNKLOMKB = FAGMGGJEEDO.NBANNKLOMKB;
			}
			if (FAGMGGJEEDO.EMCLNEAGEIO.Length != 0)
			{
				EMCLNEAGEIO = FAGMGGJEEDO.EMCLNEAGEIO;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OMKLPGFIIFE FAGMGGJEEDO)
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
		if (BANDPFPIJAN != FAGMGGJEEDO.BANDPFPIJAN)
		{
			return false;
		}
		if (BDFOCHGIHLA != FAGMGGJEEDO.BDFOCHGIHLA)
		{
			return false;
		}
		if (OCCIMDDLKPD != FAGMGGJEEDO.OCCIMDDLKPD)
		{
			return false;
		}
		if (JOIKMLLLAEF != FAGMGGJEEDO.JOIKMLLLAEF)
		{
			return false;
		}
		if (JJAFCNKNKDJ != FAGMGGJEEDO.JJAFCNKNKDJ)
		{
			return false;
		}
		if (NBANNKLOMKB != FAGMGGJEEDO.NBANNKLOMKB)
		{
			return false;
		}
		if (EMCLNEAGEIO != FAGMGGJEEDO.EMCLNEAGEIO)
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
		if (BANDPFPIJAN != 0)
		{
			num ^= BANDPFPIJAN.GetHashCode();
		}
		if (BDFOCHGIHLA != 0)
		{
			num ^= BDFOCHGIHLA.GetHashCode();
		}
		if (OCCIMDDLKPD != 0)
		{
			num ^= OCCIMDDLKPD.GetHashCode();
		}
		if (JOIKMLLLAEF.Length != 0)
		{
			num ^= JOIKMLLLAEF.GetHashCode();
		}
		if (JJAFCNKNKDJ.Length != 0)
		{
			num ^= JJAFCNKNKDJ.GetHashCode();
		}
		if (NBANNKLOMKB.Length != 0)
		{
			num ^= NBANNKLOMKB.GetHashCode();
		}
		if (EMCLNEAGEIO.Length != 0)
		{
			num ^= EMCLNEAGEIO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OMKLPGFIIFE Clone()
	{
		return new OMKLPGFIIFE(this);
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
				BANDPFPIJAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BDFOCHGIHLA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OCCIMDDLKPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				JOIKMLLLAEF = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				JJAFCNKNKDJ = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				NBANNKLOMKB = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				EMCLNEAGEIO = NJLELAOLJLP.ReadString();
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
		if (BANDPFPIJAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BANDPFPIJAN);
		}
		if (BDFOCHGIHLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BDFOCHGIHLA);
		}
		if (OCCIMDDLKPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OCCIMDDLKPD);
		}
		if (JOIKMLLLAEF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JOIKMLLLAEF);
		}
		if (JJAFCNKNKDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(JJAFCNKNKDJ);
		}
		if (NBANNKLOMKB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(NBANNKLOMKB);
		}
		if (EMCLNEAGEIO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(EMCLNEAGEIO);
		}
	}

	[DebuggerNonUserCode]
	public OMKLPGFIIFE()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
