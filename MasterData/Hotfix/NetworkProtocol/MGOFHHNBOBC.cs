using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MGOFHHNBOBC : IMessage<MGOFHHNBOBC>, IMessage, IEquatable<MGOFHHNBOBC>, IDeepCloneable<MGOFHHNBOBC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MGOFHHNBOBC> MMNJJHHIGGP = new MessageParser<MGOFHHNBOBC>(() => new MGOFHHNBOBC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PLFJNGDNNKK = 1;

	private static readonly FieldCodec<uint> OBLHFPHALCP = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> AKNMKJBIIAG = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MGOFHHNBOBC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(55);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PFJDPKLMFBG => AKNMKJBIIAG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				AKNMKJBIIAG.AddEntriesFrom(ref NJLELAOLJLP, OBLHFPHALCP);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MGOFHHNBOBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AKNMKJBIIAG.Add(FAGMGGJEEDO.AKNMKJBIIAG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public MGOFHHNBOBC(MGOFHHNBOBC FAGMGGJEEDO)
		: this()
	{
		AKNMKJBIIAG = FAGMGGJEEDO.AKNMKJBIIAG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MGOFHHNBOBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AKNMKJBIIAG.Equals(FAGMGGJEEDO.AKNMKJBIIAG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AKNMKJBIIAG.WriteTo(ref PIDKCNDGKEF, OBLHFPHALCP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGOFHHNBOBC Clone()
	{
		return new MGOFHHNBOBC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MGOFHHNBOBC()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 29010u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AKNMKJBIIAG.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += AKNMKJBIIAG.CalculateSize(OBLHFPHALCP);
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
		return Equals(FAGMGGJEEDO as MGOFHHNBOBC);
	}
}
