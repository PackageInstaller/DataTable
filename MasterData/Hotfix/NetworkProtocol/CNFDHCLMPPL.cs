using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CNFDHCLMPPL : IMessage<CNFDHCLMPPL>, IMessage, IEquatable<CNFDHCLMPPL>, IDeepCloneable<CNFDHCLMPPL>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class JGNLPAJLLFO
	{
		public sealed class NGGCJEPBMFC : IMessage<NGGCJEPBMFC>, IMessage, IEquatable<NGGCJEPBMFC>, IDeepCloneable<NGGCJEPBMFC>, IBufferMessage
		{
			private static readonly MessageParser<NGGCJEPBMFC> MMNJJHHIGGP = new MessageParser<NGGCJEPBMFC>(() => new NGGCJEPBMFC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CHGAHCBBEMA = 1;

			private uint DIAGKLMFKHE;

			public const int PFIJBMDKMLL = 2;

			private uint HPPJINJHEOO;

			public const int GOBCLEEDFGE = 3;

			private uint LDDGPCOAMIE;

			public const int GDLAPDEIIAI = 4;

			private uint BEFALODOIBE;

			public const int COEEICPBIID = 5;

			private static readonly MapField<uint, uint>.Codec IIHNHKDDOEP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

			private readonly MapField<uint, uint> LMNBEJEBEOE = new MapField<uint, uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<NGGCJEPBMFC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => CNFDHCLMPPL.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint FBGCJBMHAPJ
			{
				get
				{
					return DIAGKLMFKHE;
				}
				set
				{
					DIAGKLMFKHE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint PHAJEHMMPII
			{
				get
				{
					return HPPJINJHEOO;
				}
				set
				{
					HPPJINJHEOO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OFFJMAPCCOH
			{
				get
				{
					return LDDGPCOAMIE;
				}
				set
				{
					LDDGPCOAMIE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint GFKJGKOEIOH
			{
				get
				{
					return BEFALODOIBE;
				}
				set
				{
					BEFALODOIBE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> PPGIAPCPFCP => LMNBEJEBEOE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (FBGCJBMHAPJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FBGCJBMHAPJ);
				}
				if (PHAJEHMMPII != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PHAJEHMMPII);
				}
				if (OFFJMAPCCOH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OFFJMAPCCOH);
				}
				if (GFKJGKOEIOH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GFKJGKOEIOH);
				}
				num += LMNBEJEBEOE.CalculateSize(IIHNHKDDOEP);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (FBGCJBMHAPJ != 0)
				{
					num ^= FBGCJBMHAPJ.GetHashCode();
				}
				if (PHAJEHMMPII != 0)
				{
					num ^= PHAJEHMMPII.GetHashCode();
				}
				if (OFFJMAPCCOH != 0)
				{
					num ^= OFFJMAPCCOH.GetHashCode();
				}
				if (GFKJGKOEIOH != 0)
				{
					num ^= GFKJGKOEIOH.GetHashCode();
				}
				num ^= PPGIAPCPFCP.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NGGCJEPBMFC Clone()
			{
				return new NGGCJEPBMFC(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (FBGCJBMHAPJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(FBGCJBMHAPJ);
				}
				if (PHAJEHMMPII != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PHAJEHMMPII);
				}
				if (OFFJMAPCCOH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(OFFJMAPCCOH);
				}
				if (GFKJGKOEIOH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(GFKJGKOEIOH);
				}
				LMNBEJEBEOE.WriteTo(ref PIDKCNDGKEF, IIHNHKDDOEP);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NGGCJEPBMFC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (FBGCJBMHAPJ != FAGMGGJEEDO.FBGCJBMHAPJ)
				{
					return false;
				}
				if (PHAJEHMMPII != FAGMGGJEEDO.PHAJEHMMPII)
				{
					return false;
				}
				if (OFFJMAPCCOH != FAGMGGJEEDO.OFFJMAPCCOH)
				{
					return false;
				}
				if (GFKJGKOEIOH != FAGMGGJEEDO.GFKJGKOEIOH)
				{
					return false;
				}
				if (!PPGIAPCPFCP.Equals(FAGMGGJEEDO.PPGIAPCPFCP))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NGGCJEPBMFC(NGGCJEPBMFC FAGMGGJEEDO)
				: this()
			{
				DIAGKLMFKHE = FAGMGGJEEDO.DIAGKLMFKHE;
				HPPJINJHEOO = FAGMGGJEEDO.HPPJINJHEOO;
				LDDGPCOAMIE = FAGMGGJEEDO.LDDGPCOAMIE;
				BEFALODOIBE = FAGMGGJEEDO.BEFALODOIBE;
				LMNBEJEBEOE = FAGMGGJEEDO.LMNBEJEBEOE.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(NGGCJEPBMFC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.FBGCJBMHAPJ != 0)
					{
						FBGCJBMHAPJ = FAGMGGJEEDO.FBGCJBMHAPJ;
					}
					if (FAGMGGJEEDO.PHAJEHMMPII != 0)
					{
						PHAJEHMMPII = FAGMGGJEEDO.PHAJEHMMPII;
					}
					if (FAGMGGJEEDO.OFFJMAPCCOH != 0)
					{
						OFFJMAPCCOH = FAGMGGJEEDO.OFFJMAPCCOH;
					}
					if (FAGMGGJEEDO.GFKJGKOEIOH != 0)
					{
						GFKJGKOEIOH = FAGMGGJEEDO.GFKJGKOEIOH;
					}
					LMNBEJEBEOE.Add(FAGMGGJEEDO.LMNBEJEBEOE);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NGGCJEPBMFC()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NGGCJEPBMFC);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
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
						FBGCJBMHAPJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						PHAJEHMMPII = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						OFFJMAPCCOH = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						GFKJGKOEIOH = NJLELAOLJLP.ReadUInt32();
						break;
					case 42u:
						LMNBEJEBEOE.AddEntriesFrom(ref NJLELAOLJLP, IIHNHKDDOEP);
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<CNFDHCLMPPL> MMNJJHHIGGP = new MessageParser<CNFDHCLMPPL>(() => new CNFDHCLMPPL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LDBJMGBNBOI = 1;

	private static readonly MapField<uint, JGNLPAJLLFO.NGGCJEPBMFC>.Codec ICOGGAAEJGN = new MapField<uint, JGNLPAJLLFO.NGGCJEPBMFC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JGNLPAJLLFO.NGGCJEPBMFC.IDHIIDONIOL), 10u);

	private readonly MapField<uint, JGNLPAJLLFO.NGGCJEPBMFC> MHLBIBKMJDF = new MapField<uint, JGNLPAJLLFO.NGGCJEPBMFC>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CNFDHCLMPPL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, JGNLPAJLLFO.NGGCJEPBMFC> OGJEMJLGOGA => MHLBIBKMJDF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += MHLBIBKMJDF.CalculateSize(ICOGGAAEJGN);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNFDHCLMPPL(CNFDHCLMPPL FAGMGGJEEDO)
		: this()
	{
		MHLBIBKMJDF = FAGMGGJEEDO.MHLBIBKMJDF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				MHLBIBKMJDF.AddEntriesFrom(ref NJLELAOLJLP, ICOGGAAEJGN);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNFDHCLMPPL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNFDHCLMPPL Clone()
	{
		return new CNFDHCLMPPL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OGJEMJLGOGA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CNFDHCLMPPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OGJEMJLGOGA.Equals(FAGMGGJEEDO.OGJEMJLGOGA))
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CNFDHCLMPPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MHLBIBKMJDF.Add(FAGMGGJEEDO.MHLBIBKMJDF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MHLBIBKMJDF.WriteTo(ref PIDKCNDGKEF, ICOGGAAEJGN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNFDHCLMPPL()
	{
	}
}
