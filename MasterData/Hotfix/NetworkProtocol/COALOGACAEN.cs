using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class COALOGACAEN : IMessage<COALOGACAEN>, IMessage, IEquatable<COALOGACAEN>, IDeepCloneable<COALOGACAEN>, IBufferMessage, DJNHOCIIBMF
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class MPBAPMGFIHG
	{
		public sealed class LKPBOKJPDGH : IMessage<LKPBOKJPDGH>, IMessage, IEquatable<LKPBOKJPDGH>, IDeepCloneable<LKPBOKJPDGH>, IBufferMessage
		{
			private static readonly MessageParser<LKPBOKJPDGH> MMNJJHHIGGP = new MessageParser<LKPBOKJPDGH>(() => new LKPBOKJPDGH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KNPLGCJIAMO = 1;

			private uint FNBDIEJNGMI;

			public const int PAIMCPPOHAI = 2;

			private uint BCMPLBCHPBF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LKPBOKJPDGH> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => COALOGACAEN.AJBGJDMNCDO.NestedTypes.get_Item(0);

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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
				return Equals(FAGMGGJEEDO as LKPBOKJPDGH);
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
			public LKPBOKJPDGH Clone()
			{
				return new LKPBOKJPDGH(this);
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
			public bool Equals(LKPBOKJPDGH FAGMGGJEEDO)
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
			public LKPBOKJPDGH(LKPBOKJPDGH FAGMGGJEEDO)
				: this()
			{
				FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
				BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LKPBOKJPDGH()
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
			public void MergeFrom(LKPBOKJPDGH FAGMGGJEEDO)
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}

		public sealed class KIBMJONKCEI : IMessage<KIBMJONKCEI>, IMessage, IEquatable<KIBMJONKCEI>, IDeepCloneable<KIBMJONKCEI>, IBufferMessage
		{
			private static readonly MessageParser<KIBMJONKCEI> MMNJJHHIGGP = new MessageParser<KIBMJONKCEI>(() => new KIBMJONKCEI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LFMJNEKMGDI = 1;

			private static readonly FieldCodec<uint> DNEFMOPDOCB = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> KBHAPIKHGKH = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<KIBMJONKCEI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => COALOGACAEN.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> OPLIDCCNAGN => KBHAPIKHGKH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KIBMJONKCEI Clone()
			{
				return new KIBMJONKCEI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KIBMJONKCEI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!KBHAPIKHGKH.Equals(FAGMGGJEEDO.KBHAPIKHGKH))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(KIBMJONKCEI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					KBHAPIKHGKH.Add(FAGMGGJEEDO.KBHAPIKHGKH);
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
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						KBHAPIKHGKH.AddEntriesFrom(ref NJLELAOLJLP, DNEFMOPDOCB);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= KBHAPIKHGKH.GetHashCode();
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
				num += KBHAPIKHGKH.CalculateSize(DNEFMOPDOCB);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KIBMJONKCEI(KIBMJONKCEI FAGMGGJEEDO)
				: this()
			{
				KBHAPIKHGKH = FAGMGGJEEDO.KBHAPIKHGKH.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				KBHAPIKHGKH.WriteTo(ref PIDKCNDGKEF, DNEFMOPDOCB);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KIBMJONKCEI);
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KIBMJONKCEI()
			{
			}
		}
	}

	private static readonly MessageParser<COALOGACAEN> MMNJJHHIGGP = new MessageParser<COALOGACAEN>(() => new COALOGACAEN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KNPLGCJIAMO = 1;

	private uint FNBDIEJNGMI;

	public const int ILAOPHKIGHF = 2;

	private uint BNIKBKNGJNJ;

	public const int BMNPICOEAJA = 3;

	private static readonly FieldCodec<MPBAPMGFIHG.LKPBOKJPDGH> ECPFOGKOPEK = FieldCodec.ForMessage(26u, MPBAPMGFIHG.LKPBOKJPDGH.IDHIIDONIOL);

	private readonly RepeatedField<MPBAPMGFIHG.LKPBOKJPDGH> NPLIHBJLNOC = new RepeatedField<MPBAPMGFIHG.LKPBOKJPDGH>();

	public const int ALBLOAKGMAJ = 4;

	private static readonly FieldCodec<uint> JJDCLAHIEFI = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> GDLAINEBOOM = new RepeatedField<uint>();

	public const int HCBOEMCMNIK = 11;

	private static readonly FieldCodec<NKONNFBHNPD> CKOEIJHNFGJ = FieldCodec.ForMessage(90u, NKONNFBHNPD.IDHIIDONIOL);

	private readonly RepeatedField<NKONNFBHNPD> LIHLPDLNLLA = new RepeatedField<NKONNFBHNPD>();

	public const int JFLDBILHIJC = 5;

	private static readonly FieldCodec<uint> BJFCGCBLEPM = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> HOGKLDIBEMB = new RepeatedField<uint>();

	public const int MJLCDAEADMD = 6;

	private uint OKKGMDFAENL;

	public const int DOFLAIIDNPH = 7;

	private uint EMHDJOAKACI;

	public const int FMOBOILIDGH = 8;

	private FOGKDJMNAMG ABHMGMMCPNC;

	public const int PIKLLNBFDKC = 9;

	private static readonly MapField<uint, MPBAPMGFIHG.KIBMJONKCEI>.Codec GPIBCBJJAFO = new MapField<uint, MPBAPMGFIHG.KIBMJONKCEI>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, MPBAPMGFIHG.KIBMJONKCEI.IDHIIDONIOL), 74u);

	private readonly MapField<uint, MPBAPMGFIHG.KIBMJONKCEI> LGHBBHEDJDI = new MapField<uint, MPBAPMGFIHG.KIBMJONKCEI>();

	public const int OJFGFEKJENH = 10;

	private DJPPPCCPCFN FLKIPECAECB;

	public const int MMJLJGJKAKE = 12;

	private static readonly MapField<uint, MPIJAONDIEH>.Codec EANIAGFOHDN = new MapField<uint, MPIJAONDIEH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, MPIJAONDIEH.IDHIIDONIOL), 98u);

	private readonly MapField<uint, MPIJAONDIEH> FHDHNDEEAKF = new MapField<uint, MPIJAONDIEH>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<COALOGACAEN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint PMKJECNDEND
	{
		get
		{
			return BNIKBKNGJNJ;
		}
		set
		{
			BNIKBKNGJNJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MPBAPMGFIHG.LKPBOKJPDGH> GKKOMFKDAKI => NPLIHBJLNOC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> AHECBGOILFI => GDLAINEBOOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NKONNFBHNPD> OLNKDEBFBDK => LIHLPDLNLLA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NDHDOOMPOGJ => HOGKLDIBEMB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OPLJIBBDCDE
	{
		get
		{
			return OKKGMDFAENL;
		}
		set
		{
			OKKGMDFAENL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MFBBLNDDNGC
	{
		get
		{
			return EMHDJOAKACI;
		}
		set
		{
			EMHDJOAKACI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FOGKDJMNAMG IMDNFLHGKBL
	{
		get
		{
			return ABHMGMMCPNC;
		}
		set
		{
			ABHMGMMCPNC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, MPBAPMGFIHG.KIBMJONKCEI> GKEJEBKHJFN => LGHBBHEDJDI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJPPPCCPCFN BCFMPEICJPF
	{
		get
		{
			return FLKIPECAECB;
		}
		set
		{
			FLKIPECAECB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, MPIJAONDIEH> KPFAMBCDHCI => FHDHNDEEAKF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(COALOGACAEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
		{
			IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
		}
		if (FAGMGGJEEDO.PMKJECNDEND != 0)
		{
			PMKJECNDEND = FAGMGGJEEDO.PMKJECNDEND;
		}
		NPLIHBJLNOC.Add(FAGMGGJEEDO.NPLIHBJLNOC);
		GDLAINEBOOM.Add(FAGMGGJEEDO.GDLAINEBOOM);
		LIHLPDLNLLA.Add(FAGMGGJEEDO.LIHLPDLNLLA);
		HOGKLDIBEMB.Add(FAGMGGJEEDO.HOGKLDIBEMB);
		if (FAGMGGJEEDO.OPLJIBBDCDE != 0)
		{
			OPLJIBBDCDE = FAGMGGJEEDO.OPLJIBBDCDE;
		}
		if (FAGMGGJEEDO.MFBBLNDDNGC != 0)
		{
			MFBBLNDDNGC = FAGMGGJEEDO.MFBBLNDDNGC;
		}
		if (FAGMGGJEEDO.ABHMGMMCPNC != null)
		{
			if (ABHMGMMCPNC == null)
			{
				IMDNFLHGKBL = new FOGKDJMNAMG();
			}
			IMDNFLHGKBL.MergeFrom(FAGMGGJEEDO.IMDNFLHGKBL);
		}
		LGHBBHEDJDI.Add(FAGMGGJEEDO.LGHBBHEDJDI);
		if (FAGMGGJEEDO.FLKIPECAECB != null)
		{
			if (FLKIPECAECB == null)
			{
				BCFMPEICJPF = new DJPPPCCPCFN();
			}
			BCFMPEICJPF.MergeFrom(FAGMGGJEEDO.BCFMPEICJPF);
		}
		FHDHNDEEAKF.Add(FAGMGGJEEDO.FHDHNDEEAKF);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PMKJECNDEND = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				NPLIHBJLNOC.AddEntriesFrom(ref NJLELAOLJLP, ECPFOGKOPEK);
				break;
			case 32u:
			case 34u:
				GDLAINEBOOM.AddEntriesFrom(ref NJLELAOLJLP, JJDCLAHIEFI);
				break;
			case 40u:
			case 42u:
				HOGKLDIBEMB.AddEntriesFrom(ref NJLELAOLJLP, BJFCGCBLEPM);
				break;
			case 48u:
				OPLJIBBDCDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MFBBLNDDNGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (ABHMGMMCPNC == null)
				{
					IMDNFLHGKBL = new FOGKDJMNAMG();
				}
				NJLELAOLJLP.ReadMessage(IMDNFLHGKBL);
				break;
			case 74u:
				LGHBBHEDJDI.AddEntriesFrom(ref NJLELAOLJLP, GPIBCBJJAFO);
				break;
			case 82u:
				if (FLKIPECAECB == null)
				{
					BCFMPEICJPF = new DJPPPCCPCFN();
				}
				NJLELAOLJLP.ReadMessage(BCFMPEICJPF);
				break;
			case 90u:
				LIHLPDLNLLA.AddEntriesFrom(ref NJLELAOLJLP, CKOEIJHNFGJ);
				break;
			case 98u:
				FHDHNDEEAKF.AddEntriesFrom(ref NJLELAOLJLP, EANIAGFOHDN);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (PMKJECNDEND != 0)
		{
			num ^= PMKJECNDEND.GetHashCode();
		}
		num ^= NPLIHBJLNOC.GetHashCode();
		num ^= GDLAINEBOOM.GetHashCode();
		num ^= LIHLPDLNLLA.GetHashCode();
		num ^= HOGKLDIBEMB.GetHashCode();
		if (OPLJIBBDCDE != 0)
		{
			num ^= OPLJIBBDCDE.GetHashCode();
		}
		if (MFBBLNDDNGC != 0)
		{
			num ^= MFBBLNDDNGC.GetHashCode();
		}
		if (ABHMGMMCPNC != null)
		{
			num ^= IMDNFLHGKBL.GetHashCode();
		}
		num ^= GKEJEBKHJFN.GetHashCode();
		if (FLKIPECAECB != null)
		{
			num ^= BCFMPEICJPF.GetHashCode();
		}
		num ^= KPFAMBCDHCI.GetHashCode();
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
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		if (PMKJECNDEND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMKJECNDEND);
		}
		num += NPLIHBJLNOC.CalculateSize(ECPFOGKOPEK);
		num += GDLAINEBOOM.CalculateSize(JJDCLAHIEFI);
		num += LIHLPDLNLLA.CalculateSize(CKOEIJHNFGJ);
		num += HOGKLDIBEMB.CalculateSize(BJFCGCBLEPM);
		if (OPLJIBBDCDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPLJIBBDCDE);
		}
		if (MFBBLNDDNGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFBBLNDDNGC);
		}
		if (ABHMGMMCPNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IMDNFLHGKBL);
		}
		num += LGHBBHEDJDI.CalculateSize(GPIBCBJJAFO);
		if (FLKIPECAECB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BCFMPEICJPF);
		}
		num += FHDHNDEEAKF.CalculateSize(EANIAGFOHDN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public COALOGACAEN Clone()
	{
		return new COALOGACAEN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(COALOGACAEN FAGMGGJEEDO)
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
		if (PMKJECNDEND != FAGMGGJEEDO.PMKJECNDEND)
		{
			return false;
		}
		if (!NPLIHBJLNOC.Equals(FAGMGGJEEDO.NPLIHBJLNOC))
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
		if (!HOGKLDIBEMB.Equals(FAGMGGJEEDO.HOGKLDIBEMB))
		{
			return false;
		}
		if (OPLJIBBDCDE != FAGMGGJEEDO.OPLJIBBDCDE)
		{
			return false;
		}
		if (MFBBLNDDNGC != FAGMGGJEEDO.MFBBLNDDNGC)
		{
			return false;
		}
		if (!object.Equals(IMDNFLHGKBL, FAGMGGJEEDO.IMDNFLHGKBL))
		{
			return false;
		}
		if (!GKEJEBKHJFN.Equals(FAGMGGJEEDO.GKEJEBKHJFN))
		{
			return false;
		}
		if (!object.Equals(BCFMPEICJPF, FAGMGGJEEDO.BCFMPEICJPF))
		{
			return false;
		}
		if (!KPFAMBCDHCI.Equals(FAGMGGJEEDO.KPFAMBCDHCI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29465u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
		}
		if (PMKJECNDEND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PMKJECNDEND);
		}
		NPLIHBJLNOC.WriteTo(ref PIDKCNDGKEF, ECPFOGKOPEK);
		GDLAINEBOOM.WriteTo(ref PIDKCNDGKEF, JJDCLAHIEFI);
		HOGKLDIBEMB.WriteTo(ref PIDKCNDGKEF, BJFCGCBLEPM);
		if (OPLJIBBDCDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OPLJIBBDCDE);
		}
		if (MFBBLNDDNGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MFBBLNDDNGC);
		}
		if (ABHMGMMCPNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(IMDNFLHGKBL);
		}
		LGHBBHEDJDI.WriteTo(ref PIDKCNDGKEF, GPIBCBJJAFO);
		if (FLKIPECAECB != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(BCFMPEICJPF);
		}
		LIHLPDLNLLA.WriteTo(ref PIDKCNDGKEF, CKOEIJHNFGJ);
		FHDHNDEEAKF.WriteTo(ref PIDKCNDGKEF, EANIAGFOHDN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as COALOGACAEN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public COALOGACAEN(COALOGACAEN FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		BNIKBKNGJNJ = FAGMGGJEEDO.BNIKBKNGJNJ;
		NPLIHBJLNOC = FAGMGGJEEDO.NPLIHBJLNOC.Clone();
		GDLAINEBOOM = FAGMGGJEEDO.GDLAINEBOOM.Clone();
		LIHLPDLNLLA = FAGMGGJEEDO.LIHLPDLNLLA.Clone();
		HOGKLDIBEMB = FAGMGGJEEDO.HOGKLDIBEMB.Clone();
		OKKGMDFAENL = FAGMGGJEEDO.OKKGMDFAENL;
		EMHDJOAKACI = FAGMGGJEEDO.EMHDJOAKACI;
		ABHMGMMCPNC = ((FAGMGGJEEDO.ABHMGMMCPNC != null) ? FAGMGGJEEDO.ABHMGMMCPNC.Clone() : null);
		LGHBBHEDJDI = FAGMGGJEEDO.LGHBBHEDJDI.Clone();
		FLKIPECAECB = ((FAGMGGJEEDO.FLKIPECAECB != null) ? FAGMGGJEEDO.FLKIPECAECB.Clone() : null);
		FHDHNDEEAKF = FAGMGGJEEDO.FHDHNDEEAKF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public COALOGACAEN()
	{
	}
}
