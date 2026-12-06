using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FFOHFCBKGON : IMessage<FFOHFCBKGON>, IMessage, IEquatable<FFOHFCBKGON>, IDeepCloneable<FFOHFCBKGON>, IBufferMessage, DJNHOCIIBMF
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class OCOJLHJMIBH
	{
		public sealed class FLLJCJCBNAN : IMessage<FLLJCJCBNAN>, IMessage, IEquatable<FLLJCJCBNAN>, IDeepCloneable<FLLJCJCBNAN>, IBufferMessage
		{
			private static readonly MessageParser<FLLJCJCBNAN> MMNJJHHIGGP = new MessageParser<FLLJCJCBNAN>(() => new FLLJCJCBNAN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OIOIAIJKDPD = 1;

			private uint PBIAOLFIJOP;

			public const int LAJALFJENKH = 2;

			private uint PIHDDFKBLJN;

			public const int GDDFBOOBAMH = 3;

			private uint INEMIEKMHIK;

			public const int GMIJBHMMJPH = 4;

			private uint JCBGFDPAJJD;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FLLJCJCBNAN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => FFOHFCBKGON.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HFECNFHCGGM
			{
				get
				{
					return PBIAOLFIJOP;
				}
				set
				{
					PBIAOLFIJOP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint IILPPJKCLIO
			{
				get
				{
					return PIHDDFKBLJN;
				}
				set
				{
					PIHDDFKBLJN = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JEMCDOEBHOF
			{
				get
				{
					return INEMIEKMHIK;
				}
				set
				{
					INEMIEKMHIK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DLNMMODBIIJ
			{
				get
				{
					return JCBGFDPAJJD;
				}
				set
				{
					JCBGFDPAJJD = value;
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HFECNFHCGGM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
				}
				if (IILPPJKCLIO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
				}
				if (JEMCDOEBHOF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(JEMCDOEBHOF);
				}
				if (DLNMMODBIIJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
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
				if (HFECNFHCGGM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
				}
				if (IILPPJKCLIO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
				}
				if (JEMCDOEBHOF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JEMCDOEBHOF);
				}
				if (DLNMMODBIIJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FLLJCJCBNAN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
				{
					return false;
				}
				if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
				{
					return false;
				}
				if (JEMCDOEBHOF != FAGMGGJEEDO.JEMCDOEBHOF)
				{
					return false;
				}
				if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FLLJCJCBNAN(FLLJCJCBNAN FAGMGGJEEDO)
				: this()
			{
				PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
				PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
				INEMIEKMHIK = FAGMGGJEEDO.INEMIEKMHIK;
				JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FLLJCJCBNAN);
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
				if (HFECNFHCGGM != 0)
				{
					num ^= HFECNFHCGGM.GetHashCode();
				}
				if (IILPPJKCLIO != 0)
				{
					num ^= IILPPJKCLIO.GetHashCode();
				}
				if (JEMCDOEBHOF != 0)
				{
					num ^= JEMCDOEBHOF.GetHashCode();
				}
				if (DLNMMODBIIJ != 0)
				{
					num ^= DLNMMODBIIJ.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FLLJCJCBNAN Clone()
			{
				return new FLLJCJCBNAN(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FLLJCJCBNAN()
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
						HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						JEMCDOEBHOF = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FLLJCJCBNAN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.HFECNFHCGGM != 0)
					{
						HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
					}
					if (FAGMGGJEEDO.IILPPJKCLIO != 0)
					{
						IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
					}
					if (FAGMGGJEEDO.JEMCDOEBHOF != 0)
					{
						JEMCDOEBHOF = FAGMGGJEEDO.JEMCDOEBHOF;
					}
					if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
					{
						DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}
	}

	private static readonly MessageParser<FFOHFCBKGON> MMNJJHHIGGP = new MessageParser<FFOHFCBKGON>(() => new FFOHFCBKGON());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private ODPKFAJAAFA GCMIOPOCHGH;

	public const int JCIGMJDLJJF = 2;

	private static readonly FieldCodec<OCOJLHJMIBH.FLLJCJCBNAN> DMKMIJLEPBB = FieldCodec.ForMessage(18u, OCOJLHJMIBH.FLLJCJCBNAN.IDHIIDONIOL);

	private readonly RepeatedField<OCOJLHJMIBH.FLLJCJCBNAN> FCJFOLKNDBJ = new RepeatedField<OCOJLHJMIBH.FLLJCJCBNAN>();

	public const int LPDMKABEHLJ = 3;

	private uint PPEKMLDDNND;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FFOHFCBKGON> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDishReflection.Descriptor.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ODPKFAJAAFA NLCEOGLCJCH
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<OCOJLHJMIBH.FLLJCJCBNAN> PGAOMPAGIAE => FCJFOLKNDBJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	public uint KGGCAEPMFHB()
	{
		return 29514u;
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
				NLCEOGLCJCH = (ODPKFAJAAFA)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				FCJFOLKNDBJ.AddEntriesFrom(ref NJLELAOLJLP, DMKMIJLEPBB);
				break;
			case 24u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FFOHFCBKGON()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FFOHFCBKGON Clone()
	{
		return new FFOHFCBKGON(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FFOHFCBKGON(FFOHFCBKGON FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		FCJFOLKNDBJ = FAGMGGJEEDO.FCJFOLKNDBJ.Clone();
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FFOHFCBKGON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NLCEOGLCJCH != ODPKFAJAAFA.Love)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			FCJFOLKNDBJ.Add(FAGMGGJEEDO.FCJFOLKNDBJ);
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFOHFCBKGON);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != ODPKFAJAAFA.Love)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		num += FCJFOLKNDBJ.CalculateSize(DMKMIJLEPBB);
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != ODPKFAJAAFA.Love)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		FCJFOLKNDBJ.WriteTo(ref PIDKCNDGKEF, DMKMIJLEPBB);
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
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
		if (NLCEOGLCJCH != ODPKFAJAAFA.Love)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= FCJFOLKNDBJ.GetHashCode();
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FFOHFCBKGON FAGMGGJEEDO)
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
		if (!FCJFOLKNDBJ.Equals(FAGMGGJEEDO.FCJFOLKNDBJ))
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
