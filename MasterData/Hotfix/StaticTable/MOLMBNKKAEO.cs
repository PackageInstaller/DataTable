using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MOLMBNKKAEO : global::LINLNMOMNGG<KCLHJMIBIGJ>, IMessage<MOLMBNKKAEO>, IMessage, IEquatable<MOLMBNKKAEO>, IDeepCloneable<MOLMBNKKAEO>
{
	private static readonly MessageParser<MOLMBNKKAEO> MMNJJHHIGGP = new MessageParser<MOLMBNKKAEO>(() => new MOLMBNKKAEO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KCLHJMIBIGJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KCLHJMIBIGJ.IDHIIDONIOL);

	private readonly RepeatedField<KCLHJMIBIGJ> LOMMLHFDEBO = new RepeatedField<KCLHJMIBIGJ>();

	[DebuggerNonUserCode]
	public static MessageParser<MOLMBNKKAEO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarForceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KCLHJMIBIGJ> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public bool Equals(MOLMBNKKAEO FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MOLMBNKKAEO);
	}

	[DebuggerNonUserCode]
	public MOLMBNKKAEO()
	{
	}

	public override RepeatedField<KCLHJMIBIGJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MOLMBNKKAEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MOLMBNKKAEO Clone()
	{
		return new MOLMBNKKAEO(this);
	}

	[DebuggerNonUserCode]
	public MOLMBNKKAEO(MOLMBNKKAEO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
