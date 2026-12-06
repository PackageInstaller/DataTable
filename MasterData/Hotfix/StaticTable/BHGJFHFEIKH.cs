using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BHGJFHFEIKH : FNJFJGIKAEC, IMessage<BHGJFHFEIKH>, IMessage, IEquatable<BHGJFHFEIKH>, IDeepCloneable<BHGJFHFEIKH>
{
	private static readonly MessageParser<BHGJFHFEIKH> MMNJJHHIGGP = new MessageParser<BHGJFHFEIKH>(() => new BHGJFHFEIKH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FLJFBAMIOAL = 2;

	private uint LCNNLAHCKDP;

	public const int GBINFOODMCM = 3;

	private string KLKJFMAACLM = "";

	[DebuggerNonUserCode]
	public static MessageParser<BHGJFHFEIKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalCardIndexReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HNCNAKNBDGO
	{
		get
		{
			return LCNNLAHCKDP;
		}
		set
		{
			LCNNLAHCKDP = value;
		}
	}

	[DebuggerNonUserCode]
	public string POIGDLKAEMF
	{
		get
		{
			return KLKJFMAACLM;
		}
		set
		{
			KLKJFMAACLM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MOALNNHNMHN => HNCNAKNBDGO;

	public string EGPDBHKABBF => POIGDLKAEMF;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HNCNAKNBDGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HNCNAKNBDGO);
		}
		if (POIGDLKAEMF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(POIGDLKAEMF);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BHGJFHFEIKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HNCNAKNBDGO != 0)
			{
				HNCNAKNBDGO = FAGMGGJEEDO.HNCNAKNBDGO;
			}
			if (FAGMGGJEEDO.POIGDLKAEMF.Length != 0)
			{
				POIGDLKAEMF = FAGMGGJEEDO.POIGDLKAEMF;
			}
		}
	}

	[DebuggerNonUserCode]
	public BHGJFHFEIKH()
	{
	}

	[DebuggerNonUserCode]
	public BHGJFHFEIKH Clone()
	{
		return new BHGJFHFEIKH(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HNCNAKNBDGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HNCNAKNBDGO);
		}
		if (POIGDLKAEMF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(POIGDLKAEMF);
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
			case 16u:
				HNCNAKNBDGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				POIGDLKAEMF = NJLELAOLJLP.ReadString();
				break;
			}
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
		if (HNCNAKNBDGO != 0)
		{
			num ^= HNCNAKNBDGO.GetHashCode();
		}
		if (POIGDLKAEMF.Length != 0)
		{
			num ^= POIGDLKAEMF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BHGJFHFEIKH);
	}

	[DebuggerNonUserCode]
	public BHGJFHFEIKH(BHGJFHFEIKH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LCNNLAHCKDP = FAGMGGJEEDO.LCNNLAHCKDP;
		KLKJFMAACLM = FAGMGGJEEDO.KLKJFMAACLM;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(BHGJFHFEIKH FAGMGGJEEDO)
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
		if (HNCNAKNBDGO != FAGMGGJEEDO.HNCNAKNBDGO)
		{
			return false;
		}
		if (POIGDLKAEMF != FAGMGGJEEDO.POIGDLKAEMF)
		{
			return false;
		}
		return true;
	}
}
