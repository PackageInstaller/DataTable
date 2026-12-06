using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LEDCBKLDDIH : IMessage<LEDCBKLDDIH>, IMessage, IEquatable<LEDCBKLDDIH>, IDeepCloneable<LEDCBKLDDIH>, IBufferMessage
{
	private static readonly MessageParser<LEDCBKLDDIH> MMNJJHHIGGP = new MessageParser<LEDCBKLDDIH>(() => new LEDCBKLDDIH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NLEHMEMEBFN = 1;

	private string LHFBJBKEPAC = "";

	public const int NIBEOBKPBGD = 2;

	private string HNEDMLFOAMA = "";

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LEDCBKLDDIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string HOMCHPLMBEI
	{
		get
		{
			return LHFBJBKEPAC;
		}
		set
		{
			LHFBJBKEPAC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string FJCEPFNBMHJ
	{
		get
		{
			return HNEDMLFOAMA;
		}
		set
		{
			HNEDMLFOAMA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LEDCBKLDDIH(LEDCBKLDDIH FAGMGGJEEDO)
		: this()
	{
		LHFBJBKEPAC = FAGMGGJEEDO.LHFBJBKEPAC;
		HNEDMLFOAMA = FAGMGGJEEDO.HNEDMLFOAMA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HOMCHPLMBEI.Length != 0)
		{
			num ^= HOMCHPLMBEI.GetHashCode();
		}
		if (FJCEPFNBMHJ.Length != 0)
		{
			num ^= FJCEPFNBMHJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HOMCHPLMBEI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteString(HOMCHPLMBEI);
		}
		if (FJCEPFNBMHJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(FJCEPFNBMHJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HOMCHPLMBEI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HOMCHPLMBEI);
		}
		if (FJCEPFNBMHJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FJCEPFNBMHJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LEDCBKLDDIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HOMCHPLMBEI != FAGMGGJEEDO.HOMCHPLMBEI)
		{
			return false;
		}
		if (FJCEPFNBMHJ != FAGMGGJEEDO.FJCEPFNBMHJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LEDCBKLDDIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HOMCHPLMBEI.Length != 0)
			{
				HOMCHPLMBEI = FAGMGGJEEDO.HOMCHPLMBEI;
			}
			if (FAGMGGJEEDO.FJCEPFNBMHJ.Length != 0)
			{
				FJCEPFNBMHJ = FAGMGGJEEDO.FJCEPFNBMHJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				HOMCHPLMBEI = NJLELAOLJLP.ReadString();
				break;
			case 18u:
				FJCEPFNBMHJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEDCBKLDDIH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LEDCBKLDDIH Clone()
	{
		return new LEDCBKLDDIH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LEDCBKLDDIH()
	{
	}
}
