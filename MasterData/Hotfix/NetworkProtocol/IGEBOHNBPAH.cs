using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IGEBOHNBPAH : IMessage<IGEBOHNBPAH>, IMessage, IEquatable<IGEBOHNBPAH>, IDeepCloneable<IGEBOHNBPAH>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class IJJGJDLCKFD
	{
		public sealed class EMHKDFAJHNL : IMessage<EMHKDFAJHNL>, IMessage, IEquatable<EMHKDFAJHNL>, IDeepCloneable<EMHKDFAJHNL>, IBufferMessage
		{
			private static readonly MessageParser<EMHKDFAJHNL> MMNJJHHIGGP = new MessageParser<EMHKDFAJHNL>(() => new EMHKDFAJHNL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private ulong NAJBBPEDLOM;

			public const int AFAHGDDEMHD = 2;

			private int OHFEHAPNGJM;

			public const int NPLDAGIPMHO = 3;

			private ulong LOGJHFKHMBL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<EMHKDFAJHNL> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => IGEBOHNBPAH.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong BJHIGAPDGBP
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
			public int JHOIKBGPPNG
			{
				get
				{
					return OHFEHAPNGJM;
				}
				set
				{
					OHFEHAPNGJM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ulong JKGLMHDDPKA
			{
				get
				{
					return LOGJHFKHMBL;
				}
				set
				{
					LOGJHFKHMBL = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
				}
				if (JHOIKBGPPNG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(JHOIKBGPPNG);
				}
				if (JKGLMHDDPKA != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt64(JKGLMHDDPKA);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			public EMHKDFAJHNL()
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(EMHKDFAJHNL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.JHOIKBGPPNG != 0)
					{
						JHOIKBGPPNG = FAGMGGJEEDO.JHOIKBGPPNG;
					}
					if (FAGMGGJEEDO.JKGLMHDDPKA != 0L)
					{
						JKGLMHDDPKA = FAGMGGJEEDO.JKGLMHDDPKA;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
				}
				if (JHOIKBGPPNG != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(JHOIKBGPPNG);
				}
				if (JKGLMHDDPKA != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(JKGLMHDDPKA);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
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
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 8u:
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
						break;
					case 16u:
						JHOIKBGPPNG = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						JKGLMHDDPKA = NJLELAOLJLP.ReadUInt64();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(EMHKDFAJHNL FAGMGGJEEDO)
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
				if (JHOIKBGPPNG != FAGMGGJEEDO.JHOIKBGPPNG)
				{
					return false;
				}
				if (JKGLMHDDPKA != FAGMGGJEEDO.JKGLMHDDPKA)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EMHKDFAJHNL Clone()
			{
				return new EMHKDFAJHNL(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EMHKDFAJHNL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0L)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (JHOIKBGPPNG != 0)
				{
					num ^= JHOIKBGPPNG.GetHashCode();
				}
				if (JKGLMHDDPKA != 0L)
				{
					num ^= JKGLMHDDPKA.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EMHKDFAJHNL(EMHKDFAJHNL FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				OHFEHAPNGJM = FAGMGGJEEDO.OHFEHAPNGJM;
				LOGJHFKHMBL = FAGMGGJEEDO.LOGJHFKHMBL;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<IGEBOHNBPAH> MMNJJHHIGGP = new MessageParser<IGEBOHNBPAH>(() => new IGEBOHNBPAH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ACNMIPFPIHA = 1;

	private static readonly MapField<ulong, string>.Codec FCILFJEHAGE = new MapField<ulong, string>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForString(18u, ""), 10u);

	private readonly MapField<ulong, string> OMFIMKMFAFL = new MapField<ulong, string>();

	public const int EBADLCGFJGN = 2;

	private static readonly FieldCodec<ulong> MCJLJNMNADN = FieldCodec.ForUInt64(18u);

	private readonly RepeatedField<ulong> DMFCNEOLHEA = new RepeatedField<ulong>();

	public const int LDEJLKKOOGP = 3;

	private static readonly MapField<ulong, bool>.Codec AMLCBFPODFC = new MapField<ulong, bool>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<ulong, bool> JCPMHMNHNMG = new MapField<ulong, bool>();

	public const int CJFBIPKBLBG = 5;

	private static readonly MapField<ulong, IJJGJDLCKFD.EMHKDFAJHNL>.Codec HPBDDFFLFLL = new MapField<ulong, IJJGJDLCKFD.EMHKDFAJHNL>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, IJJGJDLCKFD.EMHKDFAJHNL.IDHIIDONIOL), 42u);

	private readonly MapField<ulong, IJJGJDLCKFD.EMHKDFAJHNL> LIABKLJFFGL = new MapField<ulong, IJJGJDLCKFD.EMHKDFAJHNL>();

	public const int KLGOBPCNGFK = 6;

	private uint AKPPLPMFHFM;

	public const int BEIDECKDMFL = 7;

	private long MJOLOMDIFLD;

	public const int AGOPOCHBBNK = 8;

	private static readonly MapField<ulong, bool>.Codec PPDBFGGBOOF = new MapField<ulong, bool>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForBool(16u, defaultValue: false), 66u);

	private readonly MapField<ulong, bool> EGKMHBLOFKD = new MapField<ulong, bool>();

	public const int EFKAIPLJKEF = 9;

	private uint PHIBPMMPDFG;

	public const int EJNPEMGKBIJ = 10;

	private uint CDHCINDKHFE;

	public const int NIJCICBAOEB = 11;

	private bool NJGADHHBJPC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IGEBOHNBPAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SocialReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, string> ANHJMBINIJB => OMFIMKMFAFL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> GJBLEINIJBH => DMFCNEOLHEA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, bool> HFDEMACMOGG => JCPMHMNHNMG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, IJJGJDLCKFD.EMHKDFAJHNL> CEEDHLADHIH => LIABKLJFFGL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FLAGEPJPOAA
	{
		get
		{
			return AKPPLPMFHFM;
		}
		set
		{
			AKPPLPMFHFM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long APNBNKOOBCD
	{
		get
		{
			return MJOLOMDIFLD;
		}
		set
		{
			MJOLOMDIFLD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, bool> LJJPDJJKIGO => EGKMHBLOFKD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ANDCJEEHMGA
	{
		get
		{
			return PHIBPMMPDFG;
		}
		set
		{
			PHIBPMMPDFG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EKJELDGNEGF
	{
		get
		{
			return CDHCINDKHFE;
		}
		set
		{
			CDHCINDKHFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool LHLMJBHDLLJ
	{
		get
		{
			return NJGADHHBJPC;
		}
		set
		{
			NJGADHHBJPC = value;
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
				OMFIMKMFAFL.AddEntriesFrom(ref NJLELAOLJLP, FCILFJEHAGE);
				break;
			case 16u:
			case 18u:
				DMFCNEOLHEA.AddEntriesFrom(ref NJLELAOLJLP, MCJLJNMNADN);
				break;
			case 26u:
				JCPMHMNHNMG.AddEntriesFrom(ref NJLELAOLJLP, AMLCBFPODFC);
				break;
			case 42u:
				LIABKLJFFGL.AddEntriesFrom(ref NJLELAOLJLP, HPBDDFFLFLL);
				break;
			case 48u:
				FLAGEPJPOAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				APNBNKOOBCD = NJLELAOLJLP.ReadInt64();
				break;
			case 66u:
				EGKMHBLOFKD.AddEntriesFrom(ref NJLELAOLJLP, PPDBFGGBOOF);
				break;
			case 72u:
				ANDCJEEHMGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				EKJELDGNEGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				LHLMJBHDLLJ = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGEBOHNBPAH Clone()
	{
		return new IGEBOHNBPAH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ANHJMBINIJB.GetHashCode();
		num ^= DMFCNEOLHEA.GetHashCode();
		num ^= HFDEMACMOGG.GetHashCode();
		num ^= CEEDHLADHIH.GetHashCode();
		if (FLAGEPJPOAA != 0)
		{
			num ^= FLAGEPJPOAA.GetHashCode();
		}
		if (APNBNKOOBCD != 0L)
		{
			num ^= APNBNKOOBCD.GetHashCode();
		}
		num ^= LJJPDJJKIGO.GetHashCode();
		if (ANDCJEEHMGA != 0)
		{
			num ^= ANDCJEEHMGA.GetHashCode();
		}
		if (EKJELDGNEGF != 0)
		{
			num ^= EKJELDGNEGF.GetHashCode();
		}
		if (LHLMJBHDLLJ)
		{
			num ^= LHLMJBHDLLJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGEBOHNBPAH()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IGEBOHNBPAH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IGEBOHNBPAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OMFIMKMFAFL.Add(FAGMGGJEEDO.OMFIMKMFAFL);
			DMFCNEOLHEA.Add(FAGMGGJEEDO.DMFCNEOLHEA);
			JCPMHMNHNMG.Add(FAGMGGJEEDO.JCPMHMNHNMG);
			LIABKLJFFGL.Add(FAGMGGJEEDO.LIABKLJFFGL);
			if (FAGMGGJEEDO.FLAGEPJPOAA != 0)
			{
				FLAGEPJPOAA = FAGMGGJEEDO.FLAGEPJPOAA;
			}
			if (FAGMGGJEEDO.APNBNKOOBCD != 0L)
			{
				APNBNKOOBCD = FAGMGGJEEDO.APNBNKOOBCD;
			}
			EGKMHBLOFKD.Add(FAGMGGJEEDO.EGKMHBLOFKD);
			if (FAGMGGJEEDO.ANDCJEEHMGA != 0)
			{
				ANDCJEEHMGA = FAGMGGJEEDO.ANDCJEEHMGA;
			}
			if (FAGMGGJEEDO.EKJELDGNEGF != 0)
			{
				EKJELDGNEGF = FAGMGGJEEDO.EKJELDGNEGF;
			}
			if (FAGMGGJEEDO.LHLMJBHDLLJ)
			{
				LHLMJBHDLLJ = FAGMGGJEEDO.LHLMJBHDLLJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IGEBOHNBPAH(IGEBOHNBPAH FAGMGGJEEDO)
		: this()
	{
		OMFIMKMFAFL = FAGMGGJEEDO.OMFIMKMFAFL.Clone();
		DMFCNEOLHEA = FAGMGGJEEDO.DMFCNEOLHEA.Clone();
		JCPMHMNHNMG = FAGMGGJEEDO.JCPMHMNHNMG.Clone();
		LIABKLJFFGL = FAGMGGJEEDO.LIABKLJFFGL.Clone();
		AKPPLPMFHFM = FAGMGGJEEDO.AKPPLPMFHFM;
		MJOLOMDIFLD = FAGMGGJEEDO.MJOLOMDIFLD;
		EGKMHBLOFKD = FAGMGGJEEDO.EGKMHBLOFKD.Clone();
		PHIBPMMPDFG = FAGMGGJEEDO.PHIBPMMPDFG;
		CDHCINDKHFE = FAGMGGJEEDO.CDHCINDKHFE;
		NJGADHHBJPC = FAGMGGJEEDO.NJGADHHBJPC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IGEBOHNBPAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ANHJMBINIJB.Equals(FAGMGGJEEDO.ANHJMBINIJB))
		{
			return false;
		}
		if (!DMFCNEOLHEA.Equals(FAGMGGJEEDO.DMFCNEOLHEA))
		{
			return false;
		}
		if (!HFDEMACMOGG.Equals(FAGMGGJEEDO.HFDEMACMOGG))
		{
			return false;
		}
		if (!CEEDHLADHIH.Equals(FAGMGGJEEDO.CEEDHLADHIH))
		{
			return false;
		}
		if (FLAGEPJPOAA != FAGMGGJEEDO.FLAGEPJPOAA)
		{
			return false;
		}
		if (APNBNKOOBCD != FAGMGGJEEDO.APNBNKOOBCD)
		{
			return false;
		}
		if (!LJJPDJJKIGO.Equals(FAGMGGJEEDO.LJJPDJJKIGO))
		{
			return false;
		}
		if (ANDCJEEHMGA != FAGMGGJEEDO.ANDCJEEHMGA)
		{
			return false;
		}
		if (EKJELDGNEGF != FAGMGGJEEDO.EKJELDGNEGF)
		{
			return false;
		}
		if (LHLMJBHDLLJ != FAGMGGJEEDO.LHLMJBHDLLJ)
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
		num += OMFIMKMFAFL.CalculateSize(FCILFJEHAGE);
		num += DMFCNEOLHEA.CalculateSize(MCJLJNMNADN);
		num += JCPMHMNHNMG.CalculateSize(AMLCBFPODFC);
		num += LIABKLJFFGL.CalculateSize(HPBDDFFLFLL);
		if (FLAGEPJPOAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLAGEPJPOAA);
		}
		if (APNBNKOOBCD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(APNBNKOOBCD);
		}
		num += EGKMHBLOFKD.CalculateSize(PPDBFGGBOOF);
		if (ANDCJEEHMGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANDCJEEHMGA);
		}
		if (EKJELDGNEGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKJELDGNEGF);
		}
		if (LHLMJBHDLLJ)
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OMFIMKMFAFL.WriteTo(ref PIDKCNDGKEF, FCILFJEHAGE);
		DMFCNEOLHEA.WriteTo(ref PIDKCNDGKEF, MCJLJNMNADN);
		JCPMHMNHNMG.WriteTo(ref PIDKCNDGKEF, AMLCBFPODFC);
		LIABKLJFFGL.WriteTo(ref PIDKCNDGKEF, HPBDDFFLFLL);
		if (FLAGEPJPOAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FLAGEPJPOAA);
		}
		if (APNBNKOOBCD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt64(APNBNKOOBCD);
		}
		EGKMHBLOFKD.WriteTo(ref PIDKCNDGKEF, PPDBFGGBOOF);
		if (ANDCJEEHMGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(ANDCJEEHMGA);
		}
		if (EKJELDGNEGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(EKJELDGNEGF);
		}
		if (LHLMJBHDLLJ)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(LHLMJBHDLLJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
