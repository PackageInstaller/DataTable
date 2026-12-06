using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DNDNBBGLGKJ : global::LINLNMOMNGG<NPFCOAKOGBB>, IMessage<DNDNBBGLGKJ>, IMessage, IEquatable<DNDNBBGLGKJ>, IDeepCloneable<DNDNBBGLGKJ>
{
	private static readonly MessageParser<DNDNBBGLGKJ> MMNJJHHIGGP = new MessageParser<DNDNBBGLGKJ>(() => new DNDNBBGLGKJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NPFCOAKOGBB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NPFCOAKOGBB.IDHIIDONIOL);

	private readonly RepeatedField<NPFCOAKOGBB> LOMMLHFDEBO = new RepeatedField<NPFCOAKOGBB>();

	[DebuggerNonUserCode]
	public static MessageParser<DNDNBBGLGKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovGunSoundConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NPFCOAKOGBB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DNDNBBGLGKJ(DNDNBBGLGKJ FAGMGGJEEDO)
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
	public void MergeFrom(DNDNBBGLGKJ FAGMGGJEEDO)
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
	public bool Equals(DNDNBBGLGKJ FAGMGGJEEDO)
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
	public DNDNBBGLGKJ()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DNDNBBGLGKJ Clone()
	{
		return new DNDNBBGLGKJ(this);
	}

	public override RepeatedField<NPFCOAKOGBB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNDNBBGLGKJ);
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
}
