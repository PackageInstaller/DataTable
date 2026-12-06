using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ILNNGPOCBDD : IMessage<ILNNGPOCBDD>, IMessage, IEquatable<ILNNGPOCBDD>, IDeepCloneable<ILNNGPOCBDD>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class AMGOMDIFPNO
	{
		public enum NPDLNLNKHCJ
		{
			[OriginalName("EventStatus_None")]
			None,
			[OriginalName("EventStatus_Refresh")]
			Refresh,
			[OriginalName("EventStatus_Chasing")]
			Chasing
		}

		public sealed class NNLNKMJOGEA : IMessage<NNLNKMJOGEA>, IMessage, IEquatable<NNLNKMJOGEA>, IDeepCloneable<NNLNKMJOGEA>, IBufferMessage
		{
			private static readonly MessageParser<NNLNKMJOGEA> MMNJJHHIGGP = new MessageParser<NNLNKMJOGEA>(() => new NNLNKMJOGEA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KMEKFNOGGDC = 1;

			private static readonly FieldCodec<uint> FADDANNENPJ = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> EJJNGLEKELH = new RepeatedField<uint>();

			public const int PNOFBLHLOIM = 2;

			private NPDLNLNKHCJ ENGLNJNNAOJ;

			public const int NILAOODFBNI = 3;

			private uint POPOMOIFJCM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NNLNKMJOGEA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => ILNNGPOCBDD.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> FHCCAHFHDEL => EJJNGLEKELH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NPDLNLNKHCJ OFCHBADIANN
			{
				get
				{
					return ENGLNJNNAOJ;
				}
				set
				{
					ENGLNJNNAOJ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint CCNOIABIKMH
			{
				get
				{
					return POPOMOIFJCM;
				}
				set
				{
					POPOMOIFJCM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= EJJNGLEKELH.GetHashCode();
				if (OFCHBADIANN != NPDLNLNKHCJ.None)
				{
					num ^= OFCHBADIANN.GetHashCode();
				}
				if (CCNOIABIKMH != 0)
				{
					num ^= CCNOIABIKMH.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NNLNKMJOGEA Clone()
			{
				return new NNLNKMJOGEA(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NNLNKMJOGEA);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				EJJNGLEKELH.WriteTo(ref PIDKCNDGKEF, FADDANNENPJ);
				if (OFCHBADIANN != NPDLNLNKHCJ.None)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
				}
				if (CCNOIABIKMH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(CCNOIABIKMH);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NNLNKMJOGEA(NNLNKMJOGEA FAGMGGJEEDO)
				: this()
			{
				EJJNGLEKELH = FAGMGGJEEDO.EJJNGLEKELH.Clone();
				ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
				POPOMOIFJCM = FAGMGGJEEDO.POPOMOIFJCM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += EJJNGLEKELH.CalculateSize(FADDANNENPJ);
				if (OFCHBADIANN != NPDLNLNKHCJ.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
				}
				if (CCNOIABIKMH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CCNOIABIKMH);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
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
					case 10u:
						EJJNGLEKELH.AddEntriesFrom(ref NJLELAOLJLP, FADDANNENPJ);
						break;
					case 16u:
						OFCHBADIANN = (NPDLNLNKHCJ)NJLELAOLJLP.ReadEnum();
						break;
					case 24u:
						CCNOIABIKMH = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NNLNKMJOGEA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					EJJNGLEKELH.Add(FAGMGGJEEDO.EJJNGLEKELH);
					if (FAGMGGJEEDO.OFCHBADIANN != NPDLNLNKHCJ.None)
					{
						OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
					}
					if (FAGMGGJEEDO.CCNOIABIKMH != 0)
					{
						CCNOIABIKMH = FAGMGGJEEDO.CCNOIABIKMH;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(NNLNKMJOGEA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!EJJNGLEKELH.Equals(FAGMGGJEEDO.EJJNGLEKELH))
				{
					return false;
				}
				if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
				{
					return false;
				}
				if (CCNOIABIKMH != FAGMGGJEEDO.CCNOIABIKMH)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NNLNKMJOGEA()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}
	}

	private static readonly MessageParser<ILNNGPOCBDD> MMNJJHHIGGP = new MessageParser<ILNNGPOCBDD>(() => new ILNNGPOCBDD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BNKKNAFEJLO = 1;

	private uint ICFBKCJAPOK;

	public const int AMOCCCIOJBP = 2;

	private static readonly MapField<uint, AMGOMDIFPNO.NNLNKMJOGEA>.Codec LKOJJPCEDGL = new MapField<uint, AMGOMDIFPNO.NNLNKMJOGEA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, AMGOMDIFPNO.NNLNKMJOGEA.IDHIIDONIOL), 18u);

	private readonly MapField<uint, AMGOMDIFPNO.NNLNKMJOGEA> BHOMGNFOJEG = new MapField<uint, AMGOMDIFPNO.NNLNKMJOGEA>();

	public const int INLGMDDKJKD = 3;

	private long JCJHOEHGKFA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ILNNGPOCBDD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDurabilityReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KJCIKGFCDEP
	{
		get
		{
			return ICFBKCJAPOK;
		}
		set
		{
			ICFBKCJAPOK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, AMGOMDIFPNO.NNLNKMJOGEA> BLEEPHPJDJO => BHOMGNFOJEG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BMDNDGKMNJD
	{
		get
		{
			return JCJHOEHGKFA;
		}
		set
		{
			JCJHOEHGKFA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILNNGPOCBDD(ILNNGPOCBDD FAGMGGJEEDO)
		: this()
	{
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK;
		BHOMGNFOJEG = FAGMGGJEEDO.BHOMGNFOJEG.Clone();
		JCJHOEHGKFA = FAGMGGJEEDO.JCJHOEHGKFA;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILNNGPOCBDD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILNNGPOCBDD()
	{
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
				KJCIKGFCDEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				BHOMGNFOJEG.AddEntriesFrom(ref NJLELAOLJLP, LKOJJPCEDGL);
				break;
			case 24u:
				BMDNDGKMNJD = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ILNNGPOCBDD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KJCIKGFCDEP != FAGMGGJEEDO.KJCIKGFCDEP)
		{
			return false;
		}
		if (!BLEEPHPJDJO.Equals(FAGMGGJEEDO.BLEEPHPJDJO))
		{
			return false;
		}
		if (BMDNDGKMNJD != FAGMGGJEEDO.BMDNDGKMNJD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ILNNGPOCBDD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KJCIKGFCDEP != 0)
			{
				KJCIKGFCDEP = FAGMGGJEEDO.KJCIKGFCDEP;
			}
			BHOMGNFOJEG.Add(FAGMGGJEEDO.BHOMGNFOJEG);
			if (FAGMGGJEEDO.BMDNDGKMNJD != 0L)
			{
				BMDNDGKMNJD = FAGMGGJEEDO.BMDNDGKMNJD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KJCIKGFCDEP != 0)
		{
			num ^= KJCIKGFCDEP.GetHashCode();
		}
		num ^= BLEEPHPJDJO.GetHashCode();
		if (BMDNDGKMNJD != 0L)
		{
			num ^= BMDNDGKMNJD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILNNGPOCBDD Clone()
	{
		return new ILNNGPOCBDD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KJCIKGFCDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KJCIKGFCDEP);
		}
		BHOMGNFOJEG.WriteTo(ref PIDKCNDGKEF, LKOJJPCEDGL);
		if (BMDNDGKMNJD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(BMDNDGKMNJD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KJCIKGFCDEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCIKGFCDEP);
		}
		num += BHOMGNFOJEG.CalculateSize(LKOJJPCEDGL);
		if (BMDNDGKMNJD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BMDNDGKMNJD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
