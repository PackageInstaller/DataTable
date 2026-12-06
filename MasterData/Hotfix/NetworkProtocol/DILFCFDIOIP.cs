using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DILFCFDIOIP : IMessage<DILFCFDIOIP>, IMessage, IEquatable<DILFCFDIOIP>, IDeepCloneable<DILFCFDIOIP>, IBufferMessage
{
	private static readonly MessageParser<DILFCFDIOIP> MMNJJHHIGGP = new MessageParser<DILFCFDIOIP>(() => new DILFCFDIOIP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private long NAJBBPEDLOM;

	public const int PDCMFOGFFMG = 2;

	private long FCJGJEGHJEF;

	public const int PAIMCPPOHAI = 3;

	private ulong BCMPLBCHPBF;

	public const int KDFOIHFAAOO = 4;

	private uint NPLLNEFOLKK;

	public const int OKMLHDAHKMB = 5;

	private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

	public const int GKPKMMEMDFD = 6;

	private static readonly MapField<uint, uint>.Codec DDEIBBBNEEI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> MPKIFDKKIGD = new MapField<uint, uint>();

	public const int DOBONPOHPKE = 7;

	private long OLGEKMIJDJJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DILFCFDIOIP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BJHIGAPDGBP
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
	[GeneratedCode("protoc", null)]
	public long KBHCBAHHAOO
	{
		get
		{
			return FCJGJEGHJEF;
		}
		set
		{
			FCJGJEGHJEF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IFAGJBMDIEC
	{
		get
		{
			return NPLLNEFOLKK;
		}
		set
		{
			NPLLNEFOLKK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> FCFNMMLHOJA => MPKIFDKKIGD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DILFCFDIOIP Clone()
	{
		return new DILFCFDIOIP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KBHCBAHHAOO != 0L)
		{
			num ^= KBHCBAHHAOO.GetHashCode();
		}
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (IFAGJBMDIEC != 0)
		{
			num ^= IFAGJBMDIEC.GetHashCode();
		}
		num ^= CDLGLPAMBLK.GetHashCode();
		num ^= FCFNMMLHOJA.GetHashCode();
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(BJHIGAPDGBP);
		}
		if (KBHCBAHHAOO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(KBHCBAHHAOO);
		}
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (IFAGJBMDIEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IFAGJBMDIEC);
		}
		NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
		MPKIFDKKIGD.WriteTo(ref PIDKCNDGKEF, DDEIBBBNEEI);
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DILFCFDIOIP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DILFCFDIOIP FAGMGGJEEDO)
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
		if (KBHCBAHHAOO != FAGMGGJEEDO.KBHCBAHHAOO)
		{
			return false;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (IFAGJBMDIEC != FAGMGGJEEDO.IFAGJBMDIEC)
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
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DILFCFDIOIP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BJHIGAPDGBP);
		}
		if (KBHCBAHHAOO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KBHCBAHHAOO);
		}
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (IFAGJBMDIEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFAGJBMDIEC);
		}
		num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
		num += MPKIFDKKIGD.CalculateSize(DDEIBBBNEEI);
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				KBHCBAHHAOO = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 32u:
				IFAGJBMDIEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
				break;
			case 50u:
				MPKIFDKKIGD.AddEntriesFrom(ref NJLELAOLJLP, DDEIBBBNEEI);
				break;
			case 56u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DILFCFDIOIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KBHCBAHHAOO != 0L)
			{
				KBHCBAHHAOO = FAGMGGJEEDO.KBHCBAHHAOO;
			}
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.IFAGJBMDIEC != 0)
			{
				IFAGJBMDIEC = FAGMGGJEEDO.IFAGJBMDIEC;
			}
			NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
			MPKIFDKKIGD.Add(FAGMGGJEEDO.MPKIFDKKIGD);
			if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
			{
				OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DILFCFDIOIP(DILFCFDIOIP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FCJGJEGHJEF = FAGMGGJEEDO.FCJGJEGHJEF;
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		NPLLNEFOLKK = FAGMGGJEEDO.NPLLNEFOLKK;
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		MPKIFDKKIGD = FAGMGGJEEDO.MPKIFDKKIGD.Clone();
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
