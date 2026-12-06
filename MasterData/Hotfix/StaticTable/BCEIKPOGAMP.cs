using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BCEIKPOGAMP : FNJFJGIKAEC, IMessage<BCEIKPOGAMP>, IMessage, IEquatable<BCEIKPOGAMP>, IDeepCloneable<BCEIKPOGAMP>
{
	private static readonly MessageParser<BCEIKPOGAMP> MMNJJHHIGGP = new MessageParser<BCEIKPOGAMP>(() => new BCEIKPOGAMP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CGNNEPFCHOO = 2;

	private uint KCLFNBNBGPJ;

	public const int HEBPNKPBLLP = 3;

	private uint PBDOGKFHNGE;

	public const int DAJOKJEMCJO = 4;

	private string HOBIFPGMGML = "";

	[DebuggerNonUserCode]
	public static MessageParser<BCEIKPOGAMP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NKFCJKEFDIC
	{
		get
		{
			return KCLFNBNBGPJ;
		}
		set
		{
			KCLFNBNBGPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BBAEMGFFILK
	{
		get
		{
			return PBDOGKFHNGE;
		}
		set
		{
			PBDOGKFHNGE = value;
		}
	}

	[DebuggerNonUserCode]
	public string FOCPACOEFBM
	{
		get
		{
			return HOBIFPGMGML;
		}
		set
		{
			HOBIFPGMGML = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EMLDFNOFMEA => NKFCJKEFDIC;

	public uint NAAHNBEKLLO => BBAEMGFFILK;

	public string BAIMDHCIDLP => FOCPACOEFBM;

	[DebuggerNonUserCode]
	public void MergeFrom(BCEIKPOGAMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NKFCJKEFDIC != 0)
			{
				NKFCJKEFDIC = FAGMGGJEEDO.NKFCJKEFDIC;
			}
			if (FAGMGGJEEDO.BBAEMGFFILK != 0)
			{
				BBAEMGFFILK = FAGMGGJEEDO.BBAEMGFFILK;
			}
			if (FAGMGGJEEDO.FOCPACOEFBM.Length != 0)
			{
				FOCPACOEFBM = FAGMGGJEEDO.FOCPACOEFBM;
			}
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
		if (NKFCJKEFDIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKFCJKEFDIC);
		}
		if (BBAEMGFFILK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBAEMGFFILK);
		}
		if (FOCPACOEFBM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FOCPACOEFBM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BCEIKPOGAMP()
	{
	}

	[DebuggerNonUserCode]
	public BCEIKPOGAMP(BCEIKPOGAMP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KCLFNBNBGPJ = FAGMGGJEEDO.KCLFNBNBGPJ;
		PBDOGKFHNGE = FAGMGGJEEDO.PBDOGKFHNGE;
		HOBIFPGMGML = FAGMGGJEEDO.HOBIFPGMGML;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NKFCJKEFDIC != 0)
		{
			num ^= NKFCJKEFDIC.GetHashCode();
		}
		if (BBAEMGFFILK != 0)
		{
			num ^= BBAEMGFFILK.GetHashCode();
		}
		if (FOCPACOEFBM.Length != 0)
		{
			num ^= FOCPACOEFBM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BCEIKPOGAMP Clone()
	{
		return new BCEIKPOGAMP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BCEIKPOGAMP FAGMGGJEEDO)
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
		if (NKFCJKEFDIC != FAGMGGJEEDO.NKFCJKEFDIC)
		{
			return false;
		}
		if (BBAEMGFFILK != FAGMGGJEEDO.BBAEMGFFILK)
		{
			return false;
		}
		if (FOCPACOEFBM != FAGMGGJEEDO.FOCPACOEFBM)
		{
			return false;
		}
		return true;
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
				NKFCJKEFDIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BBAEMGFFILK = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				FOCPACOEFBM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BCEIKPOGAMP);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NKFCJKEFDIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NKFCJKEFDIC);
		}
		if (BBAEMGFFILK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BBAEMGFFILK);
		}
		if (FOCPACOEFBM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FOCPACOEFBM);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
