using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class HKGFMLAFBLD : IMessage<HKGFMLAFBLD>, IMessage, IEquatable<HKGFMLAFBLD>, IDeepCloneable<HKGFMLAFBLD>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class LCPMMOPDKFA
	{
		public sealed class GJDPDBCNIMG : IMessage<GJDPDBCNIMG>, IMessage, IEquatable<GJDPDBCNIMG>, IDeepCloneable<GJDPDBCNIMG>, IBufferMessage
		{
			private static readonly MessageParser<GJDPDBCNIMG> MMNJJHHIGGP = new MessageParser<GJDPDBCNIMG>(() => new GJDPDBCNIMG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GNHJLGGAJLC = 1;

			private uint JPIJPDELMIH;

			public const int ILOFBHPLBBG = 2;

			private uint ELIBGAHPFCG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<GJDPDBCNIMG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HKGFMLAFBLD.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint GPBJEJBJEGD
			{
				get
				{
					return JPIJPDELMIH;
				}
				set
				{
					JPIJPDELMIH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint HOLIDAEJFGH
			{
				get
				{
					return ELIBGAHPFCG;
				}
				set
				{
					ELIBGAHPFCG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (GPBJEJBJEGD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(GPBJEJBJEGD);
				}
				if (HOLIDAEJFGH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(HOLIDAEJFGH);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GJDPDBCNIMG(GJDPDBCNIMG FAGMGGJEEDO)
				: this()
			{
				JPIJPDELMIH = FAGMGGJEEDO.JPIJPDELMIH;
				ELIBGAHPFCG = FAGMGGJEEDO.ELIBGAHPFCG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GJDPDBCNIMG);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(GJDPDBCNIMG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.GPBJEJBJEGD != 0)
					{
						GPBJEJBJEGD = FAGMGGJEEDO.GPBJEJBJEGD;
					}
					if (FAGMGGJEEDO.HOLIDAEJFGH != 0)
					{
						HOLIDAEJFGH = FAGMGGJEEDO.HOLIDAEJFGH;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(GJDPDBCNIMG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GPBJEJBJEGD != FAGMGGJEEDO.GPBJEJBJEGD)
				{
					return false;
				}
				if (HOLIDAEJFGH != FAGMGGJEEDO.HOLIDAEJFGH)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (GPBJEJBJEGD != 0)
				{
					num ^= GPBJEJBJEGD.GetHashCode();
				}
				if (HOLIDAEJFGH != 0)
				{
					num ^= HOLIDAEJFGH.GetHashCode();
				}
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
				if (GPBJEJBJEGD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GPBJEJBJEGD);
				}
				if (HOLIDAEJFGH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HOLIDAEJFGH);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GJDPDBCNIMG()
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
						GPBJEJBJEGD = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						HOLIDAEJFGH = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GJDPDBCNIMG Clone()
			{
				return new GJDPDBCNIMG(this);
			}
		}

		public sealed class EEAGOLPFLKI : IMessage<EEAGOLPFLKI>, IMessage, IEquatable<EEAGOLPFLKI>, IDeepCloneable<EEAGOLPFLKI>, IBufferMessage
		{
			private static readonly MessageParser<EEAGOLPFLKI> MMNJJHHIGGP = new MessageParser<EEAGOLPFLKI>(() => new EEAGOLPFLKI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int IBBIHMDJMON = 1;

			private uint PCFPMIJGFPO;

			public const int OPOHMACJLAP = 2;

			private uint CHEDMKLEJMF;

			public const int BPMPEBBKEPG = 3;

			private int CFLEHAAKCAO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<EEAGOLPFLKI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HKGFMLAFBLD.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NJAPFKJDJBP
			{
				get
				{
					return PCFPMIJGFPO;
				}
				set
				{
					PCFPMIJGFPO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint EABCNPHHAGM
			{
				get
				{
					return CHEDMKLEJMF;
				}
				set
				{
					CHEDMKLEJMF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int BJCIDJFDBED
			{
				get
				{
					return CFLEHAAKCAO;
				}
				set
				{
					CFLEHAAKCAO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(EEAGOLPFLKI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NJAPFKJDJBP != 0)
					{
						NJAPFKJDJBP = FAGMGGJEEDO.NJAPFKJDJBP;
					}
					if (FAGMGGJEEDO.EABCNPHHAGM != 0)
					{
						EABCNPHHAGM = FAGMGGJEEDO.EABCNPHHAGM;
					}
					if (FAGMGGJEEDO.BJCIDJFDBED != 0)
					{
						BJCIDJFDBED = FAGMGGJEEDO.BJCIDJFDBED;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(EEAGOLPFLKI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NJAPFKJDJBP != FAGMGGJEEDO.NJAPFKJDJBP)
				{
					return false;
				}
				if (EABCNPHHAGM != FAGMGGJEEDO.EABCNPHHAGM)
				{
					return false;
				}
				if (BJCIDJFDBED != FAGMGGJEEDO.BJCIDJFDBED)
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
				if (NJAPFKJDJBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NJAPFKJDJBP);
				}
				if (EABCNPHHAGM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EABCNPHHAGM);
				}
				if (BJCIDJFDBED != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BJCIDJFDBED);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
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
						NJAPFKJDJBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						EABCNPHHAGM = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						BJCIDJFDBED = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NJAPFKJDJBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(NJAPFKJDJBP);
				}
				if (EABCNPHHAGM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(EABCNPHHAGM);
				}
				if (BJCIDJFDBED != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt32(BJCIDJFDBED);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EEAGOLPFLKI()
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
				if (NJAPFKJDJBP != 0)
				{
					num ^= NJAPFKJDJBP.GetHashCode();
				}
				if (EABCNPHHAGM != 0)
				{
					num ^= EABCNPHHAGM.GetHashCode();
				}
				if (BJCIDJFDBED != 0)
				{
					num ^= BJCIDJFDBED.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EEAGOLPFLKI Clone()
			{
				return new EEAGOLPFLKI(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EEAGOLPFLKI(EEAGOLPFLKI FAGMGGJEEDO)
				: this()
			{
				PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO;
				CHEDMKLEJMF = FAGMGGJEEDO.CHEDMKLEJMF;
				CFLEHAAKCAO = FAGMGGJEEDO.CFLEHAAKCAO;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EEAGOLPFLKI);
			}
		}
	}

	private static readonly MessageParser<HKGFMLAFBLD> MMNJJHHIGGP = new MessageParser<HKGFMLAFBLD>(() => new HKGFMLAFBLD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int DCPNIIOJOCH = 2;

	private uint APNMEOPBCKI;

	public const int IEDKFAIIGKH = 3;

	private bool LNJJPEFOBKE;

	public const int NOMLOFEHAPB = 4;

	private ulong FHNHJIAGHHC;

	public const int GGKFBHKANLA = 5;

	private uint ANIGEPFCIAD;

	public const int MGOBGABJPAH = 6;

	private uint ECDFHGINCPC;

	public const int OECAILGDAMM = 7;

	private uint CNCONOPMGFL;

	public const int KKJHBHBHHGC = 13;

	private uint EJANLFAKBLK;

	public const int ANIDOMCLKGB = 14;

	private LCPMMOPDKFA.GJDPDBCNIMG EOADFEAGNCI;

	public const int ALMHKFKCCJF = 16;

	private uint EFLDFLLMAEL;

	public const int KCJODFFMIPI = 17;

	private uint BHKAJNDIHDL;

	public const int KCEKMDJNAAF = 18;

	private static readonly FieldCodec<ENFPJPJMJLF> DEPCDONGDPI = FieldCodec.ForMessage(146u, ENFPJPJMJLF.IDHIIDONIOL);

	private readonly RepeatedField<ENFPJPJMJLF> EPHMCLEDEOJ = new RepeatedField<ENFPJPJMJLF>();

	public const int GLMIAPIAEBA = 19;

	private static readonly FieldCodec<uint> BKEBAHHIEAN = FieldCodec.ForUInt32(154u);

	private readonly RepeatedField<uint> JIDDEOFMKGO = new RepeatedField<uint>();

	public const int JDEMFFCNCFD = 20;

	private ulong FNJBMBBMFMD;

	public const int JAHJFCEMCOJ = 21;

	private uint JBNAALBJGJI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HKGFMLAFBLD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong HOHEFNPLCLH
	{
		get
		{
			return FHNHJIAGHHC;
		}
		set
		{
			FHNHJIAGHHC = value;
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
	public uint DOHLBIOGOFE
	{
		get
		{
			return CNCONOPMGFL;
		}
		set
		{
			CNCONOPMGFL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBMPCABEPHF
	{
		get
		{
			return EJANLFAKBLK;
		}
		set
		{
			EJANLFAKBLK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCPMMOPDKFA.GJDPDBCNIMG IIGBFHAFENI
	{
		get
		{
			return EOADFEAGNCI;
		}
		set
		{
			EOADFEAGNCI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HEECFABCDKB
	{
		get
		{
			return EFLDFLLMAEL;
		}
		set
		{
			EFLDFLLMAEL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LDILEAJFHPL
	{
		get
		{
			return BHKAJNDIHDL;
		}
		set
		{
			BHKAJNDIHDL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ENFPJPJMJLF> JGCOEOHEJLP => EPHMCLEDEOJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> IGBELGCFMFK => JIDDEOFMKGO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong MGCIMBFOPEC
	{
		get
		{
			return FNJBMBBMFMD;
		}
		set
		{
			FNJBMBBMFMD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AIDPJEAJFIO
	{
		get
		{
			return JBNAALBJGJI;
		}
		set
		{
			JBNAALBJGJI = value;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AEKKIFDNCHB = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				HOHEFNPLCLH = NJLELAOLJLP.ReadUInt64();
				break;
			case 40u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				DOHLBIOGOFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				OBMPCABEPHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				if (EOADFEAGNCI == null)
				{
					IIGBFHAFENI = new LCPMMOPDKFA.GJDPDBCNIMG();
				}
				NJLELAOLJLP.ReadMessage(IIGBFHAFENI);
				break;
			case 128u:
				HEECFABCDKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				LDILEAJFHPL = NJLELAOLJLP.ReadUInt32();
				break;
			case 146u:
				EPHMCLEDEOJ.AddEntriesFrom(ref NJLELAOLJLP, DEPCDONGDPI);
				break;
			case 152u:
			case 154u:
				JIDDEOFMKGO.AddEntriesFrom(ref NJLELAOLJLP, BKEBAHHIEAN);
				break;
			case 160u:
				MGCIMBFOPEC = NJLELAOLJLP.ReadUInt64();
				break;
			case 168u:
				AIDPJEAJFIO = NJLELAOLJLP.ReadUInt32();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HKGFMLAFBLD FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.AEKKIFDNCHB)
		{
			AEKKIFDNCHB = FAGMGGJEEDO.AEKKIFDNCHB;
		}
		if (FAGMGGJEEDO.HOHEFNPLCLH != 0L)
		{
			HOHEFNPLCLH = FAGMGGJEEDO.HOHEFNPLCLH;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.DOHLBIOGOFE != 0)
		{
			DOHLBIOGOFE = FAGMGGJEEDO.DOHLBIOGOFE;
		}
		if (FAGMGGJEEDO.OBMPCABEPHF != 0)
		{
			OBMPCABEPHF = FAGMGGJEEDO.OBMPCABEPHF;
		}
		if (FAGMGGJEEDO.EOADFEAGNCI != null)
		{
			if (EOADFEAGNCI == null)
			{
				IIGBFHAFENI = new LCPMMOPDKFA.GJDPDBCNIMG();
			}
			IIGBFHAFENI.MergeFrom(FAGMGGJEEDO.IIGBFHAFENI);
		}
		if (FAGMGGJEEDO.HEECFABCDKB != 0)
		{
			HEECFABCDKB = FAGMGGJEEDO.HEECFABCDKB;
		}
		if (FAGMGGJEEDO.LDILEAJFHPL != 0)
		{
			LDILEAJFHPL = FAGMGGJEEDO.LDILEAJFHPL;
		}
		EPHMCLEDEOJ.Add(FAGMGGJEEDO.EPHMCLEDEOJ);
		JIDDEOFMKGO.Add(FAGMGGJEEDO.JIDDEOFMKGO);
		if (FAGMGGJEEDO.MGCIMBFOPEC != 0L)
		{
			MGCIMBFOPEC = FAGMGGJEEDO.MGCIMBFOPEC;
		}
		if (FAGMGGJEEDO.AIDPJEAJFIO != 0)
		{
			AIDPJEAJFIO = FAGMGGJEEDO.AIDPJEAJFIO;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (AEKKIFDNCHB)
		{
			num += 2;
		}
		if (HOHEFNPLCLH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(HOHEFNPLCLH);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (DOHLBIOGOFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOHLBIOGOFE);
		}
		if (OBMPCABEPHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBMPCABEPHF);
		}
		if (EOADFEAGNCI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IIGBFHAFENI);
		}
		if (HEECFABCDKB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HEECFABCDKB);
		}
		if (LDILEAJFHPL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LDILEAJFHPL);
		}
		num += EPHMCLEDEOJ.CalculateSize(DEPCDONGDPI);
		num += JIDDEOFMKGO.CalculateSize(BKEBAHHIEAN);
		if (MGCIMBFOPEC != 0L)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(MGCIMBFOPEC);
		}
		if (AIDPJEAJFIO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AIDPJEAJFIO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (AEKKIFDNCHB)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(AEKKIFDNCHB);
		}
		if (HOHEFNPLCLH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(HOHEFNPLCLH);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (DOHLBIOGOFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(DOHLBIOGOFE);
		}
		if (OBMPCABEPHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(OBMPCABEPHF);
		}
		if (EOADFEAGNCI != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(IIGBFHAFENI);
		}
		if (HEECFABCDKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(HEECFABCDKB);
		}
		if (LDILEAJFHPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(LDILEAJFHPL);
		}
		EPHMCLEDEOJ.WriteTo(ref PIDKCNDGKEF, DEPCDONGDPI);
		JIDDEOFMKGO.WriteTo(ref PIDKCNDGKEF, BKEBAHHIEAN);
		if (MGCIMBFOPEC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt64(MGCIMBFOPEC);
		}
		if (AIDPJEAJFIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(AIDPJEAJFIO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HKGFMLAFBLD FAGMGGJEEDO)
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
		if (AEKKIFDNCHB != FAGMGGJEEDO.AEKKIFDNCHB)
		{
			return false;
		}
		if (HOHEFNPLCLH != FAGMGGJEEDO.HOHEFNPLCLH)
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
		if (DOHLBIOGOFE != FAGMGGJEEDO.DOHLBIOGOFE)
		{
			return false;
		}
		if (OBMPCABEPHF != FAGMGGJEEDO.OBMPCABEPHF)
		{
			return false;
		}
		if (!object.Equals(IIGBFHAFENI, FAGMGGJEEDO.IIGBFHAFENI))
		{
			return false;
		}
		if (HEECFABCDKB != FAGMGGJEEDO.HEECFABCDKB)
		{
			return false;
		}
		if (LDILEAJFHPL != FAGMGGJEEDO.LDILEAJFHPL)
		{
			return false;
		}
		if (!EPHMCLEDEOJ.Equals(FAGMGGJEEDO.EPHMCLEDEOJ))
		{
			return false;
		}
		if (!JIDDEOFMKGO.Equals(FAGMGGJEEDO.JIDDEOFMKGO))
		{
			return false;
		}
		if (MGCIMBFOPEC != FAGMGGJEEDO.MGCIMBFOPEC)
		{
			return false;
		}
		if (AIDPJEAJFIO != FAGMGGJEEDO.AIDPJEAJFIO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKGFMLAFBLD(HKGFMLAFBLD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		LNJJPEFOBKE = FAGMGGJEEDO.LNJJPEFOBKE;
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		CNCONOPMGFL = FAGMGGJEEDO.CNCONOPMGFL;
		EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK;
		EOADFEAGNCI = ((FAGMGGJEEDO.EOADFEAGNCI != null) ? FAGMGGJEEDO.EOADFEAGNCI.Clone() : null);
		EFLDFLLMAEL = FAGMGGJEEDO.EFLDFLLMAEL;
		BHKAJNDIHDL = FAGMGGJEEDO.BHKAJNDIHDL;
		EPHMCLEDEOJ = FAGMGGJEEDO.EPHMCLEDEOJ.Clone();
		JIDDEOFMKGO = FAGMGGJEEDO.JIDDEOFMKGO.Clone();
		FNJBMBBMFMD = FAGMGGJEEDO.FNJBMBBMFMD;
		JBNAALBJGJI = FAGMGGJEEDO.JBNAALBJGJI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKGFMLAFBLD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKGFMLAFBLD Clone()
	{
		return new HKGFMLAFBLD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HKGFMLAFBLD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (AEKKIFDNCHB)
		{
			num ^= AEKKIFDNCHB.GetHashCode();
		}
		if (HOHEFNPLCLH != 0L)
		{
			num ^= HOHEFNPLCLH.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (DOHLBIOGOFE != 0)
		{
			num ^= DOHLBIOGOFE.GetHashCode();
		}
		if (OBMPCABEPHF != 0)
		{
			num ^= OBMPCABEPHF.GetHashCode();
		}
		if (EOADFEAGNCI != null)
		{
			num ^= IIGBFHAFENI.GetHashCode();
		}
		if (HEECFABCDKB != 0)
		{
			num ^= HEECFABCDKB.GetHashCode();
		}
		if (LDILEAJFHPL != 0)
		{
			num ^= LDILEAJFHPL.GetHashCode();
		}
		num ^= EPHMCLEDEOJ.GetHashCode();
		num ^= JIDDEOFMKGO.GetHashCode();
		if (MGCIMBFOPEC != 0L)
		{
			num ^= MGCIMBFOPEC.GetHashCode();
		}
		if (AIDPJEAJFIO != 0)
		{
			num ^= AIDPJEAJFIO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
