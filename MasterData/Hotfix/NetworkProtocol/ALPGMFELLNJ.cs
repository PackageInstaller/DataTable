using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ALPGMFELLNJ : IMessage<ALPGMFELLNJ>, IMessage, IEquatable<ALPGMFELLNJ>, IDeepCloneable<ALPGMFELLNJ>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class COIJHPEFCPJ
	{
		public sealed class DENNMIOOFHH : IMessage<DENNMIOOFHH>, IMessage, IEquatable<DENNMIOOFHH>, IDeepCloneable<DENNMIOOFHH>, IBufferMessage
		{
			private static readonly MessageParser<DENNMIOOFHH> MMNJJHHIGGP = new MessageParser<DENNMIOOFHH>(() => new DENNMIOOFHH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KNPLGCJIAMO = 1;

			private uint FNBDIEJNGMI;

			public const int PAIMCPPOHAI = 2;

			private uint BCMPLBCHPBF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DENNMIOOFHH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => ALPGMFELLNJ.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint IDCDOBMGOKG
			{
				get
				{
					return FNBDIEJNGMI;
				}
				set
				{
					FNBDIEJNGMI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint EEKPIJAHOFK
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DENNMIOOFHH);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (IDCDOBMGOKG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
				}
				if (EEKPIJAHOFK != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(EEKPIJAHOFK);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DENNMIOOFHH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
					{
						IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
					}
					if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
					{
						EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DENNMIOOFHH Clone()
			{
				return new DENNMIOOFHH(this);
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
						IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						EEKPIJAHOFK = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DENNMIOOFHH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
				{
					return false;
				}
				if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DENNMIOOFHH(DENNMIOOFHH FAGMGGJEEDO)
				: this()
			{
				FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
				BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (IDCDOBMGOKG != 0)
				{
					num ^= IDCDOBMGOKG.GetHashCode();
				}
				if (EEKPIJAHOFK != 0)
				{
					num ^= EEKPIJAHOFK.GetHashCode();
				}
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
			public DENNMIOOFHH()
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
				if (IDCDOBMGOKG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
				}
				if (EEKPIJAHOFK != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<ALPGMFELLNJ> MMNJJHHIGGP = new MessageParser<ALPGMFELLNJ>(() => new ALPGMFELLNJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JFLDBILHIJC = 1;

	private static readonly FieldCodec<uint> BJFCGCBLEPM = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> HOGKLDIBEMB = new RepeatedField<uint>();

	public const int ALBLOAKGMAJ = 2;

	private static readonly FieldCodec<uint> JJDCLAHIEFI = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> GDLAINEBOOM = new RepeatedField<uint>();

	public const int HCBOEMCMNIK = 3;

	private static readonly FieldCodec<NKONNFBHNPD> CKOEIJHNFGJ = FieldCodec.ForMessage(26u, NKONNFBHNPD.IDHIIDONIOL);

	private readonly RepeatedField<NKONNFBHNPD> LIHLPDLNLLA = new RepeatedField<NKONNFBHNPD>();

	public const int BMNPICOEAJA = 4;

	private static readonly FieldCodec<COIJHPEFCPJ.DENNMIOOFHH> ECPFOGKOPEK = FieldCodec.ForMessage(34u, COIJHPEFCPJ.DENNMIOOFHH.IDHIIDONIOL);

	private readonly RepeatedField<COIJHPEFCPJ.DENNMIOOFHH> NPLIHBJLNOC = new RepeatedField<COIJHPEFCPJ.DENNMIOOFHH>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ALPGMFELLNJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NDHDOOMPOGJ => HOGKLDIBEMB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> AHECBGOILFI => GDLAINEBOOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NKONNFBHNPD> OLNKDEBFBDK => LIHLPDLNLLA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<COIJHPEFCPJ.DENNMIOOFHH> GKKOMFKDAKI => NPLIHBJLNOC;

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
			case 10u:
				HOGKLDIBEMB.AddEntriesFrom(ref NJLELAOLJLP, BJFCGCBLEPM);
				break;
			case 16u:
			case 18u:
				GDLAINEBOOM.AddEntriesFrom(ref NJLELAOLJLP, JJDCLAHIEFI);
				break;
			case 26u:
				LIHLPDLNLLA.AddEntriesFrom(ref NJLELAOLJLP, CKOEIJHNFGJ);
				break;
			case 34u:
				NPLIHBJLNOC.AddEntriesFrom(ref NJLELAOLJLP, ECPFOGKOPEK);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ALPGMFELLNJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += HOGKLDIBEMB.CalculateSize(BJFCGCBLEPM);
		num += GDLAINEBOOM.CalculateSize(JJDCLAHIEFI);
		num += LIHLPDLNLLA.CalculateSize(CKOEIJHNFGJ);
		num += NPLIHBJLNOC.CalculateSize(ECPFOGKOPEK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ALPGMFELLNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HOGKLDIBEMB.Equals(FAGMGGJEEDO.HOGKLDIBEMB))
		{
			return false;
		}
		if (!GDLAINEBOOM.Equals(FAGMGGJEEDO.GDLAINEBOOM))
		{
			return false;
		}
		if (!LIHLPDLNLLA.Equals(FAGMGGJEEDO.LIHLPDLNLLA))
		{
			return false;
		}
		if (!NPLIHBJLNOC.Equals(FAGMGGJEEDO.NPLIHBJLNOC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HOGKLDIBEMB.WriteTo(ref PIDKCNDGKEF, BJFCGCBLEPM);
		GDLAINEBOOM.WriteTo(ref PIDKCNDGKEF, JJDCLAHIEFI);
		LIHLPDLNLLA.WriteTo(ref PIDKCNDGKEF, CKOEIJHNFGJ);
		NPLIHBJLNOC.WriteTo(ref PIDKCNDGKEF, ECPFOGKOPEK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 22026u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HOGKLDIBEMB.GetHashCode();
		num ^= GDLAINEBOOM.GetHashCode();
		num ^= LIHLPDLNLLA.GetHashCode();
		num ^= NPLIHBJLNOC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ALPGMFELLNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HOGKLDIBEMB.Add(FAGMGGJEEDO.HOGKLDIBEMB);
			GDLAINEBOOM.Add(FAGMGGJEEDO.GDLAINEBOOM);
			LIHLPDLNLLA.Add(FAGMGGJEEDO.LIHLPDLNLLA);
			NPLIHBJLNOC.Add(FAGMGGJEEDO.NPLIHBJLNOC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ALPGMFELLNJ Clone()
	{
		return new ALPGMFELLNJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALPGMFELLNJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ALPGMFELLNJ(ALPGMFELLNJ FAGMGGJEEDO)
		: this()
	{
		HOGKLDIBEMB = FAGMGGJEEDO.HOGKLDIBEMB.Clone();
		GDLAINEBOOM = FAGMGGJEEDO.GDLAINEBOOM.Clone();
		LIHLPDLNLLA = FAGMGGJEEDO.LIHLPDLNLLA.Clone();
		NPLIHBJLNOC = FAGMGGJEEDO.NPLIHBJLNOC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
