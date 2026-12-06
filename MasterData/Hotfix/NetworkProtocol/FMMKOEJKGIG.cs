using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FMMKOEJKGIG : IMessage<FMMKOEJKGIG>, IMessage, IEquatable<FMMKOEJKGIG>, IDeepCloneable<FMMKOEJKGIG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FMMKOEJKGIG> MMNJJHHIGGP = new MessageParser<FMMKOEJKGIG>(() => new FMMKOEJKGIG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AFIFDJNJODJ = 1;

	private uint IOKAECFPEIB;

	public const int ENJCPCHOKAH = 2;

	private static readonly MapField<uint, HFHKNAIFFPE>.Codec IBJMGPJAJBL = new MapField<uint, HFHKNAIFFPE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HFHKNAIFFPE.IDHIIDONIOL), 18u);

	private readonly MapField<uint, HFHKNAIFFPE> MKJOAIPDBCG = new MapField<uint, HFHKNAIFFPE>();

	public const int ECAGFCIGFON = 3;

	private static readonly MapField<uint, uint>.Codec INLKEMOBIJM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> IOOJGHDLPMG = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FMMKOEJKGIG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(183);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MJBLFKOOPJB
	{
		get
		{
			return IOKAECFPEIB;
		}
		set
		{
			IOKAECFPEIB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HFHKNAIFFPE> PHLGLILIGEJ => MKJOAIPDBCG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> LOKAJHAJNPJ => IOOJGHDLPMG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FMMKOEJKGIG()
	{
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
				MJBLFKOOPJB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MKJOAIPDBCG.AddEntriesFrom(ref NJLELAOLJLP, IBJMGPJAJBL);
				break;
			case 26u:
				IOOJGHDLPMG.AddEntriesFrom(ref NJLELAOLJLP, INLKEMOBIJM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FMMKOEJKGIG Clone()
	{
		return new FMMKOEJKGIG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FMMKOEJKGIG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MJBLFKOOPJB != 0)
			{
				MJBLFKOOPJB = FAGMGGJEEDO.MJBLFKOOPJB;
			}
			MKJOAIPDBCG.Add(FAGMGGJEEDO.MKJOAIPDBCG);
			IOOJGHDLPMG.Add(FAGMGGJEEDO.IOOJGHDLPMG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29312u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMMKOEJKGIG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MJBLFKOOPJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MJBLFKOOPJB);
		}
		MKJOAIPDBCG.WriteTo(ref PIDKCNDGKEF, IBJMGPJAJBL);
		IOOJGHDLPMG.WriteTo(ref PIDKCNDGKEF, INLKEMOBIJM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MJBLFKOOPJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJBLFKOOPJB);
		}
		num += MKJOAIPDBCG.CalculateSize(IBJMGPJAJBL);
		num += IOOJGHDLPMG.CalculateSize(INLKEMOBIJM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MJBLFKOOPJB != 0)
		{
			num ^= MJBLFKOOPJB.GetHashCode();
		}
		num ^= PHLGLILIGEJ.GetHashCode();
		num ^= LOKAJHAJNPJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FMMKOEJKGIG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MJBLFKOOPJB != FAGMGGJEEDO.MJBLFKOOPJB)
		{
			return false;
		}
		if (!PHLGLILIGEJ.Equals(FAGMGGJEEDO.PHLGLILIGEJ))
		{
			return false;
		}
		if (!LOKAJHAJNPJ.Equals(FAGMGGJEEDO.LOKAJHAJNPJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FMMKOEJKGIG(FMMKOEJKGIG FAGMGGJEEDO)
		: this()
	{
		IOKAECFPEIB = FAGMGGJEEDO.IOKAECFPEIB;
		MKJOAIPDBCG = FAGMGGJEEDO.MKJOAIPDBCG.Clone();
		IOOJGHDLPMG = FAGMGGJEEDO.IOOJGHDLPMG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
