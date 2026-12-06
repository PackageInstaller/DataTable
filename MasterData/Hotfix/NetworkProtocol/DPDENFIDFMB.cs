using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DPDENFIDFMB : IMessage<DPDENFIDFMB>, IMessage, IEquatable<DPDENFIDFMB>, IDeepCloneable<DPDENFIDFMB>, IBufferMessage
{
	public enum HMAHKHOJEAD
	{
		None = 0,
		ShootspaceData = 3,
		DoodleJumpData = 4
	}

	private static readonly MessageParser<DPDENFIDFMB> MMNJJHHIGGP = new MessageParser<DPDENFIDFMB>(() => new DPDENFIDFMB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IIKELDLOOFM = 1;

	private bool IHHBEMMENOH;

	public const int KBOHPEBNBIC = 2;

	private static readonly FieldCodec<DEPHOBFOHLE> MAHKBIDIIOD = FieldCodec.ForMessage(18u, DEPHOBFOHLE.IDHIIDONIOL);

	private readonly RepeatedField<DEPHOBFOHLE> HNFAJLGGAJN = new RepeatedField<DEPHOBFOHLE>();

	public const int JAEEAGFIBAF = 3;

	public const int DIMOEJOOFEK = 4;

	private object LOMMLHFDEBO;

	private HMAHKHOJEAD DGEAHCNOAON;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DPDENFIDFMB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<DEPHOBFOHLE> CACNAGMLMKF => HNFAJLGGAJN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPJNFGMEJMD MNEKJLJMGKH
	{
		get
		{
			if (DGEAHCNOAON != HMAHKHOJEAD.ShootspaceData)
			{
				return null;
			}
			return (HPJNFGMEJMD)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? HMAHKHOJEAD.ShootspaceData : HMAHKHOJEAD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NADKGKNANCF JOMMEMPMIIO
	{
		get
		{
			if (DGEAHCNOAON != HMAHKHOJEAD.DoodleJumpData)
			{
				return null;
			}
			return (NADKGKNANCF)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? HMAHKHOJEAD.DoodleJumpData : HMAHKHOJEAD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMAHKHOJEAD MHGAGAFGKIJ => DGEAHCNOAON;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void HIEEPMPIBJD()
	{
		DGEAHCNOAON = HMAHKHOJEAD.None;
		LOMMLHFDEBO = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DPDENFIDFMB Clone()
	{
		return new DPDENFIDFMB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadBool();
				break;
			case 18u:
				HNFAJLGGAJN.AddEntriesFrom(ref NJLELAOLJLP, MAHKBIDIIOD);
				break;
			case 26u:
			{
				HPJNFGMEJMD hPJNFGMEJMD = new HPJNFGMEJMD();
				if (DGEAHCNOAON == HMAHKHOJEAD.ShootspaceData)
				{
					hPJNFGMEJMD.MergeFrom(MNEKJLJMGKH);
				}
				NJLELAOLJLP.ReadMessage(hPJNFGMEJMD);
				MNEKJLJMGKH = hPJNFGMEJMD;
				break;
			}
			case 34u:
			{
				NADKGKNANCF nADKGKNANCF = new NADKGKNANCF();
				if (DGEAHCNOAON == HMAHKHOJEAD.DoodleJumpData)
				{
					nADKGKNANCF.MergeFrom(JOMMEMPMIIO);
				}
				NJLELAOLJLP.ReadMessage(nADKGKNANCF);
				JOMMEMPMIIO = nADKGKNANCF;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DPDENFIDFMB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DPDENFIDFMB(DPDENFIDFMB FAGMGGJEEDO)
		: this()
	{
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		HNFAJLGGAJN = FAGMGGJEEDO.HNFAJLGGAJN.Clone();
		switch (FAGMGGJEEDO.MHGAGAFGKIJ)
		{
		case HMAHKHOJEAD.ShootspaceData:
			MNEKJLJMGKH = FAGMGGJEEDO.MNEKJLJMGKH.Clone();
			break;
		case HMAHKHOJEAD.DoodleJumpData:
			JOMMEMPMIIO = FAGMGGJEEDO.JOMMEMPMIIO.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DPDENFIDFMB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IDHNKHMOEHN)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(IDHNKHMOEHN);
		}
		HNFAJLGGAJN.WriteTo(ref PIDKCNDGKEF, MAHKBIDIIOD);
		if (DGEAHCNOAON == HMAHKHOJEAD.ShootspaceData)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MNEKJLJMGKH);
		}
		if (DGEAHCNOAON == HMAHKHOJEAD.DoodleJumpData)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(JOMMEMPMIIO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DPDENFIDFMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (!HNFAJLGGAJN.Equals(FAGMGGJEEDO.HNFAJLGGAJN))
		{
			return false;
		}
		if (!object.Equals(MNEKJLJMGKH, FAGMGGJEEDO.MNEKJLJMGKH))
		{
			return false;
		}
		if (!object.Equals(JOMMEMPMIIO, FAGMGGJEEDO.JOMMEMPMIIO))
		{
			return false;
		}
		if (MHGAGAFGKIJ != FAGMGGJEEDO.MHGAGAFGKIJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IDHNKHMOEHN)
		{
			num += 2;
		}
		num += HNFAJLGGAJN.CalculateSize(MAHKBIDIIOD);
		if (DGEAHCNOAON == HMAHKHOJEAD.ShootspaceData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MNEKJLJMGKH);
		}
		if (DGEAHCNOAON == HMAHKHOJEAD.DoodleJumpData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JOMMEMPMIIO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IDHNKHMOEHN)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		num ^= HNFAJLGGAJN.GetHashCode();
		if (DGEAHCNOAON == HMAHKHOJEAD.ShootspaceData)
		{
			num ^= MNEKJLJMGKH.GetHashCode();
		}
		if (DGEAHCNOAON == HMAHKHOJEAD.DoodleJumpData)
		{
			num ^= JOMMEMPMIIO.GetHashCode();
		}
		num ^= (int)DGEAHCNOAON;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DPDENFIDFMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		HNFAJLGGAJN.Add(FAGMGGJEEDO.HNFAJLGGAJN);
		switch (FAGMGGJEEDO.MHGAGAFGKIJ)
		{
		case HMAHKHOJEAD.ShootspaceData:
			if (MNEKJLJMGKH == null)
			{
				MNEKJLJMGKH = new HPJNFGMEJMD();
			}
			MNEKJLJMGKH.MergeFrom(FAGMGGJEEDO.MNEKJLJMGKH);
			break;
		case HMAHKHOJEAD.DoodleJumpData:
			if (JOMMEMPMIIO == null)
			{
				JOMMEMPMIIO = new NADKGKNANCF();
			}
			JOMMEMPMIIO.MergeFrom(FAGMGGJEEDO.JOMMEMPMIIO);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
