using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LEPDNFFINIH : FNJFJGIKAEC, IMessage<LEPDNFFINIH>, IMessage, IEquatable<LEPDNFFINIH>, IDeepCloneable<LEPDNFFINIH>
{
	private static readonly MessageParser<LEPDNFFINIH> MMNJJHHIGGP = new MessageParser<LEPDNFFINIH>(() => new LEPDNFFINIH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CJMJADBIMLB = 2;

	private uint HNFIOKBPHLB;

	public const int OKBNBNPGEDN = 3;

	private uint CBFGMIGEPHF;

	public const int KDBAEBIAJOE = 4;

	private uint IKGIDFAGMEG;

	public const int DBEABHNHEDF = 5;

	private static readonly FieldCodec<uint> FHKKHIOCHMO = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> JNCDAJFIHHC = new RepeatedField<uint>();

	public const int EAEJGBDKNMA = 6;

	private JPKBLHJDOAI PGJIHIELOKI;

	[DebuggerNonUserCode]
	public static MessageParser<LEPDNFFINIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzActivityPhaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LLEPEHNGJIM
	{
		get
		{
			return HNFIOKBPHLB;
		}
		set
		{
			HNFIOKBPHLB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DJJAOGCGMCE
	{
		get
		{
			return CBFGMIGEPHF;
		}
		set
		{
			CBFGMIGEPHF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HIOHCNMOBEP
	{
		get
		{
			return IKGIDFAGMEG;
		}
		set
		{
			IKGIDFAGMEG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ENGFHMBAOPF => JNCDAJFIHHC;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CNKEOADNPLP
	{
		get
		{
			return PGJIHIELOKI;
		}
		set
		{
			PGJIHIELOKI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KAHGELLCBMA => LLEPEHNGJIM;

	public uint ENLJBIFMFAA => DJJAOGCGMCE;

	public uint AHEIHDIPCHF => HIOHCNMOBEP;

	public RepeatedField<uint> EIHKAJIGCDI => ENGFHMBAOPF;

	public JPKBLHJDOAI EPCNLFDJJPA => CNKEOADNPLP;

	[DebuggerNonUserCode]
	public LEPDNFFINIH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LLEPEHNGJIM != 0)
		{
			num ^= LLEPEHNGJIM.GetHashCode();
		}
		if (DJJAOGCGMCE != 0)
		{
			num ^= DJJAOGCGMCE.GetHashCode();
		}
		if (HIOHCNMOBEP != 0)
		{
			num ^= HIOHCNMOBEP.GetHashCode();
		}
		num ^= JNCDAJFIHHC.GetHashCode();
		if (PGJIHIELOKI != null)
		{
			num ^= CNKEOADNPLP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(LEPDNFFINIH FAGMGGJEEDO)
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
		if (LLEPEHNGJIM != FAGMGGJEEDO.LLEPEHNGJIM)
		{
			return false;
		}
		if (DJJAOGCGMCE != FAGMGGJEEDO.DJJAOGCGMCE)
		{
			return false;
		}
		if (HIOHCNMOBEP != FAGMGGJEEDO.HIOHCNMOBEP)
		{
			return false;
		}
		if (!JNCDAJFIHHC.Equals(FAGMGGJEEDO.JNCDAJFIHHC))
		{
			return false;
		}
		if (!object.Equals(CNKEOADNPLP, FAGMGGJEEDO.CNKEOADNPLP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LEPDNFFINIH Clone()
	{
		return new LEPDNFFINIH(this);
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
				LLEPEHNGJIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DJJAOGCGMCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HIOHCNMOBEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				JNCDAJFIHHC.AddEntriesFrom(NJLELAOLJLP, FHKKHIOCHMO);
				break;
			case 50u:
				if (PGJIHIELOKI == null)
				{
					PGJIHIELOKI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PGJIHIELOKI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEPDNFFINIH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LLEPEHNGJIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LLEPEHNGJIM);
		}
		if (DJJAOGCGMCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DJJAOGCGMCE);
		}
		if (HIOHCNMOBEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HIOHCNMOBEP);
		}
		JNCDAJFIHHC.WriteTo(PIDKCNDGKEF, FHKKHIOCHMO);
		if (PGJIHIELOKI != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(CNKEOADNPLP);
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
		if (LLEPEHNGJIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LLEPEHNGJIM);
		}
		if (DJJAOGCGMCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DJJAOGCGMCE);
		}
		if (HIOHCNMOBEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HIOHCNMOBEP);
		}
		num += JNCDAJFIHHC.CalculateSize(FHKKHIOCHMO);
		if (PGJIHIELOKI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CNKEOADNPLP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LEPDNFFINIH(LEPDNFFINIH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HNFIOKBPHLB = FAGMGGJEEDO.HNFIOKBPHLB;
		CBFGMIGEPHF = FAGMGGJEEDO.CBFGMIGEPHF;
		IKGIDFAGMEG = FAGMGGJEEDO.IKGIDFAGMEG;
		JNCDAJFIHHC = FAGMGGJEEDO.JNCDAJFIHHC.Clone();
		CNKEOADNPLP = ((FAGMGGJEEDO.PGJIHIELOKI != null) ? FAGMGGJEEDO.CNKEOADNPLP.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LEPDNFFINIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LLEPEHNGJIM != 0)
		{
			LLEPEHNGJIM = FAGMGGJEEDO.LLEPEHNGJIM;
		}
		if (FAGMGGJEEDO.DJJAOGCGMCE != 0)
		{
			DJJAOGCGMCE = FAGMGGJEEDO.DJJAOGCGMCE;
		}
		if (FAGMGGJEEDO.HIOHCNMOBEP != 0)
		{
			HIOHCNMOBEP = FAGMGGJEEDO.HIOHCNMOBEP;
		}
		JNCDAJFIHHC.Add(FAGMGGJEEDO.JNCDAJFIHHC);
		if (FAGMGGJEEDO.PGJIHIELOKI != null)
		{
			if (PGJIHIELOKI == null)
			{
				PGJIHIELOKI = new JPKBLHJDOAI();
			}
			CNKEOADNPLP.MergeFrom(FAGMGGJEEDO.CNKEOADNPLP);
		}
	}
}
