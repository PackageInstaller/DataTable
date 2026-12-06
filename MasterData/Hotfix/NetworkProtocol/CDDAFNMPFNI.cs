using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CDDAFNMPFNI : IMessage<CDDAFNMPFNI>, IMessage, IEquatable<CDDAFNMPFNI>, IDeepCloneable<CDDAFNMPFNI>, IBufferMessage
{
	public enum DGGDPABJBPJ
	{
		None = 0,
		NormalParams = 4,
		WitnessParams = 5
	}

	private static readonly MessageParser<CDDAFNMPFNI> MMNJJHHIGGP = new MessageParser<CDDAFNMPFNI>(() => new CDDAFNMPFNI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GMLPFAEGFII = 1;

	private EGLBGLEHHDF DCJEDIECDIK;

	public const int OHDLDDKACKN = 2;

	private PLPKFGMHBGG OHEKKFEFIIN;

	public const int JHNFLJGMLJN = 3;

	private uint OCCELBOOKHD;

	public const int JHLJPMPMIAI = 4;

	public const int GEMBBKCECBG = 5;

	private object FICCDEGKLFP;

	private DGGDPABJBPJ NGFMECFFOKH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CDDAFNMPFNI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGameReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EGLBGLEHHDF JPHPEOHJEFE
	{
		get
		{
			return DCJEDIECDIK;
		}
		set
		{
			DCJEDIECDIK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DLCBBAPMEMH KOJOMMBIEEA
	{
		get
		{
			if (NGFMECFFOKH != DGGDPABJBPJ.NormalParams)
			{
				return null;
			}
			return (DLCBBAPMEMH)FICCDEGKLFP;
		}
		set
		{
			FICCDEGKLFP = value;
			NGFMECFFOKH = ((value != null) ? DGGDPABJBPJ.NormalParams : DGGDPABJBPJ.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KHEPAIEFEOO JOFALBJKEDA
	{
		get
		{
			if (NGFMECFFOKH != DGGDPABJBPJ.WitnessParams)
			{
				return null;
			}
			return (KHEPAIEFEOO)FICCDEGKLFP;
		}
		set
		{
			FICCDEGKLFP = value;
			NGFMECFFOKH = ((value != null) ? DGGDPABJBPJ.WitnessParams : DGGDPABJBPJ.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DGGDPABJBPJ MBKODHBGJND => NGFMECFFOKH;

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
				if (DCJEDIECDIK == null)
				{
					JPHPEOHJEFE = new EGLBGLEHHDF();
				}
				NJLELAOLJLP.ReadMessage(JPHPEOHJEFE);
				break;
			case 16u:
				KMJFHKHIHJC = (PLPKFGMHBGG)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
			{
				DLCBBAPMEMH dLCBBAPMEMH = new DLCBBAPMEMH();
				if (NGFMECFFOKH == DGGDPABJBPJ.NormalParams)
				{
					dLCBBAPMEMH.MergeFrom(KOJOMMBIEEA);
				}
				NJLELAOLJLP.ReadMessage(dLCBBAPMEMH);
				KOJOMMBIEEA = dLCBBAPMEMH;
				break;
			}
			case 42u:
			{
				KHEPAIEFEOO kHEPAIEFEOO = new KHEPAIEFEOO();
				if (NGFMECFFOKH == DGGDPABJBPJ.WitnessParams)
				{
					kHEPAIEFEOO.MergeFrom(JOFALBJKEDA);
				}
				NJLELAOLJLP.ReadMessage(kHEPAIEFEOO);
				JOFALBJKEDA = kHEPAIEFEOO;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDDAFNMPFNI Clone()
	{
		return new CDDAFNMPFNI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DCJEDIECDIK != null)
		{
			num ^= JPHPEOHJEFE.GetHashCode();
		}
		if (KMJFHKHIHJC != PLPKFGMHBGG.LobbyGameNone)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (NGFMECFFOKH == DGGDPABJBPJ.NormalParams)
		{
			num ^= KOJOMMBIEEA.GetHashCode();
		}
		if (NGFMECFFOKH == DGGDPABJBPJ.WitnessParams)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CDDAFNMPFNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.DCJEDIECDIK != null)
		{
			if (DCJEDIECDIK == null)
			{
				JPHPEOHJEFE = new EGLBGLEHHDF();
			}
			JPHPEOHJEFE.MergeFrom(FAGMGGJEEDO.JPHPEOHJEFE);
		}
		if (FAGMGGJEEDO.KMJFHKHIHJC != PLPKFGMHBGG.LobbyGameNone)
		{
			KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
		}
		if (FAGMGGJEEDO.FHGFCABIMMN != 0)
		{
			FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
		}
		switch (FAGMGGJEEDO.MBKODHBGJND)
		{
		case DGGDPABJBPJ.NormalParams:
			if (KOJOMMBIEEA == null)
			{
				KOJOMMBIEEA = new DLCBBAPMEMH();
			}
			KOJOMMBIEEA.MergeFrom(FAGMGGJEEDO.KOJOMMBIEEA);
			break;
		case DGGDPABJBPJ.WitnessParams:
			if (JOFALBJKEDA == null)
			{
				JOFALBJKEDA = new KHEPAIEFEOO();
			}
			JOFALBJKEDA.MergeFrom(FAGMGGJEEDO.JOFALBJKEDA);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DCJEDIECDIK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JPHPEOHJEFE);
		}
		if (KMJFHKHIHJC != PLPKFGMHBGG.LobbyGameNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KMJFHKHIHJC);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (NGFMECFFOKH == DGGDPABJBPJ.NormalParams)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KOJOMMBIEEA);
		}
		if (NGFMECFFOKH == DGGDPABJBPJ.WitnessParams)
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
	public bool Equals(CDDAFNMPFNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(JPHPEOHJEFE, FAGMGGJEEDO.JPHPEOHJEFE))
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DCJEDIECDIK != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(JPHPEOHJEFE);
		}
		if (KMJFHKHIHJC != PLPKFGMHBGG.LobbyGameNone)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)KMJFHKHIHJC);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (NGFMECFFOKH == DGGDPABJBPJ.NormalParams)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(KOJOMMBIEEA);
		}
		if (NGFMECFFOKH == DGGDPABJBPJ.WitnessParams)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(JOFALBJKEDA);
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
		return Equals(FAGMGGJEEDO as CDDAFNMPFNI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MIIKOCJPLKE()
	{
		NGFMECFFOKH = DGGDPABJBPJ.None;
		FICCDEGKLFP = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDDAFNMPFNI()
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
	public CDDAFNMPFNI(CDDAFNMPFNI FAGMGGJEEDO)
		: this()
	{
		DCJEDIECDIK = ((FAGMGGJEEDO.DCJEDIECDIK != null) ? FAGMGGJEEDO.DCJEDIECDIK.Clone() : null);
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		switch (FAGMGGJEEDO.MBKODHBGJND)
		{
		case DGGDPABJBPJ.NormalParams:
			KOJOMMBIEEA = FAGMGGJEEDO.KOJOMMBIEEA.Clone();
			break;
		case DGGDPABJBPJ.WitnessParams:
			JOFALBJKEDA = FAGMGGJEEDO.JOFALBJKEDA.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
