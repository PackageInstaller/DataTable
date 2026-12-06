using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AFFOBNMDDNA : IMessage<AFFOBNMDDNA>, IMessage, IEquatable<AFFOBNMDDNA>, IDeepCloneable<AFFOBNMDDNA>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class DOOCFMCHCII
	{
		public sealed class FHNHLBNFKCD : IMessage<FHNHLBNFKCD>, IMessage, IEquatable<FHNHLBNFKCD>, IDeepCloneable<FHNHLBNFKCD>, IBufferMessage
		{
			private static readonly MessageParser<FHNHLBNFKCD> MMNJJHHIGGP = new MessageParser<FHNHLBNFKCD>(() => new FHNHLBNFKCD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PKCOMCHLILG = 2;

			private uint GMEBKJLLBDN;

			public const int KEKFOMBKAMM = 3;

			private static readonly FieldCodec<EPLKCCAFIED.PECCMABEDCK.ELGGKNGILNE> HGMIGNPMIID = FieldCodec.ForMessage(26u, EPLKCCAFIED.PECCMABEDCK.ELGGKNGILNE.IDHIIDONIOL);

			private readonly RepeatedField<EPLKCCAFIED.PECCMABEDCK.ELGGKNGILNE> CCIPFMDINBG = new RepeatedField<EPLKCCAFIED.PECCMABEDCK.ELGGKNGILNE>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FHNHLBNFKCD> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => AFFOBNMDDNA.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint LBGDNIJNCPE
			{
				get
				{
					return GMEBKJLLBDN;
				}
				set
				{
					GMEBKJLLBDN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<EPLKCCAFIED.PECCMABEDCK.ELGGKNGILNE> LDLOBLLPKNA => CCIPFMDINBG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(FHNHLBNFKCD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (LBGDNIJNCPE != FAGMGGJEEDO.LBGDNIJNCPE)
				{
					return false;
				}
				if (!CCIPFMDINBG.Equals(FAGMGGJEEDO.CCIPFMDINBG))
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
			public FHNHLBNFKCD(FHNHLBNFKCD FAGMGGJEEDO)
				: this()
			{
				GMEBKJLLBDN = FAGMGGJEEDO.GMEBKJLLBDN;
				CCIPFMDINBG = FAGMGGJEEDO.CCIPFMDINBG.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (LBGDNIJNCPE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LBGDNIJNCPE);
				}
				num += CCIPFMDINBG.CalculateSize(HGMIGNPMIID);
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
					case 16u:
						LBGDNIJNCPE = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						CCIPFMDINBG.AddEntriesFrom(ref NJLELAOLJLP, HGMIGNPMIID);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FHNHLBNFKCD Clone()
			{
				return new FHNHLBNFKCD(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FHNHLBNFKCD);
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
				if (LBGDNIJNCPE != 0)
				{
					num ^= LBGDNIJNCPE.GetHashCode();
				}
				num ^= CCIPFMDINBG.GetHashCode();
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
				if (LBGDNIJNCPE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(LBGDNIJNCPE);
				}
				CCIPFMDINBG.WriteTo(ref PIDKCNDGKEF, HGMIGNPMIID);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(FHNHLBNFKCD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.LBGDNIJNCPE != 0)
					{
						LBGDNIJNCPE = FAGMGGJEEDO.LBGDNIJNCPE;
					}
					CCIPFMDINBG.Add(FAGMGGJEEDO.CCIPFMDINBG);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FHNHLBNFKCD()
			{
			}
		}

		public sealed class FLLOMJEBABM : IMessage<FLLOMJEBABM>, IMessage, IEquatable<FLLOMJEBABM>, IDeepCloneable<FLLOMJEBABM>, IBufferMessage
		{
			private static readonly MessageParser<FLLOMJEBABM> MMNJJHHIGGP = new MessageParser<FLLOMJEBABM>(() => new FLLOMJEBABM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private ulong NAJBBPEDLOM;

			public const int GGKFBHKANLA = 2;

			private uint ANIGEPFCIAD;

			public const int CGCKEGNFBNM = 3;

			private static readonly FieldCodec<uint> FFGKKABBBHK = FieldCodec.ForUInt32(26u);

			private readonly RepeatedField<uint> NCLOPEGEFLM = new RepeatedField<uint>();

			public const int CBFGIEKJMLJ = 4;

			private FHNHLBNFKCD CAHEFNMNBLE;

			public const int DMOPBKJAJJK = 5;

			private uint KJCPGOAGECG;

			public const int GNHDJFKFFBF = 6;

			private EPLKCCAFIED.PECCMABEDCK.COOKIEJLIIL OGPECADBACO;

			public const int IJPMMHNFBOE = 7;

			private bool OGIHBDJOMBH;

			public const int LJIFHCOKELN = 8;

			private uint JOCANAIANMO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FLLOMJEBABM> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => AFFOBNMDDNA.AJBGJDMNCDO.NestedTypes.get_Item(1);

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
			public RepeatedField<uint> FCKMDKNFCEK => NCLOPEGEFLM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FHNHLBNFKCD IKLAFPHBALO
			{
				get
				{
					return CAHEFNMNBLE;
				}
				set
				{
					CAHEFNMNBLE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DBCBLNBOEFP
			{
				get
				{
					return KJCPGOAGECG;
				}
				set
				{
					KJCPGOAGECG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EPLKCCAFIED.PECCMABEDCK.COOKIEJLIIL NJBFHPBJMMG
			{
				get
				{
					return OGPECADBACO;
				}
				set
				{
					OGPECADBACO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool GPINJKGCFKN
			{
				get
				{
					return OGIHBDJOMBH;
				}
				set
				{
					OGIHBDJOMBH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint DMBPPHIMBPE
			{
				get
				{
					return JOCANAIANMO;
				}
				set
				{
					JOCANAIANMO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FLLOMJEBABM()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
				}
				if (CBLHHMLLKCE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
				}
				NCLOPEGEFLM.WriteTo(ref PIDKCNDGKEF, FFGKKABBBHK);
				if (CAHEFNMNBLE != null)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(IKLAFPHBALO);
				}
				if (DBCBLNBOEFP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(DBCBLNBOEFP);
				}
				if (OGPECADBACO != null)
				{
					PIDKCNDGKEF.WriteRawTag(50);
					PIDKCNDGKEF.WriteMessage(NJBFHPBJMMG);
				}
				if (GPINJKGCFKN)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteBool(GPINJKGCFKN);
				}
				if (DMBPPHIMBPE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(64);
					PIDKCNDGKEF.WriteUInt32(DMBPPHIMBPE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FLLOMJEBABM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
				{
					CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
				}
				NCLOPEGEFLM.Add(FAGMGGJEEDO.NCLOPEGEFLM);
				if (FAGMGGJEEDO.CAHEFNMNBLE != null)
				{
					if (CAHEFNMNBLE == null)
					{
						IKLAFPHBALO = new FHNHLBNFKCD();
					}
					IKLAFPHBALO.MergeFrom(FAGMGGJEEDO.IKLAFPHBALO);
				}
				if (FAGMGGJEEDO.DBCBLNBOEFP != 0)
				{
					DBCBLNBOEFP = FAGMGGJEEDO.DBCBLNBOEFP;
				}
				if (FAGMGGJEEDO.OGPECADBACO != null)
				{
					if (OGPECADBACO == null)
					{
						NJBFHPBJMMG = new EPLKCCAFIED.PECCMABEDCK.COOKIEJLIIL();
					}
					NJBFHPBJMMG.MergeFrom(FAGMGGJEEDO.NJBFHPBJMMG);
				}
				if (FAGMGGJEEDO.GPINJKGCFKN)
				{
					GPINJKGCFKN = FAGMGGJEEDO.GPINJKGCFKN;
				}
				if (FAGMGGJEEDO.DMBPPHIMBPE != 0)
				{
					DMBPPHIMBPE = FAGMGGJEEDO.DMBPPHIMBPE;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FLLOMJEBABM);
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
				if (BJHIGAPDGBP != 0L)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (CBLHHMLLKCE != 0)
				{
					num ^= CBLHHMLLKCE.GetHashCode();
				}
				num ^= NCLOPEGEFLM.GetHashCode();
				if (CAHEFNMNBLE != null)
				{
					num ^= IKLAFPHBALO.GetHashCode();
				}
				if (DBCBLNBOEFP != 0)
				{
					num ^= DBCBLNBOEFP.GetHashCode();
				}
				if (OGPECADBACO != null)
				{
					num ^= NJBFHPBJMMG.GetHashCode();
				}
				if (GPINJKGCFKN)
				{
					num ^= GPINJKGCFKN.GetHashCode();
				}
				if (DMBPPHIMBPE != 0)
				{
					num ^= DMBPPHIMBPE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FLLOMJEBABM(FLLOMJEBABM FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
				NCLOPEGEFLM = FAGMGGJEEDO.NCLOPEGEFLM.Clone();
				CAHEFNMNBLE = ((FAGMGGJEEDO.CAHEFNMNBLE != null) ? FAGMGGJEEDO.CAHEFNMNBLE.Clone() : null);
				KJCPGOAGECG = FAGMGGJEEDO.KJCPGOAGECG;
				OGPECADBACO = ((FAGMGGJEEDO.OGPECADBACO != null) ? FAGMGGJEEDO.OGPECADBACO.Clone() : null);
				OGIHBDJOMBH = FAGMGGJEEDO.OGIHBDJOMBH;
				JOCANAIANMO = FAGMGGJEEDO.JOCANAIANMO;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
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
						CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
					case 26u:
						NCLOPEGEFLM.AddEntriesFrom(ref NJLELAOLJLP, FFGKKABBBHK);
						break;
					case 34u:
						if (CAHEFNMNBLE == null)
						{
							IKLAFPHBALO = new FHNHLBNFKCD();
						}
						NJLELAOLJLP.ReadMessage(IKLAFPHBALO);
						break;
					case 40u:
						DBCBLNBOEFP = NJLELAOLJLP.ReadUInt32();
						break;
					case 50u:
						if (OGPECADBACO == null)
						{
							NJBFHPBJMMG = new EPLKCCAFIED.PECCMABEDCK.COOKIEJLIIL();
						}
						NJLELAOLJLP.ReadMessage(NJBFHPBJMMG);
						break;
					case 56u:
						GPINJKGCFKN = NJLELAOLJLP.ReadBool();
						break;
					case 64u:
						DMBPPHIMBPE = NJLELAOLJLP.ReadUInt32();
						break;
					}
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
				if (CBLHHMLLKCE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
				}
				num += NCLOPEGEFLM.CalculateSize(FFGKKABBBHK);
				if (CAHEFNMNBLE != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(IKLAFPHBALO);
				}
				if (DBCBLNBOEFP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DBCBLNBOEFP);
				}
				if (OGPECADBACO != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NJBFHPBJMMG);
				}
				if (GPINJKGCFKN)
				{
					num += 2;
				}
				if (DMBPPHIMBPE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DMBPPHIMBPE);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FLLOMJEBABM Clone()
			{
				return new FLLOMJEBABM(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FLLOMJEBABM FAGMGGJEEDO)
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
				if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
				{
					return false;
				}
				if (!NCLOPEGEFLM.Equals(FAGMGGJEEDO.NCLOPEGEFLM))
				{
					return false;
				}
				if (!object.Equals(IKLAFPHBALO, FAGMGGJEEDO.IKLAFPHBALO))
				{
					return false;
				}
				if (DBCBLNBOEFP != FAGMGGJEEDO.DBCBLNBOEFP)
				{
					return false;
				}
				if (!object.Equals(NJBFHPBJMMG, FAGMGGJEEDO.NJBFHPBJMMG))
				{
					return false;
				}
				if (GPINJKGCFKN != FAGMGGJEEDO.GPINJKGCFKN)
				{
					return false;
				}
				if (DMBPPHIMBPE != FAGMGGJEEDO.DMBPPHIMBPE)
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
		}
	}

	private static readonly MessageParser<AFFOBNMDDNA> MMNJJHHIGGP = new MessageParser<AFFOBNMDDNA>(() => new AFFOBNMDDNA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int PPAHIICJNCM = 2;

	private uint NLIDLODOEAD;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int PMAAPNJJNGE = 4;

	private ulong OBDNOOOCDFE;

	public const int GLDNJGCJEKO = 5;

	private uint IKAJMAHENCK;

	public const int MBHHJKMMIGC = 6;

	private uint EPCEBJBAMMN;

	public const int MIFLHFCIOLD = 7;

	private static readonly MapField<ulong, DOOCFMCHCII.FLLOMJEBABM>.Codec KCCHPNPEJJI = new MapField<ulong, DOOCFMCHCII.FLLOMJEBABM>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, DOOCFMCHCII.FLLOMJEBABM.IDHIIDONIOL), 58u);

	private readonly MapField<ulong, DOOCFMCHCII.FLLOMJEBABM> FDJBEJBECMG = new MapField<ulong, DOOCFMCHCII.FLLOMJEBABM>();

	public const int EFBLOENOLOF = 8;

	private uint OPGMBLHOPHL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AFFOBNMDDNA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(36);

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
	public uint ABPLOOFDPHL
	{
		get
		{
			return NLIDLODOEAD;
		}
		set
		{
			NLIDLODOEAD = value;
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
	public ulong JOGLHHDALBE
	{
		get
		{
			return OBDNOOOCDFE;
		}
		set
		{
			OBDNOOOCDFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NHFPNFDFJKH
	{
		get
		{
			return IKAJMAHENCK;
		}
		set
		{
			IKAJMAHENCK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DKCNAKIMLPN
	{
		get
		{
			return EPCEBJBAMMN;
		}
		set
		{
			EPCEBJBAMMN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, DOOCFMCHCII.FLLOMJEBABM> NCBGLDKFMBH => FDJBEJBECMG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EEIHHPDOLBF
	{
		get
		{
			return OPGMBLHOPHL;
		}
		set
		{
			OPGMBLHOPHL = value;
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
		if (ABPLOOFDPHL != 0)
		{
			num ^= ABPLOOFDPHL.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (JOGLHHDALBE != 0L)
		{
			num ^= JOGLHHDALBE.GetHashCode();
		}
		if (NHFPNFDFJKH != 0)
		{
			num ^= NHFPNFDFJKH.GetHashCode();
		}
		if (DKCNAKIMLPN != 0)
		{
			num ^= DKCNAKIMLPN.GetHashCode();
		}
		num ^= NCBGLDKFMBH.GetHashCode();
		if (EEIHHPDOLBF != 0)
		{
			num ^= EEIHHPDOLBF.GetHashCode();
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
		return Equals(FAGMGGJEEDO as AFFOBNMDDNA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AFFOBNMDDNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ABPLOOFDPHL != 0)
			{
				ABPLOOFDPHL = FAGMGGJEEDO.ABPLOOFDPHL;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.JOGLHHDALBE != 0L)
			{
				JOGLHHDALBE = FAGMGGJEEDO.JOGLHHDALBE;
			}
			if (FAGMGGJEEDO.NHFPNFDFJKH != 0)
			{
				NHFPNFDFJKH = FAGMGGJEEDO.NHFPNFDFJKH;
			}
			if (FAGMGGJEEDO.DKCNAKIMLPN != 0)
			{
				DKCNAKIMLPN = FAGMGGJEEDO.DKCNAKIMLPN;
			}
			FDJBEJBECMG.Add(FAGMGGJEEDO.FDJBEJBECMG);
			if (FAGMGGJEEDO.EEIHHPDOLBF != 0)
			{
				EEIHHPDOLBF = FAGMGGJEEDO.EEIHHPDOLBF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFFOBNMDDNA Clone()
	{
		return new AFFOBNMDDNA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFFOBNMDDNA(AFFOBNMDDNA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NLIDLODOEAD = FAGMGGJEEDO.NLIDLODOEAD;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		OBDNOOOCDFE = FAGMGGJEEDO.OBDNOOOCDFE;
		IKAJMAHENCK = FAGMGGJEEDO.IKAJMAHENCK;
		EPCEBJBAMMN = FAGMGGJEEDO.EPCEBJBAMMN;
		FDJBEJBECMG = FAGMGGJEEDO.FDJBEJBECMG.Clone();
		OPGMBLHOPHL = FAGMGGJEEDO.OPGMBLHOPHL;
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
	public bool Equals(AFFOBNMDDNA FAGMGGJEEDO)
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
		if (ABPLOOFDPHL != FAGMGGJEEDO.ABPLOOFDPHL)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (JOGLHHDALBE != FAGMGGJEEDO.JOGLHHDALBE)
		{
			return false;
		}
		if (NHFPNFDFJKH != FAGMGGJEEDO.NHFPNFDFJKH)
		{
			return false;
		}
		if (DKCNAKIMLPN != FAGMGGJEEDO.DKCNAKIMLPN)
		{
			return false;
		}
		if (!NCBGLDKFMBH.Equals(FAGMGGJEEDO.NCBGLDKFMBH))
		{
			return false;
		}
		if (EEIHHPDOLBF != FAGMGGJEEDO.EEIHHPDOLBF)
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				ABPLOOFDPHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JOGLHHDALBE = NJLELAOLJLP.ReadUInt64();
				break;
			case 40u:
				NHFPNFDFJKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				DKCNAKIMLPN = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				FDJBEJBECMG.AddEntriesFrom(ref NJLELAOLJLP, KCCHPNPEJJI);
				break;
			case 64u:
				EEIHHPDOLBF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (ABPLOOFDPHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ABPLOOFDPHL);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (JOGLHHDALBE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(JOGLHHDALBE);
		}
		if (NHFPNFDFJKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NHFPNFDFJKH);
		}
		if (DKCNAKIMLPN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DKCNAKIMLPN);
		}
		FDJBEJBECMG.WriteTo(ref PIDKCNDGKEF, KCCHPNPEJJI);
		if (EEIHHPDOLBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EEIHHPDOLBF);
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
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (ABPLOOFDPHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABPLOOFDPHL);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (JOGLHHDALBE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JOGLHHDALBE);
		}
		if (NHFPNFDFJKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHFPNFDFJKH);
		}
		if (DKCNAKIMLPN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DKCNAKIMLPN);
		}
		num += FDJBEJBECMG.CalculateSize(KCCHPNPEJJI);
		if (EEIHHPDOLBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEIHHPDOLBF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFFOBNMDDNA()
	{
	}
}
