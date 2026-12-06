using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NKLPAJHPMMD : IMessage<NKLPAJHPMMD>, IMessage, IEquatable<NKLPAJHPMMD>, IDeepCloneable<NKLPAJHPMMD>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class GNJGPIJPPIK
	{
		public sealed class DADCIFLIFIM : IMessage<DADCIFLIFIM>, IMessage, IEquatable<DADCIFLIFIM>, IDeepCloneable<DADCIFLIFIM>, IBufferMessage
		{
			private static readonly MessageParser<DADCIFLIFIM> MMNJJHHIGGP = new MessageParser<DADCIFLIFIM>(() => new DADCIFLIFIM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int OCGHPKAEPFL = 2;

			private int AADOIBGMNHK;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<DADCIFLIFIM> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NKLPAJHPMMD.AJBGJDMNCDO.NestedTypes.get_Item(0);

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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DADCIFLIFIM);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DADCIFLIFIM FAGMGGJEEDO)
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(DADCIFLIFIM FAGMGGJEEDO)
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
			public DADCIFLIFIM(DADCIFLIFIM FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DADCIFLIFIM Clone()
			{
				return new DADCIFLIFIM(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DADCIFLIFIM()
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						DNKINNAGKKE = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
		}
	}

	private static readonly MessageParser<NKLPAJHPMMD> MMNJJHHIGGP = new MessageParser<NKLPAJHPMMD>(() => new NKLPAJHPMMD());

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

	private static readonly FieldCodec<GNJGPIJPPIK.DADCIFLIFIM> HICHHOMLFNL = FieldCodec.ForMessage(50u, GNJGPIJPPIK.DADCIFLIFIM.IDHIIDONIOL);

	private readonly RepeatedField<GNJGPIJPPIK.DADCIFLIFIM> OLCLAMHHMHK = new RepeatedField<GNJGPIJPPIK.DADCIFLIFIM>();

	public const int MEDPCADHDAC = 7;

	private bool GKPIEJKMPPG;

	public const int IOCNEIKDAMD = 8;

	private MNHLDJLDAOI NGEAMMHKGEA;

	public const int FDKHLMIMDFN = 9;

	private int KNMOEHPGIFE;

	public const int GGKFBHKANLA = 10;

	private uint ANIGEPFCIAD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NKLPAJHPMMD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<GNJGPIJPPIK.DADCIFLIFIM> MHHLPMPBCDJ => OLCLAMHHMHK;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CBLHHMLLKCE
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NKLPAJHPMMD FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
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
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKLPAJHPMMD(NKLPAJHPMMD FAGMGGJEEDO)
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
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKLPAJHPMMD);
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
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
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
	public bool Equals(NKLPAJHPMMD FAGMGGJEEDO)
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
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKLPAJHPMMD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKLPAJHPMMD Clone()
	{
		return new NKLPAJHPMMD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
