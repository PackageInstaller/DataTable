using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FGFLEDHECKJ : IMessage<FGFLEDHECKJ>, IMessage, IEquatable<FGFLEDHECKJ>, IDeepCloneable<FGFLEDHECKJ>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class ODMAOMAFBGC
	{
		public enum GEKDNJKMBAD
		{
			[OriginalName("Null")]
			Null,
			[OriginalName("OwnPlayer")]
			OwnPlayer,
			[OriginalName("Role")]
			Role,
			[OriginalName("Monster")]
			Monster,
			[OriginalName("Car")]
			Car
		}

		public sealed class KPOHJKIKOIK : IMessage<KPOHJKIKOIK>, IMessage, IEquatable<KPOHJKIKOIK>, IDeepCloneable<KPOHJKIKOIK>, IBufferMessage
		{
			private static readonly MessageParser<KPOHJKIKOIK> MMNJJHHIGGP = new MessageParser<KPOHJKIKOIK>(() => new KPOHJKIKOIK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MBKDANLEPDK = 1;

			private int GCMIOPOCHGH;

			public const int OCGHPKAEPFL = 2;

			private int AADOIBGMNHK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KPOHJKIKOIK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => FGFLEDHECKJ.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int NLCEOGLCJCH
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
			public int DNKINNAGKKE
			{
				get
				{
					return AADOIBGMNHK;
				}
				set
				{
					AADOIBGMNHK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KPOHJKIKOIK);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NLCEOGLCJCH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt32(NLCEOGLCJCH);
				}
				if (DNKINNAGKKE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(DNKINNAGKKE);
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
			public KPOHJKIKOIK Clone()
			{
				return new KPOHJKIKOIK(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KPOHJKIKOIK()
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
						NLCEOGLCJCH = NJLELAOLJLP.ReadInt32();
						break;
					case 16u:
						DNKINNAGKKE = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (NLCEOGLCJCH != 0)
				{
					num ^= NLCEOGLCJCH.GetHashCode();
				}
				if (DNKINNAGKKE != 0)
				{
					num ^= DNKINNAGKKE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KPOHJKIKOIK FAGMGGJEEDO)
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
				if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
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
				if (NLCEOGLCJCH != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(NLCEOGLCJCH);
				}
				if (DNKINNAGKKE != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(DNKINNAGKKE);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KPOHJKIKOIK(KPOHJKIKOIK FAGMGGJEEDO)
				: this()
			{
				GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
				AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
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
			public void MergeFrom(KPOHJKIKOIK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
					{
						NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
					}
					if (FAGMGGJEEDO.DNKINNAGKKE != 0)
					{
						DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}

		public sealed class HELGFONMFNI : IMessage<HELGFONMFNI>, IMessage, IEquatable<HELGFONMFNI>, IDeepCloneable<HELGFONMFNI>, IBufferMessage
		{
			private static readonly MessageParser<HELGFONMFNI> MMNJJHHIGGP = new MessageParser<HELGFONMFNI>(() => new HELGFONMFNI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BKHLKFCMPLF = 1;

			private GEKDNJKMBAD JNNDCBKFFFJ;

			public const int NOGMGKOLKCG = 2;

			private uint OLKAEFLCCIG;

			public const int ECHIHMLDHEO = 3;

			private static readonly FieldCodec<KPOHJKIKOIK> HPIFMNPALKJ = FieldCodec.ForMessage(26u, KPOHJKIKOIK.IDHIIDONIOL);

			private readonly RepeatedField<KPOHJKIKOIK> CKHLJNBABHH = new RepeatedField<KPOHJKIKOIK>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HELGFONMFNI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => FGFLEDHECKJ.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GEKDNJKMBAD CBAEONKPOGK
			{
				get
				{
					return JNNDCBKFFFJ;
				}
				set
				{
					JNNDCBKFFFJ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint AHAEDOHAKAD
			{
				get
				{
					return OLKAEFLCCIG;
				}
				set
				{
					OLKAEFLCCIG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<KPOHJKIKOIK> NAIBLNPMDLM => CKHLJNBABHH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (CBAEONKPOGK != GEKDNJKMBAD.Null)
				{
					num ^= CBAEONKPOGK.GetHashCode();
				}
				if (AHAEDOHAKAD != 0)
				{
					num ^= AHAEDOHAKAD.GetHashCode();
				}
				num ^= CKHLJNBABHH.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(HELGFONMFNI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.CBAEONKPOGK != GEKDNJKMBAD.Null)
					{
						CBAEONKPOGK = FAGMGGJEEDO.CBAEONKPOGK;
					}
					if (FAGMGGJEEDO.AHAEDOHAKAD != 0)
					{
						AHAEDOHAKAD = FAGMGGJEEDO.AHAEDOHAKAD;
					}
					CKHLJNBABHH.Add(FAGMGGJEEDO.CKHLJNBABHH);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HELGFONMFNI()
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (CBAEONKPOGK != GEKDNJKMBAD.Null)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)CBAEONKPOGK);
				}
				if (AHAEDOHAKAD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(AHAEDOHAKAD);
				}
				CKHLJNBABHH.WriteTo(ref PIDKCNDGKEF, HPIFMNPALKJ);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HELGFONMFNI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (CBAEONKPOGK != FAGMGGJEEDO.CBAEONKPOGK)
				{
					return false;
				}
				if (AHAEDOHAKAD != FAGMGGJEEDO.AHAEDOHAKAD)
				{
					return false;
				}
				if (!CKHLJNBABHH.Equals(FAGMGGJEEDO.CKHLJNBABHH))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HELGFONMFNI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (CBAEONKPOGK != GEKDNJKMBAD.Null)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)CBAEONKPOGK);
				}
				if (AHAEDOHAKAD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(AHAEDOHAKAD);
				}
				num += CKHLJNBABHH.CalculateSize(HPIFMNPALKJ);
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
			public HELGFONMFNI Clone()
			{
				return new HELGFONMFNI(this);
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
						CBAEONKPOGK = (GEKDNJKMBAD)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
						AHAEDOHAKAD = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						CKHLJNBABHH.AddEntriesFrom(ref NJLELAOLJLP, HPIFMNPALKJ);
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
			public HELGFONMFNI(HELGFONMFNI FAGMGGJEEDO)
				: this()
			{
				JNNDCBKFFFJ = FAGMGGJEEDO.JNNDCBKFFFJ;
				OLKAEFLCCIG = FAGMGGJEEDO.OLKAEFLCCIG;
				CKHLJNBABHH = FAGMGGJEEDO.CKHLJNBABHH.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class JEGJGCFLKNH : IMessage<JEGJGCFLKNH>, IMessage, IEquatable<JEGJGCFLKNH>, IDeepCloneable<JEGJGCFLKNH>, IBufferMessage
		{
			private static readonly MessageParser<JEGJGCFLKNH> MMNJJHHIGGP = new MessageParser<JEGJGCFLKNH>(() => new JEGJGCFLKNH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GIEFLFHJDDL = 1;

			private static readonly FieldCodec<HELGFONMFNI> ODINPJPPEEM = FieldCodec.ForMessage(10u, HELGFONMFNI.IDHIIDONIOL);

			private readonly RepeatedField<HELGFONMFNI> JPFHCIMLKOE = new RepeatedField<HELGFONMFNI>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<JEGJGCFLKNH> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => FGFLEDHECKJ.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<HELGFONMFNI> EMDGEONCAAP => JPFHCIMLKOE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				JPFHCIMLKOE.WriteTo(ref PIDKCNDGKEF, ODINPJPPEEM);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JEGJGCFLKNH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!JPFHCIMLKOE.Equals(FAGMGGJEEDO.JPFHCIMLKOE))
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
				num ^= JPFHCIMLKOE.GetHashCode();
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
			public JEGJGCFLKNH Clone()
			{
				return new JEGJGCFLKNH(this);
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
						JPFHCIMLKOE.AddEntriesFrom(ref NJLELAOLJLP, ODINPJPPEEM);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(JEGJGCFLKNH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					JPFHCIMLKOE.Add(FAGMGGJEEDO.JPFHCIMLKOE);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JEGJGCFLKNH);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += JPFHCIMLKOE.CalculateSize(ODINPJPPEEM);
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
			public JEGJGCFLKNH()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JEGJGCFLKNH(JEGJGCFLKNH FAGMGGJEEDO)
				: this()
			{
				JPFHCIMLKOE = FAGMGGJEEDO.JPFHCIMLKOE.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}
	}

	private static readonly MessageParser<FGFLEDHECKJ> MMNJJHHIGGP = new MessageParser<FGFLEDHECKJ>(() => new FGFLEDHECKJ());

	private UnknownFieldSet KJKHBLOGOJI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FGFLEDHECKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FGFLEDHECKJ);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGFLEDHECKJ Clone()
	{
		return new FGFLEDHECKJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FGFLEDHECKJ FAGMGGJEEDO)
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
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
			KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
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
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FGFLEDHECKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGFLEDHECKJ(FGFLEDHECKJ FAGMGGJEEDO)
		: this()
	{
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGFLEDHECKJ()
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
