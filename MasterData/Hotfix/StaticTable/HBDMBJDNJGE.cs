using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HBDMBJDNJGE : FNJFJGIKAEC, IMessage<HBDMBJDNJGE>, IMessage, IEquatable<HBDMBJDNJGE>, IDeepCloneable<HBDMBJDNJGE>
{
	private static readonly MessageParser<HBDMBJDNJGE> MMNJJHHIGGP = new MessageParser<HBDMBJDNJGE>(() => new HBDMBJDNJGE());

	public const int OAGMJJIGLHF = 1;

	private uint EMPOALIKOMG;

	public const int IDDCCEEDIKK = 2;

	private uint JMGDKMOLFMP;

	public const int JAPKKNGKEEL = 3;

	private uint HBNEHGDAOLG;

	public const int IIKILBCABMA = 4;

	private uint IMBOHGGHHHE;

	[DebuggerNonUserCode]
	public static MessageParser<HBDMBJDNJGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructureBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BNNPIGHEGDI
	{
		get
		{
			return JMGDKMOLFMP;
		}
		set
		{
			JMGDKMOLFMP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DAMAFFHJCHG
	{
		get
		{
			return HBNEHGDAOLG;
		}
		set
		{
			HBNEHGDAOLG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GFECJPONBFP
	{
		get
		{
			return IMBOHGGHHHE;
		}
		set
		{
			IMBOHGGHHHE = value;
		}
	}

	public uint MOELFJNGPDD => MCECGOJNAPA;

	public uint MLDLIHPEINM => BNNPIGHEGDI;

	public uint AAIBFNNFLFD => DAMAFFHJCHG;

	public uint NPGGHGLAONF => GFECJPONBFP;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (BNNPIGHEGDI != 0)
		{
			num ^= BNNPIGHEGDI.GetHashCode();
		}
		if (DAMAFFHJCHG != 0)
		{
			num ^= DAMAFFHJCHG.GetHashCode();
		}
		if (GFECJPONBFP != 0)
		{
			num ^= GFECJPONBFP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (BNNPIGHEGDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNNPIGHEGDI);
		}
		if (DAMAFFHJCHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DAMAFFHJCHG);
		}
		if (GFECJPONBFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GFECJPONBFP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HBDMBJDNJGE(HBDMBJDNJGE FAGMGGJEEDO)
		: this()
	{
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		JMGDKMOLFMP = FAGMGGJEEDO.JMGDKMOLFMP;
		HBNEHGDAOLG = FAGMGGJEEDO.HBNEHGDAOLG;
		IMBOHGGHHHE = FAGMGGJEEDO.IMBOHGGHHHE;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (BNNPIGHEGDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BNNPIGHEGDI);
		}
		if (DAMAFFHJCHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DAMAFFHJCHG);
		}
		if (GFECJPONBFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GFECJPONBFP);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HBDMBJDNJGE FAGMGGJEEDO)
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
		if (BNNPIGHEGDI != FAGMGGJEEDO.BNNPIGHEGDI)
		{
			return false;
		}
		if (DAMAFFHJCHG != FAGMGGJEEDO.DAMAFFHJCHG)
		{
			return false;
		}
		if (GFECJPONBFP != FAGMGGJEEDO.GFECJPONBFP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HBDMBJDNJGE Clone()
	{
		return new HBDMBJDNJGE(this);
	}

	public override long GetID()
	{
		return MCECGOJNAPA;
	}

	[DebuggerNonUserCode]
	public HBDMBJDNJGE()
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
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BNNPIGHEGDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DAMAFFHJCHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GFECJPONBFP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HBDMBJDNJGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			if (FAGMGGJEEDO.BNNPIGHEGDI != 0)
			{
				BNNPIGHEGDI = FAGMGGJEEDO.BNNPIGHEGDI;
			}
			if (FAGMGGJEEDO.DAMAFFHJCHG != 0)
			{
				DAMAFFHJCHG = FAGMGGJEEDO.DAMAFFHJCHG;
			}
			if (FAGMGGJEEDO.GFECJPONBFP != 0)
			{
				GFECJPONBFP = FAGMGGJEEDO.GFECJPONBFP;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBDMBJDNJGE);
	}
}
