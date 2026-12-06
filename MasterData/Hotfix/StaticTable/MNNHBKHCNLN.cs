using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MNNHBKHCNLN : FNJFJGIKAEC, IMessage<MNNHBKHCNLN>, IMessage, IEquatable<MNNHBKHCNLN>, IDeepCloneable<MNNHBKHCNLN>
{
	private static readonly MessageParser<MNNHBKHCNLN> MMNJJHHIGGP = new MessageParser<MNNHBKHCNLN>(() => new MNNHBKHCNLN());

	public const int OAGMJJIGLHF = 1;

	private uint EMPOALIKOMG;

	public const int CLEAGNPDFAH = 2;

	private JPKBLHJDOAI LKGFMJKHAJN;

	public const int PMELOIBCIBB = 3;

	private uint IBIDIJIADJI;

	public const int BCNPDOIJMAH = 4;

	private uint OCJNCOPKBII;

	[DebuggerNonUserCode]
	public static MessageParser<MNNHBKHCNLN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventDispatchBuffReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NBJNJALODLG
	{
		get
		{
			return LKGFMJKHAJN;
		}
		set
		{
			LKGFMJKHAJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HCIIKMGFMON
	{
		get
		{
			return IBIDIJIADJI;
		}
		set
		{
			IBIDIJIADJI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AIHCEBGNFBA
	{
		get
		{
			return OCJNCOPKBII;
		}
		set
		{
			OCJNCOPKBII = value;
		}
	}

	public uint MOELFJNGPDD => MCECGOJNAPA;

	public JPKBLHJDOAI CBAFKGNGINN => NBJNJALODLG;

	public uint PJNFGDILOBP => HCIIKMGFMON;

	public uint LAENANCKJMK => AIHCEBGNFBA;

	[DebuggerNonUserCode]
	public MNNHBKHCNLN(MNNHBKHCNLN FAGMGGJEEDO)
		: this()
	{
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		NBJNJALODLG = ((FAGMGGJEEDO.LKGFMJKHAJN != null) ? FAGMGGJEEDO.NBJNJALODLG.Clone() : null);
		IBIDIJIADJI = FAGMGGJEEDO.IBIDIJIADJI;
		OCJNCOPKBII = FAGMGGJEEDO.OCJNCOPKBII;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MNNHBKHCNLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MCECGOJNAPA != 0)
		{
			MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
		}
		if (FAGMGGJEEDO.LKGFMJKHAJN != null)
		{
			if (LKGFMJKHAJN == null)
			{
				LKGFMJKHAJN = new JPKBLHJDOAI();
			}
			NBJNJALODLG.MergeFrom(FAGMGGJEEDO.NBJNJALODLG);
		}
		if (FAGMGGJEEDO.HCIIKMGFMON != 0)
		{
			HCIIKMGFMON = FAGMGGJEEDO.HCIIKMGFMON;
		}
		if (FAGMGGJEEDO.AIHCEBGNFBA != 0)
		{
			AIHCEBGNFBA = FAGMGGJEEDO.AIHCEBGNFBA;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MNNHBKHCNLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (!object.Equals(NBJNJALODLG, FAGMGGJEEDO.NBJNJALODLG))
		{
			return false;
		}
		if (HCIIKMGFMON != FAGMGGJEEDO.HCIIKMGFMON)
		{
			return false;
		}
		if (AIHCEBGNFBA != FAGMGGJEEDO.AIHCEBGNFBA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (LKGFMJKHAJN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NBJNJALODLG);
		}
		if (HCIIKMGFMON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HCIIKMGFMON);
		}
		if (AIHCEBGNFBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AIHCEBGNFBA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MNNHBKHCNLN Clone()
	{
		return new MNNHBKHCNLN(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (LKGFMJKHAJN != null)
		{
			num ^= NBJNJALODLG.GetHashCode();
		}
		if (HCIIKMGFMON != 0)
		{
			num ^= HCIIKMGFMON.GetHashCode();
		}
		if (AIHCEBGNFBA != 0)
		{
			num ^= AIHCEBGNFBA.GetHashCode();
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
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (LKGFMJKHAJN == null)
				{
					LKGFMJKHAJN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LKGFMJKHAJN);
				break;
			case 24u:
				HCIIKMGFMON = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AIHCEBGNFBA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return MCECGOJNAPA;
	}

	[DebuggerNonUserCode]
	public MNNHBKHCNLN()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (LKGFMJKHAJN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NBJNJALODLG);
		}
		if (HCIIKMGFMON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HCIIKMGFMON);
		}
		if (AIHCEBGNFBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AIHCEBGNFBA);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNNHBKHCNLN);
	}
}
