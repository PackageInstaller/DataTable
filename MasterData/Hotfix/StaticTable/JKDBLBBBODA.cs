using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JKDBLBBBODA : FNJFJGIKAEC, IMessage<JKDBLBBBODA>, IMessage, IEquatable<JKDBLBBBODA>, IDeepCloneable<JKDBLBBBODA>
{
	private static readonly MessageParser<JKDBLBBBODA> MMNJJHHIGGP = new MessageParser<JKDBLBBBODA>(() => new JKDBLBBBODA());

	public const int KAOJLJHAKDJ = 1;

	private uint DOFGEANHGFL;

	public const int IICKFJMAJPL = 2;

	private string LBCLLGCEHPF = "";

	public const int FFCNKNPELKK = 3;

	private string MEHKLPACGAA = "";

	[DebuggerNonUserCode]
	public static MessageParser<JKDBLBBBODA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookBufferReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OOOJGFCPEII
	{
		get
		{
			return DOFGEANHGFL;
		}
		set
		{
			DOFGEANHGFL = value;
		}
	}

	[DebuggerNonUserCode]
	public string IIGFHPBHOCL
	{
		get
		{
			return LBCLLGCEHPF;
		}
		set
		{
			LBCLLGCEHPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JOBPBDCKPEA
	{
		get
		{
			return MEHKLPACGAA;
		}
		set
		{
			MEHKLPACGAA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint LCNPMFILNFG => OOOJGFCPEII;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public string LNIDIKCOOID => JOBPBDCKPEA;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OOOJGFCPEII != 0)
		{
			num ^= OOOJGFCPEII.GetHashCode();
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (JOBPBDCKPEA.Length != 0)
		{
			num ^= JOBPBDCKPEA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(JKDBLBBBODA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OOOJGFCPEII != FAGMGGJEEDO.OOOJGFCPEII)
		{
			return false;
		}
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (JOBPBDCKPEA != FAGMGGJEEDO.JOBPBDCKPEA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKDBLBBBODA);
	}

	public override long GetID()
	{
		return OOOJGFCPEII;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OOOJGFCPEII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOOJGFCPEII);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (JOBPBDCKPEA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JOBPBDCKPEA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JKDBLBBBODA()
	{
	}

	[DebuggerNonUserCode]
	public JKDBLBBBODA(JKDBLBBBODA FAGMGGJEEDO)
		: this()
	{
		DOFGEANHGFL = FAGMGGJEEDO.DOFGEANHGFL;
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		MEHKLPACGAA = FAGMGGJEEDO.MEHKLPACGAA;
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
				OOOJGFCPEII = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				JOBPBDCKPEA = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JKDBLBBBODA Clone()
	{
		return new JKDBLBBBODA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKDBLBBBODA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OOOJGFCPEII != 0)
			{
				OOOJGFCPEII = FAGMGGJEEDO.OOOJGFCPEII;
			}
			if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
			{
				IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
			}
			if (FAGMGGJEEDO.JOBPBDCKPEA.Length != 0)
			{
				JOBPBDCKPEA = FAGMGGJEEDO.JOBPBDCKPEA;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OOOJGFCPEII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OOOJGFCPEII);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (JOBPBDCKPEA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(JOBPBDCKPEA);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
