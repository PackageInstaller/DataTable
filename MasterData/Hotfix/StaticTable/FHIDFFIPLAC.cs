using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FHIDFFIPLAC : FNJFJGIKAEC, IMessage<FHIDFFIPLAC>, IMessage, IEquatable<FHIDFFIPLAC>, IDeepCloneable<FHIDFFIPLAC>
{
	private static readonly MessageParser<FHIDFFIPLAC> MMNJJHHIGGP = new MessageParser<FHIDFFIPLAC>(() => new FHIDFFIPLAC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LHGPHGCBADB = 2;

	private uint JOOJFPNGENP;

	public const int FPHOAPANIHC = 3;

	private string POPDACDONAC = "";

	public const int OOKFLDGBEJH = 4;

	private string BPBEJINANDP = "";

	[DebuggerNonUserCode]
	public static MessageParser<FHIDFFIPLAC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UnitShowTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LHDBHFGNLEJ
	{
		get
		{
			return JOOJFPNGENP;
		}
		set
		{
			JOOJFPNGENP = value;
		}
	}

	[DebuggerNonUserCode]
	public string EIJHCFIFEOE
	{
		get
		{
			return POPDACDONAC;
		}
		set
		{
			POPDACDONAC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MOMDNMIEKKE
	{
		get
		{
			return BPBEJINANDP;
		}
		set
		{
			BPBEJINANDP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PEHPKKFOKGN => LHDBHFGNLEJ;

	public string OPHLDGPACDB => EIJHCFIFEOE;

	public string HIFGDGIJEIG => MOMDNMIEKKE;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LHDBHFGNLEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LHDBHFGNLEJ);
		}
		if (EIJHCFIFEOE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(EIJHCFIFEOE);
		}
		if (MOMDNMIEKKE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MOMDNMIEKKE);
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
		if (LHDBHFGNLEJ != 0)
		{
			num ^= LHDBHFGNLEJ.GetHashCode();
		}
		if (EIJHCFIFEOE.Length != 0)
		{
			num ^= EIJHCFIFEOE.GetHashCode();
		}
		if (MOMDNMIEKKE.Length != 0)
		{
			num ^= MOMDNMIEKKE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHIDFFIPLAC);
	}

	[DebuggerNonUserCode]
	public FHIDFFIPLAC()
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LHDBHFGNLEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				EIJHCFIFEOE = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				MOMDNMIEKKE = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FHIDFFIPLAC(FHIDFFIPLAC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JOOJFPNGENP = FAGMGGJEEDO.JOOJFPNGENP;
		POPDACDONAC = FAGMGGJEEDO.POPDACDONAC;
		BPBEJINANDP = FAGMGGJEEDO.BPBEJINANDP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FHIDFFIPLAC Clone()
	{
		return new FHIDFFIPLAC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FHIDFFIPLAC FAGMGGJEEDO)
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
		if (LHDBHFGNLEJ != FAGMGGJEEDO.LHDBHFGNLEJ)
		{
			return false;
		}
		if (EIJHCFIFEOE != FAGMGGJEEDO.EIJHCFIFEOE)
		{
			return false;
		}
		if (MOMDNMIEKKE != FAGMGGJEEDO.MOMDNMIEKKE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LHDBHFGNLEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHDBHFGNLEJ);
		}
		if (EIJHCFIFEOE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EIJHCFIFEOE);
		}
		if (MOMDNMIEKKE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOMDNMIEKKE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FHIDFFIPLAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LHDBHFGNLEJ != 0)
			{
				LHDBHFGNLEJ = FAGMGGJEEDO.LHDBHFGNLEJ;
			}
			if (FAGMGGJEEDO.EIJHCFIFEOE.Length != 0)
			{
				EIJHCFIFEOE = FAGMGGJEEDO.EIJHCFIFEOE;
			}
			if (FAGMGGJEEDO.MOMDNMIEKKE.Length != 0)
			{
				MOMDNMIEKKE = FAGMGGJEEDO.MOMDNMIEKKE;
			}
		}
	}
}
