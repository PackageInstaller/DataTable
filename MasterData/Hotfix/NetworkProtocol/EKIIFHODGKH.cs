using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EKIIFHODGKH : IMessage<EKIIFHODGKH>, IMessage, IEquatable<EKIIFHODGKH>, IDeepCloneable<EKIIFHODGKH>, IBufferMessage
{
	public enum KPPJPOEPKKD
	{
		None,
		Bag,
		LockBag,
		Hotbar
	}

	private static readonly MessageParser<EKIIFHODGKH> MMNJJHHIGGP = new MessageParser<EKIIFHODGKH>(() => new EKIIFHODGKH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JMCJEGIBDFJ = 1;

	public const int LBDIJAHDECJ = 2;

	public const int ALDJNKICJHO = 3;

	private object LOMMLHFDEBO;

	private KPPJPOEPKKD DGEAHCNOAON;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EKIIFHODGKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HOPJKOJOIEB HOHEIBLEKPC
	{
		get
		{
			if (DGEAHCNOAON != KPPJPOEPKKD.Bag)
			{
				return null;
			}
			return (HOPJKOJOIEB)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? KPPJPOEPKKD.Bag : KPPJPOEPKKD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HOPJKOJOIEB MFAMKIKPLOC
	{
		get
		{
			if (DGEAHCNOAON != KPPJPOEPKKD.LockBag)
			{
				return null;
			}
			return (HOPJKOJOIEB)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? KPPJPOEPKKD.LockBag : KPPJPOEPKKD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDOOKCBEAAO DDMKPDCCCLL
	{
		get
		{
			if (DGEAHCNOAON != KPPJPOEPKKD.Hotbar)
			{
				return null;
			}
			return (DDOOKCBEAAO)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? KPPJPOEPKKD.Hotbar : KPPJPOEPKKD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPPJPOEPKKD MHGAGAFGKIJ => DGEAHCNOAON;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DGEAHCNOAON == KPPJPOEPKKD.Bag)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		if (DGEAHCNOAON == KPPJPOEPKKD.LockBag)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MFAMKIKPLOC);
		}
		if (DGEAHCNOAON == KPPJPOEPKKD.Hotbar)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DDMKPDCCCLL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKIIFHODGKH Clone()
	{
		return new EKIIFHODGKH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DGEAHCNOAON == KPPJPOEPKKD.Bag)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		if (DGEAHCNOAON == KPPJPOEPKKD.LockBag)
		{
			num ^= MFAMKIKPLOC.GetHashCode();
		}
		if (DGEAHCNOAON == KPPJPOEPKKD.Hotbar)
		{
			num ^= DDMKPDCCCLL.GetHashCode();
		}
		num ^= (int)DGEAHCNOAON;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public void HIEEPMPIBJD()
	{
		DGEAHCNOAON = KPPJPOEPKKD.None;
		LOMMLHFDEBO = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKIIFHODGKH()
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
	public bool Equals(EKIIFHODGKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (!object.Equals(MFAMKIKPLOC, FAGMGGJEEDO.MFAMKIKPLOC))
		{
			return false;
		}
		if (!object.Equals(DDMKPDCCCLL, FAGMGGJEEDO.DDMKPDCCCLL))
		{
			return false;
		}
		if (MHGAGAFGKIJ != FAGMGGJEEDO.MHGAGAFGKIJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKIIFHODGKH);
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
			case 10u:
			{
				HOPJKOJOIEB hOPJKOJOIEB = new HOPJKOJOIEB();
				if (DGEAHCNOAON == KPPJPOEPKKD.Bag)
				{
					hOPJKOJOIEB.MergeFrom(HOHEIBLEKPC);
				}
				NJLELAOLJLP.ReadMessage(hOPJKOJOIEB);
				HOHEIBLEKPC = hOPJKOJOIEB;
				break;
			}
			case 18u:
			{
				HOPJKOJOIEB hOPJKOJOIEB2 = new HOPJKOJOIEB();
				if (DGEAHCNOAON == KPPJPOEPKKD.LockBag)
				{
					hOPJKOJOIEB2.MergeFrom(MFAMKIKPLOC);
				}
				NJLELAOLJLP.ReadMessage(hOPJKOJOIEB2);
				MFAMKIKPLOC = hOPJKOJOIEB2;
				break;
			}
			case 26u:
			{
				DDOOKCBEAAO dDOOKCBEAAO = new DDOOKCBEAAO();
				if (DGEAHCNOAON == KPPJPOEPKKD.Hotbar)
				{
					dDOOKCBEAAO.MergeFrom(DDMKPDCCCLL);
				}
				NJLELAOLJLP.ReadMessage(dDOOKCBEAAO);
				DDMKPDCCCLL = dDOOKCBEAAO;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKIIFHODGKH(EKIIFHODGKH FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.MHGAGAFGKIJ)
		{
		case KPPJPOEPKKD.Bag:
			HOHEIBLEKPC = FAGMGGJEEDO.HOHEIBLEKPC.Clone();
			break;
		case KPPJPOEPKKD.LockBag:
			MFAMKIKPLOC = FAGMGGJEEDO.MFAMKIKPLOC.Clone();
			break;
		case KPPJPOEPKKD.Hotbar:
			DDMKPDCCCLL = FAGMGGJEEDO.DDMKPDCCCLL.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DGEAHCNOAON == KPPJPOEPKKD.Bag)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		if (DGEAHCNOAON == KPPJPOEPKKD.LockBag)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MFAMKIKPLOC);
		}
		if (DGEAHCNOAON == KPPJPOEPKKD.Hotbar)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DDMKPDCCCLL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EKIIFHODGKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.MHGAGAFGKIJ)
		{
		case KPPJPOEPKKD.Bag:
			if (HOHEIBLEKPC == null)
			{
				HOHEIBLEKPC = new HOPJKOJOIEB();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
			break;
		case KPPJPOEPKKD.LockBag:
			if (MFAMKIKPLOC == null)
			{
				MFAMKIKPLOC = new HOPJKOJOIEB();
			}
			MFAMKIKPLOC.MergeFrom(FAGMGGJEEDO.MFAMKIKPLOC);
			break;
		case KPPJPOEPKKD.Hotbar:
			if (DDMKPDCCCLL == null)
			{
				DDMKPDCCCLL = new DDOOKCBEAAO();
			}
			DDMKPDCCCLL.MergeFrom(FAGMGGJEEDO.DDMKPDCCCLL);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
