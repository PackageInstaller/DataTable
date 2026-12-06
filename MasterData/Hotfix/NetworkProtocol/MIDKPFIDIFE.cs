using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MIDKPFIDIFE : IMessage<MIDKPFIDIFE>, IMessage, IEquatable<MIDKPFIDIFE>, IDeepCloneable<MIDKPFIDIFE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MIDKPFIDIFE> MMNJJHHIGGP = new MessageParser<MIDKPFIDIFE>(() => new MIDKPFIDIFE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OLELFKJAJEO = 1;

	private HOPJKOJOIEB LIFKCPAMMNO;

	public const int JMCJEGIBDFJ = 2;

	private HOPJKOJOIEB ENNAGGKPKNC;

	public const int MGIPKBAKJMM = 3;

	private static readonly FieldCodec<BKBMMNHAGGG> KNLFIAAJKIL = FieldCodec.ForMessage(26u, BKBMMNHAGGG.IDHIIDONIOL);

	private readonly RepeatedField<BKBMMNHAGGG> KJCCFJKIIFD = new RepeatedField<BKBMMNHAGGG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MIDKPFIDIFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(77);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HOPJKOJOIEB HJPKPEDKABM
	{
		get
		{
			return LIFKCPAMMNO;
		}
		set
		{
			LIFKCPAMMNO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HOPJKOJOIEB HOHEIBLEKPC
	{
		get
		{
			return ENNAGGKPKNC;
		}
		set
		{
			ENNAGGKPKNC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<BKBMMNHAGGG> PNGPILPPAPC => KJCCFJKIIFD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LIFKCPAMMNO != null)
		{
			num ^= HJPKPEDKABM.GetHashCode();
		}
		if (ENNAGGKPKNC != null)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		num ^= KJCCFJKIIFD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MIDKPFIDIFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LIFKCPAMMNO != null)
		{
			if (LIFKCPAMMNO == null)
			{
				HJPKPEDKABM = new HOPJKOJOIEB();
			}
			HJPKPEDKABM.MergeFrom(FAGMGGJEEDO.HJPKPEDKABM);
		}
		if (FAGMGGJEEDO.ENNAGGKPKNC != null)
		{
			if (ENNAGGKPKNC == null)
			{
				HOHEIBLEKPC = new HOPJKOJOIEB();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
		}
		KJCCFJKIIFD.Add(FAGMGGJEEDO.KJCCFJKIIFD);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MIDKPFIDIFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(HJPKPEDKABM, FAGMGGJEEDO.HJPKPEDKABM))
		{
			return false;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (!KJCCFJKIIFD.Equals(FAGMGGJEEDO.KJCCFJKIIFD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LIFKCPAMMNO != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(HJPKPEDKABM);
		}
		if (ENNAGGKPKNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		KJCCFJKIIFD.WriteTo(ref PIDKCNDGKEF, KNLFIAAJKIL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIDKPFIDIFE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MIDKPFIDIFE(MIDKPFIDIFE FAGMGGJEEDO)
		: this()
	{
		LIFKCPAMMNO = ((FAGMGGJEEDO.LIFKCPAMMNO != null) ? FAGMGGJEEDO.LIFKCPAMMNO.Clone() : null);
		ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
		KJCCFJKIIFD = FAGMGGJEEDO.KJCCFJKIIFD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				if (LIFKCPAMMNO == null)
				{
					HJPKPEDKABM = new HOPJKOJOIEB();
				}
				NJLELAOLJLP.ReadMessage(HJPKPEDKABM);
				break;
			case 18u:
				if (ENNAGGKPKNC == null)
				{
					HOHEIBLEKPC = new HOPJKOJOIEB();
				}
				NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
				break;
			case 26u:
				KJCCFJKIIFD.AddEntriesFrom(ref NJLELAOLJLP, KNLFIAAJKIL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 26047u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MIDKPFIDIFE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LIFKCPAMMNO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HJPKPEDKABM);
		}
		if (ENNAGGKPKNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		num += KJCCFJKIIFD.CalculateSize(KNLFIAAJKIL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MIDKPFIDIFE Clone()
	{
		return new MIDKPFIDIFE(this);
	}
}
