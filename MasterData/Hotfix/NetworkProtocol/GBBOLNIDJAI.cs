using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GBBOLNIDJAI : IMessage<GBBOLNIDJAI>, IMessage, IEquatable<GBBOLNIDJAI>, IDeepCloneable<GBBOLNIDJAI>, IBufferMessage
{
	private static readonly MessageParser<GBBOLNIDJAI> MMNJJHHIGGP = new MessageParser<GBBOLNIDJAI>(() => new GBBOLNIDJAI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DBJFFJCOBED = 1;

	private static readonly MapField<uint, bool>.Codec DBCKMKMJLLK = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 10u);

	private readonly MapField<uint, bool> JNCEEPCJKOK = new MapField<uint, bool>();

	public const int DKAMLGPCAON = 2;

	private static readonly MapField<uint, bool>.Codec LKHKHLJFABF = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> DFOPBLMJJKN = new MapField<uint, bool>();

	public const int OHMJNNDLBJA = 3;

	private static readonly MapField<uint, bool>.Codec KACEMFGIOOM = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<uint, bool> LPCNHJMDOIK = new MapField<uint, bool>();

	public const int JCKDJPOONIK = 4;

	private static readonly MapField<uint, bool>.Codec CFHAJHAHMGC = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 34u);

	private readonly MapField<uint, bool> DMPDMGGOFOJ = new MapField<uint, bool>();

	public const int MLNGODDAIAE = 5;

	private static readonly MapField<uint, bool>.Codec BIFLIIDCOLO = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 42u);

	private readonly MapField<uint, bool> PLEMMOBHJHO = new MapField<uint, bool>();

	public const int MKGEMDJCCIE = 6;

	private static readonly MapField<uint, bool>.Codec FBHAAMAJPDO = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 50u);

	private readonly MapField<uint, bool> JMLHLNJJGDK = new MapField<uint, bool>();

	public const int IKECJDPBFCF = 7;

	private HIEGCDMILHP NKOBLLMECFK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GBBOLNIDJAI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> OFOKAMDGJAC => JNCEEPCJKOK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> HGOLLIJAOMA => DFOPBLMJJKN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> FDNAHPFMOJH => LPCNHJMDOIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> NMNBEKBLDIP => DMPDMGGOFOJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> OMEEHFKADOE => PLEMMOBHJHO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> OPDDKKJDFHE => JMLHLNJJGDK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HIEGCDMILHP IODAHIMIHPH
	{
		get
		{
			return NKOBLLMECFK;
		}
		set
		{
			NKOBLLMECFK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBBOLNIDJAI Clone()
	{
		return new GBBOLNIDJAI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += JNCEEPCJKOK.CalculateSize(DBCKMKMJLLK);
		num += DFOPBLMJJKN.CalculateSize(LKHKHLJFABF);
		num += LPCNHJMDOIK.CalculateSize(KACEMFGIOOM);
		num += DMPDMGGOFOJ.CalculateSize(CFHAJHAHMGC);
		num += PLEMMOBHJHO.CalculateSize(BIFLIIDCOLO);
		num += JMLHLNJJGDK.CalculateSize(FBHAAMAJPDO);
		if (NKOBLLMECFK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IODAHIMIHPH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBBOLNIDJAI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OFOKAMDGJAC.GetHashCode();
		num ^= HGOLLIJAOMA.GetHashCode();
		num ^= FDNAHPFMOJH.GetHashCode();
		num ^= NMNBEKBLDIP.GetHashCode();
		num ^= OMEEHFKADOE.GetHashCode();
		num ^= OPDDKKJDFHE.GetHashCode();
		if (NKOBLLMECFK != null)
		{
			num ^= IODAHIMIHPH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GBBOLNIDJAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OFOKAMDGJAC.Equals(FAGMGGJEEDO.OFOKAMDGJAC))
		{
			return false;
		}
		if (!HGOLLIJAOMA.Equals(FAGMGGJEEDO.HGOLLIJAOMA))
		{
			return false;
		}
		if (!FDNAHPFMOJH.Equals(FAGMGGJEEDO.FDNAHPFMOJH))
		{
			return false;
		}
		if (!NMNBEKBLDIP.Equals(FAGMGGJEEDO.NMNBEKBLDIP))
		{
			return false;
		}
		if (!OMEEHFKADOE.Equals(FAGMGGJEEDO.OMEEHFKADOE))
		{
			return false;
		}
		if (!OPDDKKJDFHE.Equals(FAGMGGJEEDO.OPDDKKJDFHE))
		{
			return false;
		}
		if (!object.Equals(IODAHIMIHPH, FAGMGGJEEDO.IODAHIMIHPH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				JNCEEPCJKOK.AddEntriesFrom(ref NJLELAOLJLP, DBCKMKMJLLK);
				break;
			case 18u:
				DFOPBLMJJKN.AddEntriesFrom(ref NJLELAOLJLP, LKHKHLJFABF);
				break;
			case 26u:
				LPCNHJMDOIK.AddEntriesFrom(ref NJLELAOLJLP, KACEMFGIOOM);
				break;
			case 34u:
				DMPDMGGOFOJ.AddEntriesFrom(ref NJLELAOLJLP, CFHAJHAHMGC);
				break;
			case 42u:
				PLEMMOBHJHO.AddEntriesFrom(ref NJLELAOLJLP, BIFLIIDCOLO);
				break;
			case 50u:
				JMLHLNJJGDK.AddEntriesFrom(ref NJLELAOLJLP, FBHAAMAJPDO);
				break;
			case 58u:
				if (NKOBLLMECFK == null)
				{
					IODAHIMIHPH = new HIEGCDMILHP();
				}
				NJLELAOLJLP.ReadMessage(IODAHIMIHPH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBBOLNIDJAI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GBBOLNIDJAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		JNCEEPCJKOK.Add(FAGMGGJEEDO.JNCEEPCJKOK);
		DFOPBLMJJKN.Add(FAGMGGJEEDO.DFOPBLMJJKN);
		LPCNHJMDOIK.Add(FAGMGGJEEDO.LPCNHJMDOIK);
		DMPDMGGOFOJ.Add(FAGMGGJEEDO.DMPDMGGOFOJ);
		PLEMMOBHJHO.Add(FAGMGGJEEDO.PLEMMOBHJHO);
		JMLHLNJJGDK.Add(FAGMGGJEEDO.JMLHLNJJGDK);
		if (FAGMGGJEEDO.NKOBLLMECFK != null)
		{
			if (NKOBLLMECFK == null)
			{
				IODAHIMIHPH = new HIEGCDMILHP();
			}
			IODAHIMIHPH.MergeFrom(FAGMGGJEEDO.IODAHIMIHPH);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBBOLNIDJAI(GBBOLNIDJAI FAGMGGJEEDO)
		: this()
	{
		JNCEEPCJKOK = FAGMGGJEEDO.JNCEEPCJKOK.Clone();
		DFOPBLMJJKN = FAGMGGJEEDO.DFOPBLMJJKN.Clone();
		LPCNHJMDOIK = FAGMGGJEEDO.LPCNHJMDOIK.Clone();
		DMPDMGGOFOJ = FAGMGGJEEDO.DMPDMGGOFOJ.Clone();
		PLEMMOBHJHO = FAGMGGJEEDO.PLEMMOBHJHO.Clone();
		JMLHLNJJGDK = FAGMGGJEEDO.JMLHLNJJGDK.Clone();
		NKOBLLMECFK = ((FAGMGGJEEDO.NKOBLLMECFK != null) ? FAGMGGJEEDO.NKOBLLMECFK.Clone() : null);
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JNCEEPCJKOK.WriteTo(ref PIDKCNDGKEF, DBCKMKMJLLK);
		DFOPBLMJJKN.WriteTo(ref PIDKCNDGKEF, LKHKHLJFABF);
		LPCNHJMDOIK.WriteTo(ref PIDKCNDGKEF, KACEMFGIOOM);
		DMPDMGGOFOJ.WriteTo(ref PIDKCNDGKEF, CFHAJHAHMGC);
		PLEMMOBHJHO.WriteTo(ref PIDKCNDGKEF, BIFLIIDCOLO);
		JMLHLNJJGDK.WriteTo(ref PIDKCNDGKEF, FBHAAMAJPDO);
		if (NKOBLLMECFK != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(IODAHIMIHPH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
