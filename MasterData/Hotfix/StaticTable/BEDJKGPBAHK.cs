using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BEDJKGPBAHK : global::LINLNMOMNGG<BAJIEMLOMEL>, IMessage<BEDJKGPBAHK>, IMessage, IEquatable<BEDJKGPBAHK>, IDeepCloneable<BEDJKGPBAHK>
{
	private static readonly MessageParser<BEDJKGPBAHK> MMNJJHHIGGP = new MessageParser<BEDJKGPBAHK>(() => new BEDJKGPBAHK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BAJIEMLOMEL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BAJIEMLOMEL.IDHIIDONIOL);

	private readonly RepeatedField<BAJIEMLOMEL> LOMMLHFDEBO = new RepeatedField<BAJIEMLOMEL>();

	[DebuggerNonUserCode]
	public static MessageParser<BEDJKGPBAHK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageSubTriggerReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BAJIEMLOMEL> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<BAJIEMLOMEL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(BEDJKGPBAHK FAGMGGJEEDO)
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
	public BEDJKGPBAHK(BEDJKGPBAHK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public BEDJKGPBAHK Clone()
	{
		return new BEDJKGPBAHK(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public void MergeFrom(BEDJKGPBAHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEDJKGPBAHK);
	}

	[DebuggerNonUserCode]
	public BEDJKGPBAHK()
	{
	}
}
