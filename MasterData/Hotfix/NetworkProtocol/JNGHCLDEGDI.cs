using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JNGHCLDEGDI : IMessage<JNGHCLDEGDI>, IMessage, IEquatable<JNGHCLDEGDI>, IDeepCloneable<JNGHCLDEGDI>, IBufferMessage
{
	private static readonly MessageParser<JNGHCLDEGDI> MMNJJHHIGGP = new MessageParser<JNGHCLDEGDI>(() => new JNGHCLDEGDI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JCJOABIDPPM = 1;

	private int ILKIBLGFBHE;

	public const int CGLGBGMABPJ = 2;

	private GBFPBLJIDCP MODELPIFAGB;

	public const int ADGMFBIGDHC = 3;

	private ByteString MBEOMJAGAPA = ByteString.Empty;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JNGHCLDEGDI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DLEKOMJHMGP
	{
		get
		{
			return ILKIBLGFBHE;
		}
		set
		{
			ILKIBLGFBHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBFPBLJIDCP LKOCAJICBBD
	{
		get
		{
			return MODELPIFAGB;
		}
		set
		{
			MODELPIFAGB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ByteString JCGCHEIDNIM
	{
		get
		{
			return MBEOMJAGAPA;
		}
		set
		{
			MBEOMJAGAPA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DLEKOMJHMGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DLEKOMJHMGP);
		}
		if (MODELPIFAGB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LKOCAJICBBD);
		}
		if (JCGCHEIDNIM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(JCGCHEIDNIM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNGHCLDEGDI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNGHCLDEGDI Clone()
	{
		return new JNGHCLDEGDI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNGHCLDEGDI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DLEKOMJHMGP != 0)
		{
			num ^= DLEKOMJHMGP.GetHashCode();
		}
		if (MODELPIFAGB != null)
		{
			num ^= LKOCAJICBBD.GetHashCode();
		}
		if (JCGCHEIDNIM.Length != 0)
		{
			num ^= JCGCHEIDNIM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DLEKOMJHMGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(DLEKOMJHMGP);
		}
		if (MODELPIFAGB != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LKOCAJICBBD);
		}
		if (JCGCHEIDNIM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteBytes(JCGCHEIDNIM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JNGHCLDEGDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DLEKOMJHMGP != FAGMGGJEEDO.DLEKOMJHMGP)
		{
			return false;
		}
		if (!object.Equals(LKOCAJICBBD, FAGMGGJEEDO.LKOCAJICBBD))
		{
			return false;
		}
		if (JCGCHEIDNIM != FAGMGGJEEDO.JCGCHEIDNIM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				DLEKOMJHMGP = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				if (MODELPIFAGB == null)
				{
					LKOCAJICBBD = new GBFPBLJIDCP();
				}
				NJLELAOLJLP.ReadMessage(LKOCAJICBBD);
				break;
			case 26u:
				JCGCHEIDNIM = NJLELAOLJLP.ReadBytes();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNGHCLDEGDI(JNGHCLDEGDI FAGMGGJEEDO)
		: this()
	{
		ILKIBLGFBHE = FAGMGGJEEDO.ILKIBLGFBHE;
		MODELPIFAGB = ((FAGMGGJEEDO.MODELPIFAGB != null) ? FAGMGGJEEDO.MODELPIFAGB.Clone() : null);
		MBEOMJAGAPA = FAGMGGJEEDO.MBEOMJAGAPA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JNGHCLDEGDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.DLEKOMJHMGP != 0)
		{
			DLEKOMJHMGP = FAGMGGJEEDO.DLEKOMJHMGP;
		}
		if (FAGMGGJEEDO.MODELPIFAGB != null)
		{
			if (MODELPIFAGB == null)
			{
				LKOCAJICBBD = new GBFPBLJIDCP();
			}
			LKOCAJICBBD.MergeFrom(FAGMGGJEEDO.LKOCAJICBBD);
		}
		if (FAGMGGJEEDO.JCGCHEIDNIM.Length != 0)
		{
			JCGCHEIDNIM = FAGMGGJEEDO.JCGCHEIDNIM;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
