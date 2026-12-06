using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NDICICOELBD : IMessage<NDICICOELBD>, IMessage, IEquatable<NDICICOELBD>, IDeepCloneable<NDICICOELBD>, IBufferMessage
{
	private static readonly MessageParser<NDICICOELBD> MMNJJHHIGGP = new MessageParser<NDICICOELBD>(() => new NDICICOELBD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JFLDBILHIJC = 1;

	private static readonly FieldCodec<uint> BJFCGCBLEPM = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> HOGKLDIBEMB = new RepeatedField<uint>();

	public const int MJLCDAEADMD = 2;

	private uint OKKGMDFAENL;

	public const int DOFLAIIDNPH = 3;

	private uint EMHDJOAKACI;

	public const int LGJGEALGIBK = 4;

	private uint JCGGNJMJEHE;

	public const int GCNBJAFMHML = 5;

	private static readonly FieldCodec<uint> BOBDFDKAEIK = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> OHCAGDOGIBB = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NDICICOELBD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NDHDOOMPOGJ => HOGKLDIBEMB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OPLJIBBDCDE
	{
		get
		{
			return OKKGMDFAENL;
		}
		set
		{
			OKKGMDFAENL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MFBBLNDDNGC
	{
		get
		{
			return EMHDJOAKACI;
		}
		set
		{
			EMHDJOAKACI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EKJCMIJMLDO => OHCAGDOGIBB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				HOGKLDIBEMB.AddEntriesFrom(ref NJLELAOLJLP, BJFCGCBLEPM);
				break;
			case 16u:
				OPLJIBBDCDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MFBBLNDDNGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				OHCAGDOGIBB.AddEntriesFrom(ref NJLELAOLJLP, BOBDFDKAEIK);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += HOGKLDIBEMB.CalculateSize(BJFCGCBLEPM);
		if (OPLJIBBDCDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPLJIBBDCDE);
		}
		if (MFBBLNDDNGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFBBLNDDNGC);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		num += OHCAGDOGIBB.CalculateSize(BOBDFDKAEIK);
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
		num ^= HOGKLDIBEMB.GetHashCode();
		if (OPLJIBBDCDE != 0)
		{
			num ^= OPLJIBBDCDE.GetHashCode();
		}
		if (MFBBLNDDNGC != 0)
		{
			num ^= MFBBLNDDNGC.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		num ^= OHCAGDOGIBB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NDICICOELBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HOGKLDIBEMB.Add(FAGMGGJEEDO.HOGKLDIBEMB);
			if (FAGMGGJEEDO.OPLJIBBDCDE != 0)
			{
				OPLJIBBDCDE = FAGMGGJEEDO.OPLJIBBDCDE;
			}
			if (FAGMGGJEEDO.MFBBLNDDNGC != 0)
			{
				MFBBLNDDNGC = FAGMGGJEEDO.MFBBLNDDNGC;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			OHCAGDOGIBB.Add(FAGMGGJEEDO.OHCAGDOGIBB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HOGKLDIBEMB.WriteTo(ref PIDKCNDGKEF, BJFCGCBLEPM);
		if (OPLJIBBDCDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OPLJIBBDCDE);
		}
		if (MFBBLNDDNGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MFBBLNDDNGC);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		OHCAGDOGIBB.WriteTo(ref PIDKCNDGKEF, BOBDFDKAEIK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NDICICOELBD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDICICOELBD(NDICICOELBD FAGMGGJEEDO)
		: this()
	{
		HOGKLDIBEMB = FAGMGGJEEDO.HOGKLDIBEMB.Clone();
		OKKGMDFAENL = FAGMGGJEEDO.OKKGMDFAENL;
		EMHDJOAKACI = FAGMGGJEEDO.EMHDJOAKACI;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		OHCAGDOGIBB = FAGMGGJEEDO.OHCAGDOGIBB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDICICOELBD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NDICICOELBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HOGKLDIBEMB.Equals(FAGMGGJEEDO.HOGKLDIBEMB))
		{
			return false;
		}
		if (OPLJIBBDCDE != FAGMGGJEEDO.OPLJIBBDCDE)
		{
			return false;
		}
		if (MFBBLNDDNGC != FAGMGGJEEDO.MFBBLNDDNGC)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (!OHCAGDOGIBB.Equals(FAGMGGJEEDO.OHCAGDOGIBB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NDICICOELBD Clone()
	{
		return new NDICICOELBD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
