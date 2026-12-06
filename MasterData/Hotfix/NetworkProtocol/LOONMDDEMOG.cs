using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LOONMDDEMOG : IMessage<LOONMDDEMOG>, IMessage, IEquatable<LOONMDDEMOG>, IDeepCloneable<LOONMDDEMOG>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class LLPMGKIMGLP
	{
		public sealed class BPNAFCMFHEC : IMessage<BPNAFCMFHEC>, IMessage, IEquatable<BPNAFCMFHEC>, IDeepCloneable<BPNAFCMFHEC>, IBufferMessage
		{
			private static readonly MessageParser<BPNAFCMFHEC> MMNJJHHIGGP = new MessageParser<BPNAFCMFHEC>(() => new BPNAFCMFHEC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LPDMKABEHLJ = 1;

			private uint PPEKMLDDNND;

			public const int HDLMENEDFNM = 2;

			private int CJDOIOMMCGP;

			public const int FJIBPGELAHN = 3;

			private int NBPKMCDPAMO;

			public const int DICENFLAEOH = 4;

			private int NDBFHIHFJEO;

			public const int DPJFGLGHOLN = 5;

			private int ILGCPENHGJG;

			public const int MMJIGHEBBJM = 6;

			private uint GHLPFFMGECG;

			public const int GGKFBHKANLA = 7;

			private uint ANIGEPFCIAD;

			public const int FNAJPFNKCJL = 8;

			private MEIMFDABNLB OABFADLBIAE;

			public const int GBCJIKOLEPM = 9;

			private bool AGPJKIEMPMF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<BPNAFCMFHEC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => LOONMDDEMOG.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int NBDLGELMEMF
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int GBMMNNEEGJI
			{
				get
				{
					return NBPKMCDPAMO;
				}
				set
				{
					NBPKMCDPAMO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int FHDCOFGGCOI
			{
				get
				{
					return NDBFHIHFJEO;
				}
				set
				{
					NDBFHIHFJEO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int FELKPDOMENF
			{
				get
				{
					return ILGCPENHGJG;
				}
				set
				{
					ILGCPENHGJG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint LMDNLBCMGBO
			{
				get
				{
					return GHLPFFMGECG;
				}
				set
				{
					GHLPFFMGECG = value;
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MEIMFDABNLB EIJECAKIIIM
			{
				get
				{
					return OABFADLBIAE;
				}
				set
				{
					OABFADLBIAE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool AEEDENDIJDM
			{
				get
				{
					return AGPJKIEMPMF;
				}
				set
				{
					AGPJKIEMPMF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BPNAFCMFHEC);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BPNAFCMFHEC()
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
				if (OMPKIALFHKL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
				}
				if (NBDLGELMEMF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(NBDLGELMEMF);
				}
				if (GBMMNNEEGJI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt32(GBMMNNEEGJI);
				}
				if (FHDCOFGGCOI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteInt32(FHDCOFGGCOI);
				}
				if (FELKPDOMENF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteInt32(FELKPDOMENF);
				}
				if (LMDNLBCMGBO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(LMDNLBCMGBO);
				}
				if (CBLHHMLLKCE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
				}
				if (EIJECAKIIIM != MEIMFDABNLB.None)
				{
					PIDKCNDGKEF.WriteRawTag(64);
					PIDKCNDGKEF.WriteEnum((int)EIJECAKIIIM);
				}
				if (AEEDENDIJDM)
				{
					PIDKCNDGKEF.WriteRawTag(72);
					PIDKCNDGKEF.WriteBool(AEEDENDIJDM);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BPNAFCMFHEC(BPNAFCMFHEC FAGMGGJEEDO)
				: this()
			{
				PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
				CJDOIOMMCGP = FAGMGGJEEDO.CJDOIOMMCGP;
				NBPKMCDPAMO = FAGMGGJEEDO.NBPKMCDPAMO;
				NDBFHIHFJEO = FAGMGGJEEDO.NDBFHIHFJEO;
				ILGCPENHGJG = FAGMGGJEEDO.ILGCPENHGJG;
				GHLPFFMGECG = FAGMGGJEEDO.GHLPFFMGECG;
				ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
				OABFADLBIAE = FAGMGGJEEDO.OABFADLBIAE;
				AGPJKIEMPMF = FAGMGGJEEDO.AGPJKIEMPMF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (OMPKIALFHKL != 0)
				{
					num ^= OMPKIALFHKL.GetHashCode();
				}
				if (NBDLGELMEMF != 0)
				{
					num ^= NBDLGELMEMF.GetHashCode();
				}
				if (GBMMNNEEGJI != 0)
				{
					num ^= GBMMNNEEGJI.GetHashCode();
				}
				if (FHDCOFGGCOI != 0)
				{
					num ^= FHDCOFGGCOI.GetHashCode();
				}
				if (FELKPDOMENF != 0)
				{
					num ^= FELKPDOMENF.GetHashCode();
				}
				if (LMDNLBCMGBO != 0)
				{
					num ^= LMDNLBCMGBO.GetHashCode();
				}
				if (CBLHHMLLKCE != 0)
				{
					num ^= CBLHHMLLKCE.GetHashCode();
				}
				if (EIJECAKIIIM != MEIMFDABNLB.None)
				{
					num ^= EIJECAKIIIM.GetHashCode();
				}
				if (AEEDENDIJDM)
				{
					num ^= AEEDENDIJDM.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (OMPKIALFHKL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
				}
				if (NBDLGELMEMF != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(NBDLGELMEMF);
				}
				if (GBMMNNEEGJI != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(GBMMNNEEGJI);
				}
				if (FHDCOFGGCOI != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(FHDCOFGGCOI);
				}
				if (FELKPDOMENF != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(FELKPDOMENF);
				}
				if (LMDNLBCMGBO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LMDNLBCMGBO);
				}
				if (CBLHHMLLKCE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
				}
				if (EIJECAKIIIM != MEIMFDABNLB.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)EIJECAKIIIM);
				}
				if (AEEDENDIJDM)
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BPNAFCMFHEC Clone()
			{
				return new BPNAFCMFHEC(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(BPNAFCMFHEC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OMPKIALFHKL != 0)
					{
						OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
					}
					if (FAGMGGJEEDO.NBDLGELMEMF != 0)
					{
						NBDLGELMEMF = FAGMGGJEEDO.NBDLGELMEMF;
					}
					if (FAGMGGJEEDO.GBMMNNEEGJI != 0)
					{
						GBMMNNEEGJI = FAGMGGJEEDO.GBMMNNEEGJI;
					}
					if (FAGMGGJEEDO.FHDCOFGGCOI != 0)
					{
						FHDCOFGGCOI = FAGMGGJEEDO.FHDCOFGGCOI;
					}
					if (FAGMGGJEEDO.FELKPDOMENF != 0)
					{
						FELKPDOMENF = FAGMGGJEEDO.FELKPDOMENF;
					}
					if (FAGMGGJEEDO.LMDNLBCMGBO != 0)
					{
						LMDNLBCMGBO = FAGMGGJEEDO.LMDNLBCMGBO;
					}
					if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
					{
						CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
					}
					if (FAGMGGJEEDO.EIJECAKIIIM != MEIMFDABNLB.None)
					{
						EIJECAKIIIM = FAGMGGJEEDO.EIJECAKIIIM;
					}
					if (FAGMGGJEEDO.AEEDENDIJDM)
					{
						AEEDENDIJDM = FAGMGGJEEDO.AEEDENDIJDM;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(BPNAFCMFHEC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
				{
					return false;
				}
				if (NBDLGELMEMF != FAGMGGJEEDO.NBDLGELMEMF)
				{
					return false;
				}
				if (GBMMNNEEGJI != FAGMGGJEEDO.GBMMNNEEGJI)
				{
					return false;
				}
				if (FHDCOFGGCOI != FAGMGGJEEDO.FHDCOFGGCOI)
				{
					return false;
				}
				if (FELKPDOMENF != FAGMGGJEEDO.FELKPDOMENF)
				{
					return false;
				}
				if (LMDNLBCMGBO != FAGMGGJEEDO.LMDNLBCMGBO)
				{
					return false;
				}
				if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
				{
					return false;
				}
				if (EIJECAKIIIM != FAGMGGJEEDO.EIJECAKIIIM)
				{
					return false;
				}
				if (AEEDENDIJDM != FAGMGGJEEDO.AEEDENDIJDM)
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
						OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						NBDLGELMEMF = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						GBMMNNEEGJI = NJLELAOLJLP.ReadInt32();
						break;
					case 32u:
						FHDCOFGGCOI = NJLELAOLJLP.ReadInt32();
						break;
					case 40u:
						FELKPDOMENF = NJLELAOLJLP.ReadInt32();
						break;
					case 48u:
						LMDNLBCMGBO = NJLELAOLJLP.ReadUInt32();
						break;
					case 56u:
						CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
						break;
					case 64u:
						EIJECAKIIIM = (MEIMFDABNLB)NJLELAOLJLP.ReadEnum();
						break;
					case 72u:
						AEEDENDIJDM = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}
		}

		public sealed class KBBBEJPGBID : IMessage<KBBBEJPGBID>, IMessage, IEquatable<KBBBEJPGBID>, IDeepCloneable<KBBBEJPGBID>, IBufferMessage
		{
			private static readonly MessageParser<KBBBEJPGBID> MMNJJHHIGGP = new MessageParser<KBBBEJPGBID>(() => new KBBBEJPGBID());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int HDLMENEDFNM = 1;

			private int CJDOIOMMCGP;

			public const int FJIBPGELAHN = 2;

			private int NBPKMCDPAMO;

			public const int DPJFGLGHOLN = 3;

			private int ILGCPENHGJG;

			public const int HPABEGDOIAF = 4;

			private uint LBKBNPJGJHB;

			public const int KCCOMKGMGAK = 5;

			private uint EFCHBCLNLGH;

			public const int BNCBIBGAHHC = 6;

			private uint JNKNAGGLHKO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<KBBBEJPGBID> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => LOONMDDEMOG.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int NBDLGELMEMF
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int GBMMNNEEGJI
			{
				get
				{
					return NBPKMCDPAMO;
				}
				set
				{
					NBPKMCDPAMO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int FELKPDOMENF
			{
				get
				{
					return ILGCPENHGJG;
				}
				set
				{
					ILGCPENHGJG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint JBPHBDMPAMD
			{
				get
				{
					return LBKBNPJGJHB;
				}
				set
				{
					LBKBNPJGJHB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint GDEFOKDILKO
			{
				get
				{
					return EFCHBCLNLGH;
				}
				set
				{
					EFCHBCLNLGH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint PNKFOPPLIAJ
			{
				get
				{
					return JNKNAGGLHKO;
				}
				set
				{
					JNKNAGGLHKO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KBBBEJPGBID(KBBBEJPGBID FAGMGGJEEDO)
				: this()
			{
				CJDOIOMMCGP = FAGMGGJEEDO.CJDOIOMMCGP;
				NBPKMCDPAMO = FAGMGGJEEDO.NBPKMCDPAMO;
				ILGCPENHGJG = FAGMGGJEEDO.ILGCPENHGJG;
				LBKBNPJGJHB = FAGMGGJEEDO.LBKBNPJGJHB;
				EFCHBCLNLGH = FAGMGGJEEDO.EFCHBCLNLGH;
				JNKNAGGLHKO = FAGMGGJEEDO.JNKNAGGLHKO;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KBBBEJPGBID FAGMGGJEEDO)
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
				if (GBMMNNEEGJI != FAGMGGJEEDO.GBMMNNEEGJI)
				{
					return false;
				}
				if (FELKPDOMENF != FAGMGGJEEDO.FELKPDOMENF)
				{
					return false;
				}
				if (JBPHBDMPAMD != FAGMGGJEEDO.JBPHBDMPAMD)
				{
					return false;
				}
				if (GDEFOKDILKO != FAGMGGJEEDO.GDEFOKDILKO)
				{
					return false;
				}
				if (PNKFOPPLIAJ != FAGMGGJEEDO.PNKFOPPLIAJ)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KBBBEJPGBID()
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
				if (NBDLGELMEMF != 0)
				{
					num ^= NBDLGELMEMF.GetHashCode();
				}
				if (GBMMNNEEGJI != 0)
				{
					num ^= GBMMNNEEGJI.GetHashCode();
				}
				if (FELKPDOMENF != 0)
				{
					num ^= FELKPDOMENF.GetHashCode();
				}
				if (JBPHBDMPAMD != 0)
				{
					num ^= JBPHBDMPAMD.GetHashCode();
				}
				if (GDEFOKDILKO != 0)
				{
					num ^= GDEFOKDILKO.GetHashCode();
				}
				if (PNKFOPPLIAJ != 0)
				{
					num ^= PNKFOPPLIAJ.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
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
			public int CalculateSize()
			{
				int num = 0;
				if (NBDLGELMEMF != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(NBDLGELMEMF);
				}
				if (GBMMNNEEGJI != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(GBMMNNEEGJI);
				}
				if (FELKPDOMENF != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(FELKPDOMENF);
				}
				if (JBPHBDMPAMD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JBPHBDMPAMD);
				}
				if (GDEFOKDILKO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GDEFOKDILKO);
				}
				if (PNKFOPPLIAJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PNKFOPPLIAJ);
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
				if (NBDLGELMEMF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt32(NBDLGELMEMF);
				}
				if (GBMMNNEEGJI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(GBMMNNEEGJI);
				}
				if (FELKPDOMENF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt32(FELKPDOMENF);
				}
				if (JBPHBDMPAMD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(JBPHBDMPAMD);
				}
				if (GDEFOKDILKO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(GDEFOKDILKO);
				}
				if (PNKFOPPLIAJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(PNKFOPPLIAJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(KBBBEJPGBID FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NBDLGELMEMF != 0)
					{
						NBDLGELMEMF = FAGMGGJEEDO.NBDLGELMEMF;
					}
					if (FAGMGGJEEDO.GBMMNNEEGJI != 0)
					{
						GBMMNNEEGJI = FAGMGGJEEDO.GBMMNNEEGJI;
					}
					if (FAGMGGJEEDO.FELKPDOMENF != 0)
					{
						FELKPDOMENF = FAGMGGJEEDO.FELKPDOMENF;
					}
					if (FAGMGGJEEDO.JBPHBDMPAMD != 0)
					{
						JBPHBDMPAMD = FAGMGGJEEDO.JBPHBDMPAMD;
					}
					if (FAGMGGJEEDO.GDEFOKDILKO != 0)
					{
						GDEFOKDILKO = FAGMGGJEEDO.GDEFOKDILKO;
					}
					if (FAGMGGJEEDO.PNKFOPPLIAJ != 0)
					{
						PNKFOPPLIAJ = FAGMGGJEEDO.PNKFOPPLIAJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KBBBEJPGBID);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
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
						NBDLGELMEMF = NJLELAOLJLP.ReadInt32();
						break;
					case 16u:
						GBMMNNEEGJI = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						FELKPDOMENF = NJLELAOLJLP.ReadInt32();
						break;
					case 32u:
						JBPHBDMPAMD = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						GDEFOKDILKO = NJLELAOLJLP.ReadUInt32();
						break;
					case 48u:
						PNKFOPPLIAJ = NJLELAOLJLP.ReadUInt32();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KBBBEJPGBID Clone()
			{
				return new KBBBEJPGBID(this);
			}
		}
	}

	private static readonly MessageParser<LOONMDDEMOG> MMNJJHHIGGP = new MessageParser<LOONMDDEMOG>(() => new LOONMDDEMOG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int GIMCMGBDADO = 2;

	private uint NAJGFJAGDGJ;

	public const int OHDLDDKACKN = 3;

	private EGAHAJMOIEO OHEKKFEFIIN;

	public const int LKPBJFDBGIJ = 4;

	private static readonly FieldCodec<LLPMGKIMGLP.BPNAFCMFHEC> CDJAKNNAJPL = FieldCodec.ForMessage(34u, LLPMGKIMGLP.BPNAFCMFHEC.IDHIIDONIOL);

	private readonly RepeatedField<LLPMGKIMGLP.BPNAFCMFHEC> BBNALJPIKLN = new RepeatedField<LLPMGKIMGLP.BPNAFCMFHEC>();

	public const int GGCDIHPNAKE = 5;

	private LLPMGKIMGLP.KBBBEJPGBID PAIPMJPHLKO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LOONMDDEMOG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BEILDEGLDFI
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
	public EGAHAJMOIEO KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LLPMGKIMGLP.BPNAFCMFHEC> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LLPMGKIMGLP.KBBBEJPGBID AFCENJIMHOP
	{
		get
		{
			return PAIPMJPHLKO;
		}
		set
		{
			PAIPMJPHLKO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LOONMDDEMOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.BEILDEGLDFI != 0)
		{
			BEILDEGLDFI = FAGMGGJEEDO.BEILDEGLDFI;
		}
		if (FAGMGGJEEDO.KMJFHKHIHJC != EGAHAJMOIEO.None)
		{
			KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
		}
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		if (FAGMGGJEEDO.PAIPMJPHLKO != null)
		{
			if (PAIPMJPHLKO == null)
			{
				AFCENJIMHOP = new LLPMGKIMGLP.KBBBEJPGBID();
			}
			AFCENJIMHOP.MergeFrom(FAGMGGJEEDO.AFCENJIMHOP);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (BEILDEGLDFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BEILDEGLDFI);
		}
		if (KMJFHKHIHJC != EGAHAJMOIEO.None)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)KMJFHKHIHJC);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		if (PAIPMJPHLKO != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(AFCENJIMHOP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (BEILDEGLDFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BEILDEGLDFI);
		}
		if (KMJFHKHIHJC != EGAHAJMOIEO.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KMJFHKHIHJC);
		}
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		if (PAIPMJPHLKO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AFCENJIMHOP);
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BEILDEGLDFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KMJFHKHIHJC = (EGAHAJMOIEO)NJLELAOLJLP.ReadEnum();
				break;
			case 34u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 42u:
				if (PAIPMJPHLKO == null)
				{
					AFCENJIMHOP = new LLPMGKIMGLP.KBBBEJPGBID();
				}
				NJLELAOLJLP.ReadMessage(AFCENJIMHOP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (BEILDEGLDFI != 0)
		{
			num ^= BEILDEGLDFI.GetHashCode();
		}
		if (KMJFHKHIHJC != EGAHAJMOIEO.None)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		num ^= BBNALJPIKLN.GetHashCode();
		if (PAIPMJPHLKO != null)
		{
			num ^= AFCENJIMHOP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LOONMDDEMOG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LOONMDDEMOG Clone()
	{
		return new LOONMDDEMOG(this);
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
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LOONMDDEMOG(LOONMDDEMOG FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		NAJGFJAGDGJ = FAGMGGJEEDO.NAJGFJAGDGJ;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		PAIPMJPHLKO = ((FAGMGGJEEDO.PAIPMJPHLKO != null) ? FAGMGGJEEDO.PAIPMJPHLKO.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LOONMDDEMOG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LOONMDDEMOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (BEILDEGLDFI != FAGMGGJEEDO.BEILDEGLDFI)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (!object.Equals(AFCENJIMHOP, FAGMGGJEEDO.AFCENJIMHOP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
