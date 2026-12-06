using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IDLMNLGOAJC : IMessage<IDLMNLGOAJC>, IMessage, IEquatable<IDLMNLGOAJC>, IDeepCloneable<IDLMNLGOAJC>, IBufferMessage
{
	private static readonly MessageParser<IDLMNLGOAJC> MMNJJHHIGGP = new MessageParser<IDLMNLGOAJC>(() => new IDLMNLGOAJC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IPFLCKFIDLB = 1;

	private uint BADEPGACCMI;

	public const int MMJIGHEBBJM = 2;

	private uint GHLPFFMGECG;

	public const int DAFHBEMCFMG = 3;

	private static readonly FieldCodec<uint> EEHNFBMAMPM = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GPDFIMFKKCF = new RepeatedField<uint>();

	public const int NEFNFDJALIN = 4;

	private EKJNHEMGHCM KJPNKEBDNPE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IDLMNLGOAJC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommandRoomReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CPBCCELOMJJ
	{
		get
		{
			return BADEPGACCMI;
		}
		set
		{
			BADEPGACCMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMDNLBCMGBO
	{
		get
		{
			return GHLPFFMGECG;
		}
		set
		{
			GHLPFFMGECG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EAIDKDPDABO => GPDFIMFKKCF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKJNHEMGHCM IENFAKKIPEM
	{
		get
		{
			return KJPNKEBDNPE;
		}
		set
		{
			KJPNKEBDNPE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CPBCCELOMJJ != 0)
		{
			num ^= CPBCCELOMJJ.GetHashCode();
		}
		if (LMDNLBCMGBO != 0)
		{
			num ^= LMDNLBCMGBO.GetHashCode();
		}
		num ^= GPDFIMFKKCF.GetHashCode();
		if (KJPNKEBDNPE != null)
		{
			num ^= IENFAKKIPEM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				CPBCCELOMJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LMDNLBCMGBO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				GPDFIMFKKCF.AddEntriesFrom(ref NJLELAOLJLP, EEHNFBMAMPM);
				break;
			case 34u:
				if (KJPNKEBDNPE == null)
				{
					IENFAKKIPEM = new EKJNHEMGHCM();
				}
				NJLELAOLJLP.ReadMessage(IENFAKKIPEM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CPBCCELOMJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPBCCELOMJJ);
		}
		if (LMDNLBCMGBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMDNLBCMGBO);
		}
		num += GPDFIMFKKCF.CalculateSize(EEHNFBMAMPM);
		if (KJPNKEBDNPE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IENFAKKIPEM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDLMNLGOAJC(IDLMNLGOAJC FAGMGGJEEDO)
		: this()
	{
		BADEPGACCMI = FAGMGGJEEDO.BADEPGACCMI;
		GHLPFFMGECG = FAGMGGJEEDO.GHLPFFMGECG;
		GPDFIMFKKCF = FAGMGGJEEDO.GPDFIMFKKCF.Clone();
		KJPNKEBDNPE = ((FAGMGGJEEDO.KJPNKEBDNPE != null) ? FAGMGGJEEDO.KJPNKEBDNPE.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDLMNLGOAJC Clone()
	{
		return new IDLMNLGOAJC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CPBCCELOMJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CPBCCELOMJJ);
		}
		if (LMDNLBCMGBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LMDNLBCMGBO);
		}
		GPDFIMFKKCF.WriteTo(ref PIDKCNDGKEF, EEHNFBMAMPM);
		if (KJPNKEBDNPE != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(IENFAKKIPEM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IDLMNLGOAJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CPBCCELOMJJ != FAGMGGJEEDO.CPBCCELOMJJ)
		{
			return false;
		}
		if (LMDNLBCMGBO != FAGMGGJEEDO.LMDNLBCMGBO)
		{
			return false;
		}
		if (!GPDFIMFKKCF.Equals(FAGMGGJEEDO.GPDFIMFKKCF))
		{
			return false;
		}
		if (!object.Equals(IENFAKKIPEM, FAGMGGJEEDO.IENFAKKIPEM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDLMNLGOAJC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IDLMNLGOAJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CPBCCELOMJJ != 0)
		{
			CPBCCELOMJJ = FAGMGGJEEDO.CPBCCELOMJJ;
		}
		if (FAGMGGJEEDO.LMDNLBCMGBO != 0)
		{
			LMDNLBCMGBO = FAGMGGJEEDO.LMDNLBCMGBO;
		}
		GPDFIMFKKCF.Add(FAGMGGJEEDO.GPDFIMFKKCF);
		if (FAGMGGJEEDO.KJPNKEBDNPE != null)
		{
			if (KJPNKEBDNPE == null)
			{
				IENFAKKIPEM = new EKJNHEMGHCM();
			}
			IENFAKKIPEM.MergeFrom(FAGMGGJEEDO.IENFAKKIPEM);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDLMNLGOAJC()
	{
	}
}
