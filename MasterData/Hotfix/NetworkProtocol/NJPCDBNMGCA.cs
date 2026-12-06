using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NJPCDBNMGCA : IMessage<NJPCDBNMGCA>, IMessage, IEquatable<NJPCDBNMGCA>, IDeepCloneable<NJPCDBNMGCA>, IBufferMessage
{
	public enum OHOGKCGEKHD
	{
		None = 0,
		EnemyParam = 10
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class IGKNODLPDEA
	{
		public enum HMNCALBPDFE
		{
			[OriginalName("BattleObjectType_Unknown")]
			Unknown,
			[OriginalName("BattleObjectType_God")]
			God,
			[OriginalName("BattleObjectType_Gun")]
			Gun,
			[OriginalName("BattleObjectType_Enemy")]
			Enemy,
			[OriginalName("BattleObjectType_Summoned")]
			Summoned,
			[OriginalName("BattleObjectType_Interaction")]
			Interaction,
			[OriginalName("BattleObjectType_Cover")]
			Cover,
			[OriginalName("BattleObjectType_Support")]
			Support
		}

		public enum LMGPCFLIICP
		{
			[OriginalName("ObjectStateNone")]
			None,
			[OriginalName("ObjectStateEvacuate")]
			Evacuate,
			[OriginalName("ObjectStateEscort")]
			Escort
		}

		public sealed class OMKILBAKMPP : IMessage<OMKILBAKMPP>, IMessage, IEquatable<OMKILBAKMPP>, IDeepCloneable<OMKILBAKMPP>, IBufferMessage
		{
			private static readonly MessageParser<OMKILBAKMPP> MMNJJHHIGGP = new MessageParser<OMKILBAKMPP>(() => new OMKILBAKMPP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GIMCMGBDADO = 1;

			private CJHEBIFPAIF NAJGFJAGDGJ;

			public const int MIEOHHEGMIH = 2;

			private uint NAJBBPEDLOM;

			public const int IFDGBIKAIDP = 3;

			private uint ECGNGHNHPJI;

			public const int DKGGOABLFLE = 4;

			private uint AEBKIIGJKNM;

			public const int BGJFOJGBMLF = 5;

			private bool OLDOPJDKCBG;

			public const int NCPNFIPGNKH = 6;

			private uint GBOPPIAIPMP;

			public const int IFHLEIIDLBI = 7;

			private uint OJDADOCHGJH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<OMKILBAKMPP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NJPCDBNMGCA.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CJHEBIFPAIF BEILDEGLDFI
			{
				get
				{
					return NAJGFJAGDGJ;
				}
				set
				{
					NAJGFJAGDGJ = value;
				}
			}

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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BOEJKPDMCBH
			{
				get
				{
					return ECGNGHNHPJI;
				}
				set
				{
					ECGNGHNHPJI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint IBEPJOMFLOO
			{
				get
				{
					return AEBKIIGJKNM;
				}
				set
				{
					AEBKIIGJKNM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool FBNGPDLOGJI
			{
				get
				{
					return OLDOPJDKCBG;
				}
				set
				{
					OLDOPJDKCBG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JBIKOJNGKIP
			{
				get
				{
					return GBOPPIAIPMP;
				}
				set
				{
					GBOPPIAIPMP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint MNJGHFIMECB
			{
				get
				{
					return OJDADOCHGJH;
				}
				set
				{
					OJDADOCHGJH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (NAJGFJAGDGJ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BEILDEGLDFI);
				}
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (BOEJKPDMCBH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
				}
				if (IBEPJOMFLOO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IBEPJOMFLOO);
				}
				if (FBNGPDLOGJI)
				{
					num += 2;
				}
				if (JBIKOJNGKIP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JBIKOJNGKIP);
				}
				if (MNJGHFIMECB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MNJGHFIMECB);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OMKILBAKMPP(OMKILBAKMPP FAGMGGJEEDO)
				: this()
			{
				NAJGFJAGDGJ = ((FAGMGGJEEDO.NAJGFJAGDGJ != null) ? FAGMGGJEEDO.NAJGFJAGDGJ.Clone() : null);
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
				AEBKIIGJKNM = FAGMGGJEEDO.AEBKIIGJKNM;
				OLDOPJDKCBG = FAGMGGJEEDO.OLDOPJDKCBG;
				GBOPPIAIPMP = FAGMGGJEEDO.GBOPPIAIPMP;
				OJDADOCHGJH = FAGMGGJEEDO.OJDADOCHGJH;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NAJGFJAGDGJ != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(BEILDEGLDFI);
				}
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (BOEJKPDMCBH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
				}
				if (IBEPJOMFLOO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(IBEPJOMFLOO);
				}
				if (FBNGPDLOGJI)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteBool(FBNGPDLOGJI);
				}
				if (JBIKOJNGKIP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(JBIKOJNGKIP);
				}
				if (MNJGHFIMECB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteUInt32(MNJGHFIMECB);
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
				if (NAJGFJAGDGJ != null)
				{
					num ^= BEILDEGLDFI.GetHashCode();
				}
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (BOEJKPDMCBH != 0)
				{
					num ^= BOEJKPDMCBH.GetHashCode();
				}
				if (IBEPJOMFLOO != 0)
				{
					num ^= IBEPJOMFLOO.GetHashCode();
				}
				if (FBNGPDLOGJI)
				{
					num ^= FBNGPDLOGJI.GetHashCode();
				}
				if (JBIKOJNGKIP != 0)
				{
					num ^= JBIKOJNGKIP.GetHashCode();
				}
				if (MNJGHFIMECB != 0)
				{
					num ^= MNJGHFIMECB.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(OMKILBAKMPP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(BEILDEGLDFI, FAGMGGJEEDO.BEILDEGLDFI))
				{
					return false;
				}
				if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
				{
					return false;
				}
				if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
				{
					return false;
				}
				if (IBEPJOMFLOO != FAGMGGJEEDO.IBEPJOMFLOO)
				{
					return false;
				}
				if (FBNGPDLOGJI != FAGMGGJEEDO.FBNGPDLOGJI)
				{
					return false;
				}
				if (JBIKOJNGKIP != FAGMGGJEEDO.JBIKOJNGKIP)
				{
					return false;
				}
				if (MNJGHFIMECB != FAGMGGJEEDO.MNJGHFIMECB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
					case 10u:
						if (NAJGFJAGDGJ == null)
						{
							BEILDEGLDFI = new CJHEBIFPAIF();
						}
						NJLELAOLJLP.ReadMessage(BEILDEGLDFI);
						break;
					case 16u:
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						IBEPJOMFLOO = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						FBNGPDLOGJI = NJLELAOLJLP.ReadBool();
						break;
					case 48u:
						JBIKOJNGKIP = NJLELAOLJLP.ReadUInt32();
						break;
					case 56u:
						MNJGHFIMECB = NJLELAOLJLP.ReadUInt32();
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
			public OMKILBAKMPP()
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
				return Equals(FAGMGGJEEDO as OMKILBAKMPP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OMKILBAKMPP Clone()
			{
				return new OMKILBAKMPP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(OMKILBAKMPP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.NAJGFJAGDGJ != null)
				{
					if (NAJGFJAGDGJ == null)
					{
						BEILDEGLDFI = new CJHEBIFPAIF();
					}
					BEILDEGLDFI.MergeFrom(FAGMGGJEEDO.BEILDEGLDFI);
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
				{
					BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
				}
				if (FAGMGGJEEDO.IBEPJOMFLOO != 0)
				{
					IBEPJOMFLOO = FAGMGGJEEDO.IBEPJOMFLOO;
				}
				if (FAGMGGJEEDO.FBNGPDLOGJI)
				{
					FBNGPDLOGJI = FAGMGGJEEDO.FBNGPDLOGJI;
				}
				if (FAGMGGJEEDO.JBIKOJNGKIP != 0)
				{
					JBIKOJNGKIP = FAGMGGJEEDO.JBIKOJNGKIP;
				}
				if (FAGMGGJEEDO.MNJGHFIMECB != 0)
				{
					MNJGHFIMECB = FAGMGGJEEDO.MNJGHFIMECB;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class NIDOEGGBLLN : IMessage<NIDOEGGBLLN>, IMessage, IEquatable<NIDOEGGBLLN>, IDeepCloneable<NIDOEGGBLLN>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class BHCMFENIKIM
			{
				public enum FIGNFLCBJAI
				{
					[OriginalName("EnemyType_Unknown")]
					Unknown,
					[OriginalName("EnemyType_ViceBattle")]
					ViceBattle
				}
			}

			private static readonly MessageParser<NIDOEGGBLLN> MMNJJHHIGGP = new MessageParser<NIDOEGGBLLN>(() => new NIDOEGGBLLN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int FDKHLMIMDFN = 1;

			private uint KNMOEHPGIFE;

			public const int BCPKCEDHGGJ = 2;

			private BHCMFENIKIM.FIGNFLCBJAI EGLNNNHHNDL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NIDOEGGBLLN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NJPCDBNMGCA.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NIGNAOPNOIE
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
			public BHCMFENIKIM.FIGNFLCBJAI IMCLHANGPAJ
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (NIGNAOPNOIE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
				}
				if (IMCLHANGPAJ != BHCMFENIKIM.FIGNFLCBJAI.Unknown)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)IMCLHANGPAJ);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NIDOEGGBLLN);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NIGNAOPNOIE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
				}
				if (IMCLHANGPAJ != BHCMFENIKIM.FIGNFLCBJAI.Unknown)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteEnum((int)IMCLHANGPAJ);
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
						NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						IMCLHANGPAJ = (BHCMFENIKIM.FIGNFLCBJAI)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NIDOEGGBLLN Clone()
			{
				return new NIDOEGGBLLN(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(NIDOEGGBLLN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
				{
					return false;
				}
				if (IMCLHANGPAJ != FAGMGGJEEDO.IMCLHANGPAJ)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NIDOEGGBLLN(NIDOEGGBLLN FAGMGGJEEDO)
				: this()
			{
				KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
				EGLNNNHHNDL = FAGMGGJEEDO.EGLNNNHHNDL;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NIDOEGGBLLN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
					{
						NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
					}
					if (FAGMGGJEEDO.IMCLHANGPAJ != BHCMFENIKIM.FIGNFLCBJAI.Unknown)
					{
						IMCLHANGPAJ = FAGMGGJEEDO.IMCLHANGPAJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (NIGNAOPNOIE != 0)
				{
					num ^= NIGNAOPNOIE.GetHashCode();
				}
				if (IMCLHANGPAJ != BHCMFENIKIM.FIGNFLCBJAI.Unknown)
				{
					num ^= IMCLHANGPAJ.GetHashCode();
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
			public NIDOEGGBLLN()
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
		}

		public sealed class BIANEIBJKJF : IMessage<BIANEIBJKJF>, IMessage, IEquatable<BIANEIBJKJF>, IDeepCloneable<BIANEIBJKJF>, IBufferMessage
		{
			private static readonly MessageParser<BIANEIBJKJF> MMNJJHHIGGP = new MessageParser<BIANEIBJKJF>(() => new BIANEIBJKJF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int HDLMENEDFNM = 1;

			private ulong CJDOIOMMCGP;

			public const int KJBNFFABPNI = 2;

			private ulong PHLCMGIHNEL;

			public const int BGJFOJGBMLF = 3;

			private bool OLDOPJDKCBG;

			public const int LLMJCBECOLP = 4;

			private uint EMCFGGHMOND;

			public const int ONPGMFBBKFI = 5;

			private uint EMHAGFGJFMJ;

			public const int OLCFAECKBAL = 6;

			private uint LLGBOBOINBF;

			public const int IFHLEIIDLBI = 7;

			private uint OJDADOCHGJH;

			public const int NCPNFIPGNKH = 8;

			private uint GBOPPIAIPMP;

			public const int IFDGBIKAIDP = 9;

			private uint ECGNGHNHPJI;

			public const int NMIGJFHKJFO = 10;

			private bool PKKFNPHGNAH;

			public const int KCECLILOCIH = 11;

			private bool JBKNGCAFCME;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BIANEIBJKJF> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NJPCDBNMGCA.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ulong NBDLGELMEMF
			{
				get
				{
					return CJDOIOMMCGP;
				}
				set
				{
					CJDOIOMMCGP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong APGMNPCFELI
			{
				get
				{
					return PHLCMGIHNEL;
				}
				set
				{
					PHLCMGIHNEL = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool FBNGPDLOGJI
			{
				get
				{
					return OLDOPJDKCBG;
				}
				set
				{
					OLDOPJDKCBG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BGNGHDPGLFL
			{
				get
				{
					return EMCFGGHMOND;
				}
				set
				{
					EMCFGGHMOND = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint ODEOPMDDEOP
			{
				get
				{
					return EMHAGFGJFMJ;
				}
				set
				{
					EMHAGFGJFMJ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint DCJJLEGPEJJ
			{
				get
				{
					return LLGBOBOINBF;
				}
				set
				{
					LLGBOBOINBF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MNJGHFIMECB
			{
				get
				{
					return OJDADOCHGJH;
				}
				set
				{
					OJDADOCHGJH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JBIKOJNGKIP
			{
				get
				{
					return GBOPPIAIPMP;
				}
				set
				{
					GBOPPIAIPMP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BOEJKPDMCBH
			{
				get
				{
					return ECGNGHNHPJI;
				}
				set
				{
					ECGNGHNHPJI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool DADFPGEDGAK
			{
				get
				{
					return PKKFNPHGNAH;
				}
				set
				{
					PKKFNPHGNAH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool BBOLIIEILCK
			{
				get
				{
					return JBKNGCAFCME;
				}
				set
				{
					JBKNGCAFCME = value;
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
			public void MergeFrom(BIANEIBJKJF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NBDLGELMEMF != 0L)
					{
						NBDLGELMEMF = FAGMGGJEEDO.NBDLGELMEMF;
					}
					if (FAGMGGJEEDO.APGMNPCFELI != 0L)
					{
						APGMNPCFELI = FAGMGGJEEDO.APGMNPCFELI;
					}
					if (FAGMGGJEEDO.FBNGPDLOGJI)
					{
						FBNGPDLOGJI = FAGMGGJEEDO.FBNGPDLOGJI;
					}
					if (FAGMGGJEEDO.BGNGHDPGLFL != 0)
					{
						BGNGHDPGLFL = FAGMGGJEEDO.BGNGHDPGLFL;
					}
					if (FAGMGGJEEDO.ODEOPMDDEOP != 0)
					{
						ODEOPMDDEOP = FAGMGGJEEDO.ODEOPMDDEOP;
					}
					if (FAGMGGJEEDO.DCJJLEGPEJJ != 0)
					{
						DCJJLEGPEJJ = FAGMGGJEEDO.DCJJLEGPEJJ;
					}
					if (FAGMGGJEEDO.MNJGHFIMECB != 0)
					{
						MNJGHFIMECB = FAGMGGJEEDO.MNJGHFIMECB;
					}
					if (FAGMGGJEEDO.JBIKOJNGKIP != 0)
					{
						JBIKOJNGKIP = FAGMGGJEEDO.JBIKOJNGKIP;
					}
					if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
					{
						BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
					}
					if (FAGMGGJEEDO.DADFPGEDGAK)
					{
						DADFPGEDGAK = FAGMGGJEEDO.DADFPGEDGAK;
					}
					if (FAGMGGJEEDO.BBOLIIEILCK)
					{
						BBOLIIEILCK = FAGMGGJEEDO.BBOLIIEILCK;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			public override int GetHashCode()
			{
				int num = 1;
				if (NBDLGELMEMF != 0L)
				{
					num ^= NBDLGELMEMF.GetHashCode();
				}
				if (APGMNPCFELI != 0L)
				{
					num ^= APGMNPCFELI.GetHashCode();
				}
				if (FBNGPDLOGJI)
				{
					num ^= FBNGPDLOGJI.GetHashCode();
				}
				if (BGNGHDPGLFL != 0)
				{
					num ^= BGNGHDPGLFL.GetHashCode();
				}
				if (ODEOPMDDEOP != 0)
				{
					num ^= ODEOPMDDEOP.GetHashCode();
				}
				if (DCJJLEGPEJJ != 0)
				{
					num ^= DCJJLEGPEJJ.GetHashCode();
				}
				if (MNJGHFIMECB != 0)
				{
					num ^= MNJGHFIMECB.GetHashCode();
				}
				if (JBIKOJNGKIP != 0)
				{
					num ^= JBIKOJNGKIP.GetHashCode();
				}
				if (BOEJKPDMCBH != 0)
				{
					num ^= BOEJKPDMCBH.GetHashCode();
				}
				if (DADFPGEDGAK)
				{
					num ^= DADFPGEDGAK.GetHashCode();
				}
				if (BBOLIIEILCK)
				{
					num ^= BBOLIIEILCK.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BIANEIBJKJF(BIANEIBJKJF FAGMGGJEEDO)
				: this()
			{
				CJDOIOMMCGP = FAGMGGJEEDO.CJDOIOMMCGP;
				PHLCMGIHNEL = FAGMGGJEEDO.PHLCMGIHNEL;
				OLDOPJDKCBG = FAGMGGJEEDO.OLDOPJDKCBG;
				EMCFGGHMOND = FAGMGGJEEDO.EMCFGGHMOND;
				EMHAGFGJFMJ = FAGMGGJEEDO.EMHAGFGJFMJ;
				LLGBOBOINBF = FAGMGGJEEDO.LLGBOBOINBF;
				OJDADOCHGJH = FAGMGGJEEDO.OJDADOCHGJH;
				GBOPPIAIPMP = FAGMGGJEEDO.GBOPPIAIPMP;
				ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
				PKKFNPHGNAH = FAGMGGJEEDO.PKKFNPHGNAH;
				JBKNGCAFCME = FAGMGGJEEDO.JBKNGCAFCME;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(BIANEIBJKJF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NBDLGELMEMF != FAGMGGJEEDO.NBDLGELMEMF)
				{
					return false;
				}
				if (APGMNPCFELI != FAGMGGJEEDO.APGMNPCFELI)
				{
					return false;
				}
				if (FBNGPDLOGJI != FAGMGGJEEDO.FBNGPDLOGJI)
				{
					return false;
				}
				if (BGNGHDPGLFL != FAGMGGJEEDO.BGNGHDPGLFL)
				{
					return false;
				}
				if (ODEOPMDDEOP != FAGMGGJEEDO.ODEOPMDDEOP)
				{
					return false;
				}
				if (DCJJLEGPEJJ != FAGMGGJEEDO.DCJJLEGPEJJ)
				{
					return false;
				}
				if (MNJGHFIMECB != FAGMGGJEEDO.MNJGHFIMECB)
				{
					return false;
				}
				if (JBIKOJNGKIP != FAGMGGJEEDO.JBIKOJNGKIP)
				{
					return false;
				}
				if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
				{
					return false;
				}
				if (DADFPGEDGAK != FAGMGGJEEDO.DADFPGEDGAK)
				{
					return false;
				}
				if (BBOLIIEILCK != FAGMGGJEEDO.BBOLIIEILCK)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
						NBDLGELMEMF = NJLELAOLJLP.ReadUInt64();
						break;
					case 16u:
						APGMNPCFELI = NJLELAOLJLP.ReadUInt64();
						break;
					case 24u:
						FBNGPDLOGJI = NJLELAOLJLP.ReadBool();
						break;
					case 32u:
						BGNGHDPGLFL = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						ODEOPMDDEOP = NJLELAOLJLP.ReadUInt32();
						break;
					case 48u:
						DCJJLEGPEJJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 56u:
						MNJGHFIMECB = NJLELAOLJLP.ReadUInt32();
						break;
					case 64u:
						JBIKOJNGKIP = NJLELAOLJLP.ReadUInt32();
						break;
					case 72u:
						BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
						break;
					case 80u:
						DADFPGEDGAK = NJLELAOLJLP.ReadBool();
						break;
					case 88u:
						BBOLIIEILCK = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BIANEIBJKJF Clone()
			{
				return new BIANEIBJKJF(this);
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
				if (NBDLGELMEMF != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(NBDLGELMEMF);
				}
				if (APGMNPCFELI != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt64(APGMNPCFELI);
				}
				if (FBNGPDLOGJI)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteBool(FBNGPDLOGJI);
				}
				if (BGNGHDPGLFL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(BGNGHDPGLFL);
				}
				if (ODEOPMDDEOP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(ODEOPMDDEOP);
				}
				if (DCJJLEGPEJJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(DCJJLEGPEJJ);
				}
				if (MNJGHFIMECB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteUInt32(MNJGHFIMECB);
				}
				if (JBIKOJNGKIP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(64);
					PIDKCNDGKEF.WriteUInt32(JBIKOJNGKIP);
				}
				if (BOEJKPDMCBH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(72);
					PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
				}
				if (DADFPGEDGAK)
				{
					PIDKCNDGKEF.WriteRawTag(80);
					PIDKCNDGKEF.WriteBool(DADFPGEDGAK);
				}
				if (BBOLIIEILCK)
				{
					PIDKCNDGKEF.WriteRawTag(88);
					PIDKCNDGKEF.WriteBool(BBOLIIEILCK);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BIANEIBJKJF);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BIANEIBJKJF()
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
				if (NBDLGELMEMF != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(NBDLGELMEMF);
				}
				if (APGMNPCFELI != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(APGMNPCFELI);
				}
				if (FBNGPDLOGJI)
				{
					num += 2;
				}
				if (BGNGHDPGLFL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BGNGHDPGLFL);
				}
				if (ODEOPMDDEOP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ODEOPMDDEOP);
				}
				if (DCJJLEGPEJJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DCJJLEGPEJJ);
				}
				if (MNJGHFIMECB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MNJGHFIMECB);
				}
				if (JBIKOJNGKIP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JBIKOJNGKIP);
				}
				if (BOEJKPDMCBH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
				}
				if (DADFPGEDGAK)
				{
					num += 2;
				}
				if (BBOLIIEILCK)
				{
					num += 2;
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class CJBOHNCJAEF : IMessage<CJBOHNCJAEF>, IMessage, IEquatable<CJBOHNCJAEF>, IDeepCloneable<CJBOHNCJAEF>, IBufferMessage
		{
			private static readonly MessageParser<CJBOHNCJAEF> MMNJJHHIGGP = new MessageParser<CJBOHNCJAEF>(() => new CJBOHNCJAEF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int NICHOPIKEFE = 1;

			private uint PLPPOEOIEKG;

			public const int GDENJKPCFDP = 2;

			private uint HMJLAHLAFAC;

			public const int GABFNDNFIBH = 3;

			private uint OECKJNIKCBA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<CJBOHNCJAEF> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NJPCDBNMGCA.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint GCHBCDDEJPD
			{
				get
				{
					return PLPPOEOIEKG;
				}
				set
				{
					PLPPOEOIEKG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OIDDFMFJAEC
			{
				get
				{
					return HMJLAHLAFAC;
				}
				set
				{
					HMJLAHLAFAC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OOACFAMDEKA
			{
				get
				{
					return OECKJNIKCBA;
				}
				set
				{
					OECKJNIKCBA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (GCHBCDDEJPD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(GCHBCDDEJPD);
				}
				if (OIDDFMFJAEC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(OIDDFMFJAEC);
				}
				if (OOACFAMDEKA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(OOACFAMDEKA);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			public void MergeFrom(CJBOHNCJAEF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.GCHBCDDEJPD != 0)
					{
						GCHBCDDEJPD = FAGMGGJEEDO.GCHBCDDEJPD;
					}
					if (FAGMGGJEEDO.OIDDFMFJAEC != 0)
					{
						OIDDFMFJAEC = FAGMGGJEEDO.OIDDFMFJAEC;
					}
					if (FAGMGGJEEDO.OOACFAMDEKA != 0)
					{
						OOACFAMDEKA = FAGMGGJEEDO.OOACFAMDEKA;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CJBOHNCJAEF Clone()
			{
				return new CJBOHNCJAEF(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CJBOHNCJAEF(CJBOHNCJAEF FAGMGGJEEDO)
				: this()
			{
				PLPPOEOIEKG = FAGMGGJEEDO.PLPPOEOIEKG;
				HMJLAHLAFAC = FAGMGGJEEDO.HMJLAHLAFAC;
				OECKJNIKCBA = FAGMGGJEEDO.OECKJNIKCBA;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (GCHBCDDEJPD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GCHBCDDEJPD);
				}
				if (OIDDFMFJAEC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OIDDFMFJAEC);
				}
				if (OOACFAMDEKA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OOACFAMDEKA);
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
			public override int GetHashCode()
			{
				int num = 1;
				if (GCHBCDDEJPD != 0)
				{
					num ^= GCHBCDDEJPD.GetHashCode();
				}
				if (OIDDFMFJAEC != 0)
				{
					num ^= OIDDFMFJAEC.GetHashCode();
				}
				if (OOACFAMDEKA != 0)
				{
					num ^= OOACFAMDEKA.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CJBOHNCJAEF()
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
				return Equals(FAGMGGJEEDO as CJBOHNCJAEF);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(CJBOHNCJAEF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GCHBCDDEJPD != FAGMGGJEEDO.GCHBCDDEJPD)
				{
					return false;
				}
				if (OIDDFMFJAEC != FAGMGGJEEDO.OIDDFMFJAEC)
				{
					return false;
				}
				if (OOACFAMDEKA != FAGMGGJEEDO.OOACFAMDEKA)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
						GCHBCDDEJPD = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						OIDDFMFJAEC = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						OOACFAMDEKA = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<NJPCDBNMGCA> MMNJJHHIGGP = new MessageParser<NJPCDBNMGCA>(() => new NJPCDBNMGCA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private IGKNODLPDEA.HMNCALBPDFE GCMIOPOCHGH;

	public const int DCPNIIOJOCH = 3;

	private uint APNMEOPBCKI;

	public const int PJBCEAKKHEC = 4;

	private uint FOIKBOEDJFK;

	public const int GANJKIFJGNL = 5;

	private uint HMDNPLIMFDN;

	public const int LHILNBHLKKP = 6;

	private bool PHDGFAGIPBH;

	public const int IECOMIAPDLH = 7;

	private IGKNODLPDEA.OMKILBAKMPP FNLKGBOMIJG;

	public const int CGFJNLJOGLE = 8;

	private int AFHEJLGIDKB;

	public const int HBOCBLMLMLH = 10;

	public const int GDKHBOOJABM = 20;

	private int AGOIOPCCHFG;

	public const int LGANJMLFDEG = 23;

	private InheritProperty NHFHMNNECCP;

	public const int PHFEHJGMOPI = 24;

	private static readonly FieldCodec<CNAJBCCGAMH> GNJGNDPFJHC = FieldCodec.ForMessage(194u, CNAJBCCGAMH.IDHIIDONIOL);

	private readonly RepeatedField<CNAJBCCGAMH> IHFIJLAPDIK = new RepeatedField<CNAJBCCGAMH>();

	public const int KFCPKKOMDBD = 25;

	private uint FDBKCDIOHJO;

	public const int AGMJABOKMPD = 26;

	private int HPOOBBILFNL;

	public const int LHJBCCHLLHB = 27;

	private IGKNODLPDEA.LMGPCFLIICP OABFILPBLDD;

	public const int LNPBBCBEOCD = 28;

	private static readonly MapField<uint, uint>.Codec OHHBMBEEMMN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 226u);

	private readonly MapField<uint, uint> AIEFJOMPPBC = new MapField<uint, uint>();

	public const int BLFKINEHKJJ = 29;

	private static readonly MapField<uint, uint>.Codec HHDPLAOLAIJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 234u);

	private readonly MapField<uint, uint> DCDGNLOKMOP = new MapField<uint, uint>();

	public const int PDHHOAKLPEP = 30;

	private static readonly MapField<uint, uint>.Codec KOEBMGDGHKA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 242u);

	private readonly MapField<uint, uint> OFDPFOFKHAM = new MapField<uint, uint>();

	public const int HJHFJGOELKO = 31;

	private static readonly FieldCodec<IGKNODLPDEA.BIANEIBJKJF> EBBOCHLDBKE = FieldCodec.ForMessage(250u, IGKNODLPDEA.BIANEIBJKJF.IDHIIDONIOL);

	private readonly RepeatedField<IGKNODLPDEA.BIANEIBJKJF> NFCFCKIFMJN = new RepeatedField<IGKNODLPDEA.BIANEIBJKJF>();

	public const int APPKNENMPCB = 32;

	private uint DAOADNAHPHO;

	public const int CMBGPNMCGCK = 33;

	private static readonly MapField<uint, uint>.Codec PGCPOIAMBMF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 266u);

	private readonly MapField<uint, uint> NPFFFBFLNNH = new MapField<uint, uint>();

	public const int AHFHINBDNDP = 34;

	private bool IFKBCDOHDGN;

	public const int AKIKOHMMHIF = 35;

	private static readonly MapField<uint, uint>.Codec LBDALAKCBBI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 282u);

	private readonly MapField<uint, uint> LOCFCDCGGDH = new MapField<uint, uint>();

	public const int IOGLAMLIDFG = 36;

	private LFDNCDBCDAB NBHLMJGPMEH;

	public const int GJCPGGJGBON = 37;

	private uint CCCFAJJBPHB;

	public const int PHPABKEGLAC = 38;

	private uint GFLAMDNNGCL;

	public const int NAJLPOIEJDA = 39;

	private uint CHJMNJDNBJN;

	public const int FNIDOLPCNLN = 40;

	private IGKNODLPDEA.CJBOHNCJAEF FMMOCLEHKBP;

	private object ICBMAKDANBF;

	private OHOGKCGEKHD OHMNOHFEGLL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NJPCDBNMGCA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(24);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGKNODLPDEA.HMNCALBPDFE NLCEOGLCJCH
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
	public uint HBJKONLGGAC
	{
		get
		{
			return FOIKBOEDJFK;
		}
		set
		{
			FOIKBOEDJFK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BMIIGAFHLBN
	{
		get
		{
			return HMDNPLIMFDN;
		}
		set
		{
			HMDNPLIMFDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ICNEAHCIBDP
	{
		get
		{
			return PHDGFAGIPBH;
		}
		set
		{
			PHDGFAGIPBH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGKNODLPDEA.OMKILBAKMPP FFMHGFAJGPP
	{
		get
		{
			return FNLKGBOMIJG;
		}
		set
		{
			FNLKGBOMIJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ABJMHMEFHOE
	{
		get
		{
			return AFHEJLGIDKB;
		}
		set
		{
			AFHEJLGIDKB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IGKNODLPDEA.NIDOEGGBLLN PCHAFBIFKCO
	{
		get
		{
			if (OHMNOHFEGLL != OHOGKCGEKHD.EnemyParam)
			{
				return null;
			}
			return (IGKNODLPDEA.NIDOEGGBLLN)ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = value;
			OHMNOHFEGLL = ((value != null) ? OHOGKCGEKHD.EnemyParam : OHOGKCGEKHD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InheritProperty EEBDPKHMIID
	{
		get
		{
			return NHFHMNNECCP;
		}
		set
		{
			NHFHMNNECCP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CNAJBCCGAMH> MFMJHJNPKHP => IHFIJLAPDIK;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BOLNHJPCGLC
	{
		get
		{
			return HPOOBBILFNL;
		}
		set
		{
			HPOOBBILFNL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGKNODLPDEA.LMGPCFLIICP BFNMHCFDELN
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
	public MapField<uint, uint> DNAKOMBPKAJ => AIEFJOMPPBC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> DJGEHMFAEHP => DCDGNLOKMOP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> IMBEIIMMJEG => OFDPFOFKHAM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<IGKNODLPDEA.BIANEIBJKJF> POFGCFIKFNF => NFCFCKIFMJN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMMALMMLAKH
	{
		get
		{
			return DAOADNAHPHO;
		}
		set
		{
			DAOADNAHPHO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> JAOCCBIECPE => NPFFFBFLNNH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AHJFDGOHEJK
	{
		get
		{
			return IFKBCDOHDGN;
		}
		set
		{
			IFKBCDOHDGN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> GNCIFAAFEIM => LOCFCDCGGDH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFDNCDBCDAB IJJMJCBIKGP
	{
		get
		{
			return NBHLMJGPMEH;
		}
		set
		{
			NBHLMJGPMEH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EAEAOKGEOGB
	{
		get
		{
			return CCCFAJJBPHB;
		}
		set
		{
			CCCFAJJBPHB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CCMHINANBJJ
	{
		get
		{
			return GFLAMDNNGCL;
		}
		set
		{
			GFLAMDNNGCL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NHEEBLODOFG
	{
		get
		{
			return CHJMNJDNBJN;
		}
		set
		{
			CHJMNJDNBJN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IGKNODLPDEA.CJBOHNCJAEF KBAALNBPFIB
	{
		get
		{
			return FMMOCLEHKBP;
		}
		set
		{
			FMMOCLEHKBP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OHOGKCGEKHD ACCFGOIHCGK => OHMNOHFEGLL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != IGKNODLPDEA.HMNCALBPDFE.Unknown)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (HBJKONLGGAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBJKONLGGAC);
		}
		if (BMIIGAFHLBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
		}
		if (ICNEAHCIBDP)
		{
			num += 2;
		}
		if (FNLKGBOMIJG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFMHGFAJGPP);
		}
		if (ABJMHMEFHOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ABJMHMEFHOE);
		}
		if (OHMNOHFEGLL == OHOGKCGEKHD.EnemyParam)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PCHAFBIFKCO);
		}
		if (FNLEFMLEHNK != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FNLEFMLEHNK);
		}
		if (NHFHMNNECCP != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EEBDPKHMIID);
		}
		num += IHFIJLAPDIK.CalculateSize(GNJGNDPFJHC);
		if (EJNJEKKMDMC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EJNJEKKMDMC);
		}
		if (BOLNHJPCGLC != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BOLNHJPCGLC);
		}
		if (BFNMHCFDELN != IGKNODLPDEA.LMGPCFLIICP.None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)BFNMHCFDELN);
		}
		num += AIEFJOMPPBC.CalculateSize(OHHBMBEEMMN);
		num += DCDGNLOKMOP.CalculateSize(HHDPLAOLAIJ);
		num += OFDPFOFKHAM.CalculateSize(KOEBMGDGHKA);
		num += NFCFCKIFMJN.CalculateSize(EBBOCHLDBKE);
		if (LMMALMMLAKH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LMMALMMLAKH);
		}
		num += NPFFFBFLNNH.CalculateSize(PGCPOIAMBMF);
		if (AHJFDGOHEJK)
		{
			num += 3;
		}
		num += LOCFCDCGGDH.CalculateSize(LBDALAKCBBI);
		if (NBHLMJGPMEH != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IJJMJCBIKGP);
		}
		if (EAEAOKGEOGB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EAEAOKGEOGB);
		}
		if (CCMHINANBJJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CCMHINANBJJ);
		}
		if (NHEEBLODOFG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NHEEBLODOFG);
		}
		if (FMMOCLEHKBP != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KBAALNBPFIB);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NJPCDBNMGCA FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (HBJKONLGGAC != FAGMGGJEEDO.HBJKONLGGAC)
		{
			return false;
		}
		if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
		{
			return false;
		}
		if (ICNEAHCIBDP != FAGMGGJEEDO.ICNEAHCIBDP)
		{
			return false;
		}
		if (!object.Equals(FFMHGFAJGPP, FAGMGGJEEDO.FFMHGFAJGPP))
		{
			return false;
		}
		if (ABJMHMEFHOE != FAGMGGJEEDO.ABJMHMEFHOE)
		{
			return false;
		}
		if (!object.Equals(PCHAFBIFKCO, FAGMGGJEEDO.PCHAFBIFKCO))
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (!object.Equals(EEBDPKHMIID, FAGMGGJEEDO.EEBDPKHMIID))
		{
			return false;
		}
		if (!IHFIJLAPDIK.Equals(FAGMGGJEEDO.IHFIJLAPDIK))
		{
			return false;
		}
		if (EJNJEKKMDMC != FAGMGGJEEDO.EJNJEKKMDMC)
		{
			return false;
		}
		if (BOLNHJPCGLC != FAGMGGJEEDO.BOLNHJPCGLC)
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (!DNAKOMBPKAJ.Equals(FAGMGGJEEDO.DNAKOMBPKAJ))
		{
			return false;
		}
		if (!DJGEHMFAEHP.Equals(FAGMGGJEEDO.DJGEHMFAEHP))
		{
			return false;
		}
		if (!IMBEIIMMJEG.Equals(FAGMGGJEEDO.IMBEIIMMJEG))
		{
			return false;
		}
		if (!NFCFCKIFMJN.Equals(FAGMGGJEEDO.NFCFCKIFMJN))
		{
			return false;
		}
		if (LMMALMMLAKH != FAGMGGJEEDO.LMMALMMLAKH)
		{
			return false;
		}
		if (!JAOCCBIECPE.Equals(FAGMGGJEEDO.JAOCCBIECPE))
		{
			return false;
		}
		if (AHJFDGOHEJK != FAGMGGJEEDO.AHJFDGOHEJK)
		{
			return false;
		}
		if (!GNCIFAAFEIM.Equals(FAGMGGJEEDO.GNCIFAAFEIM))
		{
			return false;
		}
		if (!object.Equals(IJJMJCBIKGP, FAGMGGJEEDO.IJJMJCBIKGP))
		{
			return false;
		}
		if (EAEAOKGEOGB != FAGMGGJEEDO.EAEAOKGEOGB)
		{
			return false;
		}
		if (CCMHINANBJJ != FAGMGGJEEDO.CCMHINANBJJ)
		{
			return false;
		}
		if (NHEEBLODOFG != FAGMGGJEEDO.NHEEBLODOFG)
		{
			return false;
		}
		if (!object.Equals(KBAALNBPFIB, FAGMGGJEEDO.KBAALNBPFIB))
		{
			return false;
		}
		if (ACCFGOIHCGK != FAGMGGJEEDO.ACCFGOIHCGK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NJPCDBNMGCA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void FPHJDMJMMAC()
	{
		OHMNOHFEGLL = OHOGKCGEKHD.None;
		ICBMAKDANBF = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NJPCDBNMGCA Clone()
	{
		return new NJPCDBNMGCA(this);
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
		if (NLCEOGLCJCH != IGKNODLPDEA.HMNCALBPDFE.Unknown)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (HBJKONLGGAC != 0)
		{
			num ^= HBJKONLGGAC.GetHashCode();
		}
		if (BMIIGAFHLBN != 0)
		{
			num ^= BMIIGAFHLBN.GetHashCode();
		}
		if (ICNEAHCIBDP)
		{
			num ^= ICNEAHCIBDP.GetHashCode();
		}
		if (FNLKGBOMIJG != null)
		{
			num ^= FFMHGFAJGPP.GetHashCode();
		}
		if (ABJMHMEFHOE != 0)
		{
			num ^= ABJMHMEFHOE.GetHashCode();
		}
		if (OHMNOHFEGLL == OHOGKCGEKHD.EnemyParam)
		{
			num ^= PCHAFBIFKCO.GetHashCode();
		}
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (NHFHMNNECCP != null)
		{
			num ^= EEBDPKHMIID.GetHashCode();
		}
		num ^= IHFIJLAPDIK.GetHashCode();
		if (EJNJEKKMDMC != 0)
		{
			num ^= EJNJEKKMDMC.GetHashCode();
		}
		if (BOLNHJPCGLC != 0)
		{
			num ^= BOLNHJPCGLC.GetHashCode();
		}
		if (BFNMHCFDELN != IGKNODLPDEA.LMGPCFLIICP.None)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		num ^= DNAKOMBPKAJ.GetHashCode();
		num ^= DJGEHMFAEHP.GetHashCode();
		num ^= IMBEIIMMJEG.GetHashCode();
		num ^= NFCFCKIFMJN.GetHashCode();
		if (LMMALMMLAKH != 0)
		{
			num ^= LMMALMMLAKH.GetHashCode();
		}
		num ^= JAOCCBIECPE.GetHashCode();
		if (AHJFDGOHEJK)
		{
			num ^= AHJFDGOHEJK.GetHashCode();
		}
		num ^= GNCIFAAFEIM.GetHashCode();
		if (NBHLMJGPMEH != null)
		{
			num ^= IJJMJCBIKGP.GetHashCode();
		}
		if (EAEAOKGEOGB != 0)
		{
			num ^= EAEAOKGEOGB.GetHashCode();
		}
		if (CCMHINANBJJ != 0)
		{
			num ^= CCMHINANBJJ.GetHashCode();
		}
		if (NHEEBLODOFG != 0)
		{
			num ^= NHEEBLODOFG.GetHashCode();
		}
		if (FMMOCLEHKBP != null)
		{
			num ^= KBAALNBPFIB.GetHashCode();
		}
		num ^= (int)OHMNOHFEGLL;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NJPCDBNMGCA(NJPCDBNMGCA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		FOIKBOEDJFK = FAGMGGJEEDO.FOIKBOEDJFK;
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
		PHDGFAGIPBH = FAGMGGJEEDO.PHDGFAGIPBH;
		FNLKGBOMIJG = ((FAGMGGJEEDO.FNLKGBOMIJG != null) ? FAGMGGJEEDO.FNLKGBOMIJG.Clone() : null);
		AFHEJLGIDKB = FAGMGGJEEDO.AFHEJLGIDKB;
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		NHFHMNNECCP = ((FAGMGGJEEDO.NHFHMNNECCP != null) ? FAGMGGJEEDO.NHFHMNNECCP.Clone() : null);
		IHFIJLAPDIK = FAGMGGJEEDO.IHFIJLAPDIK.Clone();
		FDBKCDIOHJO = FAGMGGJEEDO.FDBKCDIOHJO;
		HPOOBBILFNL = FAGMGGJEEDO.HPOOBBILFNL;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		AIEFJOMPPBC = FAGMGGJEEDO.AIEFJOMPPBC.Clone();
		DCDGNLOKMOP = FAGMGGJEEDO.DCDGNLOKMOP.Clone();
		OFDPFOFKHAM = FAGMGGJEEDO.OFDPFOFKHAM.Clone();
		NFCFCKIFMJN = FAGMGGJEEDO.NFCFCKIFMJN.Clone();
		DAOADNAHPHO = FAGMGGJEEDO.DAOADNAHPHO;
		NPFFFBFLNNH = FAGMGGJEEDO.NPFFFBFLNNH.Clone();
		IFKBCDOHDGN = FAGMGGJEEDO.IFKBCDOHDGN;
		LOCFCDCGGDH = FAGMGGJEEDO.LOCFCDCGGDH.Clone();
		NBHLMJGPMEH = ((FAGMGGJEEDO.NBHLMJGPMEH != null) ? FAGMGGJEEDO.NBHLMJGPMEH.Clone() : null);
		CCCFAJJBPHB = FAGMGGJEEDO.CCCFAJJBPHB;
		GFLAMDNNGCL = FAGMGGJEEDO.GFLAMDNNGCL;
		CHJMNJDNBJN = FAGMGGJEEDO.CHJMNJDNBJN;
		FMMOCLEHKBP = ((FAGMGGJEEDO.FMMOCLEHKBP != null) ? FAGMGGJEEDO.FMMOCLEHKBP.Clone() : null);
		OHOGKCGEKHD oHOGKCGEKHD = FAGMGGJEEDO.ACCFGOIHCGK;
		if (oHOGKCGEKHD == OHOGKCGEKHD.EnemyParam)
		{
			PCHAFBIFKCO = FAGMGGJEEDO.PCHAFBIFKCO.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				NLCEOGLCJCH = (IGKNODLPDEA.HMNCALBPDFE)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HBJKONLGGAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ICNEAHCIBDP = NJLELAOLJLP.ReadBool();
				break;
			case 58u:
				if (FNLKGBOMIJG == null)
				{
					FFMHGFAJGPP = new IGKNODLPDEA.OMKILBAKMPP();
				}
				NJLELAOLJLP.ReadMessage(FFMHGFAJGPP);
				break;
			case 64u:
				ABJMHMEFHOE = NJLELAOLJLP.ReadInt32();
				break;
			case 82u:
			{
				IGKNODLPDEA.NIDOEGGBLLN nIDOEGGBLLN = new IGKNODLPDEA.NIDOEGGBLLN();
				if (OHMNOHFEGLL == OHOGKCGEKHD.EnemyParam)
				{
					nIDOEGGBLLN.MergeFrom(PCHAFBIFKCO);
				}
				NJLELAOLJLP.ReadMessage(nIDOEGGBLLN);
				PCHAFBIFKCO = nIDOEGGBLLN;
				break;
			}
			case 160u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadInt32();
				break;
			case 186u:
				if (NHFHMNNECCP == null)
				{
					EEBDPKHMIID = new InheritProperty();
				}
				NJLELAOLJLP.ReadMessage(EEBDPKHMIID);
				break;
			case 194u:
				IHFIJLAPDIK.AddEntriesFrom(ref NJLELAOLJLP, GNJGNDPFJHC);
				break;
			case 200u:
				EJNJEKKMDMC = NJLELAOLJLP.ReadUInt32();
				break;
			case 208u:
				BOLNHJPCGLC = NJLELAOLJLP.ReadInt32();
				break;
			case 216u:
				BFNMHCFDELN = (IGKNODLPDEA.LMGPCFLIICP)NJLELAOLJLP.ReadEnum();
				break;
			case 226u:
				AIEFJOMPPBC.AddEntriesFrom(ref NJLELAOLJLP, OHHBMBEEMMN);
				break;
			case 234u:
				DCDGNLOKMOP.AddEntriesFrom(ref NJLELAOLJLP, HHDPLAOLAIJ);
				break;
			case 242u:
				OFDPFOFKHAM.AddEntriesFrom(ref NJLELAOLJLP, KOEBMGDGHKA);
				break;
			case 250u:
				NFCFCKIFMJN.AddEntriesFrom(ref NJLELAOLJLP, EBBOCHLDBKE);
				break;
			case 256u:
				LMMALMMLAKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 266u:
				NPFFFBFLNNH.AddEntriesFrom(ref NJLELAOLJLP, PGCPOIAMBMF);
				break;
			case 272u:
				AHJFDGOHEJK = NJLELAOLJLP.ReadBool();
				break;
			case 282u:
				LOCFCDCGGDH.AddEntriesFrom(ref NJLELAOLJLP, LBDALAKCBBI);
				break;
			case 290u:
				if (NBHLMJGPMEH == null)
				{
					IJJMJCBIKGP = new LFDNCDBCDAB();
				}
				NJLELAOLJLP.ReadMessage(IJJMJCBIKGP);
				break;
			case 296u:
				EAEAOKGEOGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 304u:
				CCMHINANBJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 312u:
				NHEEBLODOFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 322u:
				if (FMMOCLEHKBP == null)
				{
					KBAALNBPFIB = new IGKNODLPDEA.CJBOHNCJAEF();
				}
				NJLELAOLJLP.ReadMessage(KBAALNBPFIB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NJPCDBNMGCA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NJPCDBNMGCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != IGKNODLPDEA.HMNCALBPDFE.Unknown)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
		{
			MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
		}
		if (FAGMGGJEEDO.HBJKONLGGAC != 0)
		{
			HBJKONLGGAC = FAGMGGJEEDO.HBJKONLGGAC;
		}
		if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
		{
			BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
		}
		if (FAGMGGJEEDO.ICNEAHCIBDP)
		{
			ICNEAHCIBDP = FAGMGGJEEDO.ICNEAHCIBDP;
		}
		if (FAGMGGJEEDO.FNLKGBOMIJG != null)
		{
			if (FNLKGBOMIJG == null)
			{
				FFMHGFAJGPP = new IGKNODLPDEA.OMKILBAKMPP();
			}
			FFMHGFAJGPP.MergeFrom(FAGMGGJEEDO.FFMHGFAJGPP);
		}
		if (FAGMGGJEEDO.ABJMHMEFHOE != 0)
		{
			ABJMHMEFHOE = FAGMGGJEEDO.ABJMHMEFHOE;
		}
		if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
		{
			FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
		}
		if (FAGMGGJEEDO.NHFHMNNECCP != null)
		{
			if (NHFHMNNECCP == null)
			{
				EEBDPKHMIID = new InheritProperty();
			}
			EEBDPKHMIID.MergeFrom(FAGMGGJEEDO.EEBDPKHMIID);
		}
		IHFIJLAPDIK.Add(FAGMGGJEEDO.IHFIJLAPDIK);
		if (FAGMGGJEEDO.EJNJEKKMDMC != 0)
		{
			EJNJEKKMDMC = FAGMGGJEEDO.EJNJEKKMDMC;
		}
		if (FAGMGGJEEDO.BOLNHJPCGLC != 0)
		{
			BOLNHJPCGLC = FAGMGGJEEDO.BOLNHJPCGLC;
		}
		if (FAGMGGJEEDO.BFNMHCFDELN != IGKNODLPDEA.LMGPCFLIICP.None)
		{
			BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
		}
		AIEFJOMPPBC.Add(FAGMGGJEEDO.AIEFJOMPPBC);
		DCDGNLOKMOP.Add(FAGMGGJEEDO.DCDGNLOKMOP);
		OFDPFOFKHAM.Add(FAGMGGJEEDO.OFDPFOFKHAM);
		NFCFCKIFMJN.Add(FAGMGGJEEDO.NFCFCKIFMJN);
		if (FAGMGGJEEDO.LMMALMMLAKH != 0)
		{
			LMMALMMLAKH = FAGMGGJEEDO.LMMALMMLAKH;
		}
		NPFFFBFLNNH.Add(FAGMGGJEEDO.NPFFFBFLNNH);
		if (FAGMGGJEEDO.AHJFDGOHEJK)
		{
			AHJFDGOHEJK = FAGMGGJEEDO.AHJFDGOHEJK;
		}
		LOCFCDCGGDH.Add(FAGMGGJEEDO.LOCFCDCGGDH);
		if (FAGMGGJEEDO.NBHLMJGPMEH != null)
		{
			if (NBHLMJGPMEH == null)
			{
				IJJMJCBIKGP = new LFDNCDBCDAB();
			}
			IJJMJCBIKGP.MergeFrom(FAGMGGJEEDO.IJJMJCBIKGP);
		}
		if (FAGMGGJEEDO.EAEAOKGEOGB != 0)
		{
			EAEAOKGEOGB = FAGMGGJEEDO.EAEAOKGEOGB;
		}
		if (FAGMGGJEEDO.CCMHINANBJJ != 0)
		{
			CCMHINANBJJ = FAGMGGJEEDO.CCMHINANBJJ;
		}
		if (FAGMGGJEEDO.NHEEBLODOFG != 0)
		{
			NHEEBLODOFG = FAGMGGJEEDO.NHEEBLODOFG;
		}
		if (FAGMGGJEEDO.FMMOCLEHKBP != null)
		{
			if (FMMOCLEHKBP == null)
			{
				KBAALNBPFIB = new IGKNODLPDEA.CJBOHNCJAEF();
			}
			KBAALNBPFIB.MergeFrom(FAGMGGJEEDO.KBAALNBPFIB);
		}
		OHOGKCGEKHD oHOGKCGEKHD = FAGMGGJEEDO.ACCFGOIHCGK;
		if (oHOGKCGEKHD == OHOGKCGEKHD.EnemyParam)
		{
			if (PCHAFBIFKCO == null)
			{
				PCHAFBIFKCO = new IGKNODLPDEA.NIDOEGGBLLN();
			}
			PCHAFBIFKCO.MergeFrom(FAGMGGJEEDO.PCHAFBIFKCO);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (NLCEOGLCJCH != IGKNODLPDEA.HMNCALBPDFE.Unknown)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (HBJKONLGGAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HBJKONLGGAC);
		}
		if (BMIIGAFHLBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
		}
		if (ICNEAHCIBDP)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(ICNEAHCIBDP);
		}
		if (FNLKGBOMIJG != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(FFMHGFAJGPP);
		}
		if (ABJMHMEFHOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(ABJMHMEFHOE);
		}
		if (OHMNOHFEGLL == OHOGKCGEKHD.EnemyParam)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(PCHAFBIFKCO);
		}
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteInt32(FNLEFMLEHNK);
		}
		if (NHFHMNNECCP != null)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteMessage(EEBDPKHMIID);
		}
		IHFIJLAPDIK.WriteTo(ref PIDKCNDGKEF, GNJGNDPFJHC);
		if (EJNJEKKMDMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteUInt32(EJNJEKKMDMC);
		}
		if (BOLNHJPCGLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 1);
			PIDKCNDGKEF.WriteInt32(BOLNHJPCGLC);
		}
		if (BFNMHCFDELN != IGKNODLPDEA.LMGPCFLIICP.None)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteEnum((int)BFNMHCFDELN);
		}
		AIEFJOMPPBC.WriteTo(ref PIDKCNDGKEF, OHHBMBEEMMN);
		DCDGNLOKMOP.WriteTo(ref PIDKCNDGKEF, HHDPLAOLAIJ);
		OFDPFOFKHAM.WriteTo(ref PIDKCNDGKEF, KOEBMGDGHKA);
		NFCFCKIFMJN.WriteTo(ref PIDKCNDGKEF, EBBOCHLDBKE);
		if (LMMALMMLAKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 2);
			PIDKCNDGKEF.WriteUInt32(LMMALMMLAKH);
		}
		NPFFFBFLNNH.WriteTo(ref PIDKCNDGKEF, PGCPOIAMBMF);
		if (AHJFDGOHEJK)
		{
			PIDKCNDGKEF.WriteRawTag(144, 2);
			PIDKCNDGKEF.WriteBool(AHJFDGOHEJK);
		}
		LOCFCDCGGDH.WriteTo(ref PIDKCNDGKEF, LBDALAKCBBI);
		if (NBHLMJGPMEH != null)
		{
			PIDKCNDGKEF.WriteRawTag(162, 2);
			PIDKCNDGKEF.WriteMessage(IJJMJCBIKGP);
		}
		if (EAEAOKGEOGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 2);
			PIDKCNDGKEF.WriteUInt32(EAEAOKGEOGB);
		}
		if (CCMHINANBJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 2);
			PIDKCNDGKEF.WriteUInt32(CCMHINANBJJ);
		}
		if (NHEEBLODOFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(184, 2);
			PIDKCNDGKEF.WriteUInt32(NHEEBLODOFG);
		}
		if (FMMOCLEHKBP != null)
		{
			PIDKCNDGKEF.WriteRawTag(194, 2);
			PIDKCNDGKEF.WriteMessage(KBAALNBPFIB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
