using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GEJGFKBMELI : IMessage<GEJGFKBMELI>, IMessage, IEquatable<GEJGFKBMELI>, IDeepCloneable<GEJGFKBMELI>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class AJNIHHIDMHN
	{
		public sealed class DJAJGNFCJEK : IMessage<DJAJGNFCJEK>, IMessage, IEquatable<DJAJGNFCJEK>, IDeepCloneable<DJAJGNFCJEK>, IBufferMessage
		{
			private static readonly MessageParser<DJAJGNFCJEK> MMNJJHHIGGP = new MessageParser<DJAJGNFCJEK>(() => new DJAJGNFCJEK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EJCNFMPKCKG = 1;

			private static readonly MapField<uint, DJAJGNFCJEK>.Codec OJPHOCJCJDA = new MapField<uint, DJAJGNFCJEK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IDHIIDONIOL), 10u);

			private readonly MapField<uint, DJAJGNFCJEK> HFAFLPGCBIF = new MapField<uint, DJAJGNFCJEK>();

			public const int ABMDICMGCOI = 2;

			private uint MIHNGLDMDBD;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DJAJGNFCJEK> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => GEJGFKBMELI.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, DJAJGNFCJEK> CEDNHAHGMLL => HFAFLPGCBIF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint MFJLEDDOPPL
			{
				get
				{
					return MIHNGLDMDBD;
				}
				set
				{
					MIHNGLDMDBD = value;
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
			public DJAJGNFCJEK Clone()
			{
				return new DJAJGNFCJEK(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DJAJGNFCJEK);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DJAJGNFCJEK()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DJAJGNFCJEK(DJAJGNFCJEK FAGMGGJEEDO)
				: this()
			{
				HFAFLPGCBIF = FAGMGGJEEDO.HFAFLPGCBIF.Clone();
				MIHNGLDMDBD = FAGMGGJEEDO.MIHNGLDMDBD;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DJAJGNFCJEK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					HFAFLPGCBIF.Add(FAGMGGJEEDO.HFAFLPGCBIF);
					if (FAGMGGJEEDO.MFJLEDDOPPL != 0)
					{
						MFJLEDDOPPL = FAGMGGJEEDO.MFJLEDDOPPL;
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
			public bool Equals(DJAJGNFCJEK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!CEDNHAHGMLL.Equals(FAGMGGJEEDO.CEDNHAHGMLL))
				{
					return false;
				}
				if (MFJLEDDOPPL != FAGMGGJEEDO.MFJLEDDOPPL)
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
				num += HFAFLPGCBIF.CalculateSize(OJPHOCJCJDA);
				if (MFJLEDDOPPL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MFJLEDDOPPL);
				}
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
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 10u:
						HFAFLPGCBIF.AddEntriesFrom(ref NJLELAOLJLP, OJPHOCJCJDA);
						break;
					case 16u:
						MFJLEDDOPPL = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				HFAFLPGCBIF.WriteTo(ref PIDKCNDGKEF, OJPHOCJCJDA);
				if (MFJLEDDOPPL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(MFJLEDDOPPL);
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
				num ^= CEDNHAHGMLL.GetHashCode();
				if (MFJLEDDOPPL != 0)
				{
					num ^= MFJLEDDOPPL.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<GEJGFKBMELI> MMNJJHHIGGP = new MessageParser<GEJGFKBMELI>(() => new GEJGFKBMELI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MKLNMDJDKOJ = 1;

	private AJNIHHIDMHN.DJAJGNFCJEK BKKGALHHPCN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GEJGFKBMELI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovTrieReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AJNIHHIDMHN.DJAJGNFCJEK MEEDMDMIPFM
	{
		get
		{
			return BKKGALHHPCN;
		}
		set
		{
			BKKGALHHPCN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GEJGFKBMELI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(MEEDMDMIPFM, FAGMGGJEEDO.MEEDMDMIPFM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GEJGFKBMELI Clone()
	{
		return new GEJGFKBMELI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GEJGFKBMELI()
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
		if (BKKGALHHPCN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MEEDMDMIPFM);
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
				continue;
			}
			if (BKKGALHHPCN == null)
			{
				MEEDMDMIPFM = new AJNIHHIDMHN.DJAJGNFCJEK();
			}
			NJLELAOLJLP.ReadMessage(MEEDMDMIPFM);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GEJGFKBMELI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BKKGALHHPCN != null)
		{
			num ^= MEEDMDMIPFM.GetHashCode();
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
		if (BKKGALHHPCN != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(MEEDMDMIPFM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GEJGFKBMELI(GEJGFKBMELI FAGMGGJEEDO)
		: this()
	{
		BKKGALHHPCN = ((FAGMGGJEEDO.BKKGALHHPCN != null) ? FAGMGGJEEDO.BKKGALHHPCN.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GEJGFKBMELI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BKKGALHHPCN != null)
		{
			if (BKKGALHHPCN == null)
			{
				MEEDMDMIPFM = new AJNIHHIDMHN.DJAJGNFCJEK();
			}
			MEEDMDMIPFM.MergeFrom(FAGMGGJEEDO.MEEDMDMIPFM);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
