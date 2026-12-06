using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NINGNBAELJK : IMessage<NINGNBAELJK>, IMessage, IEquatable<NINGNBAELJK>, IDeepCloneable<NINGNBAELJK>, IBufferMessage
{
	private static readonly MessageParser<NINGNBAELJK> MMNJJHHIGGP = new MessageParser<NINGNBAELJK>(() => new NINGNBAELJK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int AMFNBGLFGJP = 2;

	private uint NAKMEFLELAE;

	public const int GHMOKNIEJOM = 3;

	private static readonly MapField<uint, uint>.Codec KDOHLGHACKJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> GHNMIFEAJGH = new MapField<uint, uint>();

	public const int HOACFIIJANL = 4;

	private CKDAPIHINHK IFDIDKAAOJG;

	public const int BMDLKJMCBBP = 5;

	private uint ENDAHCENIBB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NINGNBAELJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(49);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NBIHLIJFMLH
	{
		get
		{
			return NAKMEFLELAE;
		}
		set
		{
			NAKMEFLELAE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> IIEGEGFJKFE => GHNMIFEAJGH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CKDAPIHINHK MAAHNFPPCKM
	{
		get
		{
			return IFDIDKAAOJG;
		}
		set
		{
			IFDIDKAAOJG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NOHGJOLBDLP
	{
		get
		{
			return ENDAHCENIBB;
		}
		set
		{
			ENDAHCENIBB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NINGNBAELJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (NBIHLIJFMLH != FAGMGGJEEDO.NBIHLIJFMLH)
		{
			return false;
		}
		if (!IIEGEGFJKFE.Equals(FAGMGGJEEDO.IIEGEGFJKFE))
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		if (NOHGJOLBDLP != FAGMGGJEEDO.NOHGJOLBDLP)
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
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (NBIHLIJFMLH != 0)
		{
			num ^= NBIHLIJFMLH.GetHashCode();
		}
		num ^= IIEGEGFJKFE.GetHashCode();
		if (MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (NOHGJOLBDLP != 0)
		{
			num ^= NOHGJOLBDLP.GetHashCode();
		}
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NBIHLIJFMLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				GHNMIFEAJGH.AddEntriesFrom(ref NJLELAOLJLP, KDOHLGHACKJ);
				break;
			case 32u:
				MAAHNFPPCKM = (CKDAPIHINHK)NJLELAOLJLP.ReadEnum();
				break;
			case 40u:
				NOHGJOLBDLP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NINGNBAELJK Clone()
	{
		return new NINGNBAELJK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NINGNBAELJK(NINGNBAELJK FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		NAKMEFLELAE = FAGMGGJEEDO.NAKMEFLELAE;
		GHNMIFEAJGH = FAGMGGJEEDO.GHNMIFEAJGH.Clone();
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		ENDAHCENIBB = FAGMGGJEEDO.ENDAHCENIBB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (NBIHLIJFMLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NBIHLIJFMLH);
		}
		num += GHNMIFEAJGH.CalculateSize(KDOHLGHACKJ);
		if (MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
		}
		if (NOHGJOLBDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOHGJOLBDLP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NINGNBAELJK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (NBIHLIJFMLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NBIHLIJFMLH);
		}
		GHNMIFEAJGH.WriteTo(ref PIDKCNDGKEF, KDOHLGHACKJ);
		if (MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
		}
		if (NOHGJOLBDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NOHGJOLBDLP);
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
		return Equals(FAGMGGJEEDO as NINGNBAELJK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NINGNBAELJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.NBIHLIJFMLH != 0)
			{
				NBIHLIJFMLH = FAGMGGJEEDO.NBIHLIJFMLH;
			}
			GHNMIFEAJGH.Add(FAGMGGJEEDO.GHNMIFEAJGH);
			if (FAGMGGJEEDO.MAAHNFPPCKM != CKDAPIHINHK.NoneNull)
			{
				MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
			}
			if (FAGMGGJEEDO.NOHGJOLBDLP != 0)
			{
				NOHGJOLBDLP = FAGMGGJEEDO.NOHGJOLBDLP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
