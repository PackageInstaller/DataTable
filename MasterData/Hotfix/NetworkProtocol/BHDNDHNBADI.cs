using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BHDNDHNBADI : IMessage<BHDNDHNBADI>, IMessage, IEquatable<BHDNDHNBADI>, IDeepCloneable<BHDNDHNBADI>, IBufferMessage
{
	private static readonly MessageParser<BHDNDHNBADI> MMNJJHHIGGP = new MessageParser<BHDNDHNBADI>(() => new BHDNDHNBADI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GCILPODIPHL = 1;

	private ANPEJKABBJA KLKDMOPDMKC;

	public const int LMOGNOIOMMJ = 2;

	private static readonly FieldCodec<ANPEJKABBJA> EPLJDLOMLIM = FieldCodec.ForMessage(18u, ANPEJKABBJA.IDHIIDONIOL);

	private readonly RepeatedField<ANPEJKABBJA> KBIMOMECEOM = new RepeatedField<ANPEJKABBJA>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BHDNDHNBADI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(25);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ANPEJKABBJA ELIJACFFMDM
	{
		get
		{
			return KLKDMOPDMKC;
		}
		set
		{
			KLKDMOPDMKC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ANPEJKABBJA> IJHBMDMMFHG => KBIMOMECEOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHDNDHNBADI(BHDNDHNBADI FAGMGGJEEDO)
		: this()
	{
		KLKDMOPDMKC = ((FAGMGGJEEDO.KLKDMOPDMKC != null) ? FAGMGGJEEDO.KLKDMOPDMKC.Clone() : null);
		KBIMOMECEOM = FAGMGGJEEDO.KBIMOMECEOM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BHDNDHNBADI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ELIJACFFMDM, FAGMGGJEEDO.ELIJACFFMDM))
		{
			return false;
		}
		if (!KBIMOMECEOM.Equals(FAGMGGJEEDO.KBIMOMECEOM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (KLKDMOPDMKC == null)
				{
					ELIJACFFMDM = new ANPEJKABBJA();
				}
				NJLELAOLJLP.ReadMessage(ELIJACFFMDM);
				break;
			case 18u:
				KBIMOMECEOM.AddEntriesFrom(ref NJLELAOLJLP, EPLJDLOMLIM);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BHDNDHNBADI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KLKDMOPDMKC != null)
		{
			if (KLKDMOPDMKC == null)
			{
				ELIJACFFMDM = new ANPEJKABBJA();
			}
			ELIJACFFMDM.MergeFrom(FAGMGGJEEDO.ELIJACFFMDM);
		}
		KBIMOMECEOM.Add(FAGMGGJEEDO.KBIMOMECEOM);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHDNDHNBADI()
	{
	}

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
		if (KLKDMOPDMKC != null)
		{
			num ^= ELIJACFFMDM.GetHashCode();
		}
		num ^= KBIMOMECEOM.GetHashCode();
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
	public BHDNDHNBADI Clone()
	{
		return new BHDNDHNBADI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KLKDMOPDMKC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ELIJACFFMDM);
		}
		num += KBIMOMECEOM.CalculateSize(EPLJDLOMLIM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BHDNDHNBADI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KLKDMOPDMKC != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ELIJACFFMDM);
		}
		KBIMOMECEOM.WriteTo(ref PIDKCNDGKEF, EPLJDLOMLIM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
