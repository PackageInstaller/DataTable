using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FOEPPLDEJJE : FNJFJGIKAEC, IMessage<FOEPPLDEJJE>, IMessage, IEquatable<FOEPPLDEJJE>, IDeepCloneable<FOEPPLDEJJE>
{
	private static readonly MessageParser<FOEPPLDEJJE> MMNJJHHIGGP = new MessageParser<FOEPPLDEJJE>(() => new FOEPPLDEJJE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FAJFDJIPLPG = 2;

	private uint MNJALFGABAB;

	public const int NBOOAHDCEKD = 3;

	private uint EHCKIMFKAOK;

	public const int FIMOODKMLBE = 4;

	private bool IJNIFMLMGFC;

	[DebuggerNonUserCode]
	public static MessageParser<FOEPPLDEJJE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTutorialSceneReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FEEBKCEFLHH
	{
		get
		{
			return MNJALFGABAB;
		}
		set
		{
			MNJALFGABAB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HBLLANIANHO
	{
		get
		{
			return EHCKIMFKAOK;
		}
		set
		{
			EHCKIMFKAOK = value;
		}
	}

	[DebuggerNonUserCode]
	public bool LKHEGHDHKDB
	{
		get
		{
			return IJNIFMLMGFC;
		}
		set
		{
			IJNIFMLMGFC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PCLGNIAACGI => FEEBKCEFLHH;

	public uint IGODHGLMPKI => HBLLANIANHO;

	public bool AELBMEJBFEB => LKHEGHDHKDB;

	[DebuggerNonUserCode]
	public FOEPPLDEJJE(FOEPPLDEJJE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MNJALFGABAB = FAGMGGJEEDO.MNJALFGABAB;
		EHCKIMFKAOK = FAGMGGJEEDO.EHCKIMFKAOK;
		IJNIFMLMGFC = FAGMGGJEEDO.IJNIFMLMGFC;
	}

	[DebuggerNonUserCode]
	public FOEPPLDEJJE()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FOEPPLDEJJE Clone()
	{
		return new FOEPPLDEJJE(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FEEBKCEFLHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEEBKCEFLHH);
		}
		if (HBLLANIANHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBLLANIANHO);
		}
		if (LKHEGHDHKDB)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FOEPPLDEJJE);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				FEEBKCEFLHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HBLLANIANHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LKHEGHDHKDB = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FOEPPLDEJJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FEEBKCEFLHH != 0)
			{
				FEEBKCEFLHH = FAGMGGJEEDO.FEEBKCEFLHH;
			}
			if (FAGMGGJEEDO.HBLLANIANHO != 0)
			{
				HBLLANIANHO = FAGMGGJEEDO.HBLLANIANHO;
			}
			if (FAGMGGJEEDO.LKHEGHDHKDB)
			{
				LKHEGHDHKDB = FAGMGGJEEDO.LKHEGHDHKDB;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FOEPPLDEJJE FAGMGGJEEDO)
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
		if (FEEBKCEFLHH != FAGMGGJEEDO.FEEBKCEFLHH)
		{
			return false;
		}
		if (HBLLANIANHO != FAGMGGJEEDO.HBLLANIANHO)
		{
			return false;
		}
		if (LKHEGHDHKDB != FAGMGGJEEDO.LKHEGHDHKDB)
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
		if (FEEBKCEFLHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FEEBKCEFLHH);
		}
		if (HBLLANIANHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HBLLANIANHO);
		}
		if (LKHEGHDHKDB)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(LKHEGHDHKDB);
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
		if (FEEBKCEFLHH != 0)
		{
			num ^= FEEBKCEFLHH.GetHashCode();
		}
		if (HBLLANIANHO != 0)
		{
			num ^= HBLLANIANHO.GetHashCode();
		}
		if (LKHEGHDHKDB)
		{
			num ^= LKHEGHDHKDB.GetHashCode();
		}
		return num;
	}
}
