using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ABPEMDLFANE : FNJFJGIKAEC, IMessage<ABPEMDLFANE>, IMessage, IEquatable<ABPEMDLFANE>, IDeepCloneable<ABPEMDLFANE>
{
	private static readonly MessageParser<ABPEMDLFANE> MMNJJHHIGGP = new MessageParser<ABPEMDLFANE>(() => new ABPEMDLFANE());

	public const int IKMAALEJAJO = 1;

	private uint FHNHHMKHFDL;

	public const int CCBNAFCODNB = 2;

	private uint EAGHOAJIIFB;

	public const int DCNILFMJKJN = 3;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int KDNDIOKOEIB = 4;

	private string CCBJIGCMCBH = "";

	[DebuggerNonUserCode]
	public static MessageParser<ABPEMDLFANE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPartyTaskReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NCJEBBJBGDG
	{
		get
		{
			return FHNHHMKHFDL;
		}
		set
		{
			FHNHHMKHFDL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public string NLDIEBOKMDP
	{
		get
		{
			return CCBJIGCMCBH;
		}
		set
		{
			CCBJIGCMCBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint BGDKPFLMGCN => NCJEBBJBGDG;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public string AGIAEBKPEIM => NLDIEBOKMDP;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ABPEMDLFANE);
	}

	[DebuggerNonUserCode]
	public ABPEMDLFANE()
	{
	}

	public override long GetID()
	{
		return NCJEBBJBGDG;
	}

	[DebuggerNonUserCode]
	public ABPEMDLFANE(ABPEMDLFANE FAGMGGJEEDO)
		: this()
	{
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ABPEMDLFANE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NCJEBBJBGDG != 0)
		{
			NCJEBBJBGDG = FAGMGGJEEDO.NCJEBBJBGDG;
		}
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
		}
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		if (FAGMGGJEEDO.NLDIEBOKMDP.Length != 0)
		{
			NLDIEBOKMDP = FAGMGGJEEDO.NLDIEBOKMDP;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ABPEMDLFANE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NCJEBBJBGDG != FAGMGGJEEDO.NCJEBBJBGDG)
		{
			return false;
		}
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (NLDIEBOKMDP != FAGMGGJEEDO.NLDIEBOKMDP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NCJEBBJBGDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCJEBBJBGDG);
		}
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		if (NLDIEBOKMDP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NLDIEBOKMDP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NCJEBBJBGDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NCJEBBJBGDG);
		}
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		if (NLDIEBOKMDP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(NLDIEBOKMDP);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NCJEBBJBGDG != 0)
		{
			num ^= NCJEBBJBGDG.GetHashCode();
		}
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (NLDIEBOKMDP.Length != 0)
		{
			num ^= NLDIEBOKMDP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				NCJEBBJBGDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 34u:
				NLDIEBOKMDP = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ABPEMDLFANE Clone()
	{
		return new ABPEMDLFANE(this);
	}
}
