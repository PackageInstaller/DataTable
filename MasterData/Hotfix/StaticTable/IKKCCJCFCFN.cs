using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IKKCCJCFCFN : FNJFJGIKAEC, IMessage<IKKCCJCFCFN>, IMessage, IEquatable<IKKCCJCFCFN>, IDeepCloneable<IKKCCJCFCFN>
{
	private static readonly MessageParser<IKKCCJCFCFN> MMNJJHHIGGP = new MessageParser<IKKCCJCFCFN>(() => new IKKCCJCFCFN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DDDIBKOKHKK = 2;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int FCLGPNEPKDD = 3;

	private bool FKGKPBIHGLB;

	public const int KADEFNFNABM = 4;

	private string INKMNPPFCHM = "";

	[DebuggerNonUserCode]
	public static MessageParser<IKKCCJCFCFN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ItemHowToGetReflection.Descriptor.MessageTypes.get_Item(0);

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public bool MJAMDLBELGC => PEFBJNEGAKE;

	public string EAHFEBDIEJH => MJDBABCIJAC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IKKCCJCFCFN);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IKKCCJCFCFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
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
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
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
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(IKKCCJCFCFN FAGMGGJEEDO)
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
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (PEFBJNEGAKE)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(PEFBJNEGAKE);
		}
		if (MJDBABCIJAC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MJDBABCIJAC);
		}
	}

	[DebuggerNonUserCode]
	public IKKCCJCFCFN()
	{
	}

	[DebuggerNonUserCode]
	public IKKCCJCFCFN(IKKCCJCFCFN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		FKGKPBIHGLB = FAGMGGJEEDO.FKGKPBIHGLB;
		INKMNPPFCHM = FAGMGGJEEDO.INKMNPPFCHM;
	}

	[DebuggerNonUserCode]
	public IKKCCJCFCFN Clone()
	{
		return new IKKCCJCFCFN(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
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
		return num;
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
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 24u:
				PEFBJNEGAKE = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				MJDBABCIJAC = NJLELAOLJLP.ReadString();
				break;
			}
		}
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
}
