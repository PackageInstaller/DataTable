using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GHAIJHLMINJ : IMessage<GHAIJHLMINJ>, IMessage, IEquatable<GHAIJHLMINJ>, IDeepCloneable<GHAIJHLMINJ>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class OOECIHNJHHG
	{
		public enum LLFKNMFIIFG
		{
			[OriginalName("NormalAttack")]
			NormalAttack = 0,
			[OriginalName("Active")]
			Active = 1,
			[OriginalName("Active2")]
			Active2 = 6,
			[OriginalName("Passive")]
			Passive = 7,
			[OriginalName("Super")]
			Super = 8,
			[OriginalName("Other")]
			Other = 9
		}

		public enum NDMOGAIHJCF
		{
			[OriginalName("Initial")]
			Initial,
			[OriginalName("Specific1")]
			Specific1,
			[OriginalName("Specific2")]
			Specific2,
			[OriginalName("Specific3")]
			Specific3,
			[OriginalName("Common1")]
			Common1,
			[OriginalName("Common2")]
			Common2,
			[OriginalName("Common3")]
			Common3,
			[OriginalName("SpecialPrivate")]
			SpecialPrivate
		}

		public sealed class IHKOGPIEKMC : IMessage<IHKOGPIEKMC>, IMessage, IEquatable<IHKOGPIEKMC>, IDeepCloneable<IHKOGPIEKMC>, IBufferMessage
		{
			private static readonly MessageParser<IHKOGPIEKMC> MMNJJHHIGGP = new MessageParser<IHKOGPIEKMC>(() => new IHKOGPIEKMC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int IFDGBIKAIDP = 1;

			private uint ECGNGHNHPJI;

			public const int OPOABMHDDNA = 2;

			private static readonly FieldCodec<int> HONJFADFHGL = FieldCodec.ForInt32(18u);

			private readonly RepeatedField<int> ALOKNBJFEME = new RepeatedField<int>();

			public const int APCNFJAJEFO = 3;

			private static readonly FieldCodec<int> FALIJJPHEBO = FieldCodec.ForInt32(26u);

			private readonly RepeatedField<int> ANEGINIIOPE = new RepeatedField<int>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IHKOGPIEKMC> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => GHAIJHLMINJ.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BOEJKPDMCBH
			{
				get
				{
					return ECGNGHNHPJI;
				}
				set
				{
					ECGNGHNHPJI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<int> HKLMIDDLBAG => ALOKNBJFEME;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<int> IIPPMDDNGEA => ANEGINIIOPE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (BOEJKPDMCBH != 0)
				{
					num ^= BOEJKPDMCBH.GetHashCode();
				}
				num ^= ALOKNBJFEME.GetHashCode();
				num ^= ANEGINIIOPE.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(IHKOGPIEKMC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
				{
					return false;
				}
				if (!ALOKNBJFEME.Equals(FAGMGGJEEDO.ALOKNBJFEME))
				{
					return false;
				}
				if (!ANEGINIIOPE.Equals(FAGMGGJEEDO.ANEGINIIOPE))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IHKOGPIEKMC Clone()
			{
				return new IHKOGPIEKMC(this);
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
						BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
					case 18u:
						ALOKNBJFEME.AddEntriesFrom(ref NJLELAOLJLP, HONJFADFHGL);
						break;
					case 24u:
					case 26u:
						ANEGINIIOPE.AddEntriesFrom(ref NJLELAOLJLP, FALIJJPHEBO);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IHKOGPIEKMC()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BOEJKPDMCBH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
				}
				ALOKNBJFEME.WriteTo(ref PIDKCNDGKEF, HONJFADFHGL);
				ANEGINIIOPE.WriteTo(ref PIDKCNDGKEF, FALIJJPHEBO);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(IHKOGPIEKMC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
					{
						BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
					}
					ALOKNBJFEME.Add(FAGMGGJEEDO.ALOKNBJFEME);
					ANEGINIIOPE.Add(FAGMGGJEEDO.ANEGINIIOPE);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IHKOGPIEKMC(IHKOGPIEKMC FAGMGGJEEDO)
				: this()
			{
				ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
				ALOKNBJFEME = FAGMGGJEEDO.ALOKNBJFEME.Clone();
				ANEGINIIOPE = FAGMGGJEEDO.ANEGINIIOPE.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IHKOGPIEKMC);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BOEJKPDMCBH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
				}
				num += ALOKNBJFEME.CalculateSize(HONJFADFHGL);
				num += ANEGINIIOPE.CalculateSize(FALIJJPHEBO);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<GHAIJHLMINJ> MMNJJHHIGGP = new MessageParser<GHAIJHLMINJ>(() => new GHAIJHLMINJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IBJKJIOECAF = 6;

	private static readonly FieldCodec<uint> EPLKAEJFEBG = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> CKGOKHCINOG = new RepeatedField<uint>();

	public const int JCLLBNNNALI = 9;

	private uint CDKCJOGGPAJ;

	public const int LLEBNJMGKHL = 13;

	private uint IAIPJNDIHOJ;

	public const int LAHGDOFCBFG = 11;

	private static readonly FieldCodec<uint> BNPDLBHCMPO = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> PFIDMBAKPFE = new RepeatedField<uint>();

	public const int EKNICBFDCKH = 16;

	private static readonly FieldCodec<uint> MBJJDFBDGGH = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> PHGLIGDHIAK = new RepeatedField<uint>();

	public const int ELOOHAEOFPJ = 12;

	private static readonly FieldCodec<uint> DDMAILFOMDA = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> IOOHOGBJPFN = new RepeatedField<uint>();

	public const int BOCLNILGJBM = 14;

	private static readonly FieldCodec<uint> DPAJNAKBBLO = FieldCodec.ForUInt32(114u);

	private readonly RepeatedField<uint> OCONMLEJGCF = new RepeatedField<uint>();

	public const int OKDJDMMOCOH = 15;

	private static readonly FieldCodec<OOECIHNJHHG.IHKOGPIEKMC> HAICKGBHJJN = FieldCodec.ForMessage(122u, OOECIHNJHHG.IHKOGPIEKMC.IDHIIDONIOL);

	private readonly RepeatedField<OOECIHNJHHG.IHKOGPIEKMC> DIFOLCPEKLA = new RepeatedField<OOECIHNJHHG.IHKOGPIEKMC>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GHAIJHLMINJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(21);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PJOFGPJCPND => CKGOKHCINOG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IKKLAJMJNFA
	{
		get
		{
			return CDKCJOGGPAJ;
		}
		set
		{
			CDKCJOGGPAJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CEGHADGLAIN
	{
		get
		{
			return IAIPJNDIHOJ;
		}
		set
		{
			IAIPJNDIHOJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DGFECMJGCOL => PFIDMBAKPFE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EIPJOAAMAAC => PHGLIGDHIAK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ALACNBEDHAP => IOOHOGBJPFN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MHCMAOHACMK => OCONMLEJGCF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OOECIHNJHHG.IHKOGPIEKMC> LGNJPIKHCLG => DIFOLCPEKLA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHAIJHLMINJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CKGOKHCINOG.WriteTo(ref PIDKCNDGKEF, EPLKAEJFEBG);
		if (IKKLAJMJNFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(IKKLAJMJNFA);
		}
		PFIDMBAKPFE.WriteTo(ref PIDKCNDGKEF, BNPDLBHCMPO);
		IOOHOGBJPFN.WriteTo(ref PIDKCNDGKEF, DDMAILFOMDA);
		if (CEGHADGLAIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(CEGHADGLAIN);
		}
		OCONMLEJGCF.WriteTo(ref PIDKCNDGKEF, DPAJNAKBBLO);
		DIFOLCPEKLA.WriteTo(ref PIDKCNDGKEF, HAICKGBHJJN);
		PHGLIGDHIAK.WriteTo(ref PIDKCNDGKEF, MBJJDFBDGGH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			case 48u:
			case 50u:
				CKGOKHCINOG.AddEntriesFrom(ref NJLELAOLJLP, EPLKAEJFEBG);
				break;
			case 72u:
				IKKLAJMJNFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
			case 90u:
				PFIDMBAKPFE.AddEntriesFrom(ref NJLELAOLJLP, BNPDLBHCMPO);
				break;
			case 96u:
			case 98u:
				IOOHOGBJPFN.AddEntriesFrom(ref NJLELAOLJLP, DDMAILFOMDA);
				break;
			case 104u:
				CEGHADGLAIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
			case 114u:
				OCONMLEJGCF.AddEntriesFrom(ref NJLELAOLJLP, DPAJNAKBBLO);
				break;
			case 122u:
				DIFOLCPEKLA.AddEntriesFrom(ref NJLELAOLJLP, HAICKGBHJJN);
				break;
			case 128u:
			case 130u:
				PHGLIGDHIAK.AddEntriesFrom(ref NJLELAOLJLP, MBJJDFBDGGH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHAIJHLMINJ Clone()
	{
		return new GHAIJHLMINJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHAIJHLMINJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GHAIJHLMINJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CKGOKHCINOG.Equals(FAGMGGJEEDO.CKGOKHCINOG))
		{
			return false;
		}
		if (IKKLAJMJNFA != FAGMGGJEEDO.IKKLAJMJNFA)
		{
			return false;
		}
		if (CEGHADGLAIN != FAGMGGJEEDO.CEGHADGLAIN)
		{
			return false;
		}
		if (!PFIDMBAKPFE.Equals(FAGMGGJEEDO.PFIDMBAKPFE))
		{
			return false;
		}
		if (!PHGLIGDHIAK.Equals(FAGMGGJEEDO.PHGLIGDHIAK))
		{
			return false;
		}
		if (!IOOHOGBJPFN.Equals(FAGMGGJEEDO.IOOHOGBJPFN))
		{
			return false;
		}
		if (!OCONMLEJGCF.Equals(FAGMGGJEEDO.OCONMLEJGCF))
		{
			return false;
		}
		if (!DIFOLCPEKLA.Equals(FAGMGGJEEDO.DIFOLCPEKLA))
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
		num += CKGOKHCINOG.CalculateSize(EPLKAEJFEBG);
		if (IKKLAJMJNFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKKLAJMJNFA);
		}
		if (CEGHADGLAIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CEGHADGLAIN);
		}
		num += PFIDMBAKPFE.CalculateSize(BNPDLBHCMPO);
		num += PHGLIGDHIAK.CalculateSize(MBJJDFBDGGH);
		num += IOOHOGBJPFN.CalculateSize(DDMAILFOMDA);
		num += OCONMLEJGCF.CalculateSize(DPAJNAKBBLO);
		num += DIFOLCPEKLA.CalculateSize(HAICKGBHJJN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHAIJHLMINJ(GHAIJHLMINJ FAGMGGJEEDO)
		: this()
	{
		CKGOKHCINOG = FAGMGGJEEDO.CKGOKHCINOG.Clone();
		CDKCJOGGPAJ = FAGMGGJEEDO.CDKCJOGGPAJ;
		IAIPJNDIHOJ = FAGMGGJEEDO.IAIPJNDIHOJ;
		PFIDMBAKPFE = FAGMGGJEEDO.PFIDMBAKPFE.Clone();
		PHGLIGDHIAK = FAGMGGJEEDO.PHGLIGDHIAK.Clone();
		IOOHOGBJPFN = FAGMGGJEEDO.IOOHOGBJPFN.Clone();
		OCONMLEJGCF = FAGMGGJEEDO.OCONMLEJGCF.Clone();
		DIFOLCPEKLA = FAGMGGJEEDO.DIFOLCPEKLA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GHAIJHLMINJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CKGOKHCINOG.Add(FAGMGGJEEDO.CKGOKHCINOG);
			if (FAGMGGJEEDO.IKKLAJMJNFA != 0)
			{
				IKKLAJMJNFA = FAGMGGJEEDO.IKKLAJMJNFA;
			}
			if (FAGMGGJEEDO.CEGHADGLAIN != 0)
			{
				CEGHADGLAIN = FAGMGGJEEDO.CEGHADGLAIN;
			}
			PFIDMBAKPFE.Add(FAGMGGJEEDO.PFIDMBAKPFE);
			PHGLIGDHIAK.Add(FAGMGGJEEDO.PHGLIGDHIAK);
			IOOHOGBJPFN.Add(FAGMGGJEEDO.IOOHOGBJPFN);
			OCONMLEJGCF.Add(FAGMGGJEEDO.OCONMLEJGCF);
			DIFOLCPEKLA.Add(FAGMGGJEEDO.DIFOLCPEKLA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CKGOKHCINOG.GetHashCode();
		if (IKKLAJMJNFA != 0)
		{
			num ^= IKKLAJMJNFA.GetHashCode();
		}
		if (CEGHADGLAIN != 0)
		{
			num ^= CEGHADGLAIN.GetHashCode();
		}
		num ^= PFIDMBAKPFE.GetHashCode();
		num ^= PHGLIGDHIAK.GetHashCode();
		num ^= IOOHOGBJPFN.GetHashCode();
		num ^= OCONMLEJGCF.GetHashCode();
		num ^= DIFOLCPEKLA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
