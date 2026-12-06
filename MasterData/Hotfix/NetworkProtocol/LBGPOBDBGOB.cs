using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LBGPOBDBGOB : IMessage<LBGPOBDBGOB>, IMessage, IEquatable<LBGPOBDBGOB>, IDeepCloneable<LBGPOBDBGOB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LBGPOBDBGOB> MMNJJHHIGGP = new MessageParser<LBGPOBDBGOB>(() => new LBGPOBDBGOB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int COPPCPLECKF = 1;

	private FGIDKDGGOOP IHPEBMFCJKG;

	public const int PNEDMGPMIGO = 2;

	private static readonly FieldCodec<NIHMOGFKEDC> NMHJNLHAOGO = FieldCodec.ForMessage(18u, NIHMOGFKEDC.IDHIIDONIOL);

	private readonly RepeatedField<NIHMOGFKEDC> BDCEDMMMJGF = new RepeatedField<NIHMOGFKEDC>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LBGPOBDBGOB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGIDKDGGOOP ACKBJCHJADL
	{
		get
		{
			return IHPEBMFCJKG;
		}
		set
		{
			IHPEBMFCJKG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NIHMOGFKEDC> GMLEIJNCMHN => BDCEDMMMJGF;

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
				if (IHPEBMFCJKG == null)
				{
					ACKBJCHJADL = new FGIDKDGGOOP();
				}
				NJLELAOLJLP.ReadMessage(ACKBJCHJADL);
				break;
			case 18u:
				BDCEDMMMJGF.AddEntriesFrom(ref NJLELAOLJLP, NMHJNLHAOGO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IHPEBMFCJKG != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ACKBJCHJADL);
		}
		BDCEDMMMJGF.WriteTo(ref PIDKCNDGKEF, NMHJNLHAOGO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LBGPOBDBGOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ACKBJCHJADL, FAGMGGJEEDO.ACKBJCHJADL))
		{
			return false;
		}
		if (!BDCEDMMMJGF.Equals(FAGMGGJEEDO.BDCEDMMMJGF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBGPOBDBGOB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IHPEBMFCJKG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACKBJCHJADL);
		}
		num += BDCEDMMMJGF.CalculateSize(NMHJNLHAOGO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LBGPOBDBGOB()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LBGPOBDBGOB(LBGPOBDBGOB FAGMGGJEEDO)
		: this()
	{
		IHPEBMFCJKG = ((FAGMGGJEEDO.IHPEBMFCJKG != null) ? FAGMGGJEEDO.IHPEBMFCJKG.Clone() : null);
		BDCEDMMMJGF = FAGMGGJEEDO.BDCEDMMMJGF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LBGPOBDBGOB Clone()
	{
		return new LBGPOBDBGOB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IHPEBMFCJKG != null)
		{
			num ^= ACKBJCHJADL.GetHashCode();
		}
		num ^= BDCEDMMMJGF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10801u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LBGPOBDBGOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IHPEBMFCJKG != null)
		{
			if (IHPEBMFCJKG == null)
			{
				ACKBJCHJADL = new FGIDKDGGOOP();
			}
			ACKBJCHJADL.MergeFrom(FAGMGGJEEDO.ACKBJCHJADL);
		}
		BDCEDMMMJGF.Add(FAGMGGJEEDO.BDCEDMMMJGF);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
