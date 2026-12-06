using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ECDJHOAFJDO : IMessage<ECDJHOAFJDO>, IMessage, IEquatable<ECDJHOAFJDO>, IDeepCloneable<ECDJHOAFJDO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ECDJHOAFJDO> MMNJJHHIGGP = new MessageParser<ECDJHOAFJDO>(() => new ECDJHOAFJDO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AGNPGPHKLIE = 1;

	private static readonly FieldCodec<FCBECNFKIKO> KOHFONKEJBK = FieldCodec.ForMessage(10u, FCBECNFKIKO.IDHIIDONIOL);

	private readonly RepeatedField<FCBECNFKIKO> IMBJECEMFPI = new RepeatedField<FCBECNFKIKO>();

	public const int FJKDMPBBAGG = 2;

	private bool BFFDNJFNMBD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ECDJHOAFJDO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(41);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FCBECNFKIKO> OLDCFFCHHMK => IMBJECEMFPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KFBHHCLAJPL
	{
		get
		{
			return BFFDNJFNMBD;
		}
		set
		{
			BFFDNJFNMBD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ECDJHOAFJDO(ECDJHOAFJDO FAGMGGJEEDO)
		: this()
	{
		IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
		BFFDNJFNMBD = FAGMGGJEEDO.BFFDNJFNMBD;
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
			case 10u:
				IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, KOHFONKEJBK);
				break;
			case 16u:
				KFBHHCLAJPL = NJLELAOLJLP.ReadBool();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IMBJECEMFPI.GetHashCode();
		if (KFBHHCLAJPL)
		{
			num ^= KFBHHCLAJPL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ECDJHOAFJDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IMBJECEMFPI.Equals(FAGMGGJEEDO.IMBJECEMFPI))
		{
			return false;
		}
		if (KFBHHCLAJPL != FAGMGGJEEDO.KFBHHCLAJPL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IMBJECEMFPI.CalculateSize(KOHFONKEJBK);
		if (KFBHHCLAJPL)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 26026u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ECDJHOAFJDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
			if (FAGMGGJEEDO.KFBHHCLAJPL)
			{
				KFBHHCLAJPL = FAGMGGJEEDO.KFBHHCLAJPL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public ECDJHOAFJDO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, KOHFONKEJBK);
		if (KFBHHCLAJPL)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(KFBHHCLAJPL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECDJHOAFJDO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ECDJHOAFJDO Clone()
	{
		return new ECDJHOAFJDO(this);
	}
}
