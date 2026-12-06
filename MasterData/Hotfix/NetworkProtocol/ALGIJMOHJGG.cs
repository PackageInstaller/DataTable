using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ALGIJMOHJGG : IMessage<ALGIJMOHJGG>, IMessage, IEquatable<ALGIJMOHJGG>, IDeepCloneable<ALGIJMOHJGG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ALGIJMOHJGG> MMNJJHHIGGP = new MessageParser<ALGIJMOHJGG>(() => new ALGIJMOHJGG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IJPJPAMDJNE = 2;

	private uint BCKPJAIENMK;

	public const int NCPNFIPGNKH = 3;

	private uint GBOPPIAIPMP;

	public const int GMIJBHMMJPH = 4;

	private uint JCBGFDPAJJD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ALGIJMOHJGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(61);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AGOJPOMBPDK
	{
		get
		{
			return BCKPJAIENMK;
		}
		set
		{
			BCKPJAIENMK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JBIKOJNGKIP
	{
		get
		{
			return GBOPPIAIPMP;
		}
		set
		{
			GBOPPIAIPMP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DLNMMODBIIJ
	{
		get
		{
			return JCBGFDPAJJD;
		}
		set
		{
			JCBGFDPAJJD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ALGIJMOHJGG(ALGIJMOHJGG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BCKPJAIENMK = FAGMGGJEEDO.BCKPJAIENMK;
		GBOPPIAIPMP = FAGMGGJEEDO.GBOPPIAIPMP;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ALGIJMOHJGG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AGOJPOMBPDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JBIKOJNGKIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11219u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ALGIJMOHJGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AGOJPOMBPDK != 0)
			{
				AGOJPOMBPDK = FAGMGGJEEDO.AGOJPOMBPDK;
			}
			if (FAGMGGJEEDO.JBIKOJNGKIP != 0)
			{
				JBIKOJNGKIP = FAGMGGJEEDO.JBIKOJNGKIP;
			}
			if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
			{
				DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AGOJPOMBPDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AGOJPOMBPDK);
		}
		if (JBIKOJNGKIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBIKOJNGKIP);
		}
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AGOJPOMBPDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AGOJPOMBPDK);
		}
		if (JBIKOJNGKIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JBIKOJNGKIP);
		}
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AGOJPOMBPDK != 0)
		{
			num ^= AGOJPOMBPDK.GetHashCode();
		}
		if (JBIKOJNGKIP != 0)
		{
			num ^= JBIKOJNGKIP.GetHashCode();
		}
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ALGIJMOHJGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (AGOJPOMBPDK != FAGMGGJEEDO.AGOJPOMBPDK)
		{
			return false;
		}
		if (JBIKOJNGKIP != FAGMGGJEEDO.JBIKOJNGKIP)
		{
			return false;
		}
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALGIJMOHJGG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ALGIJMOHJGG Clone()
	{
		return new ALGIJMOHJGG(this);
	}
}
