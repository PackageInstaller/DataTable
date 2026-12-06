using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PJGPOJDKCLG : FNJFJGIKAEC, IMessage<PJGPOJDKCLG>, IMessage, IEquatable<PJGPOJDKCLG>, IDeepCloneable<PJGPOJDKCLG>
{
	private static readonly MessageParser<PJGPOJDKCLG> MMNJJHHIGGP = new MessageParser<PJGPOJDKCLG>(() => new PJGPOJDKCLG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BBEFBILEDIE = 2;

	private uint CCPNOIKFNEA;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int FGLNKOMNFAA = 4;

	private JPKBLHJDOAI FCOJBMPHJFD;

	public const int EAJAAJCJIPE = 5;

	private uint JAGCAKOHMGF;

	public const int ILBBHNCHACP = 6;

	private uint DLAIHLONEDH;

	public const int LHFJMKNABAP = 7;

	private string MOLLDCCBAMP = "";

	[DebuggerNonUserCode]
	public static MessageParser<PJGPOJDKCLG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookIllustrationsLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JJABICODADJ
	{
		get
		{
			return CCPNOIKFNEA;
		}
		set
		{
			CCPNOIKFNEA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CLEPCENDDDA
	{
		get
		{
			return FCOJBMPHJFD;
		}
		set
		{
			FCOJBMPHJFD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BMEIDPOBFAE
	{
		get
		{
			return JAGCAKOHMGF;
		}
		set
		{
			JAGCAKOHMGF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GJJAJOADEGG
	{
		get
		{
			return DLAIHLONEDH;
		}
		set
		{
			DLAIHLONEDH = value;
		}
	}

	[DebuggerNonUserCode]
	public string AHOHCDJACGG
	{
		get
		{
			return MOLLDCCBAMP;
		}
		set
		{
			MOLLDCCBAMP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OONMDNMDHJK => JJABICODADJ;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public JPKBLHJDOAI DOBECFGDNCH => CLEPCENDDDA;

	public uint CJMOHNKPPKA => BMEIDPOBFAE;

	public uint KDJGOMNJJDG => GJJAJOADEGG;

	public string KGLGPCKECDN => AHOHCDJACGG;

	[DebuggerNonUserCode]
	public PJGPOJDKCLG Clone()
	{
		return new PJGPOJDKCLG(this);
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
				JJABICODADJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (FCOJBMPHJFD == null)
				{
					FCOJBMPHJFD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FCOJBMPHJFD);
				break;
			case 40u:
				BMEIDPOBFAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				GJJAJOADEGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				AHOHCDJACGG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PJGPOJDKCLG);
	}

	[DebuggerNonUserCode]
	public PJGPOJDKCLG(PJGPOJDKCLG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CCPNOIKFNEA = FAGMGGJEEDO.CCPNOIKFNEA;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		CLEPCENDDDA = ((FAGMGGJEEDO.FCOJBMPHJFD != null) ? FAGMGGJEEDO.CLEPCENDDDA.Clone() : null);
		JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF;
		DLAIHLONEDH = FAGMGGJEEDO.DLAIHLONEDH;
		MOLLDCCBAMP = FAGMGGJEEDO.MOLLDCCBAMP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(PJGPOJDKCLG FAGMGGJEEDO)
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
		if (JJABICODADJ != FAGMGGJEEDO.JJABICODADJ)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!object.Equals(CLEPCENDDDA, FAGMGGJEEDO.CLEPCENDDDA))
		{
			return false;
		}
		if (BMEIDPOBFAE != FAGMGGJEEDO.BMEIDPOBFAE)
		{
			return false;
		}
		if (GJJAJOADEGG != FAGMGGJEEDO.GJJAJOADEGG)
		{
			return false;
		}
		if (AHOHCDJACGG != FAGMGGJEEDO.AHOHCDJACGG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JJABICODADJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJABICODADJ);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (FCOJBMPHJFD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CLEPCENDDDA);
		}
		if (BMEIDPOBFAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMEIDPOBFAE);
		}
		if (GJJAJOADEGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GJJAJOADEGG);
		}
		if (AHOHCDJACGG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AHOHCDJACGG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JJABICODADJ != 0)
		{
			num ^= JJABICODADJ.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (FCOJBMPHJFD != null)
		{
			num ^= CLEPCENDDDA.GetHashCode();
		}
		if (BMEIDPOBFAE != 0)
		{
			num ^= BMEIDPOBFAE.GetHashCode();
		}
		if (GJJAJOADEGG != 0)
		{
			num ^= GJJAJOADEGG.GetHashCode();
		}
		if (AHOHCDJACGG.Length != 0)
		{
			num ^= AHOHCDJACGG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JJABICODADJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JJABICODADJ);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (FCOJBMPHJFD != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(CLEPCENDDDA);
		}
		if (BMEIDPOBFAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BMEIDPOBFAE);
		}
		if (GJJAJOADEGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GJJAJOADEGG);
		}
		if (AHOHCDJACGG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(AHOHCDJACGG);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PJGPOJDKCLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.JJABICODADJ != 0)
		{
			JJABICODADJ = FAGMGGJEEDO.JJABICODADJ;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.FCOJBMPHJFD != null)
		{
			if (FCOJBMPHJFD == null)
			{
				FCOJBMPHJFD = new JPKBLHJDOAI();
			}
			CLEPCENDDDA.MergeFrom(FAGMGGJEEDO.CLEPCENDDDA);
		}
		if (FAGMGGJEEDO.BMEIDPOBFAE != 0)
		{
			BMEIDPOBFAE = FAGMGGJEEDO.BMEIDPOBFAE;
		}
		if (FAGMGGJEEDO.GJJAJOADEGG != 0)
		{
			GJJAJOADEGG = FAGMGGJEEDO.GJJAJOADEGG;
		}
		if (FAGMGGJEEDO.AHOHCDJACGG.Length != 0)
		{
			AHOHCDJACGG = FAGMGGJEEDO.AHOHCDJACGG;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PJGPOJDKCLG()
	{
	}
}
