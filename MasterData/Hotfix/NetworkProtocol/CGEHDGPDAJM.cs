using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class CGEHDGPDAJM : IMessage<CGEHDGPDAJM>, IMessage, IEquatable<CGEHDGPDAJM>, IDeepCloneable<CGEHDGPDAJM>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class AKDKBEHIJCJ
	{
		public sealed class LMOEIBMIDHC : IMessage<LMOEIBMIDHC>, IMessage, IEquatable<LMOEIBMIDHC>, IDeepCloneable<LMOEIBMIDHC>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class NLCNMHNMGBD
			{
				public enum OEGEDEAFLCK
				{
					[OriginalName("Monster")]
					Monster,
					[OriginalName("Supply")]
					Supply,
					[OriginalName("Random")]
					Random
				}
			}

			private static readonly MessageParser<LMOEIBMIDHC> MMNJJHHIGGP = new MessageParser<LMOEIBMIDHC>(() => new LMOEIBMIDHC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int FCMIEJILPMD = 1;

			private int AHIAJJIIBKE;

			public const int CJLBGGKGLIL = 2;

			private int AAEGKMMIFPH;

			public const int OAGMJJIGLHF = 3;

			private uint EMPOALIKOMG;

			public const int EGNOBEGKKJO = 4;

			private NLCNMHNMGBD.OEGEDEAFLCK BNKAJHEMGAH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LMOEIBMIDHC> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => CGEHDGPDAJM.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int GAHIHCPLDEN
			{
				get
				{
					return AHIAJJIIBKE;
				}
				set
				{
					AHIAJJIIBKE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CKNEHPOFOOP
			{
				get
				{
					return AAEGKMMIFPH;
				}
				set
				{
					AAEGKMMIFPH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MCECGOJNAPA
			{
				get
				{
					return EMPOALIKOMG;
				}
				set
				{
					EMPOALIKOMG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NLCNMHNMGBD.OEGEDEAFLCK MKPDMKFMFKE
			{
				get
				{
					return BNKAJHEMGAH;
				}
				set
				{
					BNKAJHEMGAH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (GAHIHCPLDEN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt32(GAHIHCPLDEN);
				}
				if (CKNEHPOFOOP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(CKNEHPOFOOP);
				}
				if (MCECGOJNAPA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
				}
				if (MKPDMKFMFKE != NLCNMHNMGBD.OEGEDEAFLCK.Monster)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteEnum((int)MKPDMKFMFKE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LMOEIBMIDHC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.GAHIHCPLDEN != 0)
					{
						GAHIHCPLDEN = FAGMGGJEEDO.GAHIHCPLDEN;
					}
					if (FAGMGGJEEDO.CKNEHPOFOOP != 0)
					{
						CKNEHPOFOOP = FAGMGGJEEDO.CKNEHPOFOOP;
					}
					if (FAGMGGJEEDO.MCECGOJNAPA != 0)
					{
						MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
					}
					if (FAGMGGJEEDO.MKPDMKFMFKE != NLCNMHNMGBD.OEGEDEAFLCK.Monster)
					{
						MKPDMKFMFKE = FAGMGGJEEDO.MKPDMKFMFKE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (GAHIHCPLDEN != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(GAHIHCPLDEN);
				}
				if (CKNEHPOFOOP != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(CKNEHPOFOOP);
				}
				if (MCECGOJNAPA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
				}
				if (MKPDMKFMFKE != NLCNMHNMGBD.OEGEDEAFLCK.Monster)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)MKPDMKFMFKE);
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
						GAHIHCPLDEN = NJLELAOLJLP.ReadInt32();
						break;
					case 16u:
						CKNEHPOFOOP = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						MKPDMKFMFKE = (NLCNMHNMGBD.OEGEDEAFLCK)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LMOEIBMIDHC(LMOEIBMIDHC FAGMGGJEEDO)
				: this()
			{
				AHIAJJIIBKE = FAGMGGJEEDO.AHIAJJIIBKE;
				AAEGKMMIFPH = FAGMGGJEEDO.AAEGKMMIFPH;
				EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
				BNKAJHEMGAH = FAGMGGJEEDO.BNKAJHEMGAH;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LMOEIBMIDHC);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(LMOEIBMIDHC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GAHIHCPLDEN != FAGMGGJEEDO.GAHIHCPLDEN)
				{
					return false;
				}
				if (CKNEHPOFOOP != FAGMGGJEEDO.CKNEHPOFOOP)
				{
					return false;
				}
				if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
				{
					return false;
				}
				if (MKPDMKFMFKE != FAGMGGJEEDO.MKPDMKFMFKE)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LMOEIBMIDHC()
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (GAHIHCPLDEN != 0)
				{
					num ^= GAHIHCPLDEN.GetHashCode();
				}
				if (CKNEHPOFOOP != 0)
				{
					num ^= CKNEHPOFOOP.GetHashCode();
				}
				if (MCECGOJNAPA != 0)
				{
					num ^= MCECGOJNAPA.GetHashCode();
				}
				if (MKPDMKFMFKE != NLCNMHNMGBD.OEGEDEAFLCK.Monster)
				{
					num ^= MKPDMKFMFKE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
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
			public LMOEIBMIDHC Clone()
			{
				return new LMOEIBMIDHC(this);
			}
		}

		public sealed class APDPIIHAIDB : IMessage<APDPIIHAIDB>, IMessage, IEquatable<APDPIIHAIDB>, IDeepCloneable<APDPIIHAIDB>, IBufferMessage
		{
			private static readonly MessageParser<APDPIIHAIDB> MMNJJHHIGGP = new MessageParser<APDPIIHAIDB>(() => new APDPIIHAIDB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KDNDIOKOEIB = 1;

			private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

			private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<APDPIIHAIDB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => CGEHDGPDAJM.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as APDPIIHAIDB);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public APDPIIHAIDB Clone()
			{
				return new APDPIIHAIDB(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= NLDIEBOKMDP.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public APDPIIHAIDB(APDPIIHAIDB FAGMGGJEEDO)
				: this()
			{
				CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public APDPIIHAIDB()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				CCBJIGCMCBH.WriteTo(ref PIDKCNDGKEF, LEGBHHEPBIF);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(APDPIIHAIDB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(APDPIIHAIDB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
						CCBJIGCMCBH.AddEntriesFrom(ref NJLELAOLJLP, LEGBHHEPBIF);
					}
				}
			}
		}

		public sealed class JHHNJKJKMHP : IMessage<JHHNJKJKMHP>, IMessage, IEquatable<JHHNJKJKMHP>, IDeepCloneable<JHHNJKJKMHP>, IBufferMessage
		{
			private static readonly MessageParser<JHHNJKJKMHP> MMNJJHHIGGP = new MessageParser<JHHNJKJKMHP>(() => new JHHNJKJKMHP());

			private UnknownFieldSet KJKHBLOGOJI;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JHHNJKJKMHP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => CGEHDGPDAJM.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JHHNJKJKMHP Clone()
			{
				return new JHHNJKJKMHP(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JHHNJKJKMHP(JHHNJKJKMHP FAGMGGJEEDO)
				: this()
			{
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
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
					KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JHHNJKJKMHP);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public bool Equals(JHHNJKJKMHP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JHHNJKJKMHP()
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
			public void MergeFrom(JHHNJKJKMHP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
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
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class DLBPLGDJHBI : IMessage<DLBPLGDJHBI>, IMessage, IEquatable<DLBPLGDJHBI>, IDeepCloneable<DLBPLGDJHBI>, IBufferMessage
		{
			private static readonly MessageParser<DLBPLGDJHBI> MMNJJHHIGGP = new MessageParser<DLBPLGDJHBI>(() => new DLBPLGDJHBI());

			private UnknownFieldSet KJKHBLOGOJI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<DLBPLGDJHBI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => CGEHDGPDAJM.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DLBPLGDJHBI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			public DLBPLGDJHBI(DLBPLGDJHBI FAGMGGJEEDO)
				: this()
			{
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DLBPLGDJHBI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DLBPLGDJHBI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DLBPLGDJHBI Clone()
			{
				return new DLBPLGDJHBI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DLBPLGDJHBI()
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
			public int CalculateSize()
			{
				int num = 0;
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class NLGMHBJJNNB : IMessage<NLGMHBJJNNB>, IMessage, IEquatable<NLGMHBJJNNB>, IDeepCloneable<NLGMHBJJNNB>, IBufferMessage
		{
			public enum PLKMIFDGHCK
			{
				None = 0,
				Bullet = 2,
				Reward = 3,
				Boss = 4,
				NoEvent = 5
			}

			private static readonly MessageParser<NLGMHBJJNNB> MMNJJHHIGGP = new MessageParser<NLGMHBJJNNB>(() => new NLGMHBJJNNB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BJDGGEFLBFF = 1;

			private uint AMNPIGBKFCJ;

			public const int FFDGBFNLDNE = 2;

			public const int KDNDIOKOEIB = 3;

			public const int KIBAAFGPMFD = 4;

			public const int LONOOEFNJIA = 5;

			private object HGGBCBMHKGE;

			private PLKMIFDGHCK ALPCAKGLDBH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NLGMHBJJNNB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => CGEHDGPDAJM.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BHHDFGNPJGE
			{
				get
				{
					return AMNPIGBKFCJ;
				}
				set
				{
					AMNPIGBKFCJ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LMOEIBMIDHC OKPIFHHGFAN
			{
				get
				{
					if (ALPCAKGLDBH != PLKMIFDGHCK.Bullet)
					{
						return null;
					}
					return (LMOEIBMIDHC)HGGBCBMHKGE;
				}
				set
				{
					HGGBCBMHKGE = value;
					ALPCAKGLDBH = ((value != null) ? PLKMIFDGHCK.Bullet : PLKMIFDGHCK.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public APDPIIHAIDB NLDIEBOKMDP
			{
				get
				{
					if (ALPCAKGLDBH != PLKMIFDGHCK.Reward)
					{
						return null;
					}
					return (APDPIIHAIDB)HGGBCBMHKGE;
				}
				set
				{
					HGGBCBMHKGE = value;
					ALPCAKGLDBH = ((value != null) ? PLKMIFDGHCK.Reward : PLKMIFDGHCK.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JHHNJKJKMHP ALHJEFJIJKO
			{
				get
				{
					if (ALPCAKGLDBH != PLKMIFDGHCK.Boss)
					{
						return null;
					}
					return (JHHNJKJKMHP)HGGBCBMHKGE;
				}
				set
				{
					HGGBCBMHKGE = value;
					ALPCAKGLDBH = ((value != null) ? PLKMIFDGHCK.Boss : PLKMIFDGHCK.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DLBPLGDJHBI LGELJKCMOEG
			{
				get
				{
					if (ALPCAKGLDBH != PLKMIFDGHCK.NoEvent)
					{
						return null;
					}
					return (DLBPLGDJHBI)HGGBCBMHKGE;
				}
				set
				{
					HGGBCBMHKGE = value;
					ALPCAKGLDBH = ((value != null) ? PLKMIFDGHCK.NoEvent : PLKMIFDGHCK.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PLKMIFDGHCK MLMAOABPAKA => ALPCAKGLDBH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BHHDFGNPJGE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BHHDFGNPJGE);
				}
				if (ALPCAKGLDBH == PLKMIFDGHCK.Bullet)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OKPIFHHGFAN);
				}
				if (ALPCAKGLDBH == PLKMIFDGHCK.Reward)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NLDIEBOKMDP);
				}
				if (ALPCAKGLDBH == PLKMIFDGHCK.Boss)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(ALHJEFJIJKO);
				}
				if (ALPCAKGLDBH == PLKMIFDGHCK.NoEvent)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LGELJKCMOEG);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void PINEPMFBLAL()
			{
				ALPCAKGLDBH = PLKMIFDGHCK.None;
				HGGBCBMHKGE = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BHHDFGNPJGE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BHHDFGNPJGE);
				}
				if (ALPCAKGLDBH == PLKMIFDGHCK.Bullet)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(OKPIFHHGFAN);
				}
				if (ALPCAKGLDBH == PLKMIFDGHCK.Reward)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(NLDIEBOKMDP);
				}
				if (ALPCAKGLDBH == PLKMIFDGHCK.Boss)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(ALHJEFJIJKO);
				}
				if (ALPCAKGLDBH == PLKMIFDGHCK.NoEvent)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(LGELJKCMOEG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NLGMHBJJNNB Clone()
			{
				return new NLGMHBJJNNB(this);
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
						BHHDFGNPJGE = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
					{
						LMOEIBMIDHC lMOEIBMIDHC = new LMOEIBMIDHC();
						if (ALPCAKGLDBH == PLKMIFDGHCK.Bullet)
						{
							lMOEIBMIDHC.MergeFrom(OKPIFHHGFAN);
						}
						NJLELAOLJLP.ReadMessage(lMOEIBMIDHC);
						OKPIFHHGFAN = lMOEIBMIDHC;
						break;
					}
					case 26u:
					{
						APDPIIHAIDB aPDPIIHAIDB = new APDPIIHAIDB();
						if (ALPCAKGLDBH == PLKMIFDGHCK.Reward)
						{
							aPDPIIHAIDB.MergeFrom(NLDIEBOKMDP);
						}
						NJLELAOLJLP.ReadMessage(aPDPIIHAIDB);
						NLDIEBOKMDP = aPDPIIHAIDB;
						break;
					}
					case 34u:
					{
						JHHNJKJKMHP jHHNJKJKMHP = new JHHNJKJKMHP();
						if (ALPCAKGLDBH == PLKMIFDGHCK.Boss)
						{
							jHHNJKJKMHP.MergeFrom(ALHJEFJIJKO);
						}
						NJLELAOLJLP.ReadMessage(jHHNJKJKMHP);
						ALHJEFJIJKO = jHHNJKJKMHP;
						break;
					}
					case 42u:
					{
						DLBPLGDJHBI dLBPLGDJHBI = new DLBPLGDJHBI();
						if (ALPCAKGLDBH == PLKMIFDGHCK.NoEvent)
						{
							dLBPLGDJHBI.MergeFrom(LGELJKCMOEG);
						}
						NJLELAOLJLP.ReadMessage(dLBPLGDJHBI);
						LGELJKCMOEG = dLBPLGDJHBI;
						break;
					}
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (BHHDFGNPJGE != 0)
				{
					num ^= BHHDFGNPJGE.GetHashCode();
				}
				if (ALPCAKGLDBH == PLKMIFDGHCK.Bullet)
				{
					num ^= OKPIFHHGFAN.GetHashCode();
				}
				if (ALPCAKGLDBH == PLKMIFDGHCK.Reward)
				{
					num ^= NLDIEBOKMDP.GetHashCode();
				}
				if (ALPCAKGLDBH == PLKMIFDGHCK.Boss)
				{
					num ^= ALHJEFJIJKO.GetHashCode();
				}
				if (ALPCAKGLDBH == PLKMIFDGHCK.NoEvent)
				{
					num ^= LGELJKCMOEG.GetHashCode();
				}
				num ^= (int)ALPCAKGLDBH;
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(NLGMHBJJNNB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BHHDFGNPJGE != 0)
				{
					BHHDFGNPJGE = FAGMGGJEEDO.BHHDFGNPJGE;
				}
				switch (FAGMGGJEEDO.MLMAOABPAKA)
				{
				case PLKMIFDGHCK.Bullet:
					if (OKPIFHHGFAN == null)
					{
						OKPIFHHGFAN = new LMOEIBMIDHC();
					}
					OKPIFHHGFAN.MergeFrom(FAGMGGJEEDO.OKPIFHHGFAN);
					break;
				case PLKMIFDGHCK.Reward:
					if (NLDIEBOKMDP == null)
					{
						NLDIEBOKMDP = new APDPIIHAIDB();
					}
					NLDIEBOKMDP.MergeFrom(FAGMGGJEEDO.NLDIEBOKMDP);
					break;
				case PLKMIFDGHCK.Boss:
					if (ALHJEFJIJKO == null)
					{
						ALHJEFJIJKO = new JHHNJKJKMHP();
					}
					ALHJEFJIJKO.MergeFrom(FAGMGGJEEDO.ALHJEFJIJKO);
					break;
				case PLKMIFDGHCK.NoEvent:
					if (LGELJKCMOEG == null)
					{
						LGELJKCMOEG = new DLBPLGDJHBI();
					}
					LGELJKCMOEG.MergeFrom(FAGMGGJEEDO.LGELJKCMOEG);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NLGMHBJJNNB()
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
			public bool Equals(NLGMHBJJNNB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BHHDFGNPJGE != FAGMGGJEEDO.BHHDFGNPJGE)
				{
					return false;
				}
				if (!object.Equals(OKPIFHHGFAN, FAGMGGJEEDO.OKPIFHHGFAN))
				{
					return false;
				}
				if (!object.Equals(NLDIEBOKMDP, FAGMGGJEEDO.NLDIEBOKMDP))
				{
					return false;
				}
				if (!object.Equals(ALHJEFJIJKO, FAGMGGJEEDO.ALHJEFJIJKO))
				{
					return false;
				}
				if (!object.Equals(LGELJKCMOEG, FAGMGGJEEDO.LGELJKCMOEG))
				{
					return false;
				}
				if (MLMAOABPAKA != FAGMGGJEEDO.MLMAOABPAKA)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NLGMHBJJNNB(NLGMHBJJNNB FAGMGGJEEDO)
				: this()
			{
				AMNPIGBKFCJ = FAGMGGJEEDO.AMNPIGBKFCJ;
				switch (FAGMGGJEEDO.MLMAOABPAKA)
				{
				case PLKMIFDGHCK.Bullet:
					OKPIFHHGFAN = FAGMGGJEEDO.OKPIFHHGFAN.Clone();
					break;
				case PLKMIFDGHCK.Reward:
					NLDIEBOKMDP = FAGMGGJEEDO.NLDIEBOKMDP.Clone();
					break;
				case PLKMIFDGHCK.Boss:
					ALHJEFJIJKO = FAGMGGJEEDO.ALHJEFJIJKO.Clone();
					break;
				case PLKMIFDGHCK.NoEvent:
					LGELJKCMOEG = FAGMGGJEEDO.LGELJKCMOEG.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NLGMHBJJNNB);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}
	}

	private static readonly MessageParser<CGEHDGPDAJM> MMNJJHHIGGP = new MessageParser<CGEHDGPDAJM>(() => new CGEHDGPDAJM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int KFMBMDDLIFG = 2;

	private static readonly FieldCodec<AKDKBEHIJCJ.NLGMHBJJNNB> MFKDGBOAMGC = FieldCodec.ForMessage(18u, AKDKBEHIJCJ.NLGMHBJJNNB.IDHIIDONIOL);

	private readonly RepeatedField<AKDKBEHIJCJ.NLGMHBJJNNB> LIIDHDOPCFF = new RepeatedField<AKDKBEHIJCJ.NLGMHBJJNNB>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CGEHDGPDAJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SandboxReflection.Descriptor.MessageTypes.get_Item(5);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<AKDKBEHIJCJ.NLGMHBJJNNB> MGDMLAGADBO => LIIDHDOPCFF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGEHDGPDAJM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		num ^= LIIDHDOPCFF.GetHashCode();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGEHDGPDAJM);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		LIIDHDOPCFF.WriteTo(ref PIDKCNDGKEF, MFKDGBOAMGC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				LIIDHDOPCFF.AddEntriesFrom(ref NJLELAOLJLP, MFKDGBOAMGC);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		num += LIIDHDOPCFF.CalculateSize(MFKDGBOAMGC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CGEHDGPDAJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			LIIDHDOPCFF.Add(FAGMGGJEEDO.LIIDHDOPCFF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CGEHDGPDAJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (!LIIDHDOPCFF.Equals(FAGMGGJEEDO.LIIDHDOPCFF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGEHDGPDAJM Clone()
	{
		return new CGEHDGPDAJM(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 21407u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CGEHDGPDAJM(CGEHDGPDAJM FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		LIIDHDOPCFF = FAGMGGJEEDO.LIIDHDOPCFF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
