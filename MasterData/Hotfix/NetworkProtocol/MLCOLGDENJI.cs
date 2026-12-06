using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MLCOLGDENJI : IMessage<MLCOLGDENJI>, IMessage, IEquatable<MLCOLGDENJI>, IDeepCloneable<MLCOLGDENJI>, IBufferMessage
{
	private static readonly MessageParser<MLCOLGDENJI> MMNJJHHIGGP = new MessageParser<MLCOLGDENJI>(() => new MLCOLGDENJI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HOJDKOOFPGG = 1;

	private static readonly FieldCodec<KFAOLLJDPMP> NBMGBCIFMMH = FieldCodec.ForMessage(10u, KFAOLLJDPMP.IDHIIDONIOL);

	private readonly RepeatedField<KFAOLLJDPMP> GMJGPPIPBAE = new RepeatedField<KFAOLLJDPMP>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MLCOLGDENJI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(16);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KFAOLLJDPMP> HJKAFBFMGDM => GMJGPPIPBAE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MLCOLGDENJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GMJGPPIPBAE.Equals(FAGMGGJEEDO.GMJGPPIPBAE))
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
		GMJGPPIPBAE.WriteTo(ref PIDKCNDGKEF, NBMGBCIFMMH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GMJGPPIPBAE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MLCOLGDENJI Clone()
	{
		return new MLCOLGDENJI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				GMJGPPIPBAE.AddEntriesFrom(ref NJLELAOLJLP, NBMGBCIFMMH);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MLCOLGDENJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GMJGPPIPBAE.Add(FAGMGGJEEDO.GMJGPPIPBAE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += GMJGPPIPBAE.CalculateSize(NBMGBCIFMMH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLCOLGDENJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MLCOLGDENJI(MLCOLGDENJI FAGMGGJEEDO)
		: this()
	{
		GMJGPPIPBAE = FAGMGGJEEDO.GMJGPPIPBAE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MLCOLGDENJI()
	{
	}
}
