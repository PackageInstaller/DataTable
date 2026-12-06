using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NMKFJAGKOGN : IMessage<NMKFJAGKOGN>, IMessage, IEquatable<NMKFJAGKOGN>, IDeepCloneable<NMKFJAGKOGN>, IBufferMessage
{
	private static readonly MessageParser<NMKFJAGKOGN> MMNJJHHIGGP = new MessageParser<NMKFJAGKOGN>(() => new NMKFJAGKOGN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KJLFCBOOBMP = 1;

	private bool HHBEBGJEKEJ;

	public const int LLLJPIKJAPN = 2;

	private static readonly MapField<uint, GABHOBNAHEL>.Codec IFEHCLBJFOL = new MapField<uint, GABHOBNAHEL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GABHOBNAHEL.IDHIIDONIOL), 18u);

	private readonly MapField<uint, GABHOBNAHEL> PGNJGJFNECM = new MapField<uint, GABHOBNAHEL>();

	public const int ODEHMDIPBKD = 3;

	private static readonly MapField<uint, GGHBFEHHNBK>.Codec GHBEMPJJPIN = new MapField<uint, GGHBFEHHNBK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GGHBFEHHNBK.IDHIIDONIOL), 26u);

	private readonly MapField<uint, GGHBFEHHNBK> HAOAFIFCDIA = new MapField<uint, GGHBFEHHNBK>();

	public const int BANAKEDLOEA = 4;

	private static readonly FieldCodec<uint> GONLOEMDOKD = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> PLLLACDKHNI = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NMKFJAGKOGN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MinigameReflection.Descriptor.MessageTypes.get_Item(14);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GABHOBNAHEL> NAFMLNDGLNP => PGNJGJFNECM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GGHBFEHHNBK> DEDLIGKPMBE => HAOAFIFCDIA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DMHCKOJOPNN => PLLLACDKHNI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NMKFJAGKOGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BFIAIPBIJDP != FAGMGGJEEDO.BFIAIPBIJDP)
		{
			return false;
		}
		if (!NAFMLNDGLNP.Equals(FAGMGGJEEDO.NAFMLNDGLNP))
		{
			return false;
		}
		if (!DEDLIGKPMBE.Equals(FAGMGGJEEDO.DEDLIGKPMBE))
		{
			return false;
		}
		if (!PLLLACDKHNI.Equals(FAGMGGJEEDO.PLLLACDKHNI))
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
			case 8u:
				BFIAIPBIJDP = NJLELAOLJLP.ReadBool();
				break;
			case 18u:
				PGNJGJFNECM.AddEntriesFrom(ref NJLELAOLJLP, IFEHCLBJFOL);
				break;
			case 26u:
				HAOAFIFCDIA.AddEntriesFrom(ref NJLELAOLJLP, GHBEMPJJPIN);
				break;
			case 32u:
			case 34u:
				PLLLACDKHNI.AddEntriesFrom(ref NJLELAOLJLP, GONLOEMDOKD);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NMKFJAGKOGN()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BFIAIPBIJDP)
		{
			num ^= BFIAIPBIJDP.GetHashCode();
		}
		num ^= NAFMLNDGLNP.GetHashCode();
		num ^= DEDLIGKPMBE.GetHashCode();
		num ^= PLLLACDKHNI.GetHashCode();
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
		if (BFIAIPBIJDP)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(BFIAIPBIJDP);
		}
		PGNJGJFNECM.WriteTo(ref PIDKCNDGKEF, IFEHCLBJFOL);
		HAOAFIFCDIA.WriteTo(ref PIDKCNDGKEF, GHBEMPJJPIN);
		PLLLACDKHNI.WriteTo(ref PIDKCNDGKEF, GONLOEMDOKD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NMKFJAGKOGN(NMKFJAGKOGN FAGMGGJEEDO)
		: this()
	{
		HHBEBGJEKEJ = FAGMGGJEEDO.HHBEBGJEKEJ;
		PGNJGJFNECM = FAGMGGJEEDO.PGNJGJFNECM.Clone();
		HAOAFIFCDIA = FAGMGGJEEDO.HAOAFIFCDIA.Clone();
		PLLLACDKHNI = FAGMGGJEEDO.PLLLACDKHNI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NMKFJAGKOGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BFIAIPBIJDP)
			{
				BFIAIPBIJDP = FAGMGGJEEDO.BFIAIPBIJDP;
			}
			PGNJGJFNECM.Add(FAGMGGJEEDO.PGNJGJFNECM);
			HAOAFIFCDIA.Add(FAGMGGJEEDO.HAOAFIFCDIA);
			PLLLACDKHNI.Add(FAGMGGJEEDO.PLLLACDKHNI);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMKFJAGKOGN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NMKFJAGKOGN Clone()
	{
		return new NMKFJAGKOGN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BFIAIPBIJDP)
		{
			num += 2;
		}
		num += PGNJGJFNECM.CalculateSize(IFEHCLBJFOL);
		num += HAOAFIFCDIA.CalculateSize(GHBEMPJJPIN);
		num += PLLLACDKHNI.CalculateSize(GONLOEMDOKD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
