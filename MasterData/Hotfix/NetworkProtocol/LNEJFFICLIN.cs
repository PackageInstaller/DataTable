using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LNEJFFICLIN : IMessage<LNEJFFICLIN>, IMessage, IEquatable<LNEJFFICLIN>, IDeepCloneable<LNEJFFICLIN>, IBufferMessage
{
	private static readonly MessageParser<LNEJFFICLIN> MMNJJHHIGGP = new MessageParser<LNEJFFICLIN>(() => new LNEJFFICLIN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MDEICFNKHCG = 1;

	private FAILNODHCDM EILHJAMMFBF;

	public const int OOHHPNGMAJH = 2;

	private string EKCPKCLHPOP = "";

	public const int CGFJNLJOGLE = 3;

	private DFPALOMGKIL AFHEJLGIDKB;

	public const int CILIMEJFIJD = 4;

	private uint GLIELKLMPMO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LNEJFFICLIN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(35);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public FAILNODHCDM PKKMIJGHMLA
	{
		get
		{
			return EILHJAMMFBF;
		}
		set
		{
			EILHJAMMFBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string OCNCJAOJOKJ
	{
		get
		{
			return EKCPKCLHPOP;
		}
		set
		{
			EKCPKCLHPOP = ProtoPreconditions.CheckNotNull(value, "value");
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EJINJNLEOFD
	{
		get
		{
			return GLIELKLMPMO;
		}
		set
		{
			GLIELKLMPMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LNEJFFICLIN(LNEJFFICLIN FAGMGGJEEDO)
		: this()
	{
		EILHJAMMFBF = ((FAGMGGJEEDO.EILHJAMMFBF != null) ? FAGMGGJEEDO.EILHJAMMFBF.Clone() : null);
		EKCPKCLHPOP = FAGMGGJEEDO.EKCPKCLHPOP;
		AFHEJLGIDKB = FAGMGGJEEDO.AFHEJLGIDKB;
		GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EILHJAMMFBF != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(PKKMIJGHMLA);
		}
		if (OCNCJAOJOKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OCNCJAOJOKJ);
		}
		if (ABJMHMEFHOE != DFPALOMGKIL.Player0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)ABJMHMEFHOE);
		}
		if (EJINJNLEOFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EJINJNLEOFD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LNEJFFICLIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EILHJAMMFBF != null)
		{
			if (EILHJAMMFBF == null)
			{
				PKKMIJGHMLA = new FAILNODHCDM();
			}
			PKKMIJGHMLA.MergeFrom(FAGMGGJEEDO.PKKMIJGHMLA);
		}
		if (FAGMGGJEEDO.OCNCJAOJOKJ.Length != 0)
		{
			OCNCJAOJOKJ = FAGMGGJEEDO.OCNCJAOJOKJ;
		}
		if (FAGMGGJEEDO.ABJMHMEFHOE != DFPALOMGKIL.Player0)
		{
			ABJMHMEFHOE = FAGMGGJEEDO.ABJMHMEFHOE;
		}
		if (FAGMGGJEEDO.EJINJNLEOFD != 0)
		{
			EJINJNLEOFD = FAGMGGJEEDO.EJINJNLEOFD;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LNEJFFICLIN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EILHJAMMFBF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PKKMIJGHMLA);
		}
		if (OCNCJAOJOKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OCNCJAOJOKJ);
		}
		if (ABJMHMEFHOE != DFPALOMGKIL.Player0)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ABJMHMEFHOE);
		}
		if (EJINJNLEOFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJINJNLEOFD);
		}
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
		if (EILHJAMMFBF != null)
		{
			num ^= PKKMIJGHMLA.GetHashCode();
		}
		if (OCNCJAOJOKJ.Length != 0)
		{
			num ^= OCNCJAOJOKJ.GetHashCode();
		}
		if (ABJMHMEFHOE != DFPALOMGKIL.Player0)
		{
			num ^= ABJMHMEFHOE.GetHashCode();
		}
		if (EJINJNLEOFD != 0)
		{
			num ^= EJINJNLEOFD.GetHashCode();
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
				if (EILHJAMMFBF == null)
				{
					PKKMIJGHMLA = new FAILNODHCDM();
				}
				NJLELAOLJLP.ReadMessage(PKKMIJGHMLA);
				break;
			case 18u:
				OCNCJAOJOKJ = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				ABJMHMEFHOE = (DFPALOMGKIL)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				EJINJNLEOFD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNEJFFICLIN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LNEJFFICLIN Clone()
	{
		return new LNEJFFICLIN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LNEJFFICLIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(PKKMIJGHMLA, FAGMGGJEEDO.PKKMIJGHMLA))
		{
			return false;
		}
		if (OCNCJAOJOKJ != FAGMGGJEEDO.OCNCJAOJOKJ)
		{
			return false;
		}
		if (ABJMHMEFHOE != FAGMGGJEEDO.ABJMHMEFHOE)
		{
			return false;
		}
		if (EJINJNLEOFD != FAGMGGJEEDO.EJINJNLEOFD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
