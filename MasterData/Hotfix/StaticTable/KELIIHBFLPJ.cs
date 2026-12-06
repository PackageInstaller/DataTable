using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KELIIHBFLPJ : FNJFJGIKAEC, IMessage<KELIIHBFLPJ>, IMessage, IEquatable<KELIIHBFLPJ>, IDeepCloneable<KELIIHBFLPJ>
{
	private static readonly MessageParser<KELIIHBFLPJ> MMNJJHHIGGP = new MessageParser<KELIIHBFLPJ>(() => new KELIIHBFLPJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DDDIBKOKHKK = 2;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int LOPHDPGKELC = 3;

	private JPKBLHJDOAI NEOAFFKAGNG;

	public const int PODEGFPBCLA = 4;

	private string MGLLEONADAM = "";

	public const int DFNNBKLPKHG = 5;

	private string GFLIFJGNLOD = "";

	[DebuggerNonUserCode]
	public static MessageParser<KELIIHBFLPJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsIobjInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI GNFCOGGNDKE
	{
		get
		{
			return NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
		}
	}

	[DebuggerNonUserCode]
	public string ILADBIDAAME
	{
		get
		{
			return MGLLEONADAM;
		}
		set
		{
			MGLLEONADAM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FCIENIPPLOL
	{
		get
		{
			return GFLIFJGNLOD;
		}
		set
		{
			GFLIFJGNLOD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public JPKBLHJDOAI CBJNHMPKKCN => GNFCOGGNDKE;

	public string HECGIBMMDIN => ILADBIDAAME;

	public string CGMBGBJPLMD => FCIENIPPLOL;

	[DebuggerNonUserCode]
	public void MergeFrom(KELIIHBFLPJ FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.NEOAFFKAGNG != null)
		{
			if (NEOAFFKAGNG == null)
			{
				NEOAFFKAGNG = new JPKBLHJDOAI();
			}
			GNFCOGGNDKE.MergeFrom(FAGMGGJEEDO.GNFCOGGNDKE);
		}
		if (FAGMGGJEEDO.ILADBIDAAME.Length != 0)
		{
			ILADBIDAAME = FAGMGGJEEDO.ILADBIDAAME;
		}
		if (FAGMGGJEEDO.FCIENIPPLOL.Length != 0)
		{
			FCIENIPPLOL = FAGMGGJEEDO.FCIENIPPLOL;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KELIIHBFLPJ FAGMGGJEEDO)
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
		if (!object.Equals(GNFCOGGNDKE, FAGMGGJEEDO.GNFCOGGNDKE))
		{
			return false;
		}
		if (ILADBIDAAME != FAGMGGJEEDO.ILADBIDAAME)
		{
			return false;
		}
		if (FCIENIPPLOL != FAGMGGJEEDO.FCIENIPPLOL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KELIIHBFLPJ()
	{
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
		if (NEOAFFKAGNG != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GNFCOGGNDKE);
		}
		if (ILADBIDAAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(ILADBIDAAME);
		}
		if (FCIENIPPLOL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FCIENIPPLOL);
		}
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
			case 26u:
				if (NEOAFFKAGNG == null)
				{
					NEOAFFKAGNG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NEOAFFKAGNG);
				break;
			case 34u:
				ILADBIDAAME = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				FCIENIPPLOL = NJLELAOLJLP.ReadString();
				break;
			}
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
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (NEOAFFKAGNG != null)
		{
			num ^= GNFCOGGNDKE.GetHashCode();
		}
		if (ILADBIDAAME.Length != 0)
		{
			num ^= ILADBIDAAME.GetHashCode();
		}
		if (FCIENIPPLOL.Length != 0)
		{
			num ^= FCIENIPPLOL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KELIIHBFLPJ);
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
		if (NEOAFFKAGNG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNFCOGGNDKE);
		}
		if (ILADBIDAAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ILADBIDAAME);
		}
		if (FCIENIPPLOL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FCIENIPPLOL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KELIIHBFLPJ(KELIIHBFLPJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		GNFCOGGNDKE = ((FAGMGGJEEDO.NEOAFFKAGNG != null) ? FAGMGGJEEDO.GNFCOGGNDKE.Clone() : null);
		MGLLEONADAM = FAGMGGJEEDO.MGLLEONADAM;
		GFLIFJGNLOD = FAGMGGJEEDO.GFLIFJGNLOD;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KELIIHBFLPJ Clone()
	{
		return new KELIIHBFLPJ(this);
	}
}
