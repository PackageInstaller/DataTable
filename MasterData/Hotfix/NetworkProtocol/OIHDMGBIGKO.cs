using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OIHDMGBIGKO : IMessage<OIHDMGBIGKO>, IMessage, IEquatable<OIHDMGBIGKO>, IDeepCloneable<OIHDMGBIGKO>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class GFPDACPDPFI
	{
		public sealed class BDKLILNEDAP : IMessage<BDKLILNEDAP>, IMessage, IEquatable<BDKLILNEDAP>, IDeepCloneable<BDKLILNEDAP>, IBufferMessage
		{
			private static readonly MessageParser<BDKLILNEDAP> MMNJJHHIGGP = new MessageParser<BDKLILNEDAP>(() => new BDKLILNEDAP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MFNLPDFJGKF = 1;

			private FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA HNNJFBKCIKD;

			public const int GAJHMPMENHC = 2;

			private ByteString ILPBDICDAHL = ByteString.Empty;

			public const int KLAOKACMMFK = 3;

			private long FCOFHIKBPGD;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BDKLILNEDAP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => OIHDMGBIGKO.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA BNPFPFMGHMC
			{
				get
				{
					return HNNJFBKCIKD;
				}
				set
				{
					HNNJFBKCIKD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ByteString GPONLGMEOKP
			{
				get
				{
					return ILPBDICDAHL;
				}
				set
				{
					ILPBDICDAHL = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public long LHHNLIMKJJO
			{
				get
				{
					return FCOFHIKBPGD;
				}
				set
				{
					FCOFHIKBPGD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BDKLILNEDAP);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BDKLILNEDAP()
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
			public BDKLILNEDAP Clone()
			{
				return new BDKLILNEDAP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BDKLILNEDAP(BDKLILNEDAP FAGMGGJEEDO)
				: this()
			{
				HNNJFBKCIKD = ((FAGMGGJEEDO.HNNJFBKCIKD != null) ? FAGMGGJEEDO.HNNJFBKCIKD.Clone() : null);
				ILPBDICDAHL = FAGMGGJEEDO.ILPBDICDAHL;
				FCOFHIKBPGD = FAGMGGJEEDO.FCOFHIKBPGD;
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
			public int CalculateSize()
			{
				int num = 0;
				if (HNNJFBKCIKD != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BNPFPFMGHMC);
				}
				if (GPONLGMEOKP.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeBytesSize(GPONLGMEOKP);
				}
				if (LHHNLIMKJJO != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(LHHNLIMKJJO);
				}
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BDKLILNEDAP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(BNPFPFMGHMC, FAGMGGJEEDO.BNPFPFMGHMC))
				{
					return false;
				}
				if (GPONLGMEOKP != FAGMGGJEEDO.GPONLGMEOKP)
				{
					return false;
				}
				if (LHHNLIMKJJO != FAGMGGJEEDO.LHHNLIMKJJO)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (HNNJFBKCIKD != null)
				{
					num ^= BNPFPFMGHMC.GetHashCode();
				}
				if (GPONLGMEOKP.Length != 0)
				{
					num ^= GPONLGMEOKP.GetHashCode();
				}
				if (LHHNLIMKJJO != 0L)
				{
					num ^= LHHNLIMKJJO.GetHashCode();
				}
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
						if (HNNJFBKCIKD == null)
						{
							BNPFPFMGHMC = new FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA();
						}
						NJLELAOLJLP.ReadMessage(BNPFPFMGHMC);
						break;
					case 18u:
						GPONLGMEOKP = NJLELAOLJLP.ReadBytes();
						break;
					case 24u:
						LHHNLIMKJJO = NJLELAOLJLP.ReadInt64();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BDKLILNEDAP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.HNNJFBKCIKD != null)
				{
					if (HNNJFBKCIKD == null)
					{
						BNPFPFMGHMC = new FHEAFHAGOOG.JCMEKKKJKDB.EKAHGKINKEA();
					}
					BNPFPFMGHMC.MergeFrom(FAGMGGJEEDO.BNPFPFMGHMC);
				}
				if (FAGMGGJEEDO.GPONLGMEOKP.Length != 0)
				{
					GPONLGMEOKP = FAGMGGJEEDO.GPONLGMEOKP;
				}
				if (FAGMGGJEEDO.LHHNLIMKJJO != 0L)
				{
					LHHNLIMKJJO = FAGMGGJEEDO.LHHNLIMKJJO;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HNNJFBKCIKD != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(BNPFPFMGHMC);
				}
				if (GPONLGMEOKP.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteBytes(GPONLGMEOKP);
				}
				if (LHHNLIMKJJO != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt64(LHHNLIMKJJO);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}
	}

	private static readonly MessageParser<OIHDMGBIGKO> MMNJJHHIGGP = new MessageParser<OIHDMGBIGKO>(() => new OIHDMGBIGKO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LHBPAEGLLKL = 1;

	private static readonly MapField<uint, GFPDACPDPFI.BDKLILNEDAP>.Codec MLIDNICLEKD = new MapField<uint, GFPDACPDPFI.BDKLILNEDAP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GFPDACPDPFI.BDKLILNEDAP.IDHIIDONIOL), 10u);

	private readonly MapField<uint, GFPDACPDPFI.BDKLILNEDAP> LGCLAAGFCJI = new MapField<uint, GFPDACPDPFI.BDKLILNEDAP>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OIHDMGBIGKO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RankReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, GFPDACPDPFI.BDKLILNEDAP> GNDLPDGPEAF => LGCLAAGFCJI;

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
		return Equals(FAGMGGJEEDO as OIHDMGBIGKO);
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
				LGCLAAGFCJI.AddEntriesFrom(ref NJLELAOLJLP, MLIDNICLEKD);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LGCLAAGFCJI.CalculateSize(MLIDNICLEKD);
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
		num ^= GNDLPDGPEAF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OIHDMGBIGKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GNDLPDGPEAF.Equals(FAGMGGJEEDO.GNDLPDGPEAF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIHDMGBIGKO Clone()
	{
		return new OIHDMGBIGKO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIHDMGBIGKO(OIHDMGBIGKO FAGMGGJEEDO)
		: this()
	{
		LGCLAAGFCJI = FAGMGGJEEDO.LGCLAAGFCJI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OIHDMGBIGKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LGCLAAGFCJI.Add(FAGMGGJEEDO.LGCLAAGFCJI);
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
	public OIHDMGBIGKO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LGCLAAGFCJI.WriteTo(ref PIDKCNDGKEF, MLIDNICLEKD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
