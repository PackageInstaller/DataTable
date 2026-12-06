using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FBJOJPDBNKP : global::LINLNMOMNGG<AAJCCHDCPLN>, IMessage<FBJOJPDBNKP>, IMessage, IEquatable<FBJOJPDBNKP>, IDeepCloneable<FBJOJPDBNKP>
{
	private static readonly MessageParser<FBJOJPDBNKP> MMNJJHHIGGP = new MessageParser<FBJOJPDBNKP>(() => new FBJOJPDBNKP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AAJCCHDCPLN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AAJCCHDCPLN.IDHIIDONIOL);

	private readonly RepeatedField<AAJCCHDCPLN> LOMMLHFDEBO = new RepeatedField<AAJCCHDCPLN>();

	[DebuggerNonUserCode]
	public static MessageParser<FBJOJPDBNKP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTutorialGroupReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AAJCCHDCPLN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(FBJOJPDBNKP FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBJOJPDBNKP);
	}

	[DebuggerNonUserCode]
	public FBJOJPDBNKP Clone()
	{
		return new FBJOJPDBNKP(this);
	}

	[DebuggerNonUserCode]
	public FBJOJPDBNKP()
	{
	}

	public override RepeatedField<AAJCCHDCPLN> GHMPEKMPECH()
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
	public FBJOJPDBNKP(FBJOJPDBNKP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void MergeFrom(FBJOJPDBNKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
