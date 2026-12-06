using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using LogEngine;

public sealed class IONNCKCMKIG : FNJFJGIKAEC, IMessage<IONNCKCMKIG>, IMessage, IEquatable<IONNCKCMKIG>, IDeepCloneable<IONNCKCMKIG>
{
	private static readonly MessageParser<IONNCKCMKIG> MMNJJHHIGGP = new MessageParser<IONNCKCMKIG>(() => new IONNCKCMKIG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ENKEAJJFBOI = 2;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int MJDCNPFJDEC = 3;

	private JPKBLHJDOAI MCMBDLHJEJP;

	public const int FFADOFCMFOL = 4;

	private string KNOKDNKNLJP = "";

	public const int OHDLDDKACKN = 5;

	private uint OHEKKFEFIIN;

	public const int NBPMIHJEENK = 6;

	private uint EPKPIJGNCJO;

	private bool NLIGBABFHLN;

	private float IFDLPLGAAKG;

	private float AGBHPOIBLCH;

	[DebuggerNonUserCode]
	public static MessageParser<IONNCKCMKIG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarBattleSupplyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI IPBNAPJIKEA
	{
		get
		{
			return MCMBDLHJEJP;
		}
		set
		{
			MCMBDLHJEJP = value;
		}
	}

	[DebuggerNonUserCode]
	public string DGFBFNHFJHE
	{
		get
		{
			return KNOKDNKNLJP;
		}
		set
		{
			KNOKDNKNLJP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FLFELAECCDH
	{
		get
		{
			return EPKPIJGNCJO;
		}
		set
		{
			EPKPIJGNCJO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public JPKBLHJDOAI IHIMGLIADIF => IPBNAPJIKEA;

	public string KPIPOECKHJB => DGFBFNHFJHE;

	public uint PLDNADKNAIA => KMJFHKHIHJC;

	public uint IMHGDOMAEPL => FLFELAECCDH;

	[DebuggerNonUserCode]
	public void MergeFrom(IONNCKCMKIG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.MCMBDLHJEJP != null)
		{
			if (MCMBDLHJEJP == null)
			{
				MCMBDLHJEJP = new JPKBLHJDOAI();
			}
			IPBNAPJIKEA.MergeFrom(FAGMGGJEEDO.IPBNAPJIKEA);
		}
		if (FAGMGGJEEDO.DGFBFNHFJHE.Length != 0)
		{
			DGFBFNHFJHE = FAGMGGJEEDO.DGFBFNHFJHE;
		}
		if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
		{
			KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
		}
		if (FAGMGGJEEDO.FLFELAECCDH != 0)
		{
			FLFELAECCDH = FAGMGGJEEDO.FLFELAECCDH;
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
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (MCMBDLHJEJP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IPBNAPJIKEA);
		}
		if (DGFBFNHFJHE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DGFBFNHFJHE);
		}
		if (KMJFHKHIHJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMJFHKHIHJC);
		}
		if (FLFELAECCDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLFELAECCDH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IONNCKCMKIG);
	}

	[DebuggerNonUserCode]
	public bool Equals(IONNCKCMKIG FAGMGGJEEDO)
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
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (!object.Equals(IPBNAPJIKEA, FAGMGGJEEDO.IPBNAPJIKEA))
		{
			return false;
		}
		if (DGFBFNHFJHE != FAGMGGJEEDO.DGFBFNHFJHE)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (FLFELAECCDH != FAGMGGJEEDO.FLFELAECCDH)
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
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (MCMBDLHJEJP != null)
		{
			num ^= IPBNAPJIKEA.GetHashCode();
		}
		if (DGFBFNHFJHE.Length != 0)
		{
			num ^= DGFBFNHFJHE.GetHashCode();
		}
		if (KMJFHKHIHJC != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (FLFELAECCDH != 0)
		{
			num ^= FLFELAECCDH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IONNCKCMKIG()
	{
	}

	[DebuggerNonUserCode]
	public IONNCKCMKIG(IONNCKCMKIG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		IPBNAPJIKEA = ((FAGMGGJEEDO.MCMBDLHJEJP != null) ? FAGMGGJEEDO.IPBNAPJIKEA.Clone() : null);
		KNOKDNKNLJP = FAGMGGJEEDO.KNOKDNKNLJP;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		EPKPIJGNCJO = FAGMGGJEEDO.EPKPIJGNCJO;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (MCMBDLHJEJP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(IPBNAPJIKEA);
		}
		if (DGFBFNHFJHE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DGFBFNHFJHE);
		}
		if (KMJFHKHIHJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KMJFHKHIHJC);
		}
		if (FLFELAECCDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FLFELAECCDH);
		}
	}

	[DebuggerNonUserCode]
	public IONNCKCMKIG Clone()
	{
		return new IONNCKCMKIG(this);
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
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 26u:
				if (MCMBDLHJEJP == null)
				{
					MCMBDLHJEJP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MCMBDLHJEJP);
				break;
			case 34u:
				DGFBFNHFJHE = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FLFELAECCDH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public bool BMOKIEHACKI(float BLJABADIBLL)
	{
		if (!NLIGBABFHLN)
		{
			MPODFNDHHLB();
		}
		if (BLJABADIBLL >= IFDLPLGAAKG)
		{
			return BLJABADIBLL < AGBHPOIBLCH;
		}
		return false;
	}

	private void MPODFNDHHLB()
	{
		string[] array = KPIPOECKHJB.Split(':');
		if (array.Length != 2)
		{
			LoggerHelper.Error("[GuildwarBattleSupply]无效的战力区间配置：" + KPIPOECKHJB);
		}
		else if (!float.TryParse(array[0], out IFDLPLGAAKG))
		{
			IFDLPLGAAKG = 0f;
			LoggerHelper.Error("[GuildwarBattleSupply]无效的战力区间配置：" + KPIPOECKHJB);
		}
		else if (!float.TryParse(array[1], out AGBHPOIBLCH))
		{
			AGBHPOIBLCH = 0f;
			LoggerHelper.Error("[GuildwarBattleSupply]无效的战力区间配置：" + KPIPOECKHJB);
		}
		else
		{
			NLIGBABFHLN = true;
		}
	}
}
