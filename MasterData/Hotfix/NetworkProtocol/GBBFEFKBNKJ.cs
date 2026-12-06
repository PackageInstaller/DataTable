using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GBBFEFKBNKJ : IMessage<GBBFEFKBNKJ>, IMessage, IEquatable<GBBFEFKBNKJ>, IDeepCloneable<GBBFEFKBNKJ>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class NCHCMKFKMBF
	{
		public sealed class EHDKGFENNCJ : IMessage<EHDKGFENNCJ>, IMessage, IEquatable<EHDKGFENNCJ>, IDeepCloneable<EHDKGFENNCJ>, IBufferMessage
		{
			private static readonly MessageParser<EHDKGFENNCJ> MMNJJHHIGGP = new MessageParser<EHDKGFENNCJ>(() => new EHDKGFENNCJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int IIKELDLOOFM = 1;

			private bool IHHBEMMENOH;

			public const int KPOMJGCDHHE = 2;

			private bool BHIKMLLIAOD;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<EHDKGFENNCJ> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => GBBFEFKBNKJ.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool IDHNKHMOEHN
			{
				get
				{
					return IHHBEMMENOH;
				}
				set
				{
					IHHBEMMENOH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool GPKEJKMJNEA
			{
				get
				{
					return BHIKMLLIAOD;
				}
				set
				{
					BHIKMLLIAOD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(EHDKGFENNCJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.IDHNKHMOEHN)
					{
						IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
					}
					if (FAGMGGJEEDO.GPKEJKMJNEA)
					{
						GPKEJKMJNEA = FAGMGGJEEDO.GPKEJKMJNEA;
					}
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
			public override int GetHashCode()
			{
				int num = 1;
				if (IDHNKHMOEHN)
				{
					num ^= IDHNKHMOEHN.GetHashCode();
				}
				if (GPKEJKMJNEA)
				{
					num ^= GPKEJKMJNEA.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EHDKGFENNCJ(EHDKGFENNCJ FAGMGGJEEDO)
				: this()
			{
				IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
				BHIKMLLIAOD = FAGMGGJEEDO.BHIKMLLIAOD;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EHDKGFENNCJ);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(EHDKGFENNCJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
				{
					return false;
				}
				if (GPKEJKMJNEA != FAGMGGJEEDO.GPKEJKMJNEA)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EHDKGFENNCJ()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (IDHNKHMOEHN)
				{
					num += 2;
				}
				if (GPKEJKMJNEA)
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
			public EHDKGFENNCJ Clone()
			{
				return new EHDKGFENNCJ(this);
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
						IDHNKHMOEHN = NJLELAOLJLP.ReadBool();
						break;
					case 16u:
						GPKEJKMJNEA = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (IDHNKHMOEHN)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteBool(IDHNKHMOEHN);
				}
				if (GPKEJKMJNEA)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(GPKEJKMJNEA);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class AGIGCLBHAHL : IMessage<AGIGCLBHAHL>, IMessage, IEquatable<AGIGCLBHAHL>, IDeepCloneable<AGIGCLBHAHL>, IBufferMessage
		{
			private static readonly MessageParser<AGIGCLBHAHL> MMNJJHHIGGP = new MessageParser<AGIGCLBHAHL>(() => new AGIGCLBHAHL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LEBGMIDHPCK = 1;

			private bool KJDAGIOCGEO;

			public const int IIKELDLOOFM = 2;

			private bool IHHBEMMENOH;

			public const int LEPEBGPPIHA = 3;

			private uint PHGIBNINHOG;

			public const int JHNFLJGMLJN = 4;

			private uint OCCELBOOKHD;

			public const int FGFEOLPOEKA = 5;

			private uint BDIFCOGBKMD;

			public const int AGOGJFAJEPL = 6;

			private uint OFILFGFIOOE;

			public const int DABEKODAGDH = 7;

			private uint FHMKMPCONGN;

			public const int NMGBEEMODMI = 8;

			private uint AKHNBMJPGCE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<AGIGCLBHAHL> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => GBBFEFKBNKJ.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool DEKFDKHELHK
			{
				get
				{
					return KJDAGIOCGEO;
				}
				set
				{
					KJDAGIOCGEO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool IDHNKHMOEHN
			{
				get
				{
					return IHHBEMMENOH;
				}
				set
				{
					IHHBEMMENOH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint JPHBINHCMEL
			{
				get
				{
					return PHGIBNINHOG;
				}
				set
				{
					PHGIBNINHOG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint FHGFCABIMMN
			{
				get
				{
					return OCCELBOOKHD;
				}
				set
				{
					OCCELBOOKHD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint LFBGOBBCKDE
			{
				get
				{
					return BDIFCOGBKMD;
				}
				set
				{
					BDIFCOGBKMD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint CBIMAIIILPB
			{
				get
				{
					return OFILFGFIOOE;
				}
				set
				{
					OFILFGFIOOE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint CHFHKLJOIHI
			{
				get
				{
					return FHMKMPCONGN;
				}
				set
				{
					FHMKMPCONGN = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint KBNHJKAEMIE
			{
				get
				{
					return AKHNBMJPGCE;
				}
				set
				{
					AKHNBMJPGCE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as AGIGCLBHAHL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AGIGCLBHAHL()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (DEKFDKHELHK)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteBool(DEKFDKHELHK);
				}
				if (IDHNKHMOEHN)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(IDHNKHMOEHN);
				}
				if (JPHBINHCMEL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(JPHBINHCMEL);
				}
				if (FHGFCABIMMN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
				}
				if (LFBGOBBCKDE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(LFBGOBBCKDE);
				}
				if (CBIMAIIILPB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(CBIMAIIILPB);
				}
				if (CHFHKLJOIHI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteUInt32(CHFHKLJOIHI);
				}
				if (KBNHJKAEMIE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(64);
					PIDKCNDGKEF.WriteUInt32(KBNHJKAEMIE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(AGIGCLBHAHL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.DEKFDKHELHK)
					{
						DEKFDKHELHK = FAGMGGJEEDO.DEKFDKHELHK;
					}
					if (FAGMGGJEEDO.IDHNKHMOEHN)
					{
						IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
					}
					if (FAGMGGJEEDO.JPHBINHCMEL != 0)
					{
						JPHBINHCMEL = FAGMGGJEEDO.JPHBINHCMEL;
					}
					if (FAGMGGJEEDO.FHGFCABIMMN != 0)
					{
						FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
					}
					if (FAGMGGJEEDO.LFBGOBBCKDE != 0)
					{
						LFBGOBBCKDE = FAGMGGJEEDO.LFBGOBBCKDE;
					}
					if (FAGMGGJEEDO.CBIMAIIILPB != 0)
					{
						CBIMAIIILPB = FAGMGGJEEDO.CBIMAIIILPB;
					}
					if (FAGMGGJEEDO.CHFHKLJOIHI != 0)
					{
						CHFHKLJOIHI = FAGMGGJEEDO.CHFHKLJOIHI;
					}
					if (FAGMGGJEEDO.KBNHJKAEMIE != 0)
					{
						KBNHJKAEMIE = FAGMGGJEEDO.KBNHJKAEMIE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(AGIGCLBHAHL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (DEKFDKHELHK != FAGMGGJEEDO.DEKFDKHELHK)
				{
					return false;
				}
				if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
				{
					return false;
				}
				if (JPHBINHCMEL != FAGMGGJEEDO.JPHBINHCMEL)
				{
					return false;
				}
				if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
				{
					return false;
				}
				if (LFBGOBBCKDE != FAGMGGJEEDO.LFBGOBBCKDE)
				{
					return false;
				}
				if (CBIMAIIILPB != FAGMGGJEEDO.CBIMAIIILPB)
				{
					return false;
				}
				if (CHFHKLJOIHI != FAGMGGJEEDO.CHFHKLJOIHI)
				{
					return false;
				}
				if (KBNHJKAEMIE != FAGMGGJEEDO.KBNHJKAEMIE)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AGIGCLBHAHL(AGIGCLBHAHL FAGMGGJEEDO)
				: this()
			{
				KJDAGIOCGEO = FAGMGGJEEDO.KJDAGIOCGEO;
				IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
				PHGIBNINHOG = FAGMGGJEEDO.PHGIBNINHOG;
				OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
				BDIFCOGBKMD = FAGMGGJEEDO.BDIFCOGBKMD;
				OFILFGFIOOE = FAGMGGJEEDO.OFILFGFIOOE;
				FHMKMPCONGN = FAGMGGJEEDO.FHMKMPCONGN;
				AKHNBMJPGCE = FAGMGGJEEDO.AKHNBMJPGCE;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (DEKFDKHELHK)
				{
					num ^= DEKFDKHELHK.GetHashCode();
				}
				if (IDHNKHMOEHN)
				{
					num ^= IDHNKHMOEHN.GetHashCode();
				}
				if (JPHBINHCMEL != 0)
				{
					num ^= JPHBINHCMEL.GetHashCode();
				}
				if (FHGFCABIMMN != 0)
				{
					num ^= FHGFCABIMMN.GetHashCode();
				}
				if (LFBGOBBCKDE != 0)
				{
					num ^= LFBGOBBCKDE.GetHashCode();
				}
				if (CBIMAIIILPB != 0)
				{
					num ^= CBIMAIIILPB.GetHashCode();
				}
				if (CHFHKLJOIHI != 0)
				{
					num ^= CHFHKLJOIHI.GetHashCode();
				}
				if (KBNHJKAEMIE != 0)
				{
					num ^= KBNHJKAEMIE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AGIGCLBHAHL Clone()
			{
				return new AGIGCLBHAHL(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (DEKFDKHELHK)
				{
					num += 2;
				}
				if (IDHNKHMOEHN)
				{
					num += 2;
				}
				if (JPHBINHCMEL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JPHBINHCMEL);
				}
				if (FHGFCABIMMN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
				}
				if (LFBGOBBCKDE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LFBGOBBCKDE);
				}
				if (CBIMAIIILPB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CBIMAIIILPB);
				}
				if (CHFHKLJOIHI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CHFHKLJOIHI);
				}
				if (KBNHJKAEMIE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KBNHJKAEMIE);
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
						DEKFDKHELHK = NJLELAOLJLP.ReadBool();
						break;
					case 16u:
						IDHNKHMOEHN = NJLELAOLJLP.ReadBool();
						break;
					case 24u:
						JPHBINHCMEL = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						LFBGOBBCKDE = NJLELAOLJLP.ReadUInt32();
						break;
					case 48u:
						CBIMAIIILPB = NJLELAOLJLP.ReadUInt32();
						break;
					case 56u:
						CHFHKLJOIHI = NJLELAOLJLP.ReadUInt32();
						break;
					case 64u:
						KBNHJKAEMIE = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<GBBFEFKBNKJ> MMNJJHHIGGP = new MessageParser<GBBFEFKBNKJ>(() => new GBBFEFKBNKJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GMHIEDPKOLI = 1;

	private static readonly MapField<uint, NCHCMKFKMBF.AGIGCLBHAHL>.Codec EAHHHEENIIJ = new MapField<uint, NCHCMKFKMBF.AGIGCLBHAHL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NCHCMKFKMBF.AGIGCLBHAHL.IDHIIDONIOL), 10u);

	private readonly MapField<uint, NCHCMKFKMBF.AGIGCLBHAHL> FEENMAJJHJJ = new MapField<uint, NCHCMKFKMBF.AGIGCLBHAHL>();

	public const int IBJKJIOECAF = 2;

	private static readonly MapField<uint, NCHCMKFKMBF.EHDKGFENNCJ>.Codec JDGICGMPJJL = new MapField<uint, NCHCMKFKMBF.EHDKGFENNCJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NCHCMKFKMBF.EHDKGFENNCJ.IDHIIDONIOL), 18u);

	private readonly MapField<uint, NCHCMKFKMBF.EHDKGFENNCJ> CKGOKHCINOG = new MapField<uint, NCHCMKFKMBF.EHDKGFENNCJ>();

	public const int FEMFMMHEPND = 3;

	private static readonly FieldCodec<uint> MLHEIKFAFLH = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GPALEMEOPNB = new RepeatedField<uint>();

	public const int CLBDKGGIIGK = 4;

	private uint CILLLGLGPHK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GBBFEFKBNKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MinigameReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NCHCMKFKMBF.AGIGCLBHAHL> HPOFMLPILJM => FEENMAJJHJJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NCHCMKFKMBF.EHDKGFENNCJ> PJOFGPJCPND => CKGOKHCINOG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> IGGMDFIFEJF => GPALEMEOPNB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EMBCIGDFDOG
	{
		get
		{
			return CILLLGLGPHK;
		}
		set
		{
			CILLLGLGPHK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GBBFEFKBNKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FEENMAJJHJJ.Add(FAGMGGJEEDO.FEENMAJJHJJ);
			CKGOKHCINOG.Add(FAGMGGJEEDO.CKGOKHCINOG);
			GPALEMEOPNB.Add(FAGMGGJEEDO.GPALEMEOPNB);
			if (FAGMGGJEEDO.EMBCIGDFDOG != 0)
			{
				EMBCIGDFDOG = FAGMGGJEEDO.EMBCIGDFDOG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				FEENMAJJHJJ.AddEntriesFrom(ref NJLELAOLJLP, EAHHHEENIIJ);
				break;
			case 18u:
				CKGOKHCINOG.AddEntriesFrom(ref NJLELAOLJLP, JDGICGMPJJL);
				break;
			case 24u:
			case 26u:
				GPALEMEOPNB.AddEntriesFrom(ref NJLELAOLJLP, MLHEIKFAFLH);
				break;
			case 32u:
				EMBCIGDFDOG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBBFEFKBNKJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBBFEFKBNKJ(GBBFEFKBNKJ FAGMGGJEEDO)
		: this()
	{
		FEENMAJJHJJ = FAGMGGJEEDO.FEENMAJJHJJ.Clone();
		CKGOKHCINOG = FAGMGGJEEDO.CKGOKHCINOG.Clone();
		GPALEMEOPNB = FAGMGGJEEDO.GPALEMEOPNB.Clone();
		CILLLGLGPHK = FAGMGGJEEDO.CILLLGLGPHK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FEENMAJJHJJ.WriteTo(ref PIDKCNDGKEF, EAHHHEENIIJ);
		CKGOKHCINOG.WriteTo(ref PIDKCNDGKEF, JDGICGMPJJL);
		GPALEMEOPNB.WriteTo(ref PIDKCNDGKEF, MLHEIKFAFLH);
		if (EMBCIGDFDOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EMBCIGDFDOG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HPOFMLPILJM.GetHashCode();
		num ^= PJOFGPJCPND.GetHashCode();
		num ^= GPALEMEOPNB.GetHashCode();
		if (EMBCIGDFDOG != 0)
		{
			num ^= EMBCIGDFDOG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GBBFEFKBNKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HPOFMLPILJM.Equals(FAGMGGJEEDO.HPOFMLPILJM))
		{
			return false;
		}
		if (!PJOFGPJCPND.Equals(FAGMGGJEEDO.PJOFGPJCPND))
		{
			return false;
		}
		if (!GPALEMEOPNB.Equals(FAGMGGJEEDO.GPALEMEOPNB))
		{
			return false;
		}
		if (EMBCIGDFDOG != FAGMGGJEEDO.EMBCIGDFDOG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += FEENMAJJHJJ.CalculateSize(EAHHHEENIIJ);
		num += CKGOKHCINOG.CalculateSize(JDGICGMPJJL);
		num += GPALEMEOPNB.CalculateSize(MLHEIKFAFLH);
		if (EMBCIGDFDOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMBCIGDFDOG);
		}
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
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBBFEFKBNKJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBBFEFKBNKJ Clone()
	{
		return new GBBFEFKBNKJ(this);
	}
}
