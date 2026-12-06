using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CCPFEBAFIBB : IMessage<CCPFEBAFIBB>, IMessage, IEquatable<CCPFEBAFIBB>, IDeepCloneable<CCPFEBAFIBB>, IBufferMessage
{
	public enum ACIEBPCJLKG
	{
		None,
		Equip,
		Mod
	}

	private static readonly MessageParser<CCPFEBAFIBB> MMNJJHHIGGP = new MessageParser<CCPFEBAFIBB>(() => new CCPFEBAFIBB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CKGHCJNABNH = 1;

	public const int DKHMFOKBFGB = 2;

	private object ADCPJPLDBEE;

	private ACIEBPCJLKG FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CCPFEBAFIBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(23);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KLKAEDIJJHO MGELNDAFOJK
	{
		get
		{
			if (FMJKOJJGBMA != ACIEBPCJLKG.Equip)
			{
				return null;
			}
			return (KLKAEDIJJHO)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ACIEBPCJLKG.Equip : ACIEBPCJLKG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KJJMGKGAOAK ODCFGINCCNG
	{
		get
		{
			if (FMJKOJJGBMA != ACIEBPCJLKG.Mod)
			{
				return null;
			}
			return (KJJMGKGAOAK)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? ACIEBPCJLKG.Mod : ACIEBPCJLKG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ACIEBPCJLKG OCBKOKIHDOB => FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CCPFEBAFIBB()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = ACIEBPCJLKG.None;
		ADCPJPLDBEE = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FMJKOJJGBMA == ACIEBPCJLKG.Equip)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(MGELNDAFOJK);
		}
		if (FMJKOJJGBMA == ACIEBPCJLKG.Mod)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ODCFGINCCNG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void MergeFrom(CCPFEBAFIBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case ACIEBPCJLKG.Equip:
			if (MGELNDAFOJK == null)
			{
				MGELNDAFOJK = new KLKAEDIJJHO();
			}
			MGELNDAFOJK.MergeFrom(FAGMGGJEEDO.MGELNDAFOJK);
			break;
		case ACIEBPCJLKG.Mod:
			if (ODCFGINCCNG == null)
			{
				ODCFGINCCNG = new KJJMGKGAOAK();
			}
			ODCFGINCCNG.MergeFrom(FAGMGGJEEDO.ODCFGINCCNG);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FMJKOJJGBMA == ACIEBPCJLKG.Equip)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MGELNDAFOJK);
		}
		if (FMJKOJJGBMA == ACIEBPCJLKG.Mod)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODCFGINCCNG);
		}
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
		return Equals(FAGMGGJEEDO as CCPFEBAFIBB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CCPFEBAFIBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(MGELNDAFOJK, FAGMGGJEEDO.MGELNDAFOJK))
		{
			return false;
		}
		if (!object.Equals(ODCFGINCCNG, FAGMGGJEEDO.ODCFGINCCNG))
		{
			return false;
		}
		if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CCPFEBAFIBB Clone()
	{
		return new CCPFEBAFIBB(this);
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
			case 10u:
			{
				KLKAEDIJJHO kLKAEDIJJHO = new KLKAEDIJJHO();
				if (FMJKOJJGBMA == ACIEBPCJLKG.Equip)
				{
					kLKAEDIJJHO.MergeFrom(MGELNDAFOJK);
				}
				NJLELAOLJLP.ReadMessage(kLKAEDIJJHO);
				MGELNDAFOJK = kLKAEDIJJHO;
				break;
			}
			case 18u:
			{
				KJJMGKGAOAK kJJMGKGAOAK = new KJJMGKGAOAK();
				if (FMJKOJJGBMA == ACIEBPCJLKG.Mod)
				{
					kJJMGKGAOAK.MergeFrom(ODCFGINCCNG);
				}
				NJLELAOLJLP.ReadMessage(kJJMGKGAOAK);
				ODCFGINCCNG = kJJMGKGAOAK;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CCPFEBAFIBB(CCPFEBAFIBB FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case ACIEBPCJLKG.Equip:
			MGELNDAFOJK = FAGMGGJEEDO.MGELNDAFOJK.Clone();
			break;
		case ACIEBPCJLKG.Mod:
			ODCFGINCCNG = FAGMGGJEEDO.ODCFGINCCNG.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FMJKOJJGBMA == ACIEBPCJLKG.Equip)
		{
			num ^= MGELNDAFOJK.GetHashCode();
		}
		if (FMJKOJJGBMA == ACIEBPCJLKG.Mod)
		{
			num ^= ODCFGINCCNG.GetHashCode();
		}
		num ^= (int)FMJKOJJGBMA;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
