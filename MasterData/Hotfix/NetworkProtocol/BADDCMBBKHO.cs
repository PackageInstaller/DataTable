using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BADDCMBBKHO : IMessage<BADDCMBBKHO>, IMessage, IEquatable<BADDCMBBKHO>, IDeepCloneable<BADDCMBBKHO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BADDCMBBKHO> MMNJJHHIGGP = new MessageParser<BADDCMBBKHO>(() => new BADDCMBBKHO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AFAHGDDEMHD = 1;

	private static readonly FieldCodec<JMHJIGNADOP> NKIIMLGPGBM = FieldCodec.ForMessage(10u, JMHJIGNADOP.IDHIIDONIOL);

	private readonly RepeatedField<JMHJIGNADOP> OHFEHAPNGJM = new RepeatedField<JMHJIGNADOP>();

	public const int MHKAFIEMPOI = 2;

	private uint JOBLFBPLMGH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BADDCMBBKHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(67);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JMHJIGNADOP> JHOIKBGPPNG => OHFEHAPNGJM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LPPHEOJGKCO
	{
		get
		{
			return JOBLFBPLMGH;
		}
		set
		{
			JOBLFBPLMGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BADDCMBBKHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OHFEHAPNGJM.Add(FAGMGGJEEDO.OHFEHAPNGJM);
			if (FAGMGGJEEDO.LPPHEOJGKCO != 0)
			{
				LPPHEOJGKCO = FAGMGGJEEDO.LPPHEOJGKCO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BADDCMBBKHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OHFEHAPNGJM.Equals(FAGMGGJEEDO.OHFEHAPNGJM))
		{
			return false;
		}
		if (LPPHEOJGKCO != FAGMGGJEEDO.LPPHEOJGKCO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			case 10u:
				OHFEHAPNGJM.AddEntriesFrom(ref NJLELAOLJLP, NKIIMLGPGBM);
				break;
			case 16u:
				LPPHEOJGKCO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BADDCMBBKHO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OHFEHAPNGJM.WriteTo(ref PIDKCNDGKEF, NKIIMLGPGBM);
		if (LPPHEOJGKCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LPPHEOJGKCO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BADDCMBBKHO Clone()
	{
		return new BADDCMBBKHO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OHFEHAPNGJM.GetHashCode();
		if (LPPHEOJGKCO != 0)
		{
			num ^= LPPHEOJGKCO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BADDCMBBKHO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BADDCMBBKHO(BADDCMBBKHO FAGMGGJEEDO)
		: this()
	{
		OHFEHAPNGJM = FAGMGGJEEDO.OHFEHAPNGJM.Clone();
		JOBLFBPLMGH = FAGMGGJEEDO.JOBLFBPLMGH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += OHFEHAPNGJM.CalculateSize(NKIIMLGPGBM);
		if (LPPHEOJGKCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPPHEOJGKCO);
		}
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

	public uint KGGCAEPMFHB()
	{
		return 26012u;
	}
}
