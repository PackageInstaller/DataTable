using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IBIGFIFJAPA : FNJFJGIKAEC, IMessage<IBIGFIFJAPA>, IMessage, IEquatable<IBIGFIFJAPA>, IDeepCloneable<IBIGFIFJAPA>
{
	private static readonly MessageParser<IBIGFIFJAPA> MMNJJHHIGGP = new MessageParser<IBIGFIFJAPA>(() => new IBIGFIFJAPA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DEMFMJECKNF = 2;

	private string GLJPEDHCKGN = "";

	public const int MFFOKICDPKC = 3;

	private double BEFGHDDOKKJ;

	[DebuggerNonUserCode]
	public static MessageParser<IBIGFIFJAPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbySpeechBubbleAdjustReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NGLLNGMMNAG
	{
		get
		{
			return GLJPEDHCKGN;
		}
		set
		{
			GLJPEDHCKGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double EEDCODBADKM
	{
		get
		{
			return BEFGHDDOKKJ;
		}
		set
		{
			BEFGHDDOKKJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string MMCAOPFJBFF => NGLLNGMMNAG;

	public double GJBPAKJLCCG => EEDCODBADKM;

	[DebuggerNonUserCode]
	public IBIGFIFJAPA Clone()
	{
		return new IBIGFIFJAPA(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NGLLNGMMNAG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NGLLNGMMNAG);
		}
		if (EEDCODBADKM != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(25);
			PIDKCNDGKEF.WriteDouble(EEDCODBADKM);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IBIGFIFJAPA FAGMGGJEEDO)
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
		if (NGLLNGMMNAG != FAGMGGJEEDO.NGLLNGMMNAG)
		{
			return false;
		}
		if (EEDCODBADKM != FAGMGGJEEDO.EEDCODBADKM)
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
		if (NGLLNGMMNAG.Length != 0)
		{
			num ^= NGLLNGMMNAG.GetHashCode();
		}
		if (EEDCODBADKM != 0.0)
		{
			num ^= EEDCODBADKM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IBIGFIFJAPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NGLLNGMMNAG.Length != 0)
			{
				NGLLNGMMNAG = FAGMGGJEEDO.NGLLNGMMNAG;
			}
			if (FAGMGGJEEDO.EEDCODBADKM != 0.0)
			{
				EEDCODBADKM = FAGMGGJEEDO.EEDCODBADKM;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBIGFIFJAPA);
	}

	[DebuggerNonUserCode]
	public IBIGFIFJAPA(IBIGFIFJAPA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GLJPEDHCKGN = FAGMGGJEEDO.GLJPEDHCKGN;
		BEFGHDDOKKJ = FAGMGGJEEDO.BEFGHDDOKKJ;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NGLLNGMMNAG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NGLLNGMMNAG);
		}
		if (EEDCODBADKM != 0.0)
		{
			num += 9;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NGLLNGMMNAG = NJLELAOLJLP.ReadString();
				break;
			case 25u:
				EEDCODBADKM = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public IBIGFIFJAPA()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
