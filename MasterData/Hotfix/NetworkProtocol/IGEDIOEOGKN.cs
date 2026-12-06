using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IGEDIOEOGKN : IMessage<IGEDIOEOGKN>, IMessage, IEquatable<IGEDIOEOGKN>, IDeepCloneable<IGEDIOEOGKN>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class KAJPBABOPDN
	{
		public sealed class CENIIOGOHJG : IMessage<CENIIOGOHJG>, IMessage, IEquatable<CENIIOGOHJG>, IDeepCloneable<CENIIOGOHJG>, IBufferMessage
		{
			private static readonly MessageParser<CENIIOGOHJG> MMNJJHHIGGP = new MessageParser<CENIIOGOHJG>(() => new CENIIOGOHJG());

			private UnknownFieldSet KJKHBLOGOJI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<CENIIOGOHJG> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => IGEDIOEOGKN.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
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
					KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				}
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CENIIOGOHJG(CENIIOGOHJG FAGMGGJEEDO)
				: this()
			{
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CENIIOGOHJG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CENIIOGOHJG Clone()
			{
				return new CENIIOGOHJG(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CENIIOGOHJG()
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CENIIOGOHJG);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(CENIIOGOHJG FAGMGGJEEDO)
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
			public int CalculateSize()
			{
				int num = 0;
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class HJMFKOGCALH : IMessage<HJMFKOGCALH>, IMessage, IEquatable<HJMFKOGCALH>, IDeepCloneable<HJMFKOGCALH>, IBufferMessage
		{
			private static readonly MessageParser<HJMFKOGCALH> MMNJJHHIGGP = new MessageParser<HJMFKOGCALH>(() => new HJMFKOGCALH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LPDMKABEHLJ = 1;

			private uint PPEKMLDDNND;

			public const int MEHPCBAALHB = 2;

			private ByteString FNEHGJHMDED = ByteString.Empty;

			public const int MBLEJJEOCBJ = 3;

			private ByteString ACGJIFGJNDE = ByteString.Empty;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HJMFKOGCALH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => IGEDIOEOGKN.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ByteString DKFPBFLNCDB
			{
				get
				{
					return FNEHGJHMDED;
				}
				set
				{
					FNEHGJHMDED = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ByteString LGIDGDKODCD
			{
				get
				{
					return ACGJIFGJNDE;
				}
				set
				{
					ACGJIFGJNDE = ProtoPreconditions.CheckNotNull(value, "value");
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
			public HJMFKOGCALH Clone()
			{
				return new HJMFKOGCALH(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HJMFKOGCALH FAGMGGJEEDO)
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
				if (DKFPBFLNCDB != FAGMGGJEEDO.DKFPBFLNCDB)
				{
					return false;
				}
				if (LGIDGDKODCD != FAGMGGJEEDO.LGIDGDKODCD)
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
					case 18u:
						DKFPBFLNCDB = NJLELAOLJLP.ReadBytes();
						break;
					case 26u:
						LGIDGDKODCD = NJLELAOLJLP.ReadBytes();
						break;
					}
				}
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
				if (DKFPBFLNCDB.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteBytes(DKFPBFLNCDB);
				}
				if (LGIDGDKODCD.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteBytes(LGIDGDKODCD);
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
				return Equals(FAGMGGJEEDO as HJMFKOGCALH);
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
				if (OMPKIALFHKL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
				}
				if (DKFPBFLNCDB.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeBytesSize(DKFPBFLNCDB);
				}
				if (LGIDGDKODCD.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeBytesSize(LGIDGDKODCD);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(HJMFKOGCALH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OMPKIALFHKL != 0)
					{
						OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
					}
					if (FAGMGGJEEDO.DKFPBFLNCDB.Length != 0)
					{
						DKFPBFLNCDB = FAGMGGJEEDO.DKFPBFLNCDB;
					}
					if (FAGMGGJEEDO.LGIDGDKODCD.Length != 0)
					{
						LGIDGDKODCD = FAGMGGJEEDO.LGIDGDKODCD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HJMFKOGCALH()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HJMFKOGCALH(HJMFKOGCALH FAGMGGJEEDO)
				: this()
			{
				PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
				FNEHGJHMDED = FAGMGGJEEDO.FNEHGJHMDED;
				ACGJIFGJNDE = FAGMGGJEEDO.ACGJIFGJNDE;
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
				if (DKFPBFLNCDB.Length != 0)
				{
					num ^= DKFPBFLNCDB.GetHashCode();
				}
				if (LGIDGDKODCD.Length != 0)
				{
					num ^= LGIDGDKODCD.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<IGEDIOEOGKN> MMNJJHHIGGP = new MessageParser<IGEDIOEOGKN>(() => new IGEDIOEOGKN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int ELKMFODCHLK = 2;

	private KAJPBABOPDN.CENIIOGOHJG PDHPHNAAMCN;

	public const int PBBFADHBMIN = 3;

	private static readonly MapField<uint, KAJPBABOPDN.HJMFKOGCALH>.Codec GALFDJNDDIK = new MapField<uint, KAJPBABOPDN.HJMFKOGCALH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KAJPBABOPDN.HJMFKOGCALH.IDHIIDONIOL), 26u);

	private readonly MapField<uint, KAJPBABOPDN.HJMFKOGCALH> FGLHJPJBLPD = new MapField<uint, KAJPBABOPDN.HJMFKOGCALH>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IGEDIOEOGKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(34);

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
	public KAJPBABOPDN.CENIIOGOHJG DHKJKLMFFIG
	{
		get
		{
			return PDHPHNAAMCN;
		}
		set
		{
			PDHPHNAAMCN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, KAJPBABOPDN.HJMFKOGCALH> HPCOIPNCBBB => FGLHJPJBLPD;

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
			case 18u:
				if (PDHPHNAAMCN == null)
				{
					DHKJKLMFFIG = new KAJPBABOPDN.CENIIOGOHJG();
				}
				NJLELAOLJLP.ReadMessage(DHKJKLMFFIG);
				break;
			case 26u:
				FGLHJPJBLPD.AddEntriesFrom(ref NJLELAOLJLP, GALFDJNDDIK);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGEDIOEOGKN Clone()
	{
		return new IGEDIOEOGKN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IGEDIOEOGKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.PDHPHNAAMCN != null)
		{
			if (PDHPHNAAMCN == null)
			{
				DHKJKLMFFIG = new KAJPBABOPDN.CENIIOGOHJG();
			}
			DHKJKLMFFIG.MergeFrom(FAGMGGJEEDO.DHKJKLMFFIG);
		}
		FGLHJPJBLPD.Add(FAGMGGJEEDO.FGLHJPJBLPD);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IGEDIOEOGKN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IGEDIOEOGKN FAGMGGJEEDO)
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
		if (!object.Equals(DHKJKLMFFIG, FAGMGGJEEDO.DHKJKLMFFIG))
		{
			return false;
		}
		if (!HPCOIPNCBBB.Equals(FAGMGGJEEDO.HPCOIPNCBBB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (PDHPHNAAMCN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DHKJKLMFFIG);
		}
		num += FGLHJPJBLPD.CalculateSize(GALFDJNDDIK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IGEDIOEOGKN(IGEDIOEOGKN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PDHPHNAAMCN = ((FAGMGGJEEDO.PDHPHNAAMCN != null) ? FAGMGGJEEDO.PDHPHNAAMCN.Clone() : null);
		FGLHJPJBLPD = FAGMGGJEEDO.FGLHJPJBLPD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (PDHPHNAAMCN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DHKJKLMFFIG);
		}
		FGLHJPJBLPD.WriteTo(ref PIDKCNDGKEF, GALFDJNDDIK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IGEDIOEOGKN);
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
		if (PDHPHNAAMCN != null)
		{
			num ^= DHKJKLMFFIG.GetHashCode();
		}
		num ^= HPCOIPNCBBB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
