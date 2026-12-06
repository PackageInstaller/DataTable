using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LDLJIFNEGJG : IMessage<LDLJIFNEGJG>, IMessage, IEquatable<LDLJIFNEGJG>, IDeepCloneable<LDLJIFNEGJG>, IBufferMessage
{
	private static readonly MessageParser<LDLJIFNEGJG> MMNJJHHIGGP = new MessageParser<LDLJIFNEGJG>(() => new LDLJIFNEGJG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DBJFFJCOBED = 1;

	private static readonly MapField<uint, bool>.Codec DBCKMKMJLLK = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 10u);

	private readonly MapField<uint, bool> JNCEEPCJKOK = new MapField<uint, bool>();

	public const int JGMMCGFDFHC = 2;

	private static readonly MapField<uint, bool>.Codec AMINKDNAKMI = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> CPPGALOAACN = new MapField<uint, bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LDLJIFNEGJG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(46);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> OFOKAMDGJAC => JNCEEPCJKOK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> FDAEEHIKMNK => CPPGALOAACN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LDLJIFNEGJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JNCEEPCJKOK.Add(FAGMGGJEEDO.JNCEEPCJKOK);
			CPPGALOAACN.Add(FAGMGGJEEDO.CPPGALOAACN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				JNCEEPCJKOK.AddEntriesFrom(ref NJLELAOLJLP, DBCKMKMJLLK);
				break;
			case 18u:
				CPPGALOAACN.AddEntriesFrom(ref NJLELAOLJLP, AMINKDNAKMI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDLJIFNEGJG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += JNCEEPCJKOK.CalculateSize(DBCKMKMJLLK);
		num += CPPGALOAACN.CalculateSize(AMINKDNAKMI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LDLJIFNEGJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OFOKAMDGJAC.Equals(FAGMGGJEEDO.OFOKAMDGJAC))
		{
			return false;
		}
		if (!FDAEEHIKMNK.Equals(FAGMGGJEEDO.FDAEEHIKMNK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LDLJIFNEGJG Clone()
	{
		return new LDLJIFNEGJG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JNCEEPCJKOK.WriteTo(ref PIDKCNDGKEF, DBCKMKMJLLK);
		CPPGALOAACN.WriteTo(ref PIDKCNDGKEF, AMINKDNAKMI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OFOKAMDGJAC.GetHashCode();
		num ^= FDAEEHIKMNK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LDLJIFNEGJG(LDLJIFNEGJG FAGMGGJEEDO)
		: this()
	{
		JNCEEPCJKOK = FAGMGGJEEDO.JNCEEPCJKOK.Clone();
		CPPGALOAACN = FAGMGGJEEDO.CPPGALOAACN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LDLJIFNEGJG);
	}
}
