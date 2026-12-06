using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KJGONKDLOBH : IMessage<KJGONKDLOBH>, IMessage, IEquatable<KJGONKDLOBH>, IDeepCloneable<KJGONKDLOBH>, IBufferMessage
{
	public enum BCAPIPLDNGD
	{
		None = 0,
		Shop = 10,
		BattleInfo = 11,
		Guns = 12,
		EventInfo = 13,
		Upgrade = 14
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class DAMLBNLCDNF
	{
		public enum IGGHENNPAGK
		{
			[OriginalName("GoodType_None")]
			None,
			[OriginalName("GoodType_Chip")]
			Chip,
			[OriginalName("GoodType_Precious")]
			Precious,
			[OriginalName("GoodType_Item")]
			Item
		}

		public sealed class MDDDAAEBCDJ : IMessage<MDDDAAEBCDJ>, IMessage, IEquatable<MDDDAAEBCDJ>, IDeepCloneable<MDDDAAEBCDJ>, IBufferMessage
		{
			private static readonly MessageParser<MDDDAAEBCDJ> MMNJJHHIGGP = new MessageParser<MDDDAAEBCDJ>(() => new MDDDAAEBCDJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PIADNNLKCGI = 1;

			private IGGHENNPAGK HLGMGGKIHHH;

			public const int PJONMCCCBBM = 2;

			private uint APJLOOIEFKI;

			public const int OIOIAIJKDPD = 3;

			private uint PBIAOLFIJOP;

			public const int DMPPLNAJABI = 4;

			private uint MMDHDEJJMBA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<MDDDAAEBCDJ> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KJGONKDLOBH.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IGGHENNPAGK CIPEAMBIJIN
			{
				get
				{
					return HLGMGGKIHHH;
				}
				set
				{
					HLGMGGKIHHH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MFBEFLKHIHE
			{
				get
				{
					return APJLOOIEFKI;
				}
				set
				{
					APJLOOIEFKI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HFECNFHCGGM
			{
				get
				{
					return PBIAOLFIJOP;
				}
				set
				{
					PBIAOLFIJOP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MPHEEEAHEIG
			{
				get
				{
					return MMDHDEJJMBA;
				}
				set
				{
					MMDHDEJJMBA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (CIPEAMBIJIN != IGGHENNPAGK.None)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)CIPEAMBIJIN);
				}
				if (MFBEFLKHIHE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(MFBEFLKHIHE);
				}
				if (HFECNFHCGGM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
				}
				if (MPHEEEAHEIG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(MPHEEEAHEIG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MDDDAAEBCDJ);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (CIPEAMBIJIN != IGGHENNPAGK.None)
				{
					num ^= CIPEAMBIJIN.GetHashCode();
				}
				if (MFBEFLKHIHE != 0)
				{
					num ^= MFBEFLKHIHE.GetHashCode();
				}
				if (HFECNFHCGGM != 0)
				{
					num ^= HFECNFHCGGM.GetHashCode();
				}
				if (MPHEEEAHEIG != 0)
				{
					num ^= MPHEEEAHEIG.GetHashCode();
				}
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
						CIPEAMBIJIN = (IGGHENNPAGK)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
						MFBEFLKHIHE = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						MPHEEEAHEIG = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MDDDAAEBCDJ()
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
			public MDDDAAEBCDJ Clone()
			{
				return new MDDDAAEBCDJ(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MDDDAAEBCDJ(MDDDAAEBCDJ FAGMGGJEEDO)
				: this()
			{
				HLGMGGKIHHH = FAGMGGJEEDO.HLGMGGKIHHH;
				APJLOOIEFKI = FAGMGGJEEDO.APJLOOIEFKI;
				PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
				MMDHDEJJMBA = FAGMGGJEEDO.MMDHDEJJMBA;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MDDDAAEBCDJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.CIPEAMBIJIN != IGGHENNPAGK.None)
					{
						CIPEAMBIJIN = FAGMGGJEEDO.CIPEAMBIJIN;
					}
					if (FAGMGGJEEDO.MFBEFLKHIHE != 0)
					{
						MFBEFLKHIHE = FAGMGGJEEDO.MFBEFLKHIHE;
					}
					if (FAGMGGJEEDO.HFECNFHCGGM != 0)
					{
						HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
					}
					if (FAGMGGJEEDO.MPHEEEAHEIG != 0)
					{
						MPHEEEAHEIG = FAGMGGJEEDO.MPHEEEAHEIG;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MDDDAAEBCDJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (CIPEAMBIJIN != FAGMGGJEEDO.CIPEAMBIJIN)
				{
					return false;
				}
				if (MFBEFLKHIHE != FAGMGGJEEDO.MFBEFLKHIHE)
				{
					return false;
				}
				if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
				{
					return false;
				}
				if (MPHEEEAHEIG != FAGMGGJEEDO.MPHEEEAHEIG)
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (CIPEAMBIJIN != IGGHENNPAGK.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)CIPEAMBIJIN);
				}
				if (MFBEFLKHIHE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MFBEFLKHIHE);
				}
				if (HFECNFHCGGM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
				}
				if (MPHEEEAHEIG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MPHEEEAHEIG);
				}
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
		}

		public sealed class BHHOAIFIMDG : IMessage<BHHOAIFIMDG>, IMessage, IEquatable<BHHOAIFIMDG>, IDeepCloneable<BHHOAIFIMDG>, IBufferMessage
		{
			private static readonly MessageParser<BHHOAIFIMDG> MMNJJHHIGGP = new MessageParser<BHHOAIFIMDG>(() => new BHHOAIFIMDG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BBNEFFIGHID = 1;

			private uint BEHLCBFKKAP;

			public const int KHFKAOJDFDI = 2;

			private static readonly FieldCodec<MDDDAAEBCDJ> AJELFPHHKOE = FieldCodec.ForMessage(18u, MDDDAAEBCDJ.IDHIIDONIOL);

			private readonly RepeatedField<MDDDAAEBCDJ> ELFIHFLEFIC = new RepeatedField<MDDDAAEBCDJ>();

			public const int CNOONDEPPNG = 3;

			private static readonly MapField<uint, uint>.Codec IEMHKLLGNMG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

			private readonly MapField<uint, uint> HOBKGPGKDHG = new MapField<uint, uint>();

			public const int DMMHNGNLANP = 4;

			private bool DIEOLCNMKMK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BHHOAIFIMDG> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => KJGONKDLOBH.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint FLJIBJPOFDB
			{
				get
				{
					return BEHLCBFKKAP;
				}
				set
				{
					BEHLCBFKKAP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<MDDDAAEBCDJ> KDNNCALAFPA => ELFIHFLEFIC;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> ABBIAMLCMGM => HOBKGPGKDHG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool CICLOEKMCDE
			{
				get
				{
					return DIEOLCNMKMK;
				}
				set
				{
					DIEOLCNMKMK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (FLJIBJPOFDB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(FLJIBJPOFDB);
				}
				ELFIHFLEFIC.WriteTo(ref PIDKCNDGKEF, AJELFPHHKOE);
				HOBKGPGKDHG.WriteTo(ref PIDKCNDGKEF, IEMHKLLGNMG);
				if (CICLOEKMCDE)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteBool(CICLOEKMCDE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BHHOAIFIMDG(BHHOAIFIMDG FAGMGGJEEDO)
				: this()
			{
				BEHLCBFKKAP = FAGMGGJEEDO.BEHLCBFKKAP;
				ELFIHFLEFIC = FAGMGGJEEDO.ELFIHFLEFIC.Clone();
				HOBKGPGKDHG = FAGMGGJEEDO.HOBKGPGKDHG.Clone();
				DIEOLCNMKMK = FAGMGGJEEDO.DIEOLCNMKMK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (FLJIBJPOFDB != 0)
				{
					num ^= FLJIBJPOFDB.GetHashCode();
				}
				num ^= ELFIHFLEFIC.GetHashCode();
				num ^= ABBIAMLCMGM.GetHashCode();
				if (CICLOEKMCDE)
				{
					num ^= CICLOEKMCDE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(BHHOAIFIMDG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.FLJIBJPOFDB != 0)
					{
						FLJIBJPOFDB = FAGMGGJEEDO.FLJIBJPOFDB;
					}
					ELFIHFLEFIC.Add(FAGMGGJEEDO.ELFIHFLEFIC);
					HOBKGPGKDHG.Add(FAGMGGJEEDO.HOBKGPGKDHG);
					if (FAGMGGJEEDO.CICLOEKMCDE)
					{
						CICLOEKMCDE = FAGMGGJEEDO.CICLOEKMCDE;
					}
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
				return Equals(FAGMGGJEEDO as BHHOAIFIMDG);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (FLJIBJPOFDB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FLJIBJPOFDB);
				}
				num += ELFIHFLEFIC.CalculateSize(AJELFPHHKOE);
				num += HOBKGPGKDHG.CalculateSize(IEMHKLLGNMG);
				if (CICLOEKMCDE)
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
			public BHHOAIFIMDG()
			{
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
						FLJIBJPOFDB = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						ELFIHFLEFIC.AddEntriesFrom(ref NJLELAOLJLP, AJELFPHHKOE);
						break;
					case 26u:
						HOBKGPGKDHG.AddEntriesFrom(ref NJLELAOLJLP, IEMHKLLGNMG);
						break;
					case 32u:
						CICLOEKMCDE = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BHHOAIFIMDG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (FLJIBJPOFDB != FAGMGGJEEDO.FLJIBJPOFDB)
				{
					return false;
				}
				if (!ELFIHFLEFIC.Equals(FAGMGGJEEDO.ELFIHFLEFIC))
				{
					return false;
				}
				if (!ABBIAMLCMGM.Equals(FAGMGGJEEDO.ABBIAMLCMGM))
				{
					return false;
				}
				if (CICLOEKMCDE != FAGMGGJEEDO.CICLOEKMCDE)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BHHOAIFIMDG Clone()
			{
				return new BHHOAIFIMDG(this);
			}
		}

		public sealed class MAKMJJJEODF : IMessage<MAKMJJJEODF>, IMessage, IEquatable<MAKMJJJEODF>, IDeepCloneable<MAKMJJJEODF>, IBufferMessage
		{
			private static readonly MessageParser<MAKMJJJEODF> MMNJJHHIGGP = new MessageParser<MAKMJJJEODF>(() => new MAKMJJJEODF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OPFLGFINMOB = 1;

			private bool ACFLEDIEAEG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MAKMJJJEODF> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => KJGONKDLOBH.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool JKPOJKJHLAM
			{
				get
				{
					return ACFLEDIEAEG;
				}
				set
				{
					ACFLEDIEAEG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (JKPOJKJHLAM)
				{
					num += 2;
				}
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
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 8)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						JKPOJKJHLAM = NJLELAOLJLP.ReadBool();
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MAKMJJJEODF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.JKPOJKJHLAM)
					{
						JKPOJKJHLAM = FAGMGGJEEDO.JKPOJKJHLAM;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MAKMJJJEODF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (JKPOJKJHLAM != FAGMGGJEEDO.JKPOJKJHLAM)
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (JKPOJKJHLAM)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteBool(JKPOJKJHLAM);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MAKMJJJEODF Clone()
			{
				return new MAKMJJJEODF(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MAKMJJJEODF);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MAKMJJJEODF()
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
			public MAKMJJJEODF(MAKMJJJEODF FAGMGGJEEDO)
				: this()
			{
				ACFLEDIEAEG = FAGMGGJEEDO.ACFLEDIEAEG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (JKPOJKJHLAM)
				{
					num ^= JKPOJKJHLAM.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<KJGONKDLOBH> MMNJJHHIGGP = new MessageParser<KJGONKDLOBH>(() => new KJGONKDLOBH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EHNAKONEFOC = 2;

	private uint OKPBJOFNPLG;

	public const int DLJPHHIFAEM = 3;

	private uint CGDKPIPLKMF;

	public const int DJGNMKEIMEK = 4;

	private uint JIBHHIOHEJH;

	public const int CIHDJPOEAEL = 5;

	private bool MMBJGPEKMKG;

	public const int PANKHMOOLDF = 6;

	private bool BLCBEGMPCHA;

	public const int FKEALLLPKMK = 10;

	public const int OHOLFCGOONK = 11;

	public const int LKPBJFDBGIJ = 12;

	public const int JKNGKMLHHJC = 13;

	public const int CHGAPDBIDNJ = 14;

	private object PNAEENDMOFE;

	private BCAPIPLDNGD CEBLGFIIJEF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KJGONKDLOBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(31);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMLLHNECHED
	{
		get
		{
			return OKPBJOFNPLG;
		}
		set
		{
			OKPBJOFNPLG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IHAAMANEKNM
	{
		get
		{
			return CGDKPIPLKMF;
		}
		set
		{
			CGDKPIPLKMF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BLDJLHNKEBF
	{
		get
		{
			return JIBHHIOHEJH;
		}
		set
		{
			JIBHHIOHEJH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool CHBHOPHEGHL
	{
		get
		{
			return MMBJGPEKMKG;
		}
		set
		{
			MMBJGPEKMKG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GKEMKIKHKPO
	{
		get
		{
			return BLCBEGMPCHA;
		}
		set
		{
			BLCBEGMPCHA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DAMLBNLCDNF.BHHOAIFIMDG FLJMCLFIJNB
	{
		get
		{
			if (CEBLGFIIJEF != BCAPIPLDNGD.Shop)
			{
				return null;
			}
			return (DAMLBNLCDNF.BHHOAIFIMDG)PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
			CEBLGFIIJEF = ((value != null) ? BCAPIPLDNGD.Shop : BCAPIPLDNGD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOINEEFKECC.OIAGIPBPLIG.ECLPPLPPJOG OHJLIBEIHJH
	{
		get
		{
			if (CEBLGFIIJEF != BCAPIPLDNGD.BattleInfo)
			{
				return null;
			}
			return (JOINEEFKECC.OIAGIPBPLIG.ECLPPLPPJOG)PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
			CEBLGFIIJEF = ((value != null) ? BCAPIPLDNGD.BattleInfo : BCAPIPLDNGD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DAMLBNLCDNF.MAKMJJJEODF NNLNCDFHMCM
	{
		get
		{
			if (CEBLGFIIJEF != BCAPIPLDNGD.Guns)
			{
				return null;
			}
			return (DAMLBNLCDNF.MAKMJJJEODF)PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
			CEBLGFIIJEF = ((value != null) ? BCAPIPLDNGD.Guns : BCAPIPLDNGD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOINEEFKECC.OIAGIPBPLIG.DEIAMEIKGLH GJPPMAPDKKF
	{
		get
		{
			if (CEBLGFIIJEF != BCAPIPLDNGD.EventInfo)
			{
				return null;
			}
			return (JOINEEFKECC.OIAGIPBPLIG.DEIAMEIKGLH)PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
			CEBLGFIIJEF = ((value != null) ? BCAPIPLDNGD.EventInfo : BCAPIPLDNGD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN CKAMNIGDBJH
	{
		get
		{
			if (CEBLGFIIJEF != BCAPIPLDNGD.Upgrade)
			{
				return null;
			}
			return (JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN)PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
			CEBLGFIIJEF = ((value != null) ? BCAPIPLDNGD.Upgrade : BCAPIPLDNGD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BCAPIPLDNGD NMECDGCELDA => CEBLGFIIJEF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMLLHNECHED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMLLHNECHED);
		}
		if (IHAAMANEKNM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IHAAMANEKNM);
		}
		if (BLDJLHNKEBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BLDJLHNKEBF);
		}
		if (CHBHOPHEGHL)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(CHBHOPHEGHL);
		}
		if (GKEMKIKHKPO)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(GKEMKIKHKPO);
		}
		if (CEBLGFIIJEF == BCAPIPLDNGD.Shop)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(FLJMCLFIJNB);
		}
		if (CEBLGFIIJEF == BCAPIPLDNGD.BattleInfo)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(OHJLIBEIHJH);
		}
		if (CEBLGFIIJEF == BCAPIPLDNGD.Guns)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(NNLNCDFHMCM);
		}
		if (CEBLGFIIJEF == BCAPIPLDNGD.EventInfo)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(GJPPMAPDKKF);
		}
		if (CEBLGFIIJEF == BCAPIPLDNGD.Upgrade)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(CKAMNIGDBJH);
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
		if (OMLLHNECHED != 0)
		{
			num ^= OMLLHNECHED.GetHashCode();
		}
		if (IHAAMANEKNM != 0)
		{
			num ^= IHAAMANEKNM.GetHashCode();
		}
		if (BLDJLHNKEBF != 0)
		{
			num ^= BLDJLHNKEBF.GetHashCode();
		}
		if (CHBHOPHEGHL)
		{
			num ^= CHBHOPHEGHL.GetHashCode();
		}
		if (GKEMKIKHKPO)
		{
			num ^= GKEMKIKHKPO.GetHashCode();
		}
		if (CEBLGFIIJEF == BCAPIPLDNGD.Shop)
		{
			num ^= FLJMCLFIJNB.GetHashCode();
		}
		if (CEBLGFIIJEF == BCAPIPLDNGD.BattleInfo)
		{
			num ^= OHJLIBEIHJH.GetHashCode();
		}
		if (CEBLGFIIJEF == BCAPIPLDNGD.Guns)
		{
			num ^= NNLNCDFHMCM.GetHashCode();
		}
		if (CEBLGFIIJEF == BCAPIPLDNGD.EventInfo)
		{
			num ^= GJPPMAPDKKF.GetHashCode();
		}
		if (CEBLGFIIJEF == BCAPIPLDNGD.Upgrade)
		{
			num ^= CKAMNIGDBJH.GetHashCode();
		}
		num ^= (int)CEBLGFIIJEF;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KJGONKDLOBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMLLHNECHED != FAGMGGJEEDO.OMLLHNECHED)
		{
			return false;
		}
		if (IHAAMANEKNM != FAGMGGJEEDO.IHAAMANEKNM)
		{
			return false;
		}
		if (BLDJLHNKEBF != FAGMGGJEEDO.BLDJLHNKEBF)
		{
			return false;
		}
		if (CHBHOPHEGHL != FAGMGGJEEDO.CHBHOPHEGHL)
		{
			return false;
		}
		if (GKEMKIKHKPO != FAGMGGJEEDO.GKEMKIKHKPO)
		{
			return false;
		}
		if (!object.Equals(FLJMCLFIJNB, FAGMGGJEEDO.FLJMCLFIJNB))
		{
			return false;
		}
		if (!object.Equals(OHJLIBEIHJH, FAGMGGJEEDO.OHJLIBEIHJH))
		{
			return false;
		}
		if (!object.Equals(NNLNCDFHMCM, FAGMGGJEEDO.NNLNCDFHMCM))
		{
			return false;
		}
		if (!object.Equals(GJPPMAPDKKF, FAGMGGJEEDO.GJPPMAPDKKF))
		{
			return false;
		}
		if (!object.Equals(CKAMNIGDBJH, FAGMGGJEEDO.CKAMNIGDBJH))
		{
			return false;
		}
		if (NMECDGCELDA != FAGMGGJEEDO.NMECDGCELDA)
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
		if (OMLLHNECHED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMLLHNECHED);
		}
		if (IHAAMANEKNM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHAAMANEKNM);
		}
		if (BLDJLHNKEBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLDJLHNKEBF);
		}
		if (CHBHOPHEGHL)
		{
			num += 2;
		}
		if (GKEMKIKHKPO)
		{
			num += 2;
		}
		if (CEBLGFIIJEF == BCAPIPLDNGD.Shop)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FLJMCLFIJNB);
		}
		if (CEBLGFIIJEF == BCAPIPLDNGD.BattleInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OHJLIBEIHJH);
		}
		if (CEBLGFIIJEF == BCAPIPLDNGD.Guns)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NNLNCDFHMCM);
		}
		if (CEBLGFIIJEF == BCAPIPLDNGD.EventInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GJPPMAPDKKF);
		}
		if (CEBLGFIIJEF == BCAPIPLDNGD.Upgrade)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CKAMNIGDBJH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			case 16u:
				OMLLHNECHED = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IHAAMANEKNM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BLDJLHNKEBF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				CHBHOPHEGHL = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				GKEMKIKHKPO = NJLELAOLJLP.ReadBool();
				break;
			case 82u:
			{
				DAMLBNLCDNF.BHHOAIFIMDG bHHOAIFIMDG = new DAMLBNLCDNF.BHHOAIFIMDG();
				if (CEBLGFIIJEF == BCAPIPLDNGD.Shop)
				{
					bHHOAIFIMDG.MergeFrom(FLJMCLFIJNB);
				}
				NJLELAOLJLP.ReadMessage(bHHOAIFIMDG);
				FLJMCLFIJNB = bHHOAIFIMDG;
				break;
			}
			case 90u:
			{
				JOINEEFKECC.OIAGIPBPLIG.ECLPPLPPJOG eCLPPLPPJOG = new JOINEEFKECC.OIAGIPBPLIG.ECLPPLPPJOG();
				if (CEBLGFIIJEF == BCAPIPLDNGD.BattleInfo)
				{
					eCLPPLPPJOG.MergeFrom(OHJLIBEIHJH);
				}
				NJLELAOLJLP.ReadMessage(eCLPPLPPJOG);
				OHJLIBEIHJH = eCLPPLPPJOG;
				break;
			}
			case 98u:
			{
				DAMLBNLCDNF.MAKMJJJEODF mAKMJJJEODF = new DAMLBNLCDNF.MAKMJJJEODF();
				if (CEBLGFIIJEF == BCAPIPLDNGD.Guns)
				{
					mAKMJJJEODF.MergeFrom(NNLNCDFHMCM);
				}
				NJLELAOLJLP.ReadMessage(mAKMJJJEODF);
				NNLNCDFHMCM = mAKMJJJEODF;
				break;
			}
			case 106u:
			{
				JOINEEFKECC.OIAGIPBPLIG.DEIAMEIKGLH dEIAMEIKGLH = new JOINEEFKECC.OIAGIPBPLIG.DEIAMEIKGLH();
				if (CEBLGFIIJEF == BCAPIPLDNGD.EventInfo)
				{
					dEIAMEIKGLH.MergeFrom(GJPPMAPDKKF);
				}
				NJLELAOLJLP.ReadMessage(dEIAMEIKGLH);
				GJPPMAPDKKF = dEIAMEIKGLH;
				break;
			}
			case 114u:
			{
				JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN dGGHMPGCPKN = new JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN();
				if (CEBLGFIIJEF == BCAPIPLDNGD.Upgrade)
				{
					dGGHMPGCPKN.MergeFrom(CKAMNIGDBJH);
				}
				NJLELAOLJLP.ReadMessage(dGGHMPGCPKN);
				CKAMNIGDBJH = dGGHMPGCPKN;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KJGONKDLOBH()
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
	public KJGONKDLOBH(KJGONKDLOBH FAGMGGJEEDO)
		: this()
	{
		OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG;
		CGDKPIPLKMF = FAGMGGJEEDO.CGDKPIPLKMF;
		JIBHHIOHEJH = FAGMGGJEEDO.JIBHHIOHEJH;
		MMBJGPEKMKG = FAGMGGJEEDO.MMBJGPEKMKG;
		BLCBEGMPCHA = FAGMGGJEEDO.BLCBEGMPCHA;
		switch (FAGMGGJEEDO.NMECDGCELDA)
		{
		case BCAPIPLDNGD.Shop:
			FLJMCLFIJNB = FAGMGGJEEDO.FLJMCLFIJNB.Clone();
			break;
		case BCAPIPLDNGD.BattleInfo:
			OHJLIBEIHJH = FAGMGGJEEDO.OHJLIBEIHJH.Clone();
			break;
		case BCAPIPLDNGD.Guns:
			NNLNCDFHMCM = FAGMGGJEEDO.NNLNCDFHMCM.Clone();
			break;
		case BCAPIPLDNGD.EventInfo:
			GJPPMAPDKKF = FAGMGGJEEDO.GJPPMAPDKKF.Clone();
			break;
		case BCAPIPLDNGD.Upgrade:
			CKAMNIGDBJH = FAGMGGJEEDO.CKAMNIGDBJH.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KJGONKDLOBH Clone()
	{
		return new KJGONKDLOBH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJGONKDLOBH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KJGONKDLOBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OMLLHNECHED != 0)
		{
			OMLLHNECHED = FAGMGGJEEDO.OMLLHNECHED;
		}
		if (FAGMGGJEEDO.IHAAMANEKNM != 0)
		{
			IHAAMANEKNM = FAGMGGJEEDO.IHAAMANEKNM;
		}
		if (FAGMGGJEEDO.BLDJLHNKEBF != 0)
		{
			BLDJLHNKEBF = FAGMGGJEEDO.BLDJLHNKEBF;
		}
		if (FAGMGGJEEDO.CHBHOPHEGHL)
		{
			CHBHOPHEGHL = FAGMGGJEEDO.CHBHOPHEGHL;
		}
		if (FAGMGGJEEDO.GKEMKIKHKPO)
		{
			GKEMKIKHKPO = FAGMGGJEEDO.GKEMKIKHKPO;
		}
		switch (FAGMGGJEEDO.NMECDGCELDA)
		{
		case BCAPIPLDNGD.Shop:
			if (FLJMCLFIJNB == null)
			{
				FLJMCLFIJNB = new DAMLBNLCDNF.BHHOAIFIMDG();
			}
			FLJMCLFIJNB.MergeFrom(FAGMGGJEEDO.FLJMCLFIJNB);
			break;
		case BCAPIPLDNGD.BattleInfo:
			if (OHJLIBEIHJH == null)
			{
				OHJLIBEIHJH = new JOINEEFKECC.OIAGIPBPLIG.ECLPPLPPJOG();
			}
			OHJLIBEIHJH.MergeFrom(FAGMGGJEEDO.OHJLIBEIHJH);
			break;
		case BCAPIPLDNGD.Guns:
			if (NNLNCDFHMCM == null)
			{
				NNLNCDFHMCM = new DAMLBNLCDNF.MAKMJJJEODF();
			}
			NNLNCDFHMCM.MergeFrom(FAGMGGJEEDO.NNLNCDFHMCM);
			break;
		case BCAPIPLDNGD.EventInfo:
			if (GJPPMAPDKKF == null)
			{
				GJPPMAPDKKF = new JOINEEFKECC.OIAGIPBPLIG.DEIAMEIKGLH();
			}
			GJPPMAPDKKF.MergeFrom(FAGMGGJEEDO.GJPPMAPDKKF);
			break;
		case BCAPIPLDNGD.Upgrade:
			if (CKAMNIGDBJH == null)
			{
				CKAMNIGDBJH = new JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN();
			}
			CKAMNIGDBJH.MergeFrom(FAGMGGJEEDO.CKAMNIGDBJH);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void FIBFCHJMAOJ()
	{
		CEBLGFIIJEF = BCAPIPLDNGD.None;
		PNAEENDMOFE = null;
	}
}
