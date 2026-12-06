using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HDHDHIINHGL : global::LINLNMOMNGG<FDFIFCACPIP>, IMessage<HDHDHIINHGL>, IMessage, IEquatable<HDHDHIINHGL>, IDeepCloneable<HDHDHIINHGL>
{
	private static readonly MessageParser<HDHDHIINHGL> MMNJJHHIGGP = new MessageParser<HDHDHIINHGL>(() => new HDHDHIINHGL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FDFIFCACPIP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FDFIFCACPIP.IDHIIDONIOL);

	private readonly RepeatedField<FDFIFCACPIP> LOMMLHFDEBO = new RepeatedField<FDFIFCACPIP>();

	[DebuggerNonUserCode]
	public static MessageParser<HDHDHIINHGL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueStageModeDescReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FDFIFCACPIP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HDHDHIINHGL()
	{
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
	public HDHDHIINHGL Clone()
	{
		return new HDHDHIINHGL(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(HDHDHIINHGL FAGMGGJEEDO)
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
	public HDHDHIINHGL(HDHDHIINHGL FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HDHDHIINHGL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HDHDHIINHGL FAGMGGJEEDO)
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

	public override RepeatedField<FDFIFCACPIP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
