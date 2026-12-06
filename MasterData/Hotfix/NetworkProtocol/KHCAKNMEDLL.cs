using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KHCAKNMEDLL : IMessage<KHCAKNMEDLL>, IMessage, IEquatable<KHCAKNMEDLL>, IDeepCloneable<KHCAKNMEDLL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KHCAKNMEDLL> MMNJJHHIGGP = new MessageParser<KHCAKNMEDLL>(() => new KHCAKNMEDLL());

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

	public const int PNOFBLHLOIM = 10;

	private JKOOCLMHKOP ENGLNJNNAOJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KHCAKNMEDLL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(4);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (OFCHBADIANN != JKOOCLMHKOP.StatusNormal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KHCAKNMEDLL FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.OFCHBADIANN != JKOOCLMHKOP.StatusNormal)
		{
			OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KHCAKNMEDLL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (OFCHBADIANN != JKOOCLMHKOP.StatusNormal)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (OFCHBADIANN != JKOOCLMHKOP.StatusNormal)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KHCAKNMEDLL()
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
	public KHCAKNMEDLL Clone()
	{
		return new KHCAKNMEDLL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KHCAKNMEDLL FAGMGGJEEDO)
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
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KHCAKNMEDLL(KHCAKNMEDLL FAGMGGJEEDO)
		: this()
	{
		CEKLNLFLDNM = ((FAGMGGJEEDO.CEKLNLFLDNM != null) ? FAGMGGJEEDO.CEKLNLFLDNM.Clone() : null);
		DOILJFCAMDH = FAGMGGJEEDO.DOILJFCAMDH;
		LBDOBJNNCDE = FAGMGGJEEDO.LBDOBJNNCDE.Clone();
		POKGDAAMLNP = FAGMGGJEEDO.POKGDAAMLNP;
		JOCGFKDLEFK = FAGMGGJEEDO.JOCGFKDLEFK;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 10100u;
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
			case 80u:
				OFCHBADIANN = (JKOOCLMHKOP)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}
}
