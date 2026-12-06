using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class APKGLCFDPGG : FNJFJGIKAEC, IMessage<APKGLCFDPGG>, IMessage, IEquatable<APKGLCFDPGG>, IDeepCloneable<APKGLCFDPGG>
{
	private static readonly MessageParser<APKGLCFDPGG> MMNJJHHIGGP = new MessageParser<APKGLCFDPGG>(() => new APKGLCFDPGG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JGOGAJGCGAK = 2;

	private uint JEHHIMMDCFJ;

	public const int LHGPHGCBADB = 3;

	private uint JOOJFPNGENP;

	[DebuggerNonUserCode]
	public static MessageParser<APKGLCFDPGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EthnicShowItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OHEBBCGNIBF
	{
		get
		{
			return JEHHIMMDCFJ;
		}
		set
		{
			JEHHIMMDCFJ = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NMJGODAOIFC => OHEBBCGNIBF;

	public uint PEHPKKFOKGN => LHDBHFGNLEJ;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OHEBBCGNIBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHEBBCGNIBF);
		}
		if (LHDBHFGNLEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHDBHFGNLEJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(APKGLCFDPGG FAGMGGJEEDO)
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
		if (OHEBBCGNIBF != FAGMGGJEEDO.OHEBBCGNIBF)
		{
			return false;
		}
		if (LHDBHFGNLEJ != FAGMGGJEEDO.LHDBHFGNLEJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OHEBBCGNIBF != 0)
		{
			num ^= OHEBBCGNIBF.GetHashCode();
		}
		if (LHDBHFGNLEJ != 0)
		{
			num ^= LHDBHFGNLEJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(APKGLCFDPGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OHEBBCGNIBF != 0)
			{
				OHEBBCGNIBF = FAGMGGJEEDO.OHEBBCGNIBF;
			}
			if (FAGMGGJEEDO.LHDBHFGNLEJ != 0)
			{
				LHDBHFGNLEJ = FAGMGGJEEDO.LHDBHFGNLEJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APKGLCFDPGG);
	}

	[DebuggerNonUserCode]
	public APKGLCFDPGG(APKGLCFDPGG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JEHHIMMDCFJ = FAGMGGJEEDO.JEHHIMMDCFJ;
		JOOJFPNGENP = FAGMGGJEEDO.JOOJFPNGENP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OHEBBCGNIBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OHEBBCGNIBF);
		}
		if (LHDBHFGNLEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LHDBHFGNLEJ);
		}
	}

	[DebuggerNonUserCode]
	public APKGLCFDPGG()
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
				OHEBBCGNIBF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LHDBHFGNLEJ = NJLELAOLJLP.ReadUInt32();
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
	public APKGLCFDPGG Clone()
	{
		return new APKGLCFDPGG(this);
	}
}
