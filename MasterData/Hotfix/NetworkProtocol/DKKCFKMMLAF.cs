using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class DKKCFKMMLAF : IMessage<DKKCFKMMLAF>, IMessage, IEquatable<DKKCFKMMLAF>, IDeepCloneable<DKKCFKMMLAF>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class LPKCJJJDEBA
	{
		public sealed class CMNPPOFODLK : IMessage<CMNPPOFODLK>, IMessage, IEquatable<CMNPPOFODLK>, IDeepCloneable<CMNPPOFODLK>, IBufferMessage
		{
			private static readonly MessageParser<CMNPPOFODLK> MMNJJHHIGGP = new MessageParser<CMNPPOFODLK>(() => new CMNPPOFODLK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KCKONBBNMJN = 1;

			private uint OPMHAAHKKDB;

			public const int KFGLCIEHOKD = 2;

			private uint AEANLKOEIGM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<CMNPPOFODLK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DKKCFKMMLAF.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint DMNFLGOJGPC
			{
				get
				{
					return OPMHAAHKKDB;
				}
				set
				{
					OPMHAAHKKDB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint IKLBJFDLLON
			{
				get
				{
					return AEANLKOEIGM;
				}
				set
				{
					AEANLKOEIGM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CMNPPOFODLK(CMNPPOFODLK FAGMGGJEEDO)
				: this()
			{
				OPMHAAHKKDB = FAGMGGJEEDO.OPMHAAHKKDB;
				AEANLKOEIGM = FAGMGGJEEDO.AEANLKOEIGM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CMNPPOFODLK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.DMNFLGOJGPC != 0)
					{
						DMNFLGOJGPC = FAGMGGJEEDO.DMNFLGOJGPC;
					}
					if (FAGMGGJEEDO.IKLBJFDLLON != 0)
					{
						IKLBJFDLLON = FAGMGGJEEDO.IKLBJFDLLON;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CMNPPOFODLK);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CMNPPOFODLK()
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
			public bool Equals(CMNPPOFODLK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (DMNFLGOJGPC != FAGMGGJEEDO.DMNFLGOJGPC)
				{
					return false;
				}
				if (IKLBJFDLLON != FAGMGGJEEDO.IKLBJFDLLON)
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
				if (DMNFLGOJGPC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DMNFLGOJGPC);
				}
				if (IKLBJFDLLON != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IKLBJFDLLON);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (DMNFLGOJGPC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(DMNFLGOJGPC);
				}
				if (IKLBJFDLLON != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(IKLBJFDLLON);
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
				if (DMNFLGOJGPC != 0)
				{
					num ^= DMNFLGOJGPC.GetHashCode();
				}
				if (IKLBJFDLLON != 0)
				{
					num ^= IKLBJFDLLON.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CMNPPOFODLK Clone()
			{
				return new CMNPPOFODLK(this);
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
						DMNFLGOJGPC = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						IKLBJFDLLON = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<DKKCFKMMLAF> MMNJJHHIGGP = new MessageParser<DKKCFKMMLAF>(() => new DKKCFKMMLAF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 11;

	private ulong NAJBBPEDLOM;

	public const int DCPNIIOJOCH = 2;

	private uint APNMEOPBCKI;

	public const int HLBAODPAFKL = 3;

	private long BKCOGPJPJMM;

	public const int IEDKFAIIGKH = 4;

	private bool LNJJPEFOBKE;

	public const int LPDMKABEHLJ = 5;

	private uint PPEKMLDDNND;

	public const int GGKFBHKANLA = 6;

	private uint ANIGEPFCIAD;

	public const int MGOBGABJPAH = 7;

	private uint ECDFHGINCPC;

	public const int BKIOHBADPJH = 8;

	private uint HHCEGEODDCL;

	public const int KHNKGAIBBEF = 10;

	private static readonly FieldCodec<ulong> EKCMHFFEMKL = FieldCodec.ForUInt64(82u);

	private readonly RepeatedField<ulong> FPAFEEAPIID = new RepeatedField<ulong>();

	public const int GLLIEGCFEOO = 12;

	private uint OIOCEDHIGOK;

	public const int KFGLCIEHOKD = 13;

	private static readonly FieldCodec<uint> IGEHBOMAKIK = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> AEANLKOEIGM = new RepeatedField<uint>();

	public const int KHOMBNCGAEC = 14;

	private LPKCJJJDEBA.CMNPPOFODLK CJBFAFDJHAA;

	public const int NBLEOLBNFKJ = 15;

	private uint BALMBFGHHHK;

	public const int HEPGOBNOPLL = 16;

	private static readonly FieldCodec<uint> BBJIHPPJDID = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> JOMDFDENHHH = new RepeatedField<uint>();

	public const int CNJNPKHOHEL = 17;

	private bool EIMAJCDDLOB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DKKCFKMMLAF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MCGAGLHLLPG
	{
		get
		{
			return APNMEOPBCKI;
		}
		set
		{
			APNMEOPBCKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PMBNHFBBLDJ
	{
		get
		{
			return BKCOGPJPJMM;
		}
		set
		{
			BKCOGPJPJMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AEKKIFDNCHB
	{
		get
		{
			return LNJJPEFOBKE;
		}
		set
		{
			LNJJPEFOBKE = value;
		}
	}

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
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ABNCCEFKMDP
	{
		get
		{
			return HHCEGEODDCL;
		}
		set
		{
			HHCEGEODDCL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> PPBLDKLONID => FPAFEEAPIID;

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public uint FALHHIGPGNG
	{
		get
		{
			return OIOCEDHIGOK;
		}
		set
		{
			OIOCEDHIGOK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IKLBJFDLLON => AEANLKOEIGM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LPKCJJJDEBA.CMNPPOFODLK NOFICKCKKKL
	{
		get
		{
			return CJBFAFDJHAA;
		}
		set
		{
			CJBFAFDJHAA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PPELAJBDGDG
	{
		get
		{
			return BALMBFGHHHK;
		}
		set
		{
			BALMBFGHHHK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NDKENKKMGNK => JOMDFDENHHH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KMNBBJDOEHN
	{
		get
		{
			return EIMAJCDDLOB;
		}
		set
		{
			EIMAJCDDLOB = value;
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
			case 16u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PMBNHFBBLDJ = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				AEKKIFDNCHB = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				ABNCCEFKMDP = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
			case 82u:
				FPAFEEAPIID.AddEntriesFrom(ref NJLELAOLJLP, EKCMHFFEMKL);
				break;
			case 88u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 96u:
				FALHHIGPGNG = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
			case 106u:
				AEANLKOEIGM.AddEntriesFrom(ref NJLELAOLJLP, IGEHBOMAKIK);
				break;
			case 114u:
				if (CJBFAFDJHAA == null)
				{
					NOFICKCKKKL = new LPKCJJJDEBA.CMNPPOFODLK();
				}
				NJLELAOLJLP.ReadMessage(NOFICKCKKKL);
				break;
			case 120u:
				PPELAJBDGDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
			case 130u:
				JOMDFDENHHH.AddEntriesFrom(ref NJLELAOLJLP, BBJIHPPJDID);
				break;
			case 136u:
				KMNBBJDOEHN = NJLELAOLJLP.ReadBool();
				break;
			}
		}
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
		return Equals(FAGMGGJEEDO as DKKCFKMMLAF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DKKCFKMMLAF()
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
	public void MergeFrom(DKKCFKMMLAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
		{
			MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
		}
		if (FAGMGGJEEDO.PMBNHFBBLDJ != 0L)
		{
			PMBNHFBBLDJ = FAGMGGJEEDO.PMBNHFBBLDJ;
		}
		if (FAGMGGJEEDO.AEKKIFDNCHB)
		{
			AEKKIFDNCHB = FAGMGGJEEDO.AEKKIFDNCHB;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.ABNCCEFKMDP != 0)
		{
			ABNCCEFKMDP = FAGMGGJEEDO.ABNCCEFKMDP;
		}
		FPAFEEAPIID.Add(FAGMGGJEEDO.FPAFEEAPIID);
		if (FAGMGGJEEDO.FALHHIGPGNG != 0)
		{
			FALHHIGPGNG = FAGMGGJEEDO.FALHHIGPGNG;
		}
		AEANLKOEIGM.Add(FAGMGGJEEDO.AEANLKOEIGM);
		if (FAGMGGJEEDO.CJBFAFDJHAA != null)
		{
			if (CJBFAFDJHAA == null)
			{
				NOFICKCKKKL = new LPKCJJJDEBA.CMNPPOFODLK();
			}
			NOFICKCKKKL.MergeFrom(FAGMGGJEEDO.NOFICKCKKKL);
		}
		if (FAGMGGJEEDO.PPELAJBDGDG != 0)
		{
			PPELAJBDGDG = FAGMGGJEEDO.PPELAJBDGDG;
		}
		JOMDFDENHHH.Add(FAGMGGJEEDO.JOMDFDENHHH);
		if (FAGMGGJEEDO.KMNBBJDOEHN)
		{
			KMNBBJDOEHN = FAGMGGJEEDO.KMNBBJDOEHN;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (PMBNHFBBLDJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(PMBNHFBBLDJ);
		}
		if (AEKKIFDNCHB)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(AEKKIFDNCHB);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (ABNCCEFKMDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(ABNCCEFKMDP);
		}
		FPAFEEAPIID.WriteTo(ref PIDKCNDGKEF, EKCMHFFEMKL);
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (FALHHIGPGNG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(FALHHIGPGNG);
		}
		AEANLKOEIGM.WriteTo(ref PIDKCNDGKEF, IGEHBOMAKIK);
		if (CJBFAFDJHAA != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(NOFICKCKKKL);
		}
		if (PPELAJBDGDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(PPELAJBDGDG);
		}
		JOMDFDENHHH.WriteTo(ref PIDKCNDGKEF, BBJIHPPJDID);
		if (KMNBBJDOEHN)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteBool(KMNBBJDOEHN);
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
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (PMBNHFBBLDJ != 0L)
		{
			num ^= PMBNHFBBLDJ.GetHashCode();
		}
		if (AEKKIFDNCHB)
		{
			num ^= AEKKIFDNCHB.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (ABNCCEFKMDP != 0)
		{
			num ^= ABNCCEFKMDP.GetHashCode();
		}
		num ^= FPAFEEAPIID.GetHashCode();
		if (FALHHIGPGNG != 0)
		{
			num ^= FALHHIGPGNG.GetHashCode();
		}
		num ^= AEANLKOEIGM.GetHashCode();
		if (CJBFAFDJHAA != null)
		{
			num ^= NOFICKCKKKL.GetHashCode();
		}
		if (PPELAJBDGDG != 0)
		{
			num ^= PPELAJBDGDG.GetHashCode();
		}
		num ^= JOMDFDENHHH.GetHashCode();
		if (KMNBBJDOEHN)
		{
			num ^= KMNBBJDOEHN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DKKCFKMMLAF FAGMGGJEEDO)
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
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (PMBNHFBBLDJ != FAGMGGJEEDO.PMBNHFBBLDJ)
		{
			return false;
		}
		if (AEKKIFDNCHB != FAGMGGJEEDO.AEKKIFDNCHB)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (ABNCCEFKMDP != FAGMGGJEEDO.ABNCCEFKMDP)
		{
			return false;
		}
		if (!FPAFEEAPIID.Equals(FAGMGGJEEDO.FPAFEEAPIID))
		{
			return false;
		}
		if (FALHHIGPGNG != FAGMGGJEEDO.FALHHIGPGNG)
		{
			return false;
		}
		if (!AEANLKOEIGM.Equals(FAGMGGJEEDO.AEANLKOEIGM))
		{
			return false;
		}
		if (!object.Equals(NOFICKCKKKL, FAGMGGJEEDO.NOFICKCKKKL))
		{
			return false;
		}
		if (PPELAJBDGDG != FAGMGGJEEDO.PPELAJBDGDG)
		{
			return false;
		}
		if (!JOMDFDENHHH.Equals(FAGMGGJEEDO.JOMDFDENHHH))
		{
			return false;
		}
		if (KMNBBJDOEHN != FAGMGGJEEDO.KMNBBJDOEHN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKKCFKMMLAF Clone()
	{
		return new DKKCFKMMLAF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (PMBNHFBBLDJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PMBNHFBBLDJ);
		}
		if (AEKKIFDNCHB)
		{
			num += 2;
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (ABNCCEFKMDP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABNCCEFKMDP);
		}
		num += FPAFEEAPIID.CalculateSize(EKCMHFFEMKL);
		if (FALHHIGPGNG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FALHHIGPGNG);
		}
		num += AEANLKOEIGM.CalculateSize(IGEHBOMAKIK);
		if (CJBFAFDJHAA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NOFICKCKKKL);
		}
		if (PPELAJBDGDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPELAJBDGDG);
		}
		num += JOMDFDENHHH.CalculateSize(BBJIHPPJDID);
		if (KMNBBJDOEHN)
		{
			num += 3;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DKKCFKMMLAF(DKKCFKMMLAF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		BKCOGPJPJMM = FAGMGGJEEDO.BKCOGPJPJMM;
		LNJJPEFOBKE = FAGMGGJEEDO.LNJJPEFOBKE;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		HHCEGEODDCL = FAGMGGJEEDO.HHCEGEODDCL;
		FPAFEEAPIID = FAGMGGJEEDO.FPAFEEAPIID.Clone();
		OIOCEDHIGOK = FAGMGGJEEDO.OIOCEDHIGOK;
		AEANLKOEIGM = FAGMGGJEEDO.AEANLKOEIGM.Clone();
		CJBFAFDJHAA = ((FAGMGGJEEDO.CJBFAFDJHAA != null) ? FAGMGGJEEDO.CJBFAFDJHAA.Clone() : null);
		BALMBFGHHHK = FAGMGGJEEDO.BALMBFGHHHK;
		JOMDFDENHHH = FAGMGGJEEDO.JOMDFDENHHH.Clone();
		EIMAJCDDLOB = FAGMGGJEEDO.EIMAJCDDLOB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
