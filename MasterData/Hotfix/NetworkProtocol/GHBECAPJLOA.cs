using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GHBECAPJLOA : IMessage<GHBECAPJLOA>, IMessage, IEquatable<GHBECAPJLOA>, IDeepCloneable<GHBECAPJLOA>, IBufferMessage
{
	private static readonly MessageParser<GHBECAPJLOA> MMNJJHHIGGP = new MessageParser<GHBECAPJLOA>(() => new GHBECAPJLOA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GIMCMGBDADO = 2;

	private CJHEBIFPAIF NAJGFJAGDGJ;

	public const int GBDHDCOKKAH = 1;

	private uint HCOJDKJBFPP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GHBECAPJLOA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(27);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CJHEBIFPAIF BEILDEGLDFI
	{
		get
		{
			return NAJGFJAGDGJ;
		}
		set
		{
			NAJGFJAGDGJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EGMMPPMFOHG
	{
		get
		{
			return HCOJDKJBFPP;
		}
		set
		{
			HCOJDKJBFPP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GHBECAPJLOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BEILDEGLDFI, FAGMGGJEEDO.BEILDEGLDFI))
		{
			return false;
		}
		if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (NAJGFJAGDGJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BEILDEGLDFI);
		}
		if (EGMMPPMFOHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHBECAPJLOA()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EGMMPPMFOHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
		}
		if (NAJGFJAGDGJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BEILDEGLDFI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHBECAPJLOA);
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
				EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (NAJGFJAGDGJ == null)
				{
					BEILDEGLDFI = new CJHEBIFPAIF();
				}
				NJLELAOLJLP.ReadMessage(BEILDEGLDFI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NAJGFJAGDGJ != null)
		{
			num ^= BEILDEGLDFI.GetHashCode();
		}
		if (EGMMPPMFOHG != 0)
		{
			num ^= EGMMPPMFOHG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GHBECAPJLOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NAJGFJAGDGJ != null)
		{
			if (NAJGFJAGDGJ == null)
			{
				BEILDEGLDFI = new CJHEBIFPAIF();
			}
			BEILDEGLDFI.MergeFrom(FAGMGGJEEDO.BEILDEGLDFI);
		}
		if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
		{
			EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHBECAPJLOA Clone()
	{
		return new GHBECAPJLOA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHBECAPJLOA(GHBECAPJLOA FAGMGGJEEDO)
		: this()
	{
		NAJGFJAGDGJ = ((FAGMGGJEEDO.NAJGFJAGDGJ != null) ? FAGMGGJEEDO.NAJGFJAGDGJ.Clone() : null);
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
