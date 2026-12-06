using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NHDNCCADJKE : IMessage<NHDNCCADJKE>, IMessage, IEquatable<NHDNCCADJKE>, IDeepCloneable<NHDNCCADJKE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NHDNCCADJKE> MMNJJHHIGGP = new MessageParser<NHDNCCADJKE>(() => new NHDNCCADJKE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ONJMPFGBKPE = 1;

	private NIDMNEDCDPG MEGPBCKPEAP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NHDNCCADJKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIDMNEDCDPG BEFEMBCODGO
	{
		get
		{
			return MEGPBCKPEAP;
		}
		set
		{
			MEGPBCKPEAP = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11149u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MEGPBCKPEAP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BEFEMBCODGO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NHDNCCADJKE Clone()
	{
		return new NHDNCCADJKE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				continue;
			}
			if (MEGPBCKPEAP == null)
			{
				BEFEMBCODGO = new NIDMNEDCDPG();
			}
			NJLELAOLJLP.ReadMessage(BEFEMBCODGO);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NHDNCCADJKE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MEGPBCKPEAP != null)
		{
			num ^= BEFEMBCODGO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NHDNCCADJKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BEFEMBCODGO, FAGMGGJEEDO.BEFEMBCODGO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NHDNCCADJKE(NHDNCCADJKE FAGMGGJEEDO)
		: this()
	{
		MEGPBCKPEAP = ((FAGMGGJEEDO.MEGPBCKPEAP != null) ? FAGMGGJEEDO.MEGPBCKPEAP.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NHDNCCADJKE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NHDNCCADJKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MEGPBCKPEAP != null)
		{
			if (MEGPBCKPEAP == null)
			{
				BEFEMBCODGO = new NIDMNEDCDPG();
			}
			BEFEMBCODGO.MergeFrom(FAGMGGJEEDO.BEFEMBCODGO);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (MEGPBCKPEAP != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(BEFEMBCODGO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
