using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KPIBIEJGKKH : global::LINLNMOMNGG<NKAKBHCEGCP>, IMessage<KPIBIEJGKKH>, IMessage, IEquatable<KPIBIEJGKKH>, IDeepCloneable<KPIBIEJGKKH>
{
	private static readonly MessageParser<KPIBIEJGKKH> MMNJJHHIGGP = new MessageParser<KPIBIEJGKKH>(() => new KPIBIEJGKKH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NKAKBHCEGCP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NKAKBHCEGCP.IDHIIDONIOL);

	private readonly RepeatedField<NKAKBHCEGCP> LOMMLHFDEBO = new RepeatedField<NKAKBHCEGCP>();

	[DebuggerNonUserCode]
	public static MessageParser<KPIBIEJGKKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventTextReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NKAKBHCEGCP> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<NKAKBHCEGCP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KPIBIEJGKKH FAGMGGJEEDO)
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
	public bool Equals(KPIBIEJGKKH FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KPIBIEJGKKH);
	}

	[DebuggerNonUserCode]
	public KPIBIEJGKKH Clone()
	{
		return new KPIBIEJGKKH(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KPIBIEJGKKH(KPIBIEJGKKH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public KPIBIEJGKKH()
	{
	}
}
