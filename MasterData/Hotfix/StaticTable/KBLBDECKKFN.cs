using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KBLBDECKKFN : FNJFJGIKAEC, IMessage<KBLBDECKKFN>, IMessage, IEquatable<KBLBDECKKFN>, IDeepCloneable<KBLBDECKKFN>
{
	private static readonly MessageParser<KBLBDECKKFN> MMNJJHHIGGP = new MessageParser<KBLBDECKKFN>(() => new KBLBDECKKFN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HNHOBCNJOMA = 2;

	private uint JGEHAADHCPI;

	public const int LEPODBLDHOA = 3;

	private static readonly FieldCodec<uint> FIGNPAALCBK = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> HINMOCIGPLF = new RepeatedField<uint>();

	public const int KLMBHFGGBGL = 4;

	private uint ILMJGEDPJPN;

	public const int JCNLAJELEIA = 5;

	private uint GAOGFOMMBDA;

	public const int MBKDANLEPDK = 6;

	private uint GCMIOPOCHGH;

	[DebuggerNonUserCode]
	public static MessageParser<KBLBDECKKFN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalTaskParameterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GKMDPEPCEEH
	{
		get
		{
			return JGEHAADHCPI;
		}
		set
		{
			JGEHAADHCPI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OKCAEDNDOGH => HINMOCIGPLF;

	[DebuggerNonUserCode]
	public uint JANBCAGKDBA
	{
		get
		{
			return ILMJGEDPJPN;
		}
		set
		{
			ILMJGEDPJPN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ODFNNDKHJOC
	{
		get
		{
			return GAOGFOMMBDA;
		}
		set
		{
			GAOGFOMMBDA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AKBALAFMEOC => GKMDPEPCEEH;

	public RepeatedField<uint> ODOFBMPDEOB => OKCAEDNDOGH;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public uint AJKJLCIDBCL => ODFNNDKHJOC;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBLBDECKKFN);
	}

	[DebuggerNonUserCode]
	public KBLBDECKKFN(KBLBDECKKFN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JGEHAADHCPI = FAGMGGJEEDO.JGEHAADHCPI;
		HINMOCIGPLF = FAGMGGJEEDO.HINMOCIGPLF.Clone();
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		GAOGFOMMBDA = FAGMGGJEEDO.GAOGFOMMBDA;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KBLBDECKKFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GKMDPEPCEEH != 0)
			{
				GKMDPEPCEEH = FAGMGGJEEDO.GKMDPEPCEEH;
			}
			HINMOCIGPLF.Add(FAGMGGJEEDO.HINMOCIGPLF);
			if (FAGMGGJEEDO.JANBCAGKDBA != 0)
			{
				JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
			}
			if (FAGMGGJEEDO.ODFNNDKHJOC != 0)
			{
				ODFNNDKHJOC = FAGMGGJEEDO.ODFNNDKHJOC;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GKMDPEPCEEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GKMDPEPCEEH);
		}
		HINMOCIGPLF.WriteTo(PIDKCNDGKEF, FIGNPAALCBK);
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (ODFNNDKHJOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(ODFNNDKHJOC);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(KBLBDECKKFN FAGMGGJEEDO)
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
		if (GKMDPEPCEEH != FAGMGGJEEDO.GKMDPEPCEEH)
		{
			return false;
		}
		if (!HINMOCIGPLF.Equals(FAGMGGJEEDO.HINMOCIGPLF))
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (ODFNNDKHJOC != FAGMGGJEEDO.ODFNNDKHJOC)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KBLBDECKKFN Clone()
	{
		return new KBLBDECKKFN(this);
	}

	[DebuggerNonUserCode]
	public KBLBDECKKFN()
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
				GKMDPEPCEEH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				HINMOCIGPLF.AddEntriesFrom(NJLELAOLJLP, FIGNPAALCBK);
				break;
			case 32u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				ODFNNDKHJOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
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
		if (GKMDPEPCEEH != 0)
		{
			num ^= GKMDPEPCEEH.GetHashCode();
		}
		num ^= HINMOCIGPLF.GetHashCode();
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		if (ODFNNDKHJOC != 0)
		{
			num ^= ODFNNDKHJOC.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GKMDPEPCEEH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKMDPEPCEEH);
		}
		num += HINMOCIGPLF.CalculateSize(FIGNPAALCBK);
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (ODFNNDKHJOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODFNNDKHJOC);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		return num;
	}
}
