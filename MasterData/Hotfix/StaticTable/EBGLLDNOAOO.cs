using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EBGLLDNOAOO : FNJFJGIKAEC, IMessage<EBGLLDNOAOO>, IMessage, IEquatable<EBGLLDNOAOO>, IDeepCloneable<EBGLLDNOAOO>
{
	private static readonly MessageParser<EBGLLDNOAOO> MMNJJHHIGGP = new MessageParser<EBGLLDNOAOO>(() => new EBGLLDNOAOO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int DDDIBKOKHKK = 3;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int FCLGPNEPKDD = 4;

	private bool FKGKPBIHGLB;

	public const int KADEFNFNABM = 5;

	private string INKMNPPFCHM = "";

	public const int DKBAMHFPLLL = 6;

	private int BKFLAFBJIDB;

	public const int JLOLNMCFIPE = 7;

	private uint ABLMBCALKIB;

	[DebuggerNonUserCode]
	public static MessageParser<EBGLLDNOAOO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ItemGetListReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PEFBJNEGAKE
	{
		get
		{
			return FKGKPBIHGLB;
		}
		set
		{
			FKGKPBIHGLB = value;
		}
	}

	[DebuggerNonUserCode]
	public string MJDBABCIJAC
	{
		get
		{
			return INKMNPPFCHM;
		}
		set
		{
			INKMNPPFCHM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int KOOPGPNPJKD
	{
		get
		{
			return BKFLAFBJIDB;
		}
		set
		{
			BKFLAFBJIDB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FPFOKIBAIHJ
	{
		get
		{
			return ABLMBCALKIB;
		}
		set
		{
			ABLMBCALKIB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public bool MJAMDLBELGC => PEFBJNEGAKE;

	public string EAHFEBDIEJH => MJDBABCIJAC;

	public int LFEPFEIOFFP => KOOPGPNPJKD;

	public uint MLFCLCHOPGI => FPFOKIBAIHJ;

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
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (PEFBJNEGAKE)
		{
			num ^= PEFBJNEGAKE.GetHashCode();
		}
		if (MJDBABCIJAC.Length != 0)
		{
			num ^= MJDBABCIJAC.GetHashCode();
		}
		if (KOOPGPNPJKD != 0)
		{
			num ^= KOOPGPNPJKD.GetHashCode();
		}
		if (FPFOKIBAIHJ != 0)
		{
			num ^= FPFOKIBAIHJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EBGLLDNOAOO(EBGLLDNOAOO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		FKGKPBIHGLB = FAGMGGJEEDO.FKGKPBIHGLB;
		INKMNPPFCHM = FAGMGGJEEDO.INKMNPPFCHM;
		BKFLAFBJIDB = FAGMGGJEEDO.BKFLAFBJIDB;
		ABLMBCALKIB = FAGMGGJEEDO.ABLMBCALKIB;
	}

	[DebuggerNonUserCode]
	public EBGLLDNOAOO Clone()
	{
		return new EBGLLDNOAOO(this);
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
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (PEFBJNEGAKE)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(PEFBJNEGAKE);
		}
		if (MJDBABCIJAC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(MJDBABCIJAC);
		}
		if (KOOPGPNPJKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(KOOPGPNPJKD);
		}
		if (FPFOKIBAIHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FPFOKIBAIHJ);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EBGLLDNOAOO FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.PEFBJNEGAKE)
		{
			PEFBJNEGAKE = FAGMGGJEEDO.PEFBJNEGAKE;
		}
		if (FAGMGGJEEDO.MJDBABCIJAC.Length != 0)
		{
			MJDBABCIJAC = FAGMGGJEEDO.MJDBABCIJAC;
		}
		if (FAGMGGJEEDO.KOOPGPNPJKD != 0)
		{
			KOOPGPNPJKD = FAGMGGJEEDO.KOOPGPNPJKD;
		}
		if (FAGMGGJEEDO.FPFOKIBAIHJ != 0)
		{
			FPFOKIBAIHJ = FAGMGGJEEDO.FPFOKIBAIHJ;
		}
	}

	[DebuggerNonUserCode]
	public EBGLLDNOAOO()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBGLLDNOAOO);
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
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (PEFBJNEGAKE)
		{
			num += 2;
		}
		if (MJDBABCIJAC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MJDBABCIJAC);
		}
		if (KOOPGPNPJKD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KOOPGPNPJKD);
		}
		if (FPFOKIBAIHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPFOKIBAIHJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(EBGLLDNOAOO FAGMGGJEEDO)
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
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (PEFBJNEGAKE != FAGMGGJEEDO.PEFBJNEGAKE)
		{
			return false;
		}
		if (MJDBABCIJAC != FAGMGGJEEDO.MJDBABCIJAC)
		{
			return false;
		}
		if (KOOPGPNPJKD != FAGMGGJEEDO.KOOPGPNPJKD)
		{
			return false;
		}
		if (FPFOKIBAIHJ != FAGMGGJEEDO.FPFOKIBAIHJ)
		{
			return false;
		}
		return true;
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
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 32u:
				PEFBJNEGAKE = NJLELAOLJLP.ReadBool();
				break;
			case 42u:
				MJDBABCIJAC = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				KOOPGPNPJKD = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				FPFOKIBAIHJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
