using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NGLBLAGIHAD : global::LINLNMOMNGG<HNPDBOFHFHA>, IMessage<NGLBLAGIHAD>, IMessage, IEquatable<NGLBLAGIHAD>, IDeepCloneable<NGLBLAGIHAD>
{
	private static readonly MessageParser<NGLBLAGIHAD> MMNJJHHIGGP = new MessageParser<NGLBLAGIHAD>(() => new NGLBLAGIHAD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HNPDBOFHFHA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HNPDBOFHFHA.IDHIIDONIOL);

	private readonly RepeatedField<HNPDBOFHFHA> LOMMLHFDEBO = new RepeatedField<HNPDBOFHFHA>();

	[DebuggerNonUserCode]
	public static MessageParser<NGLBLAGIHAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTutorialPageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HNPDBOFHFHA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(NGLBLAGIHAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public NGLBLAGIHAD(NGLBLAGIHAD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGLBLAGIHAD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(NGLBLAGIHAD FAGMGGJEEDO)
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
	public NGLBLAGIHAD Clone()
	{
		return new NGLBLAGIHAD(this);
	}

	[DebuggerNonUserCode]
	public NGLBLAGIHAD()
	{
	}

	public override RepeatedField<HNPDBOFHFHA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
