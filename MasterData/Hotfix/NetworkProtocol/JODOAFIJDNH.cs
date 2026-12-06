using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JODOAFIJDNH : IMessage<JODOAFIJDNH>, IMessage, IEquatable<JODOAFIJDNH>, IDeepCloneable<JODOAFIJDNH>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class NCNPNDHFIFO
	{
		public sealed class JHDGAIGLBCA : IMessage<JHDGAIGLBCA>, IMessage, IEquatable<JHDGAIGLBCA>, IDeepCloneable<JHDGAIGLBCA>, IBufferMessage
		{
			private static readonly MessageParser<JHDGAIGLBCA> MMNJJHHIGGP = new MessageParser<JHDGAIGLBCA>(() => new JHDGAIGLBCA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PMMEHNFNKFM = 1;

			private uint BFFCAJPHALA;

			public const int GIMGECPADHB = 2;

			private OOMOBGJKCAK MIADIECIIAC;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JHDGAIGLBCA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JODOAFIJDNH.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public OOMOBGJKCAK NENHHLCOHPF
			{
				get
				{
					return MIADIECIIAC;
				}
				set
				{
					MIADIECIIAC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(JHDGAIGLBCA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.HDEKOGOEOCI != 0)
				{
					HDEKOGOEOCI = FAGMGGJEEDO.HDEKOGOEOCI;
				}
				if (FAGMGGJEEDO.MIADIECIIAC != null)
				{
					if (MIADIECIIAC == null)
					{
						NENHHLCOHPF = new OOMOBGJKCAK();
					}
					NENHHLCOHPF.MergeFrom(FAGMGGJEEDO.NENHHLCOHPF);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HDEKOGOEOCI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(HDEKOGOEOCI);
				}
				if (MIADIECIIAC != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(NENHHLCOHPF);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JHDGAIGLBCA()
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
						HDEKOGOEOCI = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						if (MIADIECIIAC == null)
						{
							NENHHLCOHPF = new OOMOBGJKCAK();
						}
						NJLELAOLJLP.ReadMessage(NENHHLCOHPF);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JHDGAIGLBCA(JHDGAIGLBCA FAGMGGJEEDO)
				: this()
			{
				BFFCAJPHALA = FAGMGGJEEDO.BFFCAJPHALA;
				MIADIECIIAC = ((FAGMGGJEEDO.MIADIECIIAC != null) ? FAGMGGJEEDO.MIADIECIIAC.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				return Equals(FAGMGGJEEDO as JHDGAIGLBCA);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JHDGAIGLBCA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HDEKOGOEOCI != FAGMGGJEEDO.HDEKOGOEOCI)
				{
					return false;
				}
				if (!object.Equals(NENHHLCOHPF, FAGMGGJEEDO.NENHHLCOHPF))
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
				if (HDEKOGOEOCI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HDEKOGOEOCI);
				}
				if (MIADIECIIAC != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NENHHLCOHPF);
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
			public JHDGAIGLBCA Clone()
			{
				return new JHDGAIGLBCA(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (HDEKOGOEOCI != 0)
				{
					num ^= HDEKOGOEOCI.GetHashCode();
				}
				if (MIADIECIIAC != null)
				{
					num ^= NENHHLCOHPF.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<JODOAFIJDNH> MMNJJHHIGGP = new MessageParser<JODOAFIJDNH>(() => new JODOAFIJDNH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GIMGECPADHB = 1;

	private static readonly FieldCodec<NCNPNDHFIFO.JHDGAIGLBCA> HAABKONAFKH = FieldCodec.ForMessage(10u, NCNPNDHFIFO.JHDGAIGLBCA.IDHIIDONIOL);

	private readonly RepeatedField<NCNPNDHFIFO.JHDGAIGLBCA> MIADIECIIAC = new RepeatedField<NCNPNDHFIFO.JHDGAIGLBCA>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JODOAFIJDNH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NCNPNDHFIFO.JHDGAIGLBCA> NENHHLCOHPF => MIADIECIIAC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JODOAFIJDNH Clone()
	{
		return new JODOAFIJDNH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JODOAFIJDNH(JODOAFIJDNH FAGMGGJEEDO)
		: this()
	{
		MIADIECIIAC = FAGMGGJEEDO.MIADIECIIAC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MIADIECIIAC.CalculateSize(HAABKONAFKH);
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
		return Equals(FAGMGGJEEDO as JODOAFIJDNH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MIADIECIIAC.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JODOAFIJDNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MIADIECIIAC.Add(FAGMGGJEEDO.MIADIECIIAC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JODOAFIJDNH()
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
	public bool Equals(JODOAFIJDNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MIADIECIIAC.Equals(FAGMGGJEEDO.MIADIECIIAC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				MIADIECIIAC.AddEntriesFrom(ref NJLELAOLJLP, HAABKONAFKH);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MIADIECIIAC.WriteTo(ref PIDKCNDGKEF, HAABKONAFKH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
