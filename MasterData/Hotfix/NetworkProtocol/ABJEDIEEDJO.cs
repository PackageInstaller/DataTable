using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ABJEDIEEDJO : IMessage<ABJEDIEEDJO>, IMessage, IEquatable<ABJEDIEEDJO>, IDeepCloneable<ABJEDIEEDJO>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class ADPAILIINPA
	{
		public enum OEECCOFCAAN
		{
			[OriginalName("Add")]
			Add,
			[OriginalName("Del")]
			Del,
			[OriginalName("Modify")]
			Modify
		}

		public sealed class GJIDKIDDKMH : IMessage<GJIDKIDDKMH>, IMessage, IEquatable<GJIDKIDDKMH>, IDeepCloneable<GJIDKIDDKMH>, IBufferMessage
		{
			private static readonly MessageParser<GJIDKIDDKMH> MMNJJHHIGGP = new MessageParser<GJIDKIDDKMH>(() => new GJIDKIDDKMH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CBGJOBGLCBP = 4;

			private int EFLBNONBGNB;

			public const int KBKDDJBIKGH = 5;

			private int HJIKHNFJIOP;

			public const int GJCMAMKAEBM = 6;

			private int HJOALBFPNEP;

			public const int FAKMHJIJPKI = 7;

			private int BAAIJAJGJBA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<GJIDKIDDKMH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => ABJEDIEEDJO.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int IKJFNPEOLAC
			{
				get
				{
					return EFLBNONBGNB;
				}
				set
				{
					EFLBNONBGNB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int GDHJNDIODKJ
			{
				get
				{
					return HJIKHNFJIOP;
				}
				set
				{
					HJIKHNFJIOP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int EBPAPNPPMIB
			{
				get
				{
					return HJOALBFPNEP;
				}
				set
				{
					HJOALBFPNEP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int IONGNCKDGBP
			{
				get
				{
					return BAAIJAJGJBA;
				}
				set
				{
					BAAIJAJGJBA = value;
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
					case 32u:
						IKJFNPEOLAC = NJLELAOLJLP.ReadInt32();
						break;
					case 40u:
						GDHJNDIODKJ = NJLELAOLJLP.ReadInt32();
						break;
					case 48u:
						EBPAPNPPMIB = NJLELAOLJLP.ReadInt32();
						break;
					case 56u:
						IONGNCKDGBP = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (IKJFNPEOLAC != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(IKJFNPEOLAC);
				}
				if (GDHJNDIODKJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(GDHJNDIODKJ);
				}
				if (EBPAPNPPMIB != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(EBPAPNPPMIB);
				}
				if (IONGNCKDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(IONGNCKDGBP);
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
				return Equals(FAGMGGJEEDO as GJIDKIDDKMH);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GJIDKIDDKMH()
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(GJIDKIDDKMH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (IKJFNPEOLAC != FAGMGGJEEDO.IKJFNPEOLAC)
				{
					return false;
				}
				if (GDHJNDIODKJ != FAGMGGJEEDO.GDHJNDIODKJ)
				{
					return false;
				}
				if (EBPAPNPPMIB != FAGMGGJEEDO.EBPAPNPPMIB)
				{
					return false;
				}
				if (IONGNCKDGBP != FAGMGGJEEDO.IONGNCKDGBP)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(GJIDKIDDKMH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.IKJFNPEOLAC != 0)
					{
						IKJFNPEOLAC = FAGMGGJEEDO.IKJFNPEOLAC;
					}
					if (FAGMGGJEEDO.GDHJNDIODKJ != 0)
					{
						GDHJNDIODKJ = FAGMGGJEEDO.GDHJNDIODKJ;
					}
					if (FAGMGGJEEDO.EBPAPNPPMIB != 0)
					{
						EBPAPNPPMIB = FAGMGGJEEDO.EBPAPNPPMIB;
					}
					if (FAGMGGJEEDO.IONGNCKDGBP != 0)
					{
						IONGNCKDGBP = FAGMGGJEEDO.IONGNCKDGBP;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GJIDKIDDKMH Clone()
			{
				return new GJIDKIDDKMH(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (IKJFNPEOLAC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteInt32(IKJFNPEOLAC);
				}
				if (GDHJNDIODKJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteInt32(GDHJNDIODKJ);
				}
				if (EBPAPNPPMIB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteInt32(EBPAPNPPMIB);
				}
				if (IONGNCKDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteInt32(IONGNCKDGBP);
				}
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
				if (IKJFNPEOLAC != 0)
				{
					num ^= IKJFNPEOLAC.GetHashCode();
				}
				if (GDHJNDIODKJ != 0)
				{
					num ^= GDHJNDIODKJ.GetHashCode();
				}
				if (EBPAPNPPMIB != 0)
				{
					num ^= EBPAPNPPMIB.GetHashCode();
				}
				if (IONGNCKDGBP != 0)
				{
					num ^= IONGNCKDGBP.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GJIDKIDDKMH(GJIDKIDDKMH FAGMGGJEEDO)
				: this()
			{
				EFLBNONBGNB = FAGMGGJEEDO.EFLBNONBGNB;
				HJIKHNFJIOP = FAGMGGJEEDO.HJIKHNFJIOP;
				HJOALBFPNEP = FAGMGGJEEDO.HJOALBFPNEP;
				BAAIJAJGJBA = FAGMGGJEEDO.BAAIJAJGJBA;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class JJPNHLJKHAH : IMessage<JJPNHLJKHAH>, IMessage, IEquatable<JJPNHLJKHAH>, IDeepCloneable<JJPNHLJKHAH>, IBufferMessage
		{
			private static readonly MessageParser<JJPNHLJKHAH> MMNJJHHIGGP = new MessageParser<JJPNHLJKHAH>(() => new JJPNHLJKHAH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int NEHHHGJHMPB = 1;

			private uint FJPCPBEFJMP;

			public const int HOACFIIJANL = 2;

			private uint IFDIDKAAOJG;

			public const int PONOKGEPKOG = 3;

			private uint ANKENFMPIKA;

			public const int AHDLDFMLPDL = 4;

			private int LFEIPCIBLPK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JJPNHLJKHAH> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => ABJEDIEEDJO.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint HKENHOPNPKI
			{
				get
				{
					return FJPCPBEFJMP;
				}
				set
				{
					FJPCPBEFJMP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint MAAHNFPPCKM
			{
				get
				{
					return IFDIDKAAOJG;
				}
				set
				{
					IFDIDKAAOJG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint KKKCENBMFKI
			{
				get
				{
					return ANKENFMPIKA;
				}
				set
				{
					ANKENFMPIKA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int ANAMKMEMMFG
			{
				get
				{
					return LFEIPCIBLPK;
				}
				set
				{
					LFEIPCIBLPK = value;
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
				if (HKENHOPNPKI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HKENHOPNPKI);
				}
				if (MAAHNFPPCKM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MAAHNFPPCKM);
				}
				if (KKKCENBMFKI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KKKCENBMFKI);
				}
				if (ANAMKMEMMFG != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(ANAMKMEMMFG);
				}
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
				if (HKENHOPNPKI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(HKENHOPNPKI);
				}
				if (MAAHNFPPCKM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(MAAHNFPPCKM);
				}
				if (KKKCENBMFKI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(KKKCENBMFKI);
				}
				if (ANAMKMEMMFG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteInt32(ANAMKMEMMFG);
				}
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
			public void MergeFrom(JJPNHLJKHAH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.HKENHOPNPKI != 0)
					{
						HKENHOPNPKI = FAGMGGJEEDO.HKENHOPNPKI;
					}
					if (FAGMGGJEEDO.MAAHNFPPCKM != 0)
					{
						MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
					}
					if (FAGMGGJEEDO.KKKCENBMFKI != 0)
					{
						KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
					}
					if (FAGMGGJEEDO.ANAMKMEMMFG != 0)
					{
						ANAMKMEMMFG = FAGMGGJEEDO.ANAMKMEMMFG;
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
				if (HKENHOPNPKI != 0)
				{
					num ^= HKENHOPNPKI.GetHashCode();
				}
				if (MAAHNFPPCKM != 0)
				{
					num ^= MAAHNFPPCKM.GetHashCode();
				}
				if (KKKCENBMFKI != 0)
				{
					num ^= KKKCENBMFKI.GetHashCode();
				}
				if (ANAMKMEMMFG != 0)
				{
					num ^= ANAMKMEMMFG.GetHashCode();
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
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 8u:
						HKENHOPNPKI = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						MAAHNFPPCKM = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						KKKCENBMFKI = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						ANAMKMEMMFG = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JJPNHLJKHAH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HKENHOPNPKI != FAGMGGJEEDO.HKENHOPNPKI)
				{
					return false;
				}
				if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
				{
					return false;
				}
				if (KKKCENBMFKI != FAGMGGJEEDO.KKKCENBMFKI)
				{
					return false;
				}
				if (ANAMKMEMMFG != FAGMGGJEEDO.ANAMKMEMMFG)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JJPNHLJKHAH Clone()
			{
				return new JJPNHLJKHAH(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JJPNHLJKHAH(JJPNHLJKHAH FAGMGGJEEDO)
				: this()
			{
				FJPCPBEFJMP = FAGMGGJEEDO.FJPCPBEFJMP;
				IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
				ANKENFMPIKA = FAGMGGJEEDO.ANKENFMPIKA;
				LFEIPCIBLPK = FAGMGGJEEDO.LFEIPCIBLPK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JJPNHLJKHAH);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JJPNHLJKHAH()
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

		public sealed class GPDIEBILOEA : IMessage<GPDIEBILOEA>, IMessage, IEquatable<GPDIEBILOEA>, IDeepCloneable<GPDIEBILOEA>, IBufferMessage
		{
			private static readonly MessageParser<GPDIEBILOEA> MMNJJHHIGGP = new MessageParser<GPDIEBILOEA>(() => new GPDIEBILOEA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private ulong NAJBBPEDLOM;

			public const int LPDMKABEHLJ = 2;

			private ulong PPEKMLDDNND;

			public const int BIEOJOFPEEH = 3;

			private static readonly FieldCodec<JJPNHLJKHAH> MHMDCOCEGBC = FieldCodec.ForMessage(26u, JJPNHLJKHAH.IDHIIDONIOL);

			private readonly RepeatedField<JJPNHLJKHAH> MJOHDLJGANJ = new RepeatedField<JJPNHLJKHAH>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<GPDIEBILOEA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => ABJEDIEEDJO.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ulong OMPKIALFHKL
			{
				get
				{
					return PPEKMLDDNND;
				}
				set
				{
					PPEKMLDDNND = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<JJPNHLJKHAH> DIKIAIPKKEG => MJOHDLJGANJ;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(GPDIEBILOEA FAGMGGJEEDO)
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
				if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
				{
					return false;
				}
				if (!MJOHDLJGANJ.Equals(FAGMGGJEEDO.MJOHDLJGANJ))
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
						break;
					case 16u:
						OMPKIALFHKL = NJLELAOLJLP.ReadUInt64();
						break;
					case 26u:
						MJOHDLJGANJ.AddEntriesFrom(ref NJLELAOLJLP, MHMDCOCEGBC);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GPDIEBILOEA(GPDIEBILOEA FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
				MJOHDLJGANJ = FAGMGGJEEDO.MJOHDLJGANJ.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GPDIEBILOEA Clone()
			{
				return new GPDIEBILOEA(this);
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
				if (OMPKIALFHKL != 0L)
				{
					num ^= OMPKIALFHKL.GetHashCode();
				}
				num ^= MJOHDLJGANJ.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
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
				if (BJHIGAPDGBP != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
				}
				if (OMPKIALFHKL != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt64(OMPKIALFHKL);
				}
				MJOHDLJGANJ.WriteTo(ref PIDKCNDGKEF, MHMDCOCEGBC);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(GPDIEBILOEA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.OMPKIALFHKL != 0L)
					{
						OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
					}
					MJOHDLJGANJ.Add(FAGMGGJEEDO.MJOHDLJGANJ);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GPDIEBILOEA);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GPDIEBILOEA()
			{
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
				}
				if (OMPKIALFHKL != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(OMPKIALFHKL);
				}
				num += MJOHDLJGANJ.CalculateSize(MHMDCOCEGBC);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class PNLHMHKLKKC : IMessage<PNLHMHKLKKC>, IMessage, IEquatable<PNLHMHKLKKC>, IDeepCloneable<PNLHMHKLKKC>, IBufferMessage
		{
			private static readonly MessageParser<PNLHMHKLKKC> MMNJJHHIGGP = new MessageParser<PNLHMHKLKKC>(() => new PNLHMHKLKKC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private ulong NAJBBPEDLOM;

			public const int BIEOJOFPEEH = 2;

			private static readonly FieldCodec<JJPNHLJKHAH> MHMDCOCEGBC = FieldCodec.ForMessage(18u, JJPNHLJKHAH.IDHIIDONIOL);

			private readonly RepeatedField<JJPNHLJKHAH> MJOHDLJGANJ = new RepeatedField<JJPNHLJKHAH>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<PNLHMHKLKKC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => ABJEDIEEDJO.AJBGJDMNCDO.NestedTypes.get_Item(3);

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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<JJPNHLJKHAH> DIKIAIPKKEG => MJOHDLJGANJ;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(PNLHMHKLKKC FAGMGGJEEDO)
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
				if (!MJOHDLJGANJ.Equals(FAGMGGJEEDO.MJOHDLJGANJ))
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
				if (BJHIGAPDGBP != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
				}
				num += MJOHDLJGANJ.CalculateSize(MHMDCOCEGBC);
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
				}
				MJOHDLJGANJ.WriteTo(ref PIDKCNDGKEF, MHMDCOCEGBC);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PNLHMHKLKKC()
			{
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
						break;
					case 18u:
						MJOHDLJGANJ.AddEntriesFrom(ref NJLELAOLJLP, MHMDCOCEGBC);
						break;
					}
				}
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
				num ^= MJOHDLJGANJ.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(PNLHMHKLKKC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					MJOHDLJGANJ.Add(FAGMGGJEEDO.MJOHDLJGANJ);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PNLHMHKLKKC Clone()
			{
				return new PNLHMHKLKKC(this);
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PNLHMHKLKKC);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PNLHMHKLKKC(PNLHMHKLKKC FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				MJOHDLJGANJ = FAGMGGJEEDO.MJOHDLJGANJ.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class BBHAPGINJEB : IMessage<BBHAPGINJEB>, IMessage, IEquatable<BBHAPGINJEB>, IDeepCloneable<BBHAPGINJEB>, IBufferMessage
		{
			private static readonly MessageParser<BBHAPGINJEB> MMNJJHHIGGP = new MessageParser<BBHAPGINJEB>(() => new BBHAPGINJEB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int ODIEHIADGMA = 2;

			private uint EAKBONDPAIC;

			public const int LDEDPMCNDGJ = 3;

			private GJIDKIDDKMH CKOGDKBLCGM;

			public const int GDLHBJJDMIC = 4;

			private uint KGJPFIKJMLB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BBHAPGINJEB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => ABJEDIEEDJO.AJBGJDMNCDO.NestedTypes.get_Item(4);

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
			public uint CAPFJNDIMAF
			{
				get
				{
					return EAKBONDPAIC;
				}
				set
				{
					EAKBONDPAIC = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GJIDKIDDKMH BEGGJMADLDC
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint FBEEBPBMAIC
			{
				get
				{
					return KGJPFIKJMLB;
				}
				set
				{
					KGJPFIKJMLB = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BBHAPGINJEB Clone()
			{
				return new BBHAPGINJEB(this);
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						CAPFJNDIMAF = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						if (CKOGDKBLCGM == null)
						{
							BEGGJMADLDC = new GJIDKIDDKMH();
						}
						NJLELAOLJLP.ReadMessage(BEGGJMADLDC);
						break;
					case 32u:
						FBEEBPBMAIC = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BBHAPGINJEB()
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (CAPFJNDIMAF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(CAPFJNDIMAF);
				}
				if (CKOGDKBLCGM != null)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(BEGGJMADLDC);
				}
				if (FBEEBPBMAIC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(FBEEBPBMAIC);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (CAPFJNDIMAF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CAPFJNDIMAF);
				}
				if (CKOGDKBLCGM != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BEGGJMADLDC);
				}
				if (FBEEBPBMAIC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FBEEBPBMAIC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (CAPFJNDIMAF != 0)
				{
					num ^= CAPFJNDIMAF.GetHashCode();
				}
				if (CKOGDKBLCGM != null)
				{
					num ^= BEGGJMADLDC.GetHashCode();
				}
				if (FBEEBPBMAIC != 0)
				{
					num ^= FBEEBPBMAIC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(BBHAPGINJEB FAGMGGJEEDO)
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
				if (CAPFJNDIMAF != FAGMGGJEEDO.CAPFJNDIMAF)
				{
					return false;
				}
				if (!object.Equals(BEGGJMADLDC, FAGMGGJEEDO.BEGGJMADLDC))
				{
					return false;
				}
				if (FBEEBPBMAIC != FAGMGGJEEDO.FBEEBPBMAIC)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BBHAPGINJEB(BBHAPGINJEB FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				EAKBONDPAIC = FAGMGGJEEDO.EAKBONDPAIC;
				CKOGDKBLCGM = ((FAGMGGJEEDO.CKOGDKBLCGM != null) ? FAGMGGJEEDO.CKOGDKBLCGM.Clone() : null);
				KGJPFIKJMLB = FAGMGGJEEDO.KGJPFIKJMLB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BBHAPGINJEB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.CAPFJNDIMAF != 0)
				{
					CAPFJNDIMAF = FAGMGGJEEDO.CAPFJNDIMAF;
				}
				if (FAGMGGJEEDO.CKOGDKBLCGM != null)
				{
					if (CKOGDKBLCGM == null)
					{
						BEGGJMADLDC = new GJIDKIDDKMH();
					}
					BEGGJMADLDC.MergeFrom(FAGMGGJEEDO.BEGGJMADLDC);
				}
				if (FAGMGGJEEDO.FBEEBPBMAIC != 0)
				{
					FBEEBPBMAIC = FAGMGGJEEDO.FBEEBPBMAIC;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BBHAPGINJEB);
			}
		}

		public sealed class FPDCHBKPFFG : IMessage<FPDCHBKPFFG>, IMessage, IEquatable<FPDCHBKPFFG>, IDeepCloneable<FPDCHBKPFFG>, IBufferMessage
		{
			public enum NNGOOGGGNBI
			{
				None = 0,
				Player = 2,
				Monster = 3,
				Interaction = 4
			}

			private static readonly MessageParser<FPDCHBKPFFG> MMNJJHHIGGP = new MessageParser<FPDCHBKPFFG>(() => new FPDCHBKPFFG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int AFAHGDDEMHD = 1;

			private OEECCOFCAAN OHFEHAPNGJM;

			public const int NOFOOCMELHL = 2;

			public const int GIMGECPADHB = 3;

			public const int HDFPHLMDPAM = 4;

			private object CJDBOJEEKNO;

			private NNGOOGGGNBI BBAOAPFJCJG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<FPDCHBKPFFG> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => ABJEDIEEDJO.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OEECCOFCAAN JHOIKBGPPNG
			{
				get
				{
					return OHFEHAPNGJM;
				}
				set
				{
					OHFEHAPNGJM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GPDIEBILOEA NEPGIDBICHN
			{
				get
				{
					if (BBAOAPFJCJG != NNGOOGGGNBI.Player)
					{
						return null;
					}
					return (GPDIEBILOEA)CJDBOJEEKNO;
				}
				set
				{
					CJDBOJEEKNO = value;
					BBAOAPFJCJG = ((value != null) ? NNGOOGGGNBI.Player : NNGOOGGGNBI.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PNLHMHKLKKC NENHHLCOHPF
			{
				get
				{
					if (BBAOAPFJCJG != NNGOOGGGNBI.Monster)
					{
						return null;
					}
					return (PNLHMHKLKKC)CJDBOJEEKNO;
				}
				set
				{
					CJDBOJEEKNO = value;
					BBAOAPFJCJG = ((value != null) ? NNGOOGGGNBI.Monster : NNGOOGGGNBI.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BBHAPGINJEB DAMCOCEBPJB
			{
				get
				{
					if (BBAOAPFJCJG != NNGOOGGGNBI.Interaction)
					{
						return null;
					}
					return (BBHAPGINJEB)CJDBOJEEKNO;
				}
				set
				{
					CJDBOJEEKNO = value;
					BBAOAPFJCJG = ((value != null) ? NNGOOGGGNBI.Interaction : NNGOOGGGNBI.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NNGOOGGGNBI FBHMAIGJIKH => BBAOAPFJCJG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FPDCHBKPFFG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.JHOIKBGPPNG != OEECCOFCAAN.Add)
				{
					JHOIKBGPPNG = FAGMGGJEEDO.JHOIKBGPPNG;
				}
				switch (FAGMGGJEEDO.FBHMAIGJIKH)
				{
				case NNGOOGGGNBI.Player:
					if (NEPGIDBICHN == null)
					{
						NEPGIDBICHN = new GPDIEBILOEA();
					}
					NEPGIDBICHN.MergeFrom(FAGMGGJEEDO.NEPGIDBICHN);
					break;
				case NNGOOGGGNBI.Monster:
					if (NENHHLCOHPF == null)
					{
						NENHHLCOHPF = new PNLHMHKLKKC();
					}
					NENHHLCOHPF.MergeFrom(FAGMGGJEEDO.NENHHLCOHPF);
					break;
				case NNGOOGGGNBI.Interaction:
					if (DAMCOCEBPJB == null)
					{
						DAMCOCEBPJB = new BBHAPGINJEB();
					}
					DAMCOCEBPJB.MergeFrom(FAGMGGJEEDO.DAMCOCEBPJB);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FPDCHBKPFFG Clone()
			{
				return new FPDCHBKPFFG(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (JHOIKBGPPNG != OEECCOFCAAN.Add)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)JHOIKBGPPNG);
				}
				if (BBAOAPFJCJG == NNGOOGGGNBI.Player)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NEPGIDBICHN);
				}
				if (BBAOAPFJCJG == NNGOOGGGNBI.Monster)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NENHHLCOHPF);
				}
				if (BBAOAPFJCJG == NNGOOGGGNBI.Interaction)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(DAMCOCEBPJB);
				}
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
				if (JHOIKBGPPNG != OEECCOFCAAN.Add)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)JHOIKBGPPNG);
				}
				if (BBAOAPFJCJG == NNGOOGGGNBI.Player)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(NEPGIDBICHN);
				}
				if (BBAOAPFJCJG == NNGOOGGGNBI.Monster)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(NENHHLCOHPF);
				}
				if (BBAOAPFJCJG == NNGOOGGGNBI.Interaction)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(DAMCOCEBPJB);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
						JHOIKBGPPNG = (OEECCOFCAAN)NJLELAOLJLP.ReadEnum();
						break;
					case 18u:
					{
						GPDIEBILOEA gPDIEBILOEA = new GPDIEBILOEA();
						if (BBAOAPFJCJG == NNGOOGGGNBI.Player)
						{
							gPDIEBILOEA.MergeFrom(NEPGIDBICHN);
						}
						NJLELAOLJLP.ReadMessage(gPDIEBILOEA);
						NEPGIDBICHN = gPDIEBILOEA;
						break;
					}
					case 26u:
					{
						PNLHMHKLKKC pNLHMHKLKKC = new PNLHMHKLKKC();
						if (BBAOAPFJCJG == NNGOOGGGNBI.Monster)
						{
							pNLHMHKLKKC.MergeFrom(NENHHLCOHPF);
						}
						NJLELAOLJLP.ReadMessage(pNLHMHKLKKC);
						NENHHLCOHPF = pNLHMHKLKKC;
						break;
					}
					case 34u:
					{
						BBHAPGINJEB bBHAPGINJEB = new BBHAPGINJEB();
						if (BBAOAPFJCJG == NNGOOGGGNBI.Interaction)
						{
							bBHAPGINJEB.MergeFrom(DAMCOCEBPJB);
						}
						NJLELAOLJLP.ReadMessage(bBHAPGINJEB);
						DAMCOCEBPJB = bBHAPGINJEB;
						break;
					}
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FPDCHBKPFFG(FPDCHBKPFFG FAGMGGJEEDO)
				: this()
			{
				OHFEHAPNGJM = FAGMGGJEEDO.OHFEHAPNGJM;
				switch (FAGMGGJEEDO.FBHMAIGJIKH)
				{
				case NNGOOGGGNBI.Player:
					NEPGIDBICHN = FAGMGGJEEDO.NEPGIDBICHN.Clone();
					break;
				case NNGOOGGGNBI.Monster:
					NENHHLCOHPF = FAGMGGJEEDO.NENHHLCOHPF.Clone();
					break;
				case NNGOOGGGNBI.Interaction:
					DAMCOCEBPJB = FAGMGGJEEDO.DAMCOCEBPJB.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FPDCHBKPFFG()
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
			public void OICGOLJKMKK()
			{
				BBAOAPFJCJG = NNGOOGGGNBI.None;
				CJDBOJEEKNO = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FPDCHBKPFFG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (JHOIKBGPPNG != FAGMGGJEEDO.JHOIKBGPPNG)
				{
					return false;
				}
				if (!object.Equals(NEPGIDBICHN, FAGMGGJEEDO.NEPGIDBICHN))
				{
					return false;
				}
				if (!object.Equals(NENHHLCOHPF, FAGMGGJEEDO.NENHHLCOHPF))
				{
					return false;
				}
				if (!object.Equals(DAMCOCEBPJB, FAGMGGJEEDO.DAMCOCEBPJB))
				{
					return false;
				}
				if (FBHMAIGJIKH != FAGMGGJEEDO.FBHMAIGJIKH)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FPDCHBKPFFG);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (JHOIKBGPPNG != OEECCOFCAAN.Add)
				{
					num ^= JHOIKBGPPNG.GetHashCode();
				}
				if (BBAOAPFJCJG == NNGOOGGGNBI.Player)
				{
					num ^= NEPGIDBICHN.GetHashCode();
				}
				if (BBAOAPFJCJG == NNGOOGGGNBI.Monster)
				{
					num ^= NENHHLCOHPF.GetHashCode();
				}
				if (BBAOAPFJCJG == NNGOOGGGNBI.Interaction)
				{
					num ^= DAMCOCEBPJB.GetHashCode();
				}
				num ^= (int)BBAOAPFJCJG;
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<ABJEDIEEDJO> MMNJJHHIGGP = new MessageParser<ABJEDIEEDJO>(() => new ABJEDIEEDJO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CABBCNEDDMO = 1;

	private static readonly FieldCodec<ADPAILIINPA.FPDCHBKPFFG> OPEIPHDNJLH = FieldCodec.ForMessage(10u, ADPAILIINPA.FPDCHBKPFFG.IDHIIDONIOL);

	private readonly RepeatedField<ADPAILIINPA.FPDCHBKPFFG> PECECFMAIGO = new RepeatedField<ADPAILIINPA.FPDCHBKPFFG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ABJEDIEEDJO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(17);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ADPAILIINPA.FPDCHBKPFFG> GAJFBCCFMKM => PECECFMAIGO;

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
				PECECFMAIGO.AddEntriesFrom(ref NJLELAOLJLP, OPEIPHDNJLH);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PECECFMAIGO.WriteTo(ref PIDKCNDGKEF, OPEIPHDNJLH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ABJEDIEEDJO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PECECFMAIGO.Add(FAGMGGJEEDO.PECECFMAIGO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += PECECFMAIGO.CalculateSize(OPEIPHDNJLH);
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PECECFMAIGO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ABJEDIEEDJO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ABJEDIEEDJO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PECECFMAIGO.Equals(FAGMGGJEEDO.PECECFMAIGO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ABJEDIEEDJO(ABJEDIEEDJO FAGMGGJEEDO)
		: this()
	{
		PECECFMAIGO = FAGMGGJEEDO.PECECFMAIGO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ABJEDIEEDJO Clone()
	{
		return new ABJEDIEEDJO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ABJEDIEEDJO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
