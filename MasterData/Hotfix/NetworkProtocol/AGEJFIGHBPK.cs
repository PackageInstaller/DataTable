using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AGEJFIGHBPK : IMessage<AGEJFIGHBPK>, IMessage, IEquatable<AGEJFIGHBPK>, IDeepCloneable<AGEJFIGHBPK>, IBufferMessage
{
	public enum DFBNHHPNADG
	{
		None,
		Ladder,
		Cover
	}

	private static readonly MessageParser<AGEJFIGHBPK> MMNJJHHIGGP = new MessageParser<AGEJFIGHBPK>(() => new AGEJFIGHBPK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HNLIEDHJGOP = 1;

	public const int GCAMKFELENB = 2;

	private object GIBNBHGLICC;

	private DFBNHHPNADG CDLLPPJMNFA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AGEJFIGHBPK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(49);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EFEBDHNKABE DFGBEKENGEA
	{
		get
		{
			if (CDLLPPJMNFA != DFBNHHPNADG.Ladder)
			{
				return null;
			}
			return (EFEBDHNKABE)GIBNBHGLICC;
		}
		set
		{
			GIBNBHGLICC = value;
			CDLLPPJMNFA = ((value != null) ? DFBNHHPNADG.Ladder : DFBNHHPNADG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KIMEJCDFNDN MOBOMJOGPIK
	{
		get
		{
			if (CDLLPPJMNFA != DFBNHHPNADG.Cover)
			{
				return null;
			}
			return (KIMEJCDFNDN)GIBNBHGLICC;
		}
		set
		{
			GIBNBHGLICC = value;
			CDLLPPJMNFA = ((value != null) ? DFBNHHPNADG.Cover : DFBNHHPNADG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFBNHHPNADG AEALHBNDCJL => CDLLPPJMNFA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CDLLPPJMNFA == DFBNHHPNADG.Ladder)
		{
			num ^= DFGBEKENGEA.GetHashCode();
		}
		if (CDLLPPJMNFA == DFBNHHPNADG.Cover)
		{
			num ^= MOBOMJOGPIK.GetHashCode();
		}
		num ^= (int)CDLLPPJMNFA;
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AGEJFIGHBPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.AEALHBNDCJL)
		{
		case DFBNHHPNADG.Ladder:
			if (DFGBEKENGEA == null)
			{
				DFGBEKENGEA = new EFEBDHNKABE();
			}
			DFGBEKENGEA.MergeFrom(FAGMGGJEEDO.DFGBEKENGEA);
			break;
		case DFBNHHPNADG.Cover:
			if (MOBOMJOGPIK == null)
			{
				MOBOMJOGPIK = new KIMEJCDFNDN();
			}
			MOBOMJOGPIK.MergeFrom(FAGMGGJEEDO.MOBOMJOGPIK);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (CDLLPPJMNFA == DFBNHHPNADG.Ladder)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DFGBEKENGEA);
		}
		if (CDLLPPJMNFA == DFBNHHPNADG.Cover)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOBOMJOGPIK);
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
		return Equals(FAGMGGJEEDO as AGEJFIGHBPK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGEJFIGHBPK Clone()
	{
		return new AGEJFIGHBPK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void HOIKJGHADEJ()
	{
		CDLLPPJMNFA = DFBNHHPNADG.None;
		GIBNBHGLICC = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGEJFIGHBPK(AGEJFIGHBPK FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.AEALHBNDCJL)
		{
		case DFBNHHPNADG.Ladder:
			DFGBEKENGEA = FAGMGGJEEDO.DFGBEKENGEA.Clone();
			break;
		case DFBNHHPNADG.Cover:
			MOBOMJOGPIK = FAGMGGJEEDO.MOBOMJOGPIK.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AGEJFIGHBPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(DFGBEKENGEA, FAGMGGJEEDO.DFGBEKENGEA))
		{
			return false;
		}
		if (!object.Equals(MOBOMJOGPIK, FAGMGGJEEDO.MOBOMJOGPIK))
		{
			return false;
		}
		if (AEALHBNDCJL != FAGMGGJEEDO.AEALHBNDCJL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				EFEBDHNKABE eFEBDHNKABE = new EFEBDHNKABE();
				if (CDLLPPJMNFA == DFBNHHPNADG.Ladder)
				{
					eFEBDHNKABE.MergeFrom(DFGBEKENGEA);
				}
				NJLELAOLJLP.ReadMessage(eFEBDHNKABE);
				DFGBEKENGEA = eFEBDHNKABE;
				break;
			}
			case 18u:
			{
				KIMEJCDFNDN kIMEJCDFNDN = new KIMEJCDFNDN();
				if (CDLLPPJMNFA == DFBNHHPNADG.Cover)
				{
					kIMEJCDFNDN.MergeFrom(MOBOMJOGPIK);
				}
				NJLELAOLJLP.ReadMessage(kIMEJCDFNDN);
				MOBOMJOGPIK = kIMEJCDFNDN;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CDLLPPJMNFA == DFBNHHPNADG.Ladder)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(DFGBEKENGEA);
		}
		if (CDLLPPJMNFA == DFBNHHPNADG.Cover)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOBOMJOGPIK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGEJFIGHBPK()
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
}
