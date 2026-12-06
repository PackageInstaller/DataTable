using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NHGLMLOFDCJ : IMessage<NHGLMLOFDCJ>, IMessage, IEquatable<NHGLMLOFDCJ>, IDeepCloneable<NHGLMLOFDCJ>, IBufferMessage
{
	private static readonly MessageParser<NHGLMLOFDCJ> MMNJJHHIGGP = new MessageParser<NHGLMLOFDCJ>(() => new NHGLMLOFDCJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int FDLPGOJOFNC = 2;

	private uint DFDGAGIFKFE;

	public const int MKDBBFBKMLA = 3;

	private string LODNDGIBNNL = "";

	public const int CJKNAADOOHC = 4;

	private uint MEOKILPIJBK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NHGLMLOFDCJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(158);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public uint GGPGJNPHPHA
	{
		get
		{
			return DFDGAGIFKFE;
		}
		set
		{
			DFDGAGIFKFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OPMMOJMJLLO
	{
		get
		{
			return LODNDGIBNNL;
		}
		set
		{
			LODNDGIBNNL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ACIBPBNJPFD
	{
		get
		{
			return MEOKILPIJBK;
		}
		set
		{
			MEOKILPIJBK = value;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NHGLMLOFDCJ(NHGLMLOFDCJ FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		DFDGAGIFKFE = FAGMGGJEEDO.DFDGAGIFKFE;
		LODNDGIBNNL = FAGMGGJEEDO.LODNDGIBNNL;
		MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GGPGJNPHPHA = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				OPMMOJMJLLO = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (GGPGJNPHPHA != 0)
		{
			num ^= GGPGJNPHPHA.GetHashCode();
		}
		if (OPMMOJMJLLO.Length != 0)
		{
			num ^= OPMMOJMJLLO.GetHashCode();
		}
		if (ACIBPBNJPFD != 0)
		{
			num ^= ACIBPBNJPFD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NHGLMLOFDCJ Clone()
	{
		return new NHGLMLOFDCJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (GGPGJNPHPHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GGPGJNPHPHA);
		}
		if (OPMMOJMJLLO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OPMMOJMJLLO);
		}
		if (ACIBPBNJPFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NHGLMLOFDCJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NHGLMLOFDCJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.GGPGJNPHPHA != 0)
			{
				GGPGJNPHPHA = FAGMGGJEEDO.GGPGJNPHPHA;
			}
			if (FAGMGGJEEDO.OPMMOJMJLLO.Length != 0)
			{
				OPMMOJMJLLO = FAGMGGJEEDO.OPMMOJMJLLO;
			}
			if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
			{
				ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NHGLMLOFDCJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (GGPGJNPHPHA != FAGMGGJEEDO.GGPGJNPHPHA)
		{
			return false;
		}
		if (OPMMOJMJLLO != FAGMGGJEEDO.OPMMOJMJLLO)
		{
			return false;
		}
		if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (GGPGJNPHPHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GGPGJNPHPHA);
		}
		if (OPMMOJMJLLO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OPMMOJMJLLO);
		}
		if (ACIBPBNJPFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NHGLMLOFDCJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
