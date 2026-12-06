using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OJEOPONGOOC : IMessage<OJEOPONGOOC>, IMessage, IEquatable<OJEOPONGOOC>, IDeepCloneable<OJEOPONGOOC>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class GPGFHOPHFHI
	{
		public sealed class ACMIIPFLFIP : IMessage<ACMIIPFLFIP>, IMessage, IEquatable<ACMIIPFLFIP>, IDeepCloneable<ACMIIPFLFIP>, IBufferMessage
		{
			private static readonly MessageParser<ACMIIPFLFIP> MMNJJHHIGGP = new MessageParser<ACMIIPFLFIP>(() => new ACMIIPFLFIP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GJLFKMJGCBA = 1;

			private static readonly MapField<uint, HKMBKIBFCCF>.Codec HKHLBHHELNP = new MapField<uint, HKMBKIBFCCF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HKMBKIBFCCF.IDHIIDONIOL), 10u);

			private readonly MapField<uint, HKMBKIBFCCF> NFAODPMPPML = new MapField<uint, HKMBKIBFCCF>();

			public const int LFMJNEKMGDI = 2;

			private static readonly FieldCodec<uint> DNEFMOPDOCB = FieldCodec.ForUInt32(18u);

			private readonly RepeatedField<uint> KBHAPIKHGKH = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ACMIIPFLFIP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => OJEOPONGOOC.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, HKMBKIBFCCF> NOPBBNGMEDM => NFAODPMPPML;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> OPLIDCCNAGN => KBHAPIKHGKH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ACMIIPFLFIP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!NOPBBNGMEDM.Equals(FAGMGGJEEDO.NOPBBNGMEDM))
				{
					return false;
				}
				if (!KBHAPIKHGKH.Equals(FAGMGGJEEDO.KBHAPIKHGKH))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= NOPBBNGMEDM.GetHashCode();
				num ^= KBHAPIKHGKH.GetHashCode();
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
				return Equals(FAGMGGJEEDO as ACMIIPFLFIP);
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
				num += NFAODPMPPML.CalculateSize(HKHLBHHELNP);
				num += KBHAPIKHGKH.CalculateSize(DNEFMOPDOCB);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(ACMIIPFLFIP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					NFAODPMPPML.Add(FAGMGGJEEDO.NFAODPMPPML);
					KBHAPIKHGKH.Add(FAGMGGJEEDO.KBHAPIKHGKH);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ACMIIPFLFIP Clone()
			{
				return new ACMIIPFLFIP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ACMIIPFLFIP()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ACMIIPFLFIP(ACMIIPFLFIP FAGMGGJEEDO)
				: this()
			{
				NFAODPMPPML = FAGMGGJEEDO.NFAODPMPPML.Clone();
				KBHAPIKHGKH = FAGMGGJEEDO.KBHAPIKHGKH.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						NFAODPMPPML.AddEntriesFrom(ref NJLELAOLJLP, HKHLBHHELNP);
						break;
					case 16u:
					case 18u:
						KBHAPIKHGKH.AddEntriesFrom(ref NJLELAOLJLP, DNEFMOPDOCB);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				NFAODPMPPML.WriteTo(ref PIDKCNDGKEF, HKHLBHHELNP);
				KBHAPIKHGKH.WriteTo(ref PIDKCNDGKEF, DNEFMOPDOCB);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}
	}

	private static readonly MessageParser<OJEOPONGOOC> MMNJJHHIGGP = new MessageParser<OJEOPONGOOC>(() => new OJEOPONGOOC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PIKLLNBFDKC = 1;

	private static readonly MapField<uint, GPGFHOPHFHI.ACMIIPFLFIP>.Codec GPIBCBJJAFO = new MapField<uint, GPGFHOPHFHI.ACMIIPFLFIP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GPGFHOPHFHI.ACMIIPFLFIP.IDHIIDONIOL), 10u);

	private readonly MapField<uint, GPGFHOPHFHI.ACMIIPFLFIP> LGHBBHEDJDI = new MapField<uint, GPGFHOPHFHI.ACMIIPFLFIP>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OJEOPONGOOC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(20);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GPGFHOPHFHI.ACMIIPFLFIP> GKEJEBKHJFN => LGHBBHEDJDI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJEOPONGOOC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OJEOPONGOOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GKEJEBKHJFN.Equals(FAGMGGJEEDO.GKEJEBKHJFN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJEOPONGOOC Clone()
	{
		return new OJEOPONGOOC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OJEOPONGOOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LGHBBHEDJDI.Add(FAGMGGJEEDO.LGHBBHEDJDI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				LGHBBHEDJDI.AddEntriesFrom(ref NJLELAOLJLP, GPIBCBJJAFO);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GKEJEBKHJFN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		return Equals(FAGMGGJEEDO as OJEOPONGOOC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LGHBBHEDJDI.CalculateSize(GPIBCBJJAFO);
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
		LGHBBHEDJDI.WriteTo(ref PIDKCNDGKEF, GPIBCBJJAFO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJEOPONGOOC(OJEOPONGOOC FAGMGGJEEDO)
		: this()
	{
		LGHBBHEDJDI = FAGMGGJEEDO.LGHBBHEDJDI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
