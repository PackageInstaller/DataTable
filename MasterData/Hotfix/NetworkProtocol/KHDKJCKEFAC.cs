using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KHDKJCKEFAC : IMessage<KHDKJCKEFAC>, IMessage, IEquatable<KHDKJCKEFAC>, IDeepCloneable<KHDKJCKEFAC>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class MHLAGGBBKCM
	{
		public enum DBOHLDNMDEO
		{
			[OriginalName("Fail")]
			Fail,
			[OriginalName("Success")]
			Success,
			[OriginalName("GreatSuccess")]
			GreatSuccess
		}
	}

	private static readonly MessageParser<KHDKJCKEFAC> MMNJJHHIGGP = new MessageParser<KHDKJCKEFAC>(() => new KHDKJCKEFAC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OHDLDDKACKN = 1;

	private MHLAGGBBKCM.DBOHLDNMDEO OHEKKFEFIIN;

	public const int HDFPEHHOFAF = 2;

	private FBABFDCANHJ MCBIALMOBEP;

	public const int INGIGLCEDJJ = 3;

	private bool NJLAGEAMFFP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KHDKJCKEFAC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDishReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHLAGGBBKCM.DBOHLDNMDEO KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBABFDCANHJ EIICMOHLGHK
	{
		get
		{
			return MCBIALMOBEP;
		}
		set
		{
			MCBIALMOBEP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CLOKDBMBGLI
	{
		get
		{
			return NJLAGEAMFFP;
		}
		set
		{
			NJLAGEAMFFP = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29513u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KHDKJCKEFAC(KHDKJCKEFAC FAGMGGJEEDO)
		: this()
	{
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		MCBIALMOBEP = ((FAGMGGJEEDO.MCBIALMOBEP != null) ? FAGMGGJEEDO.MCBIALMOBEP.Clone() : null);
		NJLAGEAMFFP = FAGMGGJEEDO.NJLAGEAMFFP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KHDKJCKEFAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KMJFHKHIHJC != MHLAGGBBKCM.DBOHLDNMDEO.Fail)
		{
			KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
		}
		if (FAGMGGJEEDO.MCBIALMOBEP != null)
		{
			if (MCBIALMOBEP == null)
			{
				EIICMOHLGHK = new FBABFDCANHJ();
			}
			EIICMOHLGHK.MergeFrom(FAGMGGJEEDO.EIICMOHLGHK);
		}
		if (FAGMGGJEEDO.CLOKDBMBGLI)
		{
			CLOKDBMBGLI = FAGMGGJEEDO.CLOKDBMBGLI;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KMJFHKHIHJC != MHLAGGBBKCM.DBOHLDNMDEO.Fail)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)KMJFHKHIHJC);
		}
		if (MCBIALMOBEP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(EIICMOHLGHK);
		}
		if (CLOKDBMBGLI)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(CLOKDBMBGLI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
		if (KMJFHKHIHJC != MHLAGGBBKCM.DBOHLDNMDEO.Fail)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KMJFHKHIHJC);
		}
		if (MCBIALMOBEP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EIICMOHLGHK);
		}
		if (CLOKDBMBGLI)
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
	public KHDKJCKEFAC()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KHDKJCKEFAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (!object.Equals(EIICMOHLGHK, FAGMGGJEEDO.EIICMOHLGHK))
		{
			return false;
		}
		if (CLOKDBMBGLI != FAGMGGJEEDO.CLOKDBMBGLI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KHDKJCKEFAC Clone()
	{
		return new KHDKJCKEFAC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KHDKJCKEFAC);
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
				KMJFHKHIHJC = (MHLAGGBBKCM.DBOHLDNMDEO)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				if (MCBIALMOBEP == null)
				{
					EIICMOHLGHK = new FBABFDCANHJ();
				}
				NJLELAOLJLP.ReadMessage(EIICMOHLGHK);
				break;
			case 24u:
				CLOKDBMBGLI = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KMJFHKHIHJC != MHLAGGBBKCM.DBOHLDNMDEO.Fail)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (MCBIALMOBEP != null)
		{
			num ^= EIICMOHLGHK.GetHashCode();
		}
		if (CLOKDBMBGLI)
		{
			num ^= CLOKDBMBGLI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
