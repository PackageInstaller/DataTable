using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FOPCCKBGNGJ : IMessage<FOPCCKBGNGJ>, IMessage, IEquatable<FOPCCKBGNGJ>, IDeepCloneable<FOPCCKBGNGJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FOPCCKBGNGJ> MMNJJHHIGGP = new MessageParser<FOPCCKBGNGJ>(() => new FOPCCKBGNGJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DKBCANONLKC = 1;

	private static readonly FieldCodec<uint> IHPILGNFHEG = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> MBDANGIIGMJ = new RepeatedField<uint>();

	public const int PLFJNGDNNKK = 2;

	private static readonly FieldCodec<uint> OBLHFPHALCP = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> AKNMKJBIIAG = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FOPCCKBGNGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(62);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> JAPKGJOGGIM => MBDANGIIGMJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PFJDPKLMFBG => AKNMKJBIIAG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MBDANGIIGMJ.GetHashCode();
		num ^= AKNMKJBIIAG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
			case 8u:
			case 10u:
				MBDANGIIGMJ.AddEntriesFrom(ref NJLELAOLJLP, IHPILGNFHEG);
				break;
			case 16u:
			case 18u:
				AKNMKJBIIAG.AddEntriesFrom(ref NJLELAOLJLP, OBLHFPHALCP);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FOPCCKBGNGJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += MBDANGIIGMJ.CalculateSize(IHPILGNFHEG);
		num += AKNMKJBIIAG.CalculateSize(OBLHFPHALCP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOPCCKBGNGJ(FOPCCKBGNGJ FAGMGGJEEDO)
		: this()
	{
		MBDANGIIGMJ = FAGMGGJEEDO.MBDANGIIGMJ.Clone();
		AKNMKJBIIAG = FAGMGGJEEDO.AKNMKJBIIAG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOPCCKBGNGJ Clone()
	{
		return new FOPCCKBGNGJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MBDANGIIGMJ.WriteTo(ref PIDKCNDGKEF, IHPILGNFHEG);
		AKNMKJBIIAG.WriteTo(ref PIDKCNDGKEF, OBLHFPHALCP);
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
	public bool Equals(FOPCCKBGNGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MBDANGIIGMJ.Equals(FAGMGGJEEDO.MBDANGIIGMJ))
		{
			return false;
		}
		if (!AKNMKJBIIAG.Equals(FAGMGGJEEDO.AKNMKJBIIAG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FOPCCKBGNGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MBDANGIIGMJ.Add(FAGMGGJEEDO.MBDANGIIGMJ);
			AKNMKJBIIAG.Add(FAGMGGJEEDO.AKNMKJBIIAG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOPCCKBGNGJ()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 29014u;
	}
}
