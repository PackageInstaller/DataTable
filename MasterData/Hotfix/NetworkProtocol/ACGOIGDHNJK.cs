using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ACGOIGDHNJK : IMessage<ACGOIGDHNJK>, IMessage, IEquatable<ACGOIGDHNJK>, IDeepCloneable<ACGOIGDHNJK>, IBufferMessage
{
	public enum MMEBNFJJJIK
	{
		None = 0,
		MonsterChange = 5,
		TeamChange = 6
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class KLCKCFDIJOG
	{
		public enum DKMAJFPPDKH
		{
			[OriginalName("HPChange")]
			Hpchange,
			[OriginalName("ShieldChange")]
			ShieldChange
		}

		public enum DKGEHAMFJBD
		{
			[OriginalName("Teammate")]
			Teammate,
			[OriginalName("Monster")]
			Monster
		}

		public sealed class IKEGDFAILKE : IMessage<IKEGDFAILKE>, IMessage, IEquatable<IKEGDFAILKE>, IDeepCloneable<IKEGDFAILKE>, IBufferMessage
		{
			private static readonly MessageParser<IKEGDFAILKE> MMNJJHHIGGP = new MessageParser<IKEGDFAILKE>(() => new IKEGDFAILKE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private ulong NAJBBPEDLOM;

			public const int NKPBEELGDOC = 3;

			private uint DLMAGDAGBEE;

			public const int JGOICMCDHMI = 4;

			private uint BJCPCBAENBL;

			public const int JNLMBFCNNLI = 5;

			private int IEJINBIPDOP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IKEGDFAILKE> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => ACGOIGDHNJK.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong BJHIGAPDGBP
			{
				get
				{
					return NAJBBPEDLOM;
				}
				set
				{
					NAJBBPEDLOM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint GJFKAOAFPGN
			{
				get
				{
					return DLMAGDAGBEE;
				}
				set
				{
					DLMAGDAGBEE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint IHKLFBDIPGC
			{
				get
				{
					return BJCPCBAENBL;
				}
				set
				{
					BJCPCBAENBL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int FLPJGEBEKOJ
			{
				get
				{
					return IEJINBIPDOP;
				}
				set
				{
					IEJINBIPDOP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(IKEGDFAILKE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
				{
					return false;
				}
				if (GJFKAOAFPGN != FAGMGGJEEDO.GJFKAOAFPGN)
				{
					return false;
				}
				if (IHKLFBDIPGC != FAGMGGJEEDO.IHKLFBDIPGC)
				{
					return false;
				}
				if (FLPJGEBEKOJ != FAGMGGJEEDO.FLPJGEBEKOJ)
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
			public IKEGDFAILKE Clone()
			{
				return new IKEGDFAILKE(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IKEGDFAILKE(IKEGDFAILKE FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				DLMAGDAGBEE = FAGMGGJEEDO.DLMAGDAGBEE;
				BJCPCBAENBL = FAGMGGJEEDO.BJCPCBAENBL;
				IEJINBIPDOP = FAGMGGJEEDO.IEJINBIPDOP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0L)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (GJFKAOAFPGN != 0)
				{
					num ^= GJFKAOAFPGN.GetHashCode();
				}
				if (IHKLFBDIPGC != 0)
				{
					num ^= IHKLFBDIPGC.GetHashCode();
				}
				if (FLPJGEBEKOJ != 0)
				{
					num ^= FLPJGEBEKOJ.GetHashCode();
				}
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
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
				}
				if (GJFKAOAFPGN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(GJFKAOAFPGN);
				}
				if (IHKLFBDIPGC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(IHKLFBDIPGC);
				}
				if (FLPJGEBEKOJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteInt32(FLPJGEBEKOJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(IKEGDFAILKE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.GJFKAOAFPGN != 0)
					{
						GJFKAOAFPGN = FAGMGGJEEDO.GJFKAOAFPGN;
					}
					if (FAGMGGJEEDO.IHKLFBDIPGC != 0)
					{
						IHKLFBDIPGC = FAGMGGJEEDO.IHKLFBDIPGC;
					}
					if (FAGMGGJEEDO.FLPJGEBEKOJ != 0)
					{
						FLPJGEBEKOJ = FAGMGGJEEDO.FLPJGEBEKOJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IKEGDFAILKE()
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
				}
				if (GJFKAOAFPGN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GJFKAOAFPGN);
				}
				if (IHKLFBDIPGC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IHKLFBDIPGC);
				}
				if (FLPJGEBEKOJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(FLPJGEBEKOJ);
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
						break;
					case 24u:
						GJFKAOAFPGN = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						IHKLFBDIPGC = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						FLPJGEBEKOJ = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IKEGDFAILKE);
			}
		}

		public sealed class FGIEJIFIJHE : IMessage<FGIEJIFIJHE>, IMessage, IEquatable<FGIEJIFIJHE>, IDeepCloneable<FGIEJIFIJHE>, IBufferMessage
		{
			private static readonly MessageParser<FGIEJIFIJHE> MMNJJHHIGGP = new MessageParser<FGIEJIFIJHE>(() => new FGIEJIFIJHE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int HKLELLBJJIJ = 1;

			private static readonly FieldCodec<IKEGDFAILKE> JDJGGNINDMF = FieldCodec.ForMessage(10u, IKEGDFAILKE.IDHIIDONIOL);

			private readonly RepeatedField<IKEGDFAILKE> EFNPLDPDBEL = new RepeatedField<IKEGDFAILKE>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FGIEJIFIJHE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => ACGOIGDHNJK.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<IKEGDFAILKE> OPPJLAANDMD => EFNPLDPDBEL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FGIEJIFIJHE);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FGIEJIFIJHE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!EFNPLDPDBEL.Equals(FAGMGGJEEDO.EFNPLDPDBEL))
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
				num ^= EFNPLDPDBEL.GetHashCode();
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
				EFNPLDPDBEL.WriteTo(ref PIDKCNDGKEF, JDJGGNINDMF);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FGIEJIFIJHE(FGIEJIFIJHE FAGMGGJEEDO)
				: this()
			{
				EFNPLDPDBEL = FAGMGGJEEDO.EFNPLDPDBEL.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FGIEJIFIJHE Clone()
			{
				return new FGIEJIFIJHE(this);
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
						EFNPLDPDBEL.AddEntriesFrom(ref NJLELAOLJLP, JDJGGNINDMF);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += EFNPLDPDBEL.CalculateSize(JDJGGNINDMF);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FGIEJIFIJHE()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FGIEJIFIJHE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					EFNPLDPDBEL.Add(FAGMGGJEEDO.EFNPLDPDBEL);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}

		public sealed class NAJMFIFNPAB : IMessage<NAJMFIFNPAB>, IMessage, IEquatable<NAJMFIFNPAB>, IDeepCloneable<NAJMFIFNPAB>, IBufferMessage
		{
			private static readonly MessageParser<NAJMFIFNPAB> MMNJJHHIGGP = new MessageParser<NAJMFIFNPAB>(() => new NAJMFIFNPAB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private ulong NAJBBPEDLOM;

			public const int OPGLOHMMIII = 2;

			private DKMAJFPPDKH PCOKJCMEKPM;

			public const int NKPBEELGDOC = 3;

			private uint DLMAGDAGBEE;

			public const int JGOICMCDHMI = 4;

			private uint BJCPCBAENBL;

			public const int MMCABONCJLH = 5;

			private DKGEHAMFJBD LCFNDCBLCGL;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<NAJMFIFNPAB> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => ACGOIGDHNJK.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ulong BJHIGAPDGBP
			{
				get
				{
					return NAJBBPEDLOM;
				}
				set
				{
					NAJBBPEDLOM = value;
				}
			}

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DKMAJFPPDKH BDECDKOIEJO
			{
				get
				{
					return PCOKJCMEKPM;
				}
				set
				{
					PCOKJCMEKPM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint GJFKAOAFPGN
			{
				get
				{
					return DLMAGDAGBEE;
				}
				set
				{
					DLMAGDAGBEE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint IHKLFBDIPGC
			{
				get
				{
					return BJCPCBAENBL;
				}
				set
				{
					BJCPCBAENBL = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			[Obsolete]
			public DKGEHAMFJBD GPKFJNBHPEA
			{
				get
				{
					return LCFNDCBLCGL;
				}
				set
				{
					LCFNDCBLCGL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
				}
				if (BDECDKOIEJO != DKMAJFPPDKH.Hpchange)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteEnum((int)BDECDKOIEJO);
				}
				if (GJFKAOAFPGN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(GJFKAOAFPGN);
				}
				if (IHKLFBDIPGC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(IHKLFBDIPGC);
				}
				if (GPKFJNBHPEA != DKGEHAMFJBD.Teammate)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteEnum((int)GPKFJNBHPEA);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NAJMFIFNPAB Clone()
			{
				return new NAJMFIFNPAB(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NAJMFIFNPAB);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NAJMFIFNPAB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
				{
					return false;
				}
				if (BDECDKOIEJO != FAGMGGJEEDO.BDECDKOIEJO)
				{
					return false;
				}
				if (GJFKAOAFPGN != FAGMGGJEEDO.GJFKAOAFPGN)
				{
					return false;
				}
				if (IHKLFBDIPGC != FAGMGGJEEDO.IHKLFBDIPGC)
				{
					return false;
				}
				if (GPKFJNBHPEA != FAGMGGJEEDO.GPKFJNBHPEA)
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
				if (BJHIGAPDGBP != 0L)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (BDECDKOIEJO != DKMAJFPPDKH.Hpchange)
				{
					num ^= BDECDKOIEJO.GetHashCode();
				}
				if (GJFKAOAFPGN != 0)
				{
					num ^= GJFKAOAFPGN.GetHashCode();
				}
				if (IHKLFBDIPGC != 0)
				{
					num ^= IHKLFBDIPGC.GetHashCode();
				}
				if (GPKFJNBHPEA != DKGEHAMFJBD.Teammate)
				{
					num ^= GPKFJNBHPEA.GetHashCode();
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
					case 8u:
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
						break;
					case 16u:
						BDECDKOIEJO = (DKMAJFPPDKH)NJLELAOLJLP.ReadEnum();
						break;
					case 24u:
						GJFKAOAFPGN = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						IHKLFBDIPGC = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						GPKFJNBHPEA = (DKGEHAMFJBD)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
				}
				if (BDECDKOIEJO != DKMAJFPPDKH.Hpchange)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)BDECDKOIEJO);
				}
				if (GJFKAOAFPGN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GJFKAOAFPGN);
				}
				if (IHKLFBDIPGC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IHKLFBDIPGC);
				}
				if (GPKFJNBHPEA != DKGEHAMFJBD.Teammate)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)GPKFJNBHPEA);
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
			public NAJMFIFNPAB(NAJMFIFNPAB FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				PCOKJCMEKPM = FAGMGGJEEDO.PCOKJCMEKPM;
				DLMAGDAGBEE = FAGMGGJEEDO.DLMAGDAGBEE;
				BJCPCBAENBL = FAGMGGJEEDO.BJCPCBAENBL;
				LCFNDCBLCGL = FAGMGGJEEDO.LCFNDCBLCGL;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(NAJMFIFNPAB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.BDECDKOIEJO != DKMAJFPPDKH.Hpchange)
					{
						BDECDKOIEJO = FAGMGGJEEDO.BDECDKOIEJO;
					}
					if (FAGMGGJEEDO.GJFKAOAFPGN != 0)
					{
						GJFKAOAFPGN = FAGMGGJEEDO.GJFKAOAFPGN;
					}
					if (FAGMGGJEEDO.IHKLFBDIPGC != 0)
					{
						IHKLFBDIPGC = FAGMGGJEEDO.IHKLFBDIPGC;
					}
					if (FAGMGGJEEDO.GPKFJNBHPEA != DKGEHAMFJBD.Teammate)
					{
						GPKFJNBHPEA = FAGMGGJEEDO.GPKFJNBHPEA;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NAJMFIFNPAB()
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}
	}

	private static readonly MessageParser<ACGOIGDHNJK> MMNJJHHIGGP = new MessageParser<ACGOIGDHNJK>(() => new ACGOIGDHNJK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FACIPGPJABM = 1;

	private static readonly FieldCodec<KLCKCFDIJOG.NAJMFIFNPAB> IFMLICHIELC = FieldCodec.ForMessage(10u, KLCKCFDIJOG.NAJMFIFNPAB.IDHIIDONIOL);

	private readonly RepeatedField<KLCKCFDIJOG.NAJMFIFNPAB> CHEKJLJNODP = new RepeatedField<KLCKCFDIJOG.NAJMFIFNPAB>();

	public const int OPGLOHMMIII = 2;

	private KLCKCFDIJOG.DKMAJFPPDKH PCOKJCMEKPM;

	public const int MMCABONCJLH = 3;

	private KLCKCFDIJOG.DKGEHAMFJBD LCFNDCBLCGL;

	public const int FLIIHDGHEPH = 4;

	private bool GOGAFLLMFEL;

	public const int EONKBAFAIEL = 5;

	public const int AJIOEPIFNGH = 6;

	private object ADCPJPLDBEE;

	private MMEBNFJJJIK FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ACGOIGDHNJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public RepeatedField<KLCKCFDIJOG.NAJMFIFNPAB> KIOODIGHIOJ => CHEKJLJNODP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLCKCFDIJOG.DKMAJFPPDKH BDECDKOIEJO
	{
		get
		{
			return PCOKJCMEKPM;
		}
		set
		{
			PCOKJCMEKPM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public KLCKCFDIJOG.DKGEHAMFJBD GPKFJNBHPEA
	{
		get
		{
			return LCFNDCBLCGL;
		}
		set
		{
			LCFNDCBLCGL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BHIMGAHAANM
	{
		get
		{
			return GOGAFLLMFEL;
		}
		set
		{
			GOGAFLLMFEL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KLCKCFDIJOG.IKEGDFAILKE CBCBLPPEIJP
	{
		get
		{
			if (FMJKOJJGBMA != MMEBNFJJJIK.MonsterChange)
			{
				return null;
			}
			return (KLCKCFDIJOG.IKEGDFAILKE)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? MMEBNFJJJIK.MonsterChange : MMEBNFJJJIK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KLCKCFDIJOG.FGIEJIFIJHE HMBCPMDKMKB
	{
		get
		{
			if (FMJKOJJGBMA != MMEBNFJJJIK.TeamChange)
			{
				return null;
			}
			return (KLCKCFDIJOG.FGIEJIFIJHE)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? MMEBNFJJJIK.TeamChange : MMEBNFJJJIK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMEBNFJJJIK OCBKOKIHDOB => FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = MMEBNFJJJIK.None;
		ADCPJPLDBEE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ACGOIGDHNJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		CHEKJLJNODP.Add(FAGMGGJEEDO.CHEKJLJNODP);
		if (FAGMGGJEEDO.BDECDKOIEJO != KLCKCFDIJOG.DKMAJFPPDKH.Hpchange)
		{
			BDECDKOIEJO = FAGMGGJEEDO.BDECDKOIEJO;
		}
		if (FAGMGGJEEDO.GPKFJNBHPEA != KLCKCFDIJOG.DKGEHAMFJBD.Teammate)
		{
			GPKFJNBHPEA = FAGMGGJEEDO.GPKFJNBHPEA;
		}
		if (FAGMGGJEEDO.BHIMGAHAANM)
		{
			BHIMGAHAANM = FAGMGGJEEDO.BHIMGAHAANM;
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case MMEBNFJJJIK.MonsterChange:
			if (CBCBLPPEIJP == null)
			{
				CBCBLPPEIJP = new KLCKCFDIJOG.IKEGDFAILKE();
			}
			CBCBLPPEIJP.MergeFrom(FAGMGGJEEDO.CBCBLPPEIJP);
			break;
		case MMEBNFJJJIK.TeamChange:
			if (HMBCPMDKMKB == null)
			{
				HMBCPMDKMKB = new KLCKCFDIJOG.FGIEJIFIJHE();
			}
			HMBCPMDKMKB.MergeFrom(FAGMGGJEEDO.HMBCPMDKMKB);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ACGOIGDHNJK(ACGOIGDHNJK FAGMGGJEEDO)
		: this()
	{
		CHEKJLJNODP = FAGMGGJEEDO.CHEKJLJNODP.Clone();
		PCOKJCMEKPM = FAGMGGJEEDO.PCOKJCMEKPM;
		LCFNDCBLCGL = FAGMGGJEEDO.LCFNDCBLCGL;
		GOGAFLLMFEL = FAGMGGJEEDO.GOGAFLLMFEL;
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case MMEBNFJJJIK.MonsterChange:
			CBCBLPPEIJP = FAGMGGJEEDO.CBCBLPPEIJP.Clone();
			break;
		case MMEBNFJJJIK.TeamChange:
			HMBCPMDKMKB = FAGMGGJEEDO.HMBCPMDKMKB.Clone();
			break;
		}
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CHEKJLJNODP.GetHashCode();
		if (BDECDKOIEJO != KLCKCFDIJOG.DKMAJFPPDKH.Hpchange)
		{
			num ^= BDECDKOIEJO.GetHashCode();
		}
		if (GPKFJNBHPEA != KLCKCFDIJOG.DKGEHAMFJBD.Teammate)
		{
			num ^= GPKFJNBHPEA.GetHashCode();
		}
		if (BHIMGAHAANM)
		{
			num ^= BHIMGAHAANM.GetHashCode();
		}
		if (FMJKOJJGBMA == MMEBNFJJJIK.MonsterChange)
		{
			num ^= CBCBLPPEIJP.GetHashCode();
		}
		if (FMJKOJJGBMA == MMEBNFJJJIK.TeamChange)
		{
			num ^= HMBCPMDKMKB.GetHashCode();
		}
		num ^= (int)FMJKOJJGBMA;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ACGOIGDHNJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CHEKJLJNODP.Equals(FAGMGGJEEDO.CHEKJLJNODP))
		{
			return false;
		}
		if (BDECDKOIEJO != FAGMGGJEEDO.BDECDKOIEJO)
		{
			return false;
		}
		if (GPKFJNBHPEA != FAGMGGJEEDO.GPKFJNBHPEA)
		{
			return false;
		}
		if (BHIMGAHAANM != FAGMGGJEEDO.BHIMGAHAANM)
		{
			return false;
		}
		if (!object.Equals(CBCBLPPEIJP, FAGMGGJEEDO.CBCBLPPEIJP))
		{
			return false;
		}
		if (!object.Equals(HMBCPMDKMKB, FAGMGGJEEDO.HMBCPMDKMKB))
		{
			return false;
		}
		if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ACGOIGDHNJK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CHEKJLJNODP.WriteTo(ref PIDKCNDGKEF, IFMLICHIELC);
		if (BDECDKOIEJO != KLCKCFDIJOG.DKMAJFPPDKH.Hpchange)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)BDECDKOIEJO);
		}
		if (GPKFJNBHPEA != KLCKCFDIJOG.DKGEHAMFJBD.Teammate)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)GPKFJNBHPEA);
		}
		if (BHIMGAHAANM)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(BHIMGAHAANM);
		}
		if (FMJKOJJGBMA == MMEBNFJJJIK.MonsterChange)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(CBCBLPPEIJP);
		}
		if (FMJKOJJGBMA == MMEBNFJJJIK.TeamChange)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(HMBCPMDKMKB);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += CHEKJLJNODP.CalculateSize(IFMLICHIELC);
		if (BDECDKOIEJO != KLCKCFDIJOG.DKMAJFPPDKH.Hpchange)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BDECDKOIEJO);
		}
		if (GPKFJNBHPEA != KLCKCFDIJOG.DKGEHAMFJBD.Teammate)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GPKFJNBHPEA);
		}
		if (BHIMGAHAANM)
		{
			num += 2;
		}
		if (FMJKOJJGBMA == MMEBNFJJJIK.MonsterChange)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBCBLPPEIJP);
		}
		if (FMJKOJJGBMA == MMEBNFJJJIK.TeamChange)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HMBCPMDKMKB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ACGOIGDHNJK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ACGOIGDHNJK Clone()
	{
		return new ACGOIGDHNJK(this);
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
				CHEKJLJNODP.AddEntriesFrom(ref NJLELAOLJLP, IFMLICHIELC);
				break;
			case 16u:
				BDECDKOIEJO = (KLCKCFDIJOG.DKMAJFPPDKH)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				GPKFJNBHPEA = (KLCKCFDIJOG.DKGEHAMFJBD)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				BHIMGAHAANM = NJLELAOLJLP.ReadBool();
				break;
			case 42u:
			{
				KLCKCFDIJOG.IKEGDFAILKE iKEGDFAILKE = new KLCKCFDIJOG.IKEGDFAILKE();
				if (FMJKOJJGBMA == MMEBNFJJJIK.MonsterChange)
				{
					iKEGDFAILKE.MergeFrom(CBCBLPPEIJP);
				}
				NJLELAOLJLP.ReadMessage(iKEGDFAILKE);
				CBCBLPPEIJP = iKEGDFAILKE;
				break;
			}
			case 50u:
			{
				KLCKCFDIJOG.FGIEJIFIJHE fGIEJIFIJHE = new KLCKCFDIJOG.FGIEJIFIJHE();
				if (FMJKOJJGBMA == MMEBNFJJJIK.TeamChange)
				{
					fGIEJIFIJHE.MergeFrom(HMBCPMDKMKB);
				}
				NJLELAOLJLP.ReadMessage(fGIEJIFIJHE);
				HMBCPMDKMKB = fGIEJIFIJHE;
				break;
			}
			}
		}
	}
}
