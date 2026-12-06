using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GECABNFOIMF : IMessage<GECABNFOIMF>, IMessage, IEquatable<GECABNFOIMF>, IDeepCloneable<GECABNFOIMF>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class JOKKHEAEJKG
	{
		public sealed class NBGICJHMEFE : IMessage<NBGICJHMEFE>, IMessage, IEquatable<NBGICJHMEFE>, IDeepCloneable<NBGICJHMEFE>, IBufferMessage
		{
			private static readonly MessageParser<NBGICJHMEFE> MMNJJHHIGGP = new MessageParser<NBGICJHMEFE>(() => new NBGICJHMEFE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DLAJOEDEFJH = 1;

			private static readonly FieldCodec<uint> JIHGJHDAHIG = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> LAFLBAKGJAE = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NBGICJHMEFE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => GECABNFOIMF.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> NGKNFKBPGAN => LAFLBAKGJAE;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NBGICJHMEFE Clone()
			{
				return new NBGICJHMEFE(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				LAFLBAKGJAE.WriteTo(ref PIDKCNDGKEF, JIHGJHDAHIG);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NBGICJHMEFE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					LAFLBAKGJAE.Add(FAGMGGJEEDO.LAFLBAKGJAE);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= LAFLBAKGJAE.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NBGICJHMEFE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!LAFLBAKGJAE.Equals(FAGMGGJEEDO.LAFLBAKGJAE))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += LAFLBAKGJAE.CalculateSize(JIHGJHDAHIG);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NBGICJHMEFE(NBGICJHMEFE FAGMGGJEEDO)
				: this()
			{
				LAFLBAKGJAE = FAGMGGJEEDO.LAFLBAKGJAE.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NBGICJHMEFE()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
						LAFLBAKGJAE.AddEntriesFrom(ref NJLELAOLJLP, JIHGJHDAHIG);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NBGICJHMEFE);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}
	}

	private static readonly MessageParser<GECABNFOIMF> MMNJJHHIGGP = new MessageParser<GECABNFOIMF>(() => new GECABNFOIMF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GLCODNPNCNM = 1;

	private ulong HLCBIBMIIBD;

	public const int JNLHIGBDIDK = 2;

	private static readonly MapField<ulong, BHFNFDCHJAA>.Codec JHAMPFIEHDC = new MapField<ulong, BHFNFDCHJAA>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, BHFNFDCHJAA.IDHIIDONIOL), 18u);

	private readonly MapField<ulong, BHFNFDCHJAA> EIBCNFKIHHN = new MapField<ulong, BHFNFDCHJAA>();

	public const int KEIOGPLEPBD = 3;

	private static readonly MapField<uint, HEFKNOEKDLL>.Codec FCPLIDFGBAM = new MapField<uint, HEFKNOEKDLL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HEFKNOEKDLL.IDHIIDONIOL), 26u);

	private readonly MapField<uint, HEFKNOEKDLL> CJFLPBCPGMN = new MapField<uint, HEFKNOEKDLL>();

	public const int PCOHKLDAGIG = 4;

	private ulong MNJKIFFDCGF;

	public const int AHHIFPANKID = 5;

	private static readonly MapField<ulong, JOKKHEAEJKG.NBGICJHMEFE>.Codec IBPMDCIOIFP = new MapField<ulong, JOKKHEAEJKG.NBGICJHMEFE>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, JOKKHEAEJKG.NBGICJHMEFE.IDHIIDONIOL), 42u);

	private readonly MapField<ulong, JOKKHEAEJKG.NBGICJHMEFE> OELEACKABAO = new MapField<ulong, JOKKHEAEJKG.NBGICJHMEFE>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GECABNFOIMF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BaseReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IFGDBFMIKMB
	{
		get
		{
			return HLCBIBMIIBD;
		}
		set
		{
			HLCBIBMIIBD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, BHFNFDCHJAA> KKDNEMNIFIM => EIBCNFKIHHN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HEFKNOEKDLL> MCIIBCKOCDO => CJFLPBCPGMN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IAFJDOGNNLM
	{
		get
		{
			return MNJKIFFDCGF;
		}
		set
		{
			MNJKIFFDCGF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, JOKKHEAEJKG.NBGICJHMEFE> NGABJKHJGDO => OELEACKABAO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GECABNFOIMF Clone()
	{
		return new GECABNFOIMF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IFGDBFMIKMB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(IFGDBFMIKMB);
		}
		EIBCNFKIHHN.WriteTo(ref PIDKCNDGKEF, JHAMPFIEHDC);
		CJFLPBCPGMN.WriteTo(ref PIDKCNDGKEF, FCPLIDFGBAM);
		if (IAFJDOGNNLM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(IAFJDOGNNLM);
		}
		OELEACKABAO.WriteTo(ref PIDKCNDGKEF, IBPMDCIOIFP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GECABNFOIMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IFGDBFMIKMB != 0L)
			{
				IFGDBFMIKMB = FAGMGGJEEDO.IFGDBFMIKMB;
			}
			EIBCNFKIHHN.Add(FAGMGGJEEDO.EIBCNFKIHHN);
			CJFLPBCPGMN.Add(FAGMGGJEEDO.CJFLPBCPGMN);
			if (FAGMGGJEEDO.IAFJDOGNNLM != 0L)
			{
				IAFJDOGNNLM = FAGMGGJEEDO.IAFJDOGNNLM;
			}
			OELEACKABAO.Add(FAGMGGJEEDO.OELEACKABAO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IFGDBFMIKMB != 0L)
		{
			num ^= IFGDBFMIKMB.GetHashCode();
		}
		num ^= KKDNEMNIFIM.GetHashCode();
		num ^= MCIIBCKOCDO.GetHashCode();
		if (IAFJDOGNNLM != 0L)
		{
			num ^= IAFJDOGNNLM.GetHashCode();
		}
		num ^= NGABJKHJGDO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			case 8u:
				IFGDBFMIKMB = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				EIBCNFKIHHN.AddEntriesFrom(ref NJLELAOLJLP, JHAMPFIEHDC);
				break;
			case 26u:
				CJFLPBCPGMN.AddEntriesFrom(ref NJLELAOLJLP, FCPLIDFGBAM);
				break;
			case 32u:
				IAFJDOGNNLM = NJLELAOLJLP.ReadUInt64();
				break;
			case 42u:
				OELEACKABAO.AddEntriesFrom(ref NJLELAOLJLP, IBPMDCIOIFP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GECABNFOIMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IFGDBFMIKMB != FAGMGGJEEDO.IFGDBFMIKMB)
		{
			return false;
		}
		if (!KKDNEMNIFIM.Equals(FAGMGGJEEDO.KKDNEMNIFIM))
		{
			return false;
		}
		if (!MCIIBCKOCDO.Equals(FAGMGGJEEDO.MCIIBCKOCDO))
		{
			return false;
		}
		if (IAFJDOGNNLM != FAGMGGJEEDO.IAFJDOGNNLM)
		{
			return false;
		}
		if (!NGABJKHJGDO.Equals(FAGMGGJEEDO.NGABJKHJGDO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GECABNFOIMF(GECABNFOIMF FAGMGGJEEDO)
		: this()
	{
		HLCBIBMIIBD = FAGMGGJEEDO.HLCBIBMIIBD;
		EIBCNFKIHHN = FAGMGGJEEDO.EIBCNFKIHHN.Clone();
		CJFLPBCPGMN = FAGMGGJEEDO.CJFLPBCPGMN.Clone();
		MNJKIFFDCGF = FAGMGGJEEDO.MNJKIFFDCGF;
		OELEACKABAO = FAGMGGJEEDO.OELEACKABAO.Clone();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GECABNFOIMF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GECABNFOIMF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IFGDBFMIKMB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IFGDBFMIKMB);
		}
		num += EIBCNFKIHHN.CalculateSize(JHAMPFIEHDC);
		num += CJFLPBCPGMN.CalculateSize(FCPLIDFGBAM);
		if (IAFJDOGNNLM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IAFJDOGNNLM);
		}
		num += OELEACKABAO.CalculateSize(IBPMDCIOIFP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
