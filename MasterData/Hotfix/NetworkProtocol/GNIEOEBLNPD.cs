using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GNIEOEBLNPD : IMessage<GNIEOEBLNPD>, IMessage, IEquatable<GNIEOEBLNPD>, IDeepCloneable<GNIEOEBLNPD>, IBufferMessage, DJNHOCIIBMF
{
	public enum BJJEBPCPAPN
	{
		None = 0,
		CardFlip = 6,
		Audition = 7,
		DoodleJump = 8,
		Motorcycle = 9,
		ButtGame = 10,
		Iwanna = 11
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class LFGLPOBHNFJ
	{
		public sealed class CBIEIEPGIOG : IMessage<CBIEIEPGIOG>, IMessage, IEquatable<CBIEIEPGIOG>, IDeepCloneable<CBIEIEPGIOG>, IBufferMessage
		{
			private static readonly MessageParser<CBIEIEPGIOG> MMNJJHHIGGP = new MessageParser<CBIEIEPGIOG>(() => new CBIEIEPGIOG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OGAPKMBIPOM = 1;

			private uint CKAJPHFPLLA;

			public const int OHDLDDKACKN = 2;

			private uint OHEKKFEFIIN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<CBIEIEPGIOG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => GNIEOEBLNPD.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DNGKFEIIPPF
			{
				get
				{
					return CKAJPHFPLLA;
				}
				set
				{
					CKAJPHFPLLA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint KMJFHKHIHJC
			{
				get
				{
					return OHEKKFEFIIN;
				}
				set
				{
					OHEKKFEFIIN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (DNGKFEIIPPF != 0)
				{
					num ^= DNGKFEIIPPF.GetHashCode();
				}
				if (KMJFHKHIHJC != 0)
				{
					num ^= KMJFHKHIHJC.GetHashCode();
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
			public CBIEIEPGIOG(CBIEIEPGIOG FAGMGGJEEDO)
				: this()
			{
				CKAJPHFPLLA = FAGMGGJEEDO.CKAJPHFPLLA;
				OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (DNGKFEIIPPF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DNGKFEIIPPF);
				}
				if (KMJFHKHIHJC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KMJFHKHIHJC);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CBIEIEPGIOG Clone()
			{
				return new CBIEIEPGIOG(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CBIEIEPGIOG()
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
			public bool Equals(CBIEIEPGIOG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (DNGKFEIIPPF != FAGMGGJEEDO.DNGKFEIIPPF)
				{
					return false;
				}
				if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CBIEIEPGIOG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.DNGKFEIIPPF != 0)
					{
						DNGKFEIIPPF = FAGMGGJEEDO.DNGKFEIIPPF;
					}
					if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
					{
						KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (DNGKFEIIPPF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(DNGKFEIIPPF);
				}
				if (KMJFHKHIHJC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(KMJFHKHIHJC);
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
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 8u:
						DNGKFEIIPPF = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						KMJFHKHIHJC = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CBIEIEPGIOG);
			}
		}

		public sealed class KGFDGCOAABK : IMessage<KGFDGCOAABK>, IMessage, IEquatable<KGFDGCOAABK>, IDeepCloneable<KGFDGCOAABK>, IBufferMessage
		{
			private static readonly MessageParser<KGFDGCOAABK> MMNJJHHIGGP = new MessageParser<KGFDGCOAABK>(() => new KGFDGCOAABK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JPJGBDBCEKO = 1;

			private uint NDHGODCKPEF;

			public const int MIFFBILCDDE = 2;

			private uint IAHMDEBMCGO;

			public const int JDAAEICCDFI = 3;

			private ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB JOHKIDNFCNG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KGFDGCOAABK> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => GNIEOEBLNPD.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint LCHOFBGEAPN
			{
				get
				{
					return NDHGODCKPEF;
				}
				set
				{
					NDHGODCKPEF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OAOIPMFIBMJ
			{
				get
				{
					return IAHMDEBMCGO;
				}
				set
				{
					IAHMDEBMCGO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB FFIPOIFKPHB
			{
				get
				{
					return JOHKIDNFCNG;
				}
				set
				{
					JOHKIDNFCNG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (LCHOFBGEAPN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(LCHOFBGEAPN);
				}
				if (OAOIPMFIBMJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(OAOIPMFIBMJ);
				}
				if (FFIPOIFKPHB != ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.None)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteEnum((int)FFIPOIFKPHB);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(KGFDGCOAABK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.LCHOFBGEAPN != 0)
					{
						LCHOFBGEAPN = FAGMGGJEEDO.LCHOFBGEAPN;
					}
					if (FAGMGGJEEDO.OAOIPMFIBMJ != 0)
					{
						OAOIPMFIBMJ = FAGMGGJEEDO.OAOIPMFIBMJ;
					}
					if (FAGMGGJEEDO.FFIPOIFKPHB != ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.None)
					{
						FFIPOIFKPHB = FAGMGGJEEDO.FFIPOIFKPHB;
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (LCHOFBGEAPN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LCHOFBGEAPN);
				}
				if (OAOIPMFIBMJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OAOIPMFIBMJ);
				}
				if (FFIPOIFKPHB != ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)FFIPOIFKPHB);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KGFDGCOAABK Clone()
			{
				return new KGFDGCOAABK(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KGFDGCOAABK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (LCHOFBGEAPN != FAGMGGJEEDO.LCHOFBGEAPN)
				{
					return false;
				}
				if (OAOIPMFIBMJ != FAGMGGJEEDO.OAOIPMFIBMJ)
				{
					return false;
				}
				if (FFIPOIFKPHB != FAGMGGJEEDO.FFIPOIFKPHB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KGFDGCOAABK(KGFDGCOAABK FAGMGGJEEDO)
				: this()
			{
				NDHGODCKPEF = FAGMGGJEEDO.NDHGODCKPEF;
				IAHMDEBMCGO = FAGMGGJEEDO.IAHMDEBMCGO;
				JOHKIDNFCNG = FAGMGGJEEDO.JOHKIDNFCNG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KGFDGCOAABK);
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
						LCHOFBGEAPN = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						OAOIPMFIBMJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						FFIPOIFKPHB = (ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB)NJLELAOLJLP.ReadEnum();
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
				if (LCHOFBGEAPN != 0)
				{
					num ^= LCHOFBGEAPN.GetHashCode();
				}
				if (OAOIPMFIBMJ != 0)
				{
					num ^= OAOIPMFIBMJ.GetHashCode();
				}
				if (FFIPOIFKPHB != ENEJONPGABA.DAIPJJAJCCM.HOMFLCFAOPB.None)
				{
					num ^= FFIPOIFKPHB.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KGFDGCOAABK()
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
		}

		public sealed class OFMEANAMDPP : IMessage<OFMEANAMDPP>, IMessage, IEquatable<OFMEANAMDPP>, IDeepCloneable<OFMEANAMDPP>, IBufferMessage
		{
			private static readonly MessageParser<OFMEANAMDPP> MMNJJHHIGGP = new MessageParser<OFMEANAMDPP>(() => new OFMEANAMDPP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int AGOGJFAJEPL = 1;

			private static readonly MapField<uint, uint>.Codec EAJMLBCGBFE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

			private readonly MapField<uint, uint> OFILFGFIOOE = new MapField<uint, uint>();

			public const int PDAEOLNCDLO = 2;

			private static readonly MapField<uint, uint>.Codec EGCFCJFACBK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

			private readonly MapField<uint, uint> CLNHEJODIMP = new MapField<uint, uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<OFMEANAMDPP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => GNIEOEBLNPD.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> CBIMAIIILPB => OFILFGFIOOE;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> JCDENBABKEK => CLNHEJODIMP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				OFILFGFIOOE.WriteTo(ref PIDKCNDGKEF, EAJMLBCGBFE);
				CLNHEJODIMP.WriteTo(ref PIDKCNDGKEF, EGCFCJFACBK);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(OFMEANAMDPP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					OFILFGFIOOE.Add(FAGMGGJEEDO.OFILFGFIOOE);
					CLNHEJODIMP.Add(FAGMGGJEEDO.CLNHEJODIMP);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OFMEANAMDPP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += OFILFGFIOOE.CalculateSize(EAJMLBCGBFE);
				num += CLNHEJODIMP.CalculateSize(EGCFCJFACBK);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OFMEANAMDPP()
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
					case 10u:
						OFILFGFIOOE.AddEntriesFrom(ref NJLELAOLJLP, EAJMLBCGBFE);
						break;
					case 18u:
						CLNHEJODIMP.AddEntriesFrom(ref NJLELAOLJLP, EGCFCJFACBK);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= CBIMAIIILPB.GetHashCode();
				num ^= JCDENBABKEK.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OFMEANAMDPP Clone()
			{
				return new OFMEANAMDPP(this);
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
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OFMEANAMDPP(OFMEANAMDPP FAGMGGJEEDO)
				: this()
			{
				OFILFGFIOOE = FAGMGGJEEDO.OFILFGFIOOE.Clone();
				CLNHEJODIMP = FAGMGGJEEDO.CLNHEJODIMP.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(OFMEANAMDPP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!CBIMAIIILPB.Equals(FAGMGGJEEDO.CBIMAIIILPB))
				{
					return false;
				}
				if (!JCDENBABKEK.Equals(FAGMGGJEEDO.JCDENBABKEK))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class MBDBHAKHMKJ : IMessage<MBDBHAKHMKJ>, IMessage, IEquatable<MBDBHAKHMKJ>, IDeepCloneable<MBDBHAKHMKJ>, IBufferMessage
		{
			private static readonly MessageParser<MBDBHAKHMKJ> MMNJJHHIGGP = new MessageParser<MBDBHAKHMKJ>(() => new MBDBHAKHMKJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OHDLDDKACKN = 1;

			private uint OHEKKFEFIIN;

			public const int FGFEOLPOEKA = 2;

			private uint BDIFCOGBKMD;

			public const int AGOGJFAJEPL = 3;

			private static readonly MapField<uint, uint>.Codec EAJMLBCGBFE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

			private readonly MapField<uint, uint> OFILFGFIOOE = new MapField<uint, uint>();

			public const int PDAEOLNCDLO = 4;

			private static readonly MapField<uint, uint>.Codec EGCFCJFACBK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

			private readonly MapField<uint, uint> CLNHEJODIMP = new MapField<uint, uint>();

			public const int MBPMHKADNLP = 5;

			private uint KKEHMMGGDEB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MBDBHAKHMKJ> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => GNIEOEBLNPD.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint KMJFHKHIHJC
			{
				get
				{
					return OHEKKFEFIIN;
				}
				set
				{
					OHEKKFEFIIN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> CBIMAIIILPB => OFILFGFIOOE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> JCDENBABKEK => CLNHEJODIMP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PEKNBPKFMBB
			{
				get
				{
					return KKEHMMGGDEB;
				}
				set
				{
					KKEHMMGGDEB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KMJFHKHIHJC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(KMJFHKHIHJC);
				}
				if (LFBGOBBCKDE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(LFBGOBBCKDE);
				}
				OFILFGFIOOE.WriteTo(ref PIDKCNDGKEF, EAJMLBCGBFE);
				CLNHEJODIMP.WriteTo(ref PIDKCNDGKEF, EGCFCJFACBK);
				if (PEKNBPKFMBB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(PEKNBPKFMBB);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MBDBHAKHMKJ()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MBDBHAKHMKJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
				{
					return false;
				}
				if (LFBGOBBCKDE != FAGMGGJEEDO.LFBGOBBCKDE)
				{
					return false;
				}
				if (!CBIMAIIILPB.Equals(FAGMGGJEEDO.CBIMAIIILPB))
				{
					return false;
				}
				if (!JCDENBABKEK.Equals(FAGMGGJEEDO.JCDENBABKEK))
				{
					return false;
				}
				if (PEKNBPKFMBB != FAGMGGJEEDO.PEKNBPKFMBB)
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
				if (KMJFHKHIHJC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KMJFHKHIHJC);
				}
				if (LFBGOBBCKDE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LFBGOBBCKDE);
				}
				num += OFILFGFIOOE.CalculateSize(EAJMLBCGBFE);
				num += CLNHEJODIMP.CalculateSize(EGCFCJFACBK);
				if (PEKNBPKFMBB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PEKNBPKFMBB);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MBDBHAKHMKJ);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MBDBHAKHMKJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
					{
						KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
					}
					if (FAGMGGJEEDO.LFBGOBBCKDE != 0)
					{
						LFBGOBBCKDE = FAGMGGJEEDO.LFBGOBBCKDE;
					}
					OFILFGFIOOE.Add(FAGMGGJEEDO.OFILFGFIOOE);
					CLNHEJODIMP.Add(FAGMGGJEEDO.CLNHEJODIMP);
					if (FAGMGGJEEDO.PEKNBPKFMBB != 0)
					{
						PEKNBPKFMBB = FAGMGGJEEDO.PEKNBPKFMBB;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			public override int GetHashCode()
			{
				int num = 1;
				if (KMJFHKHIHJC != 0)
				{
					num ^= KMJFHKHIHJC.GetHashCode();
				}
				if (LFBGOBBCKDE != 0)
				{
					num ^= LFBGOBBCKDE.GetHashCode();
				}
				num ^= CBIMAIIILPB.GetHashCode();
				num ^= JCDENBABKEK.GetHashCode();
				if (PEKNBPKFMBB != 0)
				{
					num ^= PEKNBPKFMBB.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MBDBHAKHMKJ(MBDBHAKHMKJ FAGMGGJEEDO)
				: this()
			{
				OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
				BDIFCOGBKMD = FAGMGGJEEDO.BDIFCOGBKMD;
				OFILFGFIOOE = FAGMGGJEEDO.OFILFGFIOOE.Clone();
				CLNHEJODIMP = FAGMGGJEEDO.CLNHEJODIMP.Clone();
				KKEHMMGGDEB = FAGMGGJEEDO.KKEHMMGGDEB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MBDBHAKHMKJ Clone()
			{
				return new MBDBHAKHMKJ(this);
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
						KMJFHKHIHJC = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						LFBGOBBCKDE = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						OFILFGFIOOE.AddEntriesFrom(ref NJLELAOLJLP, EAJMLBCGBFE);
						break;
					case 34u:
						CLNHEJODIMP.AddEntriesFrom(ref NJLELAOLJLP, EGCFCJFACBK);
						break;
					case 40u:
						PEKNBPKFMBB = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}
		}

		public sealed class LJOCEDOBLHG : IMessage<LJOCEDOBLHG>, IMessage, IEquatable<LJOCEDOBLHG>, IDeepCloneable<LJOCEDOBLHG>, IBufferMessage
		{
			private static readonly MessageParser<LJOCEDOBLHG> MMNJJHHIGGP = new MessageParser<LJOCEDOBLHG>(() => new LJOCEDOBLHG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OHDLDDKACKN = 1;

			private GLEEELENEEF OHEKKFEFIIN;

			public const int PBCOPJOKEAN = 2;

			private uint JFNNOLCJFOP;

			public const int FJBOMKBLEMJ = 3;

			private uint HJMBINFFLAC;

			public const int OEJODKMGLDO = 4;

			private uint LOPEJALLJGG;

			public const int EJKJFCEKDOP = 5;

			private uint FDFAEBPGHPH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LJOCEDOBLHG> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => GNIEOEBLNPD.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GLEEELENEEF KMJFHKHIHJC
			{
				get
				{
					return OHEKKFEFIIN;
				}
				set
				{
					OHEKKFEFIIN = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint DCKABONAMOO
			{
				get
				{
					return JFNNOLCJFOP;
				}
				set
				{
					JFNNOLCJFOP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint FDFNMPCNEHC
			{
				get
				{
					return HJMBINFFLAC;
				}
				set
				{
					HJMBINFFLAC = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint FHNOPIJEJMA
			{
				get
				{
					return LOPEJALLJGG;
				}
				set
				{
					LOPEJALLJGG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint LKAKJIBHLNI
			{
				get
				{
					return FDFAEBPGHPH;
				}
				set
				{
					FDFAEBPGHPH = value;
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
						KMJFHKHIHJC = (GLEEELENEEF)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
						DCKABONAMOO = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						FDFNMPCNEHC = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						FHNOPIJEJMA = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						LKAKJIBHLNI = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)KMJFHKHIHJC);
				}
				if (DCKABONAMOO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DCKABONAMOO);
				}
				if (FDFNMPCNEHC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FDFNMPCNEHC);
				}
				if (FHNOPIJEJMA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FHNOPIJEJMA);
				}
				if (LKAKJIBHLNI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LKAKJIBHLNI);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LJOCEDOBLHG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
				{
					return false;
				}
				if (DCKABONAMOO != FAGMGGJEEDO.DCKABONAMOO)
				{
					return false;
				}
				if (FDFNMPCNEHC != FAGMGGJEEDO.FDFNMPCNEHC)
				{
					return false;
				}
				if (FHNOPIJEJMA != FAGMGGJEEDO.FHNOPIJEJMA)
				{
					return false;
				}
				if (LKAKJIBHLNI != FAGMGGJEEDO.LKAKJIBHLNI)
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
			public override int GetHashCode()
			{
				int num = 1;
				if (KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
				{
					num ^= KMJFHKHIHJC.GetHashCode();
				}
				if (DCKABONAMOO != 0)
				{
					num ^= DCKABONAMOO.GetHashCode();
				}
				if (FDFNMPCNEHC != 0)
				{
					num ^= FDFNMPCNEHC.GetHashCode();
				}
				if (FHNOPIJEJMA != 0)
				{
					num ^= FHNOPIJEJMA.GetHashCode();
				}
				if (LKAKJIBHLNI != 0)
				{
					num ^= LKAKJIBHLNI.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LJOCEDOBLHG);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LJOCEDOBLHG()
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
			public LJOCEDOBLHG(LJOCEDOBLHG FAGMGGJEEDO)
				: this()
			{
				OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
				JFNNOLCJFOP = FAGMGGJEEDO.JFNNOLCJFOP;
				HJMBINFFLAC = FAGMGGJEEDO.HJMBINFFLAC;
				LOPEJALLJGG = FAGMGGJEEDO.LOPEJALLJGG;
				FDFAEBPGHPH = FAGMGGJEEDO.FDFAEBPGHPH;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LJOCEDOBLHG Clone()
			{
				return new LJOCEDOBLHG(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)KMJFHKHIHJC);
				}
				if (DCKABONAMOO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(DCKABONAMOO);
				}
				if (FDFNMPCNEHC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(FDFNMPCNEHC);
				}
				if (FHNOPIJEJMA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(FHNOPIJEJMA);
				}
				if (LKAKJIBHLNI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(LKAKJIBHLNI);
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
			public void MergeFrom(LJOCEDOBLHG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
					{
						KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
					}
					if (FAGMGGJEEDO.DCKABONAMOO != 0)
					{
						DCKABONAMOO = FAGMGGJEEDO.DCKABONAMOO;
					}
					if (FAGMGGJEEDO.FDFNMPCNEHC != 0)
					{
						FDFNMPCNEHC = FAGMGGJEEDO.FDFNMPCNEHC;
					}
					if (FAGMGGJEEDO.FHNOPIJEJMA != 0)
					{
						FHNOPIJEJMA = FAGMGGJEEDO.FHNOPIJEJMA;
					}
					if (FAGMGGJEEDO.LKAKJIBHLNI != 0)
					{
						LKAKJIBHLNI = FAGMGGJEEDO.LKAKJIBHLNI;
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
		}

		public sealed class IOMGHGMIINH : IMessage<IOMGHGMIINH>, IMessage, IEquatable<IOMGHGMIINH>, IDeepCloneable<IOMGHGMIINH>, IBufferMessage
		{
			private static readonly MessageParser<IOMGHGMIINH> MMNJJHHIGGP = new MessageParser<IOMGHGMIINH>(() => new IOMGHGMIINH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OHDLDDKACKN = 1;

			private GLEEELENEEF OHEKKFEFIIN;

			public const int KCHOHIOIEMK = 2;

			private uint JNGMPMPOBIA;

			public const int MIFOLFDEMMN = 3;

			private uint AOGPKDLHNEP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<IOMGHGMIINH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => GNIEOEBLNPD.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GLEEELENEEF KMJFHKHIHJC
			{
				get
				{
					return OHEKKFEFIIN;
				}
				set
				{
					OHEKKFEFIIN = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint CPNDFIDKOMJ
			{
				get
				{
					return JNGMPMPOBIA;
				}
				set
				{
					JNGMPMPOBIA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint HCBPPNMEPIP
			{
				get
				{
					return AOGPKDLHNEP;
				}
				set
				{
					AOGPKDLHNEP = value;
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
			public int CalculateSize()
			{
				int num = 0;
				if (KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)KMJFHKHIHJC);
				}
				if (CPNDFIDKOMJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CPNDFIDKOMJ);
				}
				if (HCBPPNMEPIP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HCBPPNMEPIP);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IOMGHGMIINH()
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)KMJFHKHIHJC);
				}
				if (CPNDFIDKOMJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(CPNDFIDKOMJ);
				}
				if (HCBPPNMEPIP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(HCBPPNMEPIP);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IOMGHGMIINH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
				{
					return false;
				}
				if (CPNDFIDKOMJ != FAGMGGJEEDO.CPNDFIDKOMJ)
				{
					return false;
				}
				if (HCBPPNMEPIP != FAGMGGJEEDO.HCBPPNMEPIP)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
						KMJFHKHIHJC = (GLEEELENEEF)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
						CPNDFIDKOMJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						HCBPPNMEPIP = NJLELAOLJLP.ReadUInt32();
						break;
					}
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
			public override int GetHashCode()
			{
				int num = 1;
				if (KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
				{
					num ^= KMJFHKHIHJC.GetHashCode();
				}
				if (CPNDFIDKOMJ != 0)
				{
					num ^= CPNDFIDKOMJ.GetHashCode();
				}
				if (HCBPPNMEPIP != 0)
				{
					num ^= HCBPPNMEPIP.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IOMGHGMIINH(IOMGHGMIINH FAGMGGJEEDO)
				: this()
			{
				OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
				JNGMPMPOBIA = FAGMGGJEEDO.JNGMPMPOBIA;
				AOGPKDLHNEP = FAGMGGJEEDO.AOGPKDLHNEP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(IOMGHGMIINH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KMJFHKHIHJC != GLEEELENEEF.MiniGameNone)
					{
						KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
					}
					if (FAGMGGJEEDO.CPNDFIDKOMJ != 0)
					{
						CPNDFIDKOMJ = FAGMGGJEEDO.CPNDFIDKOMJ;
					}
					if (FAGMGGJEEDO.HCBPPNMEPIP != 0)
					{
						HCBPPNMEPIP = FAGMGGJEEDO.HCBPPNMEPIP;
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IOMGHGMIINH Clone()
			{
				return new IOMGHGMIINH(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IOMGHGMIINH);
			}
		}
	}

	private static readonly MessageParser<GNIEOEBLNPD> MMNJJHHIGGP = new MessageParser<GNIEOEBLNPD>(() => new GNIEOEBLNPD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int KKCODGOKNFC = 2;

	private uint MBCKKJCEDDP;

	public const int LKMFBFFEDAK = 3;

	private uint JIBLHLBHOCC;

	public const int JHNFLJGMLJN = 4;

	private uint OCCELBOOKHD;

	public const int LGJGEALGIBK = 5;

	private uint JCGGNJMJEHE;

	public const int EIJDCLCEACI = 6;

	public const int GAAHJDPBDCH = 7;

	public const int OKLCEFKGMIG = 8;

	public const int PEMDBFOMAEL = 9;

	public const int MNNNLINJILI = 10;

	public const int GHFBLBNOOGE = 11;

	private object IPBAMDFKMMK;

	private BJJEBPCPAPN MGHIEIPIEPH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GNIEOEBLNPD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(106);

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
	public uint HGECGHMPGJA
	{
		get
		{
			return MBCKKJCEDDP;
		}
		set
		{
			MBCKKJCEDDP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LFGLPOBHNFJ.CBIEIEPGIOG DDOLBPDKLFN
	{
		get
		{
			if (MGHIEIPIEPH != BJJEBPCPAPN.CardFlip)
			{
				return null;
			}
			return (LFGLPOBHNFJ.CBIEIEPGIOG)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? BJJEBPCPAPN.CardFlip : BJJEBPCPAPN.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LFGLPOBHNFJ.KGFDGCOAABK PFHIABDKLIL
	{
		get
		{
			if (MGHIEIPIEPH != BJJEBPCPAPN.Audition)
			{
				return null;
			}
			return (LFGLPOBHNFJ.KGFDGCOAABK)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? BJJEBPCPAPN.Audition : BJJEBPCPAPN.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LFGLPOBHNFJ.OFMEANAMDPP BMLNHACIPDP
	{
		get
		{
			if (MGHIEIPIEPH != BJJEBPCPAPN.DoodleJump)
			{
				return null;
			}
			return (LFGLPOBHNFJ.OFMEANAMDPP)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? BJJEBPCPAPN.DoodleJump : BJJEBPCPAPN.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LFGLPOBHNFJ.MBDBHAKHMKJ FFALIINJPKO
	{
		get
		{
			if (MGHIEIPIEPH != BJJEBPCPAPN.Motorcycle)
			{
				return null;
			}
			return (LFGLPOBHNFJ.MBDBHAKHMKJ)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? BJJEBPCPAPN.Motorcycle : BJJEBPCPAPN.None);
		}
	}

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public LFGLPOBHNFJ.LJOCEDOBLHG NIDJBJPFACB
	{
		get
		{
			if (MGHIEIPIEPH != BJJEBPCPAPN.ButtGame)
			{
				return null;
			}
			return (LFGLPOBHNFJ.LJOCEDOBLHG)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? BJJEBPCPAPN.ButtGame : BJJEBPCPAPN.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFGLPOBHNFJ.IOMGHGMIINH DGIHHMGPIGH
	{
		get
		{
			if (MGHIEIPIEPH != BJJEBPCPAPN.Iwanna)
			{
				return null;
			}
			return (LFGLPOBHNFJ.IOMGHGMIINH)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? BJJEBPCPAPN.Iwanna : BJJEBPCPAPN.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJJEBPCPAPN IEFGLJHAPNI => MGHIEIPIEPH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GNIEOEBLNPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
		{
			FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
		}
		if (FAGMGGJEEDO.HGECGHMPGJA != 0)
		{
			HGECGHMPGJA = FAGMGGJEEDO.HGECGHMPGJA;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.FHGFCABIMMN != 0)
		{
			FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		switch (FAGMGGJEEDO.IEFGLJHAPNI)
		{
		case BJJEBPCPAPN.CardFlip:
			if (DDOLBPDKLFN == null)
			{
				DDOLBPDKLFN = new LFGLPOBHNFJ.CBIEIEPGIOG();
			}
			DDOLBPDKLFN.MergeFrom(FAGMGGJEEDO.DDOLBPDKLFN);
			break;
		case BJJEBPCPAPN.Audition:
			if (PFHIABDKLIL == null)
			{
				PFHIABDKLIL = new LFGLPOBHNFJ.KGFDGCOAABK();
			}
			PFHIABDKLIL.MergeFrom(FAGMGGJEEDO.PFHIABDKLIL);
			break;
		case BJJEBPCPAPN.DoodleJump:
			if (BMLNHACIPDP == null)
			{
				BMLNHACIPDP = new LFGLPOBHNFJ.OFMEANAMDPP();
			}
			BMLNHACIPDP.MergeFrom(FAGMGGJEEDO.BMLNHACIPDP);
			break;
		case BJJEBPCPAPN.Motorcycle:
			if (FFALIINJPKO == null)
			{
				FFALIINJPKO = new LFGLPOBHNFJ.MBDBHAKHMKJ();
			}
			FFALIINJPKO.MergeFrom(FAGMGGJEEDO.FFALIINJPKO);
			break;
		case BJJEBPCPAPN.ButtGame:
			if (NIDJBJPFACB == null)
			{
				NIDJBJPFACB = new LFGLPOBHNFJ.LJOCEDOBLHG();
			}
			NIDJBJPFACB.MergeFrom(FAGMGGJEEDO.NIDJBJPFACB);
			break;
		case BJJEBPCPAPN.Iwanna:
			if (DGIHHMGPIGH == null)
			{
				DGIHHMGPIGH = new LFGLPOBHNFJ.IOMGHGMIINH();
			}
			DGIHHMGPIGH.MergeFrom(FAGMGGJEEDO.DGIHHMGPIGH);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNIEOEBLNPD(GNIEOEBLNPD FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		MBCKKJCEDDP = FAGMGGJEEDO.MBCKKJCEDDP;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		switch (FAGMGGJEEDO.IEFGLJHAPNI)
		{
		case BJJEBPCPAPN.CardFlip:
			DDOLBPDKLFN = FAGMGGJEEDO.DDOLBPDKLFN.Clone();
			break;
		case BJJEBPCPAPN.Audition:
			PFHIABDKLIL = FAGMGGJEEDO.PFHIABDKLIL.Clone();
			break;
		case BJJEBPCPAPN.DoodleJump:
			BMLNHACIPDP = FAGMGGJEEDO.BMLNHACIPDP.Clone();
			break;
		case BJJEBPCPAPN.Motorcycle:
			FFALIINJPKO = FAGMGGJEEDO.FFALIINJPKO.Clone();
			break;
		case BJJEBPCPAPN.ButtGame:
			NIDJBJPFACB = FAGMGGJEEDO.NIDJBJPFACB.Clone();
			break;
		case BJJEBPCPAPN.Iwanna:
			DGIHHMGPIGH = FAGMGGJEEDO.DGIHHMGPIGH.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 23254u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (HGECGHMPGJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGECGHMPGJA);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.CardFlip)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DDOLBPDKLFN);
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.Audition)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PFHIABDKLIL);
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.DoodleJump)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BMLNHACIPDP);
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.Motorcycle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFALIINJPKO);
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.ButtGame)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NIDJBJPFACB);
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.Iwanna)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DGIHHMGPIGH);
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
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (HGECGHMPGJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HGECGHMPGJA);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.CardFlip)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(DDOLBPDKLFN);
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.Audition)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(PFHIABDKLIL);
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.DoodleJump)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(BMLNHACIPDP);
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.Motorcycle)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(FFALIINJPKO);
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.ButtGame)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(NIDJBJPFACB);
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.Iwanna)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(DGIHHMGPIGH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GNIEOEBLNPD FAGMGGJEEDO)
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
		if (HGECGHMPGJA != FAGMGGJEEDO.HGECGHMPGJA)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (!object.Equals(DDOLBPDKLFN, FAGMGGJEEDO.DDOLBPDKLFN))
		{
			return false;
		}
		if (!object.Equals(PFHIABDKLIL, FAGMGGJEEDO.PFHIABDKLIL))
		{
			return false;
		}
		if (!object.Equals(BMLNHACIPDP, FAGMGGJEEDO.BMLNHACIPDP))
		{
			return false;
		}
		if (!object.Equals(FFALIINJPKO, FAGMGGJEEDO.FFALIINJPKO))
		{
			return false;
		}
		if (!object.Equals(NIDJBJPFACB, FAGMGGJEEDO.NIDJBJPFACB))
		{
			return false;
		}
		if (!object.Equals(DGIHHMGPIGH, FAGMGGJEEDO.DGIHHMGPIGH))
		{
			return false;
		}
		if (IEFGLJHAPNI != FAGMGGJEEDO.IEFGLJHAPNI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void AKOKLCPIBAD()
	{
		MGHIEIPIEPH = BJJEBPCPAPN.None;
		IPBAMDFKMMK = null;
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
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (HGECGHMPGJA != 0)
		{
			num ^= HGECGHMPGJA.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.CardFlip)
		{
			num ^= DDOLBPDKLFN.GetHashCode();
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.Audition)
		{
			num ^= PFHIABDKLIL.GetHashCode();
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.DoodleJump)
		{
			num ^= BMLNHACIPDP.GetHashCode();
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.Motorcycle)
		{
			num ^= FFALIINJPKO.GetHashCode();
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.ButtGame)
		{
			num ^= NIDJBJPFACB.GetHashCode();
		}
		if (MGHIEIPIEPH == BJJEBPCPAPN.Iwanna)
		{
			num ^= DGIHHMGPIGH.GetHashCode();
		}
		num ^= (int)MGHIEIPIEPH;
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HGECGHMPGJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
			{
				LFGLPOBHNFJ.CBIEIEPGIOG cBIEIEPGIOG = new LFGLPOBHNFJ.CBIEIEPGIOG();
				if (MGHIEIPIEPH == BJJEBPCPAPN.CardFlip)
				{
					cBIEIEPGIOG.MergeFrom(DDOLBPDKLFN);
				}
				NJLELAOLJLP.ReadMessage(cBIEIEPGIOG);
				DDOLBPDKLFN = cBIEIEPGIOG;
				break;
			}
			case 58u:
			{
				LFGLPOBHNFJ.KGFDGCOAABK kGFDGCOAABK = new LFGLPOBHNFJ.KGFDGCOAABK();
				if (MGHIEIPIEPH == BJJEBPCPAPN.Audition)
				{
					kGFDGCOAABK.MergeFrom(PFHIABDKLIL);
				}
				NJLELAOLJLP.ReadMessage(kGFDGCOAABK);
				PFHIABDKLIL = kGFDGCOAABK;
				break;
			}
			case 66u:
			{
				LFGLPOBHNFJ.OFMEANAMDPP oFMEANAMDPP = new LFGLPOBHNFJ.OFMEANAMDPP();
				if (MGHIEIPIEPH == BJJEBPCPAPN.DoodleJump)
				{
					oFMEANAMDPP.MergeFrom(BMLNHACIPDP);
				}
				NJLELAOLJLP.ReadMessage(oFMEANAMDPP);
				BMLNHACIPDP = oFMEANAMDPP;
				break;
			}
			case 74u:
			{
				LFGLPOBHNFJ.MBDBHAKHMKJ mBDBHAKHMKJ = new LFGLPOBHNFJ.MBDBHAKHMKJ();
				if (MGHIEIPIEPH == BJJEBPCPAPN.Motorcycle)
				{
					mBDBHAKHMKJ.MergeFrom(FFALIINJPKO);
				}
				NJLELAOLJLP.ReadMessage(mBDBHAKHMKJ);
				FFALIINJPKO = mBDBHAKHMKJ;
				break;
			}
			case 82u:
			{
				LFGLPOBHNFJ.LJOCEDOBLHG lJOCEDOBLHG = new LFGLPOBHNFJ.LJOCEDOBLHG();
				if (MGHIEIPIEPH == BJJEBPCPAPN.ButtGame)
				{
					lJOCEDOBLHG.MergeFrom(NIDJBJPFACB);
				}
				NJLELAOLJLP.ReadMessage(lJOCEDOBLHG);
				NIDJBJPFACB = lJOCEDOBLHG;
				break;
			}
			case 90u:
			{
				LFGLPOBHNFJ.IOMGHGMIINH iOMGHGMIINH = new LFGLPOBHNFJ.IOMGHGMIINH();
				if (MGHIEIPIEPH == BJJEBPCPAPN.Iwanna)
				{
					iOMGHGMIINH.MergeFrom(DGIHHMGPIGH);
				}
				NJLELAOLJLP.ReadMessage(iOMGHGMIINH);
				DGIHHMGPIGH = iOMGHGMIINH;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNIEOEBLNPD Clone()
	{
		return new GNIEOEBLNPD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNIEOEBLNPD()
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
		return Equals(FAGMGGJEEDO as GNIEOEBLNPD);
	}
}
