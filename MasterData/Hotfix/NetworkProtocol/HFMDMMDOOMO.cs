using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HFMDMMDOOMO : IMessage<HFMDMMDOOMO>, IMessage, IEquatable<HFMDMMDOOMO>, IDeepCloneable<HFMDMMDOOMO>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class IFACELONOPO
	{
		public sealed class AIMHJKLJOGG : IMessage<AIMHJKLJOGG>, IMessage, IEquatable<AIMHJKLJOGG>, IDeepCloneable<AIMHJKLJOGG>, IBufferMessage
		{
			private static readonly MessageParser<AIMHJKLJOGG> MMNJJHHIGGP = new MessageParser<AIMHJKLJOGG>(() => new AIMHJKLJOGG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int OCGHPKAEPFL = 2;

			private int AADOIBGMNHK;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<AIMHJKLJOGG> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => HFMDMMDOOMO.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BJHIGAPDGBP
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
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(AIMHJKLJOGG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.DNKINNAGKKE != 0)
					{
						DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(AIMHJKLJOGG FAGMGGJEEDO)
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
				if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AIMHJKLJOGG Clone()
			{
				return new AIMHJKLJOGG(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AIMHJKLJOGG()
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as AIMHJKLJOGG);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						DNKINNAGKKE = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AIMHJKLJOGG(AIMHJKLJOGG FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<HFMDMMDOOMO> MMNJJHHIGGP = new MessageParser<HFMDMMDOOMO>(() => new HFMDMMDOOMO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DPFHIFBOMON = 2;

	private uint MPDGFGNCCCF;

	public const int DCADEEJFFHE = 3;

	private string EBBOMNENJGD = "";

	public const int KFCPKKOMDBD = 4;

	private uint FDBKCDIOHJO;

	public const int CDIKEFLMNFE = 6;

	private static readonly FieldCodec<IFACELONOPO.AIMHJKLJOGG> HICHHOMLFNL = FieldCodec.ForMessage(50u, IFACELONOPO.AIMHJKLJOGG.IDHIIDONIOL);

	private readonly RepeatedField<IFACELONOPO.AIMHJKLJOGG> OLCLAMHHMHK = new RepeatedField<IFACELONOPO.AIMHJKLJOGG>();

	public const int MEDPCADHDAC = 7;

	private bool GKPIEJKMPPG;

	public const int IOCNEIKDAMD = 8;

	private MNHLDJLDAOI NGEAMMHKGEA;

	public const int FDKHLMIMDFN = 9;

	private int KNMOEHPGIFE;

	public const int LHJBCCHLLHB = 10;

	private int OABFILPBLDD;

	public const int BIEOJOFPEEH = 11;

	private static readonly FieldCodec<OHMAJCJCOIM> MHMDCOCEGBC = FieldCodec.ForMessage(90u, OHMAJCJCOIM.IDHIIDONIOL);

	private readonly RepeatedField<OHMAJCJCOIM> MJOHDLJGANJ = new RepeatedField<OHMAJCJCOIM>();

	public const int GGKFBHKANLA = 12;

	private int ANIGEPFCIAD;

	public const int NDJFAICGGJK = 13;

	private uint EODHEIMLPEB;

	public const int BCPKCEDHGGJ = 14;

	private uint EGLNNNHHNDL;

	public const int ALODHOIHHLN = 15;

	private uint NJPKMOIPKNI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HFMDMMDOOMO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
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
	public uint NDOJOCLFNJM
	{
		get
		{
			return MPDGFGNCCCF;
		}
		set
		{
			MPDGFGNCCCF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string HLOBBFGOMMH
	{
		get
		{
			return EBBOMNENJGD;
		}
		set
		{
			EBBOMNENJGD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EJNJEKKMDMC
	{
		get
		{
			return FDBKCDIOHJO;
		}
		set
		{
			FDBKCDIOHJO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<IFACELONOPO.AIMHJKLJOGG> MHHLPMPBCDJ => OLCLAMHHMHK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MKJDFKIMDGP
	{
		get
		{
			return GKPIEJKMPPG;
		}
		set
		{
			GKPIEJKMPPG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MNHLDJLDAOI GHIPOLPKFCB
	{
		get
		{
			return NGEAMMHKGEA;
		}
		set
		{
			NGEAMMHKGEA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OHMAJCJCOIM> DIKIAIPKKEG => MJOHDLJGANJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JPFPCPPNPIH
	{
		get
		{
			return EODHEIMLPEB;
		}
		set
		{
			EODHEIMLPEB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IMCLHANGPAJ
	{
		get
		{
			return EGLNNNHHNDL;
		}
		set
		{
			EGLNNNHHNDL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MGHHIKEPMBM
	{
		get
		{
			return NJPKMOIPKNI;
		}
		set
		{
			NJPKMOIPKNI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HFMDMMDOOMO(HFMDMMDOOMO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MPDGFGNCCCF = FAGMGGJEEDO.MPDGFGNCCCF;
		EBBOMNENJGD = FAGMGGJEEDO.EBBOMNENJGD;
		FDBKCDIOHJO = FAGMGGJEEDO.FDBKCDIOHJO;
		OLCLAMHHMHK = FAGMGGJEEDO.OLCLAMHHMHK.Clone();
		GKPIEJKMPPG = FAGMGGJEEDO.GKPIEJKMPPG;
		NGEAMMHKGEA = FAGMGGJEEDO.NGEAMMHKGEA;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		MJOHDLJGANJ = FAGMGGJEEDO.MJOHDLJGANJ.Clone();
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		EODHEIMLPEB = FAGMGGJEEDO.EODHEIMLPEB;
		EGLNNNHHNDL = FAGMGGJEEDO.EGLNNNHHNDL;
		NJPKMOIPKNI = FAGMGGJEEDO.NJPKMOIPKNI;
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HFMDMMDOOMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NDOJOCLFNJM != 0)
			{
				NDOJOCLFNJM = FAGMGGJEEDO.NDOJOCLFNJM;
			}
			if (FAGMGGJEEDO.HLOBBFGOMMH.Length != 0)
			{
				HLOBBFGOMMH = FAGMGGJEEDO.HLOBBFGOMMH;
			}
			if (FAGMGGJEEDO.EJNJEKKMDMC != 0)
			{
				EJNJEKKMDMC = FAGMGGJEEDO.EJNJEKKMDMC;
			}
			OLCLAMHHMHK.Add(FAGMGGJEEDO.OLCLAMHHMHK);
			if (FAGMGGJEEDO.MKJDFKIMDGP)
			{
				MKJDFKIMDGP = FAGMGGJEEDO.MKJDFKIMDGP;
			}
			if (FAGMGGJEEDO.GHIPOLPKFCB != MNHLDJLDAOI.DefaultCoverType)
			{
				GHIPOLPKFCB = FAGMGGJEEDO.GHIPOLPKFCB;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.BFNMHCFDELN != 0)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			MJOHDLJGANJ.Add(FAGMGGJEEDO.MJOHDLJGANJ);
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.JPFPCPPNPIH != 0)
			{
				JPFPCPPNPIH = FAGMGGJEEDO.JPFPCPPNPIH;
			}
			if (FAGMGGJEEDO.IMCLHANGPAJ != 0)
			{
				IMCLHANGPAJ = FAGMGGJEEDO.IMCLHANGPAJ;
			}
			if (FAGMGGJEEDO.MGHHIKEPMBM != 0)
			{
				MGHHIKEPMBM = FAGMGGJEEDO.MGHHIKEPMBM;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NDOJOCLFNJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				HLOBBFGOMMH = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				EJNJEKKMDMC = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				OLCLAMHHMHK.AddEntriesFrom(ref NJLELAOLJLP, HICHHOMLFNL);
				break;
			case 56u:
				MKJDFKIMDGP = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				GHIPOLPKFCB = (MNHLDJLDAOI)NJLELAOLJLP.ReadEnum();
				break;
			case 72u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadInt32();
				break;
			case 80u:
				BFNMHCFDELN = NJLELAOLJLP.ReadInt32();
				break;
			case 90u:
				MJOHDLJGANJ.AddEntriesFrom(ref NJLELAOLJLP, MHMDCOCEGBC);
				break;
			case 96u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadInt32();
				break;
			case 104u:
				JPFPCPPNPIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				IMCLHANGPAJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				MGHHIKEPMBM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NDOJOCLFNJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NDOJOCLFNJM);
		}
		if (HLOBBFGOMMH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HLOBBFGOMMH);
		}
		if (EJNJEKKMDMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EJNJEKKMDMC);
		}
		OLCLAMHHMHK.WriteTo(ref PIDKCNDGKEF, HICHHOMLFNL);
		if (MKJDFKIMDGP)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(MKJDFKIMDGP);
		}
		if (GHIPOLPKFCB != MNHLDJLDAOI.DefaultCoverType)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteEnum((int)GHIPOLPKFCB);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(NIGNAOPNOIE);
		}
		if (BFNMHCFDELN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(BFNMHCFDELN);
		}
		MJOHDLJGANJ.WriteTo(ref PIDKCNDGKEF, MHMDCOCEGBC);
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt32(CBLHHMLLKCE);
		}
		if (JPFPCPPNPIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(JPFPCPPNPIH);
		}
		if (IMCLHANGPAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(IMCLHANGPAJ);
		}
		if (MGHHIKEPMBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(MGHHIKEPMBM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HFMDMMDOOMO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFMDMMDOOMO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFMDMMDOOMO Clone()
	{
		return new HFMDMMDOOMO(this);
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
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NDOJOCLFNJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDOJOCLFNJM);
		}
		if (HLOBBFGOMMH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HLOBBFGOMMH);
		}
		if (EJNJEKKMDMC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJNJEKKMDMC);
		}
		num += OLCLAMHHMHK.CalculateSize(HICHHOMLFNL);
		if (MKJDFKIMDGP)
		{
			num += 2;
		}
		if (GHIPOLPKFCB != MNHLDJLDAOI.DefaultCoverType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GHIPOLPKFCB);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NIGNAOPNOIE);
		}
		if (BFNMHCFDELN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BFNMHCFDELN);
		}
		num += MJOHDLJGANJ.CalculateSize(MHMDCOCEGBC);
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CBLHHMLLKCE);
		}
		if (JPFPCPPNPIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPFPCPPNPIH);
		}
		if (IMCLHANGPAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMCLHANGPAJ);
		}
		if (MGHHIKEPMBM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGHHIKEPMBM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HFMDMMDOOMO FAGMGGJEEDO)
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
		if (NDOJOCLFNJM != FAGMGGJEEDO.NDOJOCLFNJM)
		{
			return false;
		}
		if (HLOBBFGOMMH != FAGMGGJEEDO.HLOBBFGOMMH)
		{
			return false;
		}
		if (EJNJEKKMDMC != FAGMGGJEEDO.EJNJEKKMDMC)
		{
			return false;
		}
		if (!OLCLAMHHMHK.Equals(FAGMGGJEEDO.OLCLAMHHMHK))
		{
			return false;
		}
		if (MKJDFKIMDGP != FAGMGGJEEDO.MKJDFKIMDGP)
		{
			return false;
		}
		if (GHIPOLPKFCB != FAGMGGJEEDO.GHIPOLPKFCB)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (!MJOHDLJGANJ.Equals(FAGMGGJEEDO.MJOHDLJGANJ))
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (JPFPCPPNPIH != FAGMGGJEEDO.JPFPCPPNPIH)
		{
			return false;
		}
		if (IMCLHANGPAJ != FAGMGGJEEDO.IMCLHANGPAJ)
		{
			return false;
		}
		if (MGHHIKEPMBM != FAGMGGJEEDO.MGHHIKEPMBM)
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
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NDOJOCLFNJM != 0)
		{
			num ^= NDOJOCLFNJM.GetHashCode();
		}
		if (HLOBBFGOMMH.Length != 0)
		{
			num ^= HLOBBFGOMMH.GetHashCode();
		}
		if (EJNJEKKMDMC != 0)
		{
			num ^= EJNJEKKMDMC.GetHashCode();
		}
		num ^= OLCLAMHHMHK.GetHashCode();
		if (MKJDFKIMDGP)
		{
			num ^= MKJDFKIMDGP.GetHashCode();
		}
		if (GHIPOLPKFCB != MNHLDJLDAOI.DefaultCoverType)
		{
			num ^= GHIPOLPKFCB.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (BFNMHCFDELN != 0)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		num ^= MJOHDLJGANJ.GetHashCode();
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (JPFPCPPNPIH != 0)
		{
			num ^= JPFPCPPNPIH.GetHashCode();
		}
		if (IMCLHANGPAJ != 0)
		{
			num ^= IMCLHANGPAJ.GetHashCode();
		}
		if (MGHHIKEPMBM != 0)
		{
			num ^= MGHHIKEPMBM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
