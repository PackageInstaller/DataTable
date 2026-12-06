using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DOPCBAFCPHG : IMessage<DOPCBAFCPHG>, IMessage, IEquatable<DOPCBAFCPHG>, IDeepCloneable<DOPCBAFCPHG>, IBufferMessage
{
	private static readonly MessageParser<DOPCBAFCPHG> MMNJJHHIGGP = new MessageParser<DOPCBAFCPHG>(() => new DOPCBAFCPHG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CCAGHMFNJHP = 1;

	private int FEMBJDFMEPH;

	public const int IFDGBIKAIDP = 2;

	private uint ECGNGHNHPJI;

	public const int MGMIOEICKDD = 3;

	private int CMGPCBCBHDH;

	public const int JJNNHNPLHLA = 4;

	private long ANKGGAPGFMG;

	public const int GCAFKPJPAAF = 5;

	private JMIFFHFICEO BIGOIFPDNAM;

	public const int HOFEIGJJBHE = 6;

	private static readonly FieldCodec<JMIFFHFICEO> ONJGKLGKAOI = FieldCodec.ForMessage(50u, JMIFFHFICEO.IDHIIDONIOL);

	private readonly RepeatedField<JMIFFHFICEO> HELJGCENGLP = new RepeatedField<JMIFFHFICEO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DOPCBAFCPHG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HCJPPENCLFB
	{
		get
		{
			return FEMBJDFMEPH;
		}
		set
		{
			FEMBJDFMEPH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int IFCEHBFCGPK
	{
		get
		{
			return CMGPCBCBHDH;
		}
		set
		{
			CMGPCBCBHDH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OLGAMPAGFCE
	{
		get
		{
			return ANKGGAPGFMG;
		}
		set
		{
			ANKGGAPGFMG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JMIFFHFICEO KCLAIKHOOAH
	{
		get
		{
			return BIGOIFPDNAM;
		}
		set
		{
			BIGOIFPDNAM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<JMIFFHFICEO> CPKAEMIMMKK => HELJGCENGLP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DOPCBAFCPHG(DOPCBAFCPHG FAGMGGJEEDO)
		: this()
	{
		FEMBJDFMEPH = FAGMGGJEEDO.FEMBJDFMEPH;
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		CMGPCBCBHDH = FAGMGGJEEDO.CMGPCBCBHDH;
		ANKGGAPGFMG = FAGMGGJEEDO.ANKGGAPGFMG;
		BIGOIFPDNAM = ((FAGMGGJEEDO.BIGOIFPDNAM != null) ? FAGMGGJEEDO.BIGOIFPDNAM.Clone() : null);
		HELJGCENGLP = FAGMGGJEEDO.HELJGCENGLP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DOPCBAFCPHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HCJPPENCLFB != 0)
		{
			HCJPPENCLFB = FAGMGGJEEDO.HCJPPENCLFB;
		}
		if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
		{
			BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
		}
		if (FAGMGGJEEDO.IFCEHBFCGPK != 0)
		{
			IFCEHBFCGPK = FAGMGGJEEDO.IFCEHBFCGPK;
		}
		if (FAGMGGJEEDO.OLGAMPAGFCE != 0L)
		{
			OLGAMPAGFCE = FAGMGGJEEDO.OLGAMPAGFCE;
		}
		if (FAGMGGJEEDO.BIGOIFPDNAM != null)
		{
			if (BIGOIFPDNAM == null)
			{
				KCLAIKHOOAH = new JMIFFHFICEO();
			}
			KCLAIKHOOAH.MergeFrom(FAGMGGJEEDO.KCLAIKHOOAH);
		}
		HELJGCENGLP.Add(FAGMGGJEEDO.HELJGCENGLP);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DOPCBAFCPHG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HCJPPENCLFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HCJPPENCLFB);
		}
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (IFCEHBFCGPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IFCEHBFCGPK);
		}
		if (OLGAMPAGFCE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLGAMPAGFCE);
		}
		if (BIGOIFPDNAM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KCLAIKHOOAH);
		}
		num += HELJGCENGLP.CalculateSize(ONJGKLGKAOI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HCJPPENCLFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(HCJPPENCLFB);
		}
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (IFCEHBFCGPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(IFCEHBFCGPK);
		}
		if (OLGAMPAGFCE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(OLGAMPAGFCE);
		}
		if (BIGOIFPDNAM != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(KCLAIKHOOAH);
		}
		HELJGCENGLP.WriteTo(ref PIDKCNDGKEF, ONJGKLGKAOI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DOPCBAFCPHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HCJPPENCLFB != FAGMGGJEEDO.HCJPPENCLFB)
		{
			return false;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (IFCEHBFCGPK != FAGMGGJEEDO.IFCEHBFCGPK)
		{
			return false;
		}
		if (OLGAMPAGFCE != FAGMGGJEEDO.OLGAMPAGFCE)
		{
			return false;
		}
		if (!object.Equals(KCLAIKHOOAH, FAGMGGJEEDO.KCLAIKHOOAH))
		{
			return false;
		}
		if (!HELJGCENGLP.Equals(FAGMGGJEEDO.HELJGCENGLP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HCJPPENCLFB != 0)
		{
			num ^= HCJPPENCLFB.GetHashCode();
		}
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (IFCEHBFCGPK != 0)
		{
			num ^= IFCEHBFCGPK.GetHashCode();
		}
		if (OLGAMPAGFCE != 0L)
		{
			num ^= OLGAMPAGFCE.GetHashCode();
		}
		if (BIGOIFPDNAM != null)
		{
			num ^= KCLAIKHOOAH.GetHashCode();
		}
		num ^= HELJGCENGLP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DOPCBAFCPHG);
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
				HCJPPENCLFB = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IFCEHBFCGPK = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				OLGAMPAGFCE = NJLELAOLJLP.ReadInt64();
				break;
			case 42u:
				if (BIGOIFPDNAM == null)
				{
					KCLAIKHOOAH = new JMIFFHFICEO();
				}
				NJLELAOLJLP.ReadMessage(KCLAIKHOOAH);
				break;
			case 50u:
				HELJGCENGLP.AddEntriesFrom(ref NJLELAOLJLP, ONJGKLGKAOI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOPCBAFCPHG Clone()
	{
		return new DOPCBAFCPHG(this);
	}
}
