using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OOOEMMGBDKL : IMessage<OOOEMMGBDKL>, IMessage, IEquatable<OOOEMMGBDKL>, IDeepCloneable<OOOEMMGBDKL>, IBufferMessage
{
	private static readonly MessageParser<OOOEMMGBDKL> MMNJJHHIGGP = new MessageParser<OOOEMMGBDKL>(() => new OOOEMMGBDKL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NBNGCBNMBKF = 1;

	private bool OMFCGNANKMK;

	public const int NOOIJBIJHIA = 2;

	private static readonly MapField<uint, bool>.Codec LFGBFBNNKEP = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> JDAHOHCHFAF = new MapField<uint, bool>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OOOEMMGBDKL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(43);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HJBFPJDHBNK
	{
		get
		{
			return OMFCGNANKMK;
		}
		set
		{
			OMFCGNANKMK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> HLNALBCBBIP => JDAHOHCHFAF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OOOEMMGBDKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HJBFPJDHBNK)
			{
				HJBFPJDHBNK = FAGMGGJEEDO.HJBFPJDHBNK;
			}
			JDAHOHCHFAF.Add(FAGMGGJEEDO.JDAHOHCHFAF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HJBFPJDHBNK)
		{
			num += 2;
		}
		num += JDAHOHCHFAF.CalculateSize(LFGBFBNNKEP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OOOEMMGBDKL Clone()
	{
		return new OOOEMMGBDKL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OOOEMMGBDKL(OOOEMMGBDKL FAGMGGJEEDO)
		: this()
	{
		OMFCGNANKMK = FAGMGGJEEDO.OMFCGNANKMK;
		JDAHOHCHFAF = FAGMGGJEEDO.JDAHOHCHFAF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HJBFPJDHBNK)
		{
			num ^= HJBFPJDHBNK.GetHashCode();
		}
		num ^= HLNALBCBBIP.GetHashCode();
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
			case 8u:
				HJBFPJDHBNK = NJLELAOLJLP.ReadBool();
				break;
			case 18u:
				JDAHOHCHFAF.AddEntriesFrom(ref NJLELAOLJLP, LFGBFBNNKEP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HJBFPJDHBNK)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(HJBFPJDHBNK);
		}
		JDAHOHCHFAF.WriteTo(ref PIDKCNDGKEF, LFGBFBNNKEP);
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
	public OOOEMMGBDKL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OOOEMMGBDKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HJBFPJDHBNK != FAGMGGJEEDO.HJBFPJDHBNK)
		{
			return false;
		}
		if (!HLNALBCBBIP.Equals(FAGMGGJEEDO.HLNALBCBBIP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOOEMMGBDKL);
	}
}
