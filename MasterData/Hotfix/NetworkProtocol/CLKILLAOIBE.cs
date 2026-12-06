using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CLKILLAOIBE : IMessage<CLKILLAOIBE>, IMessage, IEquatable<CLKILLAOIBE>, IDeepCloneable<CLKILLAOIBE>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class KGIDCJNCHLF
	{
		public sealed class DFGHONMCELP : IMessage<DFGHONMCELP>, IMessage, IEquatable<DFGHONMCELP>, IDeepCloneable<DFGHONMCELP>, IBufferMessage
		{
			private static readonly MessageParser<DFGHONMCELP> MMNJJHHIGGP = new MessageParser<DFGHONMCELP>(() => new DFGHONMCELP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int HFDJNIBMKAP = 1;

			private static readonly FieldCodec<uint> JFLHOGJLLON = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> LJGHHGMHPFJ = new RepeatedField<uint>();

			public const int KDNDIOKOEIB = 2;

			private bool CCBJIGCMCBH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DFGHONMCELP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => CLKILLAOIBE.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> MCLEDFNPEPE => LJGHHGMHPFJ;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool NLDIEBOKMDP
			{
				get
				{
					return CCBJIGCMCBH;
				}
				set
				{
					CCBJIGCMCBH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= LJGHHGMHPFJ.GetHashCode();
				if (NLDIEBOKMDP)
				{
					num ^= NLDIEBOKMDP.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DFGHONMCELP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					LJGHHGMHPFJ.Add(FAGMGGJEEDO.LJGHHGMHPFJ);
					if (FAGMGGJEEDO.NLDIEBOKMDP)
					{
						NLDIEBOKMDP = FAGMGGJEEDO.NLDIEBOKMDP;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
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
						LJGHHGMHPFJ.AddEntriesFrom(ref NJLELAOLJLP, JFLHOGJLLON);
						break;
					case 16u:
						NLDIEBOKMDP = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DFGHONMCELP()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DFGHONMCELP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += LJGHHGMHPFJ.CalculateSize(JFLHOGJLLON);
				if (NLDIEBOKMDP)
				{
					num += 2;
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DFGHONMCELP Clone()
			{
				return new DFGHONMCELP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DFGHONMCELP(DFGHONMCELP FAGMGGJEEDO)
				: this()
			{
				LJGHHGMHPFJ = FAGMGGJEEDO.LJGHHGMHPFJ.Clone();
				CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				LJGHHGMHPFJ.WriteTo(ref PIDKCNDGKEF, JFLHOGJLLON);
				if (NLDIEBOKMDP)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(NLDIEBOKMDP);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DFGHONMCELP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!LJGHHGMHPFJ.Equals(FAGMGGJEEDO.LJGHHGMHPFJ))
				{
					return false;
				}
				if (NLDIEBOKMDP != FAGMGGJEEDO.NLDIEBOKMDP)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}
	}

	private static readonly MessageParser<CLKILLAOIBE> MMNJJHHIGGP = new MessageParser<CLKILLAOIBE>(() => new CLKILLAOIBE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JBCDPOJLNAO = 1;

	private static readonly MapField<uint, KGIDCJNCHLF.DFGHONMCELP>.Codec NNILOMOFBKN = new MapField<uint, KGIDCJNCHLF.DFGHONMCELP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KGIDCJNCHLF.DFGHONMCELP.IDHIIDONIOL), 10u);

	private readonly MapField<uint, KGIDCJNCHLF.DFGHONMCELP> HAKCBMBHDHB = new MapField<uint, KGIDCJNCHLF.DFGHONMCELP>();

	public const int CKLMPOCJHBN = 2;

	private bool DMCIOBGILMC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CLKILLAOIBE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, KGIDCJNCHLF.DFGHONMCELP> NNADLFBHGGB => HAKCBMBHDHB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JEGNIPDNBCJ
	{
		get
		{
			return DMCIOBGILMC;
		}
		set
		{
			DMCIOBGILMC = value;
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
	public void MergeFrom(CLKILLAOIBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HAKCBMBHDHB.Add(FAGMGGJEEDO.HAKCBMBHDHB);
			if (FAGMGGJEEDO.JEGNIPDNBCJ)
			{
				JEGNIPDNBCJ = FAGMGGJEEDO.JEGNIPDNBCJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += HAKCBMBHDHB.CalculateSize(NNILOMOFBKN);
		if (JEGNIPDNBCJ)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HAKCBMBHDHB.WriteTo(ref PIDKCNDGKEF, NNILOMOFBKN);
		if (JEGNIPDNBCJ)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(JEGNIPDNBCJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CLKILLAOIBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NNADLFBHGGB.Equals(FAGMGGJEEDO.NNADLFBHGGB))
		{
			return false;
		}
		if (JEGNIPDNBCJ != FAGMGGJEEDO.JEGNIPDNBCJ)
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
			case 10u:
				HAKCBMBHDHB.AddEntriesFrom(ref NJLELAOLJLP, NNILOMOFBKN);
				break;
			case 16u:
				JEGNIPDNBCJ = NJLELAOLJLP.ReadBool();
				break;
			}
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
	public CLKILLAOIBE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CLKILLAOIBE(CLKILLAOIBE FAGMGGJEEDO)
		: this()
	{
		HAKCBMBHDHB = FAGMGGJEEDO.HAKCBMBHDHB.Clone();
		DMCIOBGILMC = FAGMGGJEEDO.DMCIOBGILMC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CLKILLAOIBE Clone()
	{
		return new CLKILLAOIBE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NNADLFBHGGB.GetHashCode();
		if (JEGNIPDNBCJ)
		{
			num ^= JEGNIPDNBCJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLKILLAOIBE);
	}
}
