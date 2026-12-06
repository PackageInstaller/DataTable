using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FMEPHNJOJHB : IMessage<FMEPHNJOJHB>, IMessage, IEquatable<FMEPHNJOJHB>, IDeepCloneable<FMEPHNJOJHB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FMEPHNJOJHB> MMNJJHHIGGP = new MessageParser<FMEPHNJOJHB>(() => new FMEPHNJOJHB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FKAOPAAPAIP = 1;

	private static readonly MapField<uint, uint>.Codec OJJJLFJOHLJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> MANFBFNKPMH = new MapField<uint, uint>();

	public const int OCJIHBDJGFN = 2;

	private uint IGJAKOKEEKN;

	public const int CDMDIOLBCIF = 3;

	private uint BHGCLFCOJDO;

	public const int AGNPGPHKLIE = 4;

	private static readonly FieldCodec<BMJKLEPDHBI> KOHFONKEJBK = FieldCodec.ForMessage(34u, BMJKLEPDHBI.IDHIIDONIOL);

	private readonly RepeatedField<BMJKLEPDHBI> IMBJECEMFPI = new RepeatedField<BMJKLEPDHBI>();

	public const int PEOIMMBOFDE = 5;

	private bool CGFFDGDIAIA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FMEPHNJOJHB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> FJCFHFDOOOA => MANFBFNKPMH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BLMGEAEGHLC
	{
		get
		{
			return IGJAKOKEEKN;
		}
		set
		{
			IGJAKOKEEKN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DMPHBCMIKDG
	{
		get
		{
			return BHGCLFCOJDO;
		}
		set
		{
			BHGCLFCOJDO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BMJKLEPDHBI> OLDCFFCHHMK => IMBJECEMFPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EKKPNEIPDPF
	{
		get
		{
			return CGFFDGDIAIA;
		}
		set
		{
			CGFFDGDIAIA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MANFBFNKPMH.WriteTo(ref PIDKCNDGKEF, OJJJLFJOHLJ);
		if (BLMGEAEGHLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BLMGEAEGHLC);
		}
		if (DMPHBCMIKDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DMPHBCMIKDG);
		}
		IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, KOHFONKEJBK);
		if (EKKPNEIPDPF)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(EKKPNEIPDPF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMEPHNJOJHB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FMEPHNJOJHB(FMEPHNJOJHB FAGMGGJEEDO)
		: this()
	{
		MANFBFNKPMH = FAGMGGJEEDO.MANFBFNKPMH.Clone();
		IGJAKOKEEKN = FAGMGGJEEDO.IGJAKOKEEKN;
		BHGCLFCOJDO = FAGMGGJEEDO.BHGCLFCOJDO;
		IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
		CGFFDGDIAIA = FAGMGGJEEDO.CGFFDGDIAIA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FMEPHNJOJHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MANFBFNKPMH.Add(FAGMGGJEEDO.MANFBFNKPMH);
			if (FAGMGGJEEDO.BLMGEAEGHLC != 0)
			{
				BLMGEAEGHLC = FAGMGGJEEDO.BLMGEAEGHLC;
			}
			if (FAGMGGJEEDO.DMPHBCMIKDG != 0)
			{
				DMPHBCMIKDG = FAGMGGJEEDO.DMPHBCMIKDG;
			}
			IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
			if (FAGMGGJEEDO.EKKPNEIPDPF)
			{
				EKKPNEIPDPF = FAGMGGJEEDO.EKKPNEIPDPF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FJCFHFDOOOA.GetHashCode();
		if (BLMGEAEGHLC != 0)
		{
			num ^= BLMGEAEGHLC.GetHashCode();
		}
		if (DMPHBCMIKDG != 0)
		{
			num ^= DMPHBCMIKDG.GetHashCode();
		}
		num ^= IMBJECEMFPI.GetHashCode();
		if (EKKPNEIPDPF)
		{
			num ^= EKKPNEIPDPF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FMEPHNJOJHB Clone()
	{
		return new FMEPHNJOJHB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MANFBFNKPMH.CalculateSize(OJJJLFJOHLJ);
		if (BLMGEAEGHLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLMGEAEGHLC);
		}
		if (DMPHBCMIKDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMPHBCMIKDG);
		}
		num += IMBJECEMFPI.CalculateSize(KOHFONKEJBK);
		if (EKKPNEIPDPF)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				MANFBFNKPMH.AddEntriesFrom(ref NJLELAOLJLP, OJJJLFJOHLJ);
				break;
			case 16u:
				BLMGEAEGHLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DMPHBCMIKDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, KOHFONKEJBK);
				break;
			case 40u:
				EKKPNEIPDPF = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 26022u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FMEPHNJOJHB()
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
	public bool Equals(FMEPHNJOJHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FJCFHFDOOOA.Equals(FAGMGGJEEDO.FJCFHFDOOOA))
		{
			return false;
		}
		if (BLMGEAEGHLC != FAGMGGJEEDO.BLMGEAEGHLC)
		{
			return false;
		}
		if (DMPHBCMIKDG != FAGMGGJEEDO.DMPHBCMIKDG)
		{
			return false;
		}
		if (!IMBJECEMFPI.Equals(FAGMGGJEEDO.IMBJECEMFPI))
		{
			return false;
		}
		if (EKKPNEIPDPF != FAGMGGJEEDO.EKKPNEIPDPF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
