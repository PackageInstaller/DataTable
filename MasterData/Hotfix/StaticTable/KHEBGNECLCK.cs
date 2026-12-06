using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KHEBGNECLCK : global::LINLNMOMNGG<PKIOLEODKOH>, IMessage<KHEBGNECLCK>, IMessage, IEquatable<KHEBGNECLCK>, IDeepCloneable<KHEBGNECLCK>
{
	private static readonly MessageParser<KHEBGNECLCK> MMNJJHHIGGP = new MessageParser<KHEBGNECLCK>(() => new KHEBGNECLCK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PKIOLEODKOH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PKIOLEODKOH.IDHIIDONIOL);

	private readonly RepeatedField<PKIOLEODKOH> LOMMLHFDEBO = new RepeatedField<PKIOLEODKOH>();

	[DebuggerNonUserCode]
	public static MessageParser<KHEBGNECLCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatMythicConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PKIOLEODKOH> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<PKIOLEODKOH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KHEBGNECLCK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KHEBGNECLCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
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
	public bool Equals(KHEBGNECLCK FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KHEBGNECLCK(KHEBGNECLCK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public KHEBGNECLCK Clone()
	{
		return new KHEBGNECLCK(this);
	}

	[DebuggerNonUserCode]
	public KHEBGNECLCK()
	{
	}
}
