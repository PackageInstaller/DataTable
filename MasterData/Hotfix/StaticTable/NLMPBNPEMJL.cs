using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NLMPBNPEMJL : FNJFJGIKAEC, IMessage<NLMPBNPEMJL>, IMessage, IEquatable<NLMPBNPEMJL>, IDeepCloneable<NLMPBNPEMJL>
{
	private static readonly MessageParser<NLMPBNPEMJL> MMNJJHHIGGP = new MessageParser<NLMPBNPEMJL>(() => new NLMPBNPEMJL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HIKHBDAEHBC = 2;

	private JPKBLHJDOAI EEMFJGEEEHA;

	public const int HBGOFNHFGNK = 3;

	private string IJLNFFBALJC = "";

	public const int IFDGBIKAIDP = 4;

	private uint ECGNGHNHPJI;

	[DebuggerNonUserCode]
	public static MessageParser<NLMPBNPEMJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageSubHintReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI EIMFKKINHMG
	{
		get
		{
			return EEMFJGEEEHA;
		}
		set
		{
			EEMFJGEEEHA = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI NHIJNFCHPLL => EIMFKKINHMG;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint EOCGNKMMAPK => BOEJKPDMCBH;

	[DebuggerNonUserCode]
	public bool Equals(NLMPBNPEMJL FAGMGGJEEDO)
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
		if (!object.Equals(EIMFKKINHMG, FAGMGGJEEDO.EIMFKKINHMG))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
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
		if (EEMFJGEEEHA != null)
		{
			num ^= EIMFKKINHMG.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NLMPBNPEMJL(NLMPBNPEMJL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EIMFKKINHMG = ((FAGMGGJEEDO.EEMFJGEEEHA != null) ? FAGMGGJEEDO.EIMFKKINHMG.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
	}

	[DebuggerNonUserCode]
	public NLMPBNPEMJL Clone()
	{
		return new NLMPBNPEMJL(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EEMFJGEEEHA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EIMFKKINHMG);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLMPBNPEMJL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EEMFJGEEEHA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(EIMFKKINHMG);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NLMPBNPEMJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EEMFJGEEEHA != null)
		{
			if (EEMFJGEEEHA == null)
			{
				EEMFJGEEEHA = new JPKBLHJDOAI();
			}
			EIMFKKINHMG.MergeFrom(FAGMGGJEEDO.EIMFKKINHMG);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
		{
			BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
		}
	}

	[DebuggerNonUserCode]
	public NLMPBNPEMJL()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				if (EEMFJGEEEHA == null)
				{
					EEMFJGEEEHA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EEMFJGEEEHA);
				break;
			case 26u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
