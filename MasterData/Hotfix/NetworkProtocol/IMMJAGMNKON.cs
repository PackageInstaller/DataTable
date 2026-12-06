using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IMMJAGMNKON : IMessage<IMMJAGMNKON>, IMessage, IEquatable<IMMJAGMNKON>, IDeepCloneable<IMMJAGMNKON>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IMMJAGMNKON> MMNJJHHIGGP = new MessageParser<IMMJAGMNKON>(() => new IMMJAGMNKON());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IKMAALEJAJO = 2;

	private uint FHNHHMKHFDL;

	public const int OLFJFEPIEDJ = 3;

	private static readonly FieldCodec<uint> KMHKJILKGAG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> ACJEFEGGNED = new RepeatedField<uint>();

	public const int OCKGNFDNJHP = 4;

	private int KMEPBMOJCCM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IMMJAGMNKON> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(71);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public uint NCJEBBJBGDG
	{
		get
		{
			return FHNHHMKHFDL;
		}
		set
		{
			FHNHHMKHFDL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AIHNOHMJAKL => ACJEFEGGNED;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int JGHOMMNALCB
	{
		get
		{
			return KMEPBMOJCCM;
		}
		set
		{
			KMEPBMOJCCM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMMJAGMNKON);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IMMJAGMNKON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NCJEBBJBGDG != 0)
			{
				NCJEBBJBGDG = FAGMGGJEEDO.NCJEBBJBGDG;
			}
			ACJEFEGGNED.Add(FAGMGGJEEDO.ACJEFEGGNED);
			if (FAGMGGJEEDO.JGHOMMNALCB != 0)
			{
				JGHOMMNALCB = FAGMGGJEEDO.JGHOMMNALCB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NCJEBBJBGDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCJEBBJBGDG);
		}
		num += ACJEFEGGNED.CalculateSize(KMHKJILKGAG);
		if (JGHOMMNALCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JGHOMMNALCB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IMMJAGMNKON()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NCJEBBJBGDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NCJEBBJBGDG);
		}
		ACJEFEGGNED.WriteTo(ref PIDKCNDGKEF, KMHKJILKGAG);
		if (JGHOMMNALCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(JGHOMMNALCB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IMMJAGMNKON Clone()
	{
		return new IMMJAGMNKON(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NCJEBBJBGDG != 0)
		{
			num ^= NCJEBBJBGDG.GetHashCode();
		}
		num ^= ACJEFEGGNED.GetHashCode();
		if (JGHOMMNALCB != 0)
		{
			num ^= JGHOMMNALCB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IMMJAGMNKON(IMMJAGMNKON FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL;
		ACJEFEGGNED = FAGMGGJEEDO.ACJEFEGGNED.Clone();
		KMEPBMOJCCM = FAGMGGJEEDO.KMEPBMOJCCM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IMMJAGMNKON FAGMGGJEEDO)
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
		if (NCJEBBJBGDG != FAGMGGJEEDO.NCJEBBJBGDG)
		{
			return false;
		}
		if (!ACJEFEGGNED.Equals(FAGMGGJEEDO.ACJEFEGGNED))
		{
			return false;
		}
		if (JGHOMMNALCB != FAGMGGJEEDO.JGHOMMNALCB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12568u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			case 16u:
				NCJEBBJBGDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				ACJEFEGGNED.AddEntriesFrom(ref NJLELAOLJLP, KMHKJILKGAG);
				break;
			case 32u:
				JGHOMMNALCB = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}
}
