using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ILPHCCKLOFN : IMessage<ILPHCCKLOFN>, IMessage, IEquatable<ILPHCCKLOFN>, IDeepCloneable<ILPHCCKLOFN>, IBufferMessage, DJNHOCIIBMF
{
	public enum CBGHMIPFJHF
	{
		None = 0,
		Shootspace = 5,
		DoodleJump = 6
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class NOIACCNKCKD
	{
		public sealed class NODAJLEKKAI : IMessage<NODAJLEKKAI>, IMessage, IEquatable<NODAJLEKKAI>, IDeepCloneable<NODAJLEKKAI>, IBufferMessage
		{
			private static readonly MessageParser<NODAJLEKKAI> MMNJJHHIGGP = new MessageParser<NODAJLEKKAI>(() => new NODAJLEKKAI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KNNJDAMHEAA = 1;

			private static readonly MapField<uint, uint>.Codec KGBFCOGPLPI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

			private readonly MapField<uint, uint> ALCPMOPEMEJ = new MapField<uint, uint>();

			public const int HKLGPGBBGEP = 2;

			private uint MJPGMLOANAB;

			public const int AGOGJFAJEPL = 3;

			private static readonly MapField<uint, uint>.Codec EAJMLBCGBFE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

			private readonly MapField<uint, uint> OFILFGFIOOE = new MapField<uint, uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NODAJLEKKAI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => ILPHCCKLOFN.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> OJBEPKNKBBD => ALCPMOPEMEJ;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint CDKIMPJAELO
			{
				get
				{
					return MJPGMLOANAB;
				}
				set
				{
					MJPGMLOANAB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> CBIMAIIILPB => OFILFGFIOOE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NODAJLEKKAI()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += ALCPMOPEMEJ.CalculateSize(KGBFCOGPLPI);
				if (CDKIMPJAELO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CDKIMPJAELO);
				}
				num += OFILFGFIOOE.CalculateSize(EAJMLBCGBFE);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NODAJLEKKAI(NODAJLEKKAI FAGMGGJEEDO)
				: this()
			{
				ALCPMOPEMEJ = FAGMGGJEEDO.ALCPMOPEMEJ.Clone();
				MJPGMLOANAB = FAGMGGJEEDO.MJPGMLOANAB;
				OFILFGFIOOE = FAGMGGJEEDO.OFILFGFIOOE.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NODAJLEKKAI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!OJBEPKNKBBD.Equals(FAGMGGJEEDO.OJBEPKNKBBD))
				{
					return false;
				}
				if (CDKIMPJAELO != FAGMGGJEEDO.CDKIMPJAELO)
				{
					return false;
				}
				if (!CBIMAIIILPB.Equals(FAGMGGJEEDO.CBIMAIIILPB))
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= OJBEPKNKBBD.GetHashCode();
				if (CDKIMPJAELO != 0)
				{
					num ^= CDKIMPJAELO.GetHashCode();
				}
				num ^= CBIMAIIILPB.GetHashCode();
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
			public NODAJLEKKAI Clone()
			{
				return new NODAJLEKKAI(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(NODAJLEKKAI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					ALCPMOPEMEJ.Add(FAGMGGJEEDO.ALCPMOPEMEJ);
					if (FAGMGGJEEDO.CDKIMPJAELO != 0)
					{
						CDKIMPJAELO = FAGMGGJEEDO.CDKIMPJAELO;
					}
					OFILFGFIOOE.Add(FAGMGGJEEDO.OFILFGFIOOE);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NODAJLEKKAI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				ALCPMOPEMEJ.WriteTo(ref PIDKCNDGKEF, KGBFCOGPLPI);
				if (CDKIMPJAELO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(CDKIMPJAELO);
				}
				OFILFGFIOOE.WriteTo(ref PIDKCNDGKEF, EAJMLBCGBFE);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
						ALCPMOPEMEJ.AddEntriesFrom(ref NJLELAOLJLP, KGBFCOGPLPI);
						break;
					case 16u:
						CDKIMPJAELO = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						OFILFGFIOOE.AddEntriesFrom(ref NJLELAOLJLP, EAJMLBCGBFE);
						break;
					}
				}
			}
		}

		public sealed class DLJDJJCLFDB : IMessage<DLJDJJCLFDB>, IMessage, IEquatable<DLJDJJCLFDB>, IDeepCloneable<DLJDJJCLFDB>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class OHNCOEGJPBO
			{
				public sealed class FPEFMNBMEEA : IMessage<FPEFMNBMEEA>, IMessage, IEquatable<FPEFMNBMEEA>, IDeepCloneable<FPEFMNBMEEA>, IBufferMessage
				{
					private static readonly MessageParser<FPEFMNBMEEA> MMNJJHHIGGP = new MessageParser<FPEFMNBMEEA>(() => new FPEFMNBMEEA());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int KNEMDCNECOI = 1;

					private uint OIIMIKJKOMB;

					public const int AGOGJFAJEPL = 2;

					private static readonly MapField<uint, uint>.Codec EAJMLBCGBFE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

					private readonly MapField<uint, uint> OFILFGFIOOE = new MapField<uint, uint>();

					public const int PDAEOLNCDLO = 3;

					private static readonly MapField<uint, uint>.Codec EGCFCJFACBK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

					private readonly MapField<uint, uint> CLNHEJODIMP = new MapField<uint, uint>();

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<FPEFMNBMEEA> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => DLJDJJCLFDB.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public uint PDNILOLPCII
					{
						get
						{
							return OIIMIKJKOMB;
						}
						set
						{
							OIIMIKJKOMB = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public MapField<uint, uint> CBIMAIIILPB => OFILFGFIOOE;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public MapField<uint, uint> JCDENBABKEK => CLNHEJODIMP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(FPEFMNBMEEA FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (PDNILOLPCII != FAGMGGJEEDO.PDNILOLPCII)
						{
							return false;
						}
						if (!CBIMAIIILPB.Equals(FAGMGGJEEDO.CBIMAIIILPB))
						{
							return false;
						}
						if (!JCDENBABKEK.Equals(FAGMGGJEEDO.JCDENBABKEK))
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (PDNILOLPCII != 0)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteUInt32(PDNILOLPCII);
						}
						OFILFGFIOOE.WriteTo(ref PIDKCNDGKEF, EAJMLBCGBFE);
						CLNHEJODIMP.WriteTo(ref PIDKCNDGKEF, EGCFCJFACBK);
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public FPEFMNBMEEA(FPEFMNBMEEA FAGMGGJEEDO)
						: this()
					{
						OIIMIKJKOMB = FAGMGGJEEDO.OIIMIKJKOMB;
						OFILFGFIOOE = FAGMGGJEEDO.OFILFGFIOOE.Clone();
						CLNHEJODIMP = FAGMGGJEEDO.CLNHEJODIMP.Clone();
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
					public FPEFMNBMEEA Clone()
					{
						return new FPEFMNBMEEA(this);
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
								PDNILOLPCII = NJLELAOLJLP.ReadUInt32();
								break;
							case 18u:
								OFILFGFIOOE.AddEntriesFrom(ref NJLELAOLJLP, EAJMLBCGBFE);
								break;
							case 26u:
								CLNHEJODIMP.AddEntriesFrom(ref NJLELAOLJLP, EGCFCJFACBK);
								break;
							}
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(FPEFMNBMEEA FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							if (FAGMGGJEEDO.PDNILOLPCII != 0)
							{
								PDNILOLPCII = FAGMGGJEEDO.PDNILOLPCII;
							}
							OFILFGFIOOE.Add(FAGMGGJEEDO.OFILFGFIOOE);
							CLNHEJODIMP.Add(FAGMGGJEEDO.CLNHEJODIMP);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						if (PDNILOLPCII != 0)
						{
							num += 1 + CodedOutputStream.ComputeUInt32Size(PDNILOLPCII);
						}
						num += OFILFGFIOOE.CalculateSize(EAJMLBCGBFE);
						num += CLNHEJODIMP.CalculateSize(EGCFCJFACBK);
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
						if (PDNILOLPCII != 0)
						{
							num ^= PDNILOLPCII.GetHashCode();
						}
						num ^= CBIMAIIILPB.GetHashCode();
						num ^= JCDENBABKEK.GetHashCode();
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

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public FPEFMNBMEEA()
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as FPEFMNBMEEA);
					}
				}
			}

			private static readonly MessageParser<DLJDJJCLFDB> MMNJJHHIGGP = new MessageParser<DLJDJJCLFDB>(() => new DLJDJJCLFDB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CDBGBGCIGGN = 1;

			private static readonly FieldCodec<OHNCOEGJPBO.FPEFMNBMEEA> MFNBBFKAHKD = FieldCodec.ForMessage(10u, OHNCOEGJPBO.FPEFMNBMEEA.IDHIIDONIOL);

			private readonly RepeatedField<OHNCOEGJPBO.FPEFMNBMEEA> DPLFNHABNOI = new RepeatedField<OHNCOEGJPBO.FPEFMNBMEEA>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DLJDJJCLFDB> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => ILPHCCKLOFN.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<OHNCOEGJPBO.FPEFMNBMEEA> JCEPDEOAPPC => DPLFNHABNOI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(DLJDJJCLFDB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!DPLFNHABNOI.Equals(FAGMGGJEEDO.DPLFNHABNOI))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DLJDJJCLFDB()
			{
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
						DPLFNHABNOI.AddEntriesFrom(ref NJLELAOLJLP, MFNBBFKAHKD);
					}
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
			public int CalculateSize()
			{
				int num = 0;
				num += DPLFNHABNOI.CalculateSize(MFNBBFKAHKD);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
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
			public override int GetHashCode()
			{
				int num = 1;
				num ^= DPLFNHABNOI.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DLJDJJCLFDB(DLJDJJCLFDB FAGMGGJEEDO)
				: this()
			{
				DPLFNHABNOI = FAGMGGJEEDO.DPLFNHABNOI.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DLJDJJCLFDB);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DLJDJJCLFDB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					DPLFNHABNOI.Add(FAGMGGJEEDO.DPLFNHABNOI);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DLJDJJCLFDB Clone()
			{
				return new DLJDJJCLFDB(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				DPLFNHABNOI.WriteTo(ref PIDKCNDGKEF, MFNBBFKAHKD);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}
	}

	private static readonly MessageParser<ILPHCCKLOFN> MMNJJHHIGGP = new MessageParser<ILPHCCKLOFN>(() => new ILPHCCKLOFN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OPFMAIHIBBN = 1;

	private uint BKCCNFJGMBC;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int JHNFLJGMLJN = 3;

	private uint OCCELBOOKHD;

	public const int LGJGEALGIBK = 4;

	private uint JCGGNJMJEHE;

	public const int JHALAICDEHI = 5;

	public const int OKLCEFKGMIG = 6;

	private object IPBAMDFKMMK;

	private CBGHMIPFJHF MGHIEIPIEPH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ILPHCCKLOFN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(157);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CNOHJEEMEFI
	{
		get
		{
			return BKCCNFJGMBC;
		}
		set
		{
			BKCCNFJGMBC = value;
		}
	}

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
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NOIACCNKCKD.NODAJLEKKAI PAIPABGKMHI
	{
		get
		{
			if (MGHIEIPIEPH != CBGHMIPFJHF.Shootspace)
			{
				return null;
			}
			return (NOIACCNKCKD.NODAJLEKKAI)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? CBGHMIPFJHF.Shootspace : CBGHMIPFJHF.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NOIACCNKCKD.DLJDJJCLFDB BMLNHACIPDP
	{
		get
		{
			if (MGHIEIPIEPH != CBGHMIPFJHF.DoodleJump)
			{
				return null;
			}
			return (NOIACCNKCKD.DLJDJJCLFDB)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? CBGHMIPFJHF.DoodleJump : CBGHMIPFJHF.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBGHMIPFJHF IEFGLJHAPNI => MGHIEIPIEPH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ILPHCCKLOFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CNOHJEEMEFI != FAGMGGJEEDO.CNOHJEEMEFI)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (!object.Equals(PAIPABGKMHI, FAGMGGJEEDO.PAIPABGKMHI))
		{
			return false;
		}
		if (!object.Equals(BMLNHACIPDP, FAGMGGJEEDO.BMLNHACIPDP))
		{
			return false;
		}
		if (IEFGLJHAPNI != FAGMGGJEEDO.IEFGLJHAPNI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ILPHCCKLOFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CNOHJEEMEFI != 0)
		{
			CNOHJEEMEFI = FAGMGGJEEDO.CNOHJEEMEFI;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.FHGFCABIMMN != 0)
		{
			FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		switch (FAGMGGJEEDO.IEFGLJHAPNI)
		{
		case CBGHMIPFJHF.Shootspace:
			if (PAIPABGKMHI == null)
			{
				PAIPABGKMHI = new NOIACCNKCKD.NODAJLEKKAI();
			}
			PAIPABGKMHI.MergeFrom(FAGMGGJEEDO.PAIPABGKMHI);
			break;
		case CBGHMIPFJHF.DoodleJump:
			if (BMLNHACIPDP == null)
			{
				BMLNHACIPDP = new NOIACCNKCKD.DLJDJJCLFDB();
			}
			BMLNHACIPDP.MergeFrom(FAGMGGJEEDO.BMLNHACIPDP);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				CNOHJEEMEFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
			{
				NOIACCNKCKD.NODAJLEKKAI nODAJLEKKAI = new NOIACCNKCKD.NODAJLEKKAI();
				if (MGHIEIPIEPH == CBGHMIPFJHF.Shootspace)
				{
					nODAJLEKKAI.MergeFrom(PAIPABGKMHI);
				}
				NJLELAOLJLP.ReadMessage(nODAJLEKKAI);
				PAIPABGKMHI = nODAJLEKKAI;
				break;
			}
			case 50u:
			{
				NOIACCNKCKD.DLJDJJCLFDB dLJDJJCLFDB = new NOIACCNKCKD.DLJDJJCLFDB();
				if (MGHIEIPIEPH == CBGHMIPFJHF.DoodleJump)
				{
					dLJDJJCLFDB.MergeFrom(BMLNHACIPDP);
				}
				NJLELAOLJLP.ReadMessage(dLJDJJCLFDB);
				BMLNHACIPDP = dLJDJJCLFDB;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29044u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILPHCCKLOFN Clone()
	{
		return new ILPHCCKLOFN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CNOHJEEMEFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNOHJEEMEFI);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (MGHIEIPIEPH == CBGHMIPFJHF.Shootspace)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PAIPABGKMHI);
		}
		if (MGHIEIPIEPH == CBGHMIPFJHF.DoodleJump)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BMLNHACIPDP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void AKOKLCPIBAD()
	{
		MGHIEIPIEPH = CBGHMIPFJHF.None;
		IPBAMDFKMMK = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CNOHJEEMEFI != 0)
		{
			num ^= CNOHJEEMEFI.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (MGHIEIPIEPH == CBGHMIPFJHF.Shootspace)
		{
			num ^= PAIPABGKMHI.GetHashCode();
		}
		if (MGHIEIPIEPH == CBGHMIPFJHF.DoodleJump)
		{
			num ^= BMLNHACIPDP.GetHashCode();
		}
		num ^= (int)MGHIEIPIEPH;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILPHCCKLOFN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CNOHJEEMEFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CNOHJEEMEFI);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (MGHIEIPIEPH == CBGHMIPFJHF.Shootspace)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(PAIPABGKMHI);
		}
		if (MGHIEIPIEPH == CBGHMIPFJHF.DoodleJump)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(BMLNHACIPDP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILPHCCKLOFN(ILPHCCKLOFN FAGMGGJEEDO)
		: this()
	{
		BKCCNFJGMBC = FAGMGGJEEDO.BKCCNFJGMBC;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		switch (FAGMGGJEEDO.IEFGLJHAPNI)
		{
		case CBGHMIPFJHF.Shootspace:
			PAIPABGKMHI = FAGMGGJEEDO.PAIPABGKMHI.Clone();
			break;
		case CBGHMIPFJHF.DoodleJump:
			BMLNHACIPDP = FAGMGGJEEDO.BMLNHACIPDP.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILPHCCKLOFN()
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
