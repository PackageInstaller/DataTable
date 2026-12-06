using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HGMNOFCHBOL : IMessage<HGMNOFCHBOL>, IMessage, IEquatable<HGMNOFCHBOL>, IDeepCloneable<HGMNOFCHBOL>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class GIAAMAJHBPL
	{
		public sealed class LAGCPINMCAO : IMessage<LAGCPINMCAO>, IMessage, IEquatable<LAGCPINMCAO>, IDeepCloneable<LAGCPINMCAO>, IBufferMessage
		{
			private static readonly MessageParser<LAGCPINMCAO> MMNJJHHIGGP = new MessageParser<LAGCPINMCAO>(() => new LAGCPINMCAO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LPDMKABEHLJ = 1;

			private uint PPEKMLDDNND;

			public const int DAIHCMFKFIO = 2;

			private uint EIANHKOHGHH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LAGCPINMCAO> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => HGMNOFCHBOL.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
			public uint NAKPBDEJJHN
			{
				get
				{
					return EIANHKOHGHH;
				}
				set
				{
					EIANHKOHGHH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LAGCPINMCAO FAGMGGJEEDO)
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
				if (NAKPBDEJJHN != FAGMGGJEEDO.NAKPBDEJJHN)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LAGCPINMCAO);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LAGCPINMCAO Clone()
			{
				return new LAGCPINMCAO(this);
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
				if (NAKPBDEJJHN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NAKPBDEJJHN);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LAGCPINMCAO(LAGCPINMCAO FAGMGGJEEDO)
				: this()
			{
				PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
				EIANHKOHGHH = FAGMGGJEEDO.EIANHKOHGHH;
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
				if (OMPKIALFHKL != 0)
				{
					num ^= OMPKIALFHKL.GetHashCode();
				}
				if (NAKPBDEJJHN != 0)
				{
					num ^= NAKPBDEJJHN.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LAGCPINMCAO()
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
				if (OMPKIALFHKL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
				}
				if (NAKPBDEJJHN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(NAKPBDEJJHN);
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LAGCPINMCAO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OMPKIALFHKL != 0)
					{
						OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
					}
					if (FAGMGGJEEDO.NAKPBDEJJHN != 0)
					{
						NAKPBDEJJHN = FAGMGGJEEDO.NAKPBDEJJHN;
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
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 8u:
						OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						NAKPBDEJJHN = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<HGMNOFCHBOL> MMNJJHHIGGP = new MessageParser<HGMNOFCHBOL>(() => new HGMNOFCHBOL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DNGFLOKMLED = 1;

	private static readonly FieldCodec<GIAAMAJHBPL.LAGCPINMCAO> CAFADIKIAIE = FieldCodec.ForMessage(10u, GIAAMAJHBPL.LAGCPINMCAO.IDHIIDONIOL);

	private readonly RepeatedField<GIAAMAJHBPL.LAGCPINMCAO> ENLFDGAGGGD = new RepeatedField<GIAAMAJHBPL.LAGCPINMCAO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HGMNOFCHBOL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(133);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<GIAAMAJHBPL.LAGCPINMCAO> GOCDFGIIOJO => ENLFDGAGGGD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HGMNOFCHBOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ENLFDGAGGGD.Add(FAGMGGJEEDO.ENLFDGAGGGD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public bool Equals(HGMNOFCHBOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ENLFDGAGGGD.Equals(FAGMGGJEEDO.ENLFDGAGGGD))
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
		num ^= ENLFDGAGGGD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HGMNOFCHBOL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HGMNOFCHBOL Clone()
	{
		return new HGMNOFCHBOL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ENLFDGAGGGD.WriteTo(ref PIDKCNDGKEF, CAFADIKIAIE);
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
		num += ENLFDGAGGGD.CalculateSize(CAFADIKIAIE);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				ENLFDGAGGGD.AddEntriesFrom(ref NJLELAOLJLP, CAFADIKIAIE);
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 24008u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HGMNOFCHBOL(HGMNOFCHBOL FAGMGGJEEDO)
		: this()
	{
		ENLFDGAGGGD = FAGMGGJEEDO.ENLFDGAGGGD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HGMNOFCHBOL);
	}
}
