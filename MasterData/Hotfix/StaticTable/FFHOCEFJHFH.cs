using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FFHOCEFJHFH : FNJFJGIKAEC, IMessage<FFHOCEFJHFH>, IMessage, IEquatable<FFHOCEFJHFH>, IDeepCloneable<FFHOCEFJHFH>
{
	private static readonly MessageParser<FFHOCEFJHFH> MMNJJHHIGGP = new MessageParser<FFHOCEFJHFH>(() => new FFHOCEFJHFH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int JPHJNGDADNM = 3;

	private uint IPJIHHJIIDB;

	public const int JFGCFIKHGCG = 4;

	private string HOCPPMJILGA = "";

	public const int GOAAKKGHJAH = 5;

	private uint KEIPEDNIKOO;

	public const int PMDBPDPMCIJ = 6;

	private uint KALLPEFOLPA;

	[DebuggerNonUserCode]
	public static MessageParser<FFHOCEFJHFH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponSkinEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJBBGOFLBJE
	{
		get
		{
			return IPJIHHJIIDB;
		}
		set
		{
			IPJIHHJIIDB = value;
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

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint NEOOBMHNCDI => BJBBGOFLBJE;

	public string FGKOPCBALLI => OPGMMCKPDLJ;

	public uint MMOIDFJDFAI => BLLHJOOEFDC;

	public uint DOJPFLOLPKO => CIMELEKPKIP;

	[DebuggerNonUserCode]
	public FFHOCEFJHFH()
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
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (BJBBGOFLBJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJBBGOFLBJE);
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
	public FFHOCEFJHFH(FFHOCEFJHFH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		IPJIHHJIIDB = FAGMGGJEEDO.IPJIHHJIIDB;
		HOCPPMJILGA = FAGMGGJEEDO.HOCPPMJILGA;
		KEIPEDNIKOO = FAGMGGJEEDO.KEIPEDNIKOO;
		KALLPEFOLPA = FAGMGGJEEDO.KALLPEFOLPA;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FFHOCEFJHFH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.BJBBGOFLBJE != 0)
			{
				BJBBGOFLBJE = FAGMGGJEEDO.BJBBGOFLBJE;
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

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (BJBBGOFLBJE != 0)
		{
			num ^= BJBBGOFLBJE.GetHashCode();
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BJBBGOFLBJE = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				OPGMMCKPDLJ = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				BLLHJOOEFDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				CIMELEKPKIP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FFHOCEFJHFH Clone()
	{
		return new FFHOCEFJHFH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FFHOCEFJHFH FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (BJBBGOFLBJE != FAGMGGJEEDO.BJBBGOFLBJE)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFHOCEFJHFH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (BJBBGOFLBJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BJBBGOFLBJE);
		}
		if (OPGMMCKPDLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OPGMMCKPDLJ);
		}
		if (BLLHJOOEFDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BLLHJOOEFDC);
		}
		if (CIMELEKPKIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CIMELEKPKIP);
		}
	}
}
