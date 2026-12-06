using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IHJACAHHLCL : IMessage<IHJACAHHLCL>, IMessage, IEquatable<IHJACAHHLCL>, IDeepCloneable<IHJACAHHLCL>, IBufferMessage
{
	private static readonly MessageParser<IHJACAHHLCL> MMNJJHHIGGP = new MessageParser<IHJACAHHLCL>(() => new IHJACAHHLCL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OBKLCNDHEBC = 1;

	private uint AFDAKIJFIGB;

	public const int CGFJNLJOGLE = 2;

	private DFPALOMGKIL AFHEJLGIDKB;

	public const int FBKLDBMCPBO = 3;

	private uint IGCMOKMMDNP;

	public const int FMJHAIAJKGA = 4;

	private uint NHGCKPDNCJI;

	public const int IDJEHHKKFAO = 5;

	private uint OHAECJOCKGN;

	public const int JMFFFMIDOKC = 9;

	private uint NIIPEIJLOIN;

	public const int KFGGLKPCJIK = 6;

	private uint MMMICBIKPFA;

	public const int GOKLFBIJKBA = 10;

	private uint AEFKIOEBHHA;

	public const int HEMHHFOIPBG = 8;

	private uint NIKHDDFGBBJ;

	public const int JAEBNNDAOLB = 14;

	private static readonly FieldCodec<MECPPIBNJOI> LIBGAPIAJPP = FieldCodec.ForMessage(114u, MECPPIBNJOI.IDHIIDONIOL);

	private readonly RepeatedField<MECPPIBNJOI> HJMMACCCEBO = new RepeatedField<MECPPIBNJOI>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IHJACAHHLCL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JMMBCAFFMFE
	{
		get
		{
			return AFDAKIJFIGB;
		}
		set
		{
			AFDAKIJFIGB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFPALOMGKIL ABJMHMEFHOE
	{
		get
		{
			return AFHEJLGIDKB;
		}
		set
		{
			AFHEJLGIDKB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HJABIOJFKBB
	{
		get
		{
			return IGCMOKMMDNP;
		}
		set
		{
			IGCMOKMMDNP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AJAPOFBNJAH
	{
		get
		{
			return NHGCKPDNCJI;
		}
		set
		{
			NHGCKPDNCJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BHBKFELJLLA
	{
		get
		{
			return OHAECJOCKGN;
		}
		set
		{
			OHAECJOCKGN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HBPBOPCEJMG
	{
		get
		{
			return NIIPEIJLOIN;
		}
		set
		{
			NIIPEIJLOIN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MIOMPABIHIM
	{
		get
		{
			return MMMICBIKPFA;
		}
		set
		{
			MMMICBIKPFA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PPIFDNIAEBE
	{
		get
		{
			return AEFKIOEBHHA;
		}
		set
		{
			AEFKIOEBHHA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ENBHHDNEIGL
	{
		get
		{
			return NIKHDDFGBBJ;
		}
		set
		{
			NIKHDDFGBBJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MECPPIBNJOI> BJDIKIJPCNI => HJMMACCCEBO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JMMBCAFFMFE != 0)
		{
			num ^= JMMBCAFFMFE.GetHashCode();
		}
		if (ABJMHMEFHOE != DFPALOMGKIL.Player0)
		{
			num ^= ABJMHMEFHOE.GetHashCode();
		}
		if (HJABIOJFKBB != 0)
		{
			num ^= HJABIOJFKBB.GetHashCode();
		}
		if (AJAPOFBNJAH != 0)
		{
			num ^= AJAPOFBNJAH.GetHashCode();
		}
		if (BHBKFELJLLA != 0)
		{
			num ^= BHBKFELJLLA.GetHashCode();
		}
		if (HBPBOPCEJMG != 0)
		{
			num ^= HBPBOPCEJMG.GetHashCode();
		}
		if (MIOMPABIHIM != 0)
		{
			num ^= MIOMPABIHIM.GetHashCode();
		}
		if (PPIFDNIAEBE != 0)
		{
			num ^= PPIFDNIAEBE.GetHashCode();
		}
		if (ENBHHDNEIGL != 0)
		{
			num ^= ENBHHDNEIGL.GetHashCode();
		}
		num ^= HJMMACCCEBO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IHJACAHHLCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JMMBCAFFMFE != FAGMGGJEEDO.JMMBCAFFMFE)
		{
			return false;
		}
		if (ABJMHMEFHOE != FAGMGGJEEDO.ABJMHMEFHOE)
		{
			return false;
		}
		if (HJABIOJFKBB != FAGMGGJEEDO.HJABIOJFKBB)
		{
			return false;
		}
		if (AJAPOFBNJAH != FAGMGGJEEDO.AJAPOFBNJAH)
		{
			return false;
		}
		if (BHBKFELJLLA != FAGMGGJEEDO.BHBKFELJLLA)
		{
			return false;
		}
		if (HBPBOPCEJMG != FAGMGGJEEDO.HBPBOPCEJMG)
		{
			return false;
		}
		if (MIOMPABIHIM != FAGMGGJEEDO.MIOMPABIHIM)
		{
			return false;
		}
		if (PPIFDNIAEBE != FAGMGGJEEDO.PPIFDNIAEBE)
		{
			return false;
		}
		if (ENBHHDNEIGL != FAGMGGJEEDO.ENBHHDNEIGL)
		{
			return false;
		}
		if (!HJMMACCCEBO.Equals(FAGMGGJEEDO.HJMMACCCEBO))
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
			case 8u:
				JMMBCAFFMFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ABJMHMEFHOE = (DFPALOMGKIL)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				HJABIOJFKBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AJAPOFBNJAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BHBKFELJLLA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MIOMPABIHIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				ENBHHDNEIGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				HBPBOPCEJMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				PPIFDNIAEBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				HJMMACCCEBO.AddEntriesFrom(ref NJLELAOLJLP, LIBGAPIAJPP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHJACAHHLCL);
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
		if (JMMBCAFFMFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JMMBCAFFMFE);
		}
		if (ABJMHMEFHOE != DFPALOMGKIL.Player0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)ABJMHMEFHOE);
		}
		if (HJABIOJFKBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HJABIOJFKBB);
		}
		if (AJAPOFBNJAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AJAPOFBNJAH);
		}
		if (BHBKFELJLLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BHBKFELJLLA);
		}
		if (MIOMPABIHIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MIOMPABIHIM);
		}
		if (ENBHHDNEIGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(ENBHHDNEIGL);
		}
		if (HBPBOPCEJMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HBPBOPCEJMG);
		}
		if (PPIFDNIAEBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(PPIFDNIAEBE);
		}
		HJMMACCCEBO.WriteTo(ref PIDKCNDGKEF, LIBGAPIAJPP);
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
	public IHJACAHHLCL(IHJACAHHLCL FAGMGGJEEDO)
		: this()
	{
		AFDAKIJFIGB = FAGMGGJEEDO.AFDAKIJFIGB;
		AFHEJLGIDKB = FAGMGGJEEDO.AFHEJLGIDKB;
		IGCMOKMMDNP = FAGMGGJEEDO.IGCMOKMMDNP;
		NHGCKPDNCJI = FAGMGGJEEDO.NHGCKPDNCJI;
		OHAECJOCKGN = FAGMGGJEEDO.OHAECJOCKGN;
		NIIPEIJLOIN = FAGMGGJEEDO.NIIPEIJLOIN;
		MMMICBIKPFA = FAGMGGJEEDO.MMMICBIKPFA;
		AEFKIOEBHHA = FAGMGGJEEDO.AEFKIOEBHHA;
		NIKHDDFGBBJ = FAGMGGJEEDO.NIKHDDFGBBJ;
		HJMMACCCEBO = FAGMGGJEEDO.HJMMACCCEBO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHJACAHHLCL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JMMBCAFFMFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMMBCAFFMFE);
		}
		if (ABJMHMEFHOE != DFPALOMGKIL.Player0)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ABJMHMEFHOE);
		}
		if (HJABIOJFKBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJABIOJFKBB);
		}
		if (AJAPOFBNJAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJAPOFBNJAH);
		}
		if (BHBKFELJLLA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHBKFELJLLA);
		}
		if (HBPBOPCEJMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBPBOPCEJMG);
		}
		if (MIOMPABIHIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIOMPABIHIM);
		}
		if (PPIFDNIAEBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPIFDNIAEBE);
		}
		if (ENBHHDNEIGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ENBHHDNEIGL);
		}
		num += HJMMACCCEBO.CalculateSize(LIBGAPIAJPP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IHJACAHHLCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JMMBCAFFMFE != 0)
			{
				JMMBCAFFMFE = FAGMGGJEEDO.JMMBCAFFMFE;
			}
			if (FAGMGGJEEDO.ABJMHMEFHOE != DFPALOMGKIL.Player0)
			{
				ABJMHMEFHOE = FAGMGGJEEDO.ABJMHMEFHOE;
			}
			if (FAGMGGJEEDO.HJABIOJFKBB != 0)
			{
				HJABIOJFKBB = FAGMGGJEEDO.HJABIOJFKBB;
			}
			if (FAGMGGJEEDO.AJAPOFBNJAH != 0)
			{
				AJAPOFBNJAH = FAGMGGJEEDO.AJAPOFBNJAH;
			}
			if (FAGMGGJEEDO.BHBKFELJLLA != 0)
			{
				BHBKFELJLLA = FAGMGGJEEDO.BHBKFELJLLA;
			}
			if (FAGMGGJEEDO.HBPBOPCEJMG != 0)
			{
				HBPBOPCEJMG = FAGMGGJEEDO.HBPBOPCEJMG;
			}
			if (FAGMGGJEEDO.MIOMPABIHIM != 0)
			{
				MIOMPABIHIM = FAGMGGJEEDO.MIOMPABIHIM;
			}
			if (FAGMGGJEEDO.PPIFDNIAEBE != 0)
			{
				PPIFDNIAEBE = FAGMGGJEEDO.PPIFDNIAEBE;
			}
			if (FAGMGGJEEDO.ENBHHDNEIGL != 0)
			{
				ENBHHDNEIGL = FAGMGGJEEDO.ENBHHDNEIGL;
			}
			HJMMACCCEBO.Add(FAGMGGJEEDO.HJMMACCCEBO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IHJACAHHLCL Clone()
	{
		return new IHJACAHHLCL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
