using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ONHOLGHGOHM : IMessage<ONHOLGHGOHM>, IMessage, IEquatable<ONHOLGHGOHM>, IDeepCloneable<ONHOLGHGOHM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ONHOLGHGOHM> MMNJJHHIGGP = new MessageParser<ONHOLGHGOHM>(() => new ONHOLGHGOHM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int PLJEOCLHACP = 2;

	private bool OLDNAKMMHIL;

	public const int NPLDFFLMEFO = 3;

	private static readonly FieldCodec<JMPDKMGJHGP> OOKFEIHPHHG = FieldCodec.ForMessage(26u, JMPDKMGJHGP.IDHIIDONIOL);

	private readonly RepeatedField<JMPDKMGJHGP> FLFFCKCJLNN = new RepeatedField<JMPDKMGJHGP>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ONHOLGHGOHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarV2Reflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool COLCLFFJDDI
	{
		get
		{
			return OLDNAKMMHIL;
		}
		set
		{
			OLDNAKMMHIL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JMPDKMGJHGP> AKPBPMDOOCA => FLFFCKCJLNN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ONHOLGHGOHM Clone()
	{
		return new ONHOLGHGOHM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		if (COLCLFFJDDI)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(COLCLFFJDDI);
		}
		FLFFCKCJLNN.WriteTo(ref PIDKCNDGKEF, OOKFEIHPHHG);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (COLCLFFJDDI)
		{
			num ^= COLCLFFJDDI.GetHashCode();
		}
		num ^= FLFFCKCJLNN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ONHOLGHGOHM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ONHOLGHGOHM(ONHOLGHGOHM FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		OLDNAKMMHIL = FAGMGGJEEDO.OLDNAKMMHIL;
		FLFFCKCJLNN = FAGMGGJEEDO.FLFFCKCJLNN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				COLCLFFJDDI = NJLELAOLJLP.ReadBool();
				break;
			case 26u:
				FLFFCKCJLNN.AddEntriesFrom(ref NJLELAOLJLP, OOKFEIHPHHG);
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
		return 22136u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ONHOLGHGOHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			if (FAGMGGJEEDO.COLCLFFJDDI)
			{
				COLCLFFJDDI = FAGMGGJEEDO.COLCLFFJDDI;
			}
			FLFFCKCJLNN.Add(FAGMGGJEEDO.FLFFCKCJLNN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ONHOLGHGOHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (COLCLFFJDDI != FAGMGGJEEDO.COLCLFFJDDI)
		{
			return false;
		}
		if (!FLFFCKCJLNN.Equals(FAGMGGJEEDO.FLFFCKCJLNN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (COLCLFFJDDI)
		{
			num += 2;
		}
		num += FLFFCKCJLNN.CalculateSize(OOKFEIHPHHG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ONHOLGHGOHM);
	}
}
