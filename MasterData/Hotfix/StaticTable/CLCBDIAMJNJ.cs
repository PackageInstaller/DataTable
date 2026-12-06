using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CLCBDIAMJNJ : FNJFJGIKAEC, IMessage<CLCBDIAMJNJ>, IMessage, IEquatable<CLCBDIAMJNJ>, IDeepCloneable<CLCBDIAMJNJ>
{
	private static readonly MessageParser<CLCBDIAMJNJ> MMNJJHHIGGP = new MessageParser<CLCBDIAMJNJ>(() => new CLCBDIAMJNJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int GAHEENAJFJO = 3;

	private uint GGPFHJGJPJF;

	public const int CIKIOFDPBLI = 4;

	private static readonly MapField<uint, uint>.Codec EOFOBGIGEPN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> BKLJNPCAJOL = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CLCBDIAMJNJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoveSpecReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DDDLGPNEFMO
	{
		get
		{
			return GGPFHJGJPJF;
		}
		set
		{
			GGPFHJGJPJF = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> JFGHHJELNNG => BKLJNPCAJOL;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint HFPBPPFINMM => DDDLGPNEFMO;

	public MapField<uint, uint> FJHEBFNPKFL => JFGHHJELNNG;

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
		if (DDDLGPNEFMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DDDLGPNEFMO);
		}
		BKLJNPCAJOL.WriteTo(PIDKCNDGKEF, EOFOBGIGEPN);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public CLCBDIAMJNJ Clone()
	{
		return new CLCBDIAMJNJ(this);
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
		if (DDDLGPNEFMO != 0)
		{
			num ^= DDDLGPNEFMO.GetHashCode();
		}
		return num ^ JFGHHJELNNG.GetHashCode();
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
				DDDLGPNEFMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				BKLJNPCAJOL.AddEntriesFrom(NJLELAOLJLP, EOFOBGIGEPN);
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
	public CLCBDIAMJNJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLCBDIAMJNJ);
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
		if (DDDLGPNEFMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDDLGPNEFMO);
		}
		return num + BKLJNPCAJOL.CalculateSize(EOFOBGIGEPN);
	}

	[DebuggerNonUserCode]
	public CLCBDIAMJNJ(CLCBDIAMJNJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		GGPFHJGJPJF = FAGMGGJEEDO.GGPFHJGJPJF;
		BKLJNPCAJOL = FAGMGGJEEDO.BKLJNPCAJOL.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CLCBDIAMJNJ FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.DDDLGPNEFMO != 0)
			{
				DDDLGPNEFMO = FAGMGGJEEDO.DDDLGPNEFMO;
			}
			BKLJNPCAJOL.Add(FAGMGGJEEDO.BKLJNPCAJOL);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CLCBDIAMJNJ FAGMGGJEEDO)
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
		if (DDDLGPNEFMO != FAGMGGJEEDO.DDDLGPNEFMO)
		{
			return false;
		}
		if (!JFGHHJELNNG.Equals(FAGMGGJEEDO.JFGHHJELNNG))
		{
			return false;
		}
		return true;
	}
}
