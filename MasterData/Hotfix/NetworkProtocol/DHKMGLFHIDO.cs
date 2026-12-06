using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DHKMGLFHIDO : IMessage<DHKMGLFHIDO>, IMessage, IEquatable<DHKMGLFHIDO>, IDeepCloneable<DHKMGLFHIDO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DHKMGLFHIDO> MMNJJHHIGGP = new MessageParser<DHKMGLFHIDO>(() => new DHKMGLFHIDO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PACIADLBCBM = 1;

	private static readonly FieldCodec<uint> NCELIHGDCJH = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> OKDKDACJGBO = new RepeatedField<uint>();

	public const int OMCPJMKNLBC = 3;

	private static readonly FieldCodec<uint> BGLHMGEJGMI = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> HKGKPBGFHDK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DHKMGLFHIDO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MailReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> LPLINKBBECM => OKDKDACJGBO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> ACGFFGBDOEL => HKGKPBGFHDK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHKMGLFHIDO Clone()
	{
		return new DHKMGLFHIDO(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 10207u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHKMGLFHIDO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHKMGLFHIDO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += OKDKDACJGBO.CalculateSize(NCELIHGDCJH);
		num += HKGKPBGFHDK.CalculateSize(BGLHMGEJGMI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DHKMGLFHIDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OKDKDACJGBO.Equals(FAGMGGJEEDO.OKDKDACJGBO))
		{
			return false;
		}
		if (!HKGKPBGFHDK.Equals(FAGMGGJEEDO.HKGKPBGFHDK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DHKMGLFHIDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OKDKDACJGBO.Add(FAGMGGJEEDO.OKDKDACJGBO);
			HKGKPBGFHDK.Add(FAGMGGJEEDO.HKGKPBGFHDK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OKDKDACJGBO.GetHashCode();
		num ^= HKGKPBGFHDK.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHKMGLFHIDO(DHKMGLFHIDO FAGMGGJEEDO)
		: this()
	{
		OKDKDACJGBO = FAGMGGJEEDO.OKDKDACJGBO.Clone();
		HKGKPBGFHDK = FAGMGGJEEDO.HKGKPBGFHDK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				OKDKDACJGBO.AddEntriesFrom(ref NJLELAOLJLP, NCELIHGDCJH);
				break;
			case 24u:
			case 26u:
				HKGKPBGFHDK.AddEntriesFrom(ref NJLELAOLJLP, BGLHMGEJGMI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OKDKDACJGBO.WriteTo(ref PIDKCNDGKEF, NCELIHGDCJH);
		HKGKPBGFHDK.WriteTo(ref PIDKCNDGKEF, BGLHMGEJGMI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
