using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FENJNPDICPK : IMessage<FENJNPDICPK>, IMessage, IEquatable<FENJNPDICPK>, IDeepCloneable<FENJNPDICPK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FENJNPDICPK> MMNJJHHIGGP = new MessageParser<FENJNPDICPK>(() => new FENJNPDICPK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JJGFJJBDOBJ = 1;

	private JLNOABDODAE JNEDAHGMEDE;

	public const int BLPLAKFCNCO = 2;

	private static readonly FieldCodec<uint> IIAFMFDCJKH = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KLAGOBCNFDL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FENJNPDICPK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JLNOABDODAE HHAOMBCNEJN
	{
		get
		{
			return JNEDAHGMEDE;
		}
		set
		{
			JNEDAHGMEDE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> EGBEIKFJMBO => KLAGOBCNFDL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FENJNPDICPK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FENJNPDICPK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FENJNPDICPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HHAOMBCNEJN != FAGMGGJEEDO.HHAOMBCNEJN)
		{
			return false;
		}
		if (!KLAGOBCNFDL.Equals(FAGMGGJEEDO.KLAGOBCNFDL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FENJNPDICPK(FENJNPDICPK FAGMGGJEEDO)
		: this()
	{
		JNEDAHGMEDE = FAGMGGJEEDO.JNEDAHGMEDE;
		KLAGOBCNFDL = FAGMGGJEEDO.KLAGOBCNFDL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FENJNPDICPK Clone()
	{
		return new FENJNPDICPK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FENJNPDICPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HHAOMBCNEJN != JLNOABDODAE.Share)
			{
				HHAOMBCNEJN = FAGMGGJEEDO.HHAOMBCNEJN;
			}
			KLAGOBCNFDL.Add(FAGMGGJEEDO.KLAGOBCNFDL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 12313u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HHAOMBCNEJN != JLNOABDODAE.Share)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)HHAOMBCNEJN);
		}
		num += KLAGOBCNFDL.CalculateSize(IIAFMFDCJKH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				HHAOMBCNEJN = (JLNOABDODAE)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
			case 18u:
				KLAGOBCNFDL.AddEntriesFrom(ref NJLELAOLJLP, IIAFMFDCJKH);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HHAOMBCNEJN != JLNOABDODAE.Share)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)HHAOMBCNEJN);
		}
		KLAGOBCNFDL.WriteTo(ref PIDKCNDGKEF, IIAFMFDCJKH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HHAOMBCNEJN != JLNOABDODAE.Share)
		{
			num ^= HHAOMBCNEJN.GetHashCode();
		}
		num ^= KLAGOBCNFDL.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
