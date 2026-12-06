using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class FAPLGEBCHKF : IMessage<FAPLGEBCHKF>, IMessage, IEquatable<FAPLGEBCHKF>, IDeepCloneable<FAPLGEBCHKF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FAPLGEBCHKF> MMNJJHHIGGP = new MessageParser<FAPLGEBCHKF>(() => new FAPLGEBCHKF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int EIFDEJABIMO = 2;

	private static readonly MapField<uint, KKHIALHCCFB>.Codec HAKGPDOMLIB = new MapField<uint, KKHIALHCCFB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KKHIALHCCFB.IDHIIDONIOL), 18u);

	private readonly MapField<uint, KKHIALHCCFB> AFDEOGDGEON = new MapField<uint, KKHIALHCCFB>();

	public const int BIEOJOFPEEH = 3;

	private static readonly FieldCodec<KDIKNDHONGM> MHMDCOCEGBC = FieldCodec.ForMessage(26u, KDIKNDHONGM.IDHIIDONIOL);

	private readonly RepeatedField<KDIKNDHONGM> MJOHDLJGANJ = new RepeatedField<KDIKNDHONGM>();

	public const int LAENKNJAKIM = 4;

	private bool BGKPHMGDGDB;

	public const int JIOCLOJNOOM = 5;

	private static readonly FieldCodec<KDIKNDHONGM> NHINLLOMOGJ = FieldCodec.ForMessage(42u, KDIKNDHONGM.IDHIIDONIOL);

	private readonly RepeatedField<KDIKNDHONGM> DMALBLEFOBN = new RepeatedField<KDIKNDHONGM>();

	public const int CPHGJKEPAPG = 6;

	private int DLDDAHJJDIO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FAPLGEBCHKF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, KKHIALHCCFB> BGKNEBDPCBM => AFDEOGDGEON;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KDIKNDHONGM> DIKIAIPKKEG => MJOHDLJGANJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool JDKGBMHOFIH
	{
		get
		{
			return BGKPHMGDGDB;
		}
		set
		{
			BGKPHMGDGDB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KDIKNDHONGM> PJNGGMAEMBI => DMALBLEFOBN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int NCIGKMGMEJI
	{
		get
		{
			return DLDDAHJJDIO;
		}
		set
		{
			DLDDAHJJDIO = value;
		}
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				AFDEOGDGEON.AddEntriesFrom(ref NJLELAOLJLP, HAKGPDOMLIB);
				break;
			case 26u:
				MJOHDLJGANJ.AddEntriesFrom(ref NJLELAOLJLP, MHMDCOCEGBC);
				break;
			case 32u:
				JDKGBMHOFIH = NJLELAOLJLP.ReadBool();
				break;
			case 42u:
				DMALBLEFOBN.AddEntriesFrom(ref NJLELAOLJLP, NHINLLOMOGJ);
				break;
			case 48u:
				NCIGKMGMEJI = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 12435u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FAPLGEBCHKF(FAPLGEBCHKF FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		AFDEOGDGEON = FAGMGGJEEDO.AFDEOGDGEON.Clone();
		MJOHDLJGANJ = FAGMGGJEEDO.MJOHDLJGANJ.Clone();
		BGKPHMGDGDB = FAGMGGJEEDO.BGKPHMGDGDB;
		DMALBLEFOBN = FAGMGGJEEDO.DMALBLEFOBN.Clone();
		DLDDAHJJDIO = FAGMGGJEEDO.DLDDAHJJDIO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		num ^= BGKNEBDPCBM.GetHashCode();
		num ^= MJOHDLJGANJ.GetHashCode();
		if (JDKGBMHOFIH)
		{
			num ^= JDKGBMHOFIH.GetHashCode();
		}
		num ^= DMALBLEFOBN.GetHashCode();
		if (NCIGKMGMEJI != 0)
		{
			num ^= NCIGKMGMEJI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FAPLGEBCHKF FAGMGGJEEDO)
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
		if (!BGKNEBDPCBM.Equals(FAGMGGJEEDO.BGKNEBDPCBM))
		{
			return false;
		}
		if (!MJOHDLJGANJ.Equals(FAGMGGJEEDO.MJOHDLJGANJ))
		{
			return false;
		}
		if (JDKGBMHOFIH != FAGMGGJEEDO.JDKGBMHOFIH)
		{
			return false;
		}
		if (!DMALBLEFOBN.Equals(FAGMGGJEEDO.DMALBLEFOBN))
		{
			return false;
		}
		if (NCIGKMGMEJI != FAGMGGJEEDO.NCIGKMGMEJI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FAPLGEBCHKF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FAPLGEBCHKF Clone()
	{
		return new FAPLGEBCHKF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		AFDEOGDGEON.WriteTo(ref PIDKCNDGKEF, HAKGPDOMLIB);
		MJOHDLJGANJ.WriteTo(ref PIDKCNDGKEF, MHMDCOCEGBC);
		if (JDKGBMHOFIH)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(JDKGBMHOFIH);
		}
		DMALBLEFOBN.WriteTo(ref PIDKCNDGKEF, NHINLLOMOGJ);
		if (NCIGKMGMEJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(NCIGKMGMEJI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FAPLGEBCHKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			AFDEOGDGEON.Add(FAGMGGJEEDO.AFDEOGDGEON);
			MJOHDLJGANJ.Add(FAGMGGJEEDO.MJOHDLJGANJ);
			if (FAGMGGJEEDO.JDKGBMHOFIH)
			{
				JDKGBMHOFIH = FAGMGGJEEDO.JDKGBMHOFIH;
			}
			DMALBLEFOBN.Add(FAGMGGJEEDO.DMALBLEFOBN);
			if (FAGMGGJEEDO.NCIGKMGMEJI != 0)
			{
				NCIGKMGMEJI = FAGMGGJEEDO.NCIGKMGMEJI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FAPLGEBCHKF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		num += AFDEOGDGEON.CalculateSize(HAKGPDOMLIB);
		num += MJOHDLJGANJ.CalculateSize(MHMDCOCEGBC);
		if (JDKGBMHOFIH)
		{
			num += 2;
		}
		num += DMALBLEFOBN.CalculateSize(NHINLLOMOGJ);
		if (NCIGKMGMEJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NCIGKMGMEJI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
