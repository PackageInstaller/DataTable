using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FEFJHHDPOFB : FNJFJGIKAEC, IMessage<FEFJHHDPOFB>, IMessage, IEquatable<FEFJHHDPOFB>, IDeepCloneable<FEFJHHDPOFB>
{
	private static readonly MessageParser<FEFJHHDPOFB> MMNJJHHIGGP = new MessageParser<FEFJHHDPOFB>(() => new FEFJHHDPOFB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IDCHNCFACIO = 2;

	private static readonly FieldCodec<uint> LHPBGGOJEHN = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PBHBHOMAMPN = new RepeatedField<uint>();

	public const int ICCIKMAICAD = 3;

	private uint FDPHGCHPHMP;

	public const int FMHMCJBHDFE = 4;

	private uint LOCEMOIDIOG;

	public const int GKPHCEKMJMJ = 5;

	private uint ELKIPFPJCFL;

	public const int ODMLCPHIJOB = 6;

	private uint GBKLACOMLBN;

	[DebuggerNonUserCode]
	public static MessageParser<FEFJHHDPOFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEthnicBaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> FJIHPPGMJMA => PBHBHOMAMPN;

	[DebuggerNonUserCode]
	public uint EDMGAFIHKND
	{
		get
		{
			return FDPHGCHPHMP;
		}
		set
		{
			FDPHGCHPHMP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PMJOOFNCDFA
	{
		get
		{
			return LOCEMOIDIOG;
		}
		set
		{
			LOCEMOIDIOG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MNOKBEBLNPP
	{
		get
		{
			return ELKIPFPJCFL;
		}
		set
		{
			ELKIPFPJCFL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GBJCGLDIBON
	{
		get
		{
			return GBKLACOMLBN;
		}
		set
		{
			GBKLACOMLBN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> DHEBALHNDKJ => FJIHPPGMJMA;

	public uint GMBGEJMOFAI => EDMGAFIHKND;

	public uint CMAEJDFPKHC => PMJOOFNCDFA;

	public uint GOGODOHBMEK => MNOKBEBLNPP;

	public uint NNOIDBNBAEH => GBJCGLDIBON;

	[DebuggerNonUserCode]
	public bool Equals(FEFJHHDPOFB FAGMGGJEEDO)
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
		if (!PBHBHOMAMPN.Equals(FAGMGGJEEDO.PBHBHOMAMPN))
		{
			return false;
		}
		if (EDMGAFIHKND != FAGMGGJEEDO.EDMGAFIHKND)
		{
			return false;
		}
		if (PMJOOFNCDFA != FAGMGGJEEDO.PMJOOFNCDFA)
		{
			return false;
		}
		if (MNOKBEBLNPP != FAGMGGJEEDO.MNOKBEBLNPP)
		{
			return false;
		}
		if (GBJCGLDIBON != FAGMGGJEEDO.GBJCGLDIBON)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FEFJHHDPOFB(FEFJHHDPOFB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PBHBHOMAMPN = FAGMGGJEEDO.PBHBHOMAMPN.Clone();
		FDPHGCHPHMP = FAGMGGJEEDO.FDPHGCHPHMP;
		LOCEMOIDIOG = FAGMGGJEEDO.LOCEMOIDIOG;
		ELKIPFPJCFL = FAGMGGJEEDO.ELKIPFPJCFL;
		GBKLACOMLBN = FAGMGGJEEDO.GBKLACOMLBN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FEFJHHDPOFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			PBHBHOMAMPN.Add(FAGMGGJEEDO.PBHBHOMAMPN);
			if (FAGMGGJEEDO.EDMGAFIHKND != 0)
			{
				EDMGAFIHKND = FAGMGGJEEDO.EDMGAFIHKND;
			}
			if (FAGMGGJEEDO.PMJOOFNCDFA != 0)
			{
				PMJOOFNCDFA = FAGMGGJEEDO.PMJOOFNCDFA;
			}
			if (FAGMGGJEEDO.MNOKBEBLNPP != 0)
			{
				MNOKBEBLNPP = FAGMGGJEEDO.MNOKBEBLNPP;
			}
			if (FAGMGGJEEDO.GBJCGLDIBON != 0)
			{
				GBJCGLDIBON = FAGMGGJEEDO.GBJCGLDIBON;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		PBHBHOMAMPN.WriteTo(PIDKCNDGKEF, LHPBGGOJEHN);
		if (EDMGAFIHKND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EDMGAFIHKND);
		}
		if (PMJOOFNCDFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PMJOOFNCDFA);
		}
		if (MNOKBEBLNPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MNOKBEBLNPP);
		}
		if (GBJCGLDIBON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GBJCGLDIBON);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FEFJHHDPOFB()
	{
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
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= PBHBHOMAMPN.GetHashCode();
		if (EDMGAFIHKND != 0)
		{
			num ^= EDMGAFIHKND.GetHashCode();
		}
		if (PMJOOFNCDFA != 0)
		{
			num ^= PMJOOFNCDFA.GetHashCode();
		}
		if (MNOKBEBLNPP != 0)
		{
			num ^= MNOKBEBLNPP.GetHashCode();
		}
		if (GBJCGLDIBON != 0)
		{
			num ^= GBJCGLDIBON.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FEFJHHDPOFB Clone()
	{
		return new FEFJHHDPOFB(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += PBHBHOMAMPN.CalculateSize(LHPBGGOJEHN);
		if (EDMGAFIHKND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDMGAFIHKND);
		}
		if (PMJOOFNCDFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMJOOFNCDFA);
		}
		if (MNOKBEBLNPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MNOKBEBLNPP);
		}
		if (GBJCGLDIBON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GBJCGLDIBON);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FEFJHHDPOFB);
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
			case 18u:
				PBHBHOMAMPN.AddEntriesFrom(NJLELAOLJLP, LHPBGGOJEHN);
				break;
			case 24u:
				EDMGAFIHKND = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PMJOOFNCDFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MNOKBEBLNPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				GBJCGLDIBON = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
