using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HMMENDLDKDO : IMessage<HMMENDLDKDO>, IMessage, IEquatable<HMMENDLDKDO>, IDeepCloneable<HMMENDLDKDO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HMMENDLDKDO> MMNJJHHIGGP = new MessageParser<HMMENDLDKDO>(() => new HMMENDLDKDO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HCJNOFFNJIH = 2;

	private static readonly FieldCodec<POAIGCCCKBB> PEEAHGPFEAO = FieldCodec.ForMessage(18u, POAIGCCCKBB.IDHIIDONIOL);

	private readonly RepeatedField<POAIGCCCKBB> NDMDCMOEACH = new RepeatedField<POAIGCCCKBB>();

	public const int GBFPAEPHDNF = 3;

	private bool CKNDNEALOBD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HMMENDLDKDO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(110);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<POAIGCCCKBB> IBBMHJNHDDI => NDMDCMOEACH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MCOPEIJFHOA
	{
		get
		{
			return CKNDNEALOBD;
		}
		set
		{
			CKNDNEALOBD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMMENDLDKDO(HMMENDLDKDO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NDMDCMOEACH = FAGMGGJEEDO.NDMDCMOEACH.Clone();
		CKNDNEALOBD = FAGMGGJEEDO.CKNDNEALOBD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += NDMDCMOEACH.CalculateSize(PEEAHGPFEAO);
		if (MCOPEIJFHOA)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMMENDLDKDO()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 12702u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HMMENDLDKDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			NDMDCMOEACH.Add(FAGMGGJEEDO.NDMDCMOEACH);
			if (FAGMGGJEEDO.MCOPEIJFHOA)
			{
				MCOPEIJFHOA = FAGMGGJEEDO.MCOPEIJFHOA;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= NDMDCMOEACH.GetHashCode();
		if (MCOPEIJFHOA)
		{
			num ^= MCOPEIJFHOA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMMENDLDKDO);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NDMDCMOEACH.AddEntriesFrom(ref NJLELAOLJLP, PEEAHGPFEAO);
				break;
			case 24u:
				MCOPEIJFHOA = NJLELAOLJLP.ReadBool();
				break;
			}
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
	public bool Equals(HMMENDLDKDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!NDMDCMOEACH.Equals(FAGMGGJEEDO.NDMDCMOEACH))
		{
			return false;
		}
		if (MCOPEIJFHOA != FAGMGGJEEDO.MCOPEIJFHOA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		NDMDCMOEACH.WriteTo(ref PIDKCNDGKEF, PEEAHGPFEAO);
		if (MCOPEIJFHOA)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(MCOPEIJFHOA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HMMENDLDKDO Clone()
	{
		return new HMMENDLDKDO(this);
	}
}
