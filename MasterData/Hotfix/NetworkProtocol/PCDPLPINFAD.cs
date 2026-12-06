using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PCDPLPINFAD : IMessage<PCDPLPINFAD>, IMessage, IEquatable<PCDPLPINFAD>, IDeepCloneable<PCDPLPINFAD>, IBufferMessage
{
	private static readonly MessageParser<PCDPLPINFAD> MMNJJHHIGGP = new MessageParser<PCDPLPINFAD>(() => new PCDPLPINFAD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KIPNHLKDGFG = 1;

	private static readonly MapField<uint, uint>.Codec NHCDAGJCINK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> MABJCPMHEOD = new MapField<uint, uint>();

	public const int KOEKHLLMOEM = 2;

	private bool NPMIBIPPELG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PCDPLPINFAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(31);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> PECGDBFDAAN => MABJCPMHEOD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HKNGEJDDNOD
	{
		get
		{
			return NPMIBIPPELG;
		}
		set
		{
			NPMIBIPPELG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PCDPLPINFAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MABJCPMHEOD.Add(FAGMGGJEEDO.MABJCPMHEOD);
			if (FAGMGGJEEDO.HKNGEJDDNOD)
			{
				HKNGEJDDNOD = FAGMGGJEEDO.HKNGEJDDNOD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PCDPLPINFAD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PCDPLPINFAD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PCDPLPINFAD(PCDPLPINFAD FAGMGGJEEDO)
		: this()
	{
		MABJCPMHEOD = FAGMGGJEEDO.MABJCPMHEOD.Clone();
		NPMIBIPPELG = FAGMGGJEEDO.NPMIBIPPELG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PCDPLPINFAD Clone()
	{
		return new PCDPLPINFAD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PCDPLPINFAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PECGDBFDAAN.Equals(FAGMGGJEEDO.PECGDBFDAAN))
		{
			return false;
		}
		if (HKNGEJDDNOD != FAGMGGJEEDO.HKNGEJDDNOD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MABJCPMHEOD.WriteTo(ref PIDKCNDGKEF, NHCDAGJCINK);
		if (HKNGEJDDNOD)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(HKNGEJDDNOD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MABJCPMHEOD.CalculateSize(NHCDAGJCINK);
		if (HKNGEJDDNOD)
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
				MABJCPMHEOD.AddEntriesFrom(ref NJLELAOLJLP, NHCDAGJCINK);
				break;
			case 16u:
				HKNGEJDDNOD = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PECGDBFDAAN.GetHashCode();
		if (HKNGEJDDNOD)
		{
			num ^= HKNGEJDDNOD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
