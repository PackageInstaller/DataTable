using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JKFEIFOCHBG : global::LINLNMOMNGG<JHEPKEMFDEH>, IMessage<JKFEIFOCHBG>, IMessage, IEquatable<JKFEIFOCHBG>, IDeepCloneable<JKFEIFOCHBG>
{
	private static readonly MessageParser<JKFEIFOCHBG> MMNJJHHIGGP = new MessageParser<JKFEIFOCHBG>(() => new JKFEIFOCHBG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JHEPKEMFDEH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JHEPKEMFDEH.IDHIIDONIOL);

	private readonly RepeatedField<JHEPKEMFDEH> LOMMLHFDEBO = new RepeatedField<JHEPKEMFDEH>();

	[DebuggerNonUserCode]
	public static MessageParser<JKFEIFOCHBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ExStageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JHEPKEMFDEH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JKFEIFOCHBG()
	{
	}

	[DebuggerNonUserCode]
	public JKFEIFOCHBG Clone()
	{
		return new JKFEIFOCHBG(this);
	}

	public override RepeatedField<JHEPKEMFDEH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public JKFEIFOCHBG(JKFEIFOCHBG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(JKFEIFOCHBG FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKFEIFOCHBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKFEIFOCHBG);
	}
}
