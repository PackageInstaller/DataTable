using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IBNPMAKPONJ : IMessage<IBNPMAKPONJ>, IMessage, IEquatable<IBNPMAKPONJ>, IDeepCloneable<IBNPMAKPONJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IBNPMAKPONJ> MMNJJHHIGGP = new MessageParser<IBNPMAKPONJ>(() => new IBNPMAKPONJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KNPLGCJIAMO = 1;

	private uint FNBDIEJNGMI;

	public const int GMFGLBJBFEG = 2;

	private static readonly MapField<uint, IDPELMDLEKL>.Codec HGOJDOOCOIB = new MapField<uint, IDPELMDLEKL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IDPELMDLEKL.IDHIIDONIOL), 18u);

	private readonly MapField<uint, IDPELMDLEKL> DOEEBMOPAOO = new MapField<uint, IDPELMDLEKL>();

	public const int PHBOIPDJOHO = 3;

	private static readonly FieldCodec<uint> PHDAGKPEPPI = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GIMDEBEFNKD = new RepeatedField<uint>();

	public const int HHHDAKGAGOF = 4;

	private static readonly FieldCodec<uint> BIKDNJJAFEB = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> HJCEFGGNHLK = new RepeatedField<uint>();

	public const int JFDKEJPFJIB = 5;

	private static readonly FieldCodec<uint> MGIPPBEEPIF = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> CKDJNPGKNKO = new RepeatedField<uint>();

	public const int FOMABJIBICI = 6;

	private static readonly FieldCodec<uint> MBAOELMHOEB = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> JOCEAAIMPNG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IBNPMAKPONJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(222);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, IDPELMDLEKL> PNAJPFHFENA => DOEEBMOPAOO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FJECHKIFHBM => GIMDEBEFNKD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> IBDILGABGHC => HJCEFGGNHLK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DFKGMFNFIJF => CKDJNPGKNKO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> IJCPFOJDDME => JOCEAAIMPNG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBNPMAKPONJ Clone()
	{
		return new IBNPMAKPONJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IBNPMAKPONJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (!PNAJPFHFENA.Equals(FAGMGGJEEDO.PNAJPFHFENA))
		{
			return false;
		}
		if (!GIMDEBEFNKD.Equals(FAGMGGJEEDO.GIMDEBEFNKD))
		{
			return false;
		}
		if (!HJCEFGGNHLK.Equals(FAGMGGJEEDO.HJCEFGGNHLK))
		{
			return false;
		}
		if (!CKDJNPGKNKO.Equals(FAGMGGJEEDO.CKDJNPGKNKO))
		{
			return false;
		}
		if (!JOCEAAIMPNG.Equals(FAGMGGJEEDO.JOCEAAIMPNG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		num ^= PNAJPFHFENA.GetHashCode();
		num ^= GIMDEBEFNKD.GetHashCode();
		num ^= HJCEFGGNHLK.GetHashCode();
		num ^= CKDJNPGKNKO.GetHashCode();
		num ^= JOCEAAIMPNG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				DOEEBMOPAOO.AddEntriesFrom(ref NJLELAOLJLP, HGOJDOOCOIB);
				break;
			case 24u:
			case 26u:
				GIMDEBEFNKD.AddEntriesFrom(ref NJLELAOLJLP, PHDAGKPEPPI);
				break;
			case 32u:
			case 34u:
				HJCEFGGNHLK.AddEntriesFrom(ref NJLELAOLJLP, BIKDNJJAFEB);
				break;
			case 40u:
			case 42u:
				CKDJNPGKNKO.AddEntriesFrom(ref NJLELAOLJLP, MGIPPBEEPIF);
				break;
			case 48u:
			case 50u:
				JOCEAAIMPNG.AddEntriesFrom(ref NJLELAOLJLP, MBAOELMHOEB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29521u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IBNPMAKPONJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			DOEEBMOPAOO.Add(FAGMGGJEEDO.DOEEBMOPAOO);
			GIMDEBEFNKD.Add(FAGMGGJEEDO.GIMDEBEFNKD);
			HJCEFGGNHLK.Add(FAGMGGJEEDO.HJCEFGGNHLK);
			CKDJNPGKNKO.Add(FAGMGGJEEDO.CKDJNPGKNKO);
			JOCEAAIMPNG.Add(FAGMGGJEEDO.JOCEAAIMPNG);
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
		}
		DOEEBMOPAOO.WriteTo(ref PIDKCNDGKEF, HGOJDOOCOIB);
		GIMDEBEFNKD.WriteTo(ref PIDKCNDGKEF, PHDAGKPEPPI);
		HJCEFGGNHLK.WriteTo(ref PIDKCNDGKEF, BIKDNJJAFEB);
		CKDJNPGKNKO.WriteTo(ref PIDKCNDGKEF, MGIPPBEEPIF);
		JOCEAAIMPNG.WriteTo(ref PIDKCNDGKEF, MBAOELMHOEB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IBNPMAKPONJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBNPMAKPONJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		num += DOEEBMOPAOO.CalculateSize(HGOJDOOCOIB);
		num += GIMDEBEFNKD.CalculateSize(PHDAGKPEPPI);
		num += HJCEFGGNHLK.CalculateSize(BIKDNJJAFEB);
		num += CKDJNPGKNKO.CalculateSize(MGIPPBEEPIF);
		num += JOCEAAIMPNG.CalculateSize(MBAOELMHOEB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBNPMAKPONJ(IBNPMAKPONJ FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		DOEEBMOPAOO = FAGMGGJEEDO.DOEEBMOPAOO.Clone();
		GIMDEBEFNKD = FAGMGGJEEDO.GIMDEBEFNKD.Clone();
		HJCEFGGNHLK = FAGMGGJEEDO.HJCEFGGNHLK.Clone();
		CKDJNPGKNKO = FAGMGGJEEDO.CKDJNPGKNKO.Clone();
		JOCEAAIMPNG = FAGMGGJEEDO.JOCEAAIMPNG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
