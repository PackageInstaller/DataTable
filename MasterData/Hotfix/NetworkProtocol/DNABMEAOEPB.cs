using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DNABMEAOEPB : IMessage<DNABMEAOEPB>, IMessage, IEquatable<DNABMEAOEPB>, IDeepCloneable<DNABMEAOEPB>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class FDJAJEHJMLO
	{
		public sealed class KJBJOPJLNPI : IMessage<KJBJOPJLNPI>, IMessage, IEquatable<KJBJOPJLNPI>, IDeepCloneable<KJBJOPJLNPI>, IBufferMessage
		{
			private static readonly MessageParser<KJBJOPJLNPI> MMNJJHHIGGP = new MessageParser<KJBJOPJLNPI>(() => new KJBJOPJLNPI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CBGJOBGLCBP = 4;

			private int EFLBNONBGNB;

			public const int KBKDDJBIKGH = 5;

			private int HJIKHNFJIOP;

			public const int GJCMAMKAEBM = 6;

			private int HJOALBFPNEP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<KJBJOPJLNPI> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KJBJOPJLNPI FAGMGGJEEDO)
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
			public KJBJOPJLNPI()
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
					case 32u:
						IKJFNPEOLAC = NJLELAOLJLP.ReadInt32();
						break;
					case 40u:
						GDHJNDIODKJ = NJLELAOLJLP.ReadInt32();
						break;
					case 48u:
						EBPAPNPPMIB = NJLELAOLJLP.ReadInt32();
						break;
					}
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
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(KJBJOPJLNPI FAGMGGJEEDO)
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
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KJBJOPJLNPI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KJBJOPJLNPI(KJBJOPJLNPI FAGMGGJEEDO)
				: this()
			{
				EFLBNONBGNB = FAGMGGJEEDO.EFLBNONBGNB;
				HJIKHNFJIOP = FAGMGGJEEDO.HJIKHNFJIOP;
				HJOALBFPNEP = FAGMGGJEEDO.HJOALBFPNEP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KJBJOPJLNPI Clone()
			{
				return new KJBJOPJLNPI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}

		public sealed class ALFDBFFAIOA : IMessage<ALFDBFFAIOA>, IMessage, IEquatable<ALFDBFFAIOA>, IDeepCloneable<ALFDBFFAIOA>, IBufferMessage
		{
			private static readonly MessageParser<ALFDBFFAIOA> MMNJJHHIGGP = new MessageParser<ALFDBFFAIOA>(() => new ALFDBFFAIOA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int ACLDGBKHOCO = 1;

			private static readonly FieldCodec<KJBJOPJLNPI> JCJEFEPJDDF = FieldCodec.ForMessage(10u, KJBJOPJLNPI.IDHIIDONIOL);

			private readonly RepeatedField<KJBJOPJLNPI> FGKHLDKKLJL = new RepeatedField<KJBJOPJLNPI>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<ALFDBFFAIOA> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<KJBJOPJLNPI> EMDBBMAPFPJ => FGKHLDKKLJL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				FGKHLDKKLJL.WriteTo(ref PIDKCNDGKEF, JCJEFEPJDDF);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(ALFDBFFAIOA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!FGKHLDKKLJL.Equals(FAGMGGJEEDO.FGKHLDKKLJL))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ALFDBFFAIOA()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += FGKHLDKKLJL.CalculateSize(JCJEFEPJDDF);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ALFDBFFAIOA Clone()
			{
				return new ALFDBFFAIOA(this);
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
						FGKHLDKKLJL.AddEntriesFrom(ref NJLELAOLJLP, JCJEFEPJDDF);
					}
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ALFDBFFAIOA);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ALFDBFFAIOA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					FGKHLDKKLJL.Add(FAGMGGJEEDO.FGKHLDKKLJL);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ALFDBFFAIOA(ALFDBFFAIOA FAGMGGJEEDO)
				: this()
			{
				FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= FGKHLDKKLJL.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class GIGHLIAKMLL : IMessage<GIGHLIAKMLL>, IMessage, IEquatable<GIGHLIAKMLL>, IDeepCloneable<GIGHLIAKMLL>, IBufferMessage
		{
			private static readonly MessageParser<GIGHLIAKMLL> MMNJJHHIGGP = new MessageParser<GIGHLIAKMLL>(() => new GIGHLIAKMLL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int AHPCCAMPION = 2;

			private static readonly FieldCodec<KJBJOPJLNPI> JCJEFEPJDDF = FieldCodec.ForMessage(18u, KJBJOPJLNPI.IDHIIDONIOL);

			private readonly RepeatedField<KJBJOPJLNPI> FGKHLDKKLJL = new RepeatedField<KJBJOPJLNPI>();

			public const int FAKMHJIJPKI = 6;

			private int BAAIJAJGJBA;

			public const int HGDPAEDOMCG = 4;

			private int NPLJLMHKGDE;

			public const int JCPFIHABGJF = 5;

			private KJBJOPJLNPI EBCFFIJJPBG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<GIGHLIAKMLL> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
			public RepeatedField<KJBJOPJLNPI> IJKEAFKNBND => FGKHLDKKLJL;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int OIHOGHDOJED
			{
				get
				{
					return NPLJLMHKGDE;
				}
				set
				{
					NPLJLMHKGDE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KJBJOPJLNPI FMGBEOFMIDM
			{
				get
				{
					return EBCFFIJJPBG;
				}
				set
				{
					EBCFFIJJPBG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GIGHLIAKMLL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				num += FGKHLDKKLJL.CalculateSize(JCJEFEPJDDF);
				if (IONGNCKDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(IONGNCKDGBP);
				}
				if (OIHOGHDOJED != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(OIHOGHDOJED);
				}
				if (EBCFFIJJPBG != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FMGBEOFMIDM);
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
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				FGKHLDKKLJL.WriteTo(ref PIDKCNDGKEF, JCJEFEPJDDF);
				if (OIHOGHDOJED != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteInt32(OIHOGHDOJED);
				}
				if (EBCFFIJJPBG != null)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(FMGBEOFMIDM);
				}
				if (IONGNCKDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteInt32(IONGNCKDGBP);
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
			public GIGHLIAKMLL(GIGHLIAKMLL FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL.Clone();
				BAAIJAJGJBA = FAGMGGJEEDO.BAAIJAJGJBA;
				NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
				EBCFFIJJPBG = ((FAGMGGJEEDO.EBCFFIJJPBG != null) ? FAGMGGJEEDO.EBCFFIJJPBG.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GIGHLIAKMLL()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GIGHLIAKMLL Clone()
			{
				return new GIGHLIAKMLL(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(GIGHLIAKMLL FAGMGGJEEDO)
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
				if (!FGKHLDKKLJL.Equals(FAGMGGJEEDO.FGKHLDKKLJL))
				{
					return false;
				}
				if (IONGNCKDGBP != FAGMGGJEEDO.IONGNCKDGBP)
				{
					return false;
				}
				if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
				{
					return false;
				}
				if (!object.Equals(FMGBEOFMIDM, FAGMGGJEEDO.FMGBEOFMIDM))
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						FGKHLDKKLJL.AddEntriesFrom(ref NJLELAOLJLP, JCJEFEPJDDF);
						break;
					case 32u:
						OIHOGHDOJED = NJLELAOLJLP.ReadInt32();
						break;
					case 42u:
						if (EBCFFIJJPBG == null)
						{
							FMGBEOFMIDM = new KJBJOPJLNPI();
						}
						NJLELAOLJLP.ReadMessage(FMGBEOFMIDM);
						break;
					case 48u:
						IONGNCKDGBP = NJLELAOLJLP.ReadInt32();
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
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				num ^= FGKHLDKKLJL.GetHashCode();
				if (IONGNCKDGBP != 0)
				{
					num ^= IONGNCKDGBP.GetHashCode();
				}
				if (OIHOGHDOJED != 0)
				{
					num ^= OIHOGHDOJED.GetHashCode();
				}
				if (EBCFFIJJPBG != null)
				{
					num ^= FMGBEOFMIDM.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(GIGHLIAKMLL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				FGKHLDKKLJL.Add(FAGMGGJEEDO.FGKHLDKKLJL);
				if (FAGMGGJEEDO.IONGNCKDGBP != 0)
				{
					IONGNCKDGBP = FAGMGGJEEDO.IONGNCKDGBP;
				}
				if (FAGMGGJEEDO.OIHOGHDOJED != 0)
				{
					OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
				}
				if (FAGMGGJEEDO.EBCFFIJJPBG != null)
				{
					if (EBCFFIJJPBG == null)
					{
						FMGBEOFMIDM = new KJBJOPJLNPI();
					}
					FMGBEOFMIDM.MergeFrom(FAGMGGJEEDO.FMGBEOFMIDM);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class LACIAFFHDED : IMessage<LACIAFFHDED>, IMessage, IEquatable<LACIAFFHDED>, IDeepCloneable<LACIAFFHDED>, IBufferMessage
		{
			private static readonly MessageParser<LACIAFFHDED> MMNJJHHIGGP = new MessageParser<LACIAFFHDED>(() => new LACIAFFHDED());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int AHPCCAMPION = 2;

			private KJBJOPJLNPI FGKHLDKKLJL;

			public const int FAKMHJIJPKI = 6;

			private int BAAIJAJGJBA;

			public const int PMMEHNFNKFM = 4;

			private uint BFFCAJPHALA;

			public const int PBHEIAHKNJD = 5;

			private IIDEKIDLJAD GNLIAMDGJOG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LACIAFFHDED> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KJBJOPJLNPI IJKEAFKNBND
			{
				get
				{
					return FGKHLDKKLJL;
				}
				set
				{
					FGKHLDKKLJL = value;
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HDEKOGOEOCI
			{
				get
				{
					return BFFCAJPHALA;
				}
				set
				{
					BFFCAJPHALA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IIDEKIDLJAD LPKNPCOLKDJ
			{
				get
				{
					return GNLIAMDGJOG;
				}
				set
				{
					GNLIAMDGJOG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LACIAFFHDED FAGMGGJEEDO)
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
				if (!object.Equals(IJKEAFKNBND, FAGMGGJEEDO.IJKEAFKNBND))
				{
					return false;
				}
				if (IONGNCKDGBP != FAGMGGJEEDO.IONGNCKDGBP)
				{
					return false;
				}
				if (HDEKOGOEOCI != FAGMGGJEEDO.HDEKOGOEOCI)
				{
					return false;
				}
				if (!object.Equals(LPKNPCOLKDJ, FAGMGGJEEDO.LPKNPCOLKDJ))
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
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (FGKHLDKKLJL != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(IJKEAFKNBND);
				}
				if (IONGNCKDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(IONGNCKDGBP);
				}
				if (HDEKOGOEOCI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HDEKOGOEOCI);
				}
				if (GNLIAMDGJOG != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LPKNPCOLKDJ);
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
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (FGKHLDKKLJL != null)
				{
					num ^= IJKEAFKNBND.GetHashCode();
				}
				if (IONGNCKDGBP != 0)
				{
					num ^= IONGNCKDGBP.GetHashCode();
				}
				if (HDEKOGOEOCI != 0)
				{
					num ^= HDEKOGOEOCI.GetHashCode();
				}
				if (GNLIAMDGJOG != null)
				{
					num ^= LPKNPCOLKDJ.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LACIAFFHDED FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.FGKHLDKKLJL != null)
				{
					if (FGKHLDKKLJL == null)
					{
						IJKEAFKNBND = new KJBJOPJLNPI();
					}
					IJKEAFKNBND.MergeFrom(FAGMGGJEEDO.IJKEAFKNBND);
				}
				if (FAGMGGJEEDO.IONGNCKDGBP != 0)
				{
					IONGNCKDGBP = FAGMGGJEEDO.IONGNCKDGBP;
				}
				if (FAGMGGJEEDO.HDEKOGOEOCI != 0)
				{
					HDEKOGOEOCI = FAGMGGJEEDO.HDEKOGOEOCI;
				}
				if (FAGMGGJEEDO.GNLIAMDGJOG != null)
				{
					if (GNLIAMDGJOG == null)
					{
						LPKNPCOLKDJ = new IIDEKIDLJAD();
					}
					LPKNPCOLKDJ.MergeFrom(FAGMGGJEEDO.LPKNPCOLKDJ);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LACIAFFHDED()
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
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (FGKHLDKKLJL != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(IJKEAFKNBND);
				}
				if (HDEKOGOEOCI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(HDEKOGOEOCI);
				}
				if (GNLIAMDGJOG != null)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(LPKNPCOLKDJ);
				}
				if (IONGNCKDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteInt32(IONGNCKDGBP);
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LACIAFFHDED);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LACIAFFHDED(LACIAFFHDED FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				FGKHLDKKLJL = ((FAGMGGJEEDO.FGKHLDKKLJL != null) ? FAGMGGJEEDO.FGKHLDKKLJL.Clone() : null);
				BAAIJAJGJBA = FAGMGGJEEDO.BAAIJAJGJBA;
				BFFCAJPHALA = FAGMGGJEEDO.BFFCAJPHALA;
				GNLIAMDGJOG = ((FAGMGGJEEDO.GNLIAMDGJOG != null) ? FAGMGGJEEDO.GNLIAMDGJOG.Clone() : null);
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
					case 8u:
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						if (FGKHLDKKLJL == null)
						{
							IJKEAFKNBND = new KJBJOPJLNPI();
						}
						NJLELAOLJLP.ReadMessage(IJKEAFKNBND);
						break;
					case 32u:
						HDEKOGOEOCI = NJLELAOLJLP.ReadUInt32();
						break;
					case 42u:
						if (GNLIAMDGJOG == null)
						{
							LPKNPCOLKDJ = new IIDEKIDLJAD();
						}
						NJLELAOLJLP.ReadMessage(LPKNPCOLKDJ);
						break;
					case 48u:
						IONGNCKDGBP = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LACIAFFHDED Clone()
			{
				return new LACIAFFHDED(this);
			}
		}

		public sealed class IIDEKIDLJAD : IMessage<IIDEKIDLJAD>, IMessage, IEquatable<IIDEKIDLJAD>, IDeepCloneable<IIDEKIDLJAD>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class KAEEGAPDDLG
			{
				public enum MFHLLBJMDME
				{
					[OriginalName("Default")]
					Default,
					[OriginalName("Loop")]
					Loop,
					[OriginalName("Repeated")]
					Repeated
				}

				public sealed class AAHJCIAIIIK : IMessage<AAHJCIAIIIK>, IMessage, IEquatable<AAHJCIAIIIK>, IDeepCloneable<AAHJCIAIIIK>, IBufferMessage
				{
					private static readonly MessageParser<AAHJCIAIIIK> MMNJJHHIGGP = new MessageParser<AAHJCIAIIIK>(() => new AAHJCIAIIIK());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int DOCHGJODDMI = 1;

					private int NLFIFIOECCD;

					public const int LPPNKIMBNHB = 2;

					private int NMMHJLFEBGL;

					public const int NEDLMANDALA = 3;

					private int NONGOHNMPLO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<AAHJCIAIIIK> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => IIDEKIDLJAD.AJBGJDMNCDO.NestedTypes.get_Item(0);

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
					public int KOKDAPHLDLA
					{
						get
						{
							return NONGOHNMPLO;
						}
						set
						{
							NONGOHNMPLO = value;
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
								BDFDDDMNJBL = NJLELAOLJLP.ReadInt32();
								break;
							case 16u:
								AOHJHBNOAIM = NJLELAOLJLP.ReadInt32();
								break;
							case 24u:
								KOKDAPHLDLA = NJLELAOLJLP.ReadInt32();
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(AAHJCIAIIIK FAGMGGJEEDO)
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
						if (AOHJHBNOAIM != FAGMGGJEEDO.AOHJHBNOAIM)
						{
							return false;
						}
						if (KOKDAPHLDLA != FAGMGGJEEDO.KOKDAPHLDLA)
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

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (BDFDDDMNJBL != 0)
						{
							num ^= BDFDDDMNJBL.GetHashCode();
						}
						if (AOHJHBNOAIM != 0)
						{
							num ^= AOHJHBNOAIM.GetHashCode();
						}
						if (KOKDAPHLDLA != 0)
						{
							num ^= KOKDAPHLDLA.GetHashCode();
						}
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

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public AAHJCIAIIIK Clone()
					{
						return new AAHJCIAIIIK(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public AAHJCIAIIIK()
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
						if (BDFDDDMNJBL != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(BDFDDDMNJBL);
						}
						if (AOHJHBNOAIM != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(AOHJHBNOAIM);
						}
						if (KOKDAPHLDLA != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(KOKDAPHLDLA);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public AAHJCIAIIIK(AAHJCIAIIIK FAGMGGJEEDO)
						: this()
					{
						NLFIFIOECCD = FAGMGGJEEDO.NLFIFIOECCD;
						NMMHJLFEBGL = FAGMGGJEEDO.NMMHJLFEBGL;
						NONGOHNMPLO = FAGMGGJEEDO.NONGOHNMPLO;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						if (AOHJHBNOAIM != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteInt32(AOHJHBNOAIM);
						}
						if (KOKDAPHLDLA != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteInt32(KOKDAPHLDLA);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(AAHJCIAIIIK FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.BDFDDDMNJBL != 0)
							{
								BDFDDDMNJBL = FAGMGGJEEDO.BDFDDDMNJBL;
							}
							if (FAGMGGJEEDO.AOHJHBNOAIM != 0)
							{
								AOHJHBNOAIM = FAGMGGJEEDO.AOHJHBNOAIM;
							}
							if (FAGMGGJEEDO.KOKDAPHLDLA != 0)
							{
								KOKDAPHLDLA = FAGMGGJEEDO.KOKDAPHLDLA;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as AAHJCIAIIIK);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}
				}
			}

			private static readonly MessageParser<IIDEKIDLJAD> MMNJJHHIGGP = new MessageParser<IIDEKIDLJAD>(() => new IIDEKIDLJAD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PCONFBLLKLI = 1;

			private bool BDGLBKNHIKP;

			public const int NEDLMANDALA = 2;

			private int NONGOHNMPLO;

			public const int AHPCCAMPION = 3;

			private static readonly FieldCodec<KAEEGAPDDLG.AAHJCIAIIIK> JCJEFEPJDDF = FieldCodec.ForMessage(26u, KAEEGAPDDLG.AAHJCIAIIIK.IDHIIDONIOL);

			private readonly RepeatedField<KAEEGAPDDLG.AAHJCIAIIIK> FGKHLDKKLJL = new RepeatedField<KAEEGAPDDLG.AAHJCIAIIIK>();

			public const int CMBNPFFNNGH = 4;

			private static readonly FieldCodec<FADCBGEKEJF> MMJKBJFFFCC = FieldCodec.ForMessage(34u, FADCBGEKEJF.IDHIIDONIOL);

			private readonly RepeatedField<FADCBGEKEJF> NNDOKNNHICP = new RepeatedField<FADCBGEKEJF>();

			public const int BBIPDPNEPMA = 5;

			private KAEEGAPDDLG.MFHLLBJMDME CHPAMEFHNNN;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<IIDEKIDLJAD> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool ILJAGGEBBPE
			{
				get
				{
					return BDGLBKNHIKP;
				}
				set
				{
					BDGLBKNHIKP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int KOKDAPHLDLA
			{
				get
				{
					return NONGOHNMPLO;
				}
				set
				{
					NONGOHNMPLO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<KAEEGAPDDLG.AAHJCIAIIIK> IJKEAFKNBND => FGKHLDKKLJL;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<FADCBGEKEJF> EKKLDHNCDHF => NNDOKNNHICP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KAEEGAPDDLG.MFHLLBJMDME LOHPHPFCDDD
			{
				get
				{
					return CHPAMEFHNNN;
				}
				set
				{
					CHPAMEFHNNN = value;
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
			public override int GetHashCode()
			{
				int num = 1;
				if (ILJAGGEBBPE)
				{
					num ^= ILJAGGEBBPE.GetHashCode();
				}
				if (KOKDAPHLDLA != 0)
				{
					num ^= KOKDAPHLDLA.GetHashCode();
				}
				num ^= FGKHLDKKLJL.GetHashCode();
				num ^= NNDOKNNHICP.GetHashCode();
				if (LOHPHPFCDDD != KAEEGAPDDLG.MFHLLBJMDME.Default)
				{
					num ^= LOHPHPFCDDD.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(IIDEKIDLJAD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (ILJAGGEBBPE != FAGMGGJEEDO.ILJAGGEBBPE)
				{
					return false;
				}
				if (KOKDAPHLDLA != FAGMGGJEEDO.KOKDAPHLDLA)
				{
					return false;
				}
				if (!FGKHLDKKLJL.Equals(FAGMGGJEEDO.FGKHLDKKLJL))
				{
					return false;
				}
				if (!NNDOKNNHICP.Equals(FAGMGGJEEDO.NNDOKNNHICP))
				{
					return false;
				}
				if (LOHPHPFCDDD != FAGMGGJEEDO.LOHPHPFCDDD)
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
						ILJAGGEBBPE = NJLELAOLJLP.ReadBool();
						break;
					case 16u:
						KOKDAPHLDLA = NJLELAOLJLP.ReadInt32();
						break;
					case 26u:
						FGKHLDKKLJL.AddEntriesFrom(ref NJLELAOLJLP, JCJEFEPJDDF);
						break;
					case 34u:
						NNDOKNNHICP.AddEntriesFrom(ref NJLELAOLJLP, MMJKBJFFFCC);
						break;
					case 40u:
						LOHPHPFCDDD = (KAEEGAPDDLG.MFHLLBJMDME)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(IIDEKIDLJAD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.ILJAGGEBBPE)
					{
						ILJAGGEBBPE = FAGMGGJEEDO.ILJAGGEBBPE;
					}
					if (FAGMGGJEEDO.KOKDAPHLDLA != 0)
					{
						KOKDAPHLDLA = FAGMGGJEEDO.KOKDAPHLDLA;
					}
					FGKHLDKKLJL.Add(FAGMGGJEEDO.FGKHLDKKLJL);
					NNDOKNNHICP.Add(FAGMGGJEEDO.NNDOKNNHICP);
					if (FAGMGGJEEDO.LOHPHPFCDDD != KAEEGAPDDLG.MFHLLBJMDME.Default)
					{
						LOHPHPFCDDD = FAGMGGJEEDO.LOHPHPFCDDD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (ILJAGGEBBPE)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteBool(ILJAGGEBBPE);
				}
				if (KOKDAPHLDLA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(KOKDAPHLDLA);
				}
				FGKHLDKKLJL.WriteTo(ref PIDKCNDGKEF, JCJEFEPJDDF);
				NNDOKNNHICP.WriteTo(ref PIDKCNDGKEF, MMJKBJFFFCC);
				if (LOHPHPFCDDD != KAEEGAPDDLG.MFHLLBJMDME.Default)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteEnum((int)LOHPHPFCDDD);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IIDEKIDLJAD Clone()
			{
				return new IIDEKIDLJAD(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IIDEKIDLJAD()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (ILJAGGEBBPE)
				{
					num += 2;
				}
				if (KOKDAPHLDLA != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(KOKDAPHLDLA);
				}
				num += FGKHLDKKLJL.CalculateSize(JCJEFEPJDDF);
				num += NNDOKNNHICP.CalculateSize(MMJKBJFFFCC);
				if (LOHPHPFCDDD != KAEEGAPDDLG.MFHLLBJMDME.Default)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)LOHPHPFCDDD);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IIDEKIDLJAD(IIDEKIDLJAD FAGMGGJEEDO)
				: this()
			{
				BDGLBKNHIKP = FAGMGGJEEDO.BDGLBKNHIKP;
				NONGOHNMPLO = FAGMGGJEEDO.NONGOHNMPLO;
				FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL.Clone();
				NNDOKNNHICP = FAGMGGJEEDO.NNDOKNNHICP.Clone();
				CHPAMEFHNNN = FAGMGGJEEDO.CHPAMEFHNNN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IIDEKIDLJAD);
			}
		}

		public sealed class LOPFAOKNDKM : IMessage<LOPFAOKNDKM>, IMessage, IEquatable<LOPFAOKNDKM>, IDeepCloneable<LOPFAOKNDKM>, IBufferMessage
		{
			private static readonly MessageParser<LOPFAOKNDKM> MMNJJHHIGGP = new MessageParser<LOPFAOKNDKM>(() => new LOPFAOKNDKM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OKOKDGKOAPN = 1;

			private KJBJOPJLNPI MPEIHIIDOJN;

			public const int GEJAMINLOPH = 2;

			private KJBJOPJLNPI GPEODOBNHJG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LOPFAOKNDKM> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KJBJOPJLNPI HCHNCGEBMHJ
			{
				get
				{
					return MPEIHIIDOJN;
				}
				set
				{
					MPEIHIIDOJN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KJBJOPJLNPI CJOAJOCILBK
			{
				get
				{
					return GPEODOBNHJG;
				}
				set
				{
					GPEODOBNHJG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LOPFAOKNDKM()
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
			public override int GetHashCode()
			{
				int num = 1;
				if (MPEIHIIDOJN != null)
				{
					num ^= HCHNCGEBMHJ.GetHashCode();
				}
				if (GPEODOBNHJG != null)
				{
					num ^= CJOAJOCILBK.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LOPFAOKNDKM Clone()
			{
				return new LOPFAOKNDKM(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LOPFAOKNDKM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.MPEIHIIDOJN != null)
				{
					if (MPEIHIIDOJN == null)
					{
						HCHNCGEBMHJ = new KJBJOPJLNPI();
					}
					HCHNCGEBMHJ.MergeFrom(FAGMGGJEEDO.HCHNCGEBMHJ);
				}
				if (FAGMGGJEEDO.GPEODOBNHJG != null)
				{
					if (GPEODOBNHJG == null)
					{
						CJOAJOCILBK = new KJBJOPJLNPI();
					}
					CJOAJOCILBK.MergeFrom(FAGMGGJEEDO.CJOAJOCILBK);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MPEIHIIDOJN != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(HCHNCGEBMHJ);
				}
				if (GPEODOBNHJG != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(CJOAJOCILBK);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(LOPFAOKNDKM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(HCHNCGEBMHJ, FAGMGGJEEDO.HCHNCGEBMHJ))
				{
					return false;
				}
				if (!object.Equals(CJOAJOCILBK, FAGMGGJEEDO.CJOAJOCILBK))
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
				if (MPEIHIIDOJN != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HCHNCGEBMHJ);
				}
				if (GPEODOBNHJG != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CJOAJOCILBK);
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
					case 10u:
						if (MPEIHIIDOJN == null)
						{
							HCHNCGEBMHJ = new KJBJOPJLNPI();
						}
						NJLELAOLJLP.ReadMessage(HCHNCGEBMHJ);
						break;
					case 18u:
						if (GPEODOBNHJG == null)
						{
							CJOAJOCILBK = new KJBJOPJLNPI();
						}
						NJLELAOLJLP.ReadMessage(CJOAJOCILBK);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LOPFAOKNDKM(LOPFAOKNDKM FAGMGGJEEDO)
				: this()
			{
				MPEIHIIDOJN = ((FAGMGGJEEDO.MPEIHIIDOJN != null) ? FAGMGGJEEDO.MPEIHIIDOJN.Clone() : null);
				GPEODOBNHJG = ((FAGMGGJEEDO.GPEODOBNHJG != null) ? FAGMGGJEEDO.GPEODOBNHJG.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LOPFAOKNDKM);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
		}

		public sealed class FADCBGEKEJF : IMessage<FADCBGEKEJF>, IMessage, IEquatable<FADCBGEKEJF>, IDeepCloneable<FADCBGEKEJF>, IBufferMessage
		{
			private static readonly MessageParser<FADCBGEKEJF> MMNJJHHIGGP = new MessageParser<FADCBGEKEJF>(() => new FADCBGEKEJF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int FLNHCCGEKOO = 1;

			private KJBJOPJLNPI EHKOIFELGJN;

			public const int HEFICPKLHKO = 2;

			private KJBJOPJLNPI DJBFNEHMMBK;

			public const int OPPIPLPPHEJ = 3;

			private static readonly FieldCodec<LOPFAOKNDKM> CONBKELHFJP = FieldCodec.ForMessage(26u, LOPFAOKNDKM.IDHIIDONIOL);

			private readonly RepeatedField<LOPFAOKNDKM> PFALFFKMPBL = new RepeatedField<LOPFAOKNDKM>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FADCBGEKEJF> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KJBJOPJLNPI OIAKFEKMHOE
			{
				get
				{
					return EHKOIFELGJN;
				}
				set
				{
					EHKOIFELGJN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KJBJOPJLNPI CKGFLJLBELD
			{
				get
				{
					return DJBFNEHMMBK;
				}
				set
				{
					DJBFNEHMMBK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<LOPFAOKNDKM> ICCDHMGMLCM => PFALFFKMPBL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FADCBGEKEJF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.EHKOIFELGJN != null)
				{
					if (EHKOIFELGJN == null)
					{
						OIAKFEKMHOE = new KJBJOPJLNPI();
					}
					OIAKFEKMHOE.MergeFrom(FAGMGGJEEDO.OIAKFEKMHOE);
				}
				if (FAGMGGJEEDO.DJBFNEHMMBK != null)
				{
					if (DJBFNEHMMBK == null)
					{
						CKGFLJLBELD = new KJBJOPJLNPI();
					}
					CKGFLJLBELD.MergeFrom(FAGMGGJEEDO.CKGFLJLBELD);
				}
				PFALFFKMPBL.Add(FAGMGGJEEDO.PFALFFKMPBL);
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FADCBGEKEJF(FADCBGEKEJF FAGMGGJEEDO)
				: this()
			{
				EHKOIFELGJN = ((FAGMGGJEEDO.EHKOIFELGJN != null) ? FAGMGGJEEDO.EHKOIFELGJN.Clone() : null);
				DJBFNEHMMBK = ((FAGMGGJEEDO.DJBFNEHMMBK != null) ? FAGMGGJEEDO.DJBFNEHMMBK.Clone() : null);
				PFALFFKMPBL = FAGMGGJEEDO.PFALFFKMPBL.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FADCBGEKEJF Clone()
			{
				return new FADCBGEKEJF(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FADCBGEKEJF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(OIAKFEKMHOE, FAGMGGJEEDO.OIAKFEKMHOE))
				{
					return false;
				}
				if (!object.Equals(CKGFLJLBELD, FAGMGGJEEDO.CKGFLJLBELD))
				{
					return false;
				}
				if (!PFALFFKMPBL.Equals(FAGMGGJEEDO.PFALFFKMPBL))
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
				if (EHKOIFELGJN != null)
				{
					num ^= OIAKFEKMHOE.GetHashCode();
				}
				if (DJBFNEHMMBK != null)
				{
					num ^= CKGFLJLBELD.GetHashCode();
				}
				num ^= PFALFFKMPBL.GetHashCode();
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
						if (EHKOIFELGJN == null)
						{
							OIAKFEKMHOE = new KJBJOPJLNPI();
						}
						NJLELAOLJLP.ReadMessage(OIAKFEKMHOE);
						break;
					case 18u:
						if (DJBFNEHMMBK == null)
						{
							CKGFLJLBELD = new KJBJOPJLNPI();
						}
						NJLELAOLJLP.ReadMessage(CKGFLJLBELD);
						break;
					case 26u:
						PFALFFKMPBL.AddEntriesFrom(ref NJLELAOLJLP, CONBKELHFJP);
						break;
					}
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
			public FADCBGEKEJF()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FADCBGEKEJF);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (EHKOIFELGJN != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OIAKFEKMHOE);
				}
				if (DJBFNEHMMBK != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CKGFLJLBELD);
				}
				num += PFALFFKMPBL.CalculateSize(CONBKELHFJP);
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
				if (EHKOIFELGJN != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(OIAKFEKMHOE);
				}
				if (DJBFNEHMMBK != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(CKGFLJLBELD);
				}
				PFALFFKMPBL.WriteTo(ref PIDKCNDGKEF, CONBKELHFJP);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class POHOLPILJDA : IMessage<POHOLPILJDA>, IMessage, IEquatable<POHOLPILJDA>, IDeepCloneable<POHOLPILJDA>, IBufferMessage
		{
			private static readonly MessageParser<POHOLPILJDA> MMNJJHHIGGP = new MessageParser<POHOLPILJDA>(() => new POHOLPILJDA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int EAOCPIOAAIL = 2;

			private uint BOMOCDMIHJH;

			public const int LPOAHBEDAFC = 3;

			private static readonly FieldCodec<BNHIIJHIFPE> GDBGEFEBOBD = FieldCodec.ForMessage(26u, BNHIIJHIFPE.IDHIIDONIOL);

			private readonly RepeatedField<BNHIIJHIFPE> HPDPNHJLKIB = new RepeatedField<BNHIIJHIFPE>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<POHOLPILJDA> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
			public uint ECFJNJHLJDG
			{
				get
				{
					return BOMOCDMIHJH;
				}
				set
				{
					BOMOCDMIHJH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<BNHIIJHIFPE> JGACGNAFFEE => HPDPNHJLKIB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (ECFJNJHLJDG != 0)
				{
					num ^= ECFJNJHLJDG.GetHashCode();
				}
				num ^= HPDPNHJLKIB.GetHashCode();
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(POHOLPILJDA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.ECFJNJHLJDG != 0)
					{
						ECFJNJHLJDG = FAGMGGJEEDO.ECFJNJHLJDG;
					}
					HPDPNHJLKIB.Add(FAGMGGJEEDO.HPDPNHJLKIB);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public POHOLPILJDA Clone()
			{
				return new POHOLPILJDA(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(POHOLPILJDA FAGMGGJEEDO)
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
				if (ECFJNJHLJDG != FAGMGGJEEDO.ECFJNJHLJDG)
				{
					return false;
				}
				if (!HPDPNHJLKIB.Equals(FAGMGGJEEDO.HPDPNHJLKIB))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as POHOLPILJDA);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (ECFJNJHLJDG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ECFJNJHLJDG);
				}
				num += HPDPNHJLKIB.CalculateSize(GDBGEFEBOBD);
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
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (ECFJNJHLJDG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(ECFJNJHLJDG);
				}
				HPDPNHJLKIB.WriteTo(ref PIDKCNDGKEF, GDBGEFEBOBD);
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
			public POHOLPILJDA()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public POHOLPILJDA(POHOLPILJDA FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				BOMOCDMIHJH = FAGMGGJEEDO.BOMOCDMIHJH;
				HPDPNHJLKIB = FAGMGGJEEDO.HPDPNHJLKIB.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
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
						ECFJNJHLJDG = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						HPDPNHJLKIB.AddEntriesFrom(ref NJLELAOLJLP, GDBGEFEBOBD);
						break;
					}
				}
			}
		}

		public sealed class BNHIIJHIFPE : IMessage<BNHIIJHIFPE>, IMessage, IEquatable<BNHIIJHIFPE>, IDeepCloneable<BNHIIJHIFPE>, IBufferMessage
		{
			private static readonly MessageParser<BNHIIJHIFPE> MMNJJHHIGGP = new MessageParser<BNHIIJHIFPE>(() => new BNHIIJHIFPE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int HGDPAEDOMCG = 3;

			private int NPLJLMHKGDE;

			public const int KLKKDEJDHJN = 5;

			private NGJIHOEIPBC PENPNMBMIPM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BNHIIJHIFPE> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
			public int OIHOGHDOJED
			{
				get
				{
					return NPLJLMHKGDE;
				}
				set
				{
					NPLJLMHKGDE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NGJIHOEIPBC HFMEINEPBBE
			{
				get
				{
					return PENPNMBMIPM;
				}
				set
				{
					PENPNMBMIPM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BNHIIJHIFPE FAGMGGJEEDO)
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
				if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
				{
					return false;
				}
				if (!object.Equals(HFMEINEPBBE, FAGMGGJEEDO.HFMEINEPBBE))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BNHIIJHIFPE(BNHIIJHIFPE FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
				PENPNMBMIPM = ((FAGMGGJEEDO.PENPNMBMIPM != null) ? FAGMGGJEEDO.PENPNMBMIPM.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BNHIIJHIFPE);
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
				if (OIHOGHDOJED != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt32(OIHOGHDOJED);
				}
				if (PENPNMBMIPM != null)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(HFMEINEPBBE);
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						OIHOGHDOJED = NJLELAOLJLP.ReadInt32();
						break;
					case 42u:
						if (PENPNMBMIPM == null)
						{
							HFMEINEPBBE = new NGJIHOEIPBC();
						}
						NJLELAOLJLP.ReadMessage(HFMEINEPBBE);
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (OIHOGHDOJED != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(OIHOGHDOJED);
				}
				if (PENPNMBMIPM != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HFMEINEPBBE);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BNHIIJHIFPE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.OIHOGHDOJED != 0)
				{
					OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
				}
				if (FAGMGGJEEDO.PENPNMBMIPM != null)
				{
					if (PENPNMBMIPM == null)
					{
						HFMEINEPBBE = new NGJIHOEIPBC();
					}
					HFMEINEPBBE.MergeFrom(FAGMGGJEEDO.HFMEINEPBBE);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (OIHOGHDOJED != 0)
				{
					num ^= OIHOGHDOJED.GetHashCode();
				}
				if (PENPNMBMIPM != null)
				{
					num ^= HFMEINEPBBE.GetHashCode();
				}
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
			public BNHIIJHIFPE Clone()
			{
				return new BNHIIJHIFPE(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BNHIIJHIFPE()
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

		public sealed class EPDIAHAIOIK : IMessage<EPDIAHAIOIK>, IMessage, IEquatable<EPDIAHAIOIK>, IDeepCloneable<EPDIAHAIOIK>, IBufferMessage
		{
			private static readonly MessageParser<EPDIAHAIOIK> MMNJJHHIGGP = new MessageParser<EPDIAHAIOIK>(() => new EPDIAHAIOIK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int PJMDAACLLLI = 4;

			private uint BOIFIBIGJHD;

			public const int KLKKDEJDHJN = 5;

			private NGJIHOEIPBC PENPNMBMIPM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<EPDIAHAIOIK> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(9);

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
			public uint CDMPNDFNAMH
			{
				get
				{
					return BOIFIBIGJHD;
				}
				set
				{
					BOIFIBIGJHD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NGJIHOEIPBC HFMEINEPBBE
			{
				get
				{
					return PENPNMBMIPM;
				}
				set
				{
					PENPNMBMIPM = value;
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						CDMPNDFNAMH = NJLELAOLJLP.ReadUInt32();
						break;
					case 42u:
						if (PENPNMBMIPM == null)
						{
							HFMEINEPBBE = new NGJIHOEIPBC();
						}
						NJLELAOLJLP.ReadMessage(HFMEINEPBBE);
						break;
					}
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
			public EPDIAHAIOIK(EPDIAHAIOIK FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				BOIFIBIGJHD = FAGMGGJEEDO.BOIFIBIGJHD;
				PENPNMBMIPM = ((FAGMGGJEEDO.PENPNMBMIPM != null) ? FAGMGGJEEDO.PENPNMBMIPM.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(EPDIAHAIOIK FAGMGGJEEDO)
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
				if (CDMPNDFNAMH != FAGMGGJEEDO.CDMPNDFNAMH)
				{
					return false;
				}
				if (!object.Equals(HFMEINEPBBE, FAGMGGJEEDO.HFMEINEPBBE))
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
			public EPDIAHAIOIK Clone()
			{
				return new EPDIAHAIOIK(this);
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
				if (CDMPNDFNAMH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(CDMPNDFNAMH);
				}
				if (PENPNMBMIPM != null)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(HFMEINEPBBE);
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
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (CDMPNDFNAMH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CDMPNDFNAMH);
				}
				if (PENPNMBMIPM != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HFMEINEPBBE);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EPDIAHAIOIK()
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
			public void MergeFrom(EPDIAHAIOIK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.CDMPNDFNAMH != 0)
				{
					CDMPNDFNAMH = FAGMGGJEEDO.CDMPNDFNAMH;
				}
				if (FAGMGGJEEDO.PENPNMBMIPM != null)
				{
					if (PENPNMBMIPM == null)
					{
						HFMEINEPBBE = new NGJIHOEIPBC();
					}
					HFMEINEPBBE.MergeFrom(FAGMGGJEEDO.HFMEINEPBBE);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (CDMPNDFNAMH != 0)
				{
					num ^= CDMPNDFNAMH.GetHashCode();
				}
				if (PENPNMBMIPM != null)
				{
					num ^= HFMEINEPBBE.GetHashCode();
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
				return Equals(FAGMGGJEEDO as EPDIAHAIOIK);
			}
		}

		public sealed class MEGPJOJBFIE : IMessage<MEGPJOJBFIE>, IMessage, IEquatable<MEGPJOJBFIE>, IDeepCloneable<MEGPJOJBFIE>, IBufferMessage
		{
			private static readonly MessageParser<MEGPJOJBFIE> MMNJJHHIGGP = new MessageParser<MEGPJOJBFIE>(() => new MEGPJOJBFIE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int AHPCCAMPION = 2;

			private static readonly FieldCodec<KJBJOPJLNPI> JCJEFEPJDDF = FieldCodec.ForMessage(18u, KJBJOPJLNPI.IDHIIDONIOL);

			private readonly RepeatedField<KJBJOPJLNPI> FGKHLDKKLJL = new RepeatedField<KJBJOPJLNPI>();

			public const int DODJMOELPPH = 3;

			private uint NGKPGOBIJCB;

			public const int PNLFLAIENFE = 4;

			private uint JFMPOPCAKEF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MEGPJOJBFIE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(10);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
			public RepeatedField<KJBJOPJLNPI> IJKEAFKNBND => FGKHLDKKLJL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint EIBFPFABIHG
			{
				get
				{
					return NGKPGOBIJCB;
				}
				set
				{
					NGKPGOBIJCB = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BGODKINNGME
			{
				get
				{
					return JFMPOPCAKEF;
				}
				set
				{
					JFMPOPCAKEF = value;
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						FGKHLDKKLJL.AddEntriesFrom(ref NJLELAOLJLP, JCJEFEPJDDF);
						break;
					case 24u:
						EIBFPFABIHG = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						BGODKINNGME = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MEGPJOJBFIE(MEGPJOJBFIE FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL.Clone();
				NGKPGOBIJCB = FAGMGGJEEDO.NGKPGOBIJCB;
				JFMPOPCAKEF = FAGMGGJEEDO.JFMPOPCAKEF;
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
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				num += FGKHLDKKLJL.CalculateSize(JCJEFEPJDDF);
				if (EIBFPFABIHG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EIBFPFABIHG);
				}
				if (BGODKINNGME != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BGODKINNGME);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MEGPJOJBFIE FAGMGGJEEDO)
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
				if (!FGKHLDKKLJL.Equals(FAGMGGJEEDO.FGKHLDKKLJL))
				{
					return false;
				}
				if (EIBFPFABIHG != FAGMGGJEEDO.EIBFPFABIHG)
				{
					return false;
				}
				if (BGODKINNGME != FAGMGGJEEDO.BGODKINNGME)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MEGPJOJBFIE Clone()
			{
				return new MEGPJOJBFIE(this);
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
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				num ^= FGKHLDKKLJL.GetHashCode();
				if (EIBFPFABIHG != 0)
				{
					num ^= EIBFPFABIHG.GetHashCode();
				}
				if (BGODKINNGME != 0)
				{
					num ^= BGODKINNGME.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MEGPJOJBFIE()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MEGPJOJBFIE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					FGKHLDKKLJL.Add(FAGMGGJEEDO.FGKHLDKKLJL);
					if (FAGMGGJEEDO.EIBFPFABIHG != 0)
					{
						EIBFPFABIHG = FAGMGGJEEDO.EIBFPFABIHG;
					}
					if (FAGMGGJEEDO.BGODKINNGME != 0)
					{
						BGODKINNGME = FAGMGGJEEDO.BGODKINNGME;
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
				return Equals(FAGMGGJEEDO as MEGPJOJBFIE);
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
				FGKHLDKKLJL.WriteTo(ref PIDKCNDGKEF, JCJEFEPJDDF);
				if (EIBFPFABIHG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(EIBFPFABIHG);
				}
				if (BGODKINNGME != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(BGODKINNGME);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class OJKOEFFKLFI : IMessage<OJKOEFFKLFI>, IMessage, IEquatable<OJKOEFFKLFI>, IDeepCloneable<OJKOEFFKLFI>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class MIPFDLNCKJG
			{
				public sealed class CPMGIKDDGLN : IMessage<CPMGIKDDGLN>, IMessage, IEquatable<CPMGIKDDGLN>, IDeepCloneable<CPMGIKDDGLN>, IBufferMessage
				{
					private static readonly MessageParser<CPMGIKDDGLN> MMNJJHHIGGP = new MessageParser<CPMGIKDDGLN>(() => new CPMGIKDDGLN());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int MIEOHHEGMIH = 1;

					private uint NAJBBPEDLOM;

					public const int AHPCCAMPION = 2;

					private static readonly FieldCodec<KJBJOPJLNPI> JCJEFEPJDDF = FieldCodec.ForMessage(18u, KJBJOPJLNPI.IDHIIDONIOL);

					private readonly RepeatedField<KJBJOPJLNPI> FGKHLDKKLJL = new RepeatedField<KJBJOPJLNPI>();

					public const int HGDPAEDOMCG = 3;

					private uint NPLJLMHKGDE;

					public const int EAOCPIOAAIL = 4;

					private uint BOMOCDMIHJH;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<CPMGIKDDGLN> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => OJKOEFFKLFI.AJBGJDMNCDO.NestedTypes.get_Item(1);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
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
					public RepeatedField<KJBJOPJLNPI> IJKEAFKNBND => FGKHLDKKLJL;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint OIHOGHDOJED
					{
						get
						{
							return NPLJLMHKGDE;
						}
						set
						{
							NPLJLMHKGDE = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint ECFJNJHLJDG
					{
						get
						{
							return BOMOCDMIHJH;
						}
						set
						{
							BOMOCDMIHJH = value;
						}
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
						num ^= FGKHLDKKLJL.GetHashCode();
						if (OIHOGHDOJED != 0)
						{
							num ^= OIHOGHDOJED.GetHashCode();
						}
						if (ECFJNJHLJDG != 0)
						{
							num ^= ECFJNJHLJDG.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public CPMGIKDDGLN Clone()
					{
						return new CPMGIKDDGLN(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public CPMGIKDDGLN(CPMGIKDDGLN FAGMGGJEEDO)
						: this()
					{
						NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
						FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL.Clone();
						NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
						BOMOCDMIHJH = FAGMGGJEEDO.BOMOCDMIHJH;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						num += FGKHLDKKLJL.CalculateSize(JCJEFEPJDDF);
						if (OIHOGHDOJED != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
						}
						if (ECFJNJHLJDG != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(ECFJNJHLJDG);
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
								BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
								break;
							case 18u:
								FGKHLDKKLJL.AddEntriesFrom(ref NJLELAOLJLP, JCJEFEPJDDF);
								break;
							case 24u:
								OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
								break;
							case 32u:
								ECFJNJHLJDG = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(CPMGIKDDGLN FAGMGGJEEDO)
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
						if (!FGKHLDKKLJL.Equals(FAGMGGJEEDO.FGKHLDKKLJL))
						{
							return false;
						}
						if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
						{
							return false;
						}
						if (ECFJNJHLJDG != FAGMGGJEEDO.ECFJNJHLJDG)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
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
					public CPMGIKDDGLN()
					{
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
						FGKHLDKKLJL.WriteTo(ref PIDKCNDGKEF, JCJEFEPJDDF);
						if (OIHOGHDOJED != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
						}
						if (ECFJNJHLJDG != 0)
						{
							PIDKCNDGKEF.WriteRawTag(32);
							PIDKCNDGKEF.WriteUInt32(ECFJNJHLJDG);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(CPMGIKDDGLN FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
							{
								BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
							}
							FGKHLDKKLJL.Add(FAGMGGJEEDO.FGKHLDKKLJL);
							if (FAGMGGJEEDO.OIHOGHDOJED != 0)
							{
								OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
							}
							if (FAGMGGJEEDO.ECFJNJHLJDG != 0)
							{
								ECFJNJHLJDG = FAGMGGJEEDO.ECFJNJHLJDG;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as CPMGIKDDGLN);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}
				}

				public sealed class FOJOHPPFJNC : IMessage<FOJOHPPFJNC>, IMessage, IEquatable<FOJOHPPFJNC>, IDeepCloneable<FOJOHPPFJNC>, IBufferMessage
				{
					private static readonly MessageParser<FOJOHPPFJNC> MMNJJHHIGGP = new MessageParser<FOJOHPPFJNC>(() => new FOJOHPPFJNC());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int GCLCCOENAOD = 1;

					private uint BEDDHCDMIPC;

					public const int PJMDAACLLLI = 2;

					private uint BOIFIBIGJHD;

					public const int NOBNAFHDAJJ = 3;

					private uint BFBJFDBPJJO;

					public const int HGDPAEDOMCG = 4;

					private uint NPLJLMHKGDE;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<FOJOHPPFJNC> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => OJKOEFFKLFI.AJBGJDMNCDO.NestedTypes.get_Item(2);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint MMLHFJHBGHG
					{
						get
						{
							return BEDDHCDMIPC;
						}
						set
						{
							BEDDHCDMIPC = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint CDMPNDFNAMH
					{
						get
						{
							return BOIFIBIGJHD;
						}
						set
						{
							BOIFIBIGJHD = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint OLCCKIFEKOG
					{
						get
						{
							return BFBJFDBPJJO;
						}
						set
						{
							BFBJFDBPJJO = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint OIHOGHDOJED
					{
						get
						{
							return NPLJLMHKGDE;
						}
						set
						{
							NPLJLMHKGDE = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as FOJOHPPFJNC);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (MMLHFJHBGHG != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(MMLHFJHBGHG);
						}
						if (CDMPNDFNAMH != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(CDMPNDFNAMH);
						}
						if (OLCCKIFEKOG != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(OLCCKIFEKOG);
						}
						if (OIHOGHDOJED != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
						}
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public FOJOHPPFJNC()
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
								MMLHFJHBGHG = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								CDMPNDFNAMH = NJLELAOLJLP.ReadUInt32();
								break;
							case 24u:
								OLCCKIFEKOG = NJLELAOLJLP.ReadUInt32();
								break;
							case 32u:
								OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(FOJOHPPFJNC FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (MMLHFJHBGHG != FAGMGGJEEDO.MMLHFJHBGHG)
						{
							return false;
						}
						if (CDMPNDFNAMH != FAGMGGJEEDO.CDMPNDFNAMH)
						{
							return false;
						}
						if (OLCCKIFEKOG != FAGMGGJEEDO.OLCCKIFEKOG)
						{
							return false;
						}
						if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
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
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (MMLHFJHBGHG != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(MMLHFJHBGHG);
						}
						if (CDMPNDFNAMH != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(CDMPNDFNAMH);
						}
						if (OLCCKIFEKOG != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteUInt32(OLCCKIFEKOG);
						}
						if (OIHOGHDOJED != 0)
						{
							PIDKCNDGKEF.WriteRawTag(32);
							PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(FOJOHPPFJNC FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.MMLHFJHBGHG != 0)
							{
								MMLHFJHBGHG = FAGMGGJEEDO.MMLHFJHBGHG;
							}
							if (FAGMGGJEEDO.CDMPNDFNAMH != 0)
							{
								CDMPNDFNAMH = FAGMGGJEEDO.CDMPNDFNAMH;
							}
							if (FAGMGGJEEDO.OLCCKIFEKOG != 0)
							{
								OLCCKIFEKOG = FAGMGGJEEDO.OLCCKIFEKOG;
							}
							if (FAGMGGJEEDO.OIHOGHDOJED != 0)
							{
								OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public FOJOHPPFJNC(FOJOHPPFJNC FAGMGGJEEDO)
						: this()
					{
						BEDDHCDMIPC = FAGMGGJEEDO.BEDDHCDMIPC;
						BOIFIBIGJHD = FAGMGGJEEDO.BOIFIBIGJHD;
						BFBJFDBPJJO = FAGMGGJEEDO.BFBJFDBPJJO;
						NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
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
					public override int GetHashCode()
					{
						int num = 1;
						if (MMLHFJHBGHG != 0)
						{
							num ^= MMLHFJHBGHG.GetHashCode();
						}
						if (CDMPNDFNAMH != 0)
						{
							num ^= CDMPNDFNAMH.GetHashCode();
						}
						if (OLCCKIFEKOG != 0)
						{
							num ^= OLCCKIFEKOG.GetHashCode();
						}
						if (OIHOGHDOJED != 0)
						{
							num ^= OIHOGHDOJED.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public FOJOHPPFJNC Clone()
					{
						return new FOJOHPPFJNC(this);
					}
				}
			}

			private static readonly MessageParser<OJKOEFFKLFI> MMNJJHHIGGP = new MessageParser<OJKOEFFKLFI>(() => new OJKOEFFKLFI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DNMMCFELJMI = 1;

			private uint LEEJMJALOFF;

			public const int IOHGBIPMEKE = 2;

			private uint ADGEOJFGIIE;

			public const int EAOCPIOAAIL = 3;

			private static readonly MapField<uint, uint>.Codec CJIAKFPLLPL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

			private readonly MapField<uint, uint> BOMOCDMIHJH = new MapField<uint, uint>();

			public const int CABBCNEDDMO = 4;

			private static readonly FieldCodec<MIPFDLNCKJG.FOJOHPPFJNC> OPEIPHDNJLH = FieldCodec.ForMessage(34u, MIPFDLNCKJG.FOJOHPPFJNC.IDHIIDONIOL);

			private readonly RepeatedField<MIPFDLNCKJG.FOJOHPPFJNC> PECECFMAIGO = new RepeatedField<MIPFDLNCKJG.FOJOHPPFJNC>();

			public const int IJLMKOPLJEG = 5;

			private static readonly FieldCodec<MIPFDLNCKJG.CPMGIKDDGLN> BNLBPPCPBDL = FieldCodec.ForMessage(42u, MIPFDLNCKJG.CPMGIKDDGLN.IDHIIDONIOL);

			private readonly RepeatedField<MIPFDLNCKJG.CPMGIKDDGLN> FLKOADDAECH = new RepeatedField<MIPFDLNCKJG.CPMGIKDDGLN>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<OJKOEFFKLFI> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(11);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint KFPFBKAKDAB
			{
				get
				{
					return LEEJMJALOFF;
				}
				set
				{
					LEEJMJALOFF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NLDMDBNOAMN
			{
				get
				{
					return ADGEOJFGIIE;
				}
				set
				{
					ADGEOJFGIIE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> ECFJNJHLJDG => BOMOCDMIHJH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<MIPFDLNCKJG.FOJOHPPFJNC> GAJFBCCFMKM => PECECFMAIGO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<MIPFDLNCKJG.CPMGIKDDGLN> MJIMGKGBCKN => FLKOADDAECH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (KFPFBKAKDAB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KFPFBKAKDAB);
				}
				if (NLDMDBNOAMN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NLDMDBNOAMN);
				}
				num += BOMOCDMIHJH.CalculateSize(CJIAKFPLLPL);
				num += PECECFMAIGO.CalculateSize(OPEIPHDNJLH);
				num += FLKOADDAECH.CalculateSize(BNLBPPCPBDL);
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
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (KFPFBKAKDAB != 0)
				{
					num ^= KFPFBKAKDAB.GetHashCode();
				}
				if (NLDMDBNOAMN != 0)
				{
					num ^= NLDMDBNOAMN.GetHashCode();
				}
				num ^= ECFJNJHLJDG.GetHashCode();
				num ^= PECECFMAIGO.GetHashCode();
				num ^= FLKOADDAECH.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OJKOEFFKLFI()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OJKOEFFKLFI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OJKOEFFKLFI(OJKOEFFKLFI FAGMGGJEEDO)
				: this()
			{
				LEEJMJALOFF = FAGMGGJEEDO.LEEJMJALOFF;
				ADGEOJFGIIE = FAGMGGJEEDO.ADGEOJFGIIE;
				BOMOCDMIHJH = FAGMGGJEEDO.BOMOCDMIHJH.Clone();
				PECECFMAIGO = FAGMGGJEEDO.PECECFMAIGO.Clone();
				FLKOADDAECH = FAGMGGJEEDO.FLKOADDAECH.Clone();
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
					case 8u:
						KFPFBKAKDAB = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						NLDMDBNOAMN = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						BOMOCDMIHJH.AddEntriesFrom(ref NJLELAOLJLP, CJIAKFPLLPL);
						break;
					case 34u:
						PECECFMAIGO.AddEntriesFrom(ref NJLELAOLJLP, OPEIPHDNJLH);
						break;
					case 42u:
						FLKOADDAECH.AddEntriesFrom(ref NJLELAOLJLP, BNLBPPCPBDL);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KFPFBKAKDAB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(KFPFBKAKDAB);
				}
				if (NLDMDBNOAMN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(NLDMDBNOAMN);
				}
				BOMOCDMIHJH.WriteTo(ref PIDKCNDGKEF, CJIAKFPLLPL);
				PECECFMAIGO.WriteTo(ref PIDKCNDGKEF, OPEIPHDNJLH);
				FLKOADDAECH.WriteTo(ref PIDKCNDGKEF, BNLBPPCPBDL);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(OJKOEFFKLFI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KFPFBKAKDAB != 0)
					{
						KFPFBKAKDAB = FAGMGGJEEDO.KFPFBKAKDAB;
					}
					if (FAGMGGJEEDO.NLDMDBNOAMN != 0)
					{
						NLDMDBNOAMN = FAGMGGJEEDO.NLDMDBNOAMN;
					}
					BOMOCDMIHJH.Add(FAGMGGJEEDO.BOMOCDMIHJH);
					PECECFMAIGO.Add(FAGMGGJEEDO.PECECFMAIGO);
					FLKOADDAECH.Add(FAGMGGJEEDO.FLKOADDAECH);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(OJKOEFFKLFI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KFPFBKAKDAB != FAGMGGJEEDO.KFPFBKAKDAB)
				{
					return false;
				}
				if (NLDMDBNOAMN != FAGMGGJEEDO.NLDMDBNOAMN)
				{
					return false;
				}
				if (!ECFJNJHLJDG.Equals(FAGMGGJEEDO.ECFJNJHLJDG))
				{
					return false;
				}
				if (!PECECFMAIGO.Equals(FAGMGGJEEDO.PECECFMAIGO))
				{
					return false;
				}
				if (!FLKOADDAECH.Equals(FAGMGGJEEDO.FLKOADDAECH))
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
			public OJKOEFFKLFI Clone()
			{
				return new OJKOEFFKLFI(this);
			}
		}

		public sealed class CFDEJCMDCNJ : IMessage<CFDEJCMDCNJ>, IMessage, IEquatable<CFDEJCMDCNJ>, IDeepCloneable<CFDEJCMDCNJ>, IBufferMessage
		{
			private static readonly MessageParser<CFDEJCMDCNJ> MMNJJHHIGGP = new MessageParser<CFDEJCMDCNJ>(() => new CFDEJCMDCNJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int AHPCCAMPION = 2;

			private static readonly FieldCodec<KJBJOPJLNPI> JCJEFEPJDDF = FieldCodec.ForMessage(18u, KJBJOPJLNPI.IDHIIDONIOL);

			private readonly RepeatedField<KJBJOPJLNPI> FGKHLDKKLJL = new RepeatedField<KJBJOPJLNPI>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<CFDEJCMDCNJ> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(12);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
			public RepeatedField<KJBJOPJLNPI> IJKEAFKNBND => FGKHLDKKLJL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CFDEJCMDCNJ()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CFDEJCMDCNJ(CFDEJCMDCNJ FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				num ^= FGKHLDKKLJL.GetHashCode();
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						FGKHLDKKLJL.AddEntriesFrom(ref NJLELAOLJLP, JCJEFEPJDDF);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CFDEJCMDCNJ Clone()
			{
				return new CFDEJCMDCNJ(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(CFDEJCMDCNJ FAGMGGJEEDO)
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
				if (!FGKHLDKKLJL.Equals(FAGMGGJEEDO.FGKHLDKKLJL))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CFDEJCMDCNJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					FGKHLDKKLJL.Add(FAGMGGJEEDO.FGKHLDKKLJL);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CFDEJCMDCNJ);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				FGKHLDKKLJL.WriteTo(ref PIDKCNDGKEF, JCJEFEPJDDF);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				num += FGKHLDKKLJL.CalculateSize(JCJEFEPJDDF);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class APJLGCNNEPL : IMessage<APJLGCNNEPL>, IMessage, IEquatable<APJLGCNNEPL>, IDeepCloneable<APJLGCNNEPL>, IBufferMessage
		{
			private static readonly MessageParser<APJLGCNNEPL> MMNJJHHIGGP = new MessageParser<APJLGCNNEPL>(() => new APJLGCNNEPL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 4;

			private uint NAJBBPEDLOM;

			public const int CNFOGLGLHHO = 1;

			private NGJIHOEIPBC PEOHFBEGLFO;

			public const int OIABKCFAGJD = 2;

			private NGJIHOEIPBC DHFNGFEEICC;

			public const int JBJADKPECMM = 3;

			private uint MGPACBMJHNE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<APJLGCNNEPL> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(13);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
			public NGJIHOEIPBC BDCMECNDLOA
			{
				get
				{
					return PEOHFBEGLFO;
				}
				set
				{
					PEOHFBEGLFO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NGJIHOEIPBC NPNEHPMJPEK
			{
				get
				{
					return DHFNGFEEICC;
				}
				set
				{
					DHFNGFEEICC = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint PJJKNKDJKOA
			{
				get
				{
					return MGPACBMJHNE;
				}
				set
				{
					MGPACBMJHNE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(APJLGCNNEPL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.PEOHFBEGLFO != null)
				{
					if (PEOHFBEGLFO == null)
					{
						BDCMECNDLOA = new NGJIHOEIPBC();
					}
					BDCMECNDLOA.MergeFrom(FAGMGGJEEDO.BDCMECNDLOA);
				}
				if (FAGMGGJEEDO.DHFNGFEEICC != null)
				{
					if (DHFNGFEEICC == null)
					{
						NPNEHPMJPEK = new NGJIHOEIPBC();
					}
					NPNEHPMJPEK.MergeFrom(FAGMGGJEEDO.NPNEHPMJPEK);
				}
				if (FAGMGGJEEDO.PJJKNKDJKOA != 0)
				{
					PJJKNKDJKOA = FAGMGGJEEDO.PJJKNKDJKOA;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(APJLGCNNEPL FAGMGGJEEDO)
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
				if (!object.Equals(BDCMECNDLOA, FAGMGGJEEDO.BDCMECNDLOA))
				{
					return false;
				}
				if (!object.Equals(NPNEHPMJPEK, FAGMGGJEEDO.NPNEHPMJPEK))
				{
					return false;
				}
				if (PJJKNKDJKOA != FAGMGGJEEDO.PJJKNKDJKOA)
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
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (PEOHFBEGLFO != null)
				{
					num ^= BDCMECNDLOA.GetHashCode();
				}
				if (DHFNGFEEICC != null)
				{
					num ^= NPNEHPMJPEK.GetHashCode();
				}
				if (PJJKNKDJKOA != 0)
				{
					num ^= PJJKNKDJKOA.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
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
				if (PEOHFBEGLFO != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BDCMECNDLOA);
				}
				if (DHFNGFEEICC != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NPNEHPMJPEK);
				}
				if (PJJKNKDJKOA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PJJKNKDJKOA);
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
				if (PEOHFBEGLFO != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(BDCMECNDLOA);
				}
				if (DHFNGFEEICC != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(NPNEHPMJPEK);
				}
				if (PJJKNKDJKOA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(PJJKNKDJKOA);
				}
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public APJLGCNNEPL Clone()
			{
				return new APJLGCNNEPL(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public APJLGCNNEPL()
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
				return Equals(FAGMGGJEEDO as APJLGCNNEPL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public APJLGCNNEPL(APJLGCNNEPL FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				PEOHFBEGLFO = ((FAGMGGJEEDO.PEOHFBEGLFO != null) ? FAGMGGJEEDO.PEOHFBEGLFO.Clone() : null);
				DHFNGFEEICC = ((FAGMGGJEEDO.DHFNGFEEICC != null) ? FAGMGGJEEDO.DHFNGFEEICC.Clone() : null);
				MGPACBMJHNE = FAGMGGJEEDO.MGPACBMJHNE;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						if (PEOHFBEGLFO == null)
						{
							BDCMECNDLOA = new NGJIHOEIPBC();
						}
						NJLELAOLJLP.ReadMessage(BDCMECNDLOA);
						break;
					case 18u:
						if (DHFNGFEEICC == null)
						{
							NPNEHPMJPEK = new NGJIHOEIPBC();
						}
						NJLELAOLJLP.ReadMessage(NPNEHPMJPEK);
						break;
					case 24u:
						PJJKNKDJKOA = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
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
		}

		public sealed class EBGGKPCMKED : IMessage<EBGGKPCMKED>, IMessage, IEquatable<EBGGKPCMKED>, IDeepCloneable<EBGGKPCMKED>, IBufferMessage
		{
			private static readonly MessageParser<EBGGKPCMKED> MMNJJHHIGGP = new MessageParser<EBGGKPCMKED>(() => new EBGGKPCMKED());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int FDKHLMIMDFN = 1;

			private uint KNMOEHPGIFE;

			public const int KLKKDEJDHJN = 3;

			private NGJIHOEIPBC PENPNMBMIPM;

			public const int AHPCCAMPION = 2;

			private static readonly FieldCodec<KJBJOPJLNPI> JCJEFEPJDDF = FieldCodec.ForMessage(18u, KJBJOPJLNPI.IDHIIDONIOL);

			private readonly RepeatedField<KJBJOPJLNPI> FGKHLDKKLJL = new RepeatedField<KJBJOPJLNPI>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<EBGGKPCMKED> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(14);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint NIGNAOPNOIE
			{
				get
				{
					return KNMOEHPGIFE;
				}
				set
				{
					KNMOEHPGIFE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NGJIHOEIPBC HFMEINEPBBE
			{
				get
				{
					return PENPNMBMIPM;
				}
				set
				{
					PENPNMBMIPM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<KJBJOPJLNPI> IJKEAFKNBND => FGKHLDKKLJL;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (NIGNAOPNOIE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
				}
				if (PENPNMBMIPM != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HFMEINEPBBE);
				}
				num += FGKHLDKKLJL.CalculateSize(JCJEFEPJDDF);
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
						NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						FGKHLDKKLJL.AddEntriesFrom(ref NJLELAOLJLP, JCJEFEPJDDF);
						break;
					case 26u:
						if (PENPNMBMIPM == null)
						{
							HFMEINEPBBE = new NGJIHOEIPBC();
						}
						NJLELAOLJLP.ReadMessage(HFMEINEPBBE);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EBGGKPCMKED);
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
				if (NIGNAOPNOIE != 0)
				{
					num ^= NIGNAOPNOIE.GetHashCode();
				}
				if (PENPNMBMIPM != null)
				{
					num ^= HFMEINEPBBE.GetHashCode();
				}
				num ^= FGKHLDKKLJL.GetHashCode();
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NIGNAOPNOIE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
				}
				FGKHLDKKLJL.WriteTo(ref PIDKCNDGKEF, JCJEFEPJDDF);
				if (PENPNMBMIPM != null)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(HFMEINEPBBE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EBGGKPCMKED(EBGGKPCMKED FAGMGGJEEDO)
				: this()
			{
				KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
				PENPNMBMIPM = ((FAGMGGJEEDO.PENPNMBMIPM != null) ? FAGMGGJEEDO.PENPNMBMIPM.Clone() : null);
				FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EBGGKPCMKED()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(EBGGKPCMKED FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
				{
					return false;
				}
				if (!object.Equals(HFMEINEPBBE, FAGMGGJEEDO.HFMEINEPBBE))
				{
					return false;
				}
				if (!FGKHLDKKLJL.Equals(FAGMGGJEEDO.FGKHLDKKLJL))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EBGGKPCMKED Clone()
			{
				return new EBGGKPCMKED(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(EBGGKPCMKED FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
				{
					NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
				}
				if (FAGMGGJEEDO.PENPNMBMIPM != null)
				{
					if (PENPNMBMIPM == null)
					{
						HFMEINEPBBE = new NGJIHOEIPBC();
					}
					HFMEINEPBBE.MergeFrom(FAGMGGJEEDO.HFMEINEPBBE);
				}
				FGKHLDKKLJL.Add(FAGMGGJEEDO.FGKHLDKKLJL);
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class PADHBHJDHLO : IMessage<PADHBHJDHLO>, IMessage, IEquatable<PADHBHJDHLO>, IDeepCloneable<PADHBHJDHLO>, IBufferMessage
		{
			private static readonly MessageParser<PADHBHJDHLO> MMNJJHHIGGP = new MessageParser<PADHBHJDHLO>(() => new PADHBHJDHLO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int KLKKDEJDHJN = 2;

			private NGJIHOEIPBC PENPNMBMIPM;

			public const int NAPENFAAGBJ = 3;

			private ByteString NJIAJAFBAOO = ByteString.Empty;

			public const int PBEIPAOPPNI = 4;

			private ByteString OKGPEHFHIFE = ByteString.Empty;

			public const int JIMPCCKMHPJ = 5;

			private uint JFONCAMFGHJ;

			public const int IBPCIGENJFE = 6;

			private ByteString EFODJBADJHE = ByteString.Empty;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<PADHBHJDHLO> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(15);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public NGJIHOEIPBC HFMEINEPBBE
			{
				get
				{
					return PENPNMBMIPM;
				}
				set
				{
					PENPNMBMIPM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ByteString KCBPPAKNGHJ
			{
				get
				{
					return NJIAJAFBAOO;
				}
				set
				{
					NJIAJAFBAOO = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ByteString OICFCEEJBCD
			{
				get
				{
					return OKGPEHFHIFE;
				}
				set
				{
					OKGPEHFHIFE = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint NCJJDEBHCFP
			{
				get
				{
					return JFONCAMFGHJ;
				}
				set
				{
					JFONCAMFGHJ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ByteString OKMMIGIIGBG
			{
				get
				{
					return EFODJBADJHE;
				}
				set
				{
					EFODJBADJHE = ProtoPreconditions.CheckNotNull(value, "value");
				}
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
				if (PENPNMBMIPM != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HFMEINEPBBE);
				}
				if (KCBPPAKNGHJ.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeBytesSize(KCBPPAKNGHJ);
				}
				if (OICFCEEJBCD.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeBytesSize(OICFCEEJBCD);
				}
				if (NCJJDEBHCFP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NCJJDEBHCFP);
				}
				if (OKMMIGIIGBG.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeBytesSize(OKMMIGIIGBG);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(PADHBHJDHLO FAGMGGJEEDO)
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
				if (!object.Equals(HFMEINEPBBE, FAGMGGJEEDO.HFMEINEPBBE))
				{
					return false;
				}
				if (KCBPPAKNGHJ != FAGMGGJEEDO.KCBPPAKNGHJ)
				{
					return false;
				}
				if (OICFCEEJBCD != FAGMGGJEEDO.OICFCEEJBCD)
				{
					return false;
				}
				if (NCJJDEBHCFP != FAGMGGJEEDO.NCJJDEBHCFP)
				{
					return false;
				}
				if (OKMMIGIIGBG != FAGMGGJEEDO.OKMMIGIIGBG)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PADHBHJDHLO);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PADHBHJDHLO Clone()
			{
				return new PADHBHJDHLO(this);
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
					case 18u:
						if (PENPNMBMIPM == null)
						{
							HFMEINEPBBE = new NGJIHOEIPBC();
						}
						NJLELAOLJLP.ReadMessage(HFMEINEPBBE);
						break;
					case 26u:
						KCBPPAKNGHJ = NJLELAOLJLP.ReadBytes();
						break;
					case 34u:
						OICFCEEJBCD = NJLELAOLJLP.ReadBytes();
						break;
					case 40u:
						NCJJDEBHCFP = NJLELAOLJLP.ReadUInt32();
						break;
					case 50u:
						OKMMIGIIGBG = NJLELAOLJLP.ReadBytes();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PADHBHJDHLO()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PADHBHJDHLO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.PENPNMBMIPM != null)
				{
					if (PENPNMBMIPM == null)
					{
						HFMEINEPBBE = new NGJIHOEIPBC();
					}
					HFMEINEPBBE.MergeFrom(FAGMGGJEEDO.HFMEINEPBBE);
				}
				if (FAGMGGJEEDO.KCBPPAKNGHJ.Length != 0)
				{
					KCBPPAKNGHJ = FAGMGGJEEDO.KCBPPAKNGHJ;
				}
				if (FAGMGGJEEDO.OICFCEEJBCD.Length != 0)
				{
					OICFCEEJBCD = FAGMGGJEEDO.OICFCEEJBCD;
				}
				if (FAGMGGJEEDO.NCJJDEBHCFP != 0)
				{
					NCJJDEBHCFP = FAGMGGJEEDO.NCJJDEBHCFP;
				}
				if (FAGMGGJEEDO.OKMMIGIIGBG.Length != 0)
				{
					OKMMIGIIGBG = FAGMGGJEEDO.OKMMIGIIGBG;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PADHBHJDHLO(PADHBHJDHLO FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				PENPNMBMIPM = ((FAGMGGJEEDO.PENPNMBMIPM != null) ? FAGMGGJEEDO.PENPNMBMIPM.Clone() : null);
				NJIAJAFBAOO = FAGMGGJEEDO.NJIAJAFBAOO;
				OKGPEHFHIFE = FAGMGGJEEDO.OKGPEHFHIFE;
				JFONCAMFGHJ = FAGMGGJEEDO.JFONCAMFGHJ;
				EFODJBADJHE = FAGMGGJEEDO.EFODJBADJHE;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (PENPNMBMIPM != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(HFMEINEPBBE);
				}
				if (KCBPPAKNGHJ.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteBytes(KCBPPAKNGHJ);
				}
				if (OICFCEEJBCD.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteBytes(OICFCEEJBCD);
				}
				if (NCJJDEBHCFP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(NCJJDEBHCFP);
				}
				if (OKMMIGIIGBG.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(50);
					PIDKCNDGKEF.WriteBytes(OKMMIGIIGBG);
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
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (PENPNMBMIPM != null)
				{
					num ^= HFMEINEPBBE.GetHashCode();
				}
				if (KCBPPAKNGHJ.Length != 0)
				{
					num ^= KCBPPAKNGHJ.GetHashCode();
				}
				if (OICFCEEJBCD.Length != 0)
				{
					num ^= OICFCEEJBCD.GetHashCode();
				}
				if (NCJJDEBHCFP != 0)
				{
					num ^= NCJJDEBHCFP.GetHashCode();
				}
				if (OKMMIGIIGBG.Length != 0)
				{
					num ^= OKMMIGIIGBG.GetHashCode();
				}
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
		}

		public sealed class KNGEAGDFLIP : IMessage<KNGEAGDFLIP>, IMessage, IEquatable<KNGEAGDFLIP>, IDeepCloneable<KNGEAGDFLIP>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class OLNLELOLEPM
			{
				public enum HDGOOBAFMHH
				{
					[OriginalName("Init")]
					Init,
					[OriginalName("Passive")]
					Passive
				}

				public sealed class OACJMPGDADN : IMessage<OACJMPGDADN>, IMessage, IEquatable<OACJMPGDADN>, IDeepCloneable<OACJMPGDADN>, IBufferMessage
				{
					private static readonly MessageParser<OACJMPGDADN> MMNJJHHIGGP = new MessageParser<OACJMPGDADN>(() => new OACJMPGDADN());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int HGDPAEDOMCG = 1;

					private int NPLJLMHKGDE;

					public const int DGEAKFJGMCC = 2;

					private static readonly FieldCodec<HCIIDPICLON> EABJHFGAAOA = FieldCodec.ForMessage(18u, HCIIDPICLON.IDHIIDONIOL);

					private readonly RepeatedField<HCIIDPICLON> DADCOFINNOG = new RepeatedField<HCIIDPICLON>();

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<OACJMPGDADN> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => KNGEAGDFLIP.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int OIHOGHDOJED
					{
						get
						{
							return NPLJLMHKGDE;
						}
						set
						{
							NPLJLMHKGDE = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<HCIIDPICLON> BLMDFNDAFBG => DADCOFINNOG;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(OACJMPGDADN FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.OIHOGHDOJED != 0)
							{
								OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
							}
							DADCOFINNOG.Add(FAGMGGJEEDO.DADCOFINNOG);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (OIHOGHDOJED != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteInt32(OIHOGHDOJED);
						}
						DADCOFINNOG.WriteTo(ref PIDKCNDGKEF, EABJHFGAAOA);
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as OACJMPGDADN);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public OACJMPGDADN()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public OACJMPGDADN(OACJMPGDADN FAGMGGJEEDO)
						: this()
					{
						NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
						DADCOFINNOG = FAGMGGJEEDO.DADCOFINNOG.Clone();
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (OIHOGHDOJED != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(OIHOGHDOJED);
						}
						num += DADCOFINNOG.CalculateSize(EABJHFGAAOA);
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
								OIHOGHDOJED = NJLELAOLJLP.ReadInt32();
								break;
							case 18u:
								DADCOFINNOG.AddEntriesFrom(ref NJLELAOLJLP, EABJHFGAAOA);
								break;
							}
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
					public OACJMPGDADN Clone()
					{
						return new OACJMPGDADN(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (OIHOGHDOJED != 0)
						{
							num ^= OIHOGHDOJED.GetHashCode();
						}
						num ^= DADCOFINNOG.GetHashCode();
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(OACJMPGDADN FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
						{
							return false;
						}
						if (!DADCOFINNOG.Equals(FAGMGGJEEDO.DADCOFINNOG))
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
				}

				public sealed class HCIIDPICLON : IMessage<HCIIDPICLON>, IMessage, IEquatable<HCIIDPICLON>, IDeepCloneable<HCIIDPICLON>, IBufferMessage
				{
					public enum FENDMJDFGIN
					{
						None,
						Monster,
						Interaction
					}

					private static readonly MessageParser<HCIIDPICLON> MMNJJHHIGGP = new MessageParser<HCIIDPICLON>(() => new HCIIDPICLON());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int GIMGECPADHB = 1;

					public const int HDFPHLMDPAM = 2;

					private object ADCPJPLDBEE;

					private FENDMJDFGIN FMJKOJJGBMA;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<HCIIDPICLON> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => KNGEAGDFLIP.AJBGJDMNCDO.NestedTypes.get_Item(1);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public LACIAFFHDED NENHHLCOHPF
					{
						get
						{
							if (FMJKOJJGBMA != FENDMJDFGIN.Monster)
							{
								return null;
							}
							return (LACIAFFHDED)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? FENDMJDFGIN.Monster : FENDMJDFGIN.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public DKDBFCNNNOL DAMCOCEBPJB
					{
						get
						{
							if (FMJKOJJGBMA != FENDMJDFGIN.Interaction)
							{
								return null;
							}
							return (DKDBFCNNNOL)ADCPJPLDBEE;
						}
						set
						{
							ADCPJPLDBEE = value;
							FMJKOJJGBMA = ((value != null) ? FENDMJDFGIN.Interaction : FENDMJDFGIN.None);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public FENDMJDFGIN OCBKOKIHDOB => FMJKOJJGBMA;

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
					public HCIIDPICLON()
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
						if (FMJKOJJGBMA == FENDMJDFGIN.Monster)
						{
							PIDKCNDGKEF.WriteRawTag(10);
							PIDKCNDGKEF.WriteMessage(NENHHLCOHPF);
						}
						if (FMJKOJJGBMA == FENDMJDFGIN.Interaction)
						{
							PIDKCNDGKEF.WriteRawTag(18);
							PIDKCNDGKEF.WriteMessage(DAMCOCEBPJB);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public HCIIDPICLON Clone()
					{
						return new HCIIDPICLON(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(HCIIDPICLON FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return;
						}
						switch (FAGMGGJEEDO.OCBKOKIHDOB)
						{
						case FENDMJDFGIN.Monster:
							if (NENHHLCOHPF == null)
							{
								NENHHLCOHPF = new LACIAFFHDED();
							}
							NENHHLCOHPF.MergeFrom(FAGMGGJEEDO.NENHHLCOHPF);
							break;
						case FENDMJDFGIN.Interaction:
							if (DAMCOCEBPJB == null)
							{
								DAMCOCEBPJB = new DKDBFCNNNOL();
							}
							DAMCOCEBPJB.MergeFrom(FAGMGGJEEDO.DAMCOCEBPJB);
							break;
						}
						KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as HCIIDPICLON);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						if (FMJKOJJGBMA == FENDMJDFGIN.Monster)
						{
							num ^= NENHHLCOHPF.GetHashCode();
						}
						if (FMJKOJJGBMA == FENDMJDFGIN.Interaction)
						{
							num ^= DAMCOCEBPJB.GetHashCode();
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
								LACIAFFHDED lACIAFFHDED = new LACIAFFHDED();
								if (FMJKOJJGBMA == FENDMJDFGIN.Monster)
								{
									lACIAFFHDED.MergeFrom(NENHHLCOHPF);
								}
								NJLELAOLJLP.ReadMessage(lACIAFFHDED);
								NENHHLCOHPF = lACIAFFHDED;
								break;
							}
							case 18u:
							{
								DKDBFCNNNOL dKDBFCNNNOL = new DKDBFCNNNOL();
								if (FMJKOJJGBMA == FENDMJDFGIN.Interaction)
								{
									dKDBFCNNNOL.MergeFrom(DAMCOCEBPJB);
								}
								NJLELAOLJLP.ReadMessage(dKDBFCNNNOL);
								DAMCOCEBPJB = dKDBFCNNNOL;
								break;
							}
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public HCIIDPICLON(HCIIDPICLON FAGMGGJEEDO)
						: this()
					{
						switch (FAGMGGJEEDO.OCBKOKIHDOB)
						{
						case FENDMJDFGIN.Monster:
							NENHHLCOHPF = FAGMGGJEEDO.NENHHLCOHPF.Clone();
							break;
						case FENDMJDFGIN.Interaction:
							DAMCOCEBPJB = FAGMGGJEEDO.DAMCOCEBPJB.Clone();
							break;
						}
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
					public bool Equals(HCIIDPICLON FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!object.Equals(NENHHLCOHPF, FAGMGGJEEDO.NENHHLCOHPF))
						{
							return false;
						}
						if (!object.Equals(DAMCOCEBPJB, FAGMGGJEEDO.DAMCOCEBPJB))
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
					public int CalculateSize()
					{
						int num = 0;
						if (FMJKOJJGBMA == FENDMJDFGIN.Monster)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(NENHHLCOHPF);
						}
						if (FMJKOJJGBMA == FENDMJDFGIN.Interaction)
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
					public void IDIJPEEMDAB()
					{
						FMJKOJJGBMA = FENDMJDFGIN.None;
						ADCPJPLDBEE = null;
					}
				}
			}

			private static readonly MessageParser<KNGEAGDFLIP> MMNJJHHIGGP = new MessageParser<KNGEAGDFLIP>(() => new KNGEAGDFLIP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int EAOCPIOAAIL = 2;

			private uint BOMOCDMIHJH;

			public const int HBMBBEAHJFJ = 3;

			private OLNLELOLEPM.HDGOOBAFMHH PFCINIFFFOG;

			public const int PMFHODLCIII = 4;

			private static readonly FieldCodec<OLNLELOLEPM.OACJMPGDADN> JLBDEAMHPFA = FieldCodec.ForMessage(34u, OLNLELOLEPM.OACJMPGDADN.IDHIIDONIOL);

			private readonly RepeatedField<OLNLELOLEPM.OACJMPGDADN> OMHHLGKEMPP = new RepeatedField<OLNLELOLEPM.OACJMPGDADN>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KNGEAGDFLIP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(16);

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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint ECFJNJHLJDG
			{
				get
				{
					return BOMOCDMIHJH;
				}
				set
				{
					BOMOCDMIHJH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OLNLELOLEPM.HDGOOBAFMHH NPCJOAAEEPN
			{
				get
				{
					return PFCINIFFFOG;
				}
				set
				{
					PFCINIFFFOG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<OLNLELOLEPM.OACJMPGDADN> JBPDIDKHCFN => OMHHLGKEMPP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KNGEAGDFLIP(KNGEAGDFLIP FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				BOMOCDMIHJH = FAGMGGJEEDO.BOMOCDMIHJH;
				PFCINIFFFOG = FAGMGGJEEDO.PFCINIFFFOG;
				OMHHLGKEMPP = FAGMGGJEEDO.OMHHLGKEMPP.Clone();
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KNGEAGDFLIP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(KNGEAGDFLIP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.ECFJNJHLJDG != 0)
					{
						ECFJNJHLJDG = FAGMGGJEEDO.ECFJNJHLJDG;
					}
					if (FAGMGGJEEDO.NPCJOAAEEPN != OLNLELOLEPM.HDGOOBAFMHH.Init)
					{
						NPCJOAAEEPN = FAGMGGJEEDO.NPCJOAAEEPN;
					}
					OMHHLGKEMPP.Add(FAGMGGJEEDO.OMHHLGKEMPP);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KNGEAGDFLIP Clone()
			{
				return new KNGEAGDFLIP(this);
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
						ECFJNJHLJDG = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						NPCJOAAEEPN = (OLNLELOLEPM.HDGOOBAFMHH)NJLELAOLJLP.ReadEnum();
						break;
					case 34u:
						OMHHLGKEMPP.AddEntriesFrom(ref NJLELAOLJLP, JLBDEAMHPFA);
						break;
					}
				}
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
				if (ECFJNJHLJDG != 0)
				{
					num ^= ECFJNJHLJDG.GetHashCode();
				}
				if (NPCJOAAEEPN != OLNLELOLEPM.HDGOOBAFMHH.Init)
				{
					num ^= NPCJOAAEEPN.GetHashCode();
				}
				num ^= OMHHLGKEMPP.GetHashCode();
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
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (ECFJNJHLJDG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(ECFJNJHLJDG);
				}
				if (NPCJOAAEEPN != OLNLELOLEPM.HDGOOBAFMHH.Init)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteEnum((int)NPCJOAAEEPN);
				}
				OMHHLGKEMPP.WriteTo(ref PIDKCNDGKEF, JLBDEAMHPFA);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (ECFJNJHLJDG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ECFJNJHLJDG);
				}
				if (NPCJOAAEEPN != OLNLELOLEPM.HDGOOBAFMHH.Init)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)NPCJOAAEEPN);
				}
				num += OMHHLGKEMPP.CalculateSize(JLBDEAMHPFA);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KNGEAGDFLIP()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(KNGEAGDFLIP FAGMGGJEEDO)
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
				if (ECFJNJHLJDG != FAGMGGJEEDO.ECFJNJHLJDG)
				{
					return false;
				}
				if (NPCJOAAEEPN != FAGMGGJEEDO.NPCJOAAEEPN)
				{
					return false;
				}
				if (!OMHHLGKEMPP.Equals(FAGMGGJEEDO.OMHHLGKEMPP))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class DKDBFCNNNOL : IMessage<DKDBFCNNNOL>, IMessage, IEquatable<DKDBFCNNNOL>, IDeepCloneable<DKDBFCNNNOL>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class FPECMEBBIGN
			{
				public enum GCFJJMBDHGE
				{
					[OriginalName("None")]
					None = 0,
					[OriginalName("Door")]
					Door = 1,
					[OriginalName("Box")]
					Box = 2,
					[OriginalName("Laser")]
					Laser = 3,
					[OriginalName("Control")]
					Control = 4,
					[OriginalName("Monitor")]
					Monitor = 5,
					[OriginalName("Floor")]
					Floor = 6,
					[OriginalName("MonsterBox")]
					MonsterBox = 7,
					[OriginalName("Platform")]
					Platform = 8,
					[OriginalName("MonsterDoor")]
					MonsterDoor = 9,
					[OriginalName("PlayerBox")]
					PlayerBox = 10,
					[OriginalName("AdsorbBox")]
					AdsorbBox = 11,
					[OriginalName("Stair")]
					Stair = 12,
					[OriginalName("BuffBuffet")]
					BuffBuffet = 13,
					[OriginalName("Cover")]
					Cover = 14,
					[OriginalName("Teleport")]
					Teleport = 16,
					[OriginalName("Retreat")]
					Retreat = 17,
					[OriginalName("Flash")]
					Flash = 18,
					[OriginalName("Grass")]
					Grass = 19,
					[OriginalName("Beacon")]
					Beacon = 20,
					[OriginalName("GuideBeacon")]
					GuideBeacon = 22,
					[OriginalName("ElectricWire")]
					ElectricWire = 23,
					[OriginalName("HealPoint")]
					HealPoint = 24,
					[OriginalName("OpenPanel")]
					OpenPanel = 25,
					[OriginalName("CarAbsorbBox")]
					CarAbsorbBox = 31
				}

				public sealed class DPAEBHCLAJH : IMessage<DPAEBHCLAJH>, IMessage, IEquatable<DPAEBHCLAJH>, IDeepCloneable<DPAEBHCLAJH>, IBufferMessage
				{
					private static readonly MessageParser<DPAEBHCLAJH> MMNJJHHIGGP = new MessageParser<DPAEBHCLAJH>(() => new DPAEBHCLAJH());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int HFNEDOLDPOE = 1;

					private static readonly FieldCodec<LAMOGMPHMND> AEMAILPPHBK = FieldCodec.ForMessage(10u, LAMOGMPHMND.IDHIIDONIOL);

					private readonly RepeatedField<LAMOGMPHMND> JCJCNHJNLHA = new RepeatedField<LAMOGMPHMND>();

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<DPAEBHCLAJH> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => DKDBFCNNNOL.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<LAMOGMPHMND> BJHCINKIEBB => JCJCNHJNLHA;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public DPAEBHCLAJH()
					{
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
					public void MergeFrom(DPAEBHCLAJH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							JCJCNHJNLHA.Add(FAGMGGJEEDO.JCJCNHJNLHA);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						num += JCJCNHJNLHA.CalculateSize(AEMAILPPHBK);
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
						num ^= JCJCNHJNLHA.GetHashCode();
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public DPAEBHCLAJH Clone()
					{
						return new DPAEBHCLAJH(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public DPAEBHCLAJH(DPAEBHCLAJH FAGMGGJEEDO)
						: this()
					{
						JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA.Clone();
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
								JCJCNHJNLHA.AddEntriesFrom(ref NJLELAOLJLP, AEMAILPPHBK);
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						JCJCNHJNLHA.WriteTo(ref PIDKCNDGKEF, AEMAILPPHBK);
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(DPAEBHCLAJH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!JCJCNHJNLHA.Equals(FAGMGGJEEDO.JCJCNHJNLHA))
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as DPAEBHCLAJH);
					}
				}

				public sealed class LAMOGMPHMND : IMessage<LAMOGMPHMND>, IMessage, IEquatable<LAMOGMPHMND>, IDeepCloneable<LAMOGMPHMND>, IBufferMessage
				{
					private static readonly MessageParser<LAMOGMPHMND> MMNJJHHIGGP = new MessageParser<LAMOGMPHMND>(() => new LAMOGMPHMND());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int EDLGMNOGDFB = 1;

					private static readonly FieldCodec<DKDBFCNNNOL> OHEEJACHDHF = FieldCodec.ForMessage(10u, DKDBFCNNNOL.IDHIIDONIOL);

					private readonly RepeatedField<DKDBFCNNNOL> GFFALPCOPBO = new RepeatedField<DKDBFCNNNOL>();

					public const int HGDPAEDOMCG = 2;

					private int NPLJLMHKGDE;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<LAMOGMPHMND> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => DKDBFCNNNOL.AJBGJDMNCDO.NestedTypes.get_Item(1);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public RepeatedField<DKDBFCNNNOL> KFNMHJOJCOP => GFFALPCOPBO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int OIHOGHDOJED
					{
						get
						{
							return NPLJLMHKGDE;
						}
						set
						{
							NPLJLMHKGDE = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						num += GFFALPCOPBO.CalculateSize(OHEEJACHDHF);
						if (OIHOGHDOJED != 0)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(OIHOGHDOJED);
						}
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
						return Equals(FAGMGGJEEDO as LAMOGMPHMND);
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public LAMOGMPHMND Clone()
					{
						return new LAMOGMPHMND(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						num ^= GFFALPCOPBO.GetHashCode();
						if (OIHOGHDOJED != 0)
						{
							num ^= OIHOGHDOJED.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						GFFALPCOPBO.WriteTo(ref PIDKCNDGKEF, OHEEJACHDHF);
						if (OIHOGHDOJED != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteInt32(OIHOGHDOJED);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(LAMOGMPHMND FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							GFFALPCOPBO.Add(FAGMGGJEEDO.GFFALPCOPBO);
							if (FAGMGGJEEDO.OIHOGHDOJED != 0)
							{
								OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
							case 10u:
								GFFALPCOPBO.AddEntriesFrom(ref NJLELAOLJLP, OHEEJACHDHF);
								break;
							case 16u:
								OIHOGHDOJED = NJLELAOLJLP.ReadInt32();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public LAMOGMPHMND(LAMOGMPHMND FAGMGGJEEDO)
						: this()
					{
						GFFALPCOPBO = FAGMGGJEEDO.GFFALPCOPBO.Clone();
						NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(LAMOGMPHMND FAGMGGJEEDO)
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
						if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public LAMOGMPHMND()
					{
					}
				}
			}

			private static readonly MessageParser<DKDBFCNNNOL> MMNJJHHIGGP = new MessageParser<DKDBFCNNNOL>(() => new DKDBFCNNNOL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int CKDBEPGPGPG = 2;

			private uint DMIAACJIJEI;

			public const int FAKMHJIJPKI = 3;

			private int BAAIJAJGJBA;

			public const int JCPFIHABGJF = 4;

			private KJBJOPJLNPI EBCFFIJJPBG;

			public const int KLKKDEJDHJN = 5;

			private NGJIHOEIPBC PENPNMBMIPM;

			public const int LHJBCCHLLHB = 6;

			private uint OABFILPBLDD;

			public const int IMBIICNIFCA = 7;

			private static readonly MapField<uint, uint>.Codec CALCEGDKEOD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 58u);

			private readonly MapField<uint, uint> LALINIHAOBN = new MapField<uint, uint>();

			public const int GEAKGPEPPMD = 8;

			private static readonly FieldCodec<uint> MALJIJNIDMH = FieldCodec.ForUInt32(66u);

			private readonly RepeatedField<uint> DEAIEMEOOOO = new RepeatedField<uint>();

			public const int JJEDNACPMJF = 10;

			private FPECMEBBIGN.GCFJJMBDHGE NLHLHGJJMAE;

			public const int KPKNHBOFNKJ = 12;

			private static readonly FieldCodec<uint> MDGGMFNOPBC = FieldCodec.ForUInt32(98u);

			private readonly RepeatedField<uint> ICBMAKDANBF = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DKDBFCNNNOL> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(17);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public uint OMABFIDECGE
			{
				get
				{
					return DMIAACJIJEI;
				}
				set
				{
					DMIAACJIJEI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public KJBJOPJLNPI FMGBEOFMIDM
			{
				get
				{
					return EBCFFIJJPBG;
				}
				set
				{
					EBCFFIJJPBG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NGJIHOEIPBC HFMEINEPBBE
			{
				get
				{
					return PENPNMBMIPM;
				}
				set
				{
					PENPNMBMIPM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BFNMHCFDELN
			{
				get
				{
					return OABFILPBLDD;
				}
				set
				{
					OABFILPBLDD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> FIEDCPEEAPO => LALINIHAOBN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> BKGCEPHPOHM => DEAIEMEOOOO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FPECMEBBIGN.GCFJJMBDHGE FGHOGOPGPKH
			{
				get
				{
					return NLHLHGJJMAE;
				}
				set
				{
					NLHLHGJJMAE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> JJJJFNFNCAI => ICBMAKDANBF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DKDBFCNNNOL);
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
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (OMABFIDECGE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMABFIDECGE);
				}
				if (IONGNCKDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(IONGNCKDGBP);
				}
				if (EBCFFIJJPBG != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FMGBEOFMIDM);
				}
				if (PENPNMBMIPM != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HFMEINEPBBE);
				}
				if (BFNMHCFDELN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BFNMHCFDELN);
				}
				num += LALINIHAOBN.CalculateSize(CALCEGDKEOD);
				num += DEAIEMEOOOO.CalculateSize(MALJIJNIDMH);
				if (FGHOGOPGPKH != FPECMEBBIGN.GCFJJMBDHGE.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)FGHOGOPGPKH);
				}
				num += ICBMAKDANBF.CalculateSize(MDGGMFNOPBC);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DKDBFCNNNOL FAGMGGJEEDO)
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
				if (OMABFIDECGE != FAGMGGJEEDO.OMABFIDECGE)
				{
					return false;
				}
				if (IONGNCKDGBP != FAGMGGJEEDO.IONGNCKDGBP)
				{
					return false;
				}
				if (!object.Equals(FMGBEOFMIDM, FAGMGGJEEDO.FMGBEOFMIDM))
				{
					return false;
				}
				if (!object.Equals(HFMEINEPBBE, FAGMGGJEEDO.HFMEINEPBBE))
				{
					return false;
				}
				if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
				{
					return false;
				}
				if (!FIEDCPEEAPO.Equals(FAGMGGJEEDO.FIEDCPEEAPO))
				{
					return false;
				}
				if (!DEAIEMEOOOO.Equals(FAGMGGJEEDO.DEAIEMEOOOO))
				{
					return false;
				}
				if (FGHOGOPGPKH != FAGMGGJEEDO.FGHOGOPGPKH)
				{
					return false;
				}
				if (!ICBMAKDANBF.Equals(FAGMGGJEEDO.ICBMAKDANBF))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DKDBFCNNNOL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.OMABFIDECGE != 0)
				{
					OMABFIDECGE = FAGMGGJEEDO.OMABFIDECGE;
				}
				if (FAGMGGJEEDO.IONGNCKDGBP != 0)
				{
					IONGNCKDGBP = FAGMGGJEEDO.IONGNCKDGBP;
				}
				if (FAGMGGJEEDO.EBCFFIJJPBG != null)
				{
					if (EBCFFIJJPBG == null)
					{
						FMGBEOFMIDM = new KJBJOPJLNPI();
					}
					FMGBEOFMIDM.MergeFrom(FAGMGGJEEDO.FMGBEOFMIDM);
				}
				if (FAGMGGJEEDO.PENPNMBMIPM != null)
				{
					if (PENPNMBMIPM == null)
					{
						HFMEINEPBBE = new NGJIHOEIPBC();
					}
					HFMEINEPBBE.MergeFrom(FAGMGGJEEDO.HFMEINEPBBE);
				}
				if (FAGMGGJEEDO.BFNMHCFDELN != 0)
				{
					BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
				}
				LALINIHAOBN.Add(FAGMGGJEEDO.LALINIHAOBN);
				DEAIEMEOOOO.Add(FAGMGGJEEDO.DEAIEMEOOOO);
				if (FAGMGGJEEDO.FGHOGOPGPKH != FPECMEBBIGN.GCFJJMBDHGE.None)
				{
					FGHOGOPGPKH = FAGMGGJEEDO.FGHOGOPGPKH;
				}
				ICBMAKDANBF.Add(FAGMGGJEEDO.ICBMAKDANBF);
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DKDBFCNNNOL(DKDBFCNNNOL FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				DMIAACJIJEI = FAGMGGJEEDO.DMIAACJIJEI;
				BAAIJAJGJBA = FAGMGGJEEDO.BAAIJAJGJBA;
				EBCFFIJJPBG = ((FAGMGGJEEDO.EBCFFIJJPBG != null) ? FAGMGGJEEDO.EBCFFIJJPBG.Clone() : null);
				PENPNMBMIPM = ((FAGMGGJEEDO.PENPNMBMIPM != null) ? FAGMGGJEEDO.PENPNMBMIPM.Clone() : null);
				OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
				LALINIHAOBN = FAGMGGJEEDO.LALINIHAOBN.Clone();
				DEAIEMEOOOO = FAGMGGJEEDO.DEAIEMEOOOO.Clone();
				NLHLHGJJMAE = FAGMGGJEEDO.NLHLHGJJMAE;
				ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (OMABFIDECGE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(OMABFIDECGE);
				}
				if (IONGNCKDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt32(IONGNCKDGBP);
				}
				if (EBCFFIJJPBG != null)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(FMGBEOFMIDM);
				}
				if (PENPNMBMIPM != null)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(HFMEINEPBBE);
				}
				if (BFNMHCFDELN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(BFNMHCFDELN);
				}
				LALINIHAOBN.WriteTo(ref PIDKCNDGKEF, CALCEGDKEOD);
				DEAIEMEOOOO.WriteTo(ref PIDKCNDGKEF, MALJIJNIDMH);
				if (FGHOGOPGPKH != FPECMEBBIGN.GCFJJMBDHGE.None)
				{
					PIDKCNDGKEF.WriteRawTag(80);
					PIDKCNDGKEF.WriteEnum((int)FGHOGOPGPKH);
				}
				ICBMAKDANBF.WriteTo(ref PIDKCNDGKEF, MDGGMFNOPBC);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DKDBFCNNNOL()
			{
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
				if (OMABFIDECGE != 0)
				{
					num ^= OMABFIDECGE.GetHashCode();
				}
				if (IONGNCKDGBP != 0)
				{
					num ^= IONGNCKDGBP.GetHashCode();
				}
				if (EBCFFIJJPBG != null)
				{
					num ^= FMGBEOFMIDM.GetHashCode();
				}
				if (PENPNMBMIPM != null)
				{
					num ^= HFMEINEPBBE.GetHashCode();
				}
				if (BFNMHCFDELN != 0)
				{
					num ^= BFNMHCFDELN.GetHashCode();
				}
				num ^= FIEDCPEEAPO.GetHashCode();
				num ^= DEAIEMEOOOO.GetHashCode();
				if (FGHOGOPGPKH != FPECMEBBIGN.GCFJJMBDHGE.None)
				{
					num ^= FGHOGOPGPKH.GetHashCode();
				}
				num ^= ICBMAKDANBF.GetHashCode();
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						OMABFIDECGE = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						IONGNCKDGBP = NJLELAOLJLP.ReadInt32();
						break;
					case 34u:
						if (EBCFFIJJPBG == null)
						{
							FMGBEOFMIDM = new KJBJOPJLNPI();
						}
						NJLELAOLJLP.ReadMessage(FMGBEOFMIDM);
						break;
					case 42u:
						if (PENPNMBMIPM == null)
						{
							HFMEINEPBBE = new NGJIHOEIPBC();
						}
						NJLELAOLJLP.ReadMessage(HFMEINEPBBE);
						break;
					case 48u:
						BFNMHCFDELN = NJLELAOLJLP.ReadUInt32();
						break;
					case 58u:
						LALINIHAOBN.AddEntriesFrom(ref NJLELAOLJLP, CALCEGDKEOD);
						break;
					case 64u:
					case 66u:
						DEAIEMEOOOO.AddEntriesFrom(ref NJLELAOLJLP, MALJIJNIDMH);
						break;
					case 80u:
						FGHOGOPGPKH = (FPECMEBBIGN.GCFJJMBDHGE)NJLELAOLJLP.ReadEnum();
						break;
					case 96u:
					case 98u:
						ICBMAKDANBF.AddEntriesFrom(ref NJLELAOLJLP, MDGGMFNOPBC);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DKDBFCNNNOL Clone()
			{
				return new DKDBFCNNNOL(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class CFFBNIEBDDO : IMessage<CFFBNIEBDDO>, IMessage, IEquatable<CFFBNIEBDDO>, IDeepCloneable<CFFBNIEBDDO>, IBufferMessage
		{
			public enum JGBNEGJCOAB
			{
				None,
				Interaction,
				Groups
			}

			private static readonly MessageParser<CFFBNIEBDDO> MMNJJHHIGGP = new MessageParser<CFFBNIEBDDO>(() => new CFFBNIEBDDO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int HDFPHLMDPAM = 1;

			public const int PMFHODLCIII = 2;

			private object ADCPJPLDBEE;

			private JGBNEGJCOAB FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<CFFBNIEBDDO> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(18);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DKDBFCNNNOL DAMCOCEBPJB
			{
				get
				{
					if (FMJKOJJGBMA != JGBNEGJCOAB.Interaction)
					{
						return null;
					}
					return (DKDBFCNNNOL)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? JGBNEGJCOAB.Interaction : JGBNEGJCOAB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DKDBFCNNNOL.FPECMEBBIGN.DPAEBHCLAJH JBPDIDKHCFN
			{
				get
				{
					if (FMJKOJJGBMA != JGBNEGJCOAB.Groups)
					{
						return null;
					}
					return (DKDBFCNNNOL.FPECMEBBIGN.DPAEBHCLAJH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? JGBNEGJCOAB.Groups : JGBNEGJCOAB.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JGBNEGJCOAB OCBKOKIHDOB => FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (FMJKOJJGBMA == JGBNEGJCOAB.Interaction)
				{
					num ^= DAMCOCEBPJB.GetHashCode();
				}
				if (FMJKOJJGBMA == JGBNEGJCOAB.Groups)
				{
					num ^= JBPDIDKHCFN.GetHashCode();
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
			public CFFBNIEBDDO(CFFBNIEBDDO FAGMGGJEEDO)
				: this()
			{
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case JGBNEGJCOAB.Interaction:
					DAMCOCEBPJB = FAGMGGJEEDO.DAMCOCEBPJB.Clone();
					break;
				case JGBNEGJCOAB.Groups:
					JBPDIDKHCFN = FAGMGGJEEDO.JBPDIDKHCFN.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CFFBNIEBDDO);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(CFFBNIEBDDO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(DAMCOCEBPJB, FAGMGGJEEDO.DAMCOCEBPJB))
				{
					return false;
				}
				if (!object.Equals(JBPDIDKHCFN, FAGMGGJEEDO.JBPDIDKHCFN))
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CFFBNIEBDDO Clone()
			{
				return new CFFBNIEBDDO(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (FMJKOJJGBMA == JGBNEGJCOAB.Interaction)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(DAMCOCEBPJB);
				}
				if (FMJKOJJGBMA == JGBNEGJCOAB.Groups)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(JBPDIDKHCFN);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CFFBNIEBDDO()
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
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = JGBNEGJCOAB.None;
				ADCPJPLDBEE = null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CFFBNIEBDDO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case JGBNEGJCOAB.Interaction:
					if (DAMCOCEBPJB == null)
					{
						DAMCOCEBPJB = new DKDBFCNNNOL();
					}
					DAMCOCEBPJB.MergeFrom(FAGMGGJEEDO.DAMCOCEBPJB);
					break;
				case JGBNEGJCOAB.Groups:
					if (JBPDIDKHCFN == null)
					{
						JBPDIDKHCFN = new DKDBFCNNNOL.FPECMEBBIGN.DPAEBHCLAJH();
					}
					JBPDIDKHCFN.MergeFrom(FAGMGGJEEDO.JBPDIDKHCFN);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (FMJKOJJGBMA == JGBNEGJCOAB.Interaction)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(DAMCOCEBPJB);
				}
				if (FMJKOJJGBMA == JGBNEGJCOAB.Groups)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JBPDIDKHCFN);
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
					case 10u:
					{
						DKDBFCNNNOL dKDBFCNNNOL = new DKDBFCNNNOL();
						if (FMJKOJJGBMA == JGBNEGJCOAB.Interaction)
						{
							dKDBFCNNNOL.MergeFrom(DAMCOCEBPJB);
						}
						NJLELAOLJLP.ReadMessage(dKDBFCNNNOL);
						DAMCOCEBPJB = dKDBFCNNNOL;
						break;
					}
					case 18u:
					{
						DKDBFCNNNOL.FPECMEBBIGN.DPAEBHCLAJH dPAEBHCLAJH = new DKDBFCNNNOL.FPECMEBBIGN.DPAEBHCLAJH();
						if (FMJKOJJGBMA == JGBNEGJCOAB.Groups)
						{
							dPAEBHCLAJH.MergeFrom(JBPDIDKHCFN);
						}
						NJLELAOLJLP.ReadMessage(dPAEBHCLAJH);
						JBPDIDKHCFN = dPAEBHCLAJH;
						break;
					}
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		public sealed class DGMCBLCPMNO : IMessage<DGMCBLCPMNO>, IMessage, IEquatable<DGMCBLCPMNO>, IDeepCloneable<DGMCBLCPMNO>, IBufferMessage
		{
			private static readonly MessageParser<DGMCBLCPMNO> MMNJJHHIGGP = new MessageParser<DGMCBLCPMNO>(() => new DGMCBLCPMNO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int IJBKMCOOOHO = 2;

			private string GBLBPNKNJMJ = "";

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<DGMCBLCPMNO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(19);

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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string POEEBJLJJLP
			{
				get
				{
					return GBLBPNKNJMJ;
				}
				set
				{
					GBLBPNKNJMJ = ProtoPreconditions.CheckNotNull(value, "value");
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
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (POEEBJLJJLP.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(POEEBJLJJLP);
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
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (POEEBJLJJLP.Length != 0)
				{
					num ^= POEEBJLJJLP.GetHashCode();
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
			public DGMCBLCPMNO(DGMCBLCPMNO FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				GBLBPNKNJMJ = FAGMGGJEEDO.GBLBPNKNJMJ;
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
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (POEEBJLJJLP.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteString(POEEBJLJJLP);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DGMCBLCPMNO()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(DGMCBLCPMNO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.POEEBJLJJLP.Length != 0)
					{
						POEEBJLJJLP = FAGMGGJEEDO.POEEBJLJJLP;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DGMCBLCPMNO Clone()
			{
				return new DGMCBLCPMNO(this);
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
					case 18u:
						POEEBJLJJLP = NJLELAOLJLP.ReadString();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DGMCBLCPMNO);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(DGMCBLCPMNO FAGMGGJEEDO)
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
				if (POEEBJLJJLP != FAGMGGJEEDO.POEEBJLJJLP)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class MPDMOJEGMEG : IMessage<MPDMOJEGMEG>, IMessage, IEquatable<MPDMOJEGMEG>, IDeepCloneable<MPDMOJEGMEG>, IBufferMessage
		{
			private static readonly MessageParser<MPDMOJEGMEG> MMNJJHHIGGP = new MessageParser<MPDMOJEGMEG>(() => new MPDMOJEGMEG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LDBJMGBNBOI = 1;

			private static readonly FieldCodec<NGJIHOEIPBC.IHCICMNJGCH.EJBEDJFGBKP> JPDGAFAIKND = FieldCodec.ForMessage(10u, NGJIHOEIPBC.IHCICMNJGCH.EJBEDJFGBKP.IDHIIDONIOL);

			private readonly RepeatedField<NGJIHOEIPBC.IHCICMNJGCH.EJBEDJFGBKP> MHLBIBKMJDF = new RepeatedField<NGJIHOEIPBC.IHCICMNJGCH.EJBEDJFGBKP>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<MPDMOJEGMEG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DNABMEAOEPB.AJBGJDMNCDO.NestedTypes.get_Item(23);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<NGJIHOEIPBC.IHCICMNJGCH.EJBEDJFGBKP> OGJEMJLGOGA => MHLBIBKMJDF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MPDMOJEGMEG(MPDMOJEGMEG FAGMGGJEEDO)
				: this()
			{
				MHLBIBKMJDF = FAGMGGJEEDO.MHLBIBKMJDF.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= MHLBIBKMJDF.GetHashCode();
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
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						MHLBIBKMJDF.AddEntriesFrom(ref NJLELAOLJLP, JPDGAFAIKND);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MPDMOJEGMEG Clone()
			{
				return new MPDMOJEGMEG(this);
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
				num += MHLBIBKMJDF.CalculateSize(JPDGAFAIKND);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MPDMOJEGMEG()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(MPDMOJEGMEG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!MHLBIBKMJDF.Equals(FAGMGGJEEDO.MHLBIBKMJDF))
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
			public void MergeFrom(MPDMOJEGMEG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					MHLBIBKMJDF.Add(FAGMGGJEEDO.MHLBIBKMJDF);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				MHLBIBKMJDF.WriteTo(ref PIDKCNDGKEF, JPDGAFAIKND);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MPDMOJEGMEG);
			}
		}
	}

	private static readonly MessageParser<DNABMEAOEPB> MMNJJHHIGGP = new MessageParser<DNABMEAOEPB>(() => new DNABMEAOEPB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HHNFJOOAFAF = 2;

	private static readonly FieldCodec<FDJAJEHJMLO.GIGHLIAKMLL> NFOPMPNGBIF = FieldCodec.ForMessage(18u, FDJAJEHJMLO.GIGHLIAKMLL.IDHIIDONIOL);

	private readonly RepeatedField<FDJAJEHJMLO.GIGHLIAKMLL> EFNFGCAOLPB = new RepeatedField<FDJAJEHJMLO.GIGHLIAKMLL>();

	public const int APEIEFLEPGB = 12;

	private static readonly FieldCodec<FDJAJEHJMLO.POHOLPILJDA> MMJHNDPGLAN = FieldCodec.ForMessage(98u, FDJAJEHJMLO.POHOLPILJDA.IDHIIDONIOL);

	private readonly RepeatedField<FDJAJEHJMLO.POHOLPILJDA> MPKICEJEEAD = new RepeatedField<FDJAJEHJMLO.POHOLPILJDA>();

	public const int EDLGMNOGDFB = 13;

	private static readonly FieldCodec<FDJAJEHJMLO.CFFBNIEBDDO> OHEEJACHDHF = FieldCodec.ForMessage(106u, FDJAJEHJMLO.CFFBNIEBDDO.IDHIIDONIOL);

	private readonly RepeatedField<FDJAJEHJMLO.CFFBNIEBDDO> GFFALPCOPBO = new RepeatedField<FDJAJEHJMLO.CFFBNIEBDDO>();

	public const int JECAJDBECIM = 14;

	private static readonly FieldCodec<FDJAJEHJMLO.KNGEAGDFLIP> JAICPLONIEK = FieldCodec.ForMessage(114u, FDJAJEHJMLO.KNGEAGDFLIP.IDHIIDONIOL);

	private readonly RepeatedField<FDJAJEHJMLO.KNGEAGDFLIP> JJMCKEIHMEE = new RepeatedField<FDJAJEHJMLO.KNGEAGDFLIP>();

	public const int PIPIHIGOOKO = 15;

	private static readonly FieldCodec<FDJAJEHJMLO.DGMCBLCPMNO> MDGGKJCNDAP = FieldCodec.ForMessage(122u, FDJAJEHJMLO.DGMCBLCPMNO.IDHIIDONIOL);

	private readonly RepeatedField<FDJAJEHJMLO.DGMCBLCPMNO> KMHBADJJCNP = new RepeatedField<FDJAJEHJMLO.DGMCBLCPMNO>();

	public const int HGGFIBDKJFC = 5;

	private static readonly FieldCodec<FDJAJEHJMLO.EPDIAHAIOIK> MFNNKMFEGIA = FieldCodec.ForMessage(42u, FDJAJEHJMLO.EPDIAHAIOIK.IDHIIDONIOL);

	private readonly RepeatedField<FDJAJEHJMLO.EPDIAHAIOIK> ELDLNOEPHDD = new RepeatedField<FDJAJEHJMLO.EPDIAHAIOIK>();

	public const int HKNMEGNEBPD = 6;

	private static readonly FieldCodec<FDJAJEHJMLO.MEGPJOJBFIE> ACALKAHPIKE = FieldCodec.ForMessage(50u, FDJAJEHJMLO.MEGPJOJBFIE.IDHIIDONIOL);

	private readonly RepeatedField<FDJAJEHJMLO.MEGPJOJBFIE> MAPMPHKIKLB = new RepeatedField<FDJAJEHJMLO.MEGPJOJBFIE>();

	public const int KFOBANDMKIB = 7;

	private static readonly FieldCodec<FDJAJEHJMLO.CFDEJCMDCNJ> ODPDDCBNKPB = FieldCodec.ForMessage(58u, FDJAJEHJMLO.CFDEJCMDCNJ.IDHIIDONIOL);

	private readonly RepeatedField<FDJAJEHJMLO.CFDEJCMDCNJ> CJPPIBMLMJB = new RepeatedField<FDJAJEHJMLO.CFDEJCMDCNJ>();

	public const int CKDLPKMFPNG = 8;

	private static readonly FieldCodec<FDJAJEHJMLO.OJKOEFFKLFI> ABLIHGGHFGD = FieldCodec.ForMessage(66u, FDJAJEHJMLO.OJKOEFFKLFI.IDHIIDONIOL);

	private readonly RepeatedField<FDJAJEHJMLO.OJKOEFFKLFI> MLLPBJNCKPC = new RepeatedField<FDJAJEHJMLO.OJKOEFFKLFI>();

	public const int HNLIEDHJGOP = 9;

	private static readonly FieldCodec<FDJAJEHJMLO.APJLGCNNEPL> BPINHMHHLEM = FieldCodec.ForMessage(74u, FDJAJEHJMLO.APJLGCNNEPL.IDHIIDONIOL);

	private readonly RepeatedField<FDJAJEHJMLO.APJLGCNNEPL> KOHHJHHJKFB = new RepeatedField<FDJAJEHJMLO.APJLGCNNEPL>();

	public const int EHEKKEJGEGB = 10;

	private static readonly FieldCodec<FDJAJEHJMLO.EBGGKPCMKED> JDCCIHLPPHE = FieldCodec.ForMessage(82u, FDJAJEHJMLO.EBGGKPCMKED.IDHIIDONIOL);

	private readonly RepeatedField<FDJAJEHJMLO.EBGGKPCMKED> IADMBDDHNOE = new RepeatedField<FDJAJEHJMLO.EBGGKPCMKED>();

	public const int BOAOIFOCIJP = 11;

	private static readonly FieldCodec<FDJAJEHJMLO.PADHBHJDHLO> GMBNDCCFJJO = FieldCodec.ForMessage(90u, FDJAJEHJMLO.PADHBHJDHLO.IDHIIDONIOL);

	private readonly RepeatedField<FDJAJEHJMLO.PADHBHJDHLO> MHBIDDAKFEE = new RepeatedField<FDJAJEHJMLO.PADHBHJDHLO>();

	public const int PCOPLMNBNJM = 100;

	private static readonly MapField<uint, FDJAJEHJMLO.POHOLPILJDA>.Codec MBKBOIOLFIE = new MapField<uint, FDJAJEHJMLO.POHOLPILJDA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FDJAJEHJMLO.POHOLPILJDA.IDHIIDONIOL), 802u);

	private readonly MapField<uint, FDJAJEHJMLO.POHOLPILJDA> JJLNHHIPJFL = new MapField<uint, FDJAJEHJMLO.POHOLPILJDA>();

	public const int NKJNMEIFABD = 102;

	private static readonly MapField<uint, FDJAJEHJMLO.EPDIAHAIOIK>.Codec BBINICAKMLO = new MapField<uint, FDJAJEHJMLO.EPDIAHAIOIK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FDJAJEHJMLO.EPDIAHAIOIK.IDHIIDONIOL), 818u);

	private readonly MapField<uint, FDJAJEHJMLO.EPDIAHAIOIK> GODDNMGEFLJ = new MapField<uint, FDJAJEHJMLO.EPDIAHAIOIK>();

	public const int BIDNKPGKDBO = 103;

	private static readonly MapField<uint, FDJAJEHJMLO.KNGEAGDFLIP>.Codec JIECHAJHOKM = new MapField<uint, FDJAJEHJMLO.KNGEAGDFLIP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FDJAJEHJMLO.KNGEAGDFLIP.IDHIIDONIOL), 826u);

	private readonly MapField<uint, FDJAJEHJMLO.KNGEAGDFLIP> KLINBLJEPBO = new MapField<uint, FDJAJEHJMLO.KNGEAGDFLIP>();

	public const int LGNEEPBGKJA = 104;

	private static readonly MapField<uint, FDJAJEHJMLO.MPDMOJEGMEG>.Codec GCNFMKHBMFM = new MapField<uint, FDJAJEHJMLO.MPDMOJEGMEG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FDJAJEHJMLO.MPDMOJEGMEG.IDHIIDONIOL), 834u);

	private readonly MapField<uint, FDJAJEHJMLO.MPDMOJEGMEG> BEFODHMMBKG = new MapField<uint, FDJAJEHJMLO.MPDMOJEGMEG>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DNABMEAOEPB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public RepeatedField<FDJAJEHJMLO.GIGHLIAKMLL> CNOFNEEHNGM => EFNFGCAOLPB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FDJAJEHJMLO.POHOLPILJDA> OPPBPCDNHGK => MPKICEJEEAD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FDJAJEHJMLO.CFFBNIEBDDO> KFNMHJOJCOP => GFFALPCOPBO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FDJAJEHJMLO.KNGEAGDFLIP> MMEADICAMDK => JJMCKEIHMEE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FDJAJEHJMLO.DGMCBLCPMNO> KGCGOMHGGGG => KMHBADJJCNP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FDJAJEHJMLO.EPDIAHAIOIK> ODDMLHJIHPJ => ELDLNOEPHDD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FDJAJEHJMLO.MEGPJOJBFIE> FPMOGLKCHAM => MAPMPHKIKLB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FDJAJEHJMLO.CFDEJCMDCNJ> JACEPGBKFBJ => CJPPIBMLMJB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FDJAJEHJMLO.OJKOEFFKLFI> EEJEHGAHJEB => MLLPBJNCKPC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FDJAJEHJMLO.APJLGCNNEPL> DFGBEKENGEA => KOHHJHHJKFB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FDJAJEHJMLO.EBGGKPCMKED> NOPFNEDFCMP => IADMBDDHNOE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FDJAJEHJMLO.PADHBHJDHLO> LGCPCDNGEDN => MHBIDDAKFEE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, FDJAJEHJMLO.POHOLPILJDA> OFNKAFPDFMJ => JJLNHHIPJFL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, FDJAJEHJMLO.EPDIAHAIOIK> AFMDCIHGBJI => GODDNMGEFLJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, FDJAJEHJMLO.KNGEAGDFLIP> EDNKLKDNPGC => KLINBLJEPBO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, FDJAJEHJMLO.MPDMOJEGMEG> HCGCGAMNDFH => BEFODHMMBKG;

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
			case 18u:
				EFNFGCAOLPB.AddEntriesFrom(ref NJLELAOLJLP, NFOPMPNGBIF);
				break;
			case 42u:
				ELDLNOEPHDD.AddEntriesFrom(ref NJLELAOLJLP, MFNNKMFEGIA);
				break;
			case 50u:
				MAPMPHKIKLB.AddEntriesFrom(ref NJLELAOLJLP, ACALKAHPIKE);
				break;
			case 58u:
				CJPPIBMLMJB.AddEntriesFrom(ref NJLELAOLJLP, ODPDDCBNKPB);
				break;
			case 66u:
				MLLPBJNCKPC.AddEntriesFrom(ref NJLELAOLJLP, ABLIHGGHFGD);
				break;
			case 74u:
				KOHHJHHJKFB.AddEntriesFrom(ref NJLELAOLJLP, BPINHMHHLEM);
				break;
			case 82u:
				IADMBDDHNOE.AddEntriesFrom(ref NJLELAOLJLP, JDCCIHLPPHE);
				break;
			case 90u:
				MHBIDDAKFEE.AddEntriesFrom(ref NJLELAOLJLP, GMBNDCCFJJO);
				break;
			case 98u:
				MPKICEJEEAD.AddEntriesFrom(ref NJLELAOLJLP, MMJHNDPGLAN);
				break;
			case 106u:
				GFFALPCOPBO.AddEntriesFrom(ref NJLELAOLJLP, OHEEJACHDHF);
				break;
			case 114u:
				JJMCKEIHMEE.AddEntriesFrom(ref NJLELAOLJLP, JAICPLONIEK);
				break;
			case 122u:
				KMHBADJJCNP.AddEntriesFrom(ref NJLELAOLJLP, MDGGKJCNDAP);
				break;
			case 802u:
				JJLNHHIPJFL.AddEntriesFrom(ref NJLELAOLJLP, MBKBOIOLFIE);
				break;
			case 818u:
				GODDNMGEFLJ.AddEntriesFrom(ref NJLELAOLJLP, BBINICAKMLO);
				break;
			case 826u:
				KLINBLJEPBO.AddEntriesFrom(ref NJLELAOLJLP, JIECHAJHOKM);
				break;
			case 834u:
				BEFODHMMBKG.AddEntriesFrom(ref NJLELAOLJLP, GCNFMKHBMFM);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DNABMEAOEPB FAGMGGJEEDO)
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
		if (!EFNFGCAOLPB.Equals(FAGMGGJEEDO.EFNFGCAOLPB))
		{
			return false;
		}
		if (!MPKICEJEEAD.Equals(FAGMGGJEEDO.MPKICEJEEAD))
		{
			return false;
		}
		if (!GFFALPCOPBO.Equals(FAGMGGJEEDO.GFFALPCOPBO))
		{
			return false;
		}
		if (!JJMCKEIHMEE.Equals(FAGMGGJEEDO.JJMCKEIHMEE))
		{
			return false;
		}
		if (!KMHBADJJCNP.Equals(FAGMGGJEEDO.KMHBADJJCNP))
		{
			return false;
		}
		if (!ELDLNOEPHDD.Equals(FAGMGGJEEDO.ELDLNOEPHDD))
		{
			return false;
		}
		if (!MAPMPHKIKLB.Equals(FAGMGGJEEDO.MAPMPHKIKLB))
		{
			return false;
		}
		if (!CJPPIBMLMJB.Equals(FAGMGGJEEDO.CJPPIBMLMJB))
		{
			return false;
		}
		if (!MLLPBJNCKPC.Equals(FAGMGGJEEDO.MLLPBJNCKPC))
		{
			return false;
		}
		if (!KOHHJHHJKFB.Equals(FAGMGGJEEDO.KOHHJHHJKFB))
		{
			return false;
		}
		if (!IADMBDDHNOE.Equals(FAGMGGJEEDO.IADMBDDHNOE))
		{
			return false;
		}
		if (!MHBIDDAKFEE.Equals(FAGMGGJEEDO.MHBIDDAKFEE))
		{
			return false;
		}
		if (!OFNKAFPDFMJ.Equals(FAGMGGJEEDO.OFNKAFPDFMJ))
		{
			return false;
		}
		if (!AFMDCIHGBJI.Equals(FAGMGGJEEDO.AFMDCIHGBJI))
		{
			return false;
		}
		if (!EDNKLKDNPGC.Equals(FAGMGGJEEDO.EDNKLKDNPGC))
		{
			return false;
		}
		if (!HCGCGAMNDFH.Equals(FAGMGGJEEDO.HCGCGAMNDFH))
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
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += EFNFGCAOLPB.CalculateSize(NFOPMPNGBIF);
		num += MPKICEJEEAD.CalculateSize(MMJHNDPGLAN);
		num += GFFALPCOPBO.CalculateSize(OHEEJACHDHF);
		num += JJMCKEIHMEE.CalculateSize(JAICPLONIEK);
		num += KMHBADJJCNP.CalculateSize(MDGGKJCNDAP);
		num += ELDLNOEPHDD.CalculateSize(MFNNKMFEGIA);
		num += MAPMPHKIKLB.CalculateSize(ACALKAHPIKE);
		num += CJPPIBMLMJB.CalculateSize(ODPDDCBNKPB);
		num += MLLPBJNCKPC.CalculateSize(ABLIHGGHFGD);
		num += KOHHJHHJKFB.CalculateSize(BPINHMHHLEM);
		num += IADMBDDHNOE.CalculateSize(JDCCIHLPPHE);
		num += MHBIDDAKFEE.CalculateSize(GMBNDCCFJJO);
		num += JJLNHHIPJFL.CalculateSize(MBKBOIOLFIE);
		num += GODDNMGEFLJ.CalculateSize(BBINICAKMLO);
		num += KLINBLJEPBO.CalculateSize(JIECHAJHOKM);
		num += BEFODHMMBKG.CalculateSize(GCNFMKHBMFM);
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
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		EFNFGCAOLPB.WriteTo(ref PIDKCNDGKEF, NFOPMPNGBIF);
		ELDLNOEPHDD.WriteTo(ref PIDKCNDGKEF, MFNNKMFEGIA);
		MAPMPHKIKLB.WriteTo(ref PIDKCNDGKEF, ACALKAHPIKE);
		CJPPIBMLMJB.WriteTo(ref PIDKCNDGKEF, ODPDDCBNKPB);
		MLLPBJNCKPC.WriteTo(ref PIDKCNDGKEF, ABLIHGGHFGD);
		KOHHJHHJKFB.WriteTo(ref PIDKCNDGKEF, BPINHMHHLEM);
		IADMBDDHNOE.WriteTo(ref PIDKCNDGKEF, JDCCIHLPPHE);
		MHBIDDAKFEE.WriteTo(ref PIDKCNDGKEF, GMBNDCCFJJO);
		MPKICEJEEAD.WriteTo(ref PIDKCNDGKEF, MMJHNDPGLAN);
		GFFALPCOPBO.WriteTo(ref PIDKCNDGKEF, OHEEJACHDHF);
		JJMCKEIHMEE.WriteTo(ref PIDKCNDGKEF, JAICPLONIEK);
		KMHBADJJCNP.WriteTo(ref PIDKCNDGKEF, MDGGKJCNDAP);
		JJLNHHIPJFL.WriteTo(ref PIDKCNDGKEF, MBKBOIOLFIE);
		GODDNMGEFLJ.WriteTo(ref PIDKCNDGKEF, BBINICAKMLO);
		KLINBLJEPBO.WriteTo(ref PIDKCNDGKEF, JIECHAJHOKM);
		BEFODHMMBKG.WriteTo(ref PIDKCNDGKEF, GCNFMKHBMFM);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= EFNFGCAOLPB.GetHashCode();
		num ^= MPKICEJEEAD.GetHashCode();
		num ^= GFFALPCOPBO.GetHashCode();
		num ^= JJMCKEIHMEE.GetHashCode();
		num ^= KMHBADJJCNP.GetHashCode();
		num ^= ELDLNOEPHDD.GetHashCode();
		num ^= MAPMPHKIKLB.GetHashCode();
		num ^= CJPPIBMLMJB.GetHashCode();
		num ^= MLLPBJNCKPC.GetHashCode();
		num ^= KOHHJHHJKFB.GetHashCode();
		num ^= IADMBDDHNOE.GetHashCode();
		num ^= MHBIDDAKFEE.GetHashCode();
		num ^= OFNKAFPDFMJ.GetHashCode();
		num ^= AFMDCIHGBJI.GetHashCode();
		num ^= EDNKLKDNPGC.GetHashCode();
		num ^= HCGCGAMNDFH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DNABMEAOEPB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			EFNFGCAOLPB.Add(FAGMGGJEEDO.EFNFGCAOLPB);
			MPKICEJEEAD.Add(FAGMGGJEEDO.MPKICEJEEAD);
			GFFALPCOPBO.Add(FAGMGGJEEDO.GFFALPCOPBO);
			JJMCKEIHMEE.Add(FAGMGGJEEDO.JJMCKEIHMEE);
			KMHBADJJCNP.Add(FAGMGGJEEDO.KMHBADJJCNP);
			ELDLNOEPHDD.Add(FAGMGGJEEDO.ELDLNOEPHDD);
			MAPMPHKIKLB.Add(FAGMGGJEEDO.MAPMPHKIKLB);
			CJPPIBMLMJB.Add(FAGMGGJEEDO.CJPPIBMLMJB);
			MLLPBJNCKPC.Add(FAGMGGJEEDO.MLLPBJNCKPC);
			KOHHJHHJKFB.Add(FAGMGGJEEDO.KOHHJHHJKFB);
			IADMBDDHNOE.Add(FAGMGGJEEDO.IADMBDDHNOE);
			MHBIDDAKFEE.Add(FAGMGGJEEDO.MHBIDDAKFEE);
			JJLNHHIPJFL.Add(FAGMGGJEEDO.JJLNHHIPJFL);
			GODDNMGEFLJ.Add(FAGMGGJEEDO.GODDNMGEFLJ);
			KLINBLJEPBO.Add(FAGMGGJEEDO.KLINBLJEPBO);
			BEFODHMMBKG.Add(FAGMGGJEEDO.BEFODHMMBKG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNABMEAOEPB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNABMEAOEPB(DNABMEAOEPB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EFNFGCAOLPB = FAGMGGJEEDO.EFNFGCAOLPB.Clone();
		MPKICEJEEAD = FAGMGGJEEDO.MPKICEJEEAD.Clone();
		GFFALPCOPBO = FAGMGGJEEDO.GFFALPCOPBO.Clone();
		JJMCKEIHMEE = FAGMGGJEEDO.JJMCKEIHMEE.Clone();
		KMHBADJJCNP = FAGMGGJEEDO.KMHBADJJCNP.Clone();
		ELDLNOEPHDD = FAGMGGJEEDO.ELDLNOEPHDD.Clone();
		MAPMPHKIKLB = FAGMGGJEEDO.MAPMPHKIKLB.Clone();
		CJPPIBMLMJB = FAGMGGJEEDO.CJPPIBMLMJB.Clone();
		MLLPBJNCKPC = FAGMGGJEEDO.MLLPBJNCKPC.Clone();
		KOHHJHHJKFB = FAGMGGJEEDO.KOHHJHHJKFB.Clone();
		IADMBDDHNOE = FAGMGGJEEDO.IADMBDDHNOE.Clone();
		MHBIDDAKFEE = FAGMGGJEEDO.MHBIDDAKFEE.Clone();
		JJLNHHIPJFL = FAGMGGJEEDO.JJLNHHIPJFL.Clone();
		GODDNMGEFLJ = FAGMGGJEEDO.GODDNMGEFLJ.Clone();
		KLINBLJEPBO = FAGMGGJEEDO.KLINBLJEPBO.Clone();
		BEFODHMMBKG = FAGMGGJEEDO.BEFODHMMBKG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNABMEAOEPB Clone()
	{
		return new DNABMEAOEPB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNABMEAOEPB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
