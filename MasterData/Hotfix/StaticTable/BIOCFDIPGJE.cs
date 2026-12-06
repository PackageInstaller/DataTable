using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BIOCFDIPGJE : global::LINLNMOMNGG<MGJFKCGNEBJ>, IMessage<BIOCFDIPGJE>, IMessage, IEquatable<BIOCFDIPGJE>, IDeepCloneable<BIOCFDIPGJE>
{
	private static readonly MessageParser<BIOCFDIPGJE> MMNJJHHIGGP = new MessageParser<BIOCFDIPGJE>(() => new BIOCFDIPGJE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MGJFKCGNEBJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MGJFKCGNEBJ.IDHIIDONIOL);

	private readonly RepeatedField<MGJFKCGNEBJ> LOMMLHFDEBO = new RepeatedField<MGJFKCGNEBJ>();

	[DebuggerNonUserCode]
	public static MessageParser<BIOCFDIPGJE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarGuildquestDairyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MGJFKCGNEBJ> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<MGJFKCGNEBJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public BIOCFDIPGJE Clone()
	{
		return new BIOCFDIPGJE(this);
	}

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
	public BIOCFDIPGJE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BIOCFDIPGJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIOCFDIPGJE);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BIOCFDIPGJE(BIOCFDIPGJE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(BIOCFDIPGJE FAGMGGJEEDO)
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
}
