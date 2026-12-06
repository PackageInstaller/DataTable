using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JOEDHCDJOEH : IMessage<JOEDHCDJOEH>, IMessage, IEquatable<JOEDHCDJOEH>, IDeepCloneable<JOEDHCDJOEH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JOEDHCDJOEH> MMNJJHHIGGP = new MessageParser<JOEDHCDJOEH>(() => new JOEDHCDJOEH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JEGADOOBOKO = 1;

	private static readonly FieldCodec<EPLKCCAFIED.PECCMABEDCK.LHCLHPAHAON> AIOIDNAHNAH = FieldCodec.ForMessage(10u, EPLKCCAFIED.PECCMABEDCK.LHCLHPAHAON.IDHIIDONIOL);

	private readonly RepeatedField<EPLKCCAFIED.PECCMABEDCK.LHCLHPAHAON> NIGDEKJCPHG = new RepeatedField<EPLKCCAFIED.PECCMABEDCK.LHCLHPAHAON>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JOEDHCDJOEH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => AsyncPvpReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EPLKCCAFIED.PECCMABEDCK.LHCLHPAHAON> LKOLGBFGPFJ => NIGDEKJCPHG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NIGDEKJCPHG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOEDHCDJOEH Clone()
	{
		return new JOEDHCDJOEH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JOEDHCDJOEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NIGDEKJCPHG.Equals(FAGMGGJEEDO.NIGDEKJCPHG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOEDHCDJOEH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 22954u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NIGDEKJCPHG.WriteTo(ref PIDKCNDGKEF, AIOIDNAHNAH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += NIGDEKJCPHG.CalculateSize(AIOIDNAHNAH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JOEDHCDJOEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NIGDEKJCPHG.Add(FAGMGGJEEDO.NIGDEKJCPHG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOEDHCDJOEH(JOEDHCDJOEH FAGMGGJEEDO)
		: this()
	{
		NIGDEKJCPHG = FAGMGGJEEDO.NIGDEKJCPHG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				NIGDEKJCPHG.AddEntriesFrom(ref NJLELAOLJLP, AIOIDNAHNAH);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOEDHCDJOEH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
