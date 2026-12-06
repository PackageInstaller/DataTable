using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HPIICOMCHON : IMessage<HPIICOMCHON>, IMessage, IEquatable<HPIICOMCHON>, IDeepCloneable<HPIICOMCHON>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class ADDOHEIMEEN
	{
		public sealed class BKPCLMFGMEC : IMessage<BKPCLMFGMEC>, IMessage, IEquatable<BKPCLMFGMEC>, IDeepCloneable<BKPCLMFGMEC>, IBufferMessage
		{
			private static readonly MessageParser<BKPCLMFGMEC> MMNJJHHIGGP = new MessageParser<BKPCLMFGMEC>(() => new BKPCLMFGMEC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int NPLDAGIPMHO = 1;

			private ulong LOGJHFKHMBL;

			public const int GGOECJMOCLC = 2;

			private string BIEBIKNGKIC = "";

			public const int GGKFBHKANLA = 3;

			private uint ANIGEPFCIAD;

			public const int BIBOJALDHHK = 4;

			private uint IMKOFBAJBII;

			public const int JPKNPDLNHFP = 5;

			private uint MNCOAKOCBKF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BKPCLMFGMEC> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => HPIICOMCHON.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
			public string MOLMKCBPIAH
			{
				get
				{
					return BIEBIKNGKIC;
				}
				set
				{
					BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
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
			public uint IEPCNPBNCON
			{
				get
				{
					return IMKOFBAJBII;
				}
				set
				{
					IMKOFBAJBII = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint FBNJHONFMOB
			{
				get
				{
					return MNCOAKOCBKF;
				}
				set
				{
					MNCOAKOCBKF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BKPCLMFGMEC(BKPCLMFGMEC FAGMGGJEEDO)
				: this()
			{
				LOGJHFKHMBL = FAGMGGJEEDO.LOGJHFKHMBL;
				BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
				ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
				IMKOFBAJBII = FAGMGGJEEDO.IMKOFBAJBII;
				MNCOAKOCBKF = FAGMGGJEEDO.MNCOAKOCBKF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(BKPCLMFGMEC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (JKGLMHDDPKA != FAGMGGJEEDO.JKGLMHDDPKA)
				{
					return false;
				}
				if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
				{
					return false;
				}
				if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
				{
					return false;
				}
				if (IEPCNPBNCON != FAGMGGJEEDO.IEPCNPBNCON)
				{
					return false;
				}
				if (FBNJHONFMOB != FAGMGGJEEDO.FBNJHONFMOB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (JKGLMHDDPKA != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(JKGLMHDDPKA);
				}
				if (MOLMKCBPIAH.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
				}
				if (CBLHHMLLKCE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
				}
				if (IEPCNPBNCON != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(IEPCNPBNCON);
				}
				if (FBNJHONFMOB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(FBNJHONFMOB);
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
			public override int GetHashCode()
			{
				int num = 1;
				if (JKGLMHDDPKA != 0L)
				{
					num ^= JKGLMHDDPKA.GetHashCode();
				}
				if (MOLMKCBPIAH.Length != 0)
				{
					num ^= MOLMKCBPIAH.GetHashCode();
				}
				if (CBLHHMLLKCE != 0)
				{
					num ^= CBLHHMLLKCE.GetHashCode();
				}
				if (IEPCNPBNCON != 0)
				{
					num ^= IEPCNPBNCON.GetHashCode();
				}
				if (FBNJHONFMOB != 0)
				{
					num ^= FBNJHONFMOB.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BKPCLMFGMEC);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BKPCLMFGMEC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.JKGLMHDDPKA != 0L)
					{
						JKGLMHDDPKA = FAGMGGJEEDO.JKGLMHDDPKA;
					}
					if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
					{
						MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
					}
					if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
					{
						CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
					}
					if (FAGMGGJEEDO.IEPCNPBNCON != 0)
					{
						IEPCNPBNCON = FAGMGGJEEDO.IEPCNPBNCON;
					}
					if (FAGMGGJEEDO.FBNJHONFMOB != 0)
					{
						FBNJHONFMOB = FAGMGGJEEDO.FBNJHONFMOB;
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (JKGLMHDDPKA != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(JKGLMHDDPKA);
				}
				if (MOLMKCBPIAH.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
				}
				if (CBLHHMLLKCE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
				}
				if (IEPCNPBNCON != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IEPCNPBNCON);
				}
				if (FBNJHONFMOB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FBNJHONFMOB);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BKPCLMFGMEC()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BKPCLMFGMEC Clone()
			{
				return new BKPCLMFGMEC(this);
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
						JKGLMHDDPKA = NJLELAOLJLP.ReadUInt64();
						break;
					case 18u:
						MOLMKCBPIAH = NJLELAOLJLP.ReadString();
						break;
					case 24u:
						CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						IEPCNPBNCON = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						FBNJHONFMOB = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}
		}

		public sealed class PALMAMMLMCJ : IMessage<PALMAMMLMCJ>, IMessage, IEquatable<PALMAMMLMCJ>, IDeepCloneable<PALMAMMLMCJ>, IBufferMessage
		{
			private static readonly MessageParser<PALMAMMLMCJ> MMNJJHHIGGP = new MessageParser<PALMAMMLMCJ>(() => new PALMAMMLMCJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GICBLNMMMCN = 1;

			private long OAJIJANJPGC;

			public const int FEOJMGKMKPC = 2;

			private BKPCLMFGMEC LHLPMPENMEA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<PALMAMMLMCJ> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => HPIICOMCHON.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public long ICKMCKCFEHB
			{
				get
				{
					return OAJIJANJPGC;
				}
				set
				{
					OAJIJANJPGC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BKPCLMFGMEC EEBMOILPMBO
			{
				get
				{
					return LHLPMPENMEA;
				}
				set
				{
					LHLPMPENMEA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (ICKMCKCFEHB != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(ICKMCKCFEHB);
				}
				if (LHLPMPENMEA != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(EEBMOILPMBO);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PALMAMMLMCJ(PALMAMMLMCJ FAGMGGJEEDO)
				: this()
			{
				OAJIJANJPGC = FAGMGGJEEDO.OAJIJANJPGC;
				LHLPMPENMEA = ((FAGMGGJEEDO.LHLPMPENMEA != null) ? FAGMGGJEEDO.LHLPMPENMEA.Clone() : null);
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
						ICKMCKCFEHB = NJLELAOLJLP.ReadInt64();
						break;
					case 18u:
						if (LHLPMPENMEA == null)
						{
							EEBMOILPMBO = new BKPCLMFGMEC();
						}
						NJLELAOLJLP.ReadMessage(EEBMOILPMBO);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (ICKMCKCFEHB != 0L)
				{
					num ^= ICKMCKCFEHB.GetHashCode();
				}
				if (LHLPMPENMEA != null)
				{
					num ^= EEBMOILPMBO.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PALMAMMLMCJ);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PALMAMMLMCJ Clone()
			{
				return new PALMAMMLMCJ(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(PALMAMMLMCJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (ICKMCKCFEHB != FAGMGGJEEDO.ICKMCKCFEHB)
				{
					return false;
				}
				if (!object.Equals(EEBMOILPMBO, FAGMGGJEEDO.EEBMOILPMBO))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PALMAMMLMCJ()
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (ICKMCKCFEHB != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt64(ICKMCKCFEHB);
				}
				if (LHLPMPENMEA != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(EEBMOILPMBO);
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PALMAMMLMCJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.ICKMCKCFEHB != 0L)
				{
					ICKMCKCFEHB = FAGMGGJEEDO.ICKMCKCFEHB;
				}
				if (FAGMGGJEEDO.LHLPMPENMEA != null)
				{
					if (LHLPMPENMEA == null)
					{
						EEBMOILPMBO = new BKPCLMFGMEC();
					}
					EEBMOILPMBO.MergeFrom(FAGMGGJEEDO.EEBMOILPMBO);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class FLLKMGOKGNC : IMessage<FLLKMGOKGNC>, IMessage, IEquatable<FLLKMGOKGNC>, IDeepCloneable<FLLKMGOKGNC>, IBufferMessage
		{
			private static readonly MessageParser<FLLKMGOKGNC> MMNJJHHIGGP = new MessageParser<FLLKMGOKGNC>(() => new FLLKMGOKGNC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MHPLBGJBELD = 1;

			private long OOIKODCJJLD;

			public const int DFHCMDJPIHH = 2;

			private bool GAABJNGGMEH;

			public const int FEOJMGKMKPC = 3;

			private BKPCLMFGMEC LHLPMPENMEA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FLLKMGOKGNC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HPIICOMCHON.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long HNIOOHFFICJ
			{
				get
				{
					return OOIKODCJJLD;
				}
				set
				{
					OOIKODCJJLD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool ODKPOEPNFJF
			{
				get
				{
					return GAABJNGGMEH;
				}
				set
				{
					GAABJNGGMEH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BKPCLMFGMEC EEBMOILPMBO
			{
				get
				{
					return LHLPMPENMEA;
				}
				set
				{
					LHLPMPENMEA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (HNIOOHFFICJ != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(HNIOOHFFICJ);
				}
				if (ODKPOEPNFJF)
				{
					num += 2;
				}
				if (LHLPMPENMEA != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(EEBMOILPMBO);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FLLKMGOKGNC()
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FLLKMGOKGNC);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FLLKMGOKGNC Clone()
			{
				return new FLLKMGOKGNC(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HNIOOHFFICJ != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt64(HNIOOHFFICJ);
				}
				if (ODKPOEPNFJF)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(ODKPOEPNFJF);
				}
				if (LHLPMPENMEA != null)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(EEBMOILPMBO);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FLLKMGOKGNC(FLLKMGOKGNC FAGMGGJEEDO)
				: this()
			{
				OOIKODCJJLD = FAGMGGJEEDO.OOIKODCJJLD;
				GAABJNGGMEH = FAGMGGJEEDO.GAABJNGGMEH;
				LHLPMPENMEA = ((FAGMGGJEEDO.LHLPMPENMEA != null) ? FAGMGGJEEDO.LHLPMPENMEA.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FLLKMGOKGNC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.HNIOOHFFICJ != 0L)
				{
					HNIOOHFFICJ = FAGMGGJEEDO.HNIOOHFFICJ;
				}
				if (FAGMGGJEEDO.ODKPOEPNFJF)
				{
					ODKPOEPNFJF = FAGMGGJEEDO.ODKPOEPNFJF;
				}
				if (FAGMGGJEEDO.LHLPMPENMEA != null)
				{
					if (LHLPMPENMEA == null)
					{
						EEBMOILPMBO = new BKPCLMFGMEC();
					}
					EEBMOILPMBO.MergeFrom(FAGMGGJEEDO.EEBMOILPMBO);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
						HNIOOHFFICJ = NJLELAOLJLP.ReadInt64();
						break;
					case 16u:
						ODKPOEPNFJF = NJLELAOLJLP.ReadBool();
						break;
					case 26u:
						if (LHLPMPENMEA == null)
						{
							EEBMOILPMBO = new BKPCLMFGMEC();
						}
						NJLELAOLJLP.ReadMessage(EEBMOILPMBO);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FLLKMGOKGNC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HNIOOHFFICJ != FAGMGGJEEDO.HNIOOHFFICJ)
				{
					return false;
				}
				if (ODKPOEPNFJF != FAGMGGJEEDO.ODKPOEPNFJF)
				{
					return false;
				}
				if (!object.Equals(EEBMOILPMBO, FAGMGGJEEDO.EEBMOILPMBO))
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
				if (HNIOOHFFICJ != 0L)
				{
					num ^= HNIOOHFFICJ.GetHashCode();
				}
				if (ODKPOEPNFJF)
				{
					num ^= ODKPOEPNFJF.GetHashCode();
				}
				if (LHLPMPENMEA != null)
				{
					num ^= EEBMOILPMBO.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<HPIICOMCHON> MMNJJHHIGGP = new MessageParser<HPIICOMCHON>(() => new HPIICOMCHON());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int LLOKNBBAKNK = 5;

	private ADDOHEIMEEN.PALMAMMLMCJ BCJCELOJGFB;

	public const int KPOMJGCDHHE = 6;

	private ADDOHEIMEEN.FLLKMGOKGNC BHIKMLLIAOD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HPIICOMCHON> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SocialReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong EEKPIJAHOFK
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
	public ADDOHEIMEEN.PALMAMMLMCJ LOICCCNFFCA
	{
		get
		{
			return BCJCELOJGFB;
		}
		set
		{
			BCJCELOJGFB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ADDOHEIMEEN.FLLKMGOKGNC GPKEJKMJNEA
	{
		get
		{
			return BHIKMLLIAOD;
		}
		set
		{
			BHIKMLLIAOD = value;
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
	public HPIICOMCHON Clone()
	{
		return new HPIICOMCHON(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (BCJCELOJGFB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LOICCCNFFCA);
		}
		if (BHIKMLLIAOD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GPKEJKMJNEA);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 42u:
				if (BCJCELOJGFB == null)
				{
					LOICCCNFFCA = new ADDOHEIMEEN.PALMAMMLMCJ();
				}
				NJLELAOLJLP.ReadMessage(LOICCCNFFCA);
				break;
			case 50u:
				if (BHIKMLLIAOD == null)
				{
					GPKEJKMJNEA = new ADDOHEIMEEN.FLLKMGOKGNC();
				}
				NJLELAOLJLP.ReadMessage(GPKEJKMJNEA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPIICOMCHON);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HPIICOMCHON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.BCJCELOJGFB != null)
		{
			if (BCJCELOJGFB == null)
			{
				LOICCCNFFCA = new ADDOHEIMEEN.PALMAMMLMCJ();
			}
			LOICCCNFFCA.MergeFrom(FAGMGGJEEDO.LOICCCNFFCA);
		}
		if (FAGMGGJEEDO.BHIKMLLIAOD != null)
		{
			if (BHIKMLLIAOD == null)
			{
				GPKEJKMJNEA = new ADDOHEIMEEN.FLLKMGOKGNC();
			}
			GPKEJKMJNEA.MergeFrom(FAGMGGJEEDO.GPKEJKMJNEA);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HPIICOMCHON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (!object.Equals(LOICCCNFFCA, FAGMGGJEEDO.LOICCCNFFCA))
		{
			return false;
		}
		if (!object.Equals(GPKEJKMJNEA, FAGMGGJEEDO.GPKEJKMJNEA))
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
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (BCJCELOJGFB != null)
		{
			num ^= LOICCCNFFCA.GetHashCode();
		}
		if (BHIKMLLIAOD != null)
		{
			num ^= GPKEJKMJNEA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPIICOMCHON(HPIICOMCHON FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		BCJCELOJGFB = ((FAGMGGJEEDO.BCJCELOJGFB != null) ? FAGMGGJEEDO.BCJCELOJGFB.Clone() : null);
		BHIKMLLIAOD = ((FAGMGGJEEDO.BHIKMLLIAOD != null) ? FAGMGGJEEDO.BHIKMLLIAOD.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (BCJCELOJGFB != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(LOICCCNFFCA);
		}
		if (BHIKMLLIAOD != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(GPKEJKMJNEA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPIICOMCHON()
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
