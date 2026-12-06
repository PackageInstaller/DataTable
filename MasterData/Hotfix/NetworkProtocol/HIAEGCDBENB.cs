using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HIAEGCDBENB : IMessage<HIAEGCDBENB>, IMessage, IEquatable<HIAEGCDBENB>, IDeepCloneable<HIAEGCDBENB>, IBufferMessage
{
	private static readonly MessageParser<HIAEGCDBENB> MMNJJHHIGGP = new MessageParser<HIAEGCDBENB>(() => new HIAEGCDBENB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IHPEKMKEJEP = 4;

	private CJHEBIFPAIF EAOLDNPKIOJ;

	public const int GIMCMGBDADO = 2;

	private CJHEBIFPAIF NAJGFJAGDGJ;

	public const int KCMOCMDMFOO = 1;

	private uint KDKDHAIJNLJ;

	public const int BCBEKFCLAKE = 3;

	private bool GOIGNBLFPFE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HIAEGCDBENB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CJHEBIFPAIF GJDCDKJBEGB
	{
		get
		{
			return EAOLDNPKIOJ;
		}
		set
		{
			EAOLDNPKIOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IFBEILFNIOC
	{
		get
		{
			return KDKDHAIJNLJ;
		}
		set
		{
			KDKDHAIJNLJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KNOINHBBAAM
	{
		get
		{
			return GOIGNBLFPFE;
		}
		set
		{
			GOIGNBLFPFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IFBEILFNIOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IFBEILFNIOC);
		}
		if (NAJGFJAGDGJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BEILDEGLDFI);
		}
		if (KNOINHBBAAM)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(KNOINHBBAAM);
		}
		if (EAOLDNPKIOJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GJDCDKJBEGB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HIAEGCDBENB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HIAEGCDBENB(HIAEGCDBENB FAGMGGJEEDO)
		: this()
	{
		EAOLDNPKIOJ = ((FAGMGGJEEDO.EAOLDNPKIOJ != null) ? FAGMGGJEEDO.EAOLDNPKIOJ.Clone() : null);
		NAJGFJAGDGJ = ((FAGMGGJEEDO.NAJGFJAGDGJ != null) ? FAGMGGJEEDO.NAJGFJAGDGJ.Clone() : null);
		KDKDHAIJNLJ = FAGMGGJEEDO.KDKDHAIJNLJ;
		GOIGNBLFPFE = FAGMGGJEEDO.GOIGNBLFPFE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EAOLDNPKIOJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GJDCDKJBEGB);
		}
		if (NAJGFJAGDGJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BEILDEGLDFI);
		}
		if (IFBEILFNIOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFBEILFNIOC);
		}
		if (KNOINHBBAAM)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HIAEGCDBENB()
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
	public void MergeFrom(HIAEGCDBENB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EAOLDNPKIOJ != null)
		{
			if (EAOLDNPKIOJ == null)
			{
				GJDCDKJBEGB = new CJHEBIFPAIF();
			}
			GJDCDKJBEGB.MergeFrom(FAGMGGJEEDO.GJDCDKJBEGB);
		}
		if (FAGMGGJEEDO.NAJGFJAGDGJ != null)
		{
			if (NAJGFJAGDGJ == null)
			{
				BEILDEGLDFI = new CJHEBIFPAIF();
			}
			BEILDEGLDFI.MergeFrom(FAGMGGJEEDO.BEILDEGLDFI);
		}
		if (FAGMGGJEEDO.IFBEILFNIOC != 0)
		{
			IFBEILFNIOC = FAGMGGJEEDO.IFBEILFNIOC;
		}
		if (FAGMGGJEEDO.KNOINHBBAAM)
		{
			KNOINHBBAAM = FAGMGGJEEDO.KNOINHBBAAM;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HIAEGCDBENB Clone()
	{
		return new HIAEGCDBENB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HIAEGCDBENB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(GJDCDKJBEGB, FAGMGGJEEDO.GJDCDKJBEGB))
		{
			return false;
		}
		if (!object.Equals(BEILDEGLDFI, FAGMGGJEEDO.BEILDEGLDFI))
		{
			return false;
		}
		if (IFBEILFNIOC != FAGMGGJEEDO.IFBEILFNIOC)
		{
			return false;
		}
		if (KNOINHBBAAM != FAGMGGJEEDO.KNOINHBBAAM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EAOLDNPKIOJ != null)
		{
			num ^= GJDCDKJBEGB.GetHashCode();
		}
		if (NAJGFJAGDGJ != null)
		{
			num ^= BEILDEGLDFI.GetHashCode();
		}
		if (IFBEILFNIOC != 0)
		{
			num ^= IFBEILFNIOC.GetHashCode();
		}
		if (KNOINHBBAAM)
		{
			num ^= KNOINHBBAAM.GetHashCode();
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
				IFBEILFNIOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (NAJGFJAGDGJ == null)
				{
					BEILDEGLDFI = new CJHEBIFPAIF();
				}
				NJLELAOLJLP.ReadMessage(BEILDEGLDFI);
				break;
			case 24u:
				KNOINHBBAAM = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				if (EAOLDNPKIOJ == null)
				{
					GJDCDKJBEGB = new CJHEBIFPAIF();
				}
				NJLELAOLJLP.ReadMessage(GJDCDKJBEGB);
				break;
			}
		}
	}
}
