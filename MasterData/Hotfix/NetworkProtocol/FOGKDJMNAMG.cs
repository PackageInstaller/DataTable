using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FOGKDJMNAMG : IMessage<FOGKDJMNAMG>, IMessage, IEquatable<FOGKDJMNAMG>, IDeepCloneable<FOGKDJMNAMG>, IBufferMessage
{
	private static readonly MessageParser<FOGKDJMNAMG> MMNJJHHIGGP = new MessageParser<FOGKDJMNAMG>(() => new FOGKDJMNAMG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKPBJFDBGIJ = 1;

	private static readonly FieldCodec<LPOKFKHMMPO> CDJAKNNAJPL = FieldCodec.ForMessage(10u, LPOKFKHMMPO.IDHIIDONIOL);

	private readonly RepeatedField<LPOKFKHMMPO> BBNALJPIKLN = new RepeatedField<LPOKFKHMMPO>();

	public const int DPBADMPNNDN = 2;

	private static readonly MapField<uint, uint>.Codec HMMJGFNCNFO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> DMHNLIGDCOL = new MapField<uint, uint>();

	public const int GHIFMDKICNB = 3;

	private uint NEBEOEIEGAI;

	public const int OGEDPHPEPBH = 4;

	private static readonly MapField<uint, LPOKFKHMMPO>.Codec CIEAEHBAGFJ = new MapField<uint, LPOKFKHMMPO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LPOKFKHMMPO.IDHIIDONIOL), 34u);

	private readonly MapField<uint, LPOKFKHMMPO> BJEMGEPLIDB = new MapField<uint, LPOKFKHMMPO>();

	public const int DPGEGIDMEEI = 5;

	private static readonly MapField<uint, BMCDGBPFMNH>.Codec AKENKKHOOBN = new MapField<uint, BMCDGBPFMNH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, BMCDGBPFMNH.IDHIIDONIOL), 42u);

	private readonly MapField<uint, BMCDGBPFMNH> MNHHMLOIGEA = new MapField<uint, BMCDGBPFMNH>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FOGKDJMNAMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public RepeatedField<LPOKFKHMMPO> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> GPENOCLDAFF => DMHNLIGDCOL;

	[GeneratedCode("protoc", null)]
	[Obsolete]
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
	[Obsolete]
	[DebuggerNonUserCode]
	public MapField<uint, LPOKFKHMMPO> INOJKGDIODI => BJEMGEPLIDB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, BMCDGBPFMNH> DDOHBPOFMJF => MNHHMLOIGEA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FOGKDJMNAMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
			DMHNLIGDCOL.Add(FAGMGGJEEDO.DMHNLIGDCOL);
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			BJEMGEPLIDB.Add(FAGMGGJEEDO.BJEMGEPLIDB);
			MNHHMLOIGEA.Add(FAGMGGJEEDO.MNHHMLOIGEA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 18u:
				DMHNLIGDCOL.AddEntriesFrom(ref NJLELAOLJLP, HMMJGFNCNFO);
				break;
			case 24u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				BJEMGEPLIDB.AddEntriesFrom(ref NJLELAOLJLP, CIEAEHBAGFJ);
				break;
			case 42u:
				MNHHMLOIGEA.AddEntriesFrom(ref NJLELAOLJLP, AKENKKHOOBN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOGKDJMNAMG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOGKDJMNAMG Clone()
	{
		return new FOGKDJMNAMG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOGKDJMNAMG(FOGKDJMNAMG FAGMGGJEEDO)
		: this()
	{
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		DMHNLIGDCOL = FAGMGGJEEDO.DMHNLIGDCOL.Clone();
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		BJEMGEPLIDB = FAGMGGJEEDO.BJEMGEPLIDB.Clone();
		MNHHMLOIGEA = FAGMGGJEEDO.MNHHMLOIGEA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FOGKDJMNAMG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FOGKDJMNAMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (!GPENOCLDAFF.Equals(FAGMGGJEEDO.GPENOCLDAFF))
		{
			return false;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (!INOJKGDIODI.Equals(FAGMGGJEEDO.INOJKGDIODI))
		{
			return false;
		}
		if (!DDOHBPOFMJF.Equals(FAGMGGJEEDO.DDOHBPOFMJF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		DMHNLIGDCOL.WriteTo(ref PIDKCNDGKEF, HMMJGFNCNFO);
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		BJEMGEPLIDB.WriteTo(ref PIDKCNDGKEF, CIEAEHBAGFJ);
		MNHHMLOIGEA.WriteTo(ref PIDKCNDGKEF, AKENKKHOOBN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BBNALJPIKLN.GetHashCode();
		num ^= GPENOCLDAFF.GetHashCode();
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		num ^= INOJKGDIODI.GetHashCode();
		num ^= DDOHBPOFMJF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		num += DMHNLIGDCOL.CalculateSize(HMMJGFNCNFO);
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		num += BJEMGEPLIDB.CalculateSize(CIEAEHBAGFJ);
		num += MNHHMLOIGEA.CalculateSize(AKENKKHOOBN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
