using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AGLOFKAFKHD : IMessage<AGLOFKAFKHD>, IMessage, IEquatable<AGLOFKAFKHD>, IDeepCloneable<AGLOFKAFKHD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AGLOFKAFKHD> MMNJJHHIGGP = new MessageParser<AGLOFKAFKHD>(() => new AGLOFKAFKHD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HPNJOLFHJAM = 1;

	private DPBNLONMJDK COEEJINACAM;

	public const int LDPCLKPCFNJ = 2;

	private DPBNLONMJDK DEHOMECAGFL;

	public const int DCLLFPNDCJF = 3;

	private BLKGNMKEDLH EJGCPAFINAC;

	public const int CHEOJDICDLP = 4;

	private BLKGNMKEDLH FFFOKJHOBGK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AGLOFKAFKHD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(28);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DPBNLONMJDK JEHCLFHJGLC
	{
		get
		{
			return COEEJINACAM;
		}
		set
		{
			COEEJINACAM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DPBNLONMJDK BBPNELMJDOM
	{
		get
		{
			return DEHOMECAGFL;
		}
		set
		{
			DEHOMECAGFL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BLKGNMKEDLH ILLFBEAAJEO
	{
		get
		{
			return EJGCPAFINAC;
		}
		set
		{
			EJGCPAFINAC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BLKGNMKEDLH FNJOCGJDOKN
	{
		get
		{
			return FFFOKJHOBGK;
		}
		set
		{
			FFFOKJHOBGK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGLOFKAFKHD Clone()
	{
		return new AGLOFKAFKHD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AGLOFKAFKHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(JEHCLFHJGLC, FAGMGGJEEDO.JEHCLFHJGLC))
		{
			return false;
		}
		if (!object.Equals(BBPNELMJDOM, FAGMGGJEEDO.BBPNELMJDOM))
		{
			return false;
		}
		if (!object.Equals(ILLFBEAAJEO, FAGMGGJEEDO.ILLFBEAAJEO))
		{
			return false;
		}
		if (!object.Equals(FNJOCGJDOKN, FAGMGGJEEDO.FNJOCGJDOKN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (COEEJINACAM != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(JEHCLFHJGLC);
		}
		if (DEHOMECAGFL != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BBPNELMJDOM);
		}
		if (EJGCPAFINAC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ILLFBEAAJEO);
		}
		if (FFFOKJHOBGK != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(FNJOCGJDOKN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AGLOFKAFKHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.COEEJINACAM != null)
		{
			if (COEEJINACAM == null)
			{
				JEHCLFHJGLC = new DPBNLONMJDK();
			}
			JEHCLFHJGLC.MergeFrom(FAGMGGJEEDO.JEHCLFHJGLC);
		}
		if (FAGMGGJEEDO.DEHOMECAGFL != null)
		{
			if (DEHOMECAGFL == null)
			{
				BBPNELMJDOM = new DPBNLONMJDK();
			}
			BBPNELMJDOM.MergeFrom(FAGMGGJEEDO.BBPNELMJDOM);
		}
		if (FAGMGGJEEDO.EJGCPAFINAC != null)
		{
			if (EJGCPAFINAC == null)
			{
				ILLFBEAAJEO = new BLKGNMKEDLH();
			}
			ILLFBEAAJEO.MergeFrom(FAGMGGJEEDO.ILLFBEAAJEO);
		}
		if (FAGMGGJEEDO.FFFOKJHOBGK != null)
		{
			if (FFFOKJHOBGK == null)
			{
				FNJOCGJDOKN = new BLKGNMKEDLH();
			}
			FNJOCGJDOKN.MergeFrom(FAGMGGJEEDO.FNJOCGJDOKN);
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
		if (COEEJINACAM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JEHCLFHJGLC);
		}
		if (DEHOMECAGFL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BBPNELMJDOM);
		}
		if (EJGCPAFINAC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ILLFBEAAJEO);
		}
		if (FFFOKJHOBGK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FNJOCGJDOKN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				if (COEEJINACAM == null)
				{
					JEHCLFHJGLC = new DPBNLONMJDK();
				}
				NJLELAOLJLP.ReadMessage(JEHCLFHJGLC);
				break;
			case 18u:
				if (DEHOMECAGFL == null)
				{
					BBPNELMJDOM = new DPBNLONMJDK();
				}
				NJLELAOLJLP.ReadMessage(BBPNELMJDOM);
				break;
			case 26u:
				if (EJGCPAFINAC == null)
				{
					ILLFBEAAJEO = new BLKGNMKEDLH();
				}
				NJLELAOLJLP.ReadMessage(ILLFBEAAJEO);
				break;
			case 34u:
				if (FFFOKJHOBGK == null)
				{
					FNJOCGJDOKN = new BLKGNMKEDLH();
				}
				NJLELAOLJLP.ReadMessage(FNJOCGJDOKN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AGLOFKAFKHD);
	}

	public uint KGGCAEPMFHB()
	{
		return 11142u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGLOFKAFKHD()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (COEEJINACAM != null)
		{
			num ^= JEHCLFHJGLC.GetHashCode();
		}
		if (DEHOMECAGFL != null)
		{
			num ^= BBPNELMJDOM.GetHashCode();
		}
		if (EJGCPAFINAC != null)
		{
			num ^= ILLFBEAAJEO.GetHashCode();
		}
		if (FFFOKJHOBGK != null)
		{
			num ^= FNJOCGJDOKN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGLOFKAFKHD(AGLOFKAFKHD FAGMGGJEEDO)
		: this()
	{
		COEEJINACAM = ((FAGMGGJEEDO.COEEJINACAM != null) ? FAGMGGJEEDO.COEEJINACAM.Clone() : null);
		DEHOMECAGFL = ((FAGMGGJEEDO.DEHOMECAGFL != null) ? FAGMGGJEEDO.DEHOMECAGFL.Clone() : null);
		EJGCPAFINAC = ((FAGMGGJEEDO.EJGCPAFINAC != null) ? FAGMGGJEEDO.EJGCPAFINAC.Clone() : null);
		FFFOKJHOBGK = ((FAGMGGJEEDO.FFFOKJHOBGK != null) ? FAGMGGJEEDO.FFFOKJHOBGK.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
