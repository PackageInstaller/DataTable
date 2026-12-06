using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EMNBFFGLKJE : global::LINLNMOMNGG<ALOHBCMAJFB>, IMessage<EMNBFFGLKJE>, IMessage, IEquatable<EMNBFFGLKJE>, IDeepCloneable<EMNBFFGLKJE>
{
	private static readonly MessageParser<EMNBFFGLKJE> MMNJJHHIGGP = new MessageParser<EMNBFFGLKJE>(() => new EMNBFFGLKJE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ALOHBCMAJFB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ALOHBCMAJFB.IDHIIDONIOL);

	private readonly RepeatedField<ALOHBCMAJFB> LOMMLHFDEBO = new RepeatedField<ALOHBCMAJFB>();

	[DebuggerNonUserCode]
	public static MessageParser<EMNBFFGLKJE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyNodePhotoReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ALOHBCMAJFB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(EMNBFFGLKJE FAGMGGJEEDO)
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
	public EMNBFFGLKJE Clone()
	{
		return new EMNBFFGLKJE(this);
	}

	[DebuggerNonUserCode]
	public EMNBFFGLKJE(EMNBFFGLKJE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<ALOHBCMAJFB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMNBFFGLKJE);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EMNBFFGLKJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public EMNBFFGLKJE()
	{
	}
}
