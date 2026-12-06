using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CGBBELCCDEF : global::LINLNMOMNGG<BMDHOEJOFJO>, IMessage<CGBBELCCDEF>, IMessage, IEquatable<CGBBELCCDEF>, IDeepCloneable<CGBBELCCDEF>
{
	private static readonly MessageParser<CGBBELCCDEF> MMNJJHHIGGP = new MessageParser<CGBBELCCDEF>(() => new CGBBELCCDEF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BMDHOEJOFJO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BMDHOEJOFJO.IDHIIDONIOL);

	private readonly RepeatedField<BMDHOEJOFJO> LOMMLHFDEBO = new RepeatedField<BMDHOEJOFJO>();

	[DebuggerNonUserCode]
	public static MessageParser<CGBBELCCDEF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyNormalNodeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BMDHOEJOFJO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGBBELCCDEF);
	}

	[DebuggerNonUserCode]
	public CGBBELCCDEF()
	{
	}

	[DebuggerNonUserCode]
	public CGBBELCCDEF Clone()
	{
		return new CGBBELCCDEF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(CGBBELCCDEF FAGMGGJEEDO)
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
	public CGBBELCCDEF(CGBBELCCDEF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<BMDHOEJOFJO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CGBBELCCDEF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
