using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JNLAKMPMCPG : IMessage<JNLAKMPMCPG>, IMessage, IEquatable<JNLAKMPMCPG>, IDeepCloneable<JNLAKMPMCPG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JNLAKMPMCPG> MMNJJHHIGGP = new MessageParser<JNLAKMPMCPG>(() => new JNLAKMPMCPG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AONOAIBODND = 1;

	private string HFIHPKENMCJ = "";

	public const int EGBJCDFMHGB = 2;

	private DKBLEJMPCPE PNILCIBEBOB;

	public const int OIOIAIJKDPD = 3;

	private uint PBIAOLFIJOP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JNLAKMPMCPG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(200);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string HDHMIKAJJJD
	{
		get
		{
			return HFIHPKENMCJ;
		}
		set
		{
			HFIHPKENMCJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DKBLEJMPCPE NHEALLGIAOD
	{
		get
		{
			return PNILCIBEBOB;
		}
		set
		{
			PNILCIBEBOB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JNLAKMPMCPG()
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
			case 10u:
				HDHMIKAJJJD = NJLELAOLJLP.ReadString();
				break;
			case 18u:
				if (PNILCIBEBOB == null)
				{
					NHEALLGIAOD = new DKBLEJMPCPE();
				}
				NJLELAOLJLP.ReadMessage(NHEALLGIAOD);
				break;
			case 24u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JNLAKMPMCPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HDHMIKAJJJD.Length != 0)
		{
			HDHMIKAJJJD = FAGMGGJEEDO.HDHMIKAJJJD;
		}
		if (FAGMGGJEEDO.PNILCIBEBOB != null)
		{
			if (PNILCIBEBOB == null)
			{
				NHEALLGIAOD = new DKBLEJMPCPE();
			}
			NHEALLGIAOD.MergeFrom(FAGMGGJEEDO.NHEALLGIAOD);
		}
		if (FAGMGGJEEDO.HFECNFHCGGM != 0)
		{
			HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNLAKMPMCPG Clone()
	{
		return new JNLAKMPMCPG(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29416u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HDHMIKAJJJD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteString(HDHMIKAJJJD);
		}
		if (PNILCIBEBOB != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NHEALLGIAOD);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JNLAKMPMCPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HDHMIKAJJJD != FAGMGGJEEDO.HDHMIKAJJJD)
		{
			return false;
		}
		if (!object.Equals(NHEALLGIAOD, FAGMGGJEEDO.NHEALLGIAOD))
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNLAKMPMCPG(JNLAKMPMCPG FAGMGGJEEDO)
		: this()
	{
		HFIHPKENMCJ = FAGMGGJEEDO.HFIHPKENMCJ;
		PNILCIBEBOB = ((FAGMGGJEEDO.PNILCIBEBOB != null) ? FAGMGGJEEDO.PNILCIBEBOB.Clone() : null);
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HDHMIKAJJJD.Length != 0)
		{
			num ^= HDHMIKAJJJD.GetHashCode();
		}
		if (PNILCIBEBOB != null)
		{
			num ^= NHEALLGIAOD.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNLAKMPMCPG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HDHMIKAJJJD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HDHMIKAJJJD);
		}
		if (PNILCIBEBOB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NHEALLGIAOD);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
