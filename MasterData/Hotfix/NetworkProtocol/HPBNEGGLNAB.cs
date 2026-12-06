using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HPBNEGGLNAB : IMessage<HPBNEGGLNAB>, IMessage, IEquatable<HPBNEGGLNAB>, IDeepCloneable<HPBNEGGLNAB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HPBNEGGLNAB> MMNJJHHIGGP = new MessageParser<HPBNEGGLNAB>(() => new HPBNEGGLNAB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MHKAFIEMPOI = 1;

	private uint JOBLFBPLMGH;

	public const int DLBKJPPCCOB = 2;

	private ByteString LOMMLHFDEBO = ByteString.Empty;

	public const int MBKDANLEPDK = 3;

	private IMMNCBAFDEG GCMIOPOCHGH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HPBNEGGLNAB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(30);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public ByteString MDOEPDEILIN
	{
		get
		{
			return LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IMMNCBAFDEG NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HPBNEGGLNAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LPPHEOJGKCO != FAGMGGJEEDO.LPPHEOJGKCO)
		{
			return false;
		}
		if (MDOEPDEILIN != FAGMGGJEEDO.MDOEPDEILIN)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HPBNEGGLNAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LPPHEOJGKCO != 0)
			{
				LPPHEOJGKCO = FAGMGGJEEDO.LPPHEOJGKCO;
			}
			if (FAGMGGJEEDO.MDOEPDEILIN.Length != 0)
			{
				MDOEPDEILIN = FAGMGGJEEDO.MDOEPDEILIN;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != IMMNCBAFDEG.BattleValid)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HPBNEGGLNAB()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 10312u;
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
				LPPHEOJGKCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MDOEPDEILIN = NJLELAOLJLP.ReadBytes();
				break;
			case 24u:
				NLCEOGLCJCH = (IMMNCBAFDEG)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LPPHEOJGKCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LPPHEOJGKCO);
		}
		if (MDOEPDEILIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteBytes(MDOEPDEILIN);
		}
		if (NLCEOGLCJCH != IMMNCBAFDEG.BattleValid)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LPPHEOJGKCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPPHEOJGKCO);
		}
		if (MDOEPDEILIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(MDOEPDEILIN);
		}
		if (NLCEOGLCJCH != IMMNCBAFDEG.BattleValid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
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
		if (LPPHEOJGKCO != 0)
		{
			num ^= LPPHEOJGKCO.GetHashCode();
		}
		if (MDOEPDEILIN.Length != 0)
		{
			num ^= MDOEPDEILIN.GetHashCode();
		}
		if (NLCEOGLCJCH != IMMNCBAFDEG.BattleValid)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPBNEGGLNAB(HPBNEGGLNAB FAGMGGJEEDO)
		: this()
	{
		JOBLFBPLMGH = FAGMGGJEEDO.JOBLFBPLMGH;
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPBNEGGLNAB Clone()
	{
		return new HPBNEGGLNAB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPBNEGGLNAB);
	}
}
