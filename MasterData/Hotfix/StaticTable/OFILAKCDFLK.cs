using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OFILAKCDFLK : FNJFJGIKAEC, IMessage<OFILAKCDFLK>, IMessage, IEquatable<OFILAKCDFLK>, IDeepCloneable<OFILAKCDFLK>
{
	private static readonly MessageParser<OFILAKCDFLK> MMNJJHHIGGP = new MessageParser<OFILAKCDFLK>(() => new OFILAKCDFLK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BIDPJDLEPGD = 2;

	private uint NGFFPLMCNAA;

	public const int KFDMBOGKPAG = 3;

	private uint FLBKMPHKMMK;

	public const int HFGMLKOLGNL = 4;

	private string CKEDEAKGGJD = "";

	public const int KNEHBMBAPND = 5;

	private uint CBOPFLGIGPO;

	public const int FFKNOLKLLGP = 6;

	private uint DGNEBHODHGE;

	public const int FKEDPALMLJL = 7;

	private JPKBLHJDOAI AOCKMGKLFDE;

	[DebuggerNonUserCode]
	public static MessageParser<OFILAKCDFLK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovHeroGradeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IPPIIGEJLDF
	{
		get
		{
			return NGFFPLMCNAA;
		}
		set
		{
			NGFFPLMCNAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OCIDOHDCKOC
	{
		get
		{
			return FLBKMPHKMMK;
		}
		set
		{
			FLBKMPHKMMK = value;
		}
	}

	[DebuggerNonUserCode]
	public string HNDEBKAJPCE
	{
		get
		{
			return CKEDEAKGGJD;
		}
		set
		{
			CKEDEAKGGJD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ANDOGCGHOCA
	{
		get
		{
			return CBOPFLGIGPO;
		}
		set
		{
			CBOPFLGIGPO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IOFMLOJOBAN
	{
		get
		{
			return DGNEBHODHGE;
		}
		set
		{
			DGNEBHODHGE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NEFPLEKGBIE
	{
		get
		{
			return AOCKMGKLFDE;
		}
		set
		{
			AOCKMGKLFDE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JCODJNJMIHL => IPPIIGEJLDF;

	public uint HBAJGBJBAAD => OCIDOHDCKOC;

	public string LFBJLGIOOEE => HNDEBKAJPCE;

	public uint NOBCKOBEGNG => ANDOGCGHOCA;

	public uint IFICJHIFNCH => IOFMLOJOBAN;

	public JPKBLHJDOAI DJJINIEEFMB => NEFPLEKGBIE;

	[DebuggerNonUserCode]
	public OFILAKCDFLK()
	{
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
				IPPIIGEJLDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OCIDOHDCKOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				HNDEBKAJPCE = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				ANDOGCGHOCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IOFMLOJOBAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (AOCKMGKLFDE == null)
				{
					AOCKMGKLFDE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AOCKMGKLFDE);
				break;
			}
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
		if (IPPIIGEJLDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPPIIGEJLDF);
		}
		if (OCIDOHDCKOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCIDOHDCKOC);
		}
		if (HNDEBKAJPCE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HNDEBKAJPCE);
		}
		if (ANDOGCGHOCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANDOGCGHOCA);
		}
		if (IOFMLOJOBAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IOFMLOJOBAN);
		}
		if (AOCKMGKLFDE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NEFPLEKGBIE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OFILAKCDFLK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IPPIIGEJLDF != 0)
		{
			IPPIIGEJLDF = FAGMGGJEEDO.IPPIIGEJLDF;
		}
		if (FAGMGGJEEDO.OCIDOHDCKOC != 0)
		{
			OCIDOHDCKOC = FAGMGGJEEDO.OCIDOHDCKOC;
		}
		if (FAGMGGJEEDO.HNDEBKAJPCE.Length != 0)
		{
			HNDEBKAJPCE = FAGMGGJEEDO.HNDEBKAJPCE;
		}
		if (FAGMGGJEEDO.ANDOGCGHOCA != 0)
		{
			ANDOGCGHOCA = FAGMGGJEEDO.ANDOGCGHOCA;
		}
		if (FAGMGGJEEDO.IOFMLOJOBAN != 0)
		{
			IOFMLOJOBAN = FAGMGGJEEDO.IOFMLOJOBAN;
		}
		if (FAGMGGJEEDO.AOCKMGKLFDE != null)
		{
			if (AOCKMGKLFDE == null)
			{
				AOCKMGKLFDE = new JPKBLHJDOAI();
			}
			NEFPLEKGBIE.MergeFrom(FAGMGGJEEDO.NEFPLEKGBIE);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFILAKCDFLK);
	}

	[DebuggerNonUserCode]
	public OFILAKCDFLK Clone()
	{
		return new OFILAKCDFLK(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IPPIIGEJLDF != 0)
		{
			num ^= IPPIIGEJLDF.GetHashCode();
		}
		if (OCIDOHDCKOC != 0)
		{
			num ^= OCIDOHDCKOC.GetHashCode();
		}
		if (HNDEBKAJPCE.Length != 0)
		{
			num ^= HNDEBKAJPCE.GetHashCode();
		}
		if (ANDOGCGHOCA != 0)
		{
			num ^= ANDOGCGHOCA.GetHashCode();
		}
		if (IOFMLOJOBAN != 0)
		{
			num ^= IOFMLOJOBAN.GetHashCode();
		}
		if (AOCKMGKLFDE != null)
		{
			num ^= NEFPLEKGBIE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IPPIIGEJLDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IPPIIGEJLDF);
		}
		if (OCIDOHDCKOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OCIDOHDCKOC);
		}
		if (HNDEBKAJPCE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(HNDEBKAJPCE);
		}
		if (ANDOGCGHOCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(ANDOGCGHOCA);
		}
		if (IOFMLOJOBAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IOFMLOJOBAN);
		}
		if (AOCKMGKLFDE != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(NEFPLEKGBIE);
		}
	}

	[DebuggerNonUserCode]
	public OFILAKCDFLK(OFILAKCDFLK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NGFFPLMCNAA = FAGMGGJEEDO.NGFFPLMCNAA;
		FLBKMPHKMMK = FAGMGGJEEDO.FLBKMPHKMMK;
		CKEDEAKGGJD = FAGMGGJEEDO.CKEDEAKGGJD;
		CBOPFLGIGPO = FAGMGGJEEDO.CBOPFLGIGPO;
		DGNEBHODHGE = FAGMGGJEEDO.DGNEBHODHGE;
		NEFPLEKGBIE = ((FAGMGGJEEDO.AOCKMGKLFDE != null) ? FAGMGGJEEDO.NEFPLEKGBIE.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(OFILAKCDFLK FAGMGGJEEDO)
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
		if (IPPIIGEJLDF != FAGMGGJEEDO.IPPIIGEJLDF)
		{
			return false;
		}
		if (OCIDOHDCKOC != FAGMGGJEEDO.OCIDOHDCKOC)
		{
			return false;
		}
		if (HNDEBKAJPCE != FAGMGGJEEDO.HNDEBKAJPCE)
		{
			return false;
		}
		if (ANDOGCGHOCA != FAGMGGJEEDO.ANDOGCGHOCA)
		{
			return false;
		}
		if (IOFMLOJOBAN != FAGMGGJEEDO.IOFMLOJOBAN)
		{
			return false;
		}
		if (!object.Equals(NEFPLEKGBIE, FAGMGGJEEDO.NEFPLEKGBIE))
		{
			return false;
		}
		return true;
	}
}
