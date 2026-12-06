using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PIAHKIGFFHI : IMessage<PIAHKIGFFHI>, IMessage, IEquatable<PIAHKIGFFHI>, IDeepCloneable<PIAHKIGFFHI>, IBufferMessage
{
	private static readonly MessageParser<PIAHKIGFFHI> MMNJJHHIGGP = new MessageParser<PIAHKIGFFHI>(() => new PIAHKIGFFHI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LLLJPIKJAPN = 1;

	private static readonly MapField<uint, PMFGKPGPIIP>.Codec IFEHCLBJFOL = new MapField<uint, PMFGKPGPIIP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PMFGKPGPIIP.IDHIIDONIOL), 10u);

	private readonly MapField<uint, PMFGKPGPIIP> PGNJGJFNECM = new MapField<uint, PMFGKPGPIIP>();

	public const int OIJNGDIEHFC = 2;

	private uint ECLDCBJAJNJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PIAHKIGFFHI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MinigameReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, PMFGKPGPIIP> NAFMLNDGLNP => PGNJGJFNECM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MLAIKCAKFIF
	{
		get
		{
			return ECLDCBJAJNJ;
		}
		set
		{
			ECLDCBJAJNJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIAHKIGFFHI(PIAHKIGFFHI FAGMGGJEEDO)
		: this()
	{
		PGNJGJFNECM = FAGMGGJEEDO.PGNJGJFNECM.Clone();
		ECLDCBJAJNJ = FAGMGGJEEDO.ECLDCBJAJNJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += PGNJGJFNECM.CalculateSize(IFEHCLBJFOL);
		if (MLAIKCAKFIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MLAIKCAKFIF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PIAHKIGFFHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NAFMLNDGLNP.Equals(FAGMGGJEEDO.NAFMLNDGLNP))
		{
			return false;
		}
		if (MLAIKCAKFIF != FAGMGGJEEDO.MLAIKCAKFIF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				PGNJGJFNECM.AddEntriesFrom(ref NJLELAOLJLP, IFEHCLBJFOL);
				break;
			case 16u:
				MLAIKCAKFIF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PGNJGJFNECM.WriteTo(ref PIDKCNDGKEF, IFEHCLBJFOL);
		if (MLAIKCAKFIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MLAIKCAKFIF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIAHKIGFFHI()
	{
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
		num ^= NAFMLNDGLNP.GetHashCode();
		if (MLAIKCAKFIF != 0)
		{
			num ^= MLAIKCAKFIF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PIAHKIGFFHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PGNJGJFNECM.Add(FAGMGGJEEDO.PGNJGJFNECM);
			if (FAGMGGJEEDO.MLAIKCAKFIF != 0)
			{
				MLAIKCAKFIF = FAGMGGJEEDO.MLAIKCAKFIF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIAHKIGFFHI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIAHKIGFFHI Clone()
	{
		return new PIAHKIGFFHI(this);
	}
}
