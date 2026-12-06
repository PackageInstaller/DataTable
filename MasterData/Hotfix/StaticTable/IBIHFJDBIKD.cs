using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IBIHFJDBIKD : global::LINLNMOMNGG<PMOGLJBMKBB>, IMessage<IBIHFJDBIKD>, IMessage, IEquatable<IBIHFJDBIKD>, IDeepCloneable<IBIHFJDBIKD>
{
	private static readonly MessageParser<IBIHFJDBIKD> MMNJJHHIGGP = new MessageParser<IBIHFJDBIKD>(() => new IBIHFJDBIKD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PMOGLJBMKBB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PMOGLJBMKBB.IDHIIDONIOL);

	private readonly RepeatedField<PMOGLJBMKBB> LOMMLHFDEBO = new RepeatedField<PMOGLJBMKBB>();

	[DebuggerNonUserCode]
	public static MessageParser<IBIHFJDBIKD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSystemQuestAchievementReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PMOGLJBMKBB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IBIHFJDBIKD Clone()
	{
		return new IBIHFJDBIKD(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public IBIHFJDBIKD()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBIHFJDBIKD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IBIHFJDBIKD(IBIHFJDBIKD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(IBIHFJDBIKD FAGMGGJEEDO)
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

	public override RepeatedField<PMOGLJBMKBB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IBIHFJDBIKD FAGMGGJEEDO)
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
}
