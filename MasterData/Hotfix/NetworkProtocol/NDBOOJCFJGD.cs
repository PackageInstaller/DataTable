using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NDBOOJCFJGD : IMessage<NDBOOJCFJGD>, IMessage, IEquatable<NDBOOJCFJGD>, IDeepCloneable<NDBOOJCFJGD>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class ANEJJPNHGCA
	{
		public sealed class EGAIILJLGDG : IMessage<EGAIILJLGDG>, IMessage, IEquatable<EGAIILJLGDG>, IDeepCloneable<EGAIILJLGDG>, IBufferMessage
		{
			private static readonly MessageParser<EGAIILJLGDG> MMNJJHHIGGP = new MessageParser<EGAIILJLGDG>(() => new EGAIILJLGDG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EDEPKCKJCJC = 2;

			private static readonly FieldCodec<uint> HCHCJNCPIOD = FieldCodec.ForUInt32(18u);

			private readonly RepeatedField<uint> CJHLLCFFFDP = new RepeatedField<uint>();

			public const int LKPBJFDBGIJ = 3;

			private static readonly MapField<uint, ByteString>.Codec LOGPEKHBDLM = new MapField<uint, ByteString>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBytes(18u, ByteString.Empty), 26u);

			private readonly MapField<uint, ByteString> BBNALJPIKLN = new MapField<uint, ByteString>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<EGAIILJLGDG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NDBOOJCFJGD.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> AILLJFKNAEJ => CJHLLCFFFDP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, ByteString> NNLNCDFHMCM => BBNALJPIKLN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EGAIILJLGDG);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				CJHLLCFFFDP.WriteTo(ref PIDKCNDGKEF, HCHCJNCPIOD);
				BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, LOGPEKHBDLM);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(EGAIILJLGDG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!CJHLLCFFFDP.Equals(FAGMGGJEEDO.CJHLLCFFFDP))
				{
					return false;
				}
				if (!NNLNCDFHMCM.Equals(FAGMGGJEEDO.NNLNCDFHMCM))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EGAIILJLGDG(EGAIILJLGDG FAGMGGJEEDO)
				: this()
			{
				CJHLLCFFFDP = FAGMGGJEEDO.CJHLLCFFFDP.Clone();
				BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += CJHLLCFFFDP.CalculateSize(HCHCJNCPIOD);
				num += BBNALJPIKLN.CalculateSize(LOGPEKHBDLM);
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
			public override int GetHashCode()
			{
				int num = 1;
				num ^= CJHLLCFFFDP.GetHashCode();
				num ^= NNLNCDFHMCM.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EGAIILJLGDG Clone()
			{
				return new EGAIILJLGDG(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EGAIILJLGDG()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(EGAIILJLGDG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					CJHLLCFFFDP.Add(FAGMGGJEEDO.CJHLLCFFFDP);
					BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
					case 16u:
					case 18u:
						CJHLLCFFFDP.AddEntriesFrom(ref NJLELAOLJLP, HCHCJNCPIOD);
						break;
					case 26u:
						BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, LOGPEKHBDLM);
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
		}
	}

	private static readonly MessageParser<NDBOOJCFJGD> MMNJJHHIGGP = new MessageParser<NDBOOJCFJGD>(() => new NDBOOJCFJGD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IEBIMCJGOGB = 1;

	private ECPAPIINCNE LPMGHNMKHEN;

	public const int EKLGJNDEDDO = 2;

	private ANEJJPNHGCA.EGAIILJLGDG FEDLJEHKLGC;

	public const int EEIBCFJKIFN = 3;

	private static readonly FieldCodec<uint> GHHEGMNHIHB = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> PEFCILIEBHM = new RepeatedField<uint>();

	public const int HHCEJBMCGII = 4;

	private EBEFEFHDHAB CNENAJGKAFI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NDBOOJCFJGD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(18);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ECPAPIINCNE BMIPDBFEGDB
	{
		get
		{
			return LPMGHNMKHEN;
		}
		set
		{
			LPMGHNMKHEN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANEJJPNHGCA.EGAIILJLGDG IOMLFIJIAGN
	{
		get
		{
			return FEDLJEHKLGC;
		}
		set
		{
			FEDLJEHKLGC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> LNOCPGDDNMC => PEFCILIEBHM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EBEFEFHDHAB FCHJBJPJHMK
	{
		get
		{
			return CNENAJGKAFI;
		}
		set
		{
			CNENAJGKAFI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LPMGHNMKHEN != null)
		{
			num ^= BMIPDBFEGDB.GetHashCode();
		}
		if (FEDLJEHKLGC != null)
		{
			num ^= IOMLFIJIAGN.GetHashCode();
		}
		num ^= PEFCILIEBHM.GetHashCode();
		if (CNENAJGKAFI != null)
		{
			num ^= FCHJBJPJHMK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDBOOJCFJGD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LPMGHNMKHEN != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(BMIPDBFEGDB);
		}
		if (FEDLJEHKLGC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(IOMLFIJIAGN);
		}
		PEFCILIEBHM.WriteTo(ref PIDKCNDGKEF, GHHEGMNHIHB);
		if (CNENAJGKAFI != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(FCHJBJPJHMK);
		}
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
	public int CalculateSize()
	{
		int num = 0;
		if (LPMGHNMKHEN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BMIPDBFEGDB);
		}
		if (FEDLJEHKLGC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IOMLFIJIAGN);
		}
		num += PEFCILIEBHM.CalculateSize(GHHEGMNHIHB);
		if (CNENAJGKAFI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FCHJBJPJHMK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NDBOOJCFJGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BMIPDBFEGDB, FAGMGGJEEDO.BMIPDBFEGDB))
		{
			return false;
		}
		if (!object.Equals(IOMLFIJIAGN, FAGMGGJEEDO.IOMLFIJIAGN))
		{
			return false;
		}
		if (!PEFCILIEBHM.Equals(FAGMGGJEEDO.PEFCILIEBHM))
		{
			return false;
		}
		if (!object.Equals(FCHJBJPJHMK, FAGMGGJEEDO.FCHJBJPJHMK))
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
				if (LPMGHNMKHEN == null)
				{
					BMIPDBFEGDB = new ECPAPIINCNE();
				}
				NJLELAOLJLP.ReadMessage(BMIPDBFEGDB);
				break;
			case 18u:
				if (FEDLJEHKLGC == null)
				{
					IOMLFIJIAGN = new ANEJJPNHGCA.EGAIILJLGDG();
				}
				NJLELAOLJLP.ReadMessage(IOMLFIJIAGN);
				break;
			case 24u:
			case 26u:
				PEFCILIEBHM.AddEntriesFrom(ref NJLELAOLJLP, GHHEGMNHIHB);
				break;
			case 34u:
				if (CNENAJGKAFI == null)
				{
					FCHJBJPJHMK = new EBEFEFHDHAB();
				}
				NJLELAOLJLP.ReadMessage(FCHJBJPJHMK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NDBOOJCFJGD Clone()
	{
		return new NDBOOJCFJGD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NDBOOJCFJGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LPMGHNMKHEN != null)
		{
			if (LPMGHNMKHEN == null)
			{
				BMIPDBFEGDB = new ECPAPIINCNE();
			}
			BMIPDBFEGDB.MergeFrom(FAGMGGJEEDO.BMIPDBFEGDB);
		}
		if (FAGMGGJEEDO.FEDLJEHKLGC != null)
		{
			if (FEDLJEHKLGC == null)
			{
				IOMLFIJIAGN = new ANEJJPNHGCA.EGAIILJLGDG();
			}
			IOMLFIJIAGN.MergeFrom(FAGMGGJEEDO.IOMLFIJIAGN);
		}
		PEFCILIEBHM.Add(FAGMGGJEEDO.PEFCILIEBHM);
		if (FAGMGGJEEDO.CNENAJGKAFI != null)
		{
			if (CNENAJGKAFI == null)
			{
				FCHJBJPJHMK = new EBEFEFHDHAB();
			}
			FCHJBJPJHMK.MergeFrom(FAGMGGJEEDO.FCHJBJPJHMK);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDBOOJCFJGD(NDBOOJCFJGD FAGMGGJEEDO)
		: this()
	{
		LPMGHNMKHEN = ((FAGMGGJEEDO.LPMGHNMKHEN != null) ? FAGMGGJEEDO.LPMGHNMKHEN.Clone() : null);
		FEDLJEHKLGC = ((FAGMGGJEEDO.FEDLJEHKLGC != null) ? FAGMGGJEEDO.FEDLJEHKLGC.Clone() : null);
		PEFCILIEBHM = FAGMGGJEEDO.PEFCILIEBHM.Clone();
		CNENAJGKAFI = ((FAGMGGJEEDO.CNENAJGKAFI != null) ? FAGMGGJEEDO.CNENAJGKAFI.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NDBOOJCFJGD);
	}
}
