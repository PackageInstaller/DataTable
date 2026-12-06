using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GKNNEFKLFNH : IMessage<GKNNEFKLFNH>, IMessage, IEquatable<GKNNEFKLFNH>, IDeepCloneable<GKNNEFKLFNH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GKNNEFKLFNH> MMNJJHHIGGP = new MessageParser<GKNNEFKLFNH>(() => new GKNNEFKLFNH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MONDHPCNJKI = 1;

	private FAKAOGGEFPN CEKLNLFLDNM;

	public const int DFINIKHKKKD = 2;

	private uint DOILJFCAMDH;

	public const int GJGOFNDKCHI = 3;

	private static readonly FieldCodec<int> DCDCJOEAHDA = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> LBDOBJNNCDE = new RepeatedField<int>();

	public const int IGHLKLELNBE = 4;

	private string POKGDAAMLNP = "";

	public const int JCNCJLELFME = 5;

	private string JOCGFKDLEFK = "";

	public const int KFEONNJHLDG = 6;

	private string LCFDAHFCJDB = "";

	public const int PNOFBLHLOIM = 10;

	private JKOOCLMHKOP ENGLNJNNAOJ;

	public const int LHKDCEBPFJD = 11;

	private DNDFEJLBELI.FCHPLCNBJOF.LBPFELOJJLB GMDMONANDJD;

	public const int INNNLMECDEG = 13;

	private int EKPPBFKCGOG;

	public const int NFALJBDPAND = 14;

	private bool NNIEBAFACGL;

	public const int MEPLHNJLMAG = 15;

	private string IOJJGFPJAGK = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GKNNEFKLFNH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FAKAOGGEFPN ELNACDAMPEL
	{
		get
		{
			return CEKLNLFLDNM;
		}
		set
		{
			CEKLNLFLDNM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HFDFKENINKJ
	{
		get
		{
			return DOILJFCAMDH;
		}
		set
		{
			DOILJFCAMDH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> HJLBDFBMDAO => LBDOBJNNCDE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string ONDKLJMGODB
	{
		get
		{
			return POKGDAAMLNP;
		}
		set
		{
			POKGDAAMLNP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string LHEKDPHIAEG
	{
		get
		{
			return JOCGFKDLEFK;
		}
		set
		{
			JOCGFKDLEFK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string GPBDDANBGCC
	{
		get
		{
			return LCFDAHFCJDB;
		}
		set
		{
			LCFDAHFCJDB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JKOOCLMHKOP OFCHBADIANN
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
	public DNDFEJLBELI.FCHPLCNBJOF.LBPFELOJJLB AKCIFLDPCAE
	{
		get
		{
			return GMDMONANDJD;
		}
		set
		{
			GMDMONANDJD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PHGOLNHHDLJ
	{
		get
		{
			return EKPPBFKCGOG;
		}
		set
		{
			EKPPBFKCGOG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool EOHIOFAPALD
	{
		get
		{
			return NNIEBAFACGL;
		}
		set
		{
			NNIEBAFACGL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string IONIHECOKAH
	{
		get
		{
			return IOJJGFPJAGK;
		}
		set
		{
			IOJJGFPJAGK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKNNEFKLFNH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GKNNEFKLFNH Clone()
	{
		return new GKNNEFKLFNH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GKNNEFKLFNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ELNACDAMPEL, FAGMGGJEEDO.ELNACDAMPEL))
		{
			return false;
		}
		if (HFDFKENINKJ != FAGMGGJEEDO.HFDFKENINKJ)
		{
			return false;
		}
		if (!LBDOBJNNCDE.Equals(FAGMGGJEEDO.LBDOBJNNCDE))
		{
			return false;
		}
		if (ONDKLJMGODB != FAGMGGJEEDO.ONDKLJMGODB)
		{
			return false;
		}
		if (LHEKDPHIAEG != FAGMGGJEEDO.LHEKDPHIAEG)
		{
			return false;
		}
		if (GPBDDANBGCC != FAGMGGJEEDO.GPBDDANBGCC)
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (AKCIFLDPCAE != FAGMGGJEEDO.AKCIFLDPCAE)
		{
			return false;
		}
		if (PHGOLNHHDLJ != FAGMGGJEEDO.PHGOLNHHDLJ)
		{
			return false;
		}
		if (EOHIOFAPALD != FAGMGGJEEDO.EOHIOFAPALD)
		{
			return false;
		}
		if (IONIHECOKAH != FAGMGGJEEDO.IONIHECOKAH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GKNNEFKLFNH(GKNNEFKLFNH FAGMGGJEEDO)
		: this()
	{
		CEKLNLFLDNM = ((FAGMGGJEEDO.CEKLNLFLDNM != null) ? FAGMGGJEEDO.CEKLNLFLDNM.Clone() : null);
		DOILJFCAMDH = FAGMGGJEEDO.DOILJFCAMDH;
		LBDOBJNNCDE = FAGMGGJEEDO.LBDOBJNNCDE.Clone();
		POKGDAAMLNP = FAGMGGJEEDO.POKGDAAMLNP;
		JOCGFKDLEFK = FAGMGGJEEDO.JOCGFKDLEFK;
		LCFDAHFCJDB = FAGMGGJEEDO.LCFDAHFCJDB;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		GMDMONANDJD = FAGMGGJEEDO.GMDMONANDJD;
		EKPPBFKCGOG = FAGMGGJEEDO.EKPPBFKCGOG;
		NNIEBAFACGL = FAGMGGJEEDO.NNIEBAFACGL;
		IOJJGFPJAGK = FAGMGGJEEDO.IOJJGFPJAGK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 10002u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GKNNEFKLFNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CEKLNLFLDNM != null)
		{
			if (CEKLNLFLDNM == null)
			{
				ELNACDAMPEL = new FAKAOGGEFPN();
			}
			ELNACDAMPEL.MergeFrom(FAGMGGJEEDO.ELNACDAMPEL);
		}
		if (FAGMGGJEEDO.HFDFKENINKJ != 0)
		{
			HFDFKENINKJ = FAGMGGJEEDO.HFDFKENINKJ;
		}
		LBDOBJNNCDE.Add(FAGMGGJEEDO.LBDOBJNNCDE);
		if (FAGMGGJEEDO.ONDKLJMGODB.Length != 0)
		{
			ONDKLJMGODB = FAGMGGJEEDO.ONDKLJMGODB;
		}
		if (FAGMGGJEEDO.LHEKDPHIAEG.Length != 0)
		{
			LHEKDPHIAEG = FAGMGGJEEDO.LHEKDPHIAEG;
		}
		if (FAGMGGJEEDO.GPBDDANBGCC.Length != 0)
		{
			GPBDDANBGCC = FAGMGGJEEDO.GPBDDANBGCC;
		}
		if (FAGMGGJEEDO.OFCHBADIANN != JKOOCLMHKOP.StatusNormal)
		{
			OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
		}
		if (FAGMGGJEEDO.AKCIFLDPCAE != DNDFEJLBELI.FCHPLCNBJOF.LBPFELOJJLB.Normal)
		{
			AKCIFLDPCAE = FAGMGGJEEDO.AKCIFLDPCAE;
		}
		if (FAGMGGJEEDO.PHGOLNHHDLJ != 0)
		{
			PHGOLNHHDLJ = FAGMGGJEEDO.PHGOLNHHDLJ;
		}
		if (FAGMGGJEEDO.EOHIOFAPALD)
		{
			EOHIOFAPALD = FAGMGGJEEDO.EOHIOFAPALD;
		}
		if (FAGMGGJEEDO.IONIHECOKAH.Length != 0)
		{
			IONIHECOKAH = FAGMGGJEEDO.IONIHECOKAH;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (CEKLNLFLDNM == null)
				{
					ELNACDAMPEL = new FAKAOGGEFPN();
				}
				NJLELAOLJLP.ReadMessage(ELNACDAMPEL);
				break;
			case 16u:
				HFDFKENINKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				LBDOBJNNCDE.AddEntriesFrom(ref NJLELAOLJLP, DCDCJOEAHDA);
				break;
			case 34u:
				ONDKLJMGODB = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				LHEKDPHIAEG = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				GPBDDANBGCC = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				OFCHBADIANN = (JKOOCLMHKOP)NJLELAOLJLP.ReadEnum();
				break;
			case 88u:
				AKCIFLDPCAE = (DNDFEJLBELI.FCHPLCNBJOF.LBPFELOJJLB)NJLELAOLJLP.ReadEnum();
				break;
			case 104u:
				PHGOLNHHDLJ = NJLELAOLJLP.ReadInt32();
				break;
			case 112u:
				EOHIOFAPALD = NJLELAOLJLP.ReadBool();
				break;
			case 122u:
				IONIHECOKAH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CEKLNLFLDNM != null)
		{
			num ^= ELNACDAMPEL.GetHashCode();
		}
		if (HFDFKENINKJ != 0)
		{
			num ^= HFDFKENINKJ.GetHashCode();
		}
		num ^= LBDOBJNNCDE.GetHashCode();
		if (ONDKLJMGODB.Length != 0)
		{
			num ^= ONDKLJMGODB.GetHashCode();
		}
		if (LHEKDPHIAEG.Length != 0)
		{
			num ^= LHEKDPHIAEG.GetHashCode();
		}
		if (GPBDDANBGCC.Length != 0)
		{
			num ^= GPBDDANBGCC.GetHashCode();
		}
		if (OFCHBADIANN != JKOOCLMHKOP.StatusNormal)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (AKCIFLDPCAE != DNDFEJLBELI.FCHPLCNBJOF.LBPFELOJJLB.Normal)
		{
			num ^= AKCIFLDPCAE.GetHashCode();
		}
		if (PHGOLNHHDLJ != 0)
		{
			num ^= PHGOLNHHDLJ.GetHashCode();
		}
		if (EOHIOFAPALD)
		{
			num ^= EOHIOFAPALD.GetHashCode();
		}
		if (IONIHECOKAH.Length != 0)
		{
			num ^= IONIHECOKAH.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CEKLNLFLDNM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ELNACDAMPEL);
		}
		if (HFDFKENINKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFDFKENINKJ);
		}
		num += LBDOBJNNCDE.CalculateSize(DCDCJOEAHDA);
		if (ONDKLJMGODB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ONDKLJMGODB);
		}
		if (LHEKDPHIAEG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LHEKDPHIAEG);
		}
		if (GPBDDANBGCC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPBDDANBGCC);
		}
		if (OFCHBADIANN != JKOOCLMHKOP.StatusNormal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (AKCIFLDPCAE != DNDFEJLBELI.FCHPLCNBJOF.LBPFELOJJLB.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AKCIFLDPCAE);
		}
		if (PHGOLNHHDLJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PHGOLNHHDLJ);
		}
		if (EOHIOFAPALD)
		{
			num += 2;
		}
		if (IONIHECOKAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IONIHECOKAH);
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
	public GKNNEFKLFNH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CEKLNLFLDNM != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ELNACDAMPEL);
		}
		if (HFDFKENINKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HFDFKENINKJ);
		}
		LBDOBJNNCDE.WriteTo(ref PIDKCNDGKEF, DCDCJOEAHDA);
		if (ONDKLJMGODB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(ONDKLJMGODB);
		}
		if (LHEKDPHIAEG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(LHEKDPHIAEG);
		}
		if (GPBDDANBGCC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GPBDDANBGCC);
		}
		if (OFCHBADIANN != JKOOCLMHKOP.StatusNormal)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (AKCIFLDPCAE != DNDFEJLBELI.FCHPLCNBJOF.LBPFELOJJLB.Normal)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteEnum((int)AKCIFLDPCAE);
		}
		if (PHGOLNHHDLJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt32(PHGOLNHHDLJ);
		}
		if (EOHIOFAPALD)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteBool(EOHIOFAPALD);
		}
		if (IONIHECOKAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(IONIHECOKAH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
