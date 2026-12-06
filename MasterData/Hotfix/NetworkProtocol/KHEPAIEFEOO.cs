using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KHEPAIEFEOO : IMessage<KHEPAIEFEOO>, IMessage, IEquatable<KHEPAIEFEOO>, IDeepCloneable<KHEPAIEFEOO>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class OMKJBGCNHIK
	{
		public sealed class KEPEFPCOOCM : IMessage<KEPEFPCOOCM>, IMessage, IEquatable<KEPEFPCOOCM>, IDeepCloneable<KEPEFPCOOCM>, IBufferMessage
		{
			private static readonly MessageParser<KEPEFPCOOCM> MMNJJHHIGGP = new MessageParser<KEPEFPCOOCM>(() => new KEPEFPCOOCM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OIOIAIJKDPD = 1;

			private uint PBIAOLFIJOP;

			public const int ABOFFIGCPFF = 2;

			private uint NOFNKDEEAPI;

			public const int HGKOCNLPHNF = 3;

			private uint OCEJEEJBFEH;

			public const int HAJDMOGFIIA = 4;

			private uint NJMKMAKOFAE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KEPEFPCOOCM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KHEPAIEFEOO.AJBGJDMNCDO.NestedTypes.get_Item(0);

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
			public uint HKJMBHGKHNA
			{
				get
				{
					return NOFNKDEEAPI;
				}
				set
				{
					NOFNKDEEAPI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint KPJMJDBIFAE
			{
				get
				{
					return OCEJEEJBFEH;
				}
				set
				{
					OCEJEEJBFEH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OKIFKBPJNJE
			{
				get
				{
					return NJMKMAKOFAE;
				}
				set
				{
					NJMKMAKOFAE = value;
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
			public KEPEFPCOOCM(KEPEFPCOOCM FAGMGGJEEDO)
				: this()
			{
				PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
				NOFNKDEEAPI = FAGMGGJEEDO.NOFNKDEEAPI;
				OCEJEEJBFEH = FAGMGGJEEDO.OCEJEEJBFEH;
				NJMKMAKOFAE = FAGMGGJEEDO.NJMKMAKOFAE;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KEPEFPCOOCM Clone()
			{
				return new KEPEFPCOOCM(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KEPEFPCOOCM);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(KEPEFPCOOCM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.HFECNFHCGGM != 0)
					{
						HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
					}
					if (FAGMGGJEEDO.HKJMBHGKHNA != 0)
					{
						HKJMBHGKHNA = FAGMGGJEEDO.HKJMBHGKHNA;
					}
					if (FAGMGGJEEDO.KPJMJDBIFAE != 0)
					{
						KPJMJDBIFAE = FAGMGGJEEDO.KPJMJDBIFAE;
					}
					if (FAGMGGJEEDO.OKIFKBPJNJE != 0)
					{
						OKIFKBPJNJE = FAGMGGJEEDO.OKIFKBPJNJE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HFECNFHCGGM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
				}
				if (HKJMBHGKHNA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(HKJMBHGKHNA);
				}
				if (KPJMJDBIFAE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(KPJMJDBIFAE);
				}
				if (OKIFKBPJNJE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(OKIFKBPJNJE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(KEPEFPCOOCM FAGMGGJEEDO)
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
				if (HKJMBHGKHNA != FAGMGGJEEDO.HKJMBHGKHNA)
				{
					return false;
				}
				if (KPJMJDBIFAE != FAGMGGJEEDO.KPJMJDBIFAE)
				{
					return false;
				}
				if (OKIFKBPJNJE != FAGMGGJEEDO.OKIFKBPJNJE)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KEPEFPCOOCM()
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
				if (HFECNFHCGGM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
				}
				if (HKJMBHGKHNA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HKJMBHGKHNA);
				}
				if (KPJMJDBIFAE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KPJMJDBIFAE);
				}
				if (OKIFKBPJNJE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OKIFKBPJNJE);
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
				if (HFECNFHCGGM != 0)
				{
					num ^= HFECNFHCGGM.GetHashCode();
				}
				if (HKJMBHGKHNA != 0)
				{
					num ^= HKJMBHGKHNA.GetHashCode();
				}
				if (KPJMJDBIFAE != 0)
				{
					num ^= KPJMJDBIFAE.GetHashCode();
				}
				if (OKIFKBPJNJE != 0)
				{
					num ^= OKIFKBPJNJE.GetHashCode();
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
						HKJMBHGKHNA = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						KPJMJDBIFAE = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						OKIFKBPJNJE = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<KHEPAIEFEOO> MMNJJHHIGGP = new MessageParser<KHEPAIEFEOO>(() => new KHEPAIEFEOO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int AKHGIMNDNAI = 2;

	private static readonly FieldCodec<OMKJBGCNHIK.KEPEFPCOOCM> LPALMDMADNP = FieldCodec.ForMessage(18u, OMKJBGCNHIK.KEPEFPCOOCM.IDHIIDONIOL);

	private readonly RepeatedField<OMKJBGCNHIK.KEPEFPCOOCM> LMEKAFBBMGM = new RepeatedField<OMKJBGCNHIK.KEPEFPCOOCM>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KHEPAIEFEOO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGameReflection.Descriptor.MessageTypes.get_Item(14);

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
	public RepeatedField<OMKJBGCNHIK.KEPEFPCOOCM> MBPJEKAFCGK => LMEKAFBBMGM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KHEPAIEFEOO Clone()
	{
		return new KHEPAIEFEOO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KHEPAIEFEOO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		num += LMEKAFBBMGM.CalculateSize(LPALMDMADNP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KHEPAIEFEOO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			LMEKAFBBMGM.Add(FAGMGGJEEDO.LMEKAFBBMGM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 18u:
				LMEKAFBBMGM.AddEntriesFrom(ref NJLELAOLJLP, LPALMDMADNP);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KHEPAIEFEOO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KHEPAIEFEOO(KHEPAIEFEOO FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		LMEKAFBBMGM = FAGMGGJEEDO.LMEKAFBBMGM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KHEPAIEFEOO FAGMGGJEEDO)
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
		if (!LMEKAFBBMGM.Equals(FAGMGGJEEDO.LMEKAFBBMGM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		LMEKAFBBMGM.WriteTo(ref PIDKCNDGKEF, LPALMDMADNP);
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
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		num ^= LMEKAFBBMGM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
