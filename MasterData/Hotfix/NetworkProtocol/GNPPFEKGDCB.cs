using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GNPPFEKGDCB : IMessage<GNPPFEKGDCB>, IMessage, IEquatable<GNPPFEKGDCB>, IDeepCloneable<GNPPFEKGDCB>, IBufferMessage
{
	private static readonly MessageParser<GNPPFEKGDCB> MMNJJHHIGGP = new MessageParser<GNPPFEKGDCB>(() => new GNPPFEKGDCB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JBLHCLFAPIF = 1;

	private KIBHIIEOPFP EAHDEDFHPBN;

	public const int LPPMEMMEFKB = 2;

	private KIBHIIEOPFP LKHNBCHFIII;

	public const int GBECBDGGJMF = 3;

	private AGEJFIGHBPK GIBNBHGLICC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GNPPFEKGDCB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(48);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KIBHIIEOPFP KOBIOHGJMEI
	{
		get
		{
			return EAHDEDFHPBN;
		}
		set
		{
			EAHDEDFHPBN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KIBHIIEOPFP CDADGBPPFIL
	{
		get
		{
			return LKHNBCHFIII;
		}
		set
		{
			LKHNBCHFIII = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AGEJFIGHBPK EPPABEKNHEO
	{
		get
		{
			return GIBNBHGLICC;
		}
		set
		{
			GIBNBHGLICC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GNPPFEKGDCB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(KOBIOHGJMEI, FAGMGGJEEDO.KOBIOHGJMEI))
		{
			return false;
		}
		if (!object.Equals(CDADGBPPFIL, FAGMGGJEEDO.CDADGBPPFIL))
		{
			return false;
		}
		if (!object.Equals(EPPABEKNHEO, FAGMGGJEEDO.EPPABEKNHEO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EAHDEDFHPBN != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(KOBIOHGJMEI);
		}
		if (LKHNBCHFIII != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(CDADGBPPFIL);
		}
		if (GIBNBHGLICC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(EPPABEKNHEO);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GNPPFEKGDCB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNPPFEKGDCB()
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
		if (EAHDEDFHPBN != null)
		{
			num ^= KOBIOHGJMEI.GetHashCode();
		}
		if (LKHNBCHFIII != null)
		{
			num ^= CDADGBPPFIL.GetHashCode();
		}
		if (GIBNBHGLICC != null)
		{
			num ^= EPPABEKNHEO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNPPFEKGDCB Clone()
	{
		return new GNPPFEKGDCB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EAHDEDFHPBN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KOBIOHGJMEI);
		}
		if (LKHNBCHFIII != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CDADGBPPFIL);
		}
		if (GIBNBHGLICC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EPPABEKNHEO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GNPPFEKGDCB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EAHDEDFHPBN != null)
		{
			if (EAHDEDFHPBN == null)
			{
				KOBIOHGJMEI = new KIBHIIEOPFP();
			}
			KOBIOHGJMEI.MergeFrom(FAGMGGJEEDO.KOBIOHGJMEI);
		}
		if (FAGMGGJEEDO.LKHNBCHFIII != null)
		{
			if (LKHNBCHFIII == null)
			{
				CDADGBPPFIL = new KIBHIIEOPFP();
			}
			CDADGBPPFIL.MergeFrom(FAGMGGJEEDO.CDADGBPPFIL);
		}
		if (FAGMGGJEEDO.GIBNBHGLICC != null)
		{
			if (GIBNBHGLICC == null)
			{
				EPPABEKNHEO = new AGEJFIGHBPK();
			}
			EPPABEKNHEO.MergeFrom(FAGMGGJEEDO.EPPABEKNHEO);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNPPFEKGDCB(GNPPFEKGDCB FAGMGGJEEDO)
		: this()
	{
		EAHDEDFHPBN = ((FAGMGGJEEDO.EAHDEDFHPBN != null) ? FAGMGGJEEDO.EAHDEDFHPBN.Clone() : null);
		LKHNBCHFIII = ((FAGMGGJEEDO.LKHNBCHFIII != null) ? FAGMGGJEEDO.LKHNBCHFIII.Clone() : null);
		GIBNBHGLICC = ((FAGMGGJEEDO.GIBNBHGLICC != null) ? FAGMGGJEEDO.GIBNBHGLICC.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (EAHDEDFHPBN == null)
				{
					KOBIOHGJMEI = new KIBHIIEOPFP();
				}
				NJLELAOLJLP.ReadMessage(KOBIOHGJMEI);
				break;
			case 18u:
				if (LKHNBCHFIII == null)
				{
					CDADGBPPFIL = new KIBHIIEOPFP();
				}
				NJLELAOLJLP.ReadMessage(CDADGBPPFIL);
				break;
			case 26u:
				if (GIBNBHGLICC == null)
				{
					EPPABEKNHEO = new AGEJFIGHBPK();
				}
				NJLELAOLJLP.ReadMessage(EPPABEKNHEO);
				break;
			}
		}
	}
}
