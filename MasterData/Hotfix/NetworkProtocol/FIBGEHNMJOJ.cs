using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FIBGEHNMJOJ : IMessage<FIBGEHNMJOJ>, IMessage, IEquatable<FIBGEHNMJOJ>, IDeepCloneable<FIBGEHNMJOJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FIBGEHNMJOJ> MMNJJHHIGGP = new MessageParser<FIBGEHNMJOJ>(() => new FIBGEHNMJOJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int INEECKLDLGF = 1;

	private static readonly MapField<uint, MNMMEGENCKD>.Codec MDAKKLGGFJA = new MapField<uint, MNMMEGENCKD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, MNMMEGENCKD.IDHIIDONIOL), 10u);

	private readonly MapField<uint, MNMMEGENCKD> CJDKAFBBDGN = new MapField<uint, MNMMEGENCKD>();

	public const int AJEFNBDCFNE = 2;

	private static readonly MapField<uint, bool>.Codec BDCAFDBOOBK = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> INAHLPPEHFN = new MapField<uint, bool>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FIBGEHNMJOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(86);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, MNMMEGENCKD> CJNPFFCEGKI => CJDKAFBBDGN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> PEKEDPBALCE => INAHLPPEHFN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FIBGEHNMJOJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FIBGEHNMJOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CJDKAFBBDGN.Add(FAGMGGJEEDO.CJDKAFBBDGN);
			INAHLPPEHFN.Add(FAGMGGJEEDO.INAHLPPEHFN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				CJDKAFBBDGN.AddEntriesFrom(ref NJLELAOLJLP, MDAKKLGGFJA);
				break;
			case 18u:
				INAHLPPEHFN.AddEntriesFrom(ref NJLELAOLJLP, BDCAFDBOOBK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FIBGEHNMJOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CJNPFFCEGKI.Equals(FAGMGGJEEDO.CJNPFFCEGKI))
		{
			return false;
		}
		if (!PEKEDPBALCE.Equals(FAGMGGJEEDO.PEKEDPBALCE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CJDKAFBBDGN.CalculateSize(MDAKKLGGFJA);
		num += INAHLPPEHFN.CalculateSize(BDCAFDBOOBK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FIBGEHNMJOJ(FIBGEHNMJOJ FAGMGGJEEDO)
		: this()
	{
		CJDKAFBBDGN = FAGMGGJEEDO.CJDKAFBBDGN.Clone();
		INAHLPPEHFN = FAGMGGJEEDO.INAHLPPEHFN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CJNPFFCEGKI.GetHashCode();
		num ^= PEKEDPBALCE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FIBGEHNMJOJ);
	}

	public uint KGGCAEPMFHB()
	{
		return 12197u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CJDKAFBBDGN.WriteTo(ref PIDKCNDGKEF, MDAKKLGGFJA);
		INAHLPPEHFN.WriteTo(ref PIDKCNDGKEF, BDCAFDBOOBK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FIBGEHNMJOJ Clone()
	{
		return new FIBGEHNMJOJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
