using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KHILGANIIMC : IMessage<KHILGANIIMC>, IMessage, IEquatable<KHILGANIIMC>, IDeepCloneable<KHILGANIIMC>, IBufferMessage
{
	public enum IGBMEAKDKNL
	{
		None = 0,
		NormalParams = 4,
		WitnessParams = 5
	}

	private static readonly MessageParser<KHILGANIIMC> MMNJJHHIGGP = new MessageParser<KHILGANIIMC>(() => new KHILGANIIMC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JLKBJHDJENC = 1;

	private DEACFAAHHEG EGJJJDHIOMC;

	public const int OHDLDDKACKN = 2;

	private PLPKFGMHBGG OHEKKFEFIIN;

	public const int JHLJPMPMIAI = 4;

	public const int GEMBBKCECBG = 5;

	private object FICCDEGKLFP;

	private IGBMEAKDKNL NGFMECFFOKH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KHILGANIIMC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGameReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DEACFAAHHEG DKNJDLMAHBO
	{
		get
		{
			return EGJJJDHIOMC;
		}
		set
		{
			EGJJJDHIOMC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLPKFGMHBGG KMJFHKHIHJC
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
	public FMPONMEFOII KOJOMMBIEEA
	{
		get
		{
			if (NGFMECFFOKH != IGBMEAKDKNL.NormalParams)
			{
				return null;
			}
			return (FMPONMEFOII)FICCDEGKLFP;
		}
		set
		{
			FICCDEGKLFP = value;
			NGFMECFFOKH = ((value != null) ? IGBMEAKDKNL.NormalParams : IGBMEAKDKNL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHCAGBKBMGF JOFALBJKEDA
	{
		get
		{
			if (NGFMECFFOKH != IGBMEAKDKNL.WitnessParams)
			{
				return null;
			}
			return (LHCAGBKBMGF)FICCDEGKLFP;
		}
		set
		{
			FICCDEGKLFP = value;
			NGFMECFFOKH = ((value != null) ? IGBMEAKDKNL.WitnessParams : IGBMEAKDKNL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IGBMEAKDKNL MBKODHBGJND => NGFMECFFOKH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KHILGANIIMC Clone()
	{
		return new KHILGANIIMC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EGJJJDHIOMC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DKNJDLMAHBO);
		}
		if (KMJFHKHIHJC != PLPKFGMHBGG.LobbyGameNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KMJFHKHIHJC);
		}
		if (NGFMECFFOKH == IGBMEAKDKNL.NormalParams)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KOJOMMBIEEA);
		}
		if (NGFMECFFOKH == IGBMEAKDKNL.WitnessParams)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JOFALBJKEDA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KHILGANIIMC(KHILGANIIMC FAGMGGJEEDO)
		: this()
	{
		EGJJJDHIOMC = ((FAGMGGJEEDO.EGJJJDHIOMC != null) ? FAGMGGJEEDO.EGJJJDHIOMC.Clone() : null);
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		switch (FAGMGGJEEDO.MBKODHBGJND)
		{
		case IGBMEAKDKNL.NormalParams:
			KOJOMMBIEEA = FAGMGGJEEDO.KOJOMMBIEEA.Clone();
			break;
		case IGBMEAKDKNL.WitnessParams:
			JOFALBJKEDA = FAGMGGJEEDO.JOFALBJKEDA.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KHILGANIIMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EGJJJDHIOMC != null)
		{
			if (EGJJJDHIOMC == null)
			{
				DKNJDLMAHBO = new DEACFAAHHEG();
			}
			DKNJDLMAHBO.MergeFrom(FAGMGGJEEDO.DKNJDLMAHBO);
		}
		if (FAGMGGJEEDO.KMJFHKHIHJC != PLPKFGMHBGG.LobbyGameNone)
		{
			KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
		}
		switch (FAGMGGJEEDO.MBKODHBGJND)
		{
		case IGBMEAKDKNL.NormalParams:
			if (KOJOMMBIEEA == null)
			{
				KOJOMMBIEEA = new FMPONMEFOII();
			}
			KOJOMMBIEEA.MergeFrom(FAGMGGJEEDO.KOJOMMBIEEA);
			break;
		case IGBMEAKDKNL.WitnessParams:
			if (JOFALBJKEDA == null)
			{
				JOFALBJKEDA = new LHCAGBKBMGF();
			}
			JOFALBJKEDA.MergeFrom(FAGMGGJEEDO.JOFALBJKEDA);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (EGJJJDHIOMC == null)
				{
					DKNJDLMAHBO = new DEACFAAHHEG();
				}
				NJLELAOLJLP.ReadMessage(DKNJDLMAHBO);
				break;
			case 16u:
				KMJFHKHIHJC = (PLPKFGMHBGG)NJLELAOLJLP.ReadEnum();
				break;
			case 34u:
			{
				FMPONMEFOII fMPONMEFOII = new FMPONMEFOII();
				if (NGFMECFFOKH == IGBMEAKDKNL.NormalParams)
				{
					fMPONMEFOII.MergeFrom(KOJOMMBIEEA);
				}
				NJLELAOLJLP.ReadMessage(fMPONMEFOII);
				KOJOMMBIEEA = fMPONMEFOII;
				break;
			}
			case 42u:
			{
				LHCAGBKBMGF lHCAGBKBMGF = new LHCAGBKBMGF();
				if (NGFMECFFOKH == IGBMEAKDKNL.WitnessParams)
				{
					lHCAGBKBMGF.MergeFrom(JOFALBJKEDA);
				}
				NJLELAOLJLP.ReadMessage(lHCAGBKBMGF);
				JOFALBJKEDA = lHCAGBKBMGF;
				break;
			}
			}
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
	public void MIIKOCJPLKE()
	{
		NGFMECFFOKH = IGBMEAKDKNL.None;
		FICCDEGKLFP = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KHILGANIIMC()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KHILGANIIMC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EGJJJDHIOMC != null)
		{
			num ^= DKNJDLMAHBO.GetHashCode();
		}
		if (KMJFHKHIHJC != PLPKFGMHBGG.LobbyGameNone)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (NGFMECFFOKH == IGBMEAKDKNL.NormalParams)
		{
			num ^= KOJOMMBIEEA.GetHashCode();
		}
		if (NGFMECFFOKH == IGBMEAKDKNL.WitnessParams)
		{
			num ^= JOFALBJKEDA.GetHashCode();
		}
		num ^= (int)NGFMECFFOKH;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KHILGANIIMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(DKNJDLMAHBO, FAGMGGJEEDO.DKNJDLMAHBO))
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (!object.Equals(KOJOMMBIEEA, FAGMGGJEEDO.KOJOMMBIEEA))
		{
			return false;
		}
		if (!object.Equals(JOFALBJKEDA, FAGMGGJEEDO.JOFALBJKEDA))
		{
			return false;
		}
		if (MBKODHBGJND != FAGMGGJEEDO.MBKODHBGJND)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EGJJJDHIOMC != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(DKNJDLMAHBO);
		}
		if (KMJFHKHIHJC != PLPKFGMHBGG.LobbyGameNone)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)KMJFHKHIHJC);
		}
		if (NGFMECFFOKH == IGBMEAKDKNL.NormalParams)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(KOJOMMBIEEA);
		}
		if (NGFMECFFOKH == IGBMEAKDKNL.WitnessParams)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(JOFALBJKEDA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
