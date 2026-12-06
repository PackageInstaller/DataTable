using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HCPJIOHJOOK : IMessage<HCPJIOHJOOK>, IMessage, IEquatable<HCPJIOHJOOK>, IDeepCloneable<HCPJIOHJOOK>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class EHDJAOHOJHG
	{
		public enum CMAMIGEMOMM
		{
			[OriginalName("Null")]
			Null,
			[OriginalName("OwnPlayer")]
			OwnPlayer,
			[OriginalName("Role")]
			Role,
			[OriginalName("Monster")]
			Monster,
			[OriginalName("Car")]
			Car
		}

		public sealed class HHKJNPCAKAK : IMessage<HHKJNPCAKAK>, IMessage, IEquatable<HHKJNPCAKAK>, IDeepCloneable<HHKJNPCAKAK>, IBufferMessage
		{
			private static readonly MessageParser<HHKJNPCAKAK> MMNJJHHIGGP = new MessageParser<HHKJNPCAKAK>(() => new HHKJNPCAKAK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MBKDANLEPDK = 1;

			private int GCMIOPOCHGH;

			public const int OCGHPKAEPFL = 2;

			private int AADOIBGMNHK;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HHKJNPCAKAK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HCPJIOHJOOK.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int NLCEOGLCJCH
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NLCEOGLCJCH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt32(NLCEOGLCJCH);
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
			public int CalculateSize()
			{
				int num = 0;
				if (NLCEOGLCJCH != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(NLCEOGLCJCH);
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
			public HHKJNPCAKAK Clone()
			{
				return new HHKJNPCAKAK(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(HHKJNPCAKAK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
					{
						NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
					}
					if (FAGMGGJEEDO.DNKINNAGKKE != 0)
					{
						DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HHKJNPCAKAK()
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
			public HHKJNPCAKAK(HHKJNPCAKAK FAGMGGJEEDO)
				: this()
			{
				GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
				AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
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
			public override int GetHashCode()
			{
				int num = 1;
				if (NLCEOGLCJCH != 0)
				{
					num ^= NLCEOGLCJCH.GetHashCode();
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
						NLCEOGLCJCH = NJLELAOLJLP.ReadInt32();
						break;
					case 16u:
						DNKINNAGKKE = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(HHKJNPCAKAK FAGMGGJEEDO)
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
				if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HHKJNPCAKAK);
			}
		}

		public sealed class GFILOIEFEFH : IMessage<GFILOIEFEFH>, IMessage, IEquatable<GFILOIEFEFH>, IDeepCloneable<GFILOIEFEFH>, IBufferMessage
		{
			private static readonly MessageParser<GFILOIEFEFH> MMNJJHHIGGP = new MessageParser<GFILOIEFEFH>(() => new GFILOIEFEFH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BKHLKFCMPLF = 1;

			private CMAMIGEMOMM JNNDCBKFFFJ;

			public const int NOGMGKOLKCG = 2;

			private uint OLKAEFLCCIG;

			public const int ECHIHMLDHEO = 3;

			private static readonly FieldCodec<HHKJNPCAKAK> HPIFMNPALKJ = FieldCodec.ForMessage(26u, HHKJNPCAKAK.IDHIIDONIOL);

			private readonly RepeatedField<HHKJNPCAKAK> CKHLJNBABHH = new RepeatedField<HHKJNPCAKAK>();

			public const int KEAEEHOPEEH = 4;

			private static readonly FieldCodec<uint> EHLCMLMGICN = FieldCodec.ForUInt32(34u);

			private readonly RepeatedField<uint> PCMGOIGFEJL = new RepeatedField<uint>();

			public const int AKOPADBJDHJ = 5;

			private static readonly FieldCodec<uint> PDIFNNLFCGN = FieldCodec.ForUInt32(42u);

			private readonly RepeatedField<uint> DCEIPLNHAPN = new RepeatedField<uint>();

			public const int GPGOPPHFBBF = 6;

			private static readonly FieldCodec<uint> BICFEEPJELC = FieldCodec.ForUInt32(50u);

			private readonly RepeatedField<uint> DABEHALEOEP = new RepeatedField<uint>();

			public const int PFEELDNIJNO = 7;

			private static readonly FieldCodec<uint> ILBMAOOGIKD = FieldCodec.ForUInt32(58u);

			private readonly RepeatedField<uint> BCPCCHFNOAF = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<GFILOIEFEFH> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => HCPJIOHJOOK.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CMAMIGEMOMM CBAEONKPOGK
			{
				get
				{
					return JNNDCBKFFFJ;
				}
				set
				{
					JNNDCBKFFFJ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint AHAEDOHAKAD
			{
				get
				{
					return OLKAEFLCCIG;
				}
				set
				{
					OLKAEFLCCIG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<HHKJNPCAKAK> NAIBLNPMDLM => CKHLJNBABHH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> JDFBANDAHMK => PCMGOIGFEJL;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> DALABLIGBLJ => DCEIPLNHAPN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> BLABKPPBKLP => DABEHALEOEP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> JBBFJOCHCNE => BCPCCHFNOAF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GFILOIEFEFH);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GFILOIEFEFH(GFILOIEFEFH FAGMGGJEEDO)
				: this()
			{
				JNNDCBKFFFJ = FAGMGGJEEDO.JNNDCBKFFFJ;
				OLKAEFLCCIG = FAGMGGJEEDO.OLKAEFLCCIG;
				CKHLJNBABHH = FAGMGGJEEDO.CKHLJNBABHH.Clone();
				PCMGOIGFEJL = FAGMGGJEEDO.PCMGOIGFEJL.Clone();
				DCEIPLNHAPN = FAGMGGJEEDO.DCEIPLNHAPN.Clone();
				DABEHALEOEP = FAGMGGJEEDO.DABEHALEOEP.Clone();
				BCPCCHFNOAF = FAGMGGJEEDO.BCPCCHFNOAF.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GFILOIEFEFH()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GFILOIEFEFH Clone()
			{
				return new GFILOIEFEFH(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(GFILOIEFEFH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.CBAEONKPOGK != CMAMIGEMOMM.Null)
					{
						CBAEONKPOGK = FAGMGGJEEDO.CBAEONKPOGK;
					}
					if (FAGMGGJEEDO.AHAEDOHAKAD != 0)
					{
						AHAEDOHAKAD = FAGMGGJEEDO.AHAEDOHAKAD;
					}
					CKHLJNBABHH.Add(FAGMGGJEEDO.CKHLJNBABHH);
					PCMGOIGFEJL.Add(FAGMGGJEEDO.PCMGOIGFEJL);
					DCEIPLNHAPN.Add(FAGMGGJEEDO.DCEIPLNHAPN);
					DABEHALEOEP.Add(FAGMGGJEEDO.DABEHALEOEP);
					BCPCCHFNOAF.Add(FAGMGGJEEDO.BCPCCHFNOAF);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (CBAEONKPOGK != CMAMIGEMOMM.Null)
				{
					num ^= CBAEONKPOGK.GetHashCode();
				}
				if (AHAEDOHAKAD != 0)
				{
					num ^= AHAEDOHAKAD.GetHashCode();
				}
				num ^= CKHLJNBABHH.GetHashCode();
				num ^= PCMGOIGFEJL.GetHashCode();
				num ^= DCEIPLNHAPN.GetHashCode();
				num ^= DABEHALEOEP.GetHashCode();
				num ^= BCPCCHFNOAF.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(GFILOIEFEFH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (CBAEONKPOGK != FAGMGGJEEDO.CBAEONKPOGK)
				{
					return false;
				}
				if (AHAEDOHAKAD != FAGMGGJEEDO.AHAEDOHAKAD)
				{
					return false;
				}
				if (!CKHLJNBABHH.Equals(FAGMGGJEEDO.CKHLJNBABHH))
				{
					return false;
				}
				if (!PCMGOIGFEJL.Equals(FAGMGGJEEDO.PCMGOIGFEJL))
				{
					return false;
				}
				if (!DCEIPLNHAPN.Equals(FAGMGGJEEDO.DCEIPLNHAPN))
				{
					return false;
				}
				if (!DABEHALEOEP.Equals(FAGMGGJEEDO.DABEHALEOEP))
				{
					return false;
				}
				if (!BCPCCHFNOAF.Equals(FAGMGGJEEDO.BCPCCHFNOAF))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (CBAEONKPOGK != CMAMIGEMOMM.Null)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)CBAEONKPOGK);
				}
				if (AHAEDOHAKAD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(AHAEDOHAKAD);
				}
				num += CKHLJNBABHH.CalculateSize(HPIFMNPALKJ);
				num += PCMGOIGFEJL.CalculateSize(EHLCMLMGICN);
				num += DCEIPLNHAPN.CalculateSize(PDIFNNLFCGN);
				num += DABEHALEOEP.CalculateSize(BICFEEPJELC);
				num += BCPCCHFNOAF.CalculateSize(ILBMAOOGIKD);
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
				if (CBAEONKPOGK != CMAMIGEMOMM.Null)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)CBAEONKPOGK);
				}
				if (AHAEDOHAKAD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(AHAEDOHAKAD);
				}
				CKHLJNBABHH.WriteTo(ref PIDKCNDGKEF, HPIFMNPALKJ);
				PCMGOIGFEJL.WriteTo(ref PIDKCNDGKEF, EHLCMLMGICN);
				DCEIPLNHAPN.WriteTo(ref PIDKCNDGKEF, PDIFNNLFCGN);
				DABEHALEOEP.WriteTo(ref PIDKCNDGKEF, BICFEEPJELC);
				BCPCCHFNOAF.WriteTo(ref PIDKCNDGKEF, ILBMAOOGIKD);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
						CBAEONKPOGK = (CMAMIGEMOMM)NJLELAOLJLP.ReadEnum();
						break;
					case 16u:
						AHAEDOHAKAD = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						CKHLJNBABHH.AddEntriesFrom(ref NJLELAOLJLP, HPIFMNPALKJ);
						break;
					case 32u:
					case 34u:
						PCMGOIGFEJL.AddEntriesFrom(ref NJLELAOLJLP, EHLCMLMGICN);
						break;
					case 40u:
					case 42u:
						DCEIPLNHAPN.AddEntriesFrom(ref NJLELAOLJLP, PDIFNNLFCGN);
						break;
					case 48u:
					case 50u:
						DABEHALEOEP.AddEntriesFrom(ref NJLELAOLJLP, BICFEEPJELC);
						break;
					case 56u:
					case 58u:
						BCPCCHFNOAF.AddEntriesFrom(ref NJLELAOLJLP, ILBMAOOGIKD);
						break;
					}
				}
			}
		}

		public sealed class NPGCAFNECLE : IMessage<NPGCAFNECLE>, IMessage, IEquatable<NPGCAFNECLE>, IDeepCloneable<NPGCAFNECLE>, IBufferMessage
		{
			private static readonly MessageParser<NPGCAFNECLE> MMNJJHHIGGP = new MessageParser<NPGCAFNECLE>(() => new NPGCAFNECLE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GIEFLFHJDDL = 1;

			private static readonly FieldCodec<GFILOIEFEFH> ODINPJPPEEM = FieldCodec.ForMessage(10u, GFILOIEFEFH.IDHIIDONIOL);

			private readonly RepeatedField<GFILOIEFEFH> JPFHCIMLKOE = new RepeatedField<GFILOIEFEFH>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NPGCAFNECLE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HCPJIOHJOOK.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<GFILOIEFEFH> EMDGEONCAAP => JPFHCIMLKOE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				JPFHCIMLKOE.WriteTo(ref PIDKCNDGKEF, ODINPJPPEEM);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NPGCAFNECLE);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NPGCAFNECLE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					JPFHCIMLKOE.Add(FAGMGGJEEDO.JPFHCIMLKOE);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NPGCAFNECLE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!JPFHCIMLKOE.Equals(FAGMGGJEEDO.JPFHCIMLKOE))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NPGCAFNECLE Clone()
			{
				return new NPGCAFNECLE(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NPGCAFNECLE(NPGCAFNECLE FAGMGGJEEDO)
				: this()
			{
				JPFHCIMLKOE = FAGMGGJEEDO.JPFHCIMLKOE.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NPGCAFNECLE()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= JPFHCIMLKOE.GetHashCode();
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
				num += JPFHCIMLKOE.CalculateSize(ODINPJPPEEM);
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
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						JPFHCIMLKOE.AddEntriesFrom(ref NJLELAOLJLP, ODINPJPPEEM);
					}
				}
			}
		}
	}

	private static readonly MessageParser<HCPJIOHJOOK> MMNJJHHIGGP = new MessageParser<HCPJIOHJOOK>(() => new HCPJIOHJOOK());

	private UnknownFieldSet KJKHBLOGOJI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HCPJIOHJOOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HCPJIOHJOOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public HCPJIOHJOOK(HCPJIOHJOOK FAGMGGJEEDO)
		: this()
	{
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCPJIOHJOOK Clone()
	{
		return new HCPJIOHJOOK(this);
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
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HCPJIOHJOOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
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
			KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCPJIOHJOOK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCPJIOHJOOK()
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
}
