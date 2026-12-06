using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OJMPNELDOIE : IMessage<OJMPNELDOIE>, IMessage, IEquatable<OJMPNELDOIE>, IDeepCloneable<OJMPNELDOIE>, IBufferMessage
{
	public enum HENKAKKHICA
	{
		None,
		Shop,
		Guns
	}

	private static readonly MessageParser<OJMPNELDOIE> MMNJJHHIGGP = new MessageParser<OJMPNELDOIE>(() => new OJMPNELDOIE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FKEALLLPKMK = 1;

	public const int LKPBJFDBGIJ = 2;

	private object PNAEENDMOFE;

	private HENKAKKHICA CEBLGFIIJEF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OJMPNELDOIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IKNNCJCEMKE FLJMCLFIJNB
	{
		get
		{
			if (CEBLGFIIJEF != HENKAKKHICA.Shop)
			{
				return null;
			}
			return (IKNNCJCEMKE)PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
			CEBLGFIIJEF = ((value != null) ? HENKAKKHICA.Shop : HENKAKKHICA.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LNOKDPNONPM NNLNCDFHMCM
	{
		get
		{
			if (CEBLGFIIJEF != HENKAKKHICA.Guns)
			{
				return null;
			}
			return (LNOKDPNONPM)PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
			CEBLGFIIJEF = ((value != null) ? HENKAKKHICA.Guns : HENKAKKHICA.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HENKAKKHICA NMECDGCELDA => CEBLGFIIJEF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CEBLGFIIJEF == HENKAKKHICA.Shop)
		{
			num ^= FLJMCLFIJNB.GetHashCode();
		}
		if (CEBLGFIIJEF == HENKAKKHICA.Guns)
		{
			num ^= NNLNCDFHMCM.GetHashCode();
		}
		num ^= (int)CEBLGFIIJEF;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OJMPNELDOIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.NMECDGCELDA)
		{
		case HENKAKKHICA.Shop:
			if (FLJMCLFIJNB == null)
			{
				FLJMCLFIJNB = new IKNNCJCEMKE();
			}
			FLJMCLFIJNB.MergeFrom(FAGMGGJEEDO.FLJMCLFIJNB);
			break;
		case HENKAKKHICA.Guns:
			if (NNLNCDFHMCM == null)
			{
				NNLNCDFHMCM = new LNOKDPNONPM();
			}
			NNLNCDFHMCM.MergeFrom(FAGMGGJEEDO.NNLNCDFHMCM);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CEBLGFIIJEF == HENKAKKHICA.Shop)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(FLJMCLFIJNB);
		}
		if (CEBLGFIIJEF == HENKAKKHICA.Guns)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NNLNCDFHMCM);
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
		return Equals(FAGMGGJEEDO as OJMPNELDOIE);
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
				IKNNCJCEMKE iKNNCJCEMKE = new IKNNCJCEMKE();
				if (CEBLGFIIJEF == HENKAKKHICA.Shop)
				{
					iKNNCJCEMKE.MergeFrom(FLJMCLFIJNB);
				}
				NJLELAOLJLP.ReadMessage(iKNNCJCEMKE);
				FLJMCLFIJNB = iKNNCJCEMKE;
				break;
			}
			case 18u:
			{
				LNOKDPNONPM lNOKDPNONPM = new LNOKDPNONPM();
				if (CEBLGFIIJEF == HENKAKKHICA.Guns)
				{
					lNOKDPNONPM.MergeFrom(NNLNCDFHMCM);
				}
				NJLELAOLJLP.ReadMessage(lNOKDPNONPM);
				NNLNCDFHMCM = lNOKDPNONPM;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void FIBFCHJMAOJ()
	{
		CEBLGFIIJEF = HENKAKKHICA.None;
		PNAEENDMOFE = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJMPNELDOIE()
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
	public int CalculateSize()
	{
		int num = 0;
		if (CEBLGFIIJEF == HENKAKKHICA.Shop)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FLJMCLFIJNB);
		}
		if (CEBLGFIIJEF == HENKAKKHICA.Guns)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NNLNCDFHMCM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJMPNELDOIE(OJMPNELDOIE FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.NMECDGCELDA)
		{
		case HENKAKKHICA.Shop:
			FLJMCLFIJNB = FAGMGGJEEDO.FLJMCLFIJNB.Clone();
			break;
		case HENKAKKHICA.Guns:
			NNLNCDFHMCM = FAGMGGJEEDO.NNLNCDFHMCM.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJMPNELDOIE Clone()
	{
		return new OJMPNELDOIE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OJMPNELDOIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(FLJMCLFIJNB, FAGMGGJEEDO.FLJMCLFIJNB))
		{
			return false;
		}
		if (!object.Equals(NNLNCDFHMCM, FAGMGGJEEDO.NNLNCDFHMCM))
		{
			return false;
		}
		if (NMECDGCELDA != FAGMGGJEEDO.NMECDGCELDA)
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
	public override string ToString()
	{
		return string.Empty;
	}
}
