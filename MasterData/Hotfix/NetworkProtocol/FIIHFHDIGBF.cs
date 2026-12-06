using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;
using ProtoObject;

public sealed class FIIHFHDIGBF : IMessage<FIIHFHDIGBF>, IMessage, IEquatable<FIIHFHDIGBF>, IDeepCloneable<FIIHFHDIGBF>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class IEGBAAHLOBJ
	{
		public sealed class NLJCECGCFCJ : IMessage<NLJCECGCFCJ>, IMessage, IEquatable<NLJCECGCFCJ>, IDeepCloneable<NLJCECGCFCJ>, IBufferMessage
		{
			private static readonly MessageParser<NLJCECGCFCJ> MMNJJHHIGGP = new MessageParser<NLJCECGCFCJ>(() => new NLJCECGCFCJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MCNDBJMKOHK = 4;

			private EGAHAJMOIEO OAKDMEFCGPN;

			public const int NBKBDNJJHMC = 2;

			private StageProgress DBCFHKAADMH;

			public const int FBMELGGHDHA = 3;

			private uint FLFOEKPLICD;

			public const int HCIABAEEKGB = 5;

			private static readonly FieldCodec<long> GMFEIJIJDEK = FieldCodec.ForInt64(42u);

			private readonly RepeatedField<long> PKBJKODJGPD = new RepeatedField<long>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NLJCECGCFCJ> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => FIIHFHDIGBF.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EGAHAJMOIEO AKKIOHAPEMJ
			{
				get
				{
					return OAKDMEFCGPN;
				}
				set
				{
					OAKDMEFCGPN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public StageProgress PEINODAHNBE
			{
				get
				{
					return DBCFHKAADMH;
				}
				set
				{
					DBCFHKAADMH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PLOJGEPEHHL
			{
				get
				{
					return FLFOEKPLICD;
				}
				set
				{
					FLFOEKPLICD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<long> ADGJMKEMMPB => PKBJKODJGPD;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NLJCECGCFCJ()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NLJCECGCFCJ);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (DBCFHKAADMH != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(PEINODAHNBE);
				}
				if (PLOJGEPEHHL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
				}
				if (AKKIOHAPEMJ != EGAHAJMOIEO.None)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteEnum((int)AKKIOHAPEMJ);
				}
				PKBJKODJGPD.WriteTo(ref PIDKCNDGKEF, GMFEIJIJDEK);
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
				if (AKKIOHAPEMJ != EGAHAJMOIEO.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)AKKIOHAPEMJ);
				}
				if (DBCFHKAADMH != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(PEINODAHNBE);
				}
				if (PLOJGEPEHHL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PLOJGEPEHHL);
				}
				num += PKBJKODJGPD.CalculateSize(GMFEIJIJDEK);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (AKKIOHAPEMJ != EGAHAJMOIEO.None)
				{
					num ^= AKKIOHAPEMJ.GetHashCode();
				}
				if (DBCFHKAADMH != null)
				{
					num ^= PEINODAHNBE.GetHashCode();
				}
				if (PLOJGEPEHHL != 0)
				{
					num ^= PLOJGEPEHHL.GetHashCode();
				}
				num ^= PKBJKODJGPD.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NLJCECGCFCJ(NLJCECGCFCJ FAGMGGJEEDO)
				: this()
			{
				OAKDMEFCGPN = FAGMGGJEEDO.OAKDMEFCGPN;
				DBCFHKAADMH = ((FAGMGGJEEDO.DBCFHKAADMH != null) ? FAGMGGJEEDO.DBCFHKAADMH.Clone() : null);
				FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
				PKBJKODJGPD = FAGMGGJEEDO.PKBJKODJGPD.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(NLJCECGCFCJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.AKKIOHAPEMJ != EGAHAJMOIEO.None)
				{
					AKKIOHAPEMJ = FAGMGGJEEDO.AKKIOHAPEMJ;
				}
				if (FAGMGGJEEDO.DBCFHKAADMH != null)
				{
					if (DBCFHKAADMH == null)
					{
						PEINODAHNBE = new StageProgress();
					}
					PEINODAHNBE.MergeFrom(FAGMGGJEEDO.PEINODAHNBE);
				}
				if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
				{
					PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
				}
				PKBJKODJGPD.Add(FAGMGGJEEDO.PKBJKODJGPD);
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(NLJCECGCFCJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (AKKIOHAPEMJ != FAGMGGJEEDO.AKKIOHAPEMJ)
				{
					return false;
				}
				if (!object.Equals(PEINODAHNBE, FAGMGGJEEDO.PEINODAHNBE))
				{
					return false;
				}
				if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
				{
					return false;
				}
				if (!PKBJKODJGPD.Equals(FAGMGGJEEDO.PKBJKODJGPD))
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
					case 18u:
						if (DBCFHKAADMH == null)
						{
							PEINODAHNBE = new StageProgress();
						}
						NJLELAOLJLP.ReadMessage(PEINODAHNBE);
						break;
					case 24u:
						PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						AKKIOHAPEMJ = (EGAHAJMOIEO)NJLELAOLJLP.ReadEnum();
						break;
					case 40u:
					case 42u:
						PKBJKODJGPD.AddEntriesFrom(ref NJLELAOLJLP, GMFEIJIJDEK);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NLJCECGCFCJ Clone()
			{
				return new NLJCECGCFCJ(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}
	}

	private static readonly MessageParser<FIIHFHDIGBF> MMNJJHHIGGP = new MessageParser<FIIHFHDIGBF>(() => new FIIHFHDIGBF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MCNDBJMKOHK = 4;

	private EGAHAJMOIEO OAKDMEFCGPN;

	public const int NBKBDNJJHMC = 2;

	private StageProgress DBCFHKAADMH;

	public const int FBMELGGHDHA = 3;

	private uint FLFOEKPLICD;

	public const int HCIABAEEKGB = 5;

	private static readonly FieldCodec<long> GMFEIJIJDEK = FieldCodec.ForInt64(42u);

	private readonly RepeatedField<long> PKBJKODJGPD = new RepeatedField<long>();

	public const int MFLCNMFKMKA = 6;

	private uint IMKBKPLPAJN;

	public const int LODPDPAGAEL = 8;

	private LBMCDLFGLAE HCDEEJNNPCL;

	public const int FGOOECOCEOF = 9;

	private string EKDAOOLCCIA = "";

	public const int OLPOIOCCDPJ = 10;

	private string HBCCBCPFOBN = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FIIHFHDIGBF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ProtoCsmsg.StageReflection.Descriptor.MessageTypes.get_Item(27);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EGAHAJMOIEO AKKIOHAPEMJ
	{
		get
		{
			return OAKDMEFCGPN;
		}
		set
		{
			OAKDMEFCGPN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageProgress PEINODAHNBE
	{
		get
		{
			return DBCFHKAADMH;
		}
		set
		{
			DBCFHKAADMH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PLOJGEPEHHL
	{
		get
		{
			return FLFOEKPLICD;
		}
		set
		{
			FLFOEKPLICD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> ADGJMKEMMPB => PKBJKODJGPD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CBGHMGNNAEG
	{
		get
		{
			return IMKBKPLPAJN;
		}
		set
		{
			IMKBKPLPAJN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LBMCDLFGLAE JIFHNBIEFDF
	{
		get
		{
			return HCDEEJNNPCL;
		}
		set
		{
			HCDEEJNNPCL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string GEGIKJJPDBA
	{
		get
		{
			return EKDAOOLCCIA;
		}
		set
		{
			EKDAOOLCCIA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FGAKNGFIEEP
	{
		get
		{
			return HBCCBCPFOBN;
		}
		set
		{
			HBCCBCPFOBN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (AKKIOHAPEMJ != EGAHAJMOIEO.None)
		{
			num ^= AKKIOHAPEMJ.GetHashCode();
		}
		if (DBCFHKAADMH != null)
		{
			num ^= PEINODAHNBE.GetHashCode();
		}
		if (PLOJGEPEHHL != 0)
		{
			num ^= PLOJGEPEHHL.GetHashCode();
		}
		num ^= PKBJKODJGPD.GetHashCode();
		if (CBGHMGNNAEG != 0)
		{
			num ^= CBGHMGNNAEG.GetHashCode();
		}
		if (JIFHNBIEFDF != LBMCDLFGLAE.Win)
		{
			num ^= JIFHNBIEFDF.GetHashCode();
		}
		if (GEGIKJJPDBA.Length != 0)
		{
			num ^= GEGIKJJPDBA.GetHashCode();
		}
		if (FGAKNGFIEEP.Length != 0)
		{
			num ^= FGAKNGFIEEP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FIIHFHDIGBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.AKKIOHAPEMJ != EGAHAJMOIEO.None)
		{
			AKKIOHAPEMJ = FAGMGGJEEDO.AKKIOHAPEMJ;
		}
		if (FAGMGGJEEDO.DBCFHKAADMH != null)
		{
			if (DBCFHKAADMH == null)
			{
				PEINODAHNBE = new StageProgress();
			}
			PEINODAHNBE.MergeFrom(FAGMGGJEEDO.PEINODAHNBE);
		}
		if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
		{
			PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
		}
		PKBJKODJGPD.Add(FAGMGGJEEDO.PKBJKODJGPD);
		if (FAGMGGJEEDO.CBGHMGNNAEG != 0)
		{
			CBGHMGNNAEG = FAGMGGJEEDO.CBGHMGNNAEG;
		}
		if (FAGMGGJEEDO.JIFHNBIEFDF != LBMCDLFGLAE.Win)
		{
			JIFHNBIEFDF = FAGMGGJEEDO.JIFHNBIEFDF;
		}
		if (FAGMGGJEEDO.GEGIKJJPDBA.Length != 0)
		{
			GEGIKJJPDBA = FAGMGGJEEDO.GEGIKJJPDBA;
		}
		if (FAGMGGJEEDO.FGAKNGFIEEP.Length != 0)
		{
			FGAKNGFIEEP = FAGMGGJEEDO.FGAKNGFIEEP;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 10310u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FIIHFHDIGBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AKKIOHAPEMJ != FAGMGGJEEDO.AKKIOHAPEMJ)
		{
			return false;
		}
		if (!object.Equals(PEINODAHNBE, FAGMGGJEEDO.PEINODAHNBE))
		{
			return false;
		}
		if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
		{
			return false;
		}
		if (!PKBJKODJGPD.Equals(FAGMGGJEEDO.PKBJKODJGPD))
		{
			return false;
		}
		if (CBGHMGNNAEG != FAGMGGJEEDO.CBGHMGNNAEG)
		{
			return false;
		}
		if (JIFHNBIEFDF != FAGMGGJEEDO.JIFHNBIEFDF)
		{
			return false;
		}
		if (GEGIKJJPDBA != FAGMGGJEEDO.GEGIKJJPDBA)
		{
			return false;
		}
		if (FGAKNGFIEEP != FAGMGGJEEDO.FGAKNGFIEEP)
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
			case 18u:
				if (DBCFHKAADMH == null)
				{
					PEINODAHNBE = new StageProgress();
				}
				NJLELAOLJLP.ReadMessage(PEINODAHNBE);
				break;
			case 24u:
				PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AKKIOHAPEMJ = (EGAHAJMOIEO)NJLELAOLJLP.ReadEnum();
				break;
			case 40u:
			case 42u:
				PKBJKODJGPD.AddEntriesFrom(ref NJLELAOLJLP, GMFEIJIJDEK);
				break;
			case 48u:
				CBGHMGNNAEG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JIFHNBIEFDF = (LBMCDLFGLAE)NJLELAOLJLP.ReadEnum();
				break;
			case 74u:
				GEGIKJJPDBA = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				FGAKNGFIEEP = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AKKIOHAPEMJ != EGAHAJMOIEO.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AKKIOHAPEMJ);
		}
		if (DBCFHKAADMH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PEINODAHNBE);
		}
		if (PLOJGEPEHHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLOJGEPEHHL);
		}
		num += PKBJKODJGPD.CalculateSize(GMFEIJIJDEK);
		if (CBGHMGNNAEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBGHMGNNAEG);
		}
		if (JIFHNBIEFDF != LBMCDLFGLAE.Win)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JIFHNBIEFDF);
		}
		if (GEGIKJJPDBA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GEGIKJJPDBA);
		}
		if (FGAKNGFIEEP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FGAKNGFIEEP);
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
		if (DBCFHKAADMH != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(PEINODAHNBE);
		}
		if (PLOJGEPEHHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
		}
		if (AKKIOHAPEMJ != EGAHAJMOIEO.None)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)AKKIOHAPEMJ);
		}
		PKBJKODJGPD.WriteTo(ref PIDKCNDGKEF, GMFEIJIJDEK);
		if (CBGHMGNNAEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CBGHMGNNAEG);
		}
		if (JIFHNBIEFDF != LBMCDLFGLAE.Win)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteEnum((int)JIFHNBIEFDF);
		}
		if (GEGIKJJPDBA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(GEGIKJJPDBA);
		}
		if (FGAKNGFIEEP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(FGAKNGFIEEP);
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
		return Equals(FAGMGGJEEDO as FIIHFHDIGBF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FIIHFHDIGBF Clone()
	{
		return new FIIHFHDIGBF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FIIHFHDIGBF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FIIHFHDIGBF(FIIHFHDIGBF FAGMGGJEEDO)
		: this()
	{
		OAKDMEFCGPN = FAGMGGJEEDO.OAKDMEFCGPN;
		DBCFHKAADMH = ((FAGMGGJEEDO.DBCFHKAADMH != null) ? FAGMGGJEEDO.DBCFHKAADMH.Clone() : null);
		FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
		PKBJKODJGPD = FAGMGGJEEDO.PKBJKODJGPD.Clone();
		IMKBKPLPAJN = FAGMGGJEEDO.IMKBKPLPAJN;
		HCDEEJNNPCL = FAGMGGJEEDO.HCDEEJNNPCL;
		EKDAOOLCCIA = FAGMGGJEEDO.EKDAOOLCCIA;
		HBCCBCPFOBN = FAGMGGJEEDO.HBCCBCPFOBN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
