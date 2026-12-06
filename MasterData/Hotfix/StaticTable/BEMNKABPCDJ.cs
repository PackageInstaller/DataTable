using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BEMNKABPCDJ : global::LINLNMOMNGG<MHPGBDFAJDN>, IMessage<BEMNKABPCDJ>, IMessage, IEquatable<BEMNKABPCDJ>, IDeepCloneable<BEMNKABPCDJ>
{
	private static readonly MessageParser<BEMNKABPCDJ> MMNJJHHIGGP = new MessageParser<BEMNKABPCDJ>(() => new BEMNKABPCDJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MHPGBDFAJDN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MHPGBDFAJDN.IDHIIDONIOL);

	private readonly RepeatedField<MHPGBDFAJDN> LOMMLHFDEBO = new RepeatedField<MHPGBDFAJDN>();

	[DebuggerNonUserCode]
	public static MessageParser<BEMNKABPCDJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneQuestContentReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MHPGBDFAJDN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BEMNKABPCDJ Clone()
	{
		return new BEMNKABPCDJ(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEMNKABPCDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BEMNKABPCDJ()
	{
	}

	[DebuggerNonUserCode]
	public BEMNKABPCDJ(BEMNKABPCDJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BEMNKABPCDJ FAGMGGJEEDO)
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

	public override RepeatedField<MHPGBDFAJDN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(BEMNKABPCDJ FAGMGGJEEDO)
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
}
