using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class APKHAOCKAAP : IMessage<APKHAOCKAAP>, IMessage, IEquatable<APKHAOCKAAP>, IDeepCloneable<APKHAOCKAAP>, IBufferMessage
{
	private static readonly MessageParser<APKHAOCKAAP> MMNJJHHIGGP = new MessageParser<APKHAOCKAAP>(() => new APKHAOCKAAP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CFLEHIOMHBP = 1;

	private static readonly FieldCodec<uint> BEBKJPADDMB = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> LCHJDJJBNME = new RepeatedField<uint>();

	public const int KFJHCKNIHOK = 2;

	private uint KGIGPABCNIL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<APKHAOCKAAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PracticeBossReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MBKDIPHKEFF => LCHJDJJBNME;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NNNILBJNMKB
	{
		get
		{
			return KGIGPABCNIL;
		}
		set
		{
			KGIGPABCNIL = value;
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
	public APKHAOCKAAP Clone()
	{
		return new APKHAOCKAAP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LCHJDJJBNME.WriteTo(ref PIDKCNDGKEF, BEBKJPADDMB);
		if (NNNILBJNMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NNNILBJNMKB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
			case 10u:
				LCHJDJJBNME.AddEntriesFrom(ref NJLELAOLJLP, BEBKJPADDMB);
				break;
			case 16u:
				NNNILBJNMKB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APKHAOCKAAP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(APKHAOCKAAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LCHJDJJBNME.Add(FAGMGGJEEDO.LCHJDJJBNME);
			if (FAGMGGJEEDO.NNNILBJNMKB != 0)
			{
				NNNILBJNMKB = FAGMGGJEEDO.NNNILBJNMKB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(APKHAOCKAAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LCHJDJJBNME.Equals(FAGMGGJEEDO.LCHJDJJBNME))
		{
			return false;
		}
		if (NNNILBJNMKB != FAGMGGJEEDO.NNNILBJNMKB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public APKHAOCKAAP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += LCHJDJJBNME.CalculateSize(BEBKJPADDMB);
		if (NNNILBJNMKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NNNILBJNMKB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LCHJDJJBNME.GetHashCode();
		if (NNNILBJNMKB != 0)
		{
			num ^= NNNILBJNMKB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public APKHAOCKAAP(APKHAOCKAAP FAGMGGJEEDO)
		: this()
	{
		LCHJDJJBNME = FAGMGGJEEDO.LCHJDJJBNME.Clone();
		KGIGPABCNIL = FAGMGGJEEDO.KGIGPABCNIL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
