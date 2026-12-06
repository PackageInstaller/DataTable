using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BGCCKAECDFN : IMessage<BGCCKAECDFN>, IMessage, IEquatable<BGCCKAECDFN>, IDeepCloneable<BGCCKAECDFN>, IBufferMessage
{
	private static readonly MessageParser<BGCCKAECDFN> MMNJJHHIGGP = new MessageParser<BGCCKAECDFN>(() => new BGCCKAECDFN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JGCHFFHFAHI = 1;

	private static readonly FieldCodec<NMHBECAIFPC> OMLKLKGPNEJ = FieldCodec.ForMessage(10u, NMHBECAIFPC.IDHIIDONIOL);

	private readonly RepeatedField<NMHBECAIFPC> JLMALBOLHFH = new RepeatedField<NMHBECAIFPC>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BGCCKAECDFN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(14);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NMHBECAIFPC> CJKGNGFLNOK => JLMALBOLHFH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BGCCKAECDFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JLMALBOLHFH.Add(FAGMGGJEEDO.JLMALBOLHFH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BGCCKAECDFN(BGCCKAECDFN FAGMGGJEEDO)
		: this()
	{
		JLMALBOLHFH = FAGMGGJEEDO.JLMALBOLHFH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BGCCKAECDFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JLMALBOLHFH.Equals(FAGMGGJEEDO.JLMALBOLHFH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BGCCKAECDFN Clone()
	{
		return new BGCCKAECDFN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BGCCKAECDFN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += JLMALBOLHFH.CalculateSize(OMLKLKGPNEJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JLMALBOLHFH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				JLMALBOLHFH.AddEntriesFrom(ref NJLELAOLJLP, OMLKLKGPNEJ);
			}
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JLMALBOLHFH.WriteTo(ref PIDKCNDGKEF, OMLKLKGPNEJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BGCCKAECDFN);
	}
}
