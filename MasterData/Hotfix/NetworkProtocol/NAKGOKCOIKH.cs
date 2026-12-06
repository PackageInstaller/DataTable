using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NAKGOKCOIKH : IMessage<NAKGOKCOIKH>, IMessage, IEquatable<NAKGOKCOIKH>, IDeepCloneable<NAKGOKCOIKH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NAKGOKCOIKH> MMNJJHHIGGP = new MessageParser<NAKGOKCOIKH>(() => new NAKGOKCOIKH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PACIADLBCBM = 1;

	private static readonly FieldCodec<uint> NCELIHGDCJH = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> OKDKDACJGBO = new RepeatedField<uint>();

	public const int OMCPJMKNLBC = 2;

	private static readonly FieldCodec<uint> BGLHMGEJGMI = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HKGKPBGFHDK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NAKGOKCOIKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MailReflection.Descriptor.MessageTypes.get_Item(9);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> LPLINKBBECM => OKDKDACJGBO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ACGFFGBDOEL => HKGKPBGFHDK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NAKGOKCOIKH FAGMGGJEEDO)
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
	public NAKGOKCOIKH(NAKGOKCOIKH FAGMGGJEEDO)
		: this()
	{
		OKDKDACJGBO = FAGMGGJEEDO.OKDKDACJGBO.Clone();
		HKGKPBGFHDK = FAGMGGJEEDO.HKGKPBGFHDK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NAKGOKCOIKH FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NAKGOKCOIKH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OKDKDACJGBO.WriteTo(ref PIDKCNDGKEF, NCELIHGDCJH);
		HKGKPBGFHDK.WriteTo(ref PIDKCNDGKEF, BGLHMGEJGMI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			case 8u:
			case 10u:
				OKDKDACJGBO.AddEntriesFrom(ref NJLELAOLJLP, NCELIHGDCJH);
				break;
			case 16u:
			case 18u:
				HKGKPBGFHDK.AddEntriesFrom(ref NJLELAOLJLP, BGLHMGEJGMI);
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

	public uint KGGCAEPMFHB()
	{
		return 10209u;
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
	public NAKGOKCOIKH Clone()
	{
		return new NAKGOKCOIKH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAKGOKCOIKH()
	{
	}
}
