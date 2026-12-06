using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LJMAPPNJFPP : global::LINLNMOMNGG<ECJFLAPHMHA>, IMessage<LJMAPPNJFPP>, IMessage, IEquatable<LJMAPPNJFPP>, IDeepCloneable<LJMAPPNJFPP>
{
	private static readonly MessageParser<LJMAPPNJFPP> MMNJJHHIGGP = new MessageParser<LJMAPPNJFPP>(() => new LJMAPPNJFPP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ECJFLAPHMHA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ECJFLAPHMHA.IDHIIDONIOL);

	private readonly RepeatedField<ECJFLAPHMHA> LOMMLHFDEBO = new RepeatedField<ECJFLAPHMHA>();

	[DebuggerNonUserCode]
	public static MessageParser<LJMAPPNJFPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterCgReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ECJFLAPHMHA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LJMAPPNJFPP Clone()
	{
		return new LJMAPPNJFPP(this);
	}

	[DebuggerNonUserCode]
	public LJMAPPNJFPP(LJMAPPNJFPP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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

	public override RepeatedField<ECJFLAPHMHA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJMAPPNJFPP);
	}

	[DebuggerNonUserCode]
	public LJMAPPNJFPP()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(LJMAPPNJFPP FAGMGGJEEDO)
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
	public void MergeFrom(LJMAPPNJFPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
