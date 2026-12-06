using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BOBALGHDLJE : FNJFJGIKAEC, IMessage<BOBALGHDLJE>, IMessage, IEquatable<BOBALGHDLJE>, IDeepCloneable<BOBALGHDLJE>
{
	private static readonly MessageParser<BOBALGHDLJE> MMNJJHHIGGP = new MessageParser<BOBALGHDLJE>(() => new BOBALGHDLJE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ECKECIBJHCI = 2;

	private uint BJDMHGMOCKL;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int CKKJNFPOIEF = 4;

	private static readonly FieldCodec<uint> PPBOGNKIBCN = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> DEMNKNDBLGH = new RepeatedField<uint>();

	public const int POBINJGNKPC = 5;

	private uint EFLEIHGJPCA;

	public const int PDHBJGALICJ = 6;

	private uint CDKBMOAOHBB;

	[DebuggerNonUserCode]
	public static MessageParser<BOBALGHDLJE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NLowerOfflineReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = value;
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

	[DebuggerNonUserCode]
	public RepeatedField<uint> AMAINBNGKAK => DEMNKNDBLGH;

	[DebuggerNonUserCode]
	public uint FDGEILFLDCM
	{
		get
		{
			return EFLEIHGJPCA;
		}
		set
		{
			EFLEIHGJPCA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JCFICHNOIKN
	{
		get
		{
			return CDKBMOAOHBB;
		}
		set
		{
			CDKBMOAOHBB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LMPKNNDBFFF => FJGEBJEBPJG;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> FJPEDDJOIPP => AMAINBNGKAK;

	public uint DKMPBDOFJNA => FDGEILFLDCM;

	public uint AFDNGJAIKHF => JCFICHNOIKN;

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
		if (FJGEBJEBPJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJGEBJEBPJG);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += DEMNKNDBLGH.CalculateSize(PPBOGNKIBCN);
		if (FDGEILFLDCM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDGEILFLDCM);
		}
		if (JCFICHNOIKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCFICHNOIKN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BOBALGHDLJE Clone()
	{
		return new BOBALGHDLJE(this);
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
				FJGEBJEBPJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				DEMNKNDBLGH.AddEntriesFrom(NJLELAOLJLP, PPBOGNKIBCN);
				break;
			case 40u:
				FDGEILFLDCM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JCFICHNOIKN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BOBALGHDLJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FJGEBJEBPJG != 0)
			{
				FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			DEMNKNDBLGH.Add(FAGMGGJEEDO.DEMNKNDBLGH);
			if (FAGMGGJEEDO.FDGEILFLDCM != 0)
			{
				FDGEILFLDCM = FAGMGGJEEDO.FDGEILFLDCM;
			}
			if (FAGMGGJEEDO.JCFICHNOIKN != 0)
			{
				JCFICHNOIKN = FAGMGGJEEDO.JCFICHNOIKN;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BOBALGHDLJE FAGMGGJEEDO)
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
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!DEMNKNDBLGH.Equals(FAGMGGJEEDO.DEMNKNDBLGH))
		{
			return false;
		}
		if (FDGEILFLDCM != FAGMGGJEEDO.FDGEILFLDCM)
		{
			return false;
		}
		if (JCFICHNOIKN != FAGMGGJEEDO.JCFICHNOIKN)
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
		if (FJGEBJEBPJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FJGEBJEBPJG);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		DEMNKNDBLGH.WriteTo(PIDKCNDGKEF, PPBOGNKIBCN);
		if (FDGEILFLDCM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FDGEILFLDCM);
		}
		if (JCFICHNOIKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JCFICHNOIKN);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BOBALGHDLJE);
	}

	[DebuggerNonUserCode]
	public BOBALGHDLJE()
	{
	}

	[DebuggerNonUserCode]
	public BOBALGHDLJE(BOBALGHDLJE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH.Clone();
		EFLEIHGJPCA = FAGMGGJEEDO.EFLEIHGJPCA;
		CDKBMOAOHBB = FAGMGGJEEDO.CDKBMOAOHBB;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FJGEBJEBPJG != 0)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= DEMNKNDBLGH.GetHashCode();
		if (FDGEILFLDCM != 0)
		{
			num ^= FDGEILFLDCM.GetHashCode();
		}
		if (JCFICHNOIKN != 0)
		{
			num ^= JCFICHNOIKN.GetHashCode();
		}
		return num;
	}
}
