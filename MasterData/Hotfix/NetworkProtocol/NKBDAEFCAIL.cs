using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NKBDAEFCAIL : IMessage<NKBDAEFCAIL>, IMessage, IEquatable<NKBDAEFCAIL>, IDeepCloneable<NKBDAEFCAIL>, IBufferMessage
{
	private static readonly MessageParser<NKBDAEFCAIL> MMNJJHHIGGP = new MessageParser<NKBDAEFCAIL>(() => new NKBDAEFCAIL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PDIACCOECLD = 2;

	private GBFPBLJIDCP EKGCKLMOPGM;

	public const int FOMLPPPFODD = 3;

	private ByteString ALNABPEKICD = ByteString.Empty;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NKBDAEFCAIL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public GBFPBLJIDCP FJFJHNBDGDA
	{
		get
		{
			return EKGCKLMOPGM;
		}
		set
		{
			EKGCKLMOPGM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ByteString DABAJNOONEE
	{
		get
		{
			return ALNABPEKICD;
		}
		set
		{
			ALNABPEKICD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NKBDAEFCAIL FAGMGGJEEDO)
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
		if (!object.Equals(FJFJHNBDGDA, FAGMGGJEEDO.FJFJHNBDGDA))
		{
			return false;
		}
		if (DABAJNOONEE != FAGMGGJEEDO.DABAJNOONEE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKBDAEFCAIL Clone()
	{
		return new NKBDAEFCAIL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKBDAEFCAIL);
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
		if (EKGCKLMOPGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FJFJHNBDGDA);
		}
		if (DABAJNOONEE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteBytes(DABAJNOONEE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
			case 18u:
				if (EKGCKLMOPGM == null)
				{
					FJFJHNBDGDA = new GBFPBLJIDCP();
				}
				NJLELAOLJLP.ReadMessage(FJFJHNBDGDA);
				break;
			case 26u:
				DABAJNOONEE = NJLELAOLJLP.ReadBytes();
				break;
			}
		}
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
		if (EKGCKLMOPGM != null)
		{
			num ^= FJFJHNBDGDA.GetHashCode();
		}
		if (DABAJNOONEE.Length != 0)
		{
			num ^= DABAJNOONEE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKBDAEFCAIL(NKBDAEFCAIL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EKGCKLMOPGM = ((FAGMGGJEEDO.EKGCKLMOPGM != null) ? FAGMGGJEEDO.EKGCKLMOPGM.Clone() : null);
		ALNABPEKICD = FAGMGGJEEDO.ALNABPEKICD;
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EKGCKLMOPGM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FJFJHNBDGDA);
		}
		if (DABAJNOONEE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(DABAJNOONEE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKBDAEFCAIL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NKBDAEFCAIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EKGCKLMOPGM != null)
		{
			if (EKGCKLMOPGM == null)
			{
				FJFJHNBDGDA = new GBFPBLJIDCP();
			}
			FJFJHNBDGDA.MergeFrom(FAGMGGJEEDO.FJFJHNBDGDA);
		}
		if (FAGMGGJEEDO.DABAJNOONEE.Length != 0)
		{
			DABAJNOONEE = FAGMGGJEEDO.DABAJNOONEE;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
