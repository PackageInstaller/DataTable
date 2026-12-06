using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PJHLFNAAOBA : IMessage<PJHLFNAAOBA>, IMessage, IEquatable<PJHLFNAAOBA>, IDeepCloneable<PJHLFNAAOBA>, IBufferMessage
{
	private static readonly MessageParser<PJHLFNAAOBA> MMNJJHHIGGP = new MessageParser<PJHLFNAAOBA>(() => new PJHLFNAAOBA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KPOOGJGMMDL = 1;

	private static readonly FieldCodec<uint> IDPNIBNLIBA = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> BDMKCNBOMML = new RepeatedField<uint>();

	public const int LNLLKJEFBLF = 2;

	private static readonly FieldCodec<uint> NOPOBOHAALJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> OOKDPFLFNAJ = new RepeatedField<uint>();

	public const int CILIMEJFIJD = 3;

	private static readonly FieldCodec<uint> GJMKPOMPMBP = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GLIELKLMPMO = new RepeatedField<uint>();

	public const int HLKIKAMPKOF = 4;

	private uint AAFOELHKFJI;

	public const int MMJIGHEBBJM = 5;

	private static readonly FieldCodec<uint> OIPPGENOEEJ = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> GHLPFFMGECG = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PJHLFNAAOBA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ICKCIKBMBGB => BDMKCNBOMML;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> BGHMOLPLDNJ => OOKDPFLFNAJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> EJINJNLEOFD => GLIELKLMPMO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ODMCKCCDIFL
	{
		get
		{
			return AAFOELHKFJI;
		}
		set
		{
			AAFOELHKFJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> LMDNLBCMGBO => GHLPFFMGECG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PJHLFNAAOBA Clone()
	{
		return new PJHLFNAAOBA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BDMKCNBOMML.WriteTo(ref PIDKCNDGKEF, IDPNIBNLIBA);
		OOKDPFLFNAJ.WriteTo(ref PIDKCNDGKEF, NOPOBOHAALJ);
		GLIELKLMPMO.WriteTo(ref PIDKCNDGKEF, GJMKPOMPMBP);
		if (ODMCKCCDIFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ODMCKCCDIFL);
		}
		GHLPFFMGECG.WriteTo(ref PIDKCNDGKEF, OIPPGENOEEJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PJHLFNAAOBA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PJHLFNAAOBA(PJHLFNAAOBA FAGMGGJEEDO)
		: this()
	{
		BDMKCNBOMML = FAGMGGJEEDO.BDMKCNBOMML.Clone();
		OOKDPFLFNAJ = FAGMGGJEEDO.OOKDPFLFNAJ.Clone();
		GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO.Clone();
		AAFOELHKFJI = FAGMGGJEEDO.AAFOELHKFJI;
		GHLPFFMGECG = FAGMGGJEEDO.GHLPFFMGECG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PJHLFNAAOBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BDMKCNBOMML.Equals(FAGMGGJEEDO.BDMKCNBOMML))
		{
			return false;
		}
		if (!OOKDPFLFNAJ.Equals(FAGMGGJEEDO.OOKDPFLFNAJ))
		{
			return false;
		}
		if (!GLIELKLMPMO.Equals(FAGMGGJEEDO.GLIELKLMPMO))
		{
			return false;
		}
		if (ODMCKCCDIFL != FAGMGGJEEDO.ODMCKCCDIFL)
		{
			return false;
		}
		if (!GHLPFFMGECG.Equals(FAGMGGJEEDO.GHLPFFMGECG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BDMKCNBOMML.CalculateSize(IDPNIBNLIBA);
		num += OOKDPFLFNAJ.CalculateSize(NOPOBOHAALJ);
		num += GLIELKLMPMO.CalculateSize(GJMKPOMPMBP);
		if (ODMCKCCDIFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODMCKCCDIFL);
		}
		num += GHLPFFMGECG.CalculateSize(OIPPGENOEEJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public PJHLFNAAOBA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BDMKCNBOMML.GetHashCode();
		num ^= OOKDPFLFNAJ.GetHashCode();
		num ^= GLIELKLMPMO.GetHashCode();
		if (ODMCKCCDIFL != 0)
		{
			num ^= ODMCKCCDIFL.GetHashCode();
		}
		num ^= GHLPFFMGECG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PJHLFNAAOBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BDMKCNBOMML.Add(FAGMGGJEEDO.BDMKCNBOMML);
			OOKDPFLFNAJ.Add(FAGMGGJEEDO.OOKDPFLFNAJ);
			GLIELKLMPMO.Add(FAGMGGJEEDO.GLIELKLMPMO);
			if (FAGMGGJEEDO.ODMCKCCDIFL != 0)
			{
				ODMCKCCDIFL = FAGMGGJEEDO.ODMCKCCDIFL;
			}
			GHLPFFMGECG.Add(FAGMGGJEEDO.GHLPFFMGECG);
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
			case 8u:
			case 10u:
				BDMKCNBOMML.AddEntriesFrom(ref NJLELAOLJLP, IDPNIBNLIBA);
				break;
			case 16u:
			case 18u:
				OOKDPFLFNAJ.AddEntriesFrom(ref NJLELAOLJLP, NOPOBOHAALJ);
				break;
			case 24u:
			case 26u:
				GLIELKLMPMO.AddEntriesFrom(ref NJLELAOLJLP, GJMKPOMPMBP);
				break;
			case 32u:
				ODMCKCCDIFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				GHLPFFMGECG.AddEntriesFrom(ref NJLELAOLJLP, OIPPGENOEEJ);
				break;
			}
		}
	}
}
