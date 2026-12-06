using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FHEAFHAGOOG : IMessage<FHEAFHAGOOG>, IMessage, IEquatable<FHEAFHAGOOG>, IDeepCloneable<FHEAFHAGOOG>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class JCMEKKKJKDB
	{
		public sealed class EKAHGKINKEA : IMessage<EKAHGKINKEA>, IMessage, IEquatable<EKAHGKINKEA>, IDeepCloneable<EKAHGKINKEA>, IBufferMessage
		{
			private static readonly MessageParser<EKAHGKINKEA> MMNJJHHIGGP = new MessageParser<EKAHGKINKEA>(() => new EKAHGKINKEA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PAIMCPPOHAI = 1;

			private ulong BCMPLBCHPBF;

			public const int NBEDJHGLICA = 2;

			private CAEGLBFAMDG AKMCAOAKOPC;

			public const int LKPBJFDBGIJ = 3;

			private static readonly FieldCodec<ECPAPIINCNE> CDJAKNNAJPL = FieldCodec.ForMessage(26u, ECPAPIINCNE.IDHIIDONIOL);

			private readonly RepeatedField<ECPAPIINCNE> BBNALJPIKLN = new RepeatedField<ECPAPIINCNE>();

			public const int AHPCCAMPION = 4;

			private long FGKHLDKKLJL;

			public const int OFKJFHPCGIK = 5;

			private uint FLNBBFMKILD;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<EKAHGKINKEA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => FHEAFHAGOOG.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public CAEGLBFAMDG DLKHDPHKFON
			{
				get
				{
					return AKMCAOAKOPC;
				}
				set
				{
					AKMCAOAKOPC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<ECPAPIINCNE> NNLNCDFHMCM => BBNALJPIKLN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long IJKEAFKNBND
			{
				get
				{
					return FGKHLDKKLJL;
				}
				set
				{
					FGKHLDKKLJL = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[Obsolete]
			[DebuggerNonUserCode]
			public uint HLONONMPEDJ
			{
				get
				{
					return FLNBBFMKILD;
				}
				set
				{
					FLNBBFMKILD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(EKAHGKINKEA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
				{
					EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
				}
				if (FAGMGGJEEDO.AKMCAOAKOPC != null)
				{
					if (AKMCAOAKOPC == null)
					{
						DLKHDPHKFON = new CAEGLBFAMDG();
					}
					DLKHDPHKFON.MergeFrom(FAGMGGJEEDO.DLKHDPHKFON);
				}
				BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
				if (FAGMGGJEEDO.IJKEAFKNBND != 0L)
				{
					IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND;
				}
				if (FAGMGGJEEDO.HLONONMPEDJ != 0)
				{
					HLONONMPEDJ = FAGMGGJEEDO.HLONONMPEDJ;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EKAHGKINKEA Clone()
			{
				return new EKAHGKINKEA(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(EKAHGKINKEA FAGMGGJEEDO)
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
				if (!object.Equals(DLKHDPHKFON, FAGMGGJEEDO.DLKHDPHKFON))
				{
					return false;
				}
				if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
				{
					return false;
				}
				if (IJKEAFKNBND != FAGMGGJEEDO.IJKEAFKNBND)
				{
					return false;
				}
				if (HLONONMPEDJ != FAGMGGJEEDO.HLONONMPEDJ)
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (EEKPIJAHOFK != 0L)
				{
					num ^= EEKPIJAHOFK.GetHashCode();
				}
				if (AKMCAOAKOPC != null)
				{
					num ^= DLKHDPHKFON.GetHashCode();
				}
				num ^= BBNALJPIKLN.GetHashCode();
				if (IJKEAFKNBND != 0L)
				{
					num ^= IJKEAFKNBND.GetHashCode();
				}
				if (HLONONMPEDJ != 0)
				{
					num ^= HLONONMPEDJ.GetHashCode();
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
						EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
						break;
					case 18u:
						if (AKMCAOAKOPC == null)
						{
							DLKHDPHKFON = new CAEGLBFAMDG();
						}
						NJLELAOLJLP.ReadMessage(DLKHDPHKFON);
						break;
					case 26u:
						BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
						break;
					case 32u:
						IJKEAFKNBND = NJLELAOLJLP.ReadInt64();
						break;
					case 40u:
						HLONONMPEDJ = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EKAHGKINKEA()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (EEKPIJAHOFK != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
				}
				if (AKMCAOAKOPC != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(DLKHDPHKFON);
				}
				num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
				if (IJKEAFKNBND != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(IJKEAFKNBND);
				}
				if (HLONONMPEDJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HLONONMPEDJ);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EKAHGKINKEA(EKAHGKINKEA FAGMGGJEEDO)
				: this()
			{
				BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
				AKMCAOAKOPC = ((FAGMGGJEEDO.AKMCAOAKOPC != null) ? FAGMGGJEEDO.AKMCAOAKOPC.Clone() : null);
				BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
				FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL;
				FLNBBFMKILD = FAGMGGJEEDO.FLNBBFMKILD;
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
				if (AKMCAOAKOPC != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(DLKHDPHKFON);
				}
				BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
				if (IJKEAFKNBND != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteInt64(IJKEAFKNBND);
				}
				if (HLONONMPEDJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(HLONONMPEDJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EKAHGKINKEA);
			}
		}

		public sealed class KHFNBIJCEPA : IMessage<KHFNBIJCEPA>, IMessage, IEquatable<KHFNBIJCEPA>, IDeepCloneable<KHFNBIJCEPA>, IBufferMessage
		{
			private static readonly MessageParser<KHFNBIJCEPA> MMNJJHHIGGP = new MessageParser<KHFNBIJCEPA>(() => new KHFNBIJCEPA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EBPKCGOHPKD = 1;

			private uint ADIGBNCLOPB;

			public const int MDGNANMKHJC = 2;

			private static readonly FieldCodec<FHEAFHAGOOG> DKHAFOLBPAK = FieldCodec.ForMessage(18u, FHEAFHAGOOG.IDHIIDONIOL);

			private readonly RepeatedField<FHEAFHAGOOG> MCKIHKLEAJI = new RepeatedField<FHEAFHAGOOG>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<KHFNBIJCEPA> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => FHEAFHAGOOG.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<FHEAFHAGOOG> LPNBFJLIONC => MCKIHKLEAJI;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KHFNBIJCEPA Clone()
			{
				return new KHFNBIJCEPA(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (PFINJNBFBFG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
				}
				MCKIHKLEAJI.WriteTo(ref PIDKCNDGKEF, DKHAFOLBPAK);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (PFINJNBFBFG != 0)
				{
					num ^= PFINJNBFBFG.GetHashCode();
				}
				num ^= MCKIHKLEAJI.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KHFNBIJCEPA()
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
					case 8u:
						PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						MCKIHKLEAJI.AddEntriesFrom(ref NJLELAOLJLP, DKHAFOLBPAK);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KHFNBIJCEPA(KHFNBIJCEPA FAGMGGJEEDO)
				: this()
			{
				ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
				MCKIHKLEAJI = FAGMGGJEEDO.MCKIHKLEAJI.Clone();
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
			public int CalculateSize()
			{
				int num = 0;
				if (PFINJNBFBFG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
				}
				num += MCKIHKLEAJI.CalculateSize(DKHAFOLBPAK);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(KHFNBIJCEPA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.PFINJNBFBFG != 0)
					{
						PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
					}
					MCKIHKLEAJI.Add(FAGMGGJEEDO.MCKIHKLEAJI);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KHFNBIJCEPA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
				{
					return false;
				}
				if (!MCKIHKLEAJI.Equals(FAGMGGJEEDO.MCKIHKLEAJI))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KHFNBIJCEPA);
			}
		}
	}

	private static readonly MessageParser<FHEAFHAGOOG> MMNJJHHIGGP = new MessageParser<FHEAFHAGOOG>(() => new FHEAFHAGOOG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LHBPAEGLLKL = 1;

	private static readonly FieldCodec<JCMEKKKJKDB.EKAHGKINKEA> KHPEEABBNAL = FieldCodec.ForMessage(10u, JCMEKKKJKDB.EKAHGKINKEA.IDHIIDONIOL);

	private readonly RepeatedField<JCMEKKKJKDB.EKAHGKINKEA> LGCLAAGFCJI = new RepeatedField<JCMEKKKJKDB.EKAHGKINKEA>();

	public const int GAJHMPMENHC = 2;

	private static readonly FieldCodec<ByteString> KKIPGGDBGCD = FieldCodec.ForBytes(18u);

	private readonly RepeatedField<ByteString> ILPBDICDAHL = new RepeatedField<ByteString>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FHEAFHAGOOG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RankReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<JCMEKKKJKDB.EKAHGKINKEA> GNDLPDGPEAF => LGCLAAGFCJI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public RepeatedField<ByteString> GPONLGMEOKP => ILPBDICDAHL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FHEAFHAGOOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LGCLAAGFCJI.Equals(FAGMGGJEEDO.LGCLAAGFCJI))
		{
			return false;
		}
		if (!ILPBDICDAHL.Equals(FAGMGGJEEDO.ILPBDICDAHL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FHEAFHAGOOG(FHEAFHAGOOG FAGMGGJEEDO)
		: this()
	{
		LGCLAAGFCJI = FAGMGGJEEDO.LGCLAAGFCJI.Clone();
		ILPBDICDAHL = FAGMGGJEEDO.ILPBDICDAHL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FHEAFHAGOOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LGCLAAGFCJI.Add(FAGMGGJEEDO.LGCLAAGFCJI);
			ILPBDICDAHL.Add(FAGMGGJEEDO.ILPBDICDAHL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LGCLAAGFCJI.CalculateSize(KHPEEABBNAL);
		num += ILPBDICDAHL.CalculateSize(KKIPGGDBGCD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		num ^= LGCLAAGFCJI.GetHashCode();
		num ^= ILPBDICDAHL.GetHashCode();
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
		return Equals(FAGMGGJEEDO as FHEAFHAGOOG);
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
				LGCLAAGFCJI.AddEntriesFrom(ref NJLELAOLJLP, KHPEEABBNAL);
				break;
			case 18u:
				ILPBDICDAHL.AddEntriesFrom(ref NJLELAOLJLP, KKIPGGDBGCD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHEAFHAGOOG Clone()
	{
		return new FHEAFHAGOOG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LGCLAAGFCJI.WriteTo(ref PIDKCNDGKEF, KHPEEABBNAL);
		ILPBDICDAHL.WriteTo(ref PIDKCNDGKEF, KKIPGGDBGCD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHEAFHAGOOG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
