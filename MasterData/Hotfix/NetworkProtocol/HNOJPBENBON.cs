using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HNOJPBENBON : IMessage<HNOJPBENBON>, IMessage, IEquatable<HNOJPBENBON>, IDeepCloneable<HNOJPBENBON>, IBufferMessage
{
	private static readonly MessageParser<HNOJPBENBON> MMNJJHHIGGP = new MessageParser<HNOJPBENBON>(() => new HNOJPBENBON());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LONOFMEPOLN = 1;

	private bool FBCFNPIHPMF;

	public const int FKBFMAPABGA = 2;

	private bool EPHBGANJPCC;

	public const int LDPLGEAFPLL = 3;

	private ulong PJKFPOBODCF;

	public const int MCCGABCJMJH = 4;

	private string GLMLGJOPHCH = "";

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HNOJPBENBON> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(116);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GJKJMMODDDK
	{
		get
		{
			return FBCFNPIHPMF;
		}
		set
		{
			FBCFNPIHPMF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DHBANFFIFMM
	{
		get
		{
			return EPHBGANJPCC;
		}
		set
		{
			EPHBGANJPCC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IPIIGHNIFKG
	{
		get
		{
			return PJKFPOBODCF;
		}
		set
		{
			PJKFPOBODCF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ODEDCMAAGCE
	{
		get
		{
			return GLMLGJOPHCH;
		}
		set
		{
			GLMLGJOPHCH = ProtoPreconditions.CheckNotNull(value, "value");
		}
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
				GJKJMMODDDK = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				DHBANFFIFMM = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				IPIIGHNIFKG = NJLELAOLJLP.ReadUInt64();
				break;
			case 34u:
				ODEDCMAAGCE = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GJKJMMODDDK)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(GJKJMMODDDK);
		}
		if (DHBANFFIFMM)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(DHBANFFIFMM);
		}
		if (IPIIGHNIFKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(IPIIGHNIFKG);
		}
		if (ODEDCMAAGCE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(ODEDCMAAGCE);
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
		if (GJKJMMODDDK)
		{
			num ^= GJKJMMODDDK.GetHashCode();
		}
		if (DHBANFFIFMM)
		{
			num ^= DHBANFFIFMM.GetHashCode();
		}
		if (IPIIGHNIFKG != 0L)
		{
			num ^= IPIIGHNIFKG.GetHashCode();
		}
		if (ODEDCMAAGCE.Length != 0)
		{
			num ^= ODEDCMAAGCE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNOJPBENBON()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HNOJPBENBON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GJKJMMODDDK != FAGMGGJEEDO.GJKJMMODDDK)
		{
			return false;
		}
		if (DHBANFFIFMM != FAGMGGJEEDO.DHBANFFIFMM)
		{
			return false;
		}
		if (IPIIGHNIFKG != FAGMGGJEEDO.IPIIGHNIFKG)
		{
			return false;
		}
		if (ODEDCMAAGCE != FAGMGGJEEDO.ODEDCMAAGCE)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNOJPBENBON Clone()
	{
		return new HNOJPBENBON(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HNOJPBENBON);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HNOJPBENBON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GJKJMMODDDK)
			{
				GJKJMMODDDK = FAGMGGJEEDO.GJKJMMODDDK;
			}
			if (FAGMGGJEEDO.DHBANFFIFMM)
			{
				DHBANFFIFMM = FAGMGGJEEDO.DHBANFFIFMM;
			}
			if (FAGMGGJEEDO.IPIIGHNIFKG != 0L)
			{
				IPIIGHNIFKG = FAGMGGJEEDO.IPIIGHNIFKG;
			}
			if (FAGMGGJEEDO.ODEDCMAAGCE.Length != 0)
			{
				ODEDCMAAGCE = FAGMGGJEEDO.ODEDCMAAGCE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GJKJMMODDDK)
		{
			num += 2;
		}
		if (DHBANFFIFMM)
		{
			num += 2;
		}
		if (IPIIGHNIFKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IPIIGHNIFKG);
		}
		if (ODEDCMAAGCE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ODEDCMAAGCE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNOJPBENBON(HNOJPBENBON FAGMGGJEEDO)
		: this()
	{
		FBCFNPIHPMF = FAGMGGJEEDO.FBCFNPIHPMF;
		EPHBGANJPCC = FAGMGGJEEDO.EPHBGANJPCC;
		PJKFPOBODCF = FAGMGGJEEDO.PJKFPOBODCF;
		GLMLGJOPHCH = FAGMGGJEEDO.GLMLGJOPHCH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
