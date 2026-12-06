using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EPLKCCAFIED : IMessage<EPLKCCAFIED>, IMessage, IEquatable<EPLKCCAFIED>, IDeepCloneable<EPLKCCAFIED>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class PECCMABEDCK
	{
		public enum HPHAMMLJAOM
		{
			[OriginalName("None")]
			None,
			[OriginalName("Win")]
			Win,
			[OriginalName("Lose")]
			Lose
		}

		public sealed class ELGGKNGILNE : IMessage<ELGGKNGILNE>, IMessage, IEquatable<ELGGKNGILNE>, IDeepCloneable<ELGGKNGILNE>, IBufferMessage
		{
			private static readonly MessageParser<ELGGKNGILNE> MMNJJHHIGGP = new MessageParser<ELGGKNGILNE>(() => new ELGGKNGILNE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int GGKFBHKANLA = 3;

			private uint ANIGEPFCIAD;

			public const int BEHPBBFNDMO = 6;

			private uint LKELOPHJIEH;

			public const int FONLCNPNFKO = 7;

			private uint MOBOGLPGJMH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<ELGGKNGILNE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EPLKCCAFIED.AJBGJDMNCDO.NestedTypes.get_Item(0);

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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint CBLHHMLLKCE
			{
				get
				{
					return ANIGEPFCIAD;
				}
				set
				{
					ANIGEPFCIAD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint GEHDGIPELJC
			{
				get
				{
					return LKELOPHJIEH;
				}
				set
				{
					LKELOPHJIEH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OKKOOLHAJIJ
			{
				get
				{
					return MOBOGLPGJMH;
				}
				set
				{
					MOBOGLPGJMH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ELGGKNGILNE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
					{
						CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
					}
					if (FAGMGGJEEDO.GEHDGIPELJC != 0)
					{
						GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
					}
					if (FAGMGGJEEDO.OKKOOLHAJIJ != 0)
					{
						OKKOOLHAJIJ = FAGMGGJEEDO.OKKOOLHAJIJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ELGGKNGILNE()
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
				return Equals(FAGMGGJEEDO as ELGGKNGILNE);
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
				if (CBLHHMLLKCE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
				}
				if (GEHDGIPELJC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GEHDGIPELJC);
				}
				if (OKKOOLHAJIJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OKKOOLHAJIJ);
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
			public ELGGKNGILNE Clone()
			{
				return new ELGGKNGILNE(this);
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
						CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
						break;
					case 48u:
						GEHDGIPELJC = NJLELAOLJLP.ReadUInt32();
						break;
					case 56u:
						OKKOOLHAJIJ = NJLELAOLJLP.ReadUInt32();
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (CBLHHMLLKCE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
				}
				if (GEHDGIPELJC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(GEHDGIPELJC);
				}
				if (OKKOOLHAJIJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteUInt32(OKKOOLHAJIJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ELGGKNGILNE(ELGGKNGILNE FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
				LKELOPHJIEH = FAGMGGJEEDO.LKELOPHJIEH;
				MOBOGLPGJMH = FAGMGGJEEDO.MOBOGLPGJMH;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ELGGKNGILNE FAGMGGJEEDO)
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
				if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
				{
					return false;
				}
				if (GEHDGIPELJC != FAGMGGJEEDO.GEHDGIPELJC)
				{
					return false;
				}
				if (OKKOOLHAJIJ != FAGMGGJEEDO.OKKOOLHAJIJ)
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
				if (CBLHHMLLKCE != 0)
				{
					num ^= CBLHHMLLKCE.GetHashCode();
				}
				if (GEHDGIPELJC != 0)
				{
					num ^= GEHDGIPELJC.GetHashCode();
				}
				if (OKKOOLHAJIJ != 0)
				{
					num ^= OKKOOLHAJIJ.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class GHGCICEGEFH : IMessage<GHGCICEGEFH>, IMessage, IEquatable<GHGCICEGEFH>, IDeepCloneable<GHGCICEGEFH>, IBufferMessage
		{
			private static readonly MessageParser<GHGCICEGEFH> MMNJJHHIGGP = new MessageParser<GHGCICEGEFH>(() => new GHGCICEGEFH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int PDIACCOECLD = 2;

			private ELGGKNGILNE EKGCKLMOPGM;

			public const int FOMLPPPFODD = 3;

			private ByteString ALNABPEKICD = ByteString.Empty;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<GHGCICEGEFH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EPLKCCAFIED.AJBGJDMNCDO.NestedTypes.get_Item(1);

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
			public ELGGKNGILNE FJFJHNBDGDA
			{
				get
				{
					return EKGCKLMOPGM;
				}
				set
				{
					EKGCKLMOPGM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ByteString DABAJNOONEE
			{
				get
				{
					return ALNABPEKICD;
				}
				set
				{
					ALNABPEKICD = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(GHGCICEGEFH FAGMGGJEEDO)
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
				if (!object.Equals(FJFJHNBDGDA, FAGMGGJEEDO.FJFJHNBDGDA))
				{
					return false;
				}
				if (DABAJNOONEE != FAGMGGJEEDO.DABAJNOONEE)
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
				if (EKGCKLMOPGM != null)
				{
					num ^= FJFJHNBDGDA.GetHashCode();
				}
				if (DABAJNOONEE.Length != 0)
				{
					num ^= DABAJNOONEE.GetHashCode();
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						if (EKGCKLMOPGM == null)
						{
							FJFJHNBDGDA = new ELGGKNGILNE();
						}
						NJLELAOLJLP.ReadMessage(FJFJHNBDGDA);
						break;
					case 26u:
						DABAJNOONEE = NJLELAOLJLP.ReadBytes();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GHGCICEGEFH);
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
				if (EKGCKLMOPGM != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FJFJHNBDGDA);
				}
				if (DABAJNOONEE.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeBytesSize(DABAJNOONEE);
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
			public void MergeFrom(GHGCICEGEFH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.EKGCKLMOPGM != null)
				{
					if (EKGCKLMOPGM == null)
					{
						FJFJHNBDGDA = new ELGGKNGILNE();
					}
					FJFJHNBDGDA.MergeFrom(FAGMGGJEEDO.FJFJHNBDGDA);
				}
				if (FAGMGGJEEDO.DABAJNOONEE.Length != 0)
				{
					DABAJNOONEE = FAGMGGJEEDO.DABAJNOONEE;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GHGCICEGEFH()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GHGCICEGEFH(GHGCICEGEFH FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				EKGCKLMOPGM = ((FAGMGGJEEDO.EKGCKLMOPGM != null) ? FAGMGGJEEDO.EKGCKLMOPGM.Clone() : null);
				ALNABPEKICD = FAGMGGJEEDO.ALNABPEKICD;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (EKGCKLMOPGM != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(FJFJHNBDGDA);
				}
				if (DABAJNOONEE.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteBytes(DABAJNOONEE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GHGCICEGEFH Clone()
			{
				return new GHGCICEGEFH(this);
			}
		}

		public sealed class HBINLECHPON : IMessage<HBINLECHPON>, IMessage, IEquatable<HBINLECHPON>, IDeepCloneable<HBINLECHPON>, IBufferMessage
		{
			private static readonly MessageParser<HBINLECHPON> MMNJJHHIGGP = new MessageParser<HBINLECHPON>(() => new HBINLECHPON());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CILIMEJFIJD = 1;

			private static readonly FieldCodec<uint> GJMKPOMPMBP = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> GLIELKLMPMO = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HBINLECHPON> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EPLKCCAFIED.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> EJINJNLEOFD => GLIELKLMPMO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				GLIELKLMPMO.WriteTo(ref PIDKCNDGKEF, GJMKPOMPMBP);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HBINLECHPON(HBINLECHPON FAGMGGJEEDO)
				: this()
			{
				GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO.Clone();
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HBINLECHPON);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HBINLECHPON FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!GLIELKLMPMO.Equals(FAGMGGJEEDO.GLIELKLMPMO))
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
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						GLIELKLMPMO.AddEntriesFrom(ref NJLELAOLJLP, GJMKPOMPMBP);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(HBINLECHPON FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					GLIELKLMPMO.Add(FAGMGGJEEDO.GLIELKLMPMO);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HBINLECHPON Clone()
			{
				return new HBINLECHPON(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HBINLECHPON()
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
			public override int GetHashCode()
			{
				int num = 1;
				num ^= GLIELKLMPMO.GetHashCode();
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
				num += GLIELKLMPMO.CalculateSize(GJMKPOMPMBP);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class LHCLHPAHAON : IMessage<LHCLHPAHAON>, IMessage, IEquatable<LHCLHPAHAON>, IDeepCloneable<LHCLHPAHAON>, IBufferMessage
		{
			private static readonly MessageParser<LHCLHPAHAON> MMNJJHHIGGP = new MessageParser<LHCLHPAHAON>(() => new LHCLHPAHAON());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JCJOABIDPPM = 1;

			private uint ILKIBLGFBHE;

			public const int PAIMCPPOHAI = 2;

			private ulong BCMPLBCHPBF;

			public const int GGKFBHKANLA = 3;

			private uint ANIGEPFCIAD;

			public const int FHMLJOBLGLG = 4;

			private uint IFAKNLKPCGM;

			public const int NBEDJHGLICA = 5;

			private CAEGLBFAMDG AKMCAOAKOPC;

			public const int LJIFHCOKELN = 6;

			private uint JOCANAIANMO;

			public const int IEBIMCJGOGB = 7;

			private static readonly FieldCodec<GHGCICEGEFH> ANALKPICNFN = FieldCodec.ForMessage(58u, GHGCICEGEFH.IDHIIDONIOL);

			private readonly RepeatedField<GHGCICEGEFH> LPMGHNMKHEN = new RepeatedField<GHGCICEGEFH>();

			public const int HHCEJBMCGII = 8;

			private HBINLECHPON CNENAJGKAFI;

			public const int DFHDLBIEHPN = 9;

			private static readonly MapField<uint, uint>.Codec PGDIENBEGAP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 74u);

			private readonly MapField<uint, uint> MJBPKAMGFGB = new MapField<uint, uint>();

			public const int OHDLDDKACKN = 10;

			private HPHAMMLJAOM OHEKKFEFIIN;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LHCLHPAHAON> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => EPLKCCAFIED.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint DLEKOMJHMGP
			{
				get
				{
					return ILKIBLGFBHE;
				}
				set
				{
					ILKIBLGFBHE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong EEKPIJAHOFK
			{
				get
				{
					return BCMPLBCHPBF;
				}
				set
				{
					BCMPLBCHPBF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint CBLHHMLLKCE
			{
				get
				{
					return ANIGEPFCIAD;
				}
				set
				{
					ANIGEPFCIAD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint IKHGGMNLBII
			{
				get
				{
					return IFAKNLKPCGM;
				}
				set
				{
					IFAKNLKPCGM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CAEGLBFAMDG DLKHDPHKFON
			{
				get
				{
					return AKMCAOAKOPC;
				}
				set
				{
					AKMCAOAKOPC = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint DMBPPHIMBPE
			{
				get
				{
					return JOCANAIANMO;
				}
				set
				{
					JOCANAIANMO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<GHGCICEGEFH> BMIPDBFEGDB => LPMGHNMKHEN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HBINLECHPON FCHJBJPJHMK
			{
				get
				{
					return CNENAJGKAFI;
				}
				set
				{
					CNENAJGKAFI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> GAAAMMNIKKL => MJBPKAMGFGB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HPHAMMLJAOM KMJFHKHIHJC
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LHCLHPAHAON);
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (DLEKOMJHMGP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(DLEKOMJHMGP);
				}
				if (EEKPIJAHOFK != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
				}
				if (CBLHHMLLKCE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
				}
				if (IKHGGMNLBII != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(IKHGGMNLBII);
				}
				if (AKMCAOAKOPC != null)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(DLKHDPHKFON);
				}
				if (DMBPPHIMBPE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(DMBPPHIMBPE);
				}
				LPMGHNMKHEN.WriteTo(ref PIDKCNDGKEF, ANALKPICNFN);
				if (CNENAJGKAFI != null)
				{
					PIDKCNDGKEF.WriteRawTag(66);
					PIDKCNDGKEF.WriteMessage(FCHJBJPJHMK);
				}
				MJBPKAMGFGB.WriteTo(ref PIDKCNDGKEF, PGDIENBEGAP);
				if (KMJFHKHIHJC != HPHAMMLJAOM.None)
				{
					PIDKCNDGKEF.WriteRawTag(80);
					PIDKCNDGKEF.WriteEnum((int)KMJFHKHIHJC);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LHCLHPAHAON FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (DLEKOMJHMGP != FAGMGGJEEDO.DLEKOMJHMGP)
				{
					return false;
				}
				if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
				{
					return false;
				}
				if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
				{
					return false;
				}
				if (IKHGGMNLBII != FAGMGGJEEDO.IKHGGMNLBII)
				{
					return false;
				}
				if (!object.Equals(DLKHDPHKFON, FAGMGGJEEDO.DLKHDPHKFON))
				{
					return false;
				}
				if (DMBPPHIMBPE != FAGMGGJEEDO.DMBPPHIMBPE)
				{
					return false;
				}
				if (!LPMGHNMKHEN.Equals(FAGMGGJEEDO.LPMGHNMKHEN))
				{
					return false;
				}
				if (!object.Equals(FCHJBJPJHMK, FAGMGGJEEDO.FCHJBJPJHMK))
				{
					return false;
				}
				if (!GAAAMMNIKKL.Equals(FAGMGGJEEDO.GAAAMMNIKKL))
				{
					return false;
				}
				if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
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
						DLEKOMJHMGP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
						break;
					case 24u:
						CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						IKHGGMNLBII = NJLELAOLJLP.ReadUInt32();
						break;
					case 42u:
						if (AKMCAOAKOPC == null)
						{
							DLKHDPHKFON = new CAEGLBFAMDG();
						}
						NJLELAOLJLP.ReadMessage(DLKHDPHKFON);
						break;
					case 48u:
						DMBPPHIMBPE = NJLELAOLJLP.ReadUInt32();
						break;
					case 58u:
						LPMGHNMKHEN.AddEntriesFrom(ref NJLELAOLJLP, ANALKPICNFN);
						break;
					case 66u:
						if (CNENAJGKAFI == null)
						{
							FCHJBJPJHMK = new HBINLECHPON();
						}
						NJLELAOLJLP.ReadMessage(FCHJBJPJHMK);
						break;
					case 74u:
						MJBPKAMGFGB.AddEntriesFrom(ref NJLELAOLJLP, PGDIENBEGAP);
						break;
					case 80u:
						KMJFHKHIHJC = (HPHAMMLJAOM)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LHCLHPAHAON FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.DLEKOMJHMGP != 0)
				{
					DLEKOMJHMGP = FAGMGGJEEDO.DLEKOMJHMGP;
				}
				if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
				{
					EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
				}
				if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
				{
					CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
				}
				if (FAGMGGJEEDO.IKHGGMNLBII != 0)
				{
					IKHGGMNLBII = FAGMGGJEEDO.IKHGGMNLBII;
				}
				if (FAGMGGJEEDO.AKMCAOAKOPC != null)
				{
					if (AKMCAOAKOPC == null)
					{
						DLKHDPHKFON = new CAEGLBFAMDG();
					}
					DLKHDPHKFON.MergeFrom(FAGMGGJEEDO.DLKHDPHKFON);
				}
				if (FAGMGGJEEDO.DMBPPHIMBPE != 0)
				{
					DMBPPHIMBPE = FAGMGGJEEDO.DMBPPHIMBPE;
				}
				LPMGHNMKHEN.Add(FAGMGGJEEDO.LPMGHNMKHEN);
				if (FAGMGGJEEDO.CNENAJGKAFI != null)
				{
					if (CNENAJGKAFI == null)
					{
						FCHJBJPJHMK = new HBINLECHPON();
					}
					FCHJBJPJHMK.MergeFrom(FAGMGGJEEDO.FCHJBJPJHMK);
				}
				MJBPKAMGFGB.Add(FAGMGGJEEDO.MJBPKAMGFGB);
				if (FAGMGGJEEDO.KMJFHKHIHJC != HPHAMMLJAOM.None)
				{
					KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LHCLHPAHAON(LHCLHPAHAON FAGMGGJEEDO)
				: this()
			{
				ILKIBLGFBHE = FAGMGGJEEDO.ILKIBLGFBHE;
				BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
				ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
				IFAKNLKPCGM = FAGMGGJEEDO.IFAKNLKPCGM;
				AKMCAOAKOPC = ((FAGMGGJEEDO.AKMCAOAKOPC != null) ? FAGMGGJEEDO.AKMCAOAKOPC.Clone() : null);
				JOCANAIANMO = FAGMGGJEEDO.JOCANAIANMO;
				LPMGHNMKHEN = FAGMGGJEEDO.LPMGHNMKHEN.Clone();
				CNENAJGKAFI = ((FAGMGGJEEDO.CNENAJGKAFI != null) ? FAGMGGJEEDO.CNENAJGKAFI.Clone() : null);
				MJBPKAMGFGB = FAGMGGJEEDO.MJBPKAMGFGB.Clone();
				OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LHCLHPAHAON Clone()
			{
				return new LHCLHPAHAON(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LHCLHPAHAON()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (DLEKOMJHMGP != 0)
				{
					num ^= DLEKOMJHMGP.GetHashCode();
				}
				if (EEKPIJAHOFK != 0L)
				{
					num ^= EEKPIJAHOFK.GetHashCode();
				}
				if (CBLHHMLLKCE != 0)
				{
					num ^= CBLHHMLLKCE.GetHashCode();
				}
				if (IKHGGMNLBII != 0)
				{
					num ^= IKHGGMNLBII.GetHashCode();
				}
				if (AKMCAOAKOPC != null)
				{
					num ^= DLKHDPHKFON.GetHashCode();
				}
				if (DMBPPHIMBPE != 0)
				{
					num ^= DMBPPHIMBPE.GetHashCode();
				}
				num ^= LPMGHNMKHEN.GetHashCode();
				if (CNENAJGKAFI != null)
				{
					num ^= FCHJBJPJHMK.GetHashCode();
				}
				num ^= GAAAMMNIKKL.GetHashCode();
				if (KMJFHKHIHJC != HPHAMMLJAOM.None)
				{
					num ^= KMJFHKHIHJC.GetHashCode();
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
				if (DLEKOMJHMGP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DLEKOMJHMGP);
				}
				if (EEKPIJAHOFK != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
				}
				if (CBLHHMLLKCE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
				}
				if (IKHGGMNLBII != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IKHGGMNLBII);
				}
				if (AKMCAOAKOPC != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(DLKHDPHKFON);
				}
				if (DMBPPHIMBPE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DMBPPHIMBPE);
				}
				num += LPMGHNMKHEN.CalculateSize(ANALKPICNFN);
				if (CNENAJGKAFI != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FCHJBJPJHMK);
				}
				num += MJBPKAMGFGB.CalculateSize(PGDIENBEGAP);
				if (KMJFHKHIHJC != HPHAMMLJAOM.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)KMJFHKHIHJC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class JALCAGNCCOC : IMessage<JALCAGNCCOC>, IMessage, IEquatable<JALCAGNCCOC>, IDeepCloneable<JALCAGNCCOC>, IBufferMessage
		{
			private static readonly MessageParser<JALCAGNCCOC> MMNJJHHIGGP = new MessageParser<JALCAGNCCOC>(() => new JALCAGNCCOC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JEGADOOBOKO = 1;

			private static readonly FieldCodec<LHCLHPAHAON> AIOIDNAHNAH = FieldCodec.ForMessage(10u, LHCLHPAHAON.IDHIIDONIOL);

			private readonly RepeatedField<LHCLHPAHAON> NIGDEKJCPHG = new RepeatedField<LHCLHPAHAON>();

			public const int KIOFDNGCKJC = 2;

			private uint PCIDMODDMFH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<JALCAGNCCOC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EPLKCCAFIED.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<LHCLHPAHAON> LKOLGBFGPFJ => NIGDEKJCPHG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MDKGIOCKMEP
			{
				get
				{
					return PCIDMODDMFH;
				}
				set
				{
					PCIDMODDMFH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= NIGDEKJCPHG.GetHashCode();
				if (MDKGIOCKMEP != 0)
				{
					num ^= MDKGIOCKMEP.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JALCAGNCCOC(JALCAGNCCOC FAGMGGJEEDO)
				: this()
			{
				NIGDEKJCPHG = FAGMGGJEEDO.NIGDEKJCPHG.Clone();
				PCIDMODDMFH = FAGMGGJEEDO.PCIDMODDMFH;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				NIGDEKJCPHG.WriteTo(ref PIDKCNDGKEF, AIOIDNAHNAH);
				if (MDKGIOCKMEP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(MDKGIOCKMEP);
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JALCAGNCCOC);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JALCAGNCCOC()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(JALCAGNCCOC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!NIGDEKJCPHG.Equals(FAGMGGJEEDO.NIGDEKJCPHG))
				{
					return false;
				}
				if (MDKGIOCKMEP != FAGMGGJEEDO.MDKGIOCKMEP)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(JALCAGNCCOC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					NIGDEKJCPHG.Add(FAGMGGJEEDO.NIGDEKJCPHG);
					if (FAGMGGJEEDO.MDKGIOCKMEP != 0)
					{
						MDKGIOCKMEP = FAGMGGJEEDO.MDKGIOCKMEP;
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
						NIGDEKJCPHG.AddEntriesFrom(ref NJLELAOLJLP, AIOIDNAHNAH);
						break;
					case 16u:
						MDKGIOCKMEP = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += NIGDEKJCPHG.CalculateSize(AIOIDNAHNAH);
				if (MDKGIOCKMEP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MDKGIOCKMEP);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JALCAGNCCOC Clone()
			{
				return new JALCAGNCCOC(this);
			}
		}

		public sealed class ODKJADNLCMC : IMessage<ODKJADNLCMC>, IMessage, IEquatable<ODKJADNLCMC>, IDeepCloneable<ODKJADNLCMC>, IBufferMessage
		{
			private static readonly MessageParser<ODKJADNLCMC> MMNJJHHIGGP = new MessageParser<ODKJADNLCMC>(() => new ODKJADNLCMC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CLEOAFJADOK = 1;

			private CAEGLBFAMDG DFOPHGADEOB;

			public const int FHMLJOBLGLG = 2;

			private uint IFAKNLKPCGM;

			public const int LJIFHCOKELN = 3;

			private uint JOCANAIANMO;

			public const int BGFGCOLMJCA = 4;

			private long LDMAIEMDPMH;

			public const int POPEBNOCKCN = 5;

			private int GKGOKMBBIAP;

			public const int NILBFHKGBLK = 6;

			private ELGGKNGILNE HFGEOEFMLDL;

			public const int KNPCNACILEO = 7;

			private uint PLHMGPMEDCO;

			public const int OHDLDDKACKN = 8;

			private HPHAMMLJAOM OHEKKFEFIIN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ODKJADNLCMC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EPLKCCAFIED.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CAEGLBFAMDG CEAEOEKNIKG
			{
				get
				{
					return DFOPHGADEOB;
				}
				set
				{
					DFOPHGADEOB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint IKHGGMNLBII
			{
				get
				{
					return IFAKNLKPCGM;
				}
				set
				{
					IFAKNLKPCGM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint DMBPPHIMBPE
			{
				get
				{
					return JOCANAIANMO;
				}
				set
				{
					JOCANAIANMO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long EINLJKCLLCC
			{
				get
				{
					return LDMAIEMDPMH;
				}
				set
				{
					LDMAIEMDPMH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int ENGLIKKKHOB
			{
				get
				{
					return GKGOKMBBIAP;
				}
				set
				{
					GKGOKMBBIAP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ELGGKNGILNE MJIPPCKIDHF
			{
				get
				{
					return HFGEOEFMLDL;
				}
				set
				{
					HFGEOEFMLDL = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint FIDDGHJPLPG
			{
				get
				{
					return PLHMGPMEDCO;
				}
				set
				{
					PLHMGPMEDCO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HPHAMMLJAOM KMJFHKHIHJC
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
			public ODKJADNLCMC(ODKJADNLCMC FAGMGGJEEDO)
				: this()
			{
				DFOPHGADEOB = ((FAGMGGJEEDO.DFOPHGADEOB != null) ? FAGMGGJEEDO.DFOPHGADEOB.Clone() : null);
				IFAKNLKPCGM = FAGMGGJEEDO.IFAKNLKPCGM;
				JOCANAIANMO = FAGMGGJEEDO.JOCANAIANMO;
				LDMAIEMDPMH = FAGMGGJEEDO.LDMAIEMDPMH;
				GKGOKMBBIAP = FAGMGGJEEDO.GKGOKMBBIAP;
				HFGEOEFMLDL = ((FAGMGGJEEDO.HFGEOEFMLDL != null) ? FAGMGGJEEDO.HFGEOEFMLDL.Clone() : null);
				PLHMGPMEDCO = FAGMGGJEEDO.PLHMGPMEDCO;
				OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(ODKJADNLCMC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(CEAEOEKNIKG, FAGMGGJEEDO.CEAEOEKNIKG))
				{
					return false;
				}
				if (IKHGGMNLBII != FAGMGGJEEDO.IKHGGMNLBII)
				{
					return false;
				}
				if (DMBPPHIMBPE != FAGMGGJEEDO.DMBPPHIMBPE)
				{
					return false;
				}
				if (EINLJKCLLCC != FAGMGGJEEDO.EINLJKCLLCC)
				{
					return false;
				}
				if (ENGLIKKKHOB != FAGMGGJEEDO.ENGLIKKKHOB)
				{
					return false;
				}
				if (!object.Equals(MJIPPCKIDHF, FAGMGGJEEDO.MJIPPCKIDHF))
				{
					return false;
				}
				if (FIDDGHJPLPG != FAGMGGJEEDO.FIDDGHJPLPG)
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ODKJADNLCMC);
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
						if (DFOPHGADEOB == null)
						{
							CEAEOEKNIKG = new CAEGLBFAMDG();
						}
						NJLELAOLJLP.ReadMessage(CEAEOEKNIKG);
						break;
					case 16u:
						IKHGGMNLBII = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						DMBPPHIMBPE = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						EINLJKCLLCC = NJLELAOLJLP.ReadInt64();
						break;
					case 40u:
						ENGLIKKKHOB = NJLELAOLJLP.ReadInt32();
						break;
					case 50u:
						if (HFGEOEFMLDL == null)
						{
							MJIPPCKIDHF = new ELGGKNGILNE();
						}
						NJLELAOLJLP.ReadMessage(MJIPPCKIDHF);
						break;
					case 56u:
						FIDDGHJPLPG = NJLELAOLJLP.ReadUInt32();
						break;
					case 64u:
						KMJFHKHIHJC = (HPHAMMLJAOM)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (DFOPHGADEOB != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(CEAEOEKNIKG);
				}
				if (IKHGGMNLBII != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(IKHGGMNLBII);
				}
				if (DMBPPHIMBPE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(DMBPPHIMBPE);
				}
				if (EINLJKCLLCC != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteInt64(EINLJKCLLCC);
				}
				if (ENGLIKKKHOB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteInt32(ENGLIKKKHOB);
				}
				if (HFGEOEFMLDL != null)
				{
					PIDKCNDGKEF.WriteRawTag(50);
					PIDKCNDGKEF.WriteMessage(MJIPPCKIDHF);
				}
				if (FIDDGHJPLPG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteUInt32(FIDDGHJPLPG);
				}
				if (KMJFHKHIHJC != HPHAMMLJAOM.None)
				{
					PIDKCNDGKEF.WriteRawTag(64);
					PIDKCNDGKEF.WriteEnum((int)KMJFHKHIHJC);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ODKJADNLCMC Clone()
			{
				return new ODKJADNLCMC(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (DFOPHGADEOB != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CEAEOEKNIKG);
				}
				if (IKHGGMNLBII != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IKHGGMNLBII);
				}
				if (DMBPPHIMBPE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DMBPPHIMBPE);
				}
				if (EINLJKCLLCC != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(EINLJKCLLCC);
				}
				if (ENGLIKKKHOB != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(ENGLIKKKHOB);
				}
				if (HFGEOEFMLDL != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(MJIPPCKIDHF);
				}
				if (FIDDGHJPLPG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FIDDGHJPLPG);
				}
				if (KMJFHKHIHJC != HPHAMMLJAOM.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)KMJFHKHIHJC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ODKJADNLCMC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.DFOPHGADEOB != null)
				{
					if (DFOPHGADEOB == null)
					{
						CEAEOEKNIKG = new CAEGLBFAMDG();
					}
					CEAEOEKNIKG.MergeFrom(FAGMGGJEEDO.CEAEOEKNIKG);
				}
				if (FAGMGGJEEDO.IKHGGMNLBII != 0)
				{
					IKHGGMNLBII = FAGMGGJEEDO.IKHGGMNLBII;
				}
				if (FAGMGGJEEDO.DMBPPHIMBPE != 0)
				{
					DMBPPHIMBPE = FAGMGGJEEDO.DMBPPHIMBPE;
				}
				if (FAGMGGJEEDO.EINLJKCLLCC != 0L)
				{
					EINLJKCLLCC = FAGMGGJEEDO.EINLJKCLLCC;
				}
				if (FAGMGGJEEDO.ENGLIKKKHOB != 0)
				{
					ENGLIKKKHOB = FAGMGGJEEDO.ENGLIKKKHOB;
				}
				if (FAGMGGJEEDO.HFGEOEFMLDL != null)
				{
					if (HFGEOEFMLDL == null)
					{
						MJIPPCKIDHF = new ELGGKNGILNE();
					}
					MJIPPCKIDHF.MergeFrom(FAGMGGJEEDO.MJIPPCKIDHF);
				}
				if (FAGMGGJEEDO.FIDDGHJPLPG != 0)
				{
					FIDDGHJPLPG = FAGMGGJEEDO.FIDDGHJPLPG;
				}
				if (FAGMGGJEEDO.KMJFHKHIHJC != HPHAMMLJAOM.None)
				{
					KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (DFOPHGADEOB != null)
				{
					num ^= CEAEOEKNIKG.GetHashCode();
				}
				if (IKHGGMNLBII != 0)
				{
					num ^= IKHGGMNLBII.GetHashCode();
				}
				if (DMBPPHIMBPE != 0)
				{
					num ^= DMBPPHIMBPE.GetHashCode();
				}
				if (EINLJKCLLCC != 0L)
				{
					num ^= EINLJKCLLCC.GetHashCode();
				}
				if (ENGLIKKKHOB != 0)
				{
					num ^= ENGLIKKKHOB.GetHashCode();
				}
				if (HFGEOEFMLDL != null)
				{
					num ^= MJIPPCKIDHF.GetHashCode();
				}
				if (FIDDGHJPLPG != 0)
				{
					num ^= FIDDGHJPLPG.GetHashCode();
				}
				if (KMJFHKHIHJC != HPHAMMLJAOM.None)
				{
					num ^= KMJFHKHIHJC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ODKJADNLCMC()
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

		public sealed class COOKIEJLIIL : IMessage<COOKIEJLIIL>, IMessage, IEquatable<COOKIEJLIIL>, IDeepCloneable<COOKIEJLIIL>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class JGPOKLENHOD
			{
				public sealed class IDMJFKFHHIH : IMessage<IDMJFKFHHIH>, IMessage, IEquatable<IDMJFKFHHIH>, IDeepCloneable<IDMJFKFHHIH>, IBufferMessage
				{
					private static readonly MessageParser<IDMJFKFHHIH> MMNJJHHIGGP = new MessageParser<IDMJFKFHHIH>(() => new IDMJFKFHHIH());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int LPDMKABEHLJ = 1;

					private uint PPEKMLDDNND;

					public const int MMJIGHEBBJM = 2;

					private uint GHLPFFMGECG;

					public const int CILIMEJFIJD = 3;

					private uint GLIELKLMPMO;

					public const int LDEDPMCNDGJ = 4;

					private uint CKOGDKBLCGM;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<IDMJFKFHHIH> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => COOKIEJLIIL.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public uint OMPKIALFHKL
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
					public uint LMDNLBCMGBO
					{
						get
						{
							return GHLPFFMGECG;
						}
						set
						{
							GHLPFFMGECG = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint EJINJNLEOFD
					{
						get
						{
							return GLIELKLMPMO;
						}
						set
						{
							GLIELKLMPMO = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint BEGGJMADLDC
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
								OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
								break;
							case 16u:
								LMDNLBCMGBO = NJLELAOLJLP.ReadUInt32();
								break;
							case 24u:
								EJINJNLEOFD = NJLELAOLJLP.ReadUInt32();
								break;
							case 32u:
								BEGGJMADLDC = NJLELAOLJLP.ReadUInt32();
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(IDMJFKFHHIH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
						{
							return false;
						}
						if (LMDNLBCMGBO != FAGMGGJEEDO.LMDNLBCMGBO)
						{
							return false;
						}
						if (EJINJNLEOFD != FAGMGGJEEDO.EJINJNLEOFD)
						{
							return false;
						}
						if (BEGGJMADLDC != FAGMGGJEEDO.BEGGJMADLDC)
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IDMJFKFHHIH(IDMJFKFHHIH FAGMGGJEEDO)
						: this()
					{
						PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
						GHLPFFMGECG = FAGMGGJEEDO.GHLPFFMGECG;
						GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO;
						CKOGDKBLCGM = FAGMGGJEEDO.CKOGDKBLCGM;
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int CalculateSize()
					{
						int num = 0;
						if (OMPKIALFHKL != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
						}
						if (LMDNLBCMGBO != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(LMDNLBCMGBO);
						}
						if (EJINJNLEOFD != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(EJINJNLEOFD);
						}
						if (BEGGJMADLDC != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(BEGGJMADLDC);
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
					public IDMJFKFHHIH()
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
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as IDMJFKFHHIH);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public IDMJFKFHHIH Clone()
					{
						return new IDMJFKFHHIH(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						if (OMPKIALFHKL != 0)
						{
							num ^= OMPKIALFHKL.GetHashCode();
						}
						if (LMDNLBCMGBO != 0)
						{
							num ^= LMDNLBCMGBO.GetHashCode();
						}
						if (EJINJNLEOFD != 0)
						{
							num ^= EJINJNLEOFD.GetHashCode();
						}
						if (BEGGJMADLDC != 0)
						{
							num ^= BEGGJMADLDC.GetHashCode();
						}
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(IDMJFKFHHIH FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.OMPKIALFHKL != 0)
							{
								OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
							}
							if (FAGMGGJEEDO.LMDNLBCMGBO != 0)
							{
								LMDNLBCMGBO = FAGMGGJEEDO.LMDNLBCMGBO;
							}
							if (FAGMGGJEEDO.EJINJNLEOFD != 0)
							{
								EJINJNLEOFD = FAGMGGJEEDO.EJINJNLEOFD;
							}
							if (FAGMGGJEEDO.BEGGJMADLDC != 0)
							{
								BEGGJMADLDC = FAGMGGJEEDO.BEGGJMADLDC;
							}
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (OMPKIALFHKL != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
						}
						if (LMDNLBCMGBO != 0)
						{
							PIDKCNDGKEF.WriteRawTag(16);
							PIDKCNDGKEF.WriteUInt32(LMDNLBCMGBO);
						}
						if (EJINJNLEOFD != 0)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteUInt32(EJINJNLEOFD);
						}
						if (BEGGJMADLDC != 0)
						{
							PIDKCNDGKEF.WriteRawTag(32);
							PIDKCNDGKEF.WriteUInt32(BEGGJMADLDC);
						}
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}
				}
			}

			private static readonly MessageParser<COOKIEJLIIL> MMNJJHHIGGP = new MessageParser<COOKIEJLIIL>(() => new COOKIEJLIIL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GNHDJFKFFBF = 1;

			private static readonly FieldCodec<JGPOKLENHOD.IDMJFKFHHIH> LCKNPBLHAFP = FieldCodec.ForMessage(10u, JGPOKLENHOD.IDMJFKFHHIH.IDHIIDONIOL);

			private readonly RepeatedField<JGPOKLENHOD.IDMJFKFHHIH> OGPECADBACO = new RepeatedField<JGPOKLENHOD.IDMJFKFHHIH>();

			public const int HLKIKAMPKOF = 2;

			private uint AAFOELHKFJI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<COOKIEJLIIL> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EPLKCCAFIED.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<JGPOKLENHOD.IDMJFKFHHIH> NJBFHPBJMMG => OGPECADBACO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint ODMCKCCDIFL
			{
				get
				{
					return AAFOELHKFJI;
				}
				set
				{
					AAFOELHKFJI = value;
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
						OGPECADBACO.AddEntriesFrom(ref NJLELAOLJLP, LCKNPBLHAFP);
						break;
					case 16u:
						ODMCKCCDIFL = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(COOKIEJLIIL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!OGPECADBACO.Equals(FAGMGGJEEDO.OGPECADBACO))
				{
					return false;
				}
				if (ODMCKCCDIFL != FAGMGGJEEDO.ODMCKCCDIFL)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				OGPECADBACO.WriteTo(ref PIDKCNDGKEF, LCKNPBLHAFP);
				if (ODMCKCCDIFL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(ODMCKCCDIFL);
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
				num += OGPECADBACO.CalculateSize(LCKNPBLHAFP);
				if (ODMCKCCDIFL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ODMCKCCDIFL);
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
			public COOKIEJLIIL()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as COOKIEJLIIL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(COOKIEJLIIL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					OGPECADBACO.Add(FAGMGGJEEDO.OGPECADBACO);
					if (FAGMGGJEEDO.ODMCKCCDIFL != 0)
					{
						ODMCKCCDIFL = FAGMGGJEEDO.ODMCKCCDIFL;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= OGPECADBACO.GetHashCode();
				if (ODMCKCCDIFL != 0)
				{
					num ^= ODMCKCCDIFL.GetHashCode();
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
			public COOKIEJLIIL Clone()
			{
				return new COOKIEJLIIL(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public COOKIEJLIIL(COOKIEJLIIL FAGMGGJEEDO)
				: this()
			{
				OGPECADBACO = FAGMGGJEEDO.OGPECADBACO.Clone();
				AAFOELHKFJI = FAGMGGJEEDO.AAFOELHKFJI;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class CLKMKFDIKEE : IMessage<CLKMKFDIKEE>, IMessage, IEquatable<CLKMKFDIKEE>, IDeepCloneable<CLKMKFDIKEE>, IBufferMessage
		{
			private static readonly MessageParser<CLKMKFDIKEE> MMNJJHHIGGP = new MessageParser<CLKMKFDIKEE>(() => new CLKMKFDIKEE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PBFGKAAKOLI = 1;

			private uint HBAEOJENLPC;

			public const int CGCKEGNFBNM = 2;

			private static readonly FieldCodec<uint> FFGKKABBBHK = FieldCodec.ForUInt32(18u);

			private readonly RepeatedField<uint> NCLOPEGEFLM = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<CLKMKFDIKEE> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => EPLKCCAFIED.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NEACIIMIIHF
			{
				get
				{
					return HBAEOJENLPC;
				}
				set
				{
					HBAEOJENLPC = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> FCKMDKNFCEK => NCLOPEGEFLM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CLKMKFDIKEE Clone()
			{
				return new CLKMKFDIKEE(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NEACIIMIIHF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(NEACIIMIIHF);
				}
				NCLOPEGEFLM.WriteTo(ref PIDKCNDGKEF, FFGKKABBBHK);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(CLKMKFDIKEE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NEACIIMIIHF != FAGMGGJEEDO.NEACIIMIIHF)
				{
					return false;
				}
				if (!NCLOPEGEFLM.Equals(FAGMGGJEEDO.NCLOPEGEFLM))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CLKMKFDIKEE(CLKMKFDIKEE FAGMGGJEEDO)
				: this()
			{
				HBAEOJENLPC = FAGMGGJEEDO.HBAEOJENLPC;
				NCLOPEGEFLM = FAGMGGJEEDO.NCLOPEGEFLM.Clone();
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (NEACIIMIIHF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NEACIIMIIHF);
				}
				num += NCLOPEGEFLM.CalculateSize(FFGKKABBBHK);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CLKMKFDIKEE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NEACIIMIIHF != 0)
					{
						NEACIIMIIHF = FAGMGGJEEDO.NEACIIMIIHF;
					}
					NCLOPEGEFLM.Add(FAGMGGJEEDO.NCLOPEGEFLM);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CLKMKFDIKEE);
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
						NEACIIMIIHF = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
					case 18u:
						NCLOPEGEFLM.AddEntriesFrom(ref NJLELAOLJLP, FFGKKABBBHK);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (NEACIIMIIHF != 0)
				{
					num ^= NEACIIMIIHF.GetHashCode();
				}
				num ^= NCLOPEGEFLM.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CLKMKFDIKEE()
			{
			}
		}

		public sealed class MBACGIMJANO : IMessage<MBACGIMJANO>, IMessage, IEquatable<MBACGIMJANO>, IDeepCloneable<MBACGIMJANO>, IBufferMessage
		{
			private static readonly MessageParser<MBACGIMJANO> MMNJJHHIGGP = new MessageParser<MBACGIMJANO>(() => new MBACGIMJANO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PBFGKAAKOLI = 1;

			private uint HBAEOJENLPC;

			public const int FDKHLMIMDFN = 2;

			private ulong KNMOEHPGIFE;

			public const int OICKJOIAMBE = 3;

			private bool EIFCPPGIHFM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<MBACGIMJANO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EPLKCCAFIED.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NEACIIMIIHF
			{
				get
				{
					return HBAEOJENLPC;
				}
				set
				{
					HBAEOJENLPC = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong NIGNAOPNOIE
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
			public bool HFLDFEGMKFG
			{
				get
				{
					return EIFCPPGIHFM;
				}
				set
				{
					EIFCPPGIHFM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MBACGIMJANO()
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
			public bool Equals(MBACGIMJANO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NEACIIMIIHF != FAGMGGJEEDO.NEACIIMIIHF)
				{
					return false;
				}
				if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
				{
					return false;
				}
				if (HFLDFEGMKFG != FAGMGGJEEDO.HFLDFEGMKFG)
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
				if (NEACIIMIIHF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NEACIIMIIHF);
				}
				if (NIGNAOPNOIE != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(NIGNAOPNOIE);
				}
				if (HFLDFEGMKFG)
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
			public MBACGIMJANO(MBACGIMJANO FAGMGGJEEDO)
				: this()
			{
				HBAEOJENLPC = FAGMGGJEEDO.HBAEOJENLPC;
				KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
				EIFCPPGIHFM = FAGMGGJEEDO.EIFCPPGIHFM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (NEACIIMIIHF != 0)
				{
					num ^= NEACIIMIIHF.GetHashCode();
				}
				if (NIGNAOPNOIE != 0L)
				{
					num ^= NIGNAOPNOIE.GetHashCode();
				}
				if (HFLDFEGMKFG)
				{
					num ^= HFLDFEGMKFG.GetHashCode();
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
				if (NEACIIMIIHF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(NEACIIMIIHF);
				}
				if (NIGNAOPNOIE != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt64(NIGNAOPNOIE);
				}
				if (HFLDFEGMKFG)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteBool(HFLDFEGMKFG);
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MBACGIMJANO);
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
						NEACIIMIIHF = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						NIGNAOPNOIE = NJLELAOLJLP.ReadUInt64();
						break;
					case 24u:
						HFLDFEGMKFG = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MBACGIMJANO Clone()
			{
				return new MBACGIMJANO(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MBACGIMJANO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NEACIIMIIHF != 0)
					{
						NEACIIMIIHF = FAGMGGJEEDO.NEACIIMIIHF;
					}
					if (FAGMGGJEEDO.NIGNAOPNOIE != 0L)
					{
						NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
					}
					if (FAGMGGJEEDO.HFLDFEGMKFG)
					{
						HFLDFEGMKFG = FAGMGGJEEDO.HFLDFEGMKFG;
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
		}
	}

	private static readonly MessageParser<EPLKCCAFIED> MMNJJHHIGGP = new MessageParser<EPLKCCAFIED>(() => new EPLKCCAFIED());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CNFMCPKGINF = 1;

	private uint OBIJAFOEILH;

	public const int GEKIDKDCIPL = 2;

	private PECCMABEDCK.JALCAGNCCOC EOALFNAECLJ;

	public const int DODEFEOEEOF = 3;

	private static readonly FieldCodec<PECCMABEDCK.ODKJADNLCMC> CMKOBPFLPFG = FieldCodec.ForMessage(26u, PECCMABEDCK.ODKJADNLCMC.IDHIIDONIOL);

	private readonly RepeatedField<PECCMABEDCK.ODKJADNLCMC> FPPDPKOMIMA = new RepeatedField<PECCMABEDCK.ODKJADNLCMC>();

	public const int AGDNFJAPFMP = 4;

	private static readonly FieldCodec<PECCMABEDCK.ODKJADNLCMC> PPOIOCEKGHE = FieldCodec.ForMessage(34u, PECCMABEDCK.ODKJADNLCMC.IDHIIDONIOL);

	private readonly RepeatedField<PECCMABEDCK.ODKJADNLCMC> LHIICAMCDOL = new RepeatedField<PECCMABEDCK.ODKJADNLCMC>();

	public const int MGAHKLBPMPB = 5;

	private static readonly MapField<uint, bool>.Codec EOHCFHOLLMF = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 42u);

	private readonly MapField<uint, bool> ODMNGMMFIHH = new MapField<uint, bool>();

	public const int JPPNLIMCGAB = 6;

	private PECCMABEDCK.COOKIEJLIIL CCJKGMKDGDN;

	public const int LBIINAGLJJC = 7;

	private bool PJCBNLJBAAL;

	public const int JMEMKKKFDEH = 8;

	private bool EOFODPJAFJO;

	public const int JGEKIOKNCBG = 9;

	private ulong LGEEIPENMEO;

	public const int IDDEGDCOFFN = 10;

	private uint HOJJGBOBFLK;

	public const int KKGFLNIJGGE = 11;

	private static readonly FieldCodec<PECCMABEDCK.MBACGIMJANO> KOOBFOADPPF = FieldCodec.ForMessage(90u, PECCMABEDCK.MBACGIMJANO.IDHIIDONIOL);

	private readonly RepeatedField<PECCMABEDCK.MBACGIMJANO> LAAEFECHLGC = new RepeatedField<PECCMABEDCK.MBACGIMJANO>();

	public const int GIDHABEPBAO = 12;

	private PECCMABEDCK.CLKMKFDIKEE NCCNPKHNNBD;

	public const int OJJOBGIKKJE = 13;

	private bool CLCMONJAKKO;

	public const int BOJONOCNJGD = 14;

	private uint MDJAHEPGNCL;

	public const int ODGPHHMHGED = 15;

	private uint IGJOJOPNLIO;

	public const int EDONLAJMMPA = 16;

	private uint NLLFNKBHKMI;

	public const int PJEEMFLHFGD = 17;

	private uint APJAODKKPDJ;

	public const int BLPDKHINBDE = 18;

	private uint PMGPMJFDPDD;

	public const int CFIKHIBCKCI = 19;

	private uint LOJNGGLGEEC;

	public const int ABKIHPMKFDG = 20;

	private static readonly FieldCodec<uint> KNLJBANANPE = FieldCodec.ForUInt32(162u);

	private readonly RepeatedField<uint> BINIAADHLEN = new RepeatedField<uint>();

	public const int BILPLIGOIGC = 21;

	private static readonly FieldCodec<uint> JIDNPHLBOLL = FieldCodec.ForUInt32(170u);

	private readonly RepeatedField<uint> LPJGOOKGNMB = new RepeatedField<uint>();

	public const int HPGLEJGKDPF = 22;

	private uint IGKBDIOIJOA;

	public const int LLOPJCEJPNM = 23;

	private uint EOJGMACHCOI;

	public const int GEJLMMJLDEJ = 24;

	private uint DAEFHDMDKHN;

	public const int LLLBCMKHHNC = 25;

	private bool OIJCLMKKCLK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EPLKCCAFIED> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NEPCGPHBDFO
	{
		get
		{
			return OBIJAFOEILH;
		}
		set
		{
			OBIJAFOEILH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PECCMABEDCK.JALCAGNCCOC IFFPPDILBLP
	{
		get
		{
			return EOALFNAECLJ;
		}
		set
		{
			EOALFNAECLJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<PECCMABEDCK.ODKJADNLCMC> GOKLDMPOMDC => FPPDPKOMIMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PECCMABEDCK.ODKJADNLCMC> MOJGBCEGMKF => LHIICAMCDOL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> MEBAGDGHGKK => ODMNGMMFIHH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PECCMABEDCK.COOKIEJLIIL GFAENDNCDOF
	{
		get
		{
			return CCJKGMKDGDN;
		}
		set
		{
			CCJKGMKDGDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FGGNOPJMGKE
	{
		get
		{
			return PJCBNLJBAAL;
		}
		set
		{
			PJCBNLJBAAL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KMALKBNLKLD
	{
		get
		{
			return EOFODPJAFJO;
		}
		set
		{
			EOFODPJAFJO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong PEGEBGFKGMD
	{
		get
		{
			return LGEEIPENMEO;
		}
		set
		{
			LGEEIPENMEO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HHHMMPLEONJ
	{
		get
		{
			return HOJJGBOBFLK;
		}
		set
		{
			HOJJGBOBFLK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<PECCMABEDCK.MBACGIMJANO> DKNIMILLAPN => LAAEFECHLGC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PECCMABEDCK.CLKMKFDIKEE FCEBBKOLIBN
	{
		get
		{
			return NCCNPKHNNBD;
		}
		set
		{
			NCCNPKHNNBD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool JFBHMNNLOKN
	{
		get
		{
			return CLCMONJAKKO;
		}
		set
		{
			CLCMONJAKKO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OFIAAJBPAPB
	{
		get
		{
			return MDJAHEPGNCL;
		}
		set
		{
			MDJAHEPGNCL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GEIJEIOIFFP
	{
		get
		{
			return IGJOJOPNLIO;
		}
		set
		{
			IGJOJOPNLIO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MMPKNMNBCLE
	{
		get
		{
			return NLLFNKBHKMI;
		}
		set
		{
			NLLFNKBHKMI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LOBMLDHFLBC
	{
		get
		{
			return APJAODKKPDJ;
		}
		set
		{
			APJAODKKPDJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ONOCHEDMPID
	{
		get
		{
			return PMGPMJFDPDD;
		}
		set
		{
			PMGPMJFDPDD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NAEJIDJEDKH
	{
		get
		{
			return LOJNGGLGEEC;
		}
		set
		{
			LOJNGGLGEEC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BFFENEPBNNE => BINIAADHLEN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JEAECAKHLMK => LPJGOOKGNMB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AIKALDIBNPA
	{
		get
		{
			return IGKBDIOIJOA;
		}
		set
		{
			IGKBDIOIJOA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DIMGMGCFGEG
	{
		get
		{
			return EOJGMACHCOI;
		}
		set
		{
			EOJGMACHCOI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CMKBPOOGJHN
	{
		get
		{
			return DAEFHDMDKHN;
		}
		set
		{
			DAEFHDMDKHN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KHEHGCDHDDN
	{
		get
		{
			return OIJCLMKKCLK;
		}
		set
		{
			OIJCLMKKCLK = value;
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
	public EPLKCCAFIED Clone()
	{
		return new EPLKCCAFIED(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPLKCCAFIED(EPLKCCAFIED FAGMGGJEEDO)
		: this()
	{
		OBIJAFOEILH = FAGMGGJEEDO.OBIJAFOEILH;
		EOALFNAECLJ = ((FAGMGGJEEDO.EOALFNAECLJ != null) ? FAGMGGJEEDO.EOALFNAECLJ.Clone() : null);
		FPPDPKOMIMA = FAGMGGJEEDO.FPPDPKOMIMA.Clone();
		LHIICAMCDOL = FAGMGGJEEDO.LHIICAMCDOL.Clone();
		ODMNGMMFIHH = FAGMGGJEEDO.ODMNGMMFIHH.Clone();
		CCJKGMKDGDN = ((FAGMGGJEEDO.CCJKGMKDGDN != null) ? FAGMGGJEEDO.CCJKGMKDGDN.Clone() : null);
		PJCBNLJBAAL = FAGMGGJEEDO.PJCBNLJBAAL;
		EOFODPJAFJO = FAGMGGJEEDO.EOFODPJAFJO;
		LGEEIPENMEO = FAGMGGJEEDO.LGEEIPENMEO;
		HOJJGBOBFLK = FAGMGGJEEDO.HOJJGBOBFLK;
		LAAEFECHLGC = FAGMGGJEEDO.LAAEFECHLGC.Clone();
		NCCNPKHNNBD = ((FAGMGGJEEDO.NCCNPKHNNBD != null) ? FAGMGGJEEDO.NCCNPKHNNBD.Clone() : null);
		CLCMONJAKKO = FAGMGGJEEDO.CLCMONJAKKO;
		MDJAHEPGNCL = FAGMGGJEEDO.MDJAHEPGNCL;
		IGJOJOPNLIO = FAGMGGJEEDO.IGJOJOPNLIO;
		NLLFNKBHKMI = FAGMGGJEEDO.NLLFNKBHKMI;
		APJAODKKPDJ = FAGMGGJEEDO.APJAODKKPDJ;
		PMGPMJFDPDD = FAGMGGJEEDO.PMGPMJFDPDD;
		LOJNGGLGEEC = FAGMGGJEEDO.LOJNGGLGEEC;
		BINIAADHLEN = FAGMGGJEEDO.BINIAADHLEN.Clone();
		LPJGOOKGNMB = FAGMGGJEEDO.LPJGOOKGNMB.Clone();
		IGKBDIOIJOA = FAGMGGJEEDO.IGKBDIOIJOA;
		EOJGMACHCOI = FAGMGGJEEDO.EOJGMACHCOI;
		DAEFHDMDKHN = FAGMGGJEEDO.DAEFHDMDKHN;
		OIJCLMKKCLK = FAGMGGJEEDO.OIJCLMKKCLK;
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
		if (NEPCGPHBDFO != 0)
		{
			num ^= NEPCGPHBDFO.GetHashCode();
		}
		if (EOALFNAECLJ != null)
		{
			num ^= IFFPPDILBLP.GetHashCode();
		}
		num ^= FPPDPKOMIMA.GetHashCode();
		num ^= LHIICAMCDOL.GetHashCode();
		num ^= MEBAGDGHGKK.GetHashCode();
		if (CCJKGMKDGDN != null)
		{
			num ^= GFAENDNCDOF.GetHashCode();
		}
		if (FGGNOPJMGKE)
		{
			num ^= FGGNOPJMGKE.GetHashCode();
		}
		if (KMALKBNLKLD)
		{
			num ^= KMALKBNLKLD.GetHashCode();
		}
		if (PEGEBGFKGMD != 0L)
		{
			num ^= PEGEBGFKGMD.GetHashCode();
		}
		if (HHHMMPLEONJ != 0)
		{
			num ^= HHHMMPLEONJ.GetHashCode();
		}
		num ^= LAAEFECHLGC.GetHashCode();
		if (NCCNPKHNNBD != null)
		{
			num ^= FCEBBKOLIBN.GetHashCode();
		}
		if (JFBHMNNLOKN)
		{
			num ^= JFBHMNNLOKN.GetHashCode();
		}
		if (OFIAAJBPAPB != 0)
		{
			num ^= OFIAAJBPAPB.GetHashCode();
		}
		if (GEIJEIOIFFP != 0)
		{
			num ^= GEIJEIOIFFP.GetHashCode();
		}
		if (MMPKNMNBCLE != 0)
		{
			num ^= MMPKNMNBCLE.GetHashCode();
		}
		if (LOBMLDHFLBC != 0)
		{
			num ^= LOBMLDHFLBC.GetHashCode();
		}
		if (ONOCHEDMPID != 0)
		{
			num ^= ONOCHEDMPID.GetHashCode();
		}
		if (NAEJIDJEDKH != 0)
		{
			num ^= NAEJIDJEDKH.GetHashCode();
		}
		num ^= BINIAADHLEN.GetHashCode();
		num ^= LPJGOOKGNMB.GetHashCode();
		if (AIKALDIBNPA != 0)
		{
			num ^= AIKALDIBNPA.GetHashCode();
		}
		if (DIMGMGCFGEG != 0)
		{
			num ^= DIMGMGCFGEG.GetHashCode();
		}
		if (CMKBPOOGJHN != 0)
		{
			num ^= CMKBPOOGJHN.GetHashCode();
		}
		if (KHEHGCDHDDN)
		{
			num ^= KHEHGCDHDDN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EPLKCCAFIED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEPCGPHBDFO != FAGMGGJEEDO.NEPCGPHBDFO)
		{
			return false;
		}
		if (!object.Equals(IFFPPDILBLP, FAGMGGJEEDO.IFFPPDILBLP))
		{
			return false;
		}
		if (!FPPDPKOMIMA.Equals(FAGMGGJEEDO.FPPDPKOMIMA))
		{
			return false;
		}
		if (!LHIICAMCDOL.Equals(FAGMGGJEEDO.LHIICAMCDOL))
		{
			return false;
		}
		if (!MEBAGDGHGKK.Equals(FAGMGGJEEDO.MEBAGDGHGKK))
		{
			return false;
		}
		if (!object.Equals(GFAENDNCDOF, FAGMGGJEEDO.GFAENDNCDOF))
		{
			return false;
		}
		if (FGGNOPJMGKE != FAGMGGJEEDO.FGGNOPJMGKE)
		{
			return false;
		}
		if (KMALKBNLKLD != FAGMGGJEEDO.KMALKBNLKLD)
		{
			return false;
		}
		if (PEGEBGFKGMD != FAGMGGJEEDO.PEGEBGFKGMD)
		{
			return false;
		}
		if (HHHMMPLEONJ != FAGMGGJEEDO.HHHMMPLEONJ)
		{
			return false;
		}
		if (!LAAEFECHLGC.Equals(FAGMGGJEEDO.LAAEFECHLGC))
		{
			return false;
		}
		if (!object.Equals(FCEBBKOLIBN, FAGMGGJEEDO.FCEBBKOLIBN))
		{
			return false;
		}
		if (JFBHMNNLOKN != FAGMGGJEEDO.JFBHMNNLOKN)
		{
			return false;
		}
		if (OFIAAJBPAPB != FAGMGGJEEDO.OFIAAJBPAPB)
		{
			return false;
		}
		if (GEIJEIOIFFP != FAGMGGJEEDO.GEIJEIOIFFP)
		{
			return false;
		}
		if (MMPKNMNBCLE != FAGMGGJEEDO.MMPKNMNBCLE)
		{
			return false;
		}
		if (LOBMLDHFLBC != FAGMGGJEEDO.LOBMLDHFLBC)
		{
			return false;
		}
		if (ONOCHEDMPID != FAGMGGJEEDO.ONOCHEDMPID)
		{
			return false;
		}
		if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
		{
			return false;
		}
		if (!BINIAADHLEN.Equals(FAGMGGJEEDO.BINIAADHLEN))
		{
			return false;
		}
		if (!LPJGOOKGNMB.Equals(FAGMGGJEEDO.LPJGOOKGNMB))
		{
			return false;
		}
		if (AIKALDIBNPA != FAGMGGJEEDO.AIKALDIBNPA)
		{
			return false;
		}
		if (DIMGMGCFGEG != FAGMGGJEEDO.DIMGMGCFGEG)
		{
			return false;
		}
		if (CMKBPOOGJHN != FAGMGGJEEDO.CMKBPOOGJHN)
		{
			return false;
		}
		if (KHEHGCDHDDN != FAGMGGJEEDO.KHEHGCDHDDN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EPLKCCAFIED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NEPCGPHBDFO != 0)
		{
			NEPCGPHBDFO = FAGMGGJEEDO.NEPCGPHBDFO;
		}
		if (FAGMGGJEEDO.EOALFNAECLJ != null)
		{
			if (EOALFNAECLJ == null)
			{
				IFFPPDILBLP = new PECCMABEDCK.JALCAGNCCOC();
			}
			IFFPPDILBLP.MergeFrom(FAGMGGJEEDO.IFFPPDILBLP);
		}
		FPPDPKOMIMA.Add(FAGMGGJEEDO.FPPDPKOMIMA);
		LHIICAMCDOL.Add(FAGMGGJEEDO.LHIICAMCDOL);
		ODMNGMMFIHH.Add(FAGMGGJEEDO.ODMNGMMFIHH);
		if (FAGMGGJEEDO.CCJKGMKDGDN != null)
		{
			if (CCJKGMKDGDN == null)
			{
				GFAENDNCDOF = new PECCMABEDCK.COOKIEJLIIL();
			}
			GFAENDNCDOF.MergeFrom(FAGMGGJEEDO.GFAENDNCDOF);
		}
		if (FAGMGGJEEDO.FGGNOPJMGKE)
		{
			FGGNOPJMGKE = FAGMGGJEEDO.FGGNOPJMGKE;
		}
		if (FAGMGGJEEDO.KMALKBNLKLD)
		{
			KMALKBNLKLD = FAGMGGJEEDO.KMALKBNLKLD;
		}
		if (FAGMGGJEEDO.PEGEBGFKGMD != 0L)
		{
			PEGEBGFKGMD = FAGMGGJEEDO.PEGEBGFKGMD;
		}
		if (FAGMGGJEEDO.HHHMMPLEONJ != 0)
		{
			HHHMMPLEONJ = FAGMGGJEEDO.HHHMMPLEONJ;
		}
		LAAEFECHLGC.Add(FAGMGGJEEDO.LAAEFECHLGC);
		if (FAGMGGJEEDO.NCCNPKHNNBD != null)
		{
			if (NCCNPKHNNBD == null)
			{
				FCEBBKOLIBN = new PECCMABEDCK.CLKMKFDIKEE();
			}
			FCEBBKOLIBN.MergeFrom(FAGMGGJEEDO.FCEBBKOLIBN);
		}
		if (FAGMGGJEEDO.JFBHMNNLOKN)
		{
			JFBHMNNLOKN = FAGMGGJEEDO.JFBHMNNLOKN;
		}
		if (FAGMGGJEEDO.OFIAAJBPAPB != 0)
		{
			OFIAAJBPAPB = FAGMGGJEEDO.OFIAAJBPAPB;
		}
		if (FAGMGGJEEDO.GEIJEIOIFFP != 0)
		{
			GEIJEIOIFFP = FAGMGGJEEDO.GEIJEIOIFFP;
		}
		if (FAGMGGJEEDO.MMPKNMNBCLE != 0)
		{
			MMPKNMNBCLE = FAGMGGJEEDO.MMPKNMNBCLE;
		}
		if (FAGMGGJEEDO.LOBMLDHFLBC != 0)
		{
			LOBMLDHFLBC = FAGMGGJEEDO.LOBMLDHFLBC;
		}
		if (FAGMGGJEEDO.ONOCHEDMPID != 0)
		{
			ONOCHEDMPID = FAGMGGJEEDO.ONOCHEDMPID;
		}
		if (FAGMGGJEEDO.NAEJIDJEDKH != 0)
		{
			NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
		}
		BINIAADHLEN.Add(FAGMGGJEEDO.BINIAADHLEN);
		LPJGOOKGNMB.Add(FAGMGGJEEDO.LPJGOOKGNMB);
		if (FAGMGGJEEDO.AIKALDIBNPA != 0)
		{
			AIKALDIBNPA = FAGMGGJEEDO.AIKALDIBNPA;
		}
		if (FAGMGGJEEDO.DIMGMGCFGEG != 0)
		{
			DIMGMGCFGEG = FAGMGGJEEDO.DIMGMGCFGEG;
		}
		if (FAGMGGJEEDO.CMKBPOOGJHN != 0)
		{
			CMKBPOOGJHN = FAGMGGJEEDO.CMKBPOOGJHN;
		}
		if (FAGMGGJEEDO.KHEHGCDHDDN)
		{
			KHEHGCDHDDN = FAGMGGJEEDO.KHEHGCDHDDN;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEPCGPHBDFO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEPCGPHBDFO);
		}
		if (EOALFNAECLJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(IFFPPDILBLP);
		}
		FPPDPKOMIMA.WriteTo(ref PIDKCNDGKEF, CMKOBPFLPFG);
		LHIICAMCDOL.WriteTo(ref PIDKCNDGKEF, PPOIOCEKGHE);
		ODMNGMMFIHH.WriteTo(ref PIDKCNDGKEF, EOHCFHOLLMF);
		if (CCJKGMKDGDN != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(GFAENDNCDOF);
		}
		if (FGGNOPJMGKE)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(FGGNOPJMGKE);
		}
		if (KMALKBNLKLD)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(KMALKBNLKLD);
		}
		if (PEGEBGFKGMD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt64(PEGEBGFKGMD);
		}
		if (HHHMMPLEONJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(HHHMMPLEONJ);
		}
		LAAEFECHLGC.WriteTo(ref PIDKCNDGKEF, KOOBFOADPPF);
		if (NCCNPKHNNBD != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(FCEBBKOLIBN);
		}
		if (JFBHMNNLOKN)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteBool(JFBHMNNLOKN);
		}
		if (OFIAAJBPAPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(OFIAAJBPAPB);
		}
		if (GEIJEIOIFFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(GEIJEIOIFFP);
		}
		if (MMPKNMNBCLE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(MMPKNMNBCLE);
		}
		if (LOBMLDHFLBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(LOBMLDHFLBC);
		}
		if (ONOCHEDMPID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(ONOCHEDMPID);
		}
		if (NAEJIDJEDKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(NAEJIDJEDKH);
		}
		BINIAADHLEN.WriteTo(ref PIDKCNDGKEF, KNLJBANANPE);
		LPJGOOKGNMB.WriteTo(ref PIDKCNDGKEF, JIDNPHLBOLL);
		if (AIKALDIBNPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(AIKALDIBNPA);
		}
		if (DIMGMGCFGEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteUInt32(DIMGMGCFGEG);
		}
		if (CMKBPOOGJHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(CMKBPOOGJHN);
		}
		if (KHEHGCDHDDN)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteBool(KHEHGCDHDDN);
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
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPLKCCAFIED);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NEPCGPHBDFO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEPCGPHBDFO);
		}
		if (EOALFNAECLJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IFFPPDILBLP);
		}
		num += FPPDPKOMIMA.CalculateSize(CMKOBPFLPFG);
		num += LHIICAMCDOL.CalculateSize(PPOIOCEKGHE);
		num += ODMNGMMFIHH.CalculateSize(EOHCFHOLLMF);
		if (CCJKGMKDGDN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GFAENDNCDOF);
		}
		if (FGGNOPJMGKE)
		{
			num += 2;
		}
		if (KMALKBNLKLD)
		{
			num += 2;
		}
		if (PEGEBGFKGMD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(PEGEBGFKGMD);
		}
		if (HHHMMPLEONJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHHMMPLEONJ);
		}
		num += LAAEFECHLGC.CalculateSize(KOOBFOADPPF);
		if (NCCNPKHNNBD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FCEBBKOLIBN);
		}
		if (JFBHMNNLOKN)
		{
			num += 2;
		}
		if (OFIAAJBPAPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFIAAJBPAPB);
		}
		if (GEIJEIOIFFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEIJEIOIFFP);
		}
		if (MMPKNMNBCLE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MMPKNMNBCLE);
		}
		if (LOBMLDHFLBC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LOBMLDHFLBC);
		}
		if (ONOCHEDMPID != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(ONOCHEDMPID);
		}
		if (NAEJIDJEDKH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NAEJIDJEDKH);
		}
		num += BINIAADHLEN.CalculateSize(KNLJBANANPE);
		num += LPJGOOKGNMB.CalculateSize(JIDNPHLBOLL);
		if (AIKALDIBNPA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AIKALDIBNPA);
		}
		if (DIMGMGCFGEG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(DIMGMGCFGEG);
		}
		if (CMKBPOOGJHN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CMKBPOOGJHN);
		}
		if (KHEHGCDHDDN)
		{
			num += 3;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPLKCCAFIED()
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
				NEPCGPHBDFO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (EOALFNAECLJ == null)
				{
					IFFPPDILBLP = new PECCMABEDCK.JALCAGNCCOC();
				}
				NJLELAOLJLP.ReadMessage(IFFPPDILBLP);
				break;
			case 26u:
				FPPDPKOMIMA.AddEntriesFrom(ref NJLELAOLJLP, CMKOBPFLPFG);
				break;
			case 34u:
				LHIICAMCDOL.AddEntriesFrom(ref NJLELAOLJLP, PPOIOCEKGHE);
				break;
			case 42u:
				ODMNGMMFIHH.AddEntriesFrom(ref NJLELAOLJLP, EOHCFHOLLMF);
				break;
			case 50u:
				if (CCJKGMKDGDN == null)
				{
					GFAENDNCDOF = new PECCMABEDCK.COOKIEJLIIL();
				}
				NJLELAOLJLP.ReadMessage(GFAENDNCDOF);
				break;
			case 56u:
				FGGNOPJMGKE = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				KMALKBNLKLD = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				PEGEBGFKGMD = NJLELAOLJLP.ReadUInt64();
				break;
			case 80u:
				HHHMMPLEONJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				LAAEFECHLGC.AddEntriesFrom(ref NJLELAOLJLP, KOOBFOADPPF);
				break;
			case 98u:
				if (NCCNPKHNNBD == null)
				{
					FCEBBKOLIBN = new PECCMABEDCK.CLKMKFDIKEE();
				}
				NJLELAOLJLP.ReadMessage(FCEBBKOLIBN);
				break;
			case 104u:
				JFBHMNNLOKN = NJLELAOLJLP.ReadBool();
				break;
			case 112u:
				OFIAAJBPAPB = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				GEIJEIOIFFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				MMPKNMNBCLE = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				LOBMLDHFLBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				ONOCHEDMPID = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				NAEJIDJEDKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
			case 162u:
				BINIAADHLEN.AddEntriesFrom(ref NJLELAOLJLP, KNLJBANANPE);
				break;
			case 168u:
			case 170u:
				LPJGOOKGNMB.AddEntriesFrom(ref NJLELAOLJLP, JIDNPHLBOLL);
				break;
			case 176u:
				AIKALDIBNPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
				DIMGMGCFGEG = NJLELAOLJLP.ReadUInt32();
				break;
			case 192u:
				CMKBPOOGJHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 200u:
				KHEHGCDHDDN = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}
}
