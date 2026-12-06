using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LBLIACHIGGN : global::LINLNMOMNGG<NCKCOELMFJL>, IMessage<LBLIACHIGGN>, IMessage, IEquatable<LBLIACHIGGN>, IDeepCloneable<LBLIACHIGGN>
{
	private static readonly MessageParser<LBLIACHIGGN> MMNJJHHIGGP = new MessageParser<LBLIACHIGGN>(() => new LBLIACHIGGN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NCKCOELMFJL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NCKCOELMFJL.IDHIIDONIOL);

	private readonly RepeatedField<NCKCOELMFJL> LOMMLHFDEBO = new RepeatedField<NCKCOELMFJL>();

	[DebuggerNonUserCode]
	public static MessageParser<LBLIACHIGGN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NCKCOELMFJL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LBLIACHIGGN()
	{
	}

	[DebuggerNonUserCode]
	public LBLIACHIGGN(LBLIACHIGGN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBLIACHIGGN);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LBLIACHIGGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(LBLIACHIGGN FAGMGGJEEDO)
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
	public LBLIACHIGGN Clone()
	{
		return new LBLIACHIGGN(this);
	}

	public override RepeatedField<NCKCOELMFJL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
