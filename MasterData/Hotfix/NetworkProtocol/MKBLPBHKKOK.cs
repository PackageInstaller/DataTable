using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MKBLPBHKKOK : IMessage<MKBLPBHKKOK>, IMessage, IEquatable<MKBLPBHKKOK>, IDeepCloneable<MKBLPBHKKOK>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class CFGNNNFCJLL
	{
		public sealed class OLODDNJKKEK : IMessage<OLODDNJKKEK>, IMessage, IEquatable<OLODDNJKKEK>, IDeepCloneable<OLODDNJKKEK>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class FDIAIMNFDBK
			{
				public sealed class BOONAANMPMJ : IMessage<BOONAANMPMJ>, IMessage, IEquatable<BOONAANMPMJ>, IDeepCloneable<BOONAANMPMJ>, IBufferMessage
				{
					private static readonly MessageParser<BOONAANMPMJ> MMNJJHHIGGP = new MessageParser<BOONAANMPMJ>(() => new BOONAANMPMJ());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int COPPCPLECKF = 1;

					private static readonly FieldCodec<uint> BNDNKCGPECJ = FieldCodec.ForUInt32(10u);

					private readonly RepeatedField<uint> IHPEBMFCJKG = new RepeatedField<uint>();

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<BOONAANMPMJ> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => OLODDNJKKEK.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public RepeatedField<uint> ACKBJCHJADL => IHPEBMFCJKG;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public bool Equals(BOONAANMPMJ FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!IHPEBMFCJKG.Equals(FAGMGGJEEDO.IHPEBMFCJKG))
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
					{
						uint num;
						while ((num = NJLELAOLJLP.ReadTag()) != 0)
						{
							if (num != 8 && num != 10)
							{
								KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
							}
							else
							{
								IHPEBMFCJKG.AddEntriesFrom(ref NJLELAOLJLP, BNDNKCGPECJ);
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as BOONAANMPMJ);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(BOONAANMPMJ FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							IHPEBMFCJKG.Add(FAGMGGJEEDO.IHPEBMFCJKG);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						IHPEBMFCJKG.WriteTo(ref PIDKCNDGKEF, BNDNKCGPECJ);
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
						num += IHPEBMFCJKG.CalculateSize(BNDNKCGPECJ);
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
						num ^= IHPEBMFCJKG.GetHashCode();
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public BOONAANMPMJ Clone()
					{
						return new BOONAANMPMJ(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BOONAANMPMJ(BOONAANMPMJ FAGMGGJEEDO)
						: this()
					{
						IHPEBMFCJKG = FAGMGGJEEDO.IHPEBMFCJKG.Clone();
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public BOONAANMPMJ()
					{
					}
				}
			}

			private static readonly MessageParser<OLODDNJKKEK> MMNJJHHIGGP = new MessageParser<OLODDNJKKEK>(() => new OLODDNJKKEK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MHLBDKPOGCE = 1;

			private static readonly MapField<uint, FDIAIMNFDBK.BOONAANMPMJ>.Codec HPHBKIOEJPA = new MapField<uint, FDIAIMNFDBK.BOONAANMPMJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FDIAIMNFDBK.BOONAANMPMJ.IDHIIDONIOL), 10u);

			private readonly MapField<uint, FDIAIMNFDBK.BOONAANMPMJ> NAFECPDDNME = new MapField<uint, FDIAIMNFDBK.BOONAANMPMJ>();

			public const int JCPFIHABGJF = 2;

			private uint EBCFFIJJPBG;

			public const int BLOPNFFHFNI = 3;

			private uint HBIOGDHMADJ;

			public const int KENONGHDBAP = 4;

			private uint FNMFCMADMCE;

			public const int DOOBCMMNEGD = 5;

			private long GECJFGCMPJG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<OLODDNJKKEK> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => MKBLPBHKKOK.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, FDIAIMNFDBK.BOONAANMPMJ> EOPKFCBMNLG => NAFECPDDNME;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint FMGBEOFMIDM
			{
				get
				{
					return EBCFFIJJPBG;
				}
				set
				{
					EBCFFIJJPBG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint DOKPKGPNOMB
			{
				get
				{
					return HBIOGDHMADJ;
				}
				set
				{
					HBIOGDHMADJ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BAHBPMFMOFJ
			{
				get
				{
					return FNMFCMADMCE;
				}
				set
				{
					FNMFCMADMCE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public long IAOOMKHPKAL
			{
				get
				{
					return GECJFGCMPJG;
				}
				set
				{
					GECJFGCMPJG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OLODDNJKKEK);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(OLODDNJKKEK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!EOPKFCBMNLG.Equals(FAGMGGJEEDO.EOPKFCBMNLG))
				{
					return false;
				}
				if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
				{
					return false;
				}
				if (DOKPKGPNOMB != FAGMGGJEEDO.DOKPKGPNOMB)
				{
					return false;
				}
				if (BAHBPMFMOFJ != FAGMGGJEEDO.BAHBPMFMOFJ)
				{
					return false;
				}
				if (IAOOMKHPKAL != FAGMGGJEEDO.IAOOMKHPKAL)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OLODDNJKKEK()
			{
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
						NAFECPDDNME.AddEntriesFrom(ref NJLELAOLJLP, HPHBKIOEJPA);
						break;
					case 16u:
						FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						DOKPKGPNOMB = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						BAHBPMFMOFJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						IAOOMKHPKAL = NJLELAOLJLP.ReadInt64();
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
			public override int GetHashCode()
			{
				int num = 1;
				num ^= EOPKFCBMNLG.GetHashCode();
				if (FMGBEOFMIDM != 0)
				{
					num ^= FMGBEOFMIDM.GetHashCode();
				}
				if (DOKPKGPNOMB != 0)
				{
					num ^= DOKPKGPNOMB.GetHashCode();
				}
				if (BAHBPMFMOFJ != 0)
				{
					num ^= BAHBPMFMOFJ.GetHashCode();
				}
				if (IAOOMKHPKAL != 0L)
				{
					num ^= IAOOMKHPKAL.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				NAFECPDDNME.WriteTo(ref PIDKCNDGKEF, HPHBKIOEJPA);
				if (FMGBEOFMIDM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
				}
				if (DOKPKGPNOMB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(DOKPKGPNOMB);
				}
				if (BAHBPMFMOFJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(BAHBPMFMOFJ);
				}
				if (IAOOMKHPKAL != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteInt64(IAOOMKHPKAL);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OLODDNJKKEK Clone()
			{
				return new OLODDNJKKEK(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += NAFECPDDNME.CalculateSize(HPHBKIOEJPA);
				if (FMGBEOFMIDM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
				}
				if (DOKPKGPNOMB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DOKPKGPNOMB);
				}
				if (BAHBPMFMOFJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BAHBPMFMOFJ);
				}
				if (IAOOMKHPKAL != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(IAOOMKHPKAL);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(OLODDNJKKEK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					NAFECPDDNME.Add(FAGMGGJEEDO.NAFECPDDNME);
					if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
					{
						FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
					}
					if (FAGMGGJEEDO.DOKPKGPNOMB != 0)
					{
						DOKPKGPNOMB = FAGMGGJEEDO.DOKPKGPNOMB;
					}
					if (FAGMGGJEEDO.BAHBPMFMOFJ != 0)
					{
						BAHBPMFMOFJ = FAGMGGJEEDO.BAHBPMFMOFJ;
					}
					if (FAGMGGJEEDO.IAOOMKHPKAL != 0L)
					{
						IAOOMKHPKAL = FAGMGGJEEDO.IAOOMKHPKAL;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OLODDNJKKEK(OLODDNJKKEK FAGMGGJEEDO)
				: this()
			{
				NAFECPDDNME = FAGMGGJEEDO.NAFECPDDNME.Clone();
				EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
				HBIOGDHMADJ = FAGMGGJEEDO.HBIOGDHMADJ;
				FNMFCMADMCE = FAGMGGJEEDO.FNMFCMADMCE;
				GECJFGCMPJG = FAGMGGJEEDO.GECJFGCMPJG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class IJPGGNIJJLO : IMessage<IJPGGNIJJLO>, IMessage, IEquatable<IJPGGNIJJLO>, IDeepCloneable<IJPGGNIJJLO>, IBufferMessage
		{
			private static readonly MessageParser<IJPGGNIJJLO> MMNJJHHIGGP = new MessageParser<IJPGGNIJJLO>(() => new IJPGGNIJJLO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DIPKMCHNIBB = 1;

			private static readonly FieldCodec<uint> DNLBPKKFOFF = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> IEGHFMEPJAA = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IJPGGNIJJLO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => MKBLPBHKKOK.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> ICNFDCOCHIH => IEGHFMEPJAA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IJPGGNIJJLO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!IEGHFMEPJAA.Equals(FAGMGGJEEDO.IEGHFMEPJAA))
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
				num += IEGHFMEPJAA.CalculateSize(DNLBPKKFOFF);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(IJPGGNIJJLO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					IEGHFMEPJAA.Add(FAGMGGJEEDO.IEGHFMEPJAA);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= IEGHFMEPJAA.GetHashCode();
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				IEGHFMEPJAA.WriteTo(ref PIDKCNDGKEF, DNLBPKKFOFF);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IJPGGNIJJLO(IJPGGNIJJLO FAGMGGJEEDO)
				: this()
			{
				IEGHFMEPJAA = FAGMGGJEEDO.IEGHFMEPJAA.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						IEGHFMEPJAA.AddEntriesFrom(ref NJLELAOLJLP, DNLBPKKFOFF);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IJPGGNIJJLO()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IJPGGNIJJLO Clone()
			{
				return new IJPGGNIJJLO(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IJPGGNIJJLO);
			}
		}
	}

	private static readonly MessageParser<MKBLPBHKKOK> MMNJJHHIGGP = new MessageParser<MKBLPBHKKOK>(() => new MKBLPBHKKOK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int PDFKFKPIIFH = 2;

	private EJAIBCHNOLL HPGKDEPOGIF;

	public const int LNFFNKHFKME = 3;

	private CFGNNNFCJLL.OLODDNJKKEK GNENCPBOAAP;

	public const int IHLNCIMNLAI = 4;

	private CFGNNNFCJLL.IJPGGNIJJLO HFCHMOPPAJC;

	public const int ICHHGNJMLMM = 5;

	private BINPFOCFNGJ AHHEOFFANKI;

	public const int KHAFFFDIKLE = 6;

	private HNLMDCFIFOG CENGHAKPGIK;

	public const int HIBBCKPDICA = 7;

	private static readonly MapField<uint, uint>.Codec MOOAJCGNIFJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 58u);

	private readonly MapField<uint, uint> JPOMLBFNCPP = new MapField<uint, uint>();

	public const int NPGIFDPDABG = 8;

	private uint LFMLMGIENDK;

	public const int IOJHPLEHAMA = 9;

	private static readonly MapField<uint, uint>.Codec OINAAEJDCHE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 74u);

	private readonly MapField<uint, uint> KPPAAPNCPFL = new MapField<uint, uint>();

	public const int CCOCJHECLBP = 10;

	private DAPOMGMJBBA NKPMPAEEHAO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MKBLPBHKKOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovSeasonReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EJAIBCHNOLL JIKKBENEIAM
	{
		get
		{
			return HPGKDEPOGIF;
		}
		set
		{
			HPGKDEPOGIF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CFGNNNFCJLL.OLODDNJKKEK NMDMIFEDCHK
	{
		get
		{
			return GNENCPBOAAP;
		}
		set
		{
			GNENCPBOAAP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFGNNNFCJLL.IJPGGNIJJLO CENNEDJBANO
	{
		get
		{
			return HFCHMOPPAJC;
		}
		set
		{
			HFCHMOPPAJC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BINPFOCFNGJ KGGCLLMDHNK
	{
		get
		{
			return AHHEOFFANKI;
		}
		set
		{
			AHHEOFFANKI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNLMDCFIFOG CEFEFBPFNEF
	{
		get
		{
			return CENGHAKPGIK;
		}
		set
		{
			CENGHAKPGIK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> DDLLAJJCKPI => JPOMLBFNCPP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ENFICPLKPBP
	{
		get
		{
			return LFMLMGIENDK;
		}
		set
		{
			LFMLMGIENDK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> ELHCDFPNAPN => KPPAAPNCPFL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DAPOMGMJBBA CHFCNCABMBO
	{
		get
		{
			return NKPMPAEEHAO;
		}
		set
		{
			NKPMPAEEHAO = value;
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (HPGKDEPOGIF == null)
				{
					JIKKBENEIAM = new EJAIBCHNOLL();
				}
				NJLELAOLJLP.ReadMessage(JIKKBENEIAM);
				break;
			case 26u:
				if (GNENCPBOAAP == null)
				{
					NMDMIFEDCHK = new CFGNNNFCJLL.OLODDNJKKEK();
				}
				NJLELAOLJLP.ReadMessage(NMDMIFEDCHK);
				break;
			case 34u:
				if (HFCHMOPPAJC == null)
				{
					CENNEDJBANO = new CFGNNNFCJLL.IJPGGNIJJLO();
				}
				NJLELAOLJLP.ReadMessage(CENNEDJBANO);
				break;
			case 42u:
				if (AHHEOFFANKI == null)
				{
					KGGCLLMDHNK = new BINPFOCFNGJ();
				}
				NJLELAOLJLP.ReadMessage(KGGCLLMDHNK);
				break;
			case 50u:
				if (CENGHAKPGIK == null)
				{
					CEFEFBPFNEF = new HNLMDCFIFOG();
				}
				NJLELAOLJLP.ReadMessage(CEFEFBPFNEF);
				break;
			case 58u:
				JPOMLBFNCPP.AddEntriesFrom(ref NJLELAOLJLP, MOOAJCGNIFJ);
				break;
			case 64u:
				ENFICPLKPBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				KPPAAPNCPFL.AddEntriesFrom(ref NJLELAOLJLP, OINAAEJDCHE);
				break;
			case 82u:
				if (NKPMPAEEHAO == null)
				{
					CHFCNCABMBO = new DAPOMGMJBBA();
				}
				NJLELAOLJLP.ReadMessage(CHFCNCABMBO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (HPGKDEPOGIF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JIKKBENEIAM);
		}
		if (GNENCPBOAAP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NMDMIFEDCHK);
		}
		if (HFCHMOPPAJC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CENNEDJBANO);
		}
		if (AHHEOFFANKI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KGGCLLMDHNK);
		}
		if (CENGHAKPGIK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CEFEFBPFNEF);
		}
		num += JPOMLBFNCPP.CalculateSize(MOOAJCGNIFJ);
		if (ENFICPLKPBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ENFICPLKPBP);
		}
		num += KPPAAPNCPFL.CalculateSize(OINAAEJDCHE);
		if (NKPMPAEEHAO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CHFCNCABMBO);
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
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MKBLPBHKKOK Clone()
	{
		return new MKBLPBHKKOK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MKBLPBHKKOK(MKBLPBHKKOK FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		HPGKDEPOGIF = ((FAGMGGJEEDO.HPGKDEPOGIF != null) ? FAGMGGJEEDO.HPGKDEPOGIF.Clone() : null);
		GNENCPBOAAP = ((FAGMGGJEEDO.GNENCPBOAAP != null) ? FAGMGGJEEDO.GNENCPBOAAP.Clone() : null);
		HFCHMOPPAJC = ((FAGMGGJEEDO.HFCHMOPPAJC != null) ? FAGMGGJEEDO.HFCHMOPPAJC.Clone() : null);
		AHHEOFFANKI = ((FAGMGGJEEDO.AHHEOFFANKI != null) ? FAGMGGJEEDO.AHHEOFFANKI.Clone() : null);
		CENGHAKPGIK = ((FAGMGGJEEDO.CENGHAKPGIK != null) ? FAGMGGJEEDO.CENGHAKPGIK.Clone() : null);
		JPOMLBFNCPP = FAGMGGJEEDO.JPOMLBFNCPP.Clone();
		LFMLMGIENDK = FAGMGGJEEDO.LFMLMGIENDK;
		KPPAAPNCPFL = FAGMGGJEEDO.KPPAAPNCPFL.Clone();
		NKPMPAEEHAO = ((FAGMGGJEEDO.NKPMPAEEHAO != null) ? FAGMGGJEEDO.NKPMPAEEHAO.Clone() : null);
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
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (HPGKDEPOGIF != null)
		{
			num ^= JIKKBENEIAM.GetHashCode();
		}
		if (GNENCPBOAAP != null)
		{
			num ^= NMDMIFEDCHK.GetHashCode();
		}
		if (HFCHMOPPAJC != null)
		{
			num ^= CENNEDJBANO.GetHashCode();
		}
		if (AHHEOFFANKI != null)
		{
			num ^= KGGCLLMDHNK.GetHashCode();
		}
		if (CENGHAKPGIK != null)
		{
			num ^= CEFEFBPFNEF.GetHashCode();
		}
		num ^= DDLLAJJCKPI.GetHashCode();
		if (ENFICPLKPBP != 0)
		{
			num ^= ENFICPLKPBP.GetHashCode();
		}
		num ^= ELHCDFPNAPN.GetHashCode();
		if (NKPMPAEEHAO != null)
		{
			num ^= CHFCNCABMBO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MKBLPBHKKOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NEHAAJCANMG != 0)
		{
			NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
		}
		if (FAGMGGJEEDO.HPGKDEPOGIF != null)
		{
			if (HPGKDEPOGIF == null)
			{
				JIKKBENEIAM = new EJAIBCHNOLL();
			}
			JIKKBENEIAM.MergeFrom(FAGMGGJEEDO.JIKKBENEIAM);
		}
		if (FAGMGGJEEDO.GNENCPBOAAP != null)
		{
			if (GNENCPBOAAP == null)
			{
				NMDMIFEDCHK = new CFGNNNFCJLL.OLODDNJKKEK();
			}
			NMDMIFEDCHK.MergeFrom(FAGMGGJEEDO.NMDMIFEDCHK);
		}
		if (FAGMGGJEEDO.HFCHMOPPAJC != null)
		{
			if (HFCHMOPPAJC == null)
			{
				CENNEDJBANO = new CFGNNNFCJLL.IJPGGNIJJLO();
			}
			CENNEDJBANO.MergeFrom(FAGMGGJEEDO.CENNEDJBANO);
		}
		if (FAGMGGJEEDO.AHHEOFFANKI != null)
		{
			if (AHHEOFFANKI == null)
			{
				KGGCLLMDHNK = new BINPFOCFNGJ();
			}
			KGGCLLMDHNK.MergeFrom(FAGMGGJEEDO.KGGCLLMDHNK);
		}
		if (FAGMGGJEEDO.CENGHAKPGIK != null)
		{
			if (CENGHAKPGIK == null)
			{
				CEFEFBPFNEF = new HNLMDCFIFOG();
			}
			CEFEFBPFNEF.MergeFrom(FAGMGGJEEDO.CEFEFBPFNEF);
		}
		JPOMLBFNCPP.Add(FAGMGGJEEDO.JPOMLBFNCPP);
		if (FAGMGGJEEDO.ENFICPLKPBP != 0)
		{
			ENFICPLKPBP = FAGMGGJEEDO.ENFICPLKPBP;
		}
		KPPAAPNCPFL.Add(FAGMGGJEEDO.KPPAAPNCPFL);
		if (FAGMGGJEEDO.NKPMPAEEHAO != null)
		{
			if (NKPMPAEEHAO == null)
			{
				CHFCNCABMBO = new DAPOMGMJBBA();
			}
			CHFCNCABMBO.MergeFrom(FAGMGGJEEDO.CHFCNCABMBO);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKBLPBHKKOK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MKBLPBHKKOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (!object.Equals(JIKKBENEIAM, FAGMGGJEEDO.JIKKBENEIAM))
		{
			return false;
		}
		if (!object.Equals(NMDMIFEDCHK, FAGMGGJEEDO.NMDMIFEDCHK))
		{
			return false;
		}
		if (!object.Equals(CENNEDJBANO, FAGMGGJEEDO.CENNEDJBANO))
		{
			return false;
		}
		if (!object.Equals(KGGCLLMDHNK, FAGMGGJEEDO.KGGCLLMDHNK))
		{
			return false;
		}
		if (!object.Equals(CEFEFBPFNEF, FAGMGGJEEDO.CEFEFBPFNEF))
		{
			return false;
		}
		if (!DDLLAJJCKPI.Equals(FAGMGGJEEDO.DDLLAJJCKPI))
		{
			return false;
		}
		if (ENFICPLKPBP != FAGMGGJEEDO.ENFICPLKPBP)
		{
			return false;
		}
		if (!ELHCDFPNAPN.Equals(FAGMGGJEEDO.ELHCDFPNAPN))
		{
			return false;
		}
		if (!object.Equals(CHFCNCABMBO, FAGMGGJEEDO.CHFCNCABMBO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MKBLPBHKKOK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (HPGKDEPOGIF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(JIKKBENEIAM);
		}
		if (GNENCPBOAAP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(NMDMIFEDCHK);
		}
		if (HFCHMOPPAJC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(CENNEDJBANO);
		}
		if (AHHEOFFANKI != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(KGGCLLMDHNK);
		}
		if (CENGHAKPGIK != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(CEFEFBPFNEF);
		}
		JPOMLBFNCPP.WriteTo(ref PIDKCNDGKEF, MOOAJCGNIFJ);
		if (ENFICPLKPBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(ENFICPLKPBP);
		}
		KPPAAPNCPFL.WriteTo(ref PIDKCNDGKEF, OINAAEJDCHE);
		if (NKPMPAEEHAO != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(CHFCNCABMBO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
