using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MCAMLKNPGNC : IMessage<MCAMLKNPGNC>, IMessage, IEquatable<MCAMLKNPGNC>, IDeepCloneable<MCAMLKNPGNC>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class AIMIEKODIKD
	{
		public enum IBHIBEHMHAO
		{
			[OriginalName("AsyncPvp")]
			AsyncPvp
		}

		public sealed class BHEEGBKCPMD : IMessage<BHEEGBKCPMD>, IMessage, IEquatable<BHEEGBKCPMD>, IDeepCloneable<BHEEGBKCPMD>, IBufferMessage
		{
			private static readonly MessageParser<BHEEGBKCPMD> MMNJJHHIGGP = new MessageParser<BHEEGBKCPMD>(() => new BHEEGBKCPMD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LKPBJFDBGIJ = 1;

			private static readonly FieldCodec<uint> CDJAKNNAJPL = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> BBNALJPIKLN = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<BHEEGBKCPMD> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => MCAMLKNPGNC.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> NNLNCDFHMCM => BBNALJPIKLN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BHEEGBKCPMD Clone()
			{
				return new BHEEGBKCPMD(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BHEEGBKCPMD()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BHEEGBKCPMD);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BHEEGBKCPMD(BHEEGBKCPMD FAGMGGJEEDO)
				: this()
			{
				BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BHEEGBKCPMD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			public bool Equals(BHEEGBKCPMD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= BBNALJPIKLN.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<MCAMLKNPGNC> MMNJJHHIGGP = new MessageParser<MCAMLKNPGNC>(() => new MCAMLKNPGNC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HJMMEEMCKPA = 1;

	private static readonly MapField<uint, AIMIEKODIKD.BHEEGBKCPMD>.Codec CBCGOHAHJCF = new MapField<uint, AIMIEKODIKD.BHEEGBKCPMD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, AIMIEKODIKD.BHEEGBKCPMD.IDHIIDONIOL), 10u);

	private readonly MapField<uint, AIMIEKODIKD.BHEEGBKCPMD> IHOIADPBPOD = new MapField<uint, AIMIEKODIKD.BHEEGBKCPMD>();

	public const int FIIEDDBLNKP = 2;

	private IGEDIOEOGKN.KAJPBABOPDN.CENIIOGOHJG HBNFDFAIMAF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MCAMLKNPGNC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GlobalLineupReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, AIMIEKODIKD.BHEEGBKCPMD> JPOIFCJOCEJ => IHOIADPBPOD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGEDIOEOGKN.KAJPBABOPDN.CENIIOGOHJG KHGKOJONLGD
	{
		get
		{
			return HBNFDFAIMAF;
		}
		set
		{
			HBNFDFAIMAF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JPOIFCJOCEJ.GetHashCode();
		if (HBNFDFAIMAF != null)
		{
			num ^= KHGKOJONLGD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				IHOIADPBPOD.AddEntriesFrom(ref NJLELAOLJLP, CBCGOHAHJCF);
				break;
			case 18u:
				if (HBNFDFAIMAF == null)
				{
					KHGKOJONLGD = new IGEDIOEOGKN.KAJPBABOPDN.CENIIOGOHJG();
				}
				NJLELAOLJLP.ReadMessage(KHGKOJONLGD);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MCAMLKNPGNC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		IHOIADPBPOD.Add(FAGMGGJEEDO.IHOIADPBPOD);
		if (FAGMGGJEEDO.HBNFDFAIMAF != null)
		{
			if (HBNFDFAIMAF == null)
			{
				KHGKOJONLGD = new IGEDIOEOGKN.KAJPBABOPDN.CENIIOGOHJG();
			}
			KHGKOJONLGD.MergeFrom(FAGMGGJEEDO.KHGKOJONLGD);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += IHOIADPBPOD.CalculateSize(CBCGOHAHJCF);
		if (HBNFDFAIMAF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KHGKOJONLGD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IHOIADPBPOD.WriteTo(ref PIDKCNDGKEF, CBCGOHAHJCF);
		if (HBNFDFAIMAF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(KHGKOJONLGD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCAMLKNPGNC(MCAMLKNPGNC FAGMGGJEEDO)
		: this()
	{
		IHOIADPBPOD = FAGMGGJEEDO.IHOIADPBPOD.Clone();
		HBNFDFAIMAF = ((FAGMGGJEEDO.HBNFDFAIMAF != null) ? FAGMGGJEEDO.HBNFDFAIMAF.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MCAMLKNPGNC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JPOIFCJOCEJ.Equals(FAGMGGJEEDO.JPOIFCJOCEJ))
		{
			return false;
		}
		if (!object.Equals(KHGKOJONLGD, FAGMGGJEEDO.KHGKOJONLGD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCAMLKNPGNC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MCAMLKNPGNC Clone()
	{
		return new MCAMLKNPGNC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MCAMLKNPGNC);
	}
}
