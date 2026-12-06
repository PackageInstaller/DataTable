using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ENGEJAPCHAN : IMessage<ENGEJAPCHAN>, IMessage, IEquatable<ENGEJAPCHAN>, IDeepCloneable<ENGEJAPCHAN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ENGEJAPCHAN> MMNJJHHIGGP = new MessageParser<ENGEJAPCHAN>(() => new ENGEJAPCHAN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DKHMFOKBFGB = 3;

	private KJJMGKGAOAK HNHNGEIHEND;

	public const int NNMLHABOPHF = 4;

	private uint EPOFHIFJKLP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ENGEJAPCHAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(52);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KJJMGKGAOAK ODCFGINCCNG
	{
		get
		{
			return HNHNGEIHEND;
		}
		set
		{
			HNHNGEIHEND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GGMMCNGHAFF
	{
		get
		{
			return EPOFHIFJKLP;
		}
		set
		{
			EPOFHIFJKLP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENGEJAPCHAN(ENGEJAPCHAN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HNHNGEIHEND = ((FAGMGGJEEDO.HNHNGEIHEND != null) ? FAGMGGJEEDO.HNHNGEIHEND.Clone() : null);
		EPOFHIFJKLP = FAGMGGJEEDO.EPOFHIFJKLP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HNHNGEIHEND != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ODCFGINCCNG);
		}
		if (GGMMCNGHAFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GGMMCNGHAFF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HNHNGEIHEND != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODCFGINCCNG);
		}
		if (GGMMCNGHAFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GGMMCNGHAFF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ENGEJAPCHAN FAGMGGJEEDO)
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
		if (!object.Equals(ODCFGINCCNG, FAGMGGJEEDO.ODCFGINCCNG))
		{
			return false;
		}
		if (GGMMCNGHAFF != FAGMGGJEEDO.GGMMCNGHAFF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENGEJAPCHAN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENGEJAPCHAN()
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
	public ENGEJAPCHAN Clone()
	{
		return new ENGEJAPCHAN(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11074u;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (HNHNGEIHEND == null)
				{
					ODCFGINCCNG = new KJJMGKGAOAK();
				}
				NJLELAOLJLP.ReadMessage(ODCFGINCCNG);
				break;
			case 32u:
				GGMMCNGHAFF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ENGEJAPCHAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HNHNGEIHEND != null)
		{
			if (HNHNGEIHEND == null)
			{
				ODCFGINCCNG = new KJJMGKGAOAK();
			}
			ODCFGINCCNG.MergeFrom(FAGMGGJEEDO.ODCFGINCCNG);
		}
		if (FAGMGGJEEDO.GGMMCNGHAFF != 0)
		{
			GGMMCNGHAFF = FAGMGGJEEDO.GGMMCNGHAFF;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HNHNGEIHEND != null)
		{
			num ^= ODCFGINCCNG.GetHashCode();
		}
		if (GGMMCNGHAFF != 0)
		{
			num ^= GGMMCNGHAFF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
