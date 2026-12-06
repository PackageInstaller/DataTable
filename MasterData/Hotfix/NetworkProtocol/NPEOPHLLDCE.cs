using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NPEOPHLLDCE : IMessage<NPEOPHLLDCE>, IMessage, IEquatable<NPEOPHLLDCE>, IDeepCloneable<NPEOPHLLDCE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NPEOPHLLDCE> MMNJJHHIGGP = new MessageParser<NPEOPHLLDCE>(() => new NPEOPHLLDCE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int JNONLHKPFIG = 2;

	private int JLIHAIEJNOA;

	public const int LGJGEALGIBK = 3;

	private int JCGGNJMJEHE;

	public const int LKMFBFFEDAK = 4;

	private uint JIBLHLBHOCC;

	public const int LPDMKABEHLJ = 5;

	private uint PPEKMLDDNND;

	public const int LAJALFJENKH = 6;

	private int PIHDDFKBLJN;

	public const int ODJLEHNJDKA = 7;

	private int ECFDLOPEDMB;

	public const int OAALJAMNOCF = 8;

	private static readonly MapField<uint, int>.Codec COCECHAAIIM = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 66u);

	private readonly MapField<uint, int> PBMIICCLFFN = new MapField<uint, int>();

	public const int HDMNCBDEHAN = 9;

	private static readonly MapField<uint, int>.Codec MEIIABPHEOC = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 74u);

	private readonly MapField<uint, int> CEDIIICFPHC = new MapField<uint, int>();

	public const int EDKIPJPEBDO = 10;

	private static readonly MapField<int, int>.Codec OBEDNGGKFDO = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 82u);

	private readonly MapField<int, int> DLKGEPBFCNF = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NPEOPHLLDCE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RichmanReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int JDMGOCGLICP
	{
		get
		{
			return JLIHAIEJNOA;
		}
		set
		{
			JLIHAIEJNOA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public int OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public int IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HJHAJHLIGBI
	{
		get
		{
			return ECFDLOPEDMB;
		}
		set
		{
			ECFDLOPEDMB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, int> EMMLKKHOKCG => PBMIICCLFFN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, int> JCHCHHOKGNI => CEDIIICFPHC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> ILBHKILDBPB => DLKGEPBFCNF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NPEOPHLLDCE(NPEOPHLLDCE FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		JLIHAIEJNOA = FAGMGGJEEDO.JLIHAIEJNOA;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		ECFDLOPEDMB = FAGMGGJEEDO.ECFDLOPEDMB;
		PBMIICCLFFN = FAGMGGJEEDO.PBMIICCLFFN.Clone();
		CEDIIICFPHC = FAGMGGJEEDO.CEDIIICFPHC.Clone();
		DLKGEPBFCNF = FAGMGGJEEDO.DLKGEPBFCNF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NPEOPHLLDCE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (JDMGOCGLICP != FAGMGGJEEDO.JDMGOCGLICP)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (HJHAJHLIGBI != FAGMGGJEEDO.HJHAJHLIGBI)
		{
			return false;
		}
		if (!EMMLKKHOKCG.Equals(FAGMGGJEEDO.EMMLKKHOKCG))
		{
			return false;
		}
		if (!JCHCHHOKGNI.Equals(FAGMGGJEEDO.JCHCHHOKGNI))
		{
			return false;
		}
		if (!ILBHKILDBPB.Equals(FAGMGGJEEDO.ILBHKILDBPB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (JDMGOCGLICP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(JDMGOCGLICP);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(OOPCDMFNNIE);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(IILPPJKCLIO);
		}
		if (HJHAJHLIGBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(HJHAJHLIGBI);
		}
		PBMIICCLFFN.WriteTo(ref PIDKCNDGKEF, COCECHAAIIM);
		CEDIIICFPHC.WriteTo(ref PIDKCNDGKEF, MEIIABPHEOC);
		DLKGEPBFCNF.WriteTo(ref PIDKCNDGKEF, OBEDNGGKFDO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JDMGOCGLICP = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IILPPJKCLIO = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				HJHAJHLIGBI = NJLELAOLJLP.ReadInt32();
				break;
			case 66u:
				PBMIICCLFFN.AddEntriesFrom(ref NJLELAOLJLP, COCECHAAIIM);
				break;
			case 74u:
				CEDIIICFPHC.AddEntriesFrom(ref NJLELAOLJLP, MEIIABPHEOC);
				break;
			case 82u:
				DLKGEPBFCNF.AddEntriesFrom(ref NJLELAOLJLP, OBEDNGGKFDO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPEOPHLLDCE);
	}

	public uint KGGCAEPMFHB()
	{
		return 23007u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NPEOPHLLDCE Clone()
	{
		return new NPEOPHLLDCE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NPEOPHLLDCE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (JDMGOCGLICP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JDMGOCGLICP);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OOPCDMFNNIE);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IILPPJKCLIO);
		}
		if (HJHAJHLIGBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HJHAJHLIGBI);
		}
		num += PBMIICCLFFN.CalculateSize(COCECHAAIIM);
		num += CEDIIICFPHC.CalculateSize(MEIIABPHEOC);
		num += DLKGEPBFCNF.CalculateSize(OBEDNGGKFDO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (JDMGOCGLICP != 0)
		{
			num ^= JDMGOCGLICP.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (HJHAJHLIGBI != 0)
		{
			num ^= HJHAJHLIGBI.GetHashCode();
		}
		num ^= EMMLKKHOKCG.GetHashCode();
		num ^= JCHCHHOKGNI.GetHashCode();
		num ^= ILBHKILDBPB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NPEOPHLLDCE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.JDMGOCGLICP != 0)
			{
				JDMGOCGLICP = FAGMGGJEEDO.JDMGOCGLICP;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.IILPPJKCLIO != 0)
			{
				IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
			}
			if (FAGMGGJEEDO.HJHAJHLIGBI != 0)
			{
				HJHAJHLIGBI = FAGMGGJEEDO.HJHAJHLIGBI;
			}
			PBMIICCLFFN.Add(FAGMGGJEEDO.PBMIICCLFFN);
			CEDIIICFPHC.Add(FAGMGGJEEDO.CEDIIICFPHC);
			DLKGEPBFCNF.Add(FAGMGGJEEDO.DLKGEPBFCNF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
