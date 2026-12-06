using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EJMPIEMBIFP : FNJFJGIKAEC, IMessage<EJMPIEMBIFP>, IMessage, IEquatable<EJMPIEMBIFP>, IDeepCloneable<EJMPIEMBIFP>
{
	private static readonly MessageParser<EJMPIEMBIFP> MMNJJHHIGGP = new MessageParser<EJMPIEMBIFP>(() => new EJMPIEMBIFP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFOEIADPFPG = 2;

	private string DBNFABEGFGN = "";

	public const int CAEJFJOFBHI = 3;

	private string KMOEFJMAKGI = "";

	public const int EFJGJDHPLCH = 4;

	private string PLOHBEHHJDE = "";

	[DebuggerNonUserCode]
	public static MessageParser<EJMPIEMBIFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventPicReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OAHHPBPBHIC
	{
		get
		{
			return DBNFABEGFGN;
		}
		set
		{
			DBNFABEGFGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IDNFCIAGFFO
	{
		get
		{
			return KMOEFJMAKGI;
		}
		set
		{
			KMOEFJMAKGI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FIKPJBONHJI
	{
		get
		{
			return PLOHBEHHJDE;
		}
		set
		{
			PLOHBEHHJDE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string KOEOHACHIOF => OAHHPBPBHIC;

	public string IOHOKFDEBHD => IDNFCIAGFFO;

	public string BDJNLNIDBOJ => FIKPJBONHJI;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EJMPIEMBIFP Clone()
	{
		return new EJMPIEMBIFP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EJMPIEMBIFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OAHHPBPBHIC.Length != 0)
			{
				OAHHPBPBHIC = FAGMGGJEEDO.OAHHPBPBHIC;
			}
			if (FAGMGGJEEDO.IDNFCIAGFFO.Length != 0)
			{
				IDNFCIAGFFO = FAGMGGJEEDO.IDNFCIAGFFO;
			}
			if (FAGMGGJEEDO.FIKPJBONHJI.Length != 0)
			{
				FIKPJBONHJI = FAGMGGJEEDO.FIKPJBONHJI;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EJMPIEMBIFP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EJMPIEMBIFP()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OAHHPBPBHIC);
		}
		if (IDNFCIAGFFO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IDNFCIAGFFO);
		}
		if (FIKPJBONHJI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FIKPJBONHJI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(EJMPIEMBIFP FAGMGGJEEDO)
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
		if (OAHHPBPBHIC != FAGMGGJEEDO.OAHHPBPBHIC)
		{
			return false;
		}
		if (IDNFCIAGFFO != FAGMGGJEEDO.IDNFCIAGFFO)
		{
			return false;
		}
		if (FIKPJBONHJI != FAGMGGJEEDO.FIKPJBONHJI)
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
		if (OAHHPBPBHIC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OAHHPBPBHIC);
		}
		if (IDNFCIAGFFO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IDNFCIAGFFO);
		}
		if (FIKPJBONHJI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FIKPJBONHJI);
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
		if (OAHHPBPBHIC.Length != 0)
		{
			num ^= OAHHPBPBHIC.GetHashCode();
		}
		if (IDNFCIAGFFO.Length != 0)
		{
			num ^= IDNFCIAGFFO.GetHashCode();
		}
		if (FIKPJBONHJI.Length != 0)
		{
			num ^= FIKPJBONHJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EJMPIEMBIFP(EJMPIEMBIFP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DBNFABEGFGN = FAGMGGJEEDO.DBNFABEGFGN;
		KMOEFJMAKGI = FAGMGGJEEDO.KMOEFJMAKGI;
		PLOHBEHHJDE = FAGMGGJEEDO.PLOHBEHHJDE;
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
				OAHHPBPBHIC = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				IDNFCIAGFFO = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				FIKPJBONHJI = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
