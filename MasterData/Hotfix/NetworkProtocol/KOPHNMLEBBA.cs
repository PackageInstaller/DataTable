using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KOPHNMLEBBA : IMessage<KOPHNMLEBBA>, IMessage, IEquatable<KOPHNMLEBBA>, IDeepCloneable<KOPHNMLEBBA>, IBufferMessage
{
	private static readonly MessageParser<KOPHNMLEBBA> MMNJJHHIGGP = new MessageParser<KOPHNMLEBBA>(() => new KOPHNMLEBBA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LLLJPIKJAPN = 1;

	private static readonly MapField<uint, EFMLKKGCMEK>.Codec IFEHCLBJFOL = new MapField<uint, EFMLKKGCMEK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EFMLKKGCMEK.IDHIIDONIOL), 10u);

	private readonly MapField<uint, EFMLKKGCMEK> PGNJGJFNECM = new MapField<uint, EFMLKKGCMEK>();

	public const int KJLFCBOOBMP = 2;

	private bool HHBEBGJEKEJ;

	public const int ODEHMDIPBKD = 3;

	private static readonly MapField<uint, CBJENGNJDBJ>.Codec GHBEMPJJPIN = new MapField<uint, CBJENGNJDBJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CBJENGNJDBJ.IDHIIDONIOL), 26u);

	private readonly MapField<uint, CBJENGNJDBJ> HAOAFIFCDIA = new MapField<uint, CBJENGNJDBJ>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KOPHNMLEBBA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MinigameReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, EFMLKKGCMEK> NAFMLNDGLNP => PGNJGJFNECM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BFIAIPBIJDP
	{
		get
		{
			return HHBEBGJEKEJ;
		}
		set
		{
			HHBEBGJEKEJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CBJENGNJDBJ> DEDLIGKPMBE => HAOAFIFCDIA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KOPHNMLEBBA(KOPHNMLEBBA FAGMGGJEEDO)
		: this()
	{
		PGNJGJFNECM = FAGMGGJEEDO.PGNJGJFNECM.Clone();
		HHBEBGJEKEJ = FAGMGGJEEDO.HHBEBGJEKEJ;
		HAOAFIFCDIA = FAGMGGJEEDO.HAOAFIFCDIA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KOPHNMLEBBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PGNJGJFNECM.Add(FAGMGGJEEDO.PGNJGJFNECM);
			if (FAGMGGJEEDO.BFIAIPBIJDP)
			{
				BFIAIPBIJDP = FAGMGGJEEDO.BFIAIPBIJDP;
			}
			HAOAFIFCDIA.Add(FAGMGGJEEDO.HAOAFIFCDIA);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NAFMLNDGLNP.GetHashCode();
		if (BFIAIPBIJDP)
		{
			num ^= BFIAIPBIJDP.GetHashCode();
		}
		num ^= DEDLIGKPMBE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KOPHNMLEBBA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PGNJGJFNECM.WriteTo(ref PIDKCNDGKEF, IFEHCLBJFOL);
		if (BFIAIPBIJDP)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(BFIAIPBIJDP);
		}
		HAOAFIFCDIA.WriteTo(ref PIDKCNDGKEF, GHBEMPJJPIN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KOPHNMLEBBA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KOPHNMLEBBA FAGMGGJEEDO)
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
		if (BFIAIPBIJDP != FAGMGGJEEDO.BFIAIPBIJDP)
		{
			return false;
		}
		if (!DEDLIGKPMBE.Equals(FAGMGGJEEDO.DEDLIGKPMBE))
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
				PGNJGJFNECM.AddEntriesFrom(ref NJLELAOLJLP, IFEHCLBJFOL);
				break;
			case 16u:
				BFIAIPBIJDP = NJLELAOLJLP.ReadBool();
				break;
			case 26u:
				HAOAFIFCDIA.AddEntriesFrom(ref NJLELAOLJLP, GHBEMPJJPIN);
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
	public int CalculateSize()
	{
		int num = 0;
		num += PGNJGJFNECM.CalculateSize(IFEHCLBJFOL);
		if (BFIAIPBIJDP)
		{
			num += 2;
		}
		num += HAOAFIFCDIA.CalculateSize(GHBEMPJJPIN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KOPHNMLEBBA Clone()
	{
		return new KOPHNMLEBBA(this);
	}
}
