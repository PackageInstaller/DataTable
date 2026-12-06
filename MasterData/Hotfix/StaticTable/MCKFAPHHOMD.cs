using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MCKFAPHHOMD : FNJFJGIKAEC, IMessage<MCKFAPHHOMD>, IMessage, IEquatable<MCKFAPHHOMD>, IDeepCloneable<MCKFAPHHOMD>
{
	private static readonly MessageParser<MCKFAPHHOMD> MMNJJHHIGGP = new MessageParser<MCKFAPHHOMD>(() => new MCKFAPHHOMD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JFGCFIKHGCG = 2;

	private string HOCPPMJILGA = "";

	public const int GOAAKKGHJAH = 3;

	private uint KEIPEDNIKOO;

	public const int PMDBPDPMCIJ = 4;

	private uint KALLPEFOLPA;

	[DebuggerNonUserCode]
	public static MessageParser<MCKFAPHHOMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PartsEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OPGMMCKPDLJ
	{
		get
		{
			return HOCPPMJILGA;
		}
		set
		{
			HOCPPMJILGA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BLLHJOOEFDC
	{
		get
		{
			return KEIPEDNIKOO;
		}
		set
		{
			KEIPEDNIKOO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIMELEKPKIP
	{
		get
		{
			return KALLPEFOLPA;
		}
		set
		{
			KALLPEFOLPA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FGKOPCBALLI => OPGMMCKPDLJ;

	public uint MMOIDFJDFAI => BLLHJOOEFDC;

	public uint DOJPFLOLPKO => CIMELEKPKIP;

	[DebuggerNonUserCode]
	public void MergeFrom(MCKFAPHHOMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OPGMMCKPDLJ.Length != 0)
			{
				OPGMMCKPDLJ = FAGMGGJEEDO.OPGMMCKPDLJ;
			}
			if (FAGMGGJEEDO.BLLHJOOEFDC != 0)
			{
				BLLHJOOEFDC = FAGMGGJEEDO.BLLHJOOEFDC;
			}
			if (FAGMGGJEEDO.CIMELEKPKIP != 0)
			{
				CIMELEKPKIP = FAGMGGJEEDO.CIMELEKPKIP;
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
		if (OPGMMCKPDLJ.Length != 0)
		{
			num ^= OPGMMCKPDLJ.GetHashCode();
		}
		if (BLLHJOOEFDC != 0)
		{
			num ^= BLLHJOOEFDC.GetHashCode();
		}
		if (CIMELEKPKIP != 0)
		{
			num ^= CIMELEKPKIP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MCKFAPHHOMD(MCKFAPHHOMD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HOCPPMJILGA = FAGMGGJEEDO.HOCPPMJILGA;
		KEIPEDNIKOO = FAGMGGJEEDO.KEIPEDNIKOO;
		KALLPEFOLPA = FAGMGGJEEDO.KALLPEFOLPA;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MCKFAPHHOMD);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OPGMMCKPDLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OPGMMCKPDLJ);
		}
		if (BLLHJOOEFDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BLLHJOOEFDC);
		}
		if (CIMELEKPKIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CIMELEKPKIP);
		}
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
				OPGMMCKPDLJ = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				BLLHJOOEFDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CIMELEKPKIP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OPGMMCKPDLJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OPGMMCKPDLJ);
		}
		if (BLLHJOOEFDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLLHJOOEFDC);
		}
		if (CIMELEKPKIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIMELEKPKIP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(MCKFAPHHOMD FAGMGGJEEDO)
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
		if (OPGMMCKPDLJ != FAGMGGJEEDO.OPGMMCKPDLJ)
		{
			return false;
		}
		if (BLLHJOOEFDC != FAGMGGJEEDO.BLLHJOOEFDC)
		{
			return false;
		}
		if (CIMELEKPKIP != FAGMGGJEEDO.CIMELEKPKIP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MCKFAPHHOMD Clone()
	{
		return new MCKFAPHHOMD(this);
	}

	[DebuggerNonUserCode]
	public MCKFAPHHOMD()
	{
	}
}
