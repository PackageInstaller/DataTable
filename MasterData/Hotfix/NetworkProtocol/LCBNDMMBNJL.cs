using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class LCBNDMMBNJL : IMessage<LCBNDMMBNJL>, IMessage, IEquatable<LCBNDMMBNJL>, IDeepCloneable<LCBNDMMBNJL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LCBNDMMBNJL> MMNJJHHIGGP = new MessageParser<LCBNDMMBNJL>(() => new LCBNDMMBNJL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LOIKNKPJAOG = 1;

	private uint ABHPEBNHPBM;

	public const int POBINJGNKPC = 2;

	private string EFLEIHGJPCA = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LCBNDMMBNJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChatRoomReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DLAFENEMMBH
	{
		get
		{
			return ABHPEBNHPBM;
		}
		set
		{
			ABHPEBNHPBM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FDGEILFLDCM
	{
		get
		{
			return EFLEIHGJPCA;
		}
		set
		{
			EFLEIHGJPCA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DLAFENEMMBH != 0)
		{
			num ^= DLAFENEMMBH.GetHashCode();
		}
		if (FDGEILFLDCM.Length != 0)
		{
			num ^= FDGEILFLDCM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LCBNDMMBNJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DLAFENEMMBH != FAGMGGJEEDO.DLAFENEMMBH)
		{
			return false;
		}
		if (FDGEILFLDCM != FAGMGGJEEDO.FDGEILFLDCM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCBNDMMBNJL Clone()
	{
		return new LCBNDMMBNJL(this);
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
		if (DLAFENEMMBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLAFENEMMBH);
		}
		if (FDGEILFLDCM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FDGEILFLDCM);
		}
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
				DLAFENEMMBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				FDGEILFLDCM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCBNDMMBNJL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LCBNDMMBNJL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LCBNDMMBNJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DLAFENEMMBH != 0)
			{
				DLAFENEMMBH = FAGMGGJEEDO.DLAFENEMMBH;
			}
			if (FAGMGGJEEDO.FDGEILFLDCM.Length != 0)
			{
				FDGEILFLDCM = FAGMGGJEEDO.FDGEILFLDCM;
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

	public uint KGGCAEPMFHB()
	{
		return 11710u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCBNDMMBNJL(LCBNDMMBNJL FAGMGGJEEDO)
		: this()
	{
		ABHPEBNHPBM = FAGMGGJEEDO.ABHPEBNHPBM;
		EFLEIHGJPCA = FAGMGGJEEDO.EFLEIHGJPCA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DLAFENEMMBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DLAFENEMMBH);
		}
		if (FDGEILFLDCM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(FDGEILFLDCM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
