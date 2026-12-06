using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ONOICFNKFBB : global::LINLNMOMNGG<FCHBBIOKNLE>, IMessage<ONOICFNKFBB>, IMessage, IEquatable<ONOICFNKFBB>, IDeepCloneable<ONOICFNKFBB>
{
	private static readonly MessageParser<ONOICFNKFBB> MMNJJHHIGGP = new MessageParser<ONOICFNKFBB>(() => new ONOICFNKFBB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FCHBBIOKNLE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FCHBBIOKNLE.IDHIIDONIOL);

	private readonly RepeatedField<FCHBBIOKNLE> LOMMLHFDEBO = new RepeatedField<FCHBBIOKNLE>();

	[DebuggerNonUserCode]
	public static MessageParser<ONOICFNKFBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPartySectionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FCHBBIOKNLE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ONOICFNKFBB(ONOICFNKFBB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<FCHBBIOKNLE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(ONOICFNKFBB FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as ONOICFNKFBB);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ONOICFNKFBB()
	{
	}

	[DebuggerNonUserCode]
	public ONOICFNKFBB Clone()
	{
		return new ONOICFNKFBB(this);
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
	public void MergeFrom(ONOICFNKFBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
