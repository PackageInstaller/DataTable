using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IGECFELLKDA : IMessage<IGECFELLKDA>, IMessage, IEquatable<IGECFELLKDA>, IDeepCloneable<IGECFELLKDA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IGECFELLKDA> MMNJJHHIGGP = new MessageParser<IGECFELLKDA>(() => new IGECFELLKDA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LJCNCCECICA = 1;

	private static readonly MapField<uint, long>.Codec DALINNJAJPK = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 10u);

	private readonly MapField<uint, long> LEJNBOEHJKK = new MapField<uint, long>();

	public const int BMHLOFDJGAD = 2;

	private static readonly MapField<uint, long>.Codec NKDJKLBFNKD = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 18u);

	private readonly MapField<uint, long> ENNJPBOLDEB = new MapField<uint, long>();

	public const int HFFHBHBHFBE = 3;

	private static readonly MapField<uint, NGIGNMFJIPO>.Codec CACOBHBHKDK = new MapField<uint, NGIGNMFJIPO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NGIGNMFJIPO.IDHIIDONIOL), 26u);

	private readonly MapField<uint, NGIGNMFJIPO> LNHMGMMECPI = new MapField<uint, NGIGNMFJIPO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IGECFELLKDA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, long> LNOMCIBJAMI => LEJNBOEHJKK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, long> ONAHILOCLMM => ENNJPBOLDEB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, NGIGNMFJIPO> FGPDEGDPAOK => LNHMGMMECPI;

	public uint KGGCAEPMFHB()
	{
		return 29165u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGECFELLKDA(IGECFELLKDA FAGMGGJEEDO)
		: this()
	{
		LEJNBOEHJKK = FAGMGGJEEDO.LEJNBOEHJKK.Clone();
		ENNJPBOLDEB = FAGMGGJEEDO.ENNJPBOLDEB.Clone();
		LNHMGMMECPI = FAGMGGJEEDO.LNHMGMMECPI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IGECFELLKDA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LEJNBOEHJKK.WriteTo(ref PIDKCNDGKEF, DALINNJAJPK);
		ENNJPBOLDEB.WriteTo(ref PIDKCNDGKEF, NKDJKLBFNKD);
		LNHMGMMECPI.WriteTo(ref PIDKCNDGKEF, CACOBHBHKDK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IGECFELLKDA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LEJNBOEHJKK.Add(FAGMGGJEEDO.LEJNBOEHJKK);
			ENNJPBOLDEB.Add(FAGMGGJEEDO.ENNJPBOLDEB);
			LNHMGMMECPI.Add(FAGMGGJEEDO.LNHMGMMECPI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGECFELLKDA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LNOMCIBJAMI.GetHashCode();
		num ^= ONAHILOCLMM.GetHashCode();
		num ^= FGPDEGDPAOK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IGECFELLKDA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LNOMCIBJAMI.Equals(FAGMGGJEEDO.LNOMCIBJAMI))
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGECFELLKDA Clone()
	{
		return new IGECFELLKDA(this);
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
			case 10u:
				LEJNBOEHJKK.AddEntriesFrom(ref NJLELAOLJLP, DALINNJAJPK);
				break;
			case 18u:
				ENNJPBOLDEB.AddEntriesFrom(ref NJLELAOLJLP, NKDJKLBFNKD);
				break;
			case 26u:
				LNHMGMMECPI.AddEntriesFrom(ref NJLELAOLJLP, CACOBHBHKDK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LEJNBOEHJKK.CalculateSize(DALINNJAJPK);
		num += ENNJPBOLDEB.CalculateSize(NKDJKLBFNKD);
		num += LNHMGMMECPI.CalculateSize(CACOBHBHKDK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
