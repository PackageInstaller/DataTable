using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LJPBBENAHMF : IMessage<LJPBBENAHMF>, IMessage, IEquatable<LJPBBENAHMF>, IDeepCloneable<LJPBBENAHMF>, IBufferMessage
{
	private static readonly MessageParser<LJPBBENAHMF> MMNJJHHIGGP = new MessageParser<LJPBBENAHMF>(() => new LJPBBENAHMF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JKDIFLCEFCE = 1;

	private NCMNHIBNDBE AJCAOLCPKLJ;

	public const int MLOJNCGACPL = 2;

	private static readonly FieldCodec<DCIHPCCOFOJ> IKDNGMHNFMM = FieldCodec.ForMessage(18u, DCIHPCCOFOJ.IDHIIDONIOL);

	private readonly RepeatedField<DCIHPCCOFOJ> PBPALJAHBHP = new RepeatedField<DCIHPCCOFOJ>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LJPBBENAHMF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneDbReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NCMNHIBNDBE BDFOCHGIHLA
	{
		get
		{
			return AJCAOLCPKLJ;
		}
		set
		{
			AJCAOLCPKLJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<DCIHPCCOFOJ> MNNKBJFLKEN => PBPALJAHBHP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (AJCAOLCPKLJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BDFOCHGIHLA);
		}
		num += PBPALJAHBHP.CalculateSize(IKDNGMHNFMM);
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
	public LJPBBENAHMF(LJPBBENAHMF FAGMGGJEEDO)
		: this()
	{
		AJCAOLCPKLJ = ((FAGMGGJEEDO.AJCAOLCPKLJ != null) ? FAGMGGJEEDO.AJCAOLCPKLJ.Clone() : null);
		PBPALJAHBHP = FAGMGGJEEDO.PBPALJAHBHP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AJCAOLCPKLJ != null)
		{
			num ^= BDFOCHGIHLA.GetHashCode();
		}
		num ^= PBPALJAHBHP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LJPBBENAHMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BDFOCHGIHLA, FAGMGGJEEDO.BDFOCHGIHLA))
		{
			return false;
		}
		if (!PBPALJAHBHP.Equals(FAGMGGJEEDO.PBPALJAHBHP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LJPBBENAHMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.AJCAOLCPKLJ != null)
		{
			if (AJCAOLCPKLJ == null)
			{
				BDFOCHGIHLA = new NCMNHIBNDBE();
			}
			BDFOCHGIHLA.MergeFrom(FAGMGGJEEDO.BDFOCHGIHLA);
		}
		PBPALJAHBHP.Add(FAGMGGJEEDO.PBPALJAHBHP);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJPBBENAHMF Clone()
	{
		return new LJPBBENAHMF(this);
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
				if (AJCAOLCPKLJ == null)
				{
					BDFOCHGIHLA = new NCMNHIBNDBE();
				}
				NJLELAOLJLP.ReadMessage(BDFOCHGIHLA);
				break;
			case 18u:
				PBPALJAHBHP.AddEntriesFrom(ref NJLELAOLJLP, IKDNGMHNFMM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJPBBENAHMF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJPBBENAHMF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (AJCAOLCPKLJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(BDFOCHGIHLA);
		}
		PBPALJAHBHP.WriteTo(ref PIDKCNDGKEF, IKDNGMHNFMM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public override string ToString()
	{
		return string.Empty;
	}
}
