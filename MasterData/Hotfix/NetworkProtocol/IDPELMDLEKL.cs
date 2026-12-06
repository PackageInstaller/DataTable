using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IDPELMDLEKL : IMessage<IDPELMDLEKL>, IMessage, IEquatable<IDPELMDLEKL>, IDeepCloneable<IDPELMDLEKL>, IBufferMessage
{
	public enum JJLBKGHEHDI
	{
		None = 0,
		Furiture = 5,
		Handmade = 6,
		WhiteHandmade = 7,
		Magnet = 8,
		MayMagnet = 9
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class MOAJAJNHDAJ
	{
		public sealed class GFEAFOGAONO : IMessage<GFEAFOGAONO>, IMessage, IEquatable<GFEAFOGAONO>, IDeepCloneable<GFEAFOGAONO>, IBufferMessage
		{
			private static readonly MessageParser<GFEAFOGAONO> MMNJJHHIGGP = new MessageParser<GFEAFOGAONO>(() => new GFEAFOGAONO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MACJLICBCIE = 1;

			private uint KANAKEFNKGL;

			public const int ACGHGLLJJJP = 2;

			private uint LNHPJJNENCC;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<GFEAFOGAONO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => IDPELMDLEKL.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint IPHJHNCCIPG
			{
				get
				{
					return KANAKEFNKGL;
				}
				set
				{
					KANAKEFNKGL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint CBNANIEIDMO
			{
				get
				{
					return LNHPJJNENCC;
				}
				set
				{
					LNHPJJNENCC = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GFEAFOGAONO);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (IPHJHNCCIPG != 0)
				{
					num ^= IPHJHNCCIPG.GetHashCode();
				}
				if (CBNANIEIDMO != 0)
				{
					num ^= CBNANIEIDMO.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(GFEAFOGAONO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.IPHJHNCCIPG != 0)
					{
						IPHJHNCCIPG = FAGMGGJEEDO.IPHJHNCCIPG;
					}
					if (FAGMGGJEEDO.CBNANIEIDMO != 0)
					{
						CBNANIEIDMO = FAGMGGJEEDO.CBNANIEIDMO;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (IPHJHNCCIPG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(IPHJHNCCIPG);
				}
				if (CBNANIEIDMO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(CBNANIEIDMO);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (IPHJHNCCIPG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IPHJHNCCIPG);
				}
				if (CBNANIEIDMO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CBNANIEIDMO);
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
			public GFEAFOGAONO()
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GFEAFOGAONO(GFEAFOGAONO FAGMGGJEEDO)
				: this()
			{
				KANAKEFNKGL = FAGMGGJEEDO.KANAKEFNKGL;
				LNHPJJNENCC = FAGMGGJEEDO.LNHPJJNENCC;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(GFEAFOGAONO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (IPHJHNCCIPG != FAGMGGJEEDO.IPHJHNCCIPG)
				{
					return false;
				}
				if (CBNANIEIDMO != FAGMGGJEEDO.CBNANIEIDMO)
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
						IPHJHNCCIPG = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						CBNANIEIDMO = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GFEAFOGAONO Clone()
			{
				return new GFEAFOGAONO(this);
			}
		}

		public sealed class FHNJGMNJNPD : IMessage<FHNJGMNJNPD>, IMessage, IEquatable<FHNJGMNJNPD>, IDeepCloneable<FHNJGMNJNPD>, IBufferMessage
		{
			private static readonly MessageParser<FHNJGMNJNPD> MMNJJHHIGGP = new MessageParser<FHNJGMNJNPD>(() => new FHNJGMNJNPD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KHNKJFHHPAO = 1;

			private uint JPEACKOPFCP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<FHNJGMNJNPD> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => IDPELMDLEKL.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint GCOIMLPPGIH
			{
				get
				{
					return JPEACKOPFCP;
				}
				set
				{
					JPEACKOPFCP = value;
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
			public void MergeFrom(FHNJGMNJNPD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.GCOIMLPPGIH != 0)
					{
						GCOIMLPPGIH = FAGMGGJEEDO.GCOIMLPPGIH;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FHNJGMNJNPD Clone()
			{
				return new FHNJGMNJNPD(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FHNJGMNJNPD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GCOIMLPPGIH != FAGMGGJEEDO.GCOIMLPPGIH)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FHNJGMNJNPD);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FHNJGMNJNPD(FHNJGMNJNPD FAGMGGJEEDO)
				: this()
			{
				JPEACKOPFCP = FAGMGGJEEDO.JPEACKOPFCP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FHNJGMNJNPD()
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
				if (GCOIMLPPGIH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GCOIMLPPGIH);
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
				if (GCOIMLPPGIH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(GCOIMLPPGIH);
				}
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
					if (num != 8)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						GCOIMLPPGIH = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (GCOIMLPPGIH != 0)
				{
					num ^= GCOIMLPPGIH.GetHashCode();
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
		}

		public sealed class HENHBNLODJL : IMessage<HENHBNLODJL>, IMessage, IEquatable<HENHBNLODJL>, IDeepCloneable<HENHBNLODJL>, IBufferMessage
		{
			private static readonly MessageParser<HENHBNLODJL> MMNJJHHIGGP = new MessageParser<HENHBNLODJL>(() => new HENHBNLODJL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CJKNAADOOHC = 1;

			private uint MEOKILPIJBK;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HENHBNLODJL> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => IDPELMDLEKL.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint ACIBPBNJPFD
			{
				get
				{
					return MEOKILPIJBK;
				}
				set
				{
					MEOKILPIJBK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (ACIBPBNJPFD != 0)
				{
					num ^= ACIBPBNJPFD.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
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
					if (num != 8)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HENHBNLODJL(HENHBNLODJL FAGMGGJEEDO)
				: this()
			{
				MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(HENHBNLODJL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
					{
						ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HENHBNLODJL);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HENHBNLODJL Clone()
			{
				return new HENHBNLODJL(this);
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
				if (ACIBPBNJPFD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HENHBNLODJL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HENHBNLODJL()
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
				if (ACIBPBNJPFD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class FEJOGPDJJGB : IMessage<FEJOGPDJJGB>, IMessage, IEquatable<FEJOGPDJJGB>, IDeepCloneable<FEJOGPDJJGB>, IBufferMessage
		{
			private static readonly MessageParser<FEJOGPDJJGB> MMNJJHHIGGP = new MessageParser<FEJOGPDJJGB>(() => new FEJOGPDJJGB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MLIJALMOODK = 1;

			private uint OOPFIGDPJFP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<FEJOGPDJJGB> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => IDPELMDLEKL.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BHKLIAFGFBL
			{
				get
				{
					return OOPFIGDPJFP;
				}
				set
				{
					OOPFIGDPJFP = value;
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
				return Equals(FAGMGGJEEDO as FEJOGPDJJGB);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FEJOGPDJJGB()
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
			public FEJOGPDJJGB(FEJOGPDJJGB FAGMGGJEEDO)
				: this()
			{
				OOPFIGDPJFP = FAGMGGJEEDO.OOPFIGDPJFP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BHKLIAFGFBL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BHKLIAFGFBL);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FEJOGPDJJGB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BHKLIAFGFBL != 0)
					{
						BHKLIAFGFBL = FAGMGGJEEDO.BHKLIAFGFBL;
					}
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
					if (num != 8)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						BHKLIAFGFBL = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (BHKLIAFGFBL != 0)
				{
					num ^= BHKLIAFGFBL.GetHashCode();
				}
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
				if (BHKLIAFGFBL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BHKLIAFGFBL);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FEJOGPDJJGB Clone()
			{
				return new FEJOGPDJJGB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FEJOGPDJJGB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BHKLIAFGFBL != FAGMGGJEEDO.BHKLIAFGFBL)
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

		public sealed class GGDGEIAABBI : IMessage<GGDGEIAABBI>, IMessage, IEquatable<GGDGEIAABBI>, IDeepCloneable<GGDGEIAABBI>, IBufferMessage
		{
			private static readonly MessageParser<GGDGEIAABBI> MMNJJHHIGGP = new MessageParser<GGDGEIAABBI>(() => new GGDGEIAABBI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CJKNAADOOHC = 1;

			private uint MEOKILPIJBK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<GGDGEIAABBI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => IDPELMDLEKL.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint ACIBPBNJPFD
			{
				get
				{
					return MEOKILPIJBK;
				}
				set
				{
					MEOKILPIJBK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(GGDGEIAABBI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GGDGEIAABBI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (ACIBPBNJPFD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(GGDGEIAABBI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
					{
						ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GGDGEIAABBI(GGDGEIAABBI FAGMGGJEEDO)
				: this()
			{
				MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
					}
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
			public override int GetHashCode()
			{
				int num = 1;
				if (ACIBPBNJPFD != 0)
				{
					num ^= ACIBPBNJPFD.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GGDGEIAABBI Clone()
			{
				return new GGDGEIAABBI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GGDGEIAABBI()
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (ACIBPBNJPFD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}
	}

	private static readonly MessageParser<IDPELMDLEKL> MMNJJHHIGGP = new MessageParser<IDPELMDLEKL>(() => new IDPELMDLEKL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private ELHLBADIADN GCMIOPOCHGH;

	public const int AEKPLBEDAPD = 2;

	private uint AJMGGEMPIJG;

	public const int LPPNKIMBNHB = 3;

	private float NMMHJLFEBGL;

	public const int CAICMIEJBCI = 4;

	private uint BJAJPHABFOH;

	public const int OMJJNLFIKNN = 5;

	public const int IBJFOJOJCPA = 6;

	public const int INOLHENPJEJ = 7;

	public const int MGADKBDCMJF = 8;

	public const int PFPNFKKNGPB = 9;

	private object HCBJODBMHIK;

	private JJLBKGHEHDI NOAPHPOPBCF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IDPELMDLEKL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ELHLBADIADN NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PLEEDILDINE
	{
		get
		{
			return AJMGGEMPIJG;
		}
		set
		{
			AJMGGEMPIJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float AOHJHBNOAIM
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MFIOLNEKLBA
	{
		get
		{
			return BJAJPHABFOH;
		}
		set
		{
			BJAJPHABFOH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MOAJAJNHDAJ.GFEAFOGAONO HFJNDOENKJK
	{
		get
		{
			if (NOAPHPOPBCF != JJLBKGHEHDI.Furiture)
			{
				return null;
			}
			return (MOAJAJNHDAJ.GFEAFOGAONO)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? JJLBKGHEHDI.Furiture : JJLBKGHEHDI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MOAJAJNHDAJ.FHNJGMNJNPD ONGIJBPKOLF
	{
		get
		{
			if (NOAPHPOPBCF != JJLBKGHEHDI.Handmade)
			{
				return null;
			}
			return (MOAJAJNHDAJ.FHNJGMNJNPD)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? JJLBKGHEHDI.Handmade : JJLBKGHEHDI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MOAJAJNHDAJ.HENHBNLODJL ABAMODMLFOF
	{
		get
		{
			if (NOAPHPOPBCF != JJLBKGHEHDI.WhiteHandmade)
			{
				return null;
			}
			return (MOAJAJNHDAJ.HENHBNLODJL)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? JJLBKGHEHDI.WhiteHandmade : JJLBKGHEHDI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MOAJAJNHDAJ.FEJOGPDJJGB FLCNJMLKNBP
	{
		get
		{
			if (NOAPHPOPBCF != JJLBKGHEHDI.Magnet)
			{
				return null;
			}
			return (MOAJAJNHDAJ.FEJOGPDJJGB)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? JJLBKGHEHDI.Magnet : JJLBKGHEHDI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MOAJAJNHDAJ.GGDGEIAABBI GAGOFEBALGB
	{
		get
		{
			if (NOAPHPOPBCF != JJLBKGHEHDI.MayMagnet)
			{
				return null;
			}
			return (MOAJAJNHDAJ.GGDGEIAABBI)HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
			NOAPHPOPBCF = ((value != null) ? JJLBKGHEHDI.MayMagnet : JJLBKGHEHDI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JJLBKGHEHDI LGIKIKHMCCN => NOAPHPOPBCF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != ELHLBADIADN.Furiture)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (PLEEDILDINE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PLEEDILDINE);
		}
		if (AOHJHBNOAIM != 0f)
		{
			PIDKCNDGKEF.WriteRawTag(29);
			PIDKCNDGKEF.WriteFloat(AOHJHBNOAIM);
		}
		if (MFIOLNEKLBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MFIOLNEKLBA);
		}
		if (NOAPHPOPBCF == JJLBKGHEHDI.Furiture)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(HFJNDOENKJK);
		}
		if (NOAPHPOPBCF == JJLBKGHEHDI.Handmade)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(ONGIJBPKOLF);
		}
		if (NOAPHPOPBCF == JJLBKGHEHDI.WhiteHandmade)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(ABAMODMLFOF);
		}
		if (NOAPHPOPBCF == JJLBKGHEHDI.Magnet)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(FLCNJMLKNBP);
		}
		if (NOAPHPOPBCF == JJLBKGHEHDI.MayMagnet)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(GAGOFEBALGB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDPELMDLEKL Clone()
	{
		return new IDPELMDLEKL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != ELHLBADIADN.Furiture)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (PLEEDILDINE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLEEDILDINE);
		}
		if (AOHJHBNOAIM != 0f)
		{
			num += 5;
		}
		if (MFIOLNEKLBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFIOLNEKLBA);
		}
		if (NOAPHPOPBCF == JJLBKGHEHDI.Furiture)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HFJNDOENKJK);
		}
		if (NOAPHPOPBCF == JJLBKGHEHDI.Handmade)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ONGIJBPKOLF);
		}
		if (NOAPHPOPBCF == JJLBKGHEHDI.WhiteHandmade)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ABAMODMLFOF);
		}
		if (NOAPHPOPBCF == JJLBKGHEHDI.Magnet)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FLCNJMLKNBP);
		}
		if (NOAPHPOPBCF == JJLBKGHEHDI.MayMagnet)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GAGOFEBALGB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDPELMDLEKL(IDPELMDLEKL FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		AJMGGEMPIJG = FAGMGGJEEDO.AJMGGEMPIJG;
		NMMHJLFEBGL = FAGMGGJEEDO.NMMHJLFEBGL;
		BJAJPHABFOH = FAGMGGJEEDO.BJAJPHABFOH;
		switch (FAGMGGJEEDO.LGIKIKHMCCN)
		{
		case JJLBKGHEHDI.Furiture:
			HFJNDOENKJK = FAGMGGJEEDO.HFJNDOENKJK.Clone();
			break;
		case JJLBKGHEHDI.Handmade:
			ONGIJBPKOLF = FAGMGGJEEDO.ONGIJBPKOLF.Clone();
			break;
		case JJLBKGHEHDI.WhiteHandmade:
			ABAMODMLFOF = FAGMGGJEEDO.ABAMODMLFOF.Clone();
			break;
		case JJLBKGHEHDI.Magnet:
			FLCNJMLKNBP = FAGMGGJEEDO.FLCNJMLKNBP.Clone();
			break;
		case JJLBKGHEHDI.MayMagnet:
			GAGOFEBALGB = FAGMGGJEEDO.GAGOFEBALGB.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDPELMDLEKL()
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
				NLCEOGLCJCH = (ELHLBADIADN)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				PLEEDILDINE = NJLELAOLJLP.ReadUInt32();
				break;
			case 29u:
				AOHJHBNOAIM = NJLELAOLJLP.ReadFloat();
				break;
			case 32u:
				MFIOLNEKLBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
			{
				MOAJAJNHDAJ.GFEAFOGAONO gFEAFOGAONO = new MOAJAJNHDAJ.GFEAFOGAONO();
				if (NOAPHPOPBCF == JJLBKGHEHDI.Furiture)
				{
					gFEAFOGAONO.MergeFrom(HFJNDOENKJK);
				}
				NJLELAOLJLP.ReadMessage(gFEAFOGAONO);
				HFJNDOENKJK = gFEAFOGAONO;
				break;
			}
			case 50u:
			{
				MOAJAJNHDAJ.FHNJGMNJNPD fHNJGMNJNPD = new MOAJAJNHDAJ.FHNJGMNJNPD();
				if (NOAPHPOPBCF == JJLBKGHEHDI.Handmade)
				{
					fHNJGMNJNPD.MergeFrom(ONGIJBPKOLF);
				}
				NJLELAOLJLP.ReadMessage(fHNJGMNJNPD);
				ONGIJBPKOLF = fHNJGMNJNPD;
				break;
			}
			case 58u:
			{
				MOAJAJNHDAJ.HENHBNLODJL hENHBNLODJL = new MOAJAJNHDAJ.HENHBNLODJL();
				if (NOAPHPOPBCF == JJLBKGHEHDI.WhiteHandmade)
				{
					hENHBNLODJL.MergeFrom(ABAMODMLFOF);
				}
				NJLELAOLJLP.ReadMessage(hENHBNLODJL);
				ABAMODMLFOF = hENHBNLODJL;
				break;
			}
			case 66u:
			{
				MOAJAJNHDAJ.FEJOGPDJJGB fEJOGPDJJGB = new MOAJAJNHDAJ.FEJOGPDJJGB();
				if (NOAPHPOPBCF == JJLBKGHEHDI.Magnet)
				{
					fEJOGPDJJGB.MergeFrom(FLCNJMLKNBP);
				}
				NJLELAOLJLP.ReadMessage(fEJOGPDJJGB);
				FLCNJMLKNBP = fEJOGPDJJGB;
				break;
			}
			case 74u:
			{
				MOAJAJNHDAJ.GGDGEIAABBI gGDGEIAABBI = new MOAJAJNHDAJ.GGDGEIAABBI();
				if (NOAPHPOPBCF == JJLBKGHEHDI.MayMagnet)
				{
					gGDGEIAABBI.MergeFrom(GAGOFEBALGB);
				}
				NJLELAOLJLP.ReadMessage(gGDGEIAABBI);
				GAGOFEBALGB = gGDGEIAABBI;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IDPELMDLEKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != ELHLBADIADN.Furiture)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.PLEEDILDINE != 0)
		{
			PLEEDILDINE = FAGMGGJEEDO.PLEEDILDINE;
		}
		if (FAGMGGJEEDO.AOHJHBNOAIM != 0f)
		{
			AOHJHBNOAIM = FAGMGGJEEDO.AOHJHBNOAIM;
		}
		if (FAGMGGJEEDO.MFIOLNEKLBA != 0)
		{
			MFIOLNEKLBA = FAGMGGJEEDO.MFIOLNEKLBA;
		}
		switch (FAGMGGJEEDO.LGIKIKHMCCN)
		{
		case JJLBKGHEHDI.Furiture:
			if (HFJNDOENKJK == null)
			{
				HFJNDOENKJK = new MOAJAJNHDAJ.GFEAFOGAONO();
			}
			HFJNDOENKJK.MergeFrom(FAGMGGJEEDO.HFJNDOENKJK);
			break;
		case JJLBKGHEHDI.Handmade:
			if (ONGIJBPKOLF == null)
			{
				ONGIJBPKOLF = new MOAJAJNHDAJ.FHNJGMNJNPD();
			}
			ONGIJBPKOLF.MergeFrom(FAGMGGJEEDO.ONGIJBPKOLF);
			break;
		case JJLBKGHEHDI.WhiteHandmade:
			if (ABAMODMLFOF == null)
			{
				ABAMODMLFOF = new MOAJAJNHDAJ.HENHBNLODJL();
			}
			ABAMODMLFOF.MergeFrom(FAGMGGJEEDO.ABAMODMLFOF);
			break;
		case JJLBKGHEHDI.Magnet:
			if (FLCNJMLKNBP == null)
			{
				FLCNJMLKNBP = new MOAJAJNHDAJ.FEJOGPDJJGB();
			}
			FLCNJMLKNBP.MergeFrom(FAGMGGJEEDO.FLCNJMLKNBP);
			break;
		case JJLBKGHEHDI.MayMagnet:
			if (GAGOFEBALGB == null)
			{
				GAGOFEBALGB = new MOAJAJNHDAJ.GGDGEIAABBI();
			}
			GAGOFEBALGB.MergeFrom(FAGMGGJEEDO.GAGOFEBALGB);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != ELHLBADIADN.Furiture)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (PLEEDILDINE != 0)
		{
			num ^= PLEEDILDINE.GetHashCode();
		}
		if (AOHJHBNOAIM != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AOHJHBNOAIM);
		}
		if (MFIOLNEKLBA != 0)
		{
			num ^= MFIOLNEKLBA.GetHashCode();
		}
		if (NOAPHPOPBCF == JJLBKGHEHDI.Furiture)
		{
			num ^= HFJNDOENKJK.GetHashCode();
		}
		if (NOAPHPOPBCF == JJLBKGHEHDI.Handmade)
		{
			num ^= ONGIJBPKOLF.GetHashCode();
		}
		if (NOAPHPOPBCF == JJLBKGHEHDI.WhiteHandmade)
		{
			num ^= ABAMODMLFOF.GetHashCode();
		}
		if (NOAPHPOPBCF == JJLBKGHEHDI.Magnet)
		{
			num ^= FLCNJMLKNBP.GetHashCode();
		}
		if (NOAPHPOPBCF == JJLBKGHEHDI.MayMagnet)
		{
			num ^= GAGOFEBALGB.GetHashCode();
		}
		num ^= (int)NOAPHPOPBCF;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IDPELMDLEKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (PLEEDILDINE != FAGMGGJEEDO.PLEEDILDINE)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AOHJHBNOAIM, FAGMGGJEEDO.AOHJHBNOAIM))
		{
			return false;
		}
		if (MFIOLNEKLBA != FAGMGGJEEDO.MFIOLNEKLBA)
		{
			return false;
		}
		if (!object.Equals(HFJNDOENKJK, FAGMGGJEEDO.HFJNDOENKJK))
		{
			return false;
		}
		if (!object.Equals(ONGIJBPKOLF, FAGMGGJEEDO.ONGIJBPKOLF))
		{
			return false;
		}
		if (!object.Equals(ABAMODMLFOF, FAGMGGJEEDO.ABAMODMLFOF))
		{
			return false;
		}
		if (!object.Equals(FLCNJMLKNBP, FAGMGGJEEDO.FLCNJMLKNBP))
		{
			return false;
		}
		if (!object.Equals(GAGOFEBALGB, FAGMGGJEEDO.GAGOFEBALGB))
		{
			return false;
		}
		if (LGIKIKHMCCN != FAGMGGJEEDO.LGIKIKHMCCN)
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
	public void ONJGFLAHJLG()
	{
		NOAPHPOPBCF = JJLBKGHEHDI.None;
		HCBJODBMHIK = null;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDPELMDLEKL);
	}
}
