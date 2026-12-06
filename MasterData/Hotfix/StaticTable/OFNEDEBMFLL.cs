using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OFNEDEBMFLL : global::LINLNMOMNGG<KJCHAEBHHIM>, IMessage<OFNEDEBMFLL>, IMessage, IEquatable<OFNEDEBMFLL>, IDeepCloneable<OFNEDEBMFLL>
{
	private static readonly MessageParser<OFNEDEBMFLL> MMNJJHHIGGP = new MessageParser<OFNEDEBMFLL>(() => new OFNEDEBMFLL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KJCHAEBHHIM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KJCHAEBHHIM.IDHIIDONIOL);

	private readonly RepeatedField<KJCHAEBHHIM> LOMMLHFDEBO = new RepeatedField<KJCHAEBHHIM>();

	[DebuggerNonUserCode]
	public static MessageParser<OFNEDEBMFLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KJCHAEBHHIM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFNEDEBMFLL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OFNEDEBMFLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OFNEDEBMFLL()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OFNEDEBMFLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOMMLHFDEBO.Equals(FAGMGGJEEDO.LOMMLHFDEBO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OFNEDEBMFLL Clone()
	{
		return new OFNEDEBMFLL(this);
	}

	[DebuggerNonUserCode]
	public OFNEDEBMFLL(OFNEDEBMFLL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<KJCHAEBHHIM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LOMMLHFDEBO.AddEntriesFrom(NJLELAOLJLP, IKCNIGOHBDJ);
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
