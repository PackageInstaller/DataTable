using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LEDCKKAJJIN : FNJFJGIKAEC, IMessage<LEDCKKAJJIN>, IMessage, IEquatable<LEDCKKAJJIN>, IDeepCloneable<LEDCKKAJJIN>
{
	private static readonly MessageParser<LEDCKKAJJIN> MMNJJHHIGGP = new MessageParser<LEDCKKAJJIN>(() => new LEDCKKAJJIN());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int HMJNJBEMLIA = 2;

	private uint HMOHOJJMDHK;

	public const int NDEELFEOJPH = 3;

	private JPKBLHJDOAI DJJPLAAJILA;

	public const int FCGPPKDHDIN = 4;

	private JPKBLHJDOAI LDKPEKNIIIN;

	[DebuggerNonUserCode]
	public static MessageParser<LEDCKKAJJIN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CharacterFileReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CANLHBDBIBC
	{
		get
		{
			return HMOHOJJMDHK;
		}
		set
		{
			HMOHOJJMDHK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HACGLEBJOAL
	{
		get
		{
			return DJJPLAAJILA;
		}
		set
		{
			DJJPLAAJILA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DLLFFNMEPKL
	{
		get
		{
			return LDKPEKNIIIN;
		}
		set
		{
			LDKPEKNIIIN = value;
		}
	}

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint NMHECGKLEKN => CANLHBDBIBC;

	public JPKBLHJDOAI KCMOFNBPBLH => HACGLEBJOAL;

	public JPKBLHJDOAI GEOOFOBMFBF => DLLFFNMEPKL;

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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CANLHBDBIBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (DJJPLAAJILA == null)
				{
					DJJPLAAJILA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DJJPLAAJILA);
				break;
			case 34u:
				if (LDKPEKNIIIN == null)
				{
					LDKPEKNIIIN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LDKPEKNIIIN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (CANLHBDBIBC != 0)
		{
			num ^= CANLHBDBIBC.GetHashCode();
		}
		if (DJJPLAAJILA != null)
		{
			num ^= HACGLEBJOAL.GetHashCode();
		}
		if (LDKPEKNIIIN != null)
		{
			num ^= DLLFFNMEPKL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEDCKKAJJIN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (CANLHBDBIBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CANLHBDBIBC);
		}
		if (DJJPLAAJILA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HACGLEBJOAL);
		}
		if (LDKPEKNIIIN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DLLFFNMEPKL);
		}
		return num;
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
	}

	[DebuggerNonUserCode]
	public bool Equals(LEDCKKAJJIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (CANLHBDBIBC != FAGMGGJEEDO.CANLHBDBIBC)
		{
			return false;
		}
		if (!object.Equals(HACGLEBJOAL, FAGMGGJEEDO.HACGLEBJOAL))
		{
			return false;
		}
		if (!object.Equals(DLLFFNMEPKL, FAGMGGJEEDO.DLLFFNMEPKL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (CANLHBDBIBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CANLHBDBIBC);
		}
		if (DJJPLAAJILA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(HACGLEBJOAL);
		}
		if (LDKPEKNIIIN != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(DLLFFNMEPKL);
		}
	}

	[DebuggerNonUserCode]
	public LEDCKKAJJIN(LEDCKKAJJIN FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		HMOHOJJMDHK = FAGMGGJEEDO.HMOHOJJMDHK;
		HACGLEBJOAL = ((FAGMGGJEEDO.DJJPLAAJILA != null) ? FAGMGGJEEDO.HACGLEBJOAL.Clone() : null);
		DLLFFNMEPKL = ((FAGMGGJEEDO.LDKPEKNIIIN != null) ? FAGMGGJEEDO.DLLFFNMEPKL.Clone() : null);
	}

	[DebuggerNonUserCode]
	public LEDCKKAJJIN Clone()
	{
		return new LEDCKKAJJIN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LEDCKKAJJIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.CANLHBDBIBC != 0)
		{
			CANLHBDBIBC = FAGMGGJEEDO.CANLHBDBIBC;
		}
		if (FAGMGGJEEDO.DJJPLAAJILA != null)
		{
			if (DJJPLAAJILA == null)
			{
				DJJPLAAJILA = new JPKBLHJDOAI();
			}
			HACGLEBJOAL.MergeFrom(FAGMGGJEEDO.HACGLEBJOAL);
		}
		if (FAGMGGJEEDO.LDKPEKNIIIN != null)
		{
			if (LDKPEKNIIIN == null)
			{
				LDKPEKNIIIN = new JPKBLHJDOAI();
			}
			DLLFFNMEPKL.MergeFrom(FAGMGGJEEDO.DLLFFNMEPKL);
		}
	}

	[DebuggerNonUserCode]
	public LEDCKKAJJIN()
	{
	}
}
