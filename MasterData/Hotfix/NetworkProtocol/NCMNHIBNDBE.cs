using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;
using ProtoObject;

public sealed class NCMNHIBNDBE : IMessage<NCMNHIBNDBE>, IMessage, IEquatable<NCMNHIBNDBE>, IDeepCloneable<NCMNHIBNDBE>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class CPNLMJGAKDL
	{
		public enum ACBCEAAGNII
		{
			[OriginalName("Prepared")]
			Prepared,
			[OriginalName("Running")]
			Running,
			[OriginalName("Exit")]
			Exit
		}

		public sealed class JOPHBIIODLK : IMessage<JOPHBIIODLK>, IMessage, IEquatable<JOPHBIIODLK>, IDeepCloneable<JOPHBIIODLK>, IBufferMessage
		{
			private static readonly MessageParser<JOPHBIIODLK> MMNJJHHIGGP = new MessageParser<JOPHBIIODLK>(() => new JOPHBIIODLK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DOBONPOHPKE = 1;

			private Timestamp OLGEKMIJDJJ;

			public const int EFJJNJPJHCO = 2;

			private Timestamp PDEGAKHLFJK;

			public const int PMAAPNJJNGE = 3;

			private Timestamp OBDNOOOCDFE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JOPHBIIODLK> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NCMNHIBNDBE.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public Timestamp OLFFCCHBKAN
			{
				get
				{
					return OLGEKMIJDJJ;
				}
				set
				{
					OLGEKMIJDJJ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public Timestamp CJPHGLAOCEM
			{
				get
				{
					return PDEGAKHLFJK;
				}
				set
				{
					PDEGAKHLFJK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Timestamp JOGLHHDALBE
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JOPHBIIODLK);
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
				if (OLGEKMIJDJJ != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(OLFFCCHBKAN);
				}
				if (PDEGAKHLFJK != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(CJPHGLAOCEM);
				}
				if (OBDNOOOCDFE != null)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(JOGLHHDALBE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (OLGEKMIJDJJ != null)
				{
					num ^= OLFFCCHBKAN.GetHashCode();
				}
				if (PDEGAKHLFJK != null)
				{
					num ^= CJPHGLAOCEM.GetHashCode();
				}
				if (OBDNOOOCDFE != null)
				{
					num ^= JOGLHHDALBE.GetHashCode();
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
					case 10u:
						if (OLGEKMIJDJJ == null)
						{
							OLFFCCHBKAN = new Timestamp();
						}
						NJLELAOLJLP.ReadMessage(OLFFCCHBKAN);
						break;
					case 18u:
						if (PDEGAKHLFJK == null)
						{
							CJPHGLAOCEM = new Timestamp();
						}
						NJLELAOLJLP.ReadMessage(CJPHGLAOCEM);
						break;
					case 26u:
						if (OBDNOOOCDFE == null)
						{
							JOGLHHDALBE = new Timestamp();
						}
						NJLELAOLJLP.ReadMessage(JOGLHHDALBE);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(JOPHBIIODLK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.OLGEKMIJDJJ != null)
				{
					if (OLGEKMIJDJJ == null)
					{
						OLFFCCHBKAN = new Timestamp();
					}
					OLFFCCHBKAN.MergeFrom(FAGMGGJEEDO.OLFFCCHBKAN);
				}
				if (FAGMGGJEEDO.PDEGAKHLFJK != null)
				{
					if (PDEGAKHLFJK == null)
					{
						CJPHGLAOCEM = new Timestamp();
					}
					CJPHGLAOCEM.MergeFrom(FAGMGGJEEDO.CJPHGLAOCEM);
				}
				if (FAGMGGJEEDO.OBDNOOOCDFE != null)
				{
					if (OBDNOOOCDFE == null)
					{
						JOGLHHDALBE = new Timestamp();
					}
					JOGLHHDALBE.MergeFrom(FAGMGGJEEDO.JOGLHHDALBE);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JOPHBIIODLK()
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
			public bool Equals(JOPHBIIODLK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(OLFFCCHBKAN, FAGMGGJEEDO.OLFFCCHBKAN))
				{
					return false;
				}
				if (!object.Equals(CJPHGLAOCEM, FAGMGGJEEDO.CJPHGLAOCEM))
				{
					return false;
				}
				if (!object.Equals(JOGLHHDALBE, FAGMGGJEEDO.JOGLHHDALBE))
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
				if (OLGEKMIJDJJ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OLFFCCHBKAN);
				}
				if (PDEGAKHLFJK != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CJPHGLAOCEM);
				}
				if (OBDNOOOCDFE != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JOGLHHDALBE);
				}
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JOPHBIIODLK Clone()
			{
				return new JOPHBIIODLK(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JOPHBIIODLK(JOPHBIIODLK FAGMGGJEEDO)
				: this()
			{
				OLGEKMIJDJJ = ((FAGMGGJEEDO.OLGEKMIJDJJ != null) ? FAGMGGJEEDO.OLGEKMIJDJJ.Clone() : null);
				PDEGAKHLFJK = ((FAGMGGJEEDO.PDEGAKHLFJK != null) ? FAGMGGJEEDO.PDEGAKHLFJK.Clone() : null);
				OBDNOOOCDFE = ((FAGMGGJEEDO.OBDNOOOCDFE != null) ? FAGMGGJEEDO.OBDNOOOCDFE.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<NCMNHIBNDBE> MMNJJHHIGGP = new MessageParser<NCMNHIBNDBE>(() => new NCMNHIBNDBE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int LGGHMEGCALN = 2;

	private uint MJLALMLBKDN;

	public const int IMGJODJIBOE = 3;

	private PMOPDGILFKL FBHALNICOCB;

	public const int GKFNBJHDPND = 4;

	private static readonly MapField<ulong, ulong>.Codec JACHNEFJKFG = new MapField<ulong, ulong>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt64(16u, 0uL), 34u);

	private readonly MapField<ulong, ulong> HEMOLFIGICN = new MapField<ulong, ulong>();

	public const int PNOFBLHLOIM = 5;

	private CPNLMJGAKDL.ACBCEAAGNII ENGLNJNNAOJ;

	public const int GLCLPBLMHKP = 6;

	private bool GDNPGEOHJCA;

	public const int LOPHDPGKELC = 10;

	private CPNLMJGAKDL.JOPHBIIODLK NEOAFFKAGNG;

	public const int JBEJHFCMLMN = 20;

	private uint MJCDHJFGGIO;

	public const int PGENFBPCJKP = 21;

	private ulong GICKAJAFIAK;

	public const int IACFADAFLIG = 22;

	private NODFEJPDEFA AKPNOFKMICD;

	public const int EBPKCGOHPKD = 24;

	private uint ADIGBNCLOPB;

	public const int NLHDCGOBLIB = 25;

	private uint IPFKOMBPCLP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NCMNHIBNDBE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(5);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMOPDGILFKL DBCOMAOLBOO
	{
		get
		{
			return FBHALNICOCB;
		}
		set
		{
			FBHALNICOCB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, ulong> FBEGMPLKAAB => HEMOLFIGICN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CPNLMJGAKDL.ACBCEAAGNII OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool BFCMIMFEEPG
	{
		get
		{
			return GDNPGEOHJCA;
		}
		set
		{
			GDNPGEOHJCA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CPNLMJGAKDL.JOPHBIIODLK GNFCOGGNDKE
	{
		get
		{
			return NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MEGFONCMLPG
	{
		get
		{
			return MJCDHJFGGIO;
		}
		set
		{
			MJCDHJFGGIO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong FLCDILMBIFK
	{
		get
		{
			return GICKAJAFIAK;
		}
		set
		{
			GICKAJAFIAK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NODFEJPDEFA OJAABOLCFIE
	{
		get
		{
			return AKPNOFKMICD;
		}
		set
		{
			AKPNOFKMICD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BPLPIFDAPIE
	{
		get
		{
			return IPFKOMBPCLP;
		}
		set
		{
			IPFKOMBPCLP = value;
		}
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
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (FBHALNICOCB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DBCOMAOLBOO);
		}
		HEMOLFIGICN.WriteTo(ref PIDKCNDGKEF, JACHNEFJKFG);
		if (OFCHBADIANN != CPNLMJGAKDL.ACBCEAAGNII.Prepared)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (BFCMIMFEEPG)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(BFCMIMFEEPG);
		}
		if (NEOAFFKAGNG != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(GNFCOGGNDKE);
		}
		if (MEGFONCMLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(MEGFONCMLPG);
		}
		if (FLCDILMBIFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt64(FLCDILMBIFK);
		}
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteEnum((int)OJAABOLCFIE);
		}
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (BPLPIFDAPIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteUInt32(BPLPIFDAPIE);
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (FBHALNICOCB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DBCOMAOLBOO);
		}
		num += HEMOLFIGICN.CalculateSize(JACHNEFJKFG);
		if (OFCHBADIANN != CPNLMJGAKDL.ACBCEAAGNII.Prepared)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (BFCMIMFEEPG)
		{
			num += 2;
		}
		if (NEOAFFKAGNG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNFCOGGNDKE);
		}
		if (MEGFONCMLPG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MEGFONCMLPG);
		}
		if (FLCDILMBIFK != 0L)
		{
			num += 2 + CodedOutputStream.ComputeUInt64Size(FLCDILMBIFK);
		}
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)OJAABOLCFIE);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (BPLPIFDAPIE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BPLPIFDAPIE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCMNHIBNDBE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NCMNHIBNDBE FAGMGGJEEDO)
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
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!object.Equals(DBCOMAOLBOO, FAGMGGJEEDO.DBCOMAOLBOO))
		{
			return false;
		}
		if (!FBEGMPLKAAB.Equals(FAGMGGJEEDO.FBEGMPLKAAB))
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (BFCMIMFEEPG != FAGMGGJEEDO.BFCMIMFEEPG)
		{
			return false;
		}
		if (!object.Equals(GNFCOGGNDKE, FAGMGGJEEDO.GNFCOGGNDKE))
		{
			return false;
		}
		if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
		{
			return false;
		}
		if (FLCDILMBIFK != FAGMGGJEEDO.FLCDILMBIFK)
		{
			return false;
		}
		if (OJAABOLCFIE != FAGMGGJEEDO.OJAABOLCFIE)
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (BPLPIFDAPIE != FAGMGGJEEDO.BPLPIFDAPIE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NCMNHIBNDBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		if (FAGMGGJEEDO.FBHALNICOCB != null)
		{
			if (FBHALNICOCB == null)
			{
				DBCOMAOLBOO = new PMOPDGILFKL();
			}
			DBCOMAOLBOO.MergeFrom(FAGMGGJEEDO.DBCOMAOLBOO);
		}
		HEMOLFIGICN.Add(FAGMGGJEEDO.HEMOLFIGICN);
		if (FAGMGGJEEDO.OFCHBADIANN != CPNLMJGAKDL.ACBCEAAGNII.Prepared)
		{
			OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
		}
		if (FAGMGGJEEDO.BFCMIMFEEPG)
		{
			BFCMIMFEEPG = FAGMGGJEEDO.BFCMIMFEEPG;
		}
		if (FAGMGGJEEDO.NEOAFFKAGNG != null)
		{
			if (NEOAFFKAGNG == null)
			{
				GNFCOGGNDKE = new CPNLMJGAKDL.JOPHBIIODLK();
			}
			GNFCOGGNDKE.MergeFrom(FAGMGGJEEDO.GNFCOGGNDKE);
		}
		if (FAGMGGJEEDO.MEGFONCMLPG != 0)
		{
			MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
		}
		if (FAGMGGJEEDO.FLCDILMBIFK != 0L)
		{
			FLCDILMBIFK = FAGMGGJEEDO.FLCDILMBIFK;
		}
		if (FAGMGGJEEDO.OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			OJAABOLCFIE = FAGMGGJEEDO.OJAABOLCFIE;
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		if (FAGMGGJEEDO.BPLPIFDAPIE != 0)
		{
			BPLPIFDAPIE = FAGMGGJEEDO.BPLPIFDAPIE;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NCMNHIBNDBE Clone()
	{
		return new NCMNHIBNDBE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NCMNHIBNDBE()
	{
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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (FBHALNICOCB == null)
				{
					DBCOMAOLBOO = new PMOPDGILFKL();
				}
				NJLELAOLJLP.ReadMessage(DBCOMAOLBOO);
				break;
			case 34u:
				HEMOLFIGICN.AddEntriesFrom(ref NJLELAOLJLP, JACHNEFJKFG);
				break;
			case 40u:
				OFCHBADIANN = (CPNLMJGAKDL.ACBCEAAGNII)NJLELAOLJLP.ReadEnum();
				break;
			case 48u:
				BFCMIMFEEPG = NJLELAOLJLP.ReadBool();
				break;
			case 82u:
				if (NEOAFFKAGNG == null)
				{
					GNFCOGGNDKE = new CPNLMJGAKDL.JOPHBIIODLK();
				}
				NJLELAOLJLP.ReadMessage(GNFCOGGNDKE);
				break;
			case 160u:
				MEGFONCMLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				FLCDILMBIFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 176u:
				OJAABOLCFIE = (NODFEJPDEFA)NJLELAOLJLP.ReadEnum();
				break;
			case 192u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 200u:
				BPLPIFDAPIE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NCMNHIBNDBE(NCMNHIBNDBE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		FBHALNICOCB = ((FAGMGGJEEDO.FBHALNICOCB != null) ? FAGMGGJEEDO.FBHALNICOCB.Clone() : null);
		HEMOLFIGICN = FAGMGGJEEDO.HEMOLFIGICN.Clone();
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		GDNPGEOHJCA = FAGMGGJEEDO.GDNPGEOHJCA;
		NEOAFFKAGNG = ((FAGMGGJEEDO.NEOAFFKAGNG != null) ? FAGMGGJEEDO.NEOAFFKAGNG.Clone() : null);
		MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
		GICKAJAFIAK = FAGMGGJEEDO.GICKAJAFIAK;
		AKPNOFKMICD = FAGMGGJEEDO.AKPNOFKMICD;
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		IPFKOMBPCLP = FAGMGGJEEDO.IPFKOMBPCLP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (FBHALNICOCB != null)
		{
			num ^= DBCOMAOLBOO.GetHashCode();
		}
		num ^= FBEGMPLKAAB.GetHashCode();
		if (OFCHBADIANN != CPNLMJGAKDL.ACBCEAAGNII.Prepared)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (BFCMIMFEEPG)
		{
			num ^= BFCMIMFEEPG.GetHashCode();
		}
		if (NEOAFFKAGNG != null)
		{
			num ^= GNFCOGGNDKE.GetHashCode();
		}
		if (MEGFONCMLPG != 0)
		{
			num ^= MEGFONCMLPG.GetHashCode();
		}
		if (FLCDILMBIFK != 0L)
		{
			num ^= FLCDILMBIFK.GetHashCode();
		}
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			num ^= OJAABOLCFIE.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (BPLPIFDAPIE != 0)
		{
			num ^= BPLPIFDAPIE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
