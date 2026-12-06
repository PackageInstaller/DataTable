using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LFCIMFCOKEO : global::LINLNMOMNGG<MHEKGGDFOOC>, IMessage<LFCIMFCOKEO>, IMessage, IEquatable<LFCIMFCOKEO>, IDeepCloneable<LFCIMFCOKEO>
{
	private static readonly MessageParser<LFCIMFCOKEO> MMNJJHHIGGP = new MessageParser<LFCIMFCOKEO>(() => new LFCIMFCOKEO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MHEKGGDFOOC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MHEKGGDFOOC.IDHIIDONIOL);

	private readonly RepeatedField<MHEKGGDFOOC> LOMMLHFDEBO = new RepeatedField<MHEKGGDFOOC>();

	[DebuggerNonUserCode]
	public static MessageParser<LFCIMFCOKEO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PushIdReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MHEKGGDFOOC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LFCIMFCOKEO(LFCIMFCOKEO FAGMGGJEEDO)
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
	public LFCIMFCOKEO()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LFCIMFCOKEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<MHEKGGDFOOC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LFCIMFCOKEO);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(LFCIMFCOKEO FAGMGGJEEDO)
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
	public LFCIMFCOKEO Clone()
	{
		return new LFCIMFCOKEO(this);
	}
}
