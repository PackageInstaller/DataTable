using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OBJOLGFCDLG : IMessage<OBJOLGFCDLG>, IMessage, IEquatable<OBJOLGFCDLG>, IDeepCloneable<OBJOLGFCDLG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OBJOLGFCDLG> MMNJJHHIGGP = new MessageParser<OBJOLGFCDLG>(() => new OBJOLGFCDLG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int OKMLHDAHKMB = 2;

	private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

	public const int GKPKMMEMDFD = 3;

	private static readonly MapField<uint, uint>.Codec DDEIBBBNEEI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> MPKIFDKKIGD = new MapField<uint, uint>();

	public const int EIBPCIGGDEM = 4;

	private static readonly MapField<uint, uint>.Codec ELJHCPDGEMN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> MMFLDMLOAHN = new MapField<uint, uint>();

	public const int AOHOBOHMNFO = 5;

	private uint MCGBAJNEEEL;

	public const int ONHCKABAAJK = 6;

	private uint FDHCKDDPOFH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OBJOLGFCDLG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarV2Reflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> FCFNMMLHOJA => MPKIFDKKIGD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> PIFIBDINADG => MMFLDMLOAHN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KMOLHLGPJBE
	{
		get
		{
			return MCGBAJNEEEL;
		}
		set
		{
			MCGBAJNEEEL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HNJGJGBECMA
	{
		get
		{
			return FDHCKDDPOFH;
		}
		set
		{
			FDHCKDDPOFH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
		num += MPKIFDKKIGD.CalculateSize(DDEIBBBNEEI);
		num += MMFLDMLOAHN.CalculateSize(ELJHCPDGEMN);
		if (KMOLHLGPJBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMOLHLGPJBE);
		}
		if (HNJGJGBECMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HNJGJGBECMA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBJOLGFCDLG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
				break;
			case 26u:
				MPKIFDKKIGD.AddEntriesFrom(ref NJLELAOLJLP, DDEIBBBNEEI);
				break;
			case 34u:
				MMFLDMLOAHN.AddEntriesFrom(ref NJLELAOLJLP, ELJHCPDGEMN);
				break;
			case 40u:
				KMOLHLGPJBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HNJGJGBECMA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OBJOLGFCDLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		if (!FCFNMMLHOJA.Equals(FAGMGGJEEDO.FCFNMMLHOJA))
		{
			return false;
		}
		if (!PIFIBDINADG.Equals(FAGMGGJEEDO.PIFIBDINADG))
		{
			return false;
		}
		if (KMOLHLGPJBE != FAGMGGJEEDO.KMOLHLGPJBE)
		{
			return false;
		}
		if (HNJGJGBECMA != FAGMGGJEEDO.HNJGJGBECMA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
		MPKIFDKKIGD.WriteTo(ref PIDKCNDGKEF, DDEIBBBNEEI);
		MMFLDMLOAHN.WriteTo(ref PIDKCNDGKEF, ELJHCPDGEMN);
		if (KMOLHLGPJBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KMOLHLGPJBE);
		}
		if (HNJGJGBECMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HNJGJGBECMA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OBJOLGFCDLG(OBJOLGFCDLG FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		MPKIFDKKIGD = FAGMGGJEEDO.MPKIFDKKIGD.Clone();
		MMFLDMLOAHN = FAGMGGJEEDO.MMFLDMLOAHN.Clone();
		MCGBAJNEEEL = FAGMGGJEEDO.MCGBAJNEEEL;
		FDHCKDDPOFH = FAGMGGJEEDO.FDHCKDDPOFH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OBJOLGFCDLG()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 22094u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OBJOLGFCDLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
			MPKIFDKKIGD.Add(FAGMGGJEEDO.MPKIFDKKIGD);
			MMFLDMLOAHN.Add(FAGMGGJEEDO.MMFLDMLOAHN);
			if (FAGMGGJEEDO.KMOLHLGPJBE != 0)
			{
				KMOLHLGPJBE = FAGMGGJEEDO.KMOLHLGPJBE;
			}
			if (FAGMGGJEEDO.HNJGJGBECMA != 0)
			{
				HNJGJGBECMA = FAGMGGJEEDO.HNJGJGBECMA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		num ^= CDLGLPAMBLK.GetHashCode();
		num ^= FCFNMMLHOJA.GetHashCode();
		num ^= PIFIBDINADG.GetHashCode();
		if (KMOLHLGPJBE != 0)
		{
			num ^= KMOLHLGPJBE.GetHashCode();
		}
		if (HNJGJGBECMA != 0)
		{
			num ^= HNJGJGBECMA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OBJOLGFCDLG Clone()
	{
		return new OBJOLGFCDLG(this);
	}
}
