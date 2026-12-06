using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class KPAOBOGOBPA : IMessage<KPAOBOGOBPA>, IMessage, IEquatable<KPAOBOGOBPA>, IDeepCloneable<KPAOBOGOBPA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KPAOBOGOBPA> MMNJJHHIGGP = new MessageParser<KPAOBOGOBPA>(() => new KPAOBOGOBPA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ILAOPHKIGHF = 1;

	private uint BNIKBKNGJNJ;

	public const int LJCNCCECICA = 2;

	private static readonly MapField<uint, long>.Codec DALINNJAJPK = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 18u);

	private readonly MapField<uint, long> LEJNBOEHJKK = new MapField<uint, long>();

	public const int CKMNLFFDDCK = 3;

	private static readonly FieldCodec<uint> EKLGKPBNHAP = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GPJILCIPOGN = new RepeatedField<uint>();

	public const int BMHLOFDJGAD = 4;

	private static readonly MapField<uint, long>.Codec NKDJKLBFNKD = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 34u);

	private readonly MapField<uint, long> ENNJPBOLDEB = new MapField<uint, long>();

	public const int HFFHBHBHFBE = 5;

	private static readonly MapField<uint, NGIGNMFJIPO>.Codec CACOBHBHKDK = new MapField<uint, NGIGNMFJIPO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NGIGNMFJIPO.IDHIIDONIOL), 42u);

	private readonly MapField<uint, NGIGNMFJIPO> LNHMGMMECPI = new MapField<uint, NGIGNMFJIPO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KPAOBOGOBPA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PMKJECNDEND
	{
		get
		{
			return BNIKBKNGJNJ;
		}
		set
		{
			BNIKBKNGJNJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, long> LNOMCIBJAMI => LEJNBOEHJKK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> EFGBCOKGEMD => GPJILCIPOGN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, long> ONAHILOCLMM => ENNJPBOLDEB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, NGIGNMFJIPO> FGPDEGDPAOK => LNHMGMMECPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KPAOBOGOBPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PMKJECNDEND != 0)
			{
				PMKJECNDEND = FAGMGGJEEDO.PMKJECNDEND;
			}
			LEJNBOEHJKK.Add(FAGMGGJEEDO.LEJNBOEHJKK);
			GPJILCIPOGN.Add(FAGMGGJEEDO.GPJILCIPOGN);
			ENNJPBOLDEB.Add(FAGMGGJEEDO.ENNJPBOLDEB);
			LNHMGMMECPI.Add(FAGMGGJEEDO.LNHMGMMECPI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				PMKJECNDEND = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				LEJNBOEHJKK.AddEntriesFrom(ref NJLELAOLJLP, DALINNJAJPK);
				break;
			case 24u:
			case 26u:
				GPJILCIPOGN.AddEntriesFrom(ref NJLELAOLJLP, EKLGKPBNHAP);
				break;
			case 34u:
				ENNJPBOLDEB.AddEntriesFrom(ref NJLELAOLJLP, NKDJKLBFNKD);
				break;
			case 42u:
				LNHMGMMECPI.AddEntriesFrom(ref NJLELAOLJLP, CACOBHBHKDK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPAOBOGOBPA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PMKJECNDEND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMKJECNDEND);
		}
		num += LEJNBOEHJKK.CalculateSize(DALINNJAJPK);
		num += GPJILCIPOGN.CalculateSize(EKLGKPBNHAP);
		num += ENNJPBOLDEB.CalculateSize(NKDJKLBFNKD);
		num += LNHMGMMECPI.CalculateSize(CACOBHBHKDK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPAOBOGOBPA Clone()
	{
		return new KPAOBOGOBPA(this);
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
		if (PMKJECNDEND != 0)
		{
			num ^= PMKJECNDEND.GetHashCode();
		}
		num ^= LNOMCIBJAMI.GetHashCode();
		num ^= GPJILCIPOGN.GetHashCode();
		num ^= ONAHILOCLMM.GetHashCode();
		num ^= FGPDEGDPAOK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KPAOBOGOBPA(KPAOBOGOBPA FAGMGGJEEDO)
		: this()
	{
		BNIKBKNGJNJ = FAGMGGJEEDO.BNIKBKNGJNJ;
		LEJNBOEHJKK = FAGMGGJEEDO.LEJNBOEHJKK.Clone();
		GPJILCIPOGN = FAGMGGJEEDO.GPJILCIPOGN.Clone();
		ENNJPBOLDEB = FAGMGGJEEDO.ENNJPBOLDEB.Clone();
		LNHMGMMECPI = FAGMGGJEEDO.LNHMGMMECPI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PMKJECNDEND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PMKJECNDEND);
		}
		LEJNBOEHJKK.WriteTo(ref PIDKCNDGKEF, DALINNJAJPK);
		GPJILCIPOGN.WriteTo(ref PIDKCNDGKEF, EKLGKPBNHAP);
		ENNJPBOLDEB.WriteTo(ref PIDKCNDGKEF, NKDJKLBFNKD);
		LNHMGMMECPI.WriteTo(ref PIDKCNDGKEF, CACOBHBHKDK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KPAOBOGOBPA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KPAOBOGOBPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PMKJECNDEND != FAGMGGJEEDO.PMKJECNDEND)
		{
			return false;
		}
		if (!LNOMCIBJAMI.Equals(FAGMGGJEEDO.LNOMCIBJAMI))
		{
			return false;
		}
		if (!GPJILCIPOGN.Equals(FAGMGGJEEDO.GPJILCIPOGN))
		{
			return false;
		}
		if (!ONAHILOCLMM.Equals(FAGMGGJEEDO.ONAHILOCLMM))
		{
			return false;
		}
		if (!FGPDEGDPAOK.Equals(FAGMGGJEEDO.FGPDEGDPAOK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29012u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
