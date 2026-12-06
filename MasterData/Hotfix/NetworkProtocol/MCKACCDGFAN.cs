using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MCKACCDGFAN : IMessage<MCKACCDGFAN>, IMessage, IEquatable<MCKACCDGFAN>, IDeepCloneable<MCKACCDGFAN>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class NKPJEFABGOO
	{
		public sealed class GIELDAMBHKC : IMessage<GIELDAMBHKC>, IMessage, IEquatable<GIELDAMBHKC>, IDeepCloneable<GIELDAMBHKC>, IBufferMessage
		{
			private static readonly MessageParser<GIELDAMBHKC> MMNJJHHIGGP = new MessageParser<GIELDAMBHKC>(() => new GIELDAMBHKC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int MBKDANLEPDK = 2;

			private uint GCMIOPOCHGH;

			public const int BPDABNBFHPO = 3;

			private FFMHDHAAPBF BAFKMLEJELN;

			public const int DGHNFBFCNLN = 4;

			private bool BINHKEKJGAN;

			public const int BMNFKFKJGEJ = 5;

			private bool ICPNNJOPGGP;

			public const int NJCHAOACHEG = 6;

			private uint AIKFGFOBDGJ;

			public const int NLIMNCJNEIO = 7;

			private bool IOOMEJGMMCE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<GIELDAMBHKC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => MCKACCDGFAN.AJBGJDMNCDO.NestedTypes.get_Item(1);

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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint NLCEOGLCJCH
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FFMHDHAAPBF LONMAOABDJL
			{
				get
				{
					return BAFKMLEJELN;
				}
				set
				{
					BAFKMLEJELN = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool HGKGPMHDHIJ
			{
				get
				{
					return BINHKEKJGAN;
				}
				set
				{
					BINHKEKJGAN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool LMBCAOKEOEC
			{
				get
				{
					return ICPNNJOPGGP;
				}
				set
				{
					ICPNNJOPGGP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BAKDNICPCLE
			{
				get
				{
					return AIKFGFOBDGJ;
				}
				set
				{
					AIKFGFOBDGJ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool HFPDINMLNDE
			{
				get
				{
					return IOOMEJGMMCE;
				}
				set
				{
					IOOMEJGMMCE = value;
				}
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
				if (NLCEOGLCJCH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
				}
				if (BAFKMLEJELN != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LONMAOABDJL);
				}
				if (HGKGPMHDHIJ)
				{
					num += 2;
				}
				if (LMBCAOKEOEC)
				{
					num += 2;
				}
				if (BAKDNICPCLE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BAKDNICPCLE);
				}
				if (HFPDINMLNDE)
				{
					num += 2;
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GIELDAMBHKC);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(GIELDAMBHKC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
				{
					NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
				}
				if (FAGMGGJEEDO.BAFKMLEJELN != null)
				{
					if (BAFKMLEJELN == null)
					{
						LONMAOABDJL = new FFMHDHAAPBF();
					}
					LONMAOABDJL.MergeFrom(FAGMGGJEEDO.LONMAOABDJL);
				}
				if (FAGMGGJEEDO.HGKGPMHDHIJ)
				{
					HGKGPMHDHIJ = FAGMGGJEEDO.HGKGPMHDHIJ;
				}
				if (FAGMGGJEEDO.LMBCAOKEOEC)
				{
					LMBCAOKEOEC = FAGMGGJEEDO.LMBCAOKEOEC;
				}
				if (FAGMGGJEEDO.BAKDNICPCLE != 0)
				{
					BAKDNICPCLE = FAGMGGJEEDO.BAKDNICPCLE;
				}
				if (FAGMGGJEEDO.HFPDINMLNDE)
				{
					HFPDINMLNDE = FAGMGGJEEDO.HFPDINMLNDE;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(GIELDAMBHKC FAGMGGJEEDO)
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
				if (!object.Equals(LONMAOABDJL, FAGMGGJEEDO.LONMAOABDJL))
				{
					return false;
				}
				if (HGKGPMHDHIJ != FAGMGGJEEDO.HGKGPMHDHIJ)
				{
					return false;
				}
				if (LMBCAOKEOEC != FAGMGGJEEDO.LMBCAOKEOEC)
				{
					return false;
				}
				if (BAKDNICPCLE != FAGMGGJEEDO.BAKDNICPCLE)
				{
					return false;
				}
				if (HFPDINMLNDE != FAGMGGJEEDO.HFPDINMLNDE)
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						if (BAFKMLEJELN == null)
						{
							LONMAOABDJL = new FFMHDHAAPBF();
						}
						NJLELAOLJLP.ReadMessage(LONMAOABDJL);
						break;
					case 32u:
						HGKGPMHDHIJ = NJLELAOLJLP.ReadBool();
						break;
					case 40u:
						LMBCAOKEOEC = NJLELAOLJLP.ReadBool();
						break;
					case 48u:
						BAKDNICPCLE = NJLELAOLJLP.ReadUInt32();
						break;
					case 56u:
						HFPDINMLNDE = NJLELAOLJLP.ReadBool();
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
				if (NLCEOGLCJCH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
				}
				if (BAFKMLEJELN != null)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(LONMAOABDJL);
				}
				if (HGKGPMHDHIJ)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteBool(HGKGPMHDHIJ);
				}
				if (LMBCAOKEOEC)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteBool(LMBCAOKEOEC);
				}
				if (BAKDNICPCLE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(BAKDNICPCLE);
				}
				if (HFPDINMLNDE)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteBool(HFPDINMLNDE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GIELDAMBHKC Clone()
			{
				return new GIELDAMBHKC(this);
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
				if (NLCEOGLCJCH != 0)
				{
					num ^= NLCEOGLCJCH.GetHashCode();
				}
				if (BAFKMLEJELN != null)
				{
					num ^= LONMAOABDJL.GetHashCode();
				}
				if (HGKGPMHDHIJ)
				{
					num ^= HGKGPMHDHIJ.GetHashCode();
				}
				if (LMBCAOKEOEC)
				{
					num ^= LMBCAOKEOEC.GetHashCode();
				}
				if (BAKDNICPCLE != 0)
				{
					num ^= BAKDNICPCLE.GetHashCode();
				}
				if (HFPDINMLNDE)
				{
					num ^= HFPDINMLNDE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GIELDAMBHKC(GIELDAMBHKC FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
				BAFKMLEJELN = ((FAGMGGJEEDO.BAFKMLEJELN != null) ? FAGMGGJEEDO.BAFKMLEJELN.Clone() : null);
				BINHKEKJGAN = FAGMGGJEEDO.BINHKEKJGAN;
				ICPNNJOPGGP = FAGMGGJEEDO.ICPNNJOPGGP;
				AIKFGFOBDGJ = FAGMGGJEEDO.AIKFGFOBDGJ;
				IOOMEJGMMCE = FAGMGGJEEDO.IOOMEJGMMCE;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GIELDAMBHKC()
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}

		public sealed class FFMHDHAAPBF : IMessage<FFMHDHAAPBF>, IMessage, IEquatable<FFMHDHAAPBF>, IDeepCloneable<FFMHDHAAPBF>, IBufferMessage
		{
			private static readonly MessageParser<FFMHDHAAPBF> MMNJJHHIGGP = new MessageParser<FFMHDHAAPBF>(() => new FFMHDHAAPBF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int MLJGKEFAFDN = 2;

			private uint BKPFCIHPLEK;

			public const int ONFADPCGLDC = 3;

			private uint BLKIACCPGKK;

			public const int KLCEGGFPIJB = 4;

			private static readonly MapField<uint, uint>.Codec JPFLNECNACM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

			private readonly MapField<uint, uint> FNIMJELGAFK = new MapField<uint, uint>();

			public const int OICJPKIDBFM = 5;

			private uint CLMLKMICHDI;

			public const int EHLGAFOIELE = 6;

			private static readonly FieldCodec<LBAGHINDFLB> POKJOBJGPLE = FieldCodec.ForMessage(50u, LBAGHINDFLB.IDHIIDONIOL);

			private readonly RepeatedField<LBAGHINDFLB> GMAFLJHCDOF = new RepeatedField<LBAGHINDFLB>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FFMHDHAAPBF> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => MCKACCDGFAN.AJBGJDMNCDO.NestedTypes.get_Item(2);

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
			public uint BPBOIKKJPMH
			{
				get
				{
					return BKPFCIHPLEK;
				}
				set
				{
					BKPFCIHPLEK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint JCBJHODABPF
			{
				get
				{
					return BLKIACCPGKK;
				}
				set
				{
					BLKIACCPGKK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> FDNJDBBMELL => FNIMJELGAFK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BHIIBCPEPKG
			{
				get
				{
					return CLMLKMICHDI;
				}
				set
				{
					CLMLKMICHDI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<LBAGHINDFLB> ILLHECMNMDK => GMAFLJHCDOF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (BPBOIKKJPMH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(BPBOIKKJPMH);
				}
				if (JCBJHODABPF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(JCBJHODABPF);
				}
				FNIMJELGAFK.WriteTo(ref PIDKCNDGKEF, JPFLNECNACM);
				if (BHIIBCPEPKG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(BHIIBCPEPKG);
				}
				GMAFLJHCDOF.WriteTo(ref PIDKCNDGKEF, POKJOBJGPLE);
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
						BPBOIKKJPMH = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						JCBJHODABPF = NJLELAOLJLP.ReadUInt32();
						break;
					case 34u:
						FNIMJELGAFK.AddEntriesFrom(ref NJLELAOLJLP, JPFLNECNACM);
						break;
					case 40u:
						BHIIBCPEPKG = NJLELAOLJLP.ReadUInt32();
						break;
					case 50u:
						GMAFLJHCDOF.AddEntriesFrom(ref NJLELAOLJLP, POKJOBJGPLE);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FFMHDHAAPBF()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FFMHDHAAPBF(FFMHDHAAPBF FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				BKPFCIHPLEK = FAGMGGJEEDO.BKPFCIHPLEK;
				BLKIACCPGKK = FAGMGGJEEDO.BLKIACCPGKK;
				FNIMJELGAFK = FAGMGGJEEDO.FNIMJELGAFK.Clone();
				CLMLKMICHDI = FAGMGGJEEDO.CLMLKMICHDI;
				GMAFLJHCDOF = FAGMGGJEEDO.GMAFLJHCDOF.Clone();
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
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (BPBOIKKJPMH != 0)
				{
					num ^= BPBOIKKJPMH.GetHashCode();
				}
				if (JCBJHODABPF != 0)
				{
					num ^= JCBJHODABPF.GetHashCode();
				}
				num ^= FDNJDBBMELL.GetHashCode();
				if (BHIIBCPEPKG != 0)
				{
					num ^= BHIIBCPEPKG.GetHashCode();
				}
				num ^= GMAFLJHCDOF.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FFMHDHAAPBF);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FFMHDHAAPBF Clone()
			{
				return new FFMHDHAAPBF(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(FFMHDHAAPBF FAGMGGJEEDO)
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
				if (BPBOIKKJPMH != FAGMGGJEEDO.BPBOIKKJPMH)
				{
					return false;
				}
				if (JCBJHODABPF != FAGMGGJEEDO.JCBJHODABPF)
				{
					return false;
				}
				if (!FDNJDBBMELL.Equals(FAGMGGJEEDO.FDNJDBBMELL))
				{
					return false;
				}
				if (BHIIBCPEPKG != FAGMGGJEEDO.BHIIBCPEPKG)
				{
					return false;
				}
				if (!GMAFLJHCDOF.Equals(FAGMGGJEEDO.GMAFLJHCDOF))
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
				if (BPBOIKKJPMH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BPBOIKKJPMH);
				}
				if (JCBJHODABPF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JCBJHODABPF);
				}
				num += FNIMJELGAFK.CalculateSize(JPFLNECNACM);
				if (BHIIBCPEPKG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BHIIBCPEPKG);
				}
				num += GMAFLJHCDOF.CalculateSize(POKJOBJGPLE);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FFMHDHAAPBF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.BPBOIKKJPMH != 0)
					{
						BPBOIKKJPMH = FAGMGGJEEDO.BPBOIKKJPMH;
					}
					if (FAGMGGJEEDO.JCBJHODABPF != 0)
					{
						JCBJHODABPF = FAGMGGJEEDO.JCBJHODABPF;
					}
					FNIMJELGAFK.Add(FAGMGGJEEDO.FNIMJELGAFK);
					if (FAGMGGJEEDO.BHIIBCPEPKG != 0)
					{
						BHIIBCPEPKG = FAGMGGJEEDO.BHIIBCPEPKG;
					}
					GMAFLJHCDOF.Add(FAGMGGJEEDO.GMAFLJHCDOF);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}
	}

	private static readonly MessageParser<MCKACCDGFAN> MMNJJHHIGGP = new MessageParser<MCKACCDGFAN>(() => new MCKACCDGFAN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LFICDCOHGLF = 1;

	private static readonly MapField<uint, NKPJEFABGOO.GIELDAMBHKC>.Codec GJHCIAJDKNK = new MapField<uint, NKPJEFABGOO.GIELDAMBHKC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NKPJEFABGOO.GIELDAMBHKC.IDHIIDONIOL), 10u);

	private readonly MapField<uint, NKPJEFABGOO.GIELDAMBHKC> KECKOODOAJP = new MapField<uint, NKPJEFABGOO.GIELDAMBHKC>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MCKACCDGFAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NKPJEFABGOO.GIELDAMBHKC> CONMKNPOAPA => KECKOODOAJP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MCKACCDGFAN(MCKACCDGFAN FAGMGGJEEDO)
		: this()
	{
		KECKOODOAJP = FAGMGGJEEDO.KECKOODOAJP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MCKACCDGFAN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CONMKNPOAPA.GetHashCode();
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
		num += KECKOODOAJP.CalculateSize(GJHCIAJDKNK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCKACCDGFAN Clone()
	{
		return new MCKACCDGFAN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				KECKOODOAJP.AddEntriesFrom(ref NJLELAOLJLP, GJHCIAJDKNK);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MCKACCDGFAN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KECKOODOAJP.WriteTo(ref PIDKCNDGKEF, GJHCIAJDKNK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MCKACCDGFAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CONMKNPOAPA.Equals(FAGMGGJEEDO.CONMKNPOAPA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MCKACCDGFAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KECKOODOAJP.Add(FAGMGGJEEDO.KECKOODOAJP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
