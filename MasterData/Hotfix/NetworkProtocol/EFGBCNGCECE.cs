using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EFGBCNGCECE : IMessage<EFGBCNGCECE>, IMessage, IEquatable<EFGBCNGCECE>, IDeepCloneable<EFGBCNGCECE>, IBufferMessage
{
	public enum KGIOLMLADBB
	{
		None = 0,
		SkillId = 11,
		PropertyChange = 12,
		Pos = 13,
		InteractId = 14,
		CreateElem = 15,
		RemoveUnit = 16,
		AddBuff = 17,
		RemoveBuff = 18,
		State = 19,
		EnterBattle = 20,
		Interaction = 21,
		InteractUps = 22
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class DOPEEDDNIJF
	{
		public enum JFALJIDHJMI
		{
			[OriginalName("Monster")]
			Monster,
			[OriginalName("InteractiveObject")]
			InteractiveObject,
			[OriginalName("Car")]
			Car,
			[OriginalName("PlayerCharacter")]
			PlayerCharacter
		}

		public sealed class OPLFOLNPIOG : IMessage<OPLFOLNPIOG>, IMessage, IEquatable<OPLFOLNPIOG>, IDeepCloneable<OPLFOLNPIOG>, IBufferMessage
		{
			private static readonly MessageParser<OPLFOLNPIOG> MMNJJHHIGGP = new MessageParser<OPLFOLNPIOG>(() => new OPLFOLNPIOG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DOCHGJODDMI = 1;

			private int NLFIFIOECCD;

			public const int FAMHFNNDFIP = 2;

			private int JFOIOOKHKJF;

			public const int LPPNKIMBNHB = 3;

			private int NMMHJLFEBGL;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<OPLFOLNPIOG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EFGBCNGCECE.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int BDFDDDMNJBL
			{
				get
				{
					return NLFIFIOECCD;
				}
				set
				{
					NLFIFIOECCD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int BOMFNOBHNJA
			{
				get
				{
					return JFOIOOKHKJF;
				}
				set
				{
					JFOIOOKHKJF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int AOHJHBNOAIM
			{
				get
				{
					return NMMHJLFEBGL;
				}
				set
				{
					NMMHJLFEBGL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OPLFOLNPIOG Clone()
			{
				return new OPLFOLNPIOG(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(OPLFOLNPIOG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BDFDDDMNJBL != FAGMGGJEEDO.BDFDDDMNJBL)
				{
					return false;
				}
				if (BOMFNOBHNJA != FAGMGGJEEDO.BOMFNOBHNJA)
				{
					return false;
				}
				if (AOHJHBNOAIM != FAGMGGJEEDO.AOHJHBNOAIM)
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
			public int CalculateSize()
			{
				int num = 0;
				if (BDFDDDMNJBL != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BDFDDDMNJBL);
				}
				if (BOMFNOBHNJA != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BOMFNOBHNJA);
				}
				if (AOHJHBNOAIM != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(AOHJHBNOAIM);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(OPLFOLNPIOG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BDFDDDMNJBL != 0)
					{
						BDFDDDMNJBL = FAGMGGJEEDO.BDFDDDMNJBL;
					}
					if (FAGMGGJEEDO.BOMFNOBHNJA != 0)
					{
						BOMFNOBHNJA = FAGMGGJEEDO.BOMFNOBHNJA;
					}
					if (FAGMGGJEEDO.AOHJHBNOAIM != 0)
					{
						AOHJHBNOAIM = FAGMGGJEEDO.AOHJHBNOAIM;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BDFDDDMNJBL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt32(BDFDDDMNJBL);
				}
				if (BOMFNOBHNJA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(BOMFNOBHNJA);
				}
				if (AOHJHBNOAIM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt32(AOHJHBNOAIM);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
						BDFDDDMNJBL = NJLELAOLJLP.ReadInt32();
						break;
					case 16u:
						BOMFNOBHNJA = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						AOHJHBNOAIM = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (BDFDDDMNJBL != 0)
				{
					num ^= BDFDDDMNJBL.GetHashCode();
				}
				if (BOMFNOBHNJA != 0)
				{
					num ^= BOMFNOBHNJA.GetHashCode();
				}
				if (AOHJHBNOAIM != 0)
				{
					num ^= AOHJHBNOAIM.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OPLFOLNPIOG()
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OPLFOLNPIOG);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OPLFOLNPIOG(OPLFOLNPIOG FAGMGGJEEDO)
				: this()
			{
				NLFIFIOECCD = FAGMGGJEEDO.NLFIFIOECCD;
				JFOIOOKHKJF = FAGMGGJEEDO.JFOIOOKHKJF;
				NMMHJLFEBGL = FAGMGGJEEDO.NMMHJLFEBGL;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class IFGONIBCFOF : IMessage<IFGONIBCFOF>, IMessage, IEquatable<IFGONIBCFOF>, IDeepCloneable<IFGONIBCFOF>, IBufferMessage
		{
			private static readonly MessageParser<IFGONIBCFOF> MMNJJHHIGGP = new MessageParser<IFGONIBCFOF>(() => new IFGONIBCFOF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int ECHIHMLDHEO = 2;

			private LFDNCDBCDAB CKHLJNBABHH;

			public const int MIEOHHEGMIH = 3;

			private uint NAJBBPEDLOM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IFGONIBCFOF> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => EFGBCNGCECE.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LFDNCDBCDAB NAIBLNPMDLM
			{
				get
				{
					return CKHLJNBABHH;
				}
				set
				{
					CKHLJNBABHH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BJHIGAPDGBP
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
			public IFGONIBCFOF(IFGONIBCFOF FAGMGGJEEDO)
				: this()
			{
				CKHLJNBABHH = ((FAGMGGJEEDO.CKHLJNBABHH != null) ? FAGMGGJEEDO.CKHLJNBABHH.Clone() : null);
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(IFGONIBCFOF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.CKHLJNBABHH != null)
				{
					if (CKHLJNBABHH == null)
					{
						NAIBLNPMDLM = new LFDNCDBCDAB();
					}
					NAIBLNPMDLM.MergeFrom(FAGMGGJEEDO.NAIBLNPMDLM);
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IFGONIBCFOF Clone()
			{
				return new IFGONIBCFOF(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IFGONIBCFOF()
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IFGONIBCFOF);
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
					case 18u:
						if (CKHLJNBABHH == null)
						{
							NAIBLNPMDLM = new LFDNCDBCDAB();
						}
						NJLELAOLJLP.ReadMessage(NAIBLNPMDLM);
						break;
					case 24u:
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (CKHLJNBABHH != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(NAIBLNPMDLM);
				}
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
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
			public override int GetHashCode()
			{
				int num = 1;
				if (CKHLJNBABHH != null)
				{
					num ^= NAIBLNPMDLM.GetHashCode();
				}
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (CKHLJNBABHH != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NAIBLNPMDLM);
				}
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IFGONIBCFOF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(NAIBLNPMDLM, FAGMGGJEEDO.NAIBLNPMDLM))
				{
					return false;
				}
				if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class JPLPHOBFAEB : IMessage<JPLPHOBFAEB>, IMessage, IEquatable<JPLPHOBFAEB>, IDeepCloneable<JPLPHOBFAEB>, IBufferMessage
		{
			private static readonly MessageParser<JPLPHOBFAEB> MMNJJHHIGGP = new MessageParser<JPLPHOBFAEB>(() => new JPLPHOBFAEB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PNLKACKHHDF = 1;

			private JFALJIDHJMI AMKLAKCKKBB;

			public const int GDDHAGFDNEG = 2;

			private uint IJFHMODNJJJ;

			public const int LDEDPMCNDGJ = 3;

			private FCBAIIPIBMH CKOGDKBLCGM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<JPLPHOBFAEB> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => EFGBCNGCECE.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JFALJIDHJMI GJPJADKILHJ
			{
				get
				{
					return AMKLAKCKKBB;
				}
				set
				{
					AMKLAKCKKBB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint LPPNHNIELOA
			{
				get
				{
					return IJFHMODNJJJ;
				}
				set
				{
					IJFHMODNJJJ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FCBAIIPIBMH BEGGJMADLDC
			{
				get
				{
					return CKOGDKBLCGM;
				}
				set
				{
					CKOGDKBLCGM = value;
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
						GJPJADKILHJ = (JFALJIDHJMI)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
						LPPNHNIELOA = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						if (CKOGDKBLCGM == null)
						{
							BEGGJMADLDC = new FCBAIIPIBMH();
						}
						NJLELAOLJLP.ReadMessage(BEGGJMADLDC);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(JPLPHOBFAEB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.GJPJADKILHJ != JFALJIDHJMI.Monster)
				{
					GJPJADKILHJ = FAGMGGJEEDO.GJPJADKILHJ;
				}
				if (FAGMGGJEEDO.LPPNHNIELOA != 0)
				{
					LPPNHNIELOA = FAGMGGJEEDO.LPPNHNIELOA;
				}
				if (FAGMGGJEEDO.CKOGDKBLCGM != null)
				{
					if (CKOGDKBLCGM == null)
					{
						BEGGJMADLDC = new FCBAIIPIBMH();
					}
					BEGGJMADLDC.MergeFrom(FAGMGGJEEDO.BEGGJMADLDC);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JPLPHOBFAEB(JPLPHOBFAEB FAGMGGJEEDO)
				: this()
			{
				AMKLAKCKKBB = FAGMGGJEEDO.AMKLAKCKKBB;
				IJFHMODNJJJ = FAGMGGJEEDO.IJFHMODNJJJ;
				CKOGDKBLCGM = ((FAGMGGJEEDO.CKOGDKBLCGM != null) ? FAGMGGJEEDO.CKOGDKBLCGM.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(JPLPHOBFAEB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GJPJADKILHJ != FAGMGGJEEDO.GJPJADKILHJ)
				{
					return false;
				}
				if (LPPNHNIELOA != FAGMGGJEEDO.LPPNHNIELOA)
				{
					return false;
				}
				if (!object.Equals(BEGGJMADLDC, FAGMGGJEEDO.BEGGJMADLDC))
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
				if (GJPJADKILHJ != JFALJIDHJMI.Monster)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)GJPJADKILHJ);
				}
				if (LPPNHNIELOA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LPPNHNIELOA);
				}
				if (CKOGDKBLCGM != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BEGGJMADLDC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (GJPJADKILHJ != JFALJIDHJMI.Monster)
				{
					num ^= GJPJADKILHJ.GetHashCode();
				}
				if (LPPNHNIELOA != 0)
				{
					num ^= LPPNHNIELOA.GetHashCode();
				}
				if (CKOGDKBLCGM != null)
				{
					num ^= BEGGJMADLDC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JPLPHOBFAEB Clone()
			{
				return new JPLPHOBFAEB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JPLPHOBFAEB);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JPLPHOBFAEB()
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (GJPJADKILHJ != JFALJIDHJMI.Monster)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)GJPJADKILHJ);
				}
				if (LPPNHNIELOA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(LPPNHNIELOA);
				}
				if (CKOGDKBLCGM != null)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(BEGGJMADLDC);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class LHEJECNCFDP : IMessage<LHEJECNCFDP>, IMessage, IEquatable<LHEJECNCFDP>, IDeepCloneable<LHEJECNCFDP>, IBufferMessage
		{
			private static readonly MessageParser<LHEJECNCFDP> MMNJJHHIGGP = new MessageParser<LHEJECNCFDP>(() => new LHEJECNCFDP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GNPOGMNJLGF = 1;

			private static readonly FieldCodec<uint> MDFIDIHDCON = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> PNLBGOIANHI = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LHEJECNCFDP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => EFGBCNGCECE.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> MNLOBDNHMLN => PNLBGOIANHI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LHEJECNCFDP()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= PNLBGOIANHI.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LHEJECNCFDP Clone()
			{
				return new LHEJECNCFDP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				PNLBGOIANHI.WriteTo(ref PIDKCNDGKEF, MDFIDIHDCON);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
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
						PNLBGOIANHI.AddEntriesFrom(ref NJLELAOLJLP, MDFIDIHDCON);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LHEJECNCFDP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!PNLBGOIANHI.Equals(FAGMGGJEEDO.PNLBGOIANHI))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(LHEJECNCFDP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					PNLBGOIANHI.Add(FAGMGGJEEDO.PNLBGOIANHI);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			public LHEJECNCFDP(LHEJECNCFDP FAGMGGJEEDO)
				: this()
			{
				PNLBGOIANHI = FAGMGGJEEDO.PNLBGOIANHI.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += PNLBGOIANHI.CalculateSize(MDFIDIHDCON);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LHEJECNCFDP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}

		public sealed class KLIMBCEBPNL : IMessage<KLIMBCEBPNL>, IMessage, IEquatable<KLIMBCEBPNL>, IDeepCloneable<KLIMBCEBPNL>, IBufferMessage
		{
			private static readonly MessageParser<KLIMBCEBPNL> MMNJJHHIGGP = new MessageParser<KLIMBCEBPNL>(() => new KLIMBCEBPNL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LDNOCDIOIHC = 1;

			private static readonly FieldCodec<uint> IJIFEMAIDGP = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> LACLHIECADI = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<KLIMBCEBPNL> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => EFGBCNGCECE.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> MNHAHEHAOPG => LACLHIECADI;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(KLIMBCEBPNL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					LACLHIECADI.Add(FAGMGGJEEDO.LACLHIECADI);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KLIMBCEBPNL(KLIMBCEBPNL FAGMGGJEEDO)
				: this()
			{
				LACLHIECADI = FAGMGGJEEDO.LACLHIECADI.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KLIMBCEBPNL()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += LACLHIECADI.CalculateSize(IJIFEMAIDGP);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				LACLHIECADI.WriteTo(ref PIDKCNDGKEF, IJIFEMAIDGP);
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
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						LACLHIECADI.AddEntriesFrom(ref NJLELAOLJLP, IJIFEMAIDGP);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(KLIMBCEBPNL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!LACLHIECADI.Equals(FAGMGGJEEDO.LACLHIECADI))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KLIMBCEBPNL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= LACLHIECADI.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KLIMBCEBPNL Clone()
			{
				return new KLIMBCEBPNL(this);
			}
		}

		public sealed class PAPLJDEALDK : IMessage<PAPLJDEALDK>, IMessage, IEquatable<PAPLJDEALDK>, IDeepCloneable<PAPLJDEALDK>, IBufferMessage
		{
			private static readonly MessageParser<PAPLJDEALDK> MMNJJHHIGGP = new MessageParser<PAPLJDEALDK>(() => new PAPLJDEALDK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LOFHNOGJDOH = 5;

			private static readonly FieldCodec<IFGONIBCFOF> DEDLHPODICA = FieldCodec.ForMessage(42u, IFGONIBCFOF.IDHIIDONIOL);

			private readonly RepeatedField<IFGONIBCFOF> OJJFDOIGLPP = new RepeatedField<IFGONIBCFOF>();

			public const int CHLCHEOKLOG = 6;

			private bool NHJJDGHGFHE;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<PAPLJDEALDK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EFGBCNGCECE.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<IFGONIBCFOF> CABMPIEELCM => OJJFDOIGLPP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool CEICEIFKIBB
			{
				get
				{
					return NHJJDGHGFHE;
				}
				set
				{
					NHJJDGHGFHE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PAPLJDEALDK Clone()
			{
				return new PAPLJDEALDK(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= OJJFDOIGLPP.GetHashCode();
				if (CEICEIFKIBB)
				{
					num ^= CEICEIFKIBB.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PAPLJDEALDK()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += OJJFDOIGLPP.CalculateSize(DEDLHPODICA);
				if (CEICEIFKIBB)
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(PAPLJDEALDK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!OJJFDOIGLPP.Equals(FAGMGGJEEDO.OJJFDOIGLPP))
				{
					return false;
				}
				if (CEICEIFKIBB != FAGMGGJEEDO.CEICEIFKIBB)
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
					case 42u:
						OJJFDOIGLPP.AddEntriesFrom(ref NJLELAOLJLP, DEDLHPODICA);
						break;
					case 48u:
						CEICEIFKIBB = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PAPLJDEALDK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					OJJFDOIGLPP.Add(FAGMGGJEEDO.OJJFDOIGLPP);
					if (FAGMGGJEEDO.CEICEIFKIBB)
					{
						CEICEIFKIBB = FAGMGGJEEDO.CEICEIFKIBB;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PAPLJDEALDK(PAPLJDEALDK FAGMGGJEEDO)
				: this()
			{
				OJJFDOIGLPP = FAGMGGJEEDO.OJJFDOIGLPP.Clone();
				NHJJDGHGFHE = FAGMGGJEEDO.NHJJDGHGFHE;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				OJJFDOIGLPP.WriteTo(ref PIDKCNDGKEF, DEDLHPODICA);
				if (CEICEIFKIBB)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteBool(CEICEIFKIBB);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PAPLJDEALDK);
			}
		}

		public sealed class FLAJCJMBPJB : IMessage<FLAJCJMBPJB>, IMessage, IEquatable<FLAJCJMBPJB>, IDeepCloneable<FLAJCJMBPJB>, IBufferMessage
		{
			private static readonly MessageParser<FLAJCJMBPJB> MMNJJHHIGGP = new MessageParser<FLAJCJMBPJB>(() => new FLAJCJMBPJB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EDLGMNOGDFB = 6;

			private static readonly FieldCodec<DGJLFHADLFC> OHEEJACHDHF = FieldCodec.ForMessage(50u, DGJLFHADLFC.IDHIIDONIOL);

			private readonly RepeatedField<DGJLFHADLFC> GFFALPCOPBO = new RepeatedField<DGJLFHADLFC>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<FLAJCJMBPJB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EFGBCNGCECE.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<DGJLFHADLFC> KFNMHJOJCOP => GFFALPCOPBO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FLAJCJMBPJB);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FLAJCJMBPJB(FLAJCJMBPJB FAGMGGJEEDO)
				: this()
			{
				GFFALPCOPBO = FAGMGGJEEDO.GFFALPCOPBO.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				GFFALPCOPBO.WriteTo(ref PIDKCNDGKEF, OHEEJACHDHF);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FLAJCJMBPJB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					GFFALPCOPBO.Add(FAGMGGJEEDO.GFFALPCOPBO);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= GFFALPCOPBO.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FLAJCJMBPJB()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += GFFALPCOPBO.CalculateSize(OHEEJACHDHF);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FLAJCJMBPJB Clone()
			{
				return new FLAJCJMBPJB(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 50)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						GFFALPCOPBO.AddEntriesFrom(ref NJLELAOLJLP, OHEEJACHDHF);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(FLAJCJMBPJB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!GFFALPCOPBO.Equals(FAGMGGJEEDO.GFFALPCOPBO))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class HEBAAAENKJJ : IMessage<HEBAAAENKJJ>, IMessage, IEquatable<HEBAAAENKJJ>, IDeepCloneable<HEBAAAENKJJ>, IBufferMessage
		{
			private static readonly MessageParser<HEBAAAENKJJ> MMNJJHHIGGP = new MessageParser<HEBAAAENKJJ>(() => new HEBAAAENKJJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int OBHJHIBHDPD = 2;

			private uint ODPBANIPLNM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HEBAAAENKJJ> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => EFGBCNGCECE.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BJHIGAPDGBP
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint DFBLLFKCJKJ
			{
				get
				{
					return ODPBANIPLNM;
				}
				set
				{
					ODPBANIPLNM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HEBAAAENKJJ Clone()
			{
				return new HEBAAAENKJJ(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						DFBLLFKCJKJ = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(HEBAAAENKJJ FAGMGGJEEDO)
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
				if (DFBLLFKCJKJ != FAGMGGJEEDO.DFBLLFKCJKJ)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HEBAAAENKJJ()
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
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (DFBLLFKCJKJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DFBLLFKCJKJ);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HEBAAAENKJJ(HEBAAAENKJJ FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				ODPBANIPLNM = FAGMGGJEEDO.ODPBANIPLNM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (DFBLLFKCJKJ != 0)
				{
					num ^= DFBLLFKCJKJ.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(HEBAAAENKJJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.DFBLLFKCJKJ != 0)
					{
						DFBLLFKCJKJ = FAGMGGJEEDO.DFBLLFKCJKJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (DFBLLFKCJKJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(DFBLLFKCJKJ);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HEBAAAENKJJ);
			}
		}

		public sealed class OIHKPKIICHH : IMessage<OIHKPKIICHH>, IMessage, IEquatable<OIHKPKIICHH>, IDeepCloneable<OIHKPKIICHH>, IBufferMessage
		{
			private static readonly MessageParser<OIHKPKIICHH> MMNJJHHIGGP = new MessageParser<OIHKPKIICHH>(() => new OIHKPKIICHH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JAKGCPPDEKM = 1;

			private static readonly FieldCodec<HEBAAAENKJJ> ABBGDHOIOIM = FieldCodec.ForMessage(10u, HEBAAAENKJJ.IDHIIDONIOL);

			private readonly RepeatedField<HEBAAAENKJJ> JEEEEHNIMLB = new RepeatedField<HEBAAAENKJJ>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<OIHKPKIICHH> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => EFGBCNGCECE.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<HEBAAAENKJJ> IBPMKGLKAGO => JEEEEHNIMLB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OIHKPKIICHH(OIHKPKIICHH FAGMGGJEEDO)
				: this()
			{
				JEEEEHNIMLB = FAGMGGJEEDO.JEEEEHNIMLB.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				JEEEEHNIMLB.WriteTo(ref PIDKCNDGKEF, ABBGDHOIOIM);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(OIHKPKIICHH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!JEEEEHNIMLB.Equals(FAGMGGJEEDO.JEEEEHNIMLB))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= JEEEEHNIMLB.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OIHKPKIICHH Clone()
			{
				return new OIHKPKIICHH(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OIHKPKIICHH);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(OIHKPKIICHH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					JEEEEHNIMLB.Add(FAGMGGJEEDO.JEEEEHNIMLB);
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
			public int CalculateSize()
			{
				int num = 0;
				num += JEEEEHNIMLB.CalculateSize(ABBGDHOIOIM);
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
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						JEEEEHNIMLB.AddEntriesFrom(ref NJLELAOLJLP, ABBGDHOIOIM);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OIHKPKIICHH()
			{
			}
		}

		public sealed class MLKPCDNMHEN : IMessage<MLKPCDNMHEN>, IMessage, IEquatable<MLKPCDNMHEN>, IDeepCloneable<MLKPCDNMHEN>, IBufferMessage
		{
			public enum MFMHEBGPMBN
			{
				None,
				DelElems,
				ChangeElems,
				BirthElems,
				InteractUps,
				SoundElems
			}

			private static readonly MessageParser<MLKPCDNMHEN> MMNJJHHIGGP = new MessageParser<MLKPCDNMHEN>(() => new MLKPCDNMHEN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OOHBJHHJGGA = 1;

			public const int HAICPPBIIJG = 2;

			public const int DIHDINMOIIB = 3;

			public const int HPDEBLFBBLD = 4;

			public const int IAGOLCIFNJO = 5;

			private object ADCPJPLDBEE;

			private MFMHEBGPMBN FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<MLKPCDNMHEN> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => EFGBCNGCECE.AJBGJDMNCDO.NestedTypes.get_Item(9);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KLIMBCEBPNL FDDEJNJBIID
			{
				get
				{
					if (FMJKOJJGBMA != MFMHEBGPMBN.DelElems)
					{
						return null;
					}
					return (KLIMBCEBPNL)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MFMHEBGPMBN.DelElems : MFMHEBGPMBN.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PAPLJDEALDK JEHLDNKADFH
			{
				get
				{
					if (FMJKOJJGBMA != MFMHEBGPMBN.ChangeElems)
					{
						return null;
					}
					return (PAPLJDEALDK)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MFMHEBGPMBN.ChangeElems : MFMHEBGPMBN.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FLAJCJMBPJB CDNIGNNHPKN
			{
				get
				{
					if (FMJKOJJGBMA != MFMHEBGPMBN.BirthElems)
					{
						return null;
					}
					return (FLAJCJMBPJB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MFMHEBGPMBN.BirthElems : MFMHEBGPMBN.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HAIOIMOJAOP GLNFGFPLICC
			{
				get
				{
					if (FMJKOJJGBMA != MFMHEBGPMBN.InteractUps)
					{
						return null;
					}
					return (HAIOIMOJAOP)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MFMHEBGPMBN.InteractUps : MFMHEBGPMBN.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OIHKPKIICHH OMIMHJOIENA
			{
				get
				{
					if (FMJKOJJGBMA != MFMHEBGPMBN.SoundElems)
					{
						return null;
					}
					return (OIHKPKIICHH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MFMHEBGPMBN.SoundElems : MFMHEBGPMBN.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MFMHEBGPMBN OCBKOKIHDOB => FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MLKPCDNMHEN Clone()
			{
				return new MLKPCDNMHEN(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (FMJKOJJGBMA == MFMHEBGPMBN.DelElems)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(FDDEJNJBIID);
				}
				if (FMJKOJJGBMA == MFMHEBGPMBN.ChangeElems)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(JEHLDNKADFH);
				}
				if (FMJKOJJGBMA == MFMHEBGPMBN.BirthElems)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(CDNIGNNHPKN);
				}
				if (FMJKOJJGBMA == MFMHEBGPMBN.InteractUps)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(GLNFGFPLICC);
				}
				if (FMJKOJJGBMA == MFMHEBGPMBN.SoundElems)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(OMIMHJOIENA);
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
				if (FMJKOJJGBMA == MFMHEBGPMBN.DelElems)
				{
					num ^= FDDEJNJBIID.GetHashCode();
				}
				if (FMJKOJJGBMA == MFMHEBGPMBN.ChangeElems)
				{
					num ^= JEHLDNKADFH.GetHashCode();
				}
				if (FMJKOJJGBMA == MFMHEBGPMBN.BirthElems)
				{
					num ^= CDNIGNNHPKN.GetHashCode();
				}
				if (FMJKOJJGBMA == MFMHEBGPMBN.InteractUps)
				{
					num ^= GLNFGFPLICC.GetHashCode();
				}
				if (FMJKOJJGBMA == MFMHEBGPMBN.SoundElems)
				{
					num ^= OMIMHJOIENA.GetHashCode();
				}
				num ^= (int)FMJKOJJGBMA;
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
				return Equals(FAGMGGJEEDO as MLKPCDNMHEN);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (FMJKOJJGBMA == MFMHEBGPMBN.DelElems)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FDDEJNJBIID);
				}
				if (FMJKOJJGBMA == MFMHEBGPMBN.ChangeElems)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JEHLDNKADFH);
				}
				if (FMJKOJJGBMA == MFMHEBGPMBN.BirthElems)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CDNIGNNHPKN);
				}
				if (FMJKOJJGBMA == MFMHEBGPMBN.InteractUps)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(GLNFGFPLICC);
				}
				if (FMJKOJJGBMA == MFMHEBGPMBN.SoundElems)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OMIMHJOIENA);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(MLKPCDNMHEN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case MFMHEBGPMBN.DelElems:
					if (FDDEJNJBIID == null)
					{
						FDDEJNJBIID = new KLIMBCEBPNL();
					}
					FDDEJNJBIID.MergeFrom(FAGMGGJEEDO.FDDEJNJBIID);
					break;
				case MFMHEBGPMBN.ChangeElems:
					if (JEHLDNKADFH == null)
					{
						JEHLDNKADFH = new PAPLJDEALDK();
					}
					JEHLDNKADFH.MergeFrom(FAGMGGJEEDO.JEHLDNKADFH);
					break;
				case MFMHEBGPMBN.BirthElems:
					if (CDNIGNNHPKN == null)
					{
						CDNIGNNHPKN = new FLAJCJMBPJB();
					}
					CDNIGNNHPKN.MergeFrom(FAGMGGJEEDO.CDNIGNNHPKN);
					break;
				case MFMHEBGPMBN.InteractUps:
					if (GLNFGFPLICC == null)
					{
						GLNFGFPLICC = new HAIOIMOJAOP();
					}
					GLNFGFPLICC.MergeFrom(FAGMGGJEEDO.GLNFGFPLICC);
					break;
				case MFMHEBGPMBN.SoundElems:
					if (OMIMHJOIENA == null)
					{
						OMIMHJOIENA = new OIHKPKIICHH();
					}
					OMIMHJOIENA.MergeFrom(FAGMGGJEEDO.OMIMHJOIENA);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
					{
						KLIMBCEBPNL kLIMBCEBPNL = new KLIMBCEBPNL();
						if (FMJKOJJGBMA == MFMHEBGPMBN.DelElems)
						{
							kLIMBCEBPNL.MergeFrom(FDDEJNJBIID);
						}
						NJLELAOLJLP.ReadMessage(kLIMBCEBPNL);
						FDDEJNJBIID = kLIMBCEBPNL;
						break;
					}
					case 18u:
					{
						PAPLJDEALDK pAPLJDEALDK = new PAPLJDEALDK();
						if (FMJKOJJGBMA == MFMHEBGPMBN.ChangeElems)
						{
							pAPLJDEALDK.MergeFrom(JEHLDNKADFH);
						}
						NJLELAOLJLP.ReadMessage(pAPLJDEALDK);
						JEHLDNKADFH = pAPLJDEALDK;
						break;
					}
					case 26u:
					{
						FLAJCJMBPJB fLAJCJMBPJB = new FLAJCJMBPJB();
						if (FMJKOJJGBMA == MFMHEBGPMBN.BirthElems)
						{
							fLAJCJMBPJB.MergeFrom(CDNIGNNHPKN);
						}
						NJLELAOLJLP.ReadMessage(fLAJCJMBPJB);
						CDNIGNNHPKN = fLAJCJMBPJB;
						break;
					}
					case 34u:
					{
						HAIOIMOJAOP hAIOIMOJAOP = new HAIOIMOJAOP();
						if (FMJKOJJGBMA == MFMHEBGPMBN.InteractUps)
						{
							hAIOIMOJAOP.MergeFrom(GLNFGFPLICC);
						}
						NJLELAOLJLP.ReadMessage(hAIOIMOJAOP);
						GLNFGFPLICC = hAIOIMOJAOP;
						break;
					}
					case 42u:
					{
						OIHKPKIICHH oIHKPKIICHH = new OIHKPKIICHH();
						if (FMJKOJJGBMA == MFMHEBGPMBN.SoundElems)
						{
							oIHKPKIICHH.MergeFrom(OMIMHJOIENA);
						}
						NJLELAOLJLP.ReadMessage(oIHKPKIICHH);
						OMIMHJOIENA = oIHKPKIICHH;
						break;
					}
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MLKPCDNMHEN()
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MLKPCDNMHEN(MLKPCDNMHEN FAGMGGJEEDO)
				: this()
			{
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case MFMHEBGPMBN.DelElems:
					FDDEJNJBIID = FAGMGGJEEDO.FDDEJNJBIID.Clone();
					break;
				case MFMHEBGPMBN.ChangeElems:
					JEHLDNKADFH = FAGMGGJEEDO.JEHLDNKADFH.Clone();
					break;
				case MFMHEBGPMBN.BirthElems:
					CDNIGNNHPKN = FAGMGGJEEDO.CDNIGNNHPKN.Clone();
					break;
				case MFMHEBGPMBN.InteractUps:
					GLNFGFPLICC = FAGMGGJEEDO.GLNFGFPLICC.Clone();
					break;
				case MFMHEBGPMBN.SoundElems:
					OMIMHJOIENA = FAGMGGJEEDO.OMIMHJOIENA.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = MFMHEBGPMBN.None;
				ADCPJPLDBEE = null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(MLKPCDNMHEN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(FDDEJNJBIID, FAGMGGJEEDO.FDDEJNJBIID))
				{
					return false;
				}
				if (!object.Equals(JEHLDNKADFH, FAGMGGJEEDO.JEHLDNKADFH))
				{
					return false;
				}
				if (!object.Equals(CDNIGNNHPKN, FAGMGGJEEDO.CDNIGNNHPKN))
				{
					return false;
				}
				if (!object.Equals(GLNFGFPLICC, FAGMGGJEEDO.GLNFGFPLICC))
				{
					return false;
				}
				if (!object.Equals(OMIMHJOIENA, FAGMGGJEEDO.OMIMHJOIENA))
				{
					return false;
				}
				if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class HAIOIMOJAOP : IMessage<HAIOIMOJAOP>, IMessage, IEquatable<HAIOIMOJAOP>, IDeepCloneable<HAIOIMOJAOP>, IBufferMessage
		{
			private static readonly MessageParser<HAIOIMOJAOP> MMNJJHHIGGP = new MessageParser<HAIOIMOJAOP>(() => new HAIOIMOJAOP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int IIMIKGLADCD = 1;

			private static readonly FieldCodec<DGJLFHADLFC.CAIPNONDJJK.FAADKBIGABD> GLIHHBMFFJN = FieldCodec.ForMessage(10u, DGJLFHADLFC.CAIPNONDJJK.FAADKBIGABD.IDHIIDONIOL);

			private readonly RepeatedField<DGJLFHADLFC.CAIPNONDJJK.FAADKBIGABD> CKJMKLOBMDO = new RepeatedField<DGJLFHADLFC.CAIPNONDJJK.FAADKBIGABD>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HAIOIMOJAOP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EFGBCNGCECE.AJBGJDMNCDO.NestedTypes.get_Item(10);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<DGJLFHADLFC.CAIPNONDJJK.FAADKBIGABD> PAJKLPOFLFO => CKJMKLOBMDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HAIOIMOJAOP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!CKJMKLOBMDO.Equals(FAGMGGJEEDO.CKJMKLOBMDO))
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
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						CKJMKLOBMDO.AddEntriesFrom(ref NJLELAOLJLP, GLIHHBMFFJN);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= CKJMKLOBMDO.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HAIOIMOJAOP()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HAIOIMOJAOP);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				CKJMKLOBMDO.WriteTo(ref PIDKCNDGKEF, GLIHHBMFFJN);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HAIOIMOJAOP Clone()
			{
				return new HAIOIMOJAOP(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HAIOIMOJAOP(HAIOIMOJAOP FAGMGGJEEDO)
				: this()
			{
				CKJMKLOBMDO = FAGMGGJEEDO.CKJMKLOBMDO.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(HAIOIMOJAOP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					CKJMKLOBMDO.Add(FAGMGGJEEDO.CKJMKLOBMDO);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += CKJMKLOBMDO.CalculateSize(GLIHHBMFFJN);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<EFGBCNGCECE> MMNJJHHIGGP = new MessageParser<EFGBCNGCECE>(() => new EFGBCNGCECE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ECDBDDCMNCC = 1;

	private uint AEKCIDGHIOH;

	public const int OACBPLJDJHD = 2;

	private uint PGCNKAGBDLM;

	public const int JOAEAILAJOB = 3;

	private uint OKIPEOLILDG;

	public const int LDNOCDIOIHC = 4;

	private static readonly FieldCodec<uint> IJIFEMAIDGP = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> LACLHIECADI = new RepeatedField<uint>();

	public const int LOFHNOGJDOH = 5;

	private static readonly FieldCodec<DOPEEDDNIJF.IFGONIBCFOF> DEDLHPODICA = FieldCodec.ForMessage(42u, DOPEEDDNIJF.IFGONIBCFOF.IDHIIDONIOL);

	private readonly RepeatedField<DOPEEDDNIJF.IFGONIBCFOF> OJJFDOIGLPP = new RepeatedField<DOPEEDDNIJF.IFGONIBCFOF>();

	public const int EDLGMNOGDFB = 6;

	private static readonly FieldCodec<DGJLFHADLFC> OHEEJACHDHF = FieldCodec.ForMessage(50u, DGJLFHADLFC.IDHIIDONIOL);

	private readonly RepeatedField<DGJLFHADLFC> GFFALPCOPBO = new RepeatedField<DGJLFHADLFC>();

	public const int JPGLLBOHKLL = 7;

	private static readonly FieldCodec<DOPEEDDNIJF.MLKPCDNMHEN> IEDMFOLOLBN = FieldCodec.ForMessage(58u, DOPEEDDNIJF.MLKPCDNMHEN.IDHIIDONIOL);

	private readonly RepeatedField<DOPEEDDNIJF.MLKPCDNMHEN> CGMEBDNGHBD = new RepeatedField<DOPEEDDNIJF.MLKPCDNMHEN>();

	public const int IFDGBIKAIDP = 11;

	public const int BJPCGFDBFOA = 12;

	public const int LDEDPMCNDGJ = 13;

	public const int DJIKKEJLEOJ = 14;

	public const int FKGMDKGHBEJ = 15;

	public const int HGJOJEKJGCI = 16;

	public const int HNJLNPPADLH = 17;

	public const int KFKDFFEFFFO = 18;

	public const int LHJBCCHLLHB = 19;

	public const int APIJBEDIAMI = 20;

	public const int HDFPHLMDPAM = 21;

	public const int HPDEBLFBBLD = 22;

	public const int PBCOBLKCFNB = 8;

	private DOPEEDDNIJF.OPLFOLNPIOG EHHGDFBGLLJ;

	public const int AFGMHBGNJGJ = 9;

	private DOPEEDDNIJF.OPLFOLNPIOG PFKMENHJJGC;

	private object ADCPJPLDBEE;

	private KGIOLMLADBB FMJKOJJGBMA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EFGBCNGCECE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(117);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EKDIPJCKMFF
	{
		get
		{
			return AEKCIDGHIOH;
		}
		set
		{
			AEKCIDGHIOH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPAAPLGHKIO
	{
		get
		{
			return PGCNKAGBDLM;
		}
		set
		{
			PGCNKAGBDLM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AEHNFHLMEGG
	{
		get
		{
			return OKIPEOLILDG;
		}
		set
		{
			OKIPEOLILDG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public RepeatedField<uint> MNHAHEHAOPG => LACLHIECADI;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DOPEEDDNIJF.IFGONIBCFOF> CABMPIEELCM => OJJFDOIGLPP;

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DGJLFHADLFC> KFNMHJOJCOP => GFFALPCOPBO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<DOPEEDDNIJF.MLKPCDNMHEN> FDAHKFEJPBI => CGMEBDNGHBD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public uint BOEJKPDMCBH
	{
		get
		{
			if (FMJKOJJGBMA != KGIOLMLADBB.SkillId)
			{
				return 0u;
			}
			return (uint)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = KGIOLMLADBB.SkillId;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public DOPEEDDNIJF.IFGONIBCFOF DMLLCKODJPJ
	{
		get
		{
			if (FMJKOJJGBMA != KGIOLMLADBB.PropertyChange)
			{
				return null;
			}
			return (DOPEEDDNIJF.IFGONIBCFOF)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? KGIOLMLADBB.PropertyChange : KGIOLMLADBB.None);
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCBAIIPIBMH BEGGJMADLDC
	{
		get
		{
			if (FMJKOJJGBMA != KGIOLMLADBB.Pos)
			{
				return null;
			}
			return (FCBAIIPIBMH)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? KGIOLMLADBB.Pos : KGIOLMLADBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public uint EMPDGEHGJHE
	{
		get
		{
			if (FMJKOJJGBMA != KGIOLMLADBB.InteractId)
			{
				return 0u;
			}
			return (uint)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = KGIOLMLADBB.InteractId;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOPEEDDNIJF.JPLPHOBFAEB DBKCOPAHILK
	{
		get
		{
			if (FMJKOJJGBMA != KGIOLMLADBB.CreateElem)
			{
				return null;
			}
			return (DOPEEDDNIJF.JPLPHOBFAEB)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? KGIOLMLADBB.CreateElem : KGIOLMLADBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public uint MBKMLPEAIHL
	{
		get
		{
			if (FMJKOJJGBMA != KGIOLMLADBB.RemoveUnit)
			{
				return 0u;
			}
			return (uint)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = KGIOLMLADBB.RemoveUnit;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOPEEDDNIJF.LHEJECNCFDP MGENFCLAJHM
	{
		get
		{
			if (FMJKOJJGBMA != KGIOLMLADBB.AddBuff)
			{
				return null;
			}
			return (DOPEEDDNIJF.LHEJECNCFDP)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? KGIOLMLADBB.AddBuff : KGIOLMLADBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public DOPEEDDNIJF.LHEJECNCFDP LLKMDLBHLIO
	{
		get
		{
			if (FMJKOJJGBMA != KGIOLMLADBB.RemoveBuff)
			{
				return null;
			}
			return (DOPEEDDNIJF.LHEJECNCFDP)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? KGIOLMLADBB.RemoveBuff : KGIOLMLADBB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public uint BFNMHCFDELN
	{
		get
		{
			if (FMJKOJJGBMA != KGIOLMLADBB.State)
			{
				return 0u;
			}
			return (uint)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = KGIOLMLADBB.State;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KBJEEOMGKAI
	{
		get
		{
			if (FMJKOJJGBMA != KGIOLMLADBB.EnterBattle)
			{
				return false;
			}
			return (bool)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = KGIOLMLADBB.EnterBattle;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DGJLFHADLFC DAMCOCEBPJB
	{
		get
		{
			if (FMJKOJJGBMA != KGIOLMLADBB.Interaction)
			{
				return null;
			}
			return (DGJLFHADLFC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? KGIOLMLADBB.Interaction : KGIOLMLADBB.None);
		}
	}

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public DOPEEDDNIJF.HAIOIMOJAOP GLNFGFPLICC
	{
		get
		{
			if (FMJKOJJGBMA != KGIOLMLADBB.InteractUps)
			{
				return null;
			}
			return (DOPEEDDNIJF.HAIOIMOJAOP)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? KGIOLMLADBB.InteractUps : KGIOLMLADBB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOPEEDDNIJF.OPLFOLNPIOG GAFOABADINF
	{
		get
		{
			return EHHGDFBGLLJ;
		}
		set
		{
			EHHGDFBGLLJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DOPEEDDNIJF.OPLFOLNPIOG GPHDCFACILF
	{
		get
		{
			return PFKMENHJJGC;
		}
		set
		{
			PFKMENHJJGC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KGIOLMLADBB OCBKOKIHDOB => FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EFGBCNGCECE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EFGBCNGCECE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EKDIPJCKMFF != 0)
		{
			EKDIPJCKMFF = FAGMGGJEEDO.EKDIPJCKMFF;
		}
		if (FAGMGGJEEDO.KPAAPLGHKIO != 0)
		{
			KPAAPLGHKIO = FAGMGGJEEDO.KPAAPLGHKIO;
		}
		if (FAGMGGJEEDO.AEHNFHLMEGG != 0)
		{
			AEHNFHLMEGG = FAGMGGJEEDO.AEHNFHLMEGG;
		}
		LACLHIECADI.Add(FAGMGGJEEDO.LACLHIECADI);
		OJJFDOIGLPP.Add(FAGMGGJEEDO.OJJFDOIGLPP);
		GFFALPCOPBO.Add(FAGMGGJEEDO.GFFALPCOPBO);
		CGMEBDNGHBD.Add(FAGMGGJEEDO.CGMEBDNGHBD);
		if (FAGMGGJEEDO.EHHGDFBGLLJ != null)
		{
			if (EHHGDFBGLLJ == null)
			{
				GAFOABADINF = new DOPEEDDNIJF.OPLFOLNPIOG();
			}
			GAFOABADINF.MergeFrom(FAGMGGJEEDO.GAFOABADINF);
		}
		if (FAGMGGJEEDO.PFKMENHJJGC != null)
		{
			if (PFKMENHJJGC == null)
			{
				GPHDCFACILF = new DOPEEDDNIJF.OPLFOLNPIOG();
			}
			GPHDCFACILF.MergeFrom(FAGMGGJEEDO.GPHDCFACILF);
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case KGIOLMLADBB.SkillId:
			BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
			break;
		case KGIOLMLADBB.PropertyChange:
			if (DMLLCKODJPJ == null)
			{
				DMLLCKODJPJ = new DOPEEDDNIJF.IFGONIBCFOF();
			}
			DMLLCKODJPJ.MergeFrom(FAGMGGJEEDO.DMLLCKODJPJ);
			break;
		case KGIOLMLADBB.Pos:
			if (BEGGJMADLDC == null)
			{
				BEGGJMADLDC = new FCBAIIPIBMH();
			}
			BEGGJMADLDC.MergeFrom(FAGMGGJEEDO.BEGGJMADLDC);
			break;
		case KGIOLMLADBB.InteractId:
			EMPDGEHGJHE = FAGMGGJEEDO.EMPDGEHGJHE;
			break;
		case KGIOLMLADBB.CreateElem:
			if (DBKCOPAHILK == null)
			{
				DBKCOPAHILK = new DOPEEDDNIJF.JPLPHOBFAEB();
			}
			DBKCOPAHILK.MergeFrom(FAGMGGJEEDO.DBKCOPAHILK);
			break;
		case KGIOLMLADBB.RemoveUnit:
			MBKMLPEAIHL = FAGMGGJEEDO.MBKMLPEAIHL;
			break;
		case KGIOLMLADBB.AddBuff:
			if (MGENFCLAJHM == null)
			{
				MGENFCLAJHM = new DOPEEDDNIJF.LHEJECNCFDP();
			}
			MGENFCLAJHM.MergeFrom(FAGMGGJEEDO.MGENFCLAJHM);
			break;
		case KGIOLMLADBB.RemoveBuff:
			if (LLKMDLBHLIO == null)
			{
				LLKMDLBHLIO = new DOPEEDDNIJF.LHEJECNCFDP();
			}
			LLKMDLBHLIO.MergeFrom(FAGMGGJEEDO.LLKMDLBHLIO);
			break;
		case KGIOLMLADBB.State:
			BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			break;
		case KGIOLMLADBB.EnterBattle:
			KBJEEOMGKAI = FAGMGGJEEDO.KBJEEOMGKAI;
			break;
		case KGIOLMLADBB.Interaction:
			if (DAMCOCEBPJB == null)
			{
				DAMCOCEBPJB = new DGJLFHADLFC();
			}
			DAMCOCEBPJB.MergeFrom(FAGMGGJEEDO.DAMCOCEBPJB);
			break;
		case KGIOLMLADBB.InteractUps:
			if (GLNFGFPLICC == null)
			{
				GLNFGFPLICC = new DOPEEDDNIJF.HAIOIMOJAOP();
			}
			GLNFGFPLICC.MergeFrom(FAGMGGJEEDO.GLNFGFPLICC);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EFGBCNGCECE(EFGBCNGCECE FAGMGGJEEDO)
		: this()
	{
		AEKCIDGHIOH = FAGMGGJEEDO.AEKCIDGHIOH;
		PGCNKAGBDLM = FAGMGGJEEDO.PGCNKAGBDLM;
		OKIPEOLILDG = FAGMGGJEEDO.OKIPEOLILDG;
		LACLHIECADI = FAGMGGJEEDO.LACLHIECADI.Clone();
		OJJFDOIGLPP = FAGMGGJEEDO.OJJFDOIGLPP.Clone();
		GFFALPCOPBO = FAGMGGJEEDO.GFFALPCOPBO.Clone();
		CGMEBDNGHBD = FAGMGGJEEDO.CGMEBDNGHBD.Clone();
		EHHGDFBGLLJ = ((FAGMGGJEEDO.EHHGDFBGLLJ != null) ? FAGMGGJEEDO.EHHGDFBGLLJ.Clone() : null);
		PFKMENHJJGC = ((FAGMGGJEEDO.PFKMENHJJGC != null) ? FAGMGGJEEDO.PFKMENHJJGC.Clone() : null);
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case KGIOLMLADBB.SkillId:
			BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
			break;
		case KGIOLMLADBB.PropertyChange:
			DMLLCKODJPJ = FAGMGGJEEDO.DMLLCKODJPJ.Clone();
			break;
		case KGIOLMLADBB.Pos:
			BEGGJMADLDC = FAGMGGJEEDO.BEGGJMADLDC.Clone();
			break;
		case KGIOLMLADBB.InteractId:
			EMPDGEHGJHE = FAGMGGJEEDO.EMPDGEHGJHE;
			break;
		case KGIOLMLADBB.CreateElem:
			DBKCOPAHILK = FAGMGGJEEDO.DBKCOPAHILK.Clone();
			break;
		case KGIOLMLADBB.RemoveUnit:
			MBKMLPEAIHL = FAGMGGJEEDO.MBKMLPEAIHL;
			break;
		case KGIOLMLADBB.AddBuff:
			MGENFCLAJHM = FAGMGGJEEDO.MGENFCLAJHM.Clone();
			break;
		case KGIOLMLADBB.RemoveBuff:
			LLKMDLBHLIO = FAGMGGJEEDO.LLKMDLBHLIO.Clone();
			break;
		case KGIOLMLADBB.State:
			BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			break;
		case KGIOLMLADBB.EnterBattle:
			KBJEEOMGKAI = FAGMGGJEEDO.KBJEEOMGKAI;
			break;
		case KGIOLMLADBB.Interaction:
			DAMCOCEBPJB = FAGMGGJEEDO.DAMCOCEBPJB.Clone();
			break;
		case KGIOLMLADBB.InteractUps:
			GLNFGFPLICC = FAGMGGJEEDO.GLNFGFPLICC.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EKDIPJCKMFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EKDIPJCKMFF);
		}
		if (KPAAPLGHKIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KPAAPLGHKIO);
		}
		if (AEHNFHLMEGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AEHNFHLMEGG);
		}
		LACLHIECADI.WriteTo(ref PIDKCNDGKEF, IJIFEMAIDGP);
		OJJFDOIGLPP.WriteTo(ref PIDKCNDGKEF, DEDLHPODICA);
		GFFALPCOPBO.WriteTo(ref PIDKCNDGKEF, OHEEJACHDHF);
		CGMEBDNGHBD.WriteTo(ref PIDKCNDGKEF, IEDMFOLOLBN);
		if (EHHGDFBGLLJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(GAFOABADINF);
		}
		if (PFKMENHJJGC != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(GPHDCFACILF);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.SkillId)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.PropertyChange)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(DMLLCKODJPJ);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.Pos)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(BEGGJMADLDC);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.InteractId)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(EMPDGEHGJHE);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.CreateElem)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(DBKCOPAHILK);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.RemoveUnit)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(MBKMLPEAIHL);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.AddBuff)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(MGENFCLAJHM);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.RemoveBuff)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(LLKMDLBHLIO);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.State)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(BFNMHCFDELN);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.EnterBattle)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteBool(KBJEEOMGKAI);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.Interaction)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteMessage(DAMCOCEBPJB);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.InteractUps)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteMessage(GLNFGFPLICC);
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
		if (EKDIPJCKMFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKDIPJCKMFF);
		}
		if (KPAAPLGHKIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPAAPLGHKIO);
		}
		if (AEHNFHLMEGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEHNFHLMEGG);
		}
		num += LACLHIECADI.CalculateSize(IJIFEMAIDGP);
		num += OJJFDOIGLPP.CalculateSize(DEDLHPODICA);
		num += GFFALPCOPBO.CalculateSize(OHEEJACHDHF);
		num += CGMEBDNGHBD.CalculateSize(IEDMFOLOLBN);
		if (FMJKOJJGBMA == KGIOLMLADBB.SkillId)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.PropertyChange)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DMLLCKODJPJ);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.Pos)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BEGGJMADLDC);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.InteractId)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMPDGEHGJHE);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.CreateElem)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DBKCOPAHILK);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.RemoveUnit)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MBKMLPEAIHL);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.AddBuff)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MGENFCLAJHM);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.RemoveBuff)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LLKMDLBHLIO);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.State)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BFNMHCFDELN);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.EnterBattle)
		{
			num += 3;
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.Interaction)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DAMCOCEBPJB);
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.InteractUps)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GLNFGFPLICC);
		}
		if (EHHGDFBGLLJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GAFOABADINF);
		}
		if (PFKMENHJJGC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GPHDCFACILF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EFGBCNGCECE Clone()
	{
		return new EFGBCNGCECE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EKDIPJCKMFF != 0)
		{
			num ^= EKDIPJCKMFF.GetHashCode();
		}
		if (KPAAPLGHKIO != 0)
		{
			num ^= KPAAPLGHKIO.GetHashCode();
		}
		if (AEHNFHLMEGG != 0)
		{
			num ^= AEHNFHLMEGG.GetHashCode();
		}
		num ^= LACLHIECADI.GetHashCode();
		num ^= OJJFDOIGLPP.GetHashCode();
		num ^= GFFALPCOPBO.GetHashCode();
		num ^= CGMEBDNGHBD.GetHashCode();
		if (FMJKOJJGBMA == KGIOLMLADBB.SkillId)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.PropertyChange)
		{
			num ^= DMLLCKODJPJ.GetHashCode();
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.Pos)
		{
			num ^= BEGGJMADLDC.GetHashCode();
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.InteractId)
		{
			num ^= EMPDGEHGJHE.GetHashCode();
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.CreateElem)
		{
			num ^= DBKCOPAHILK.GetHashCode();
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.RemoveUnit)
		{
			num ^= MBKMLPEAIHL.GetHashCode();
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.AddBuff)
		{
			num ^= MGENFCLAJHM.GetHashCode();
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.RemoveBuff)
		{
			num ^= LLKMDLBHLIO.GetHashCode();
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.State)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.EnterBattle)
		{
			num ^= KBJEEOMGKAI.GetHashCode();
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.Interaction)
		{
			num ^= DAMCOCEBPJB.GetHashCode();
		}
		if (FMJKOJJGBMA == KGIOLMLADBB.InteractUps)
		{
			num ^= GLNFGFPLICC.GetHashCode();
		}
		if (EHHGDFBGLLJ != null)
		{
			num ^= GAFOABADINF.GetHashCode();
		}
		if (PFKMENHJJGC != null)
		{
			num ^= GPHDCFACILF.GetHashCode();
		}
		num ^= (int)FMJKOJJGBMA;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EFGBCNGCECE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EKDIPJCKMFF != FAGMGGJEEDO.EKDIPJCKMFF)
		{
			return false;
		}
		if (KPAAPLGHKIO != FAGMGGJEEDO.KPAAPLGHKIO)
		{
			return false;
		}
		if (AEHNFHLMEGG != FAGMGGJEEDO.AEHNFHLMEGG)
		{
			return false;
		}
		if (!LACLHIECADI.Equals(FAGMGGJEEDO.LACLHIECADI))
		{
			return false;
		}
		if (!OJJFDOIGLPP.Equals(FAGMGGJEEDO.OJJFDOIGLPP))
		{
			return false;
		}
		if (!GFFALPCOPBO.Equals(FAGMGGJEEDO.GFFALPCOPBO))
		{
			return false;
		}
		if (!CGMEBDNGHBD.Equals(FAGMGGJEEDO.CGMEBDNGHBD))
		{
			return false;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (!object.Equals(DMLLCKODJPJ, FAGMGGJEEDO.DMLLCKODJPJ))
		{
			return false;
		}
		if (!object.Equals(BEGGJMADLDC, FAGMGGJEEDO.BEGGJMADLDC))
		{
			return false;
		}
		if (EMPDGEHGJHE != FAGMGGJEEDO.EMPDGEHGJHE)
		{
			return false;
		}
		if (!object.Equals(DBKCOPAHILK, FAGMGGJEEDO.DBKCOPAHILK))
		{
			return false;
		}
		if (MBKMLPEAIHL != FAGMGGJEEDO.MBKMLPEAIHL)
		{
			return false;
		}
		if (!object.Equals(MGENFCLAJHM, FAGMGGJEEDO.MGENFCLAJHM))
		{
			return false;
		}
		if (!object.Equals(LLKMDLBHLIO, FAGMGGJEEDO.LLKMDLBHLIO))
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (KBJEEOMGKAI != FAGMGGJEEDO.KBJEEOMGKAI)
		{
			return false;
		}
		if (!object.Equals(DAMCOCEBPJB, FAGMGGJEEDO.DAMCOCEBPJB))
		{
			return false;
		}
		if (!object.Equals(GLNFGFPLICC, FAGMGGJEEDO.GLNFGFPLICC))
		{
			return false;
		}
		if (!object.Equals(GAFOABADINF, FAGMGGJEEDO.GAFOABADINF))
		{
			return false;
		}
		if (!object.Equals(GPHDCFACILF, FAGMGGJEEDO.GPHDCFACILF))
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
				EKDIPJCKMFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KPAAPLGHKIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AEHNFHLMEGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				LACLHIECADI.AddEntriesFrom(ref NJLELAOLJLP, IJIFEMAIDGP);
				break;
			case 42u:
				OJJFDOIGLPP.AddEntriesFrom(ref NJLELAOLJLP, DEDLHPODICA);
				break;
			case 50u:
				GFFALPCOPBO.AddEntriesFrom(ref NJLELAOLJLP, OHEEJACHDHF);
				break;
			case 58u:
				CGMEBDNGHBD.AddEntriesFrom(ref NJLELAOLJLP, IEDMFOLOLBN);
				break;
			case 66u:
				if (EHHGDFBGLLJ == null)
				{
					GAFOABADINF = new DOPEEDDNIJF.OPLFOLNPIOG();
				}
				NJLELAOLJLP.ReadMessage(GAFOABADINF);
				break;
			case 74u:
				if (PFKMENHJJGC == null)
				{
					GPHDCFACILF = new DOPEEDDNIJF.OPLFOLNPIOG();
				}
				NJLELAOLJLP.ReadMessage(GPHDCFACILF);
				break;
			case 88u:
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
			{
				DOPEEDDNIJF.IFGONIBCFOF iFGONIBCFOF = new DOPEEDDNIJF.IFGONIBCFOF();
				if (FMJKOJJGBMA == KGIOLMLADBB.PropertyChange)
				{
					iFGONIBCFOF.MergeFrom(DMLLCKODJPJ);
				}
				NJLELAOLJLP.ReadMessage(iFGONIBCFOF);
				DMLLCKODJPJ = iFGONIBCFOF;
				break;
			}
			case 106u:
			{
				FCBAIIPIBMH fCBAIIPIBMH = new FCBAIIPIBMH();
				if (FMJKOJJGBMA == KGIOLMLADBB.Pos)
				{
					fCBAIIPIBMH.MergeFrom(BEGGJMADLDC);
				}
				NJLELAOLJLP.ReadMessage(fCBAIIPIBMH);
				BEGGJMADLDC = fCBAIIPIBMH;
				break;
			}
			case 112u:
				EMPDGEHGJHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
			{
				DOPEEDDNIJF.JPLPHOBFAEB jPLPHOBFAEB = new DOPEEDDNIJF.JPLPHOBFAEB();
				if (FMJKOJJGBMA == KGIOLMLADBB.CreateElem)
				{
					jPLPHOBFAEB.MergeFrom(DBKCOPAHILK);
				}
				NJLELAOLJLP.ReadMessage(jPLPHOBFAEB);
				DBKCOPAHILK = jPLPHOBFAEB;
				break;
			}
			case 128u:
				MBKMLPEAIHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 138u:
			{
				DOPEEDDNIJF.LHEJECNCFDP lHEJECNCFDP2 = new DOPEEDDNIJF.LHEJECNCFDP();
				if (FMJKOJJGBMA == KGIOLMLADBB.AddBuff)
				{
					lHEJECNCFDP2.MergeFrom(MGENFCLAJHM);
				}
				NJLELAOLJLP.ReadMessage(lHEJECNCFDP2);
				MGENFCLAJHM = lHEJECNCFDP2;
				break;
			}
			case 146u:
			{
				DOPEEDDNIJF.LHEJECNCFDP lHEJECNCFDP = new DOPEEDDNIJF.LHEJECNCFDP();
				if (FMJKOJJGBMA == KGIOLMLADBB.RemoveBuff)
				{
					lHEJECNCFDP.MergeFrom(LLKMDLBHLIO);
				}
				NJLELAOLJLP.ReadMessage(lHEJECNCFDP);
				LLKMDLBHLIO = lHEJECNCFDP;
				break;
			}
			case 152u:
				BFNMHCFDELN = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				KBJEEOMGKAI = NJLELAOLJLP.ReadBool();
				break;
			case 170u:
			{
				DGJLFHADLFC dGJLFHADLFC = new DGJLFHADLFC();
				if (FMJKOJJGBMA == KGIOLMLADBB.Interaction)
				{
					dGJLFHADLFC.MergeFrom(DAMCOCEBPJB);
				}
				NJLELAOLJLP.ReadMessage(dGJLFHADLFC);
				DAMCOCEBPJB = dGJLFHADLFC;
				break;
			}
			case 178u:
			{
				DOPEEDDNIJF.HAIOIMOJAOP hAIOIMOJAOP = new DOPEEDDNIJF.HAIOIMOJAOP();
				if (FMJKOJJGBMA == KGIOLMLADBB.InteractUps)
				{
					hAIOIMOJAOP.MergeFrom(GLNFGFPLICC);
				}
				NJLELAOLJLP.ReadMessage(hAIOIMOJAOP);
				GLNFGFPLICC = hAIOIMOJAOP;
				break;
			}
			}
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
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = KGIOLMLADBB.None;
		ADCPJPLDBEE = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EFGBCNGCECE()
	{
	}
}
