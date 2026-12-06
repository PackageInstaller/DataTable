using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BBPMNNEOFFF : IMessage<BBPMNNEOFFF>, IMessage, IEquatable<BBPMNNEOFFF>, IDeepCloneable<BBPMNNEOFFF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BBPMNNEOFFF> MMNJJHHIGGP = new MessageParser<BBPMNNEOFFF>(() => new BBPMNNEOFFF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CDMDIOLBCIF = 1;

	private static readonly FieldCodec<uint> HEGDLBPMENG = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> BHGCLFCOJDO = new RepeatedField<uint>();

	public const int IEDKFAIIGKH = 2;

	private bool LNJJPEFOBKE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BBPMNNEOFFF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(104);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DMPHBCMIKDG => BHGCLFCOJDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AEKKIFDNCHB
	{
		get
		{
			return LNJJPEFOBKE;
		}
		set
		{
			LNJJPEFOBKE = value;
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
	public void MergeFrom(BBPMNNEOFFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BHGCLFCOJDO.Add(FAGMGGJEEDO.BHGCLFCOJDO);
			if (FAGMGGJEEDO.AEKKIFDNCHB)
			{
				AEKKIFDNCHB = FAGMGGJEEDO.AEKKIFDNCHB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BBPMNNEOFFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BHGCLFCOJDO.Equals(FAGMGGJEEDO.BHGCLFCOJDO))
		{
			return false;
		}
		if (AEKKIFDNCHB != FAGMGGJEEDO.AEKKIFDNCHB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BBPMNNEOFFF(BBPMNNEOFFF FAGMGGJEEDO)
		: this()
	{
		BHGCLFCOJDO = FAGMGGJEEDO.BHGCLFCOJDO.Clone();
		LNJJPEFOBKE = FAGMGGJEEDO.LNJJPEFOBKE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				BHGCLFCOJDO.AddEntriesFrom(ref NJLELAOLJLP, HEGDLBPMENG);
				break;
			case 16u:
				AEKKIFDNCHB = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 26045u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BHGCLFCOJDO.WriteTo(ref PIDKCNDGKEF, HEGDLBPMENG);
		if (AEKKIFDNCHB)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(AEKKIFDNCHB);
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
		num ^= BHGCLFCOJDO.GetHashCode();
		if (AEKKIFDNCHB)
		{
			num ^= AEKKIFDNCHB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += BHGCLFCOJDO.CalculateSize(HEGDLBPMENG);
		if (AEKKIFDNCHB)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBPMNNEOFFF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BBPMNNEOFFF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BBPMNNEOFFF Clone()
	{
		return new BBPMNNEOFFF(this);
	}
}
