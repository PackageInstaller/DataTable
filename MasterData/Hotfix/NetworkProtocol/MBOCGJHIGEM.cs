using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MBOCGJHIGEM : IMessage<MBOCGJHIGEM>, IMessage, IEquatable<MBOCGJHIGEM>, IDeepCloneable<MBOCGJHIGEM>, IBufferMessage
{
	public enum GLNMEFJAFLD
	{
		None,
		WarmUpData,
		MonopolyData,
		Inspiration,
		SimCafeWarmUpData,
		SimCafeData,
		Bingo,
		GeoWarmUpData,
		GeoFormalData,
		DarkZoneCar,
		MultiWaveData,
		Sandbox,
		PazzleStageData,
		JigsawData,
		ActivityTicketData,
		TpsShootData,
		RichManData,
		ShootspaceData,
		KittyCafeData,
		CandyCatchData,
		CardFlipData,
		AuditionData,
		DoodleJumpData,
		MotorcycleData,
		KittyCafe2Data,
		YuntuData,
		ThemeLobbyPartyData,
		ButtGameData,
		IwannaDate
	}

	private static readonly MessageParser<MBOCGJHIGEM> MMNJJHHIGGP = new MessageParser<MBOCGJHIGEM>(() => new MBOCGJHIGEM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EHCNJCOFOMK = 1;

	public const int PNLEGIEJMAC = 2;

	public const int KCODAANDHDA = 3;

	public const int LJEKEPAMJFA = 4;

	public const int MMPOEBBNLMB = 5;

	public const int GMHBAGGFHDG = 6;

	public const int JKEPHDBOPEL = 7;

	public const int LAJKFJLCHNO = 8;

	public const int JDDKBGOODIO = 9;

	public const int IPFNMCDDBBD = 10;

	public const int ECNDJFHFFKI = 11;

	public const int OICBKMMMEBH = 12;

	public const int KCBAHKKGHBL = 13;

	public const int CGBHGHMOLIF = 14;

	public const int MANHCGNDFPJ = 15;

	public const int JMFJFFAEKKH = 16;

	public const int JAEEAGFIBAF = 17;

	public const int FIINDBBLHBJ = 18;

	public const int CKJDPONBPBP = 19;

	public const int CIGBCEJADIC = 20;

	public const int JOKNKANINMI = 21;

	public const int DIMOEJOOFEK = 22;

	public const int PBNOEEIHKAL = 23;

	public const int MNECMEIHLPB = 24;

	public const int KHLIOFCAMCF = 25;

	public const int NGMDPPAMKBO = 26;

	public const int HMFBGAFEEAK = 27;

	public const int EIJIJAHLGGO = 28;

	private object LOMMLHFDEBO;

	private GLNMEFJAFLD DGEAHCNOAON;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MBOCGJHIGEM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(9);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJJPBIEPNPB EEJKJEEAIFF
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.WarmUpData)
			{
				return null;
			}
			return (DJJPBIEPNPB)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.WarmUpData : GLNMEFJAFLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AEGDHEKGPCM PIMHHLKEHPF
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.MonopolyData)
			{
				return null;
			}
			return (AEGDHEKGPCM)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.MonopolyData : GLNMEFJAFLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEKONCLOOEG LOMPBFHJAML
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.Inspiration)
			{
				return null;
			}
			return (KEKONCLOOEG)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.Inspiration : GLNMEFJAFLD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DBELMPEEFOP JLPDFIGHMLH
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.SimCafeWarmUpData)
			{
				return null;
			}
			return (DBELMPEEFOP)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.SimCafeWarmUpData : GLNMEFJAFLD.None);
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOODBFKECMN NHCKJMLPKGL
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.SimCafeData)
			{
				return null;
			}
			return (DOODBFKECMN)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.SimCafeData : GLNMEFJAFLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HAKPMJJAHMB HAMJLMIFEHJ
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.Bingo)
			{
				return null;
			}
			return (HAKPMJJAHMB)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.Bingo : GLNMEFJAFLD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public COIMHEHBECD APKFNMNKKLD
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.GeoWarmUpData)
			{
				return null;
			}
			return (COIMHEHBECD)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.GeoWarmUpData : GLNMEFJAFLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OCJHJENHIII OJBFMDMLFAJ
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.GeoFormalData)
			{
				return null;
			}
			return (OCJHJENHIII)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.GeoFormalData : GLNMEFJAFLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ODNBGGKMOPJ BKEPJGJBLHB
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.DarkZoneCar)
			{
				return null;
			}
			return (ODNBGGKMOPJ)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.DarkZoneCar : GLNMEFJAFLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PCDPLPINFAD NNOHILKBAPC
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.MultiWaveData)
			{
				return null;
			}
			return (PCDPLPINFAD)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.MultiWaveData : GLNMEFJAFLD.None);
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NOJNEANEOOG PMIEPJNAMGG
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.Sandbox)
			{
				return null;
			}
			return (NOJNEANEOOG)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.Sandbox : GLNMEFJAFLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BGBDOHBMIGA LOIGIFBEBGB
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.PazzleStageData)
			{
				return null;
			}
			return (BGBDOHBMIGA)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.PazzleStageData : GLNMEFJAFLD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MBHKEGPNKPC ABFMFIONMHE
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.JigsawData)
			{
				return null;
			}
			return (MBHKEGPNKPC)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.JigsawData : GLNMEFJAFLD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BOIOMNGCMPO LDFIKACHDHD
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.ActivityTicketData)
			{
				return null;
			}
			return (BOIOMNGCMPO)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.ActivityTicketData : GLNMEFJAFLD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGNLHLEAKEK LEJGCNOJFHC
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.TpsShootData)
			{
				return null;
			}
			return (FGNLHLEAKEK)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.TpsShootData : GLNMEFJAFLD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBMCOJOIJKO.FNFAPNNDOMG.JHLJCPOOGKM KMFFABBJMBM
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.RichManData)
			{
				return null;
			}
			return (JBMCOJOIJKO.FNFAPNNDOMG.JHLJCPOOGKM)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.RichManData : GLNMEFJAFLD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HPJNFGMEJMD MNEKJLJMGKH
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.ShootspaceData)
			{
				return null;
			}
			return (HPJNFGMEJMD)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.ShootspaceData : GLNMEFJAFLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHGAOFDCKGK NLNCFHPKFIK
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.KittyCafeData)
			{
				return null;
			}
			return (LHGAOFDCKGK)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.KittyCafeData : GLNMEFJAFLD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HODKCDNNKCG FIPLAJEDBHI
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.CandyCatchData)
			{
				return null;
			}
			return (HODKCDNNKCG)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.CandyCatchData : GLNMEFJAFLD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BIJEFKJBKGI EOPPDDPFHHN
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.CardFlipData)
			{
				return null;
			}
			return (BIJEFKJBKGI)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.CardFlipData : GLNMEFJAFLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENEJONPGABA ADNMMIMKBPN
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.AuditionData)
			{
				return null;
			}
			return (ENEJONPGABA)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.AuditionData : GLNMEFJAFLD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NADKGKNANCF JOMMEMPMIIO
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.DoodleJumpData)
			{
				return null;
			}
			return (NADKGKNANCF)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.DoodleJumpData : GLNMEFJAFLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBBFEFKBNKJ IDCIIJFKKNA
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.MotorcycleData)
			{
				return null;
			}
			return (GBBFEFKBNKJ)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.MotorcycleData : GLNMEFJAFLD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HKGHLHBPACG IHPAOPDLNDB
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.KittyCafe2Data)
			{
				return null;
			}
			return (HKGHLHBPACG)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.KittyCafe2Data : GLNMEFJAFLD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OMOMHONAKNK CNOEELJJAAD
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.YuntuData)
			{
				return null;
			}
			return (OMOMHONAKNK)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.YuntuData : GLNMEFJAFLD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public GGEAPCAFHAK KDPJDDEIGHJ
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.ThemeLobbyPartyData)
			{
				return null;
			}
			return (GGEAPCAFHAK)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.ThemeLobbyPartyData : GLNMEFJAFLD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KOPHNMLEBBA DMCEFHHALJA
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.ButtGameData)
			{
				return null;
			}
			return (KOPHNMLEBBA)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.ButtGameData : GLNMEFJAFLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIAHKIGFFHI HJACFFDAJOF
	{
		get
		{
			if (DGEAHCNOAON != GLNMEFJAFLD.IwannaDate)
			{
				return null;
			}
			return (PIAHKIGFFHI)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GLNMEFJAFLD.IwannaDate : GLNMEFJAFLD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLNMEFJAFLD MHGAGAFGKIJ => DGEAHCNOAON;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MBOCGJHIGEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(EEJKJEEAIFF, FAGMGGJEEDO.EEJKJEEAIFF))
		{
			return false;
		}
		if (!object.Equals(PIMHHLKEHPF, FAGMGGJEEDO.PIMHHLKEHPF))
		{
			return false;
		}
		if (!object.Equals(LOMPBFHJAML, FAGMGGJEEDO.LOMPBFHJAML))
		{
			return false;
		}
		if (!object.Equals(JLPDFIGHMLH, FAGMGGJEEDO.JLPDFIGHMLH))
		{
			return false;
		}
		if (!object.Equals(NHCKJMLPKGL, FAGMGGJEEDO.NHCKJMLPKGL))
		{
			return false;
		}
		if (!object.Equals(HAMJLMIFEHJ, FAGMGGJEEDO.HAMJLMIFEHJ))
		{
			return false;
		}
		if (!object.Equals(APKFNMNKKLD, FAGMGGJEEDO.APKFNMNKKLD))
		{
			return false;
		}
		if (!object.Equals(OJBFMDMLFAJ, FAGMGGJEEDO.OJBFMDMLFAJ))
		{
			return false;
		}
		if (!object.Equals(BKEPJGJBLHB, FAGMGGJEEDO.BKEPJGJBLHB))
		{
			return false;
		}
		if (!object.Equals(NNOHILKBAPC, FAGMGGJEEDO.NNOHILKBAPC))
		{
			return false;
		}
		if (!object.Equals(PMIEPJNAMGG, FAGMGGJEEDO.PMIEPJNAMGG))
		{
			return false;
		}
		if (!object.Equals(LOIGIFBEBGB, FAGMGGJEEDO.LOIGIFBEBGB))
		{
			return false;
		}
		if (!object.Equals(ABFMFIONMHE, FAGMGGJEEDO.ABFMFIONMHE))
		{
			return false;
		}
		if (!object.Equals(LDFIKACHDHD, FAGMGGJEEDO.LDFIKACHDHD))
		{
			return false;
		}
		if (!object.Equals(LEJGCNOJFHC, FAGMGGJEEDO.LEJGCNOJFHC))
		{
			return false;
		}
		if (!object.Equals(KMFFABBJMBM, FAGMGGJEEDO.KMFFABBJMBM))
		{
			return false;
		}
		if (!object.Equals(MNEKJLJMGKH, FAGMGGJEEDO.MNEKJLJMGKH))
		{
			return false;
		}
		if (!object.Equals(NLNCFHPKFIK, FAGMGGJEEDO.NLNCFHPKFIK))
		{
			return false;
		}
		if (!object.Equals(FIPLAJEDBHI, FAGMGGJEEDO.FIPLAJEDBHI))
		{
			return false;
		}
		if (!object.Equals(EOPPDDPFHHN, FAGMGGJEEDO.EOPPDDPFHHN))
		{
			return false;
		}
		if (!object.Equals(ADNMMIMKBPN, FAGMGGJEEDO.ADNMMIMKBPN))
		{
			return false;
		}
		if (!object.Equals(JOMMEMPMIIO, FAGMGGJEEDO.JOMMEMPMIIO))
		{
			return false;
		}
		if (!object.Equals(IDCIIJFKKNA, FAGMGGJEEDO.IDCIIJFKKNA))
		{
			return false;
		}
		if (!object.Equals(IHPAOPDLNDB, FAGMGGJEEDO.IHPAOPDLNDB))
		{
			return false;
		}
		if (!object.Equals(CNOEELJJAAD, FAGMGGJEEDO.CNOEELJJAAD))
		{
			return false;
		}
		if (!object.Equals(KDPJDDEIGHJ, FAGMGGJEEDO.KDPJDDEIGHJ))
		{
			return false;
		}
		if (!object.Equals(DMCEFHHALJA, FAGMGGJEEDO.DMCEFHHALJA))
		{
			return false;
		}
		if (!object.Equals(HJACFFDAJOF, FAGMGGJEEDO.HJACFFDAJOF))
		{
			return false;
		}
		if (MHGAGAFGKIJ != FAGMGGJEEDO.MHGAGAFGKIJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MBOCGJHIGEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.MHGAGAFGKIJ)
		{
		case GLNMEFJAFLD.WarmUpData:
			if (EEJKJEEAIFF == null)
			{
				EEJKJEEAIFF = new DJJPBIEPNPB();
			}
			EEJKJEEAIFF.MergeFrom(FAGMGGJEEDO.EEJKJEEAIFF);
			break;
		case GLNMEFJAFLD.MonopolyData:
			if (PIMHHLKEHPF == null)
			{
				PIMHHLKEHPF = new AEGDHEKGPCM();
			}
			PIMHHLKEHPF.MergeFrom(FAGMGGJEEDO.PIMHHLKEHPF);
			break;
		case GLNMEFJAFLD.Inspiration:
			if (LOMPBFHJAML == null)
			{
				LOMPBFHJAML = new KEKONCLOOEG();
			}
			LOMPBFHJAML.MergeFrom(FAGMGGJEEDO.LOMPBFHJAML);
			break;
		case GLNMEFJAFLD.SimCafeWarmUpData:
			if (JLPDFIGHMLH == null)
			{
				JLPDFIGHMLH = new DBELMPEEFOP();
			}
			JLPDFIGHMLH.MergeFrom(FAGMGGJEEDO.JLPDFIGHMLH);
			break;
		case GLNMEFJAFLD.SimCafeData:
			if (NHCKJMLPKGL == null)
			{
				NHCKJMLPKGL = new DOODBFKECMN();
			}
			NHCKJMLPKGL.MergeFrom(FAGMGGJEEDO.NHCKJMLPKGL);
			break;
		case GLNMEFJAFLD.Bingo:
			if (HAMJLMIFEHJ == null)
			{
				HAMJLMIFEHJ = new HAKPMJJAHMB();
			}
			HAMJLMIFEHJ.MergeFrom(FAGMGGJEEDO.HAMJLMIFEHJ);
			break;
		case GLNMEFJAFLD.GeoWarmUpData:
			if (APKFNMNKKLD == null)
			{
				APKFNMNKKLD = new COIMHEHBECD();
			}
			APKFNMNKKLD.MergeFrom(FAGMGGJEEDO.APKFNMNKKLD);
			break;
		case GLNMEFJAFLD.GeoFormalData:
			if (OJBFMDMLFAJ == null)
			{
				OJBFMDMLFAJ = new OCJHJENHIII();
			}
			OJBFMDMLFAJ.MergeFrom(FAGMGGJEEDO.OJBFMDMLFAJ);
			break;
		case GLNMEFJAFLD.DarkZoneCar:
			if (BKEPJGJBLHB == null)
			{
				BKEPJGJBLHB = new ODNBGGKMOPJ();
			}
			BKEPJGJBLHB.MergeFrom(FAGMGGJEEDO.BKEPJGJBLHB);
			break;
		case GLNMEFJAFLD.MultiWaveData:
			if (NNOHILKBAPC == null)
			{
				NNOHILKBAPC = new PCDPLPINFAD();
			}
			NNOHILKBAPC.MergeFrom(FAGMGGJEEDO.NNOHILKBAPC);
			break;
		case GLNMEFJAFLD.Sandbox:
			if (PMIEPJNAMGG == null)
			{
				PMIEPJNAMGG = new NOJNEANEOOG();
			}
			PMIEPJNAMGG.MergeFrom(FAGMGGJEEDO.PMIEPJNAMGG);
			break;
		case GLNMEFJAFLD.PazzleStageData:
			if (LOIGIFBEBGB == null)
			{
				LOIGIFBEBGB = new BGBDOHBMIGA();
			}
			LOIGIFBEBGB.MergeFrom(FAGMGGJEEDO.LOIGIFBEBGB);
			break;
		case GLNMEFJAFLD.JigsawData:
			if (ABFMFIONMHE == null)
			{
				ABFMFIONMHE = new MBHKEGPNKPC();
			}
			ABFMFIONMHE.MergeFrom(FAGMGGJEEDO.ABFMFIONMHE);
			break;
		case GLNMEFJAFLD.ActivityTicketData:
			if (LDFIKACHDHD == null)
			{
				LDFIKACHDHD = new BOIOMNGCMPO();
			}
			LDFIKACHDHD.MergeFrom(FAGMGGJEEDO.LDFIKACHDHD);
			break;
		case GLNMEFJAFLD.TpsShootData:
			if (LEJGCNOJFHC == null)
			{
				LEJGCNOJFHC = new FGNLHLEAKEK();
			}
			LEJGCNOJFHC.MergeFrom(FAGMGGJEEDO.LEJGCNOJFHC);
			break;
		case GLNMEFJAFLD.RichManData:
			if (KMFFABBJMBM == null)
			{
				KMFFABBJMBM = new JBMCOJOIJKO.FNFAPNNDOMG.JHLJCPOOGKM();
			}
			KMFFABBJMBM.MergeFrom(FAGMGGJEEDO.KMFFABBJMBM);
			break;
		case GLNMEFJAFLD.ShootspaceData:
			if (MNEKJLJMGKH == null)
			{
				MNEKJLJMGKH = new HPJNFGMEJMD();
			}
			MNEKJLJMGKH.MergeFrom(FAGMGGJEEDO.MNEKJLJMGKH);
			break;
		case GLNMEFJAFLD.KittyCafeData:
			if (NLNCFHPKFIK == null)
			{
				NLNCFHPKFIK = new LHGAOFDCKGK();
			}
			NLNCFHPKFIK.MergeFrom(FAGMGGJEEDO.NLNCFHPKFIK);
			break;
		case GLNMEFJAFLD.CandyCatchData:
			if (FIPLAJEDBHI == null)
			{
				FIPLAJEDBHI = new HODKCDNNKCG();
			}
			FIPLAJEDBHI.MergeFrom(FAGMGGJEEDO.FIPLAJEDBHI);
			break;
		case GLNMEFJAFLD.CardFlipData:
			if (EOPPDDPFHHN == null)
			{
				EOPPDDPFHHN = new BIJEFKJBKGI();
			}
			EOPPDDPFHHN.MergeFrom(FAGMGGJEEDO.EOPPDDPFHHN);
			break;
		case GLNMEFJAFLD.AuditionData:
			if (ADNMMIMKBPN == null)
			{
				ADNMMIMKBPN = new ENEJONPGABA();
			}
			ADNMMIMKBPN.MergeFrom(FAGMGGJEEDO.ADNMMIMKBPN);
			break;
		case GLNMEFJAFLD.DoodleJumpData:
			if (JOMMEMPMIIO == null)
			{
				JOMMEMPMIIO = new NADKGKNANCF();
			}
			JOMMEMPMIIO.MergeFrom(FAGMGGJEEDO.JOMMEMPMIIO);
			break;
		case GLNMEFJAFLD.MotorcycleData:
			if (IDCIIJFKKNA == null)
			{
				IDCIIJFKKNA = new GBBFEFKBNKJ();
			}
			IDCIIJFKKNA.MergeFrom(FAGMGGJEEDO.IDCIIJFKKNA);
			break;
		case GLNMEFJAFLD.KittyCafe2Data:
			if (IHPAOPDLNDB == null)
			{
				IHPAOPDLNDB = new HKGHLHBPACG();
			}
			IHPAOPDLNDB.MergeFrom(FAGMGGJEEDO.IHPAOPDLNDB);
			break;
		case GLNMEFJAFLD.YuntuData:
			if (CNOEELJJAAD == null)
			{
				CNOEELJJAAD = new OMOMHONAKNK();
			}
			CNOEELJJAAD.MergeFrom(FAGMGGJEEDO.CNOEELJJAAD);
			break;
		case GLNMEFJAFLD.ThemeLobbyPartyData:
			if (KDPJDDEIGHJ == null)
			{
				KDPJDDEIGHJ = new GGEAPCAFHAK();
			}
			KDPJDDEIGHJ.MergeFrom(FAGMGGJEEDO.KDPJDDEIGHJ);
			break;
		case GLNMEFJAFLD.ButtGameData:
			if (DMCEFHHALJA == null)
			{
				DMCEFHHALJA = new KOPHNMLEBBA();
			}
			DMCEFHHALJA.MergeFrom(FAGMGGJEEDO.DMCEFHHALJA);
			break;
		case GLNMEFJAFLD.IwannaDate:
			if (HJACFFDAJOF == null)
			{
				HJACFFDAJOF = new PIAHKIGFFHI();
			}
			HJACFFDAJOF.MergeFrom(FAGMGGJEEDO.HJACFFDAJOF);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DGEAHCNOAON == GLNMEFJAFLD.WarmUpData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EEJKJEEAIFF);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.MonopolyData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PIMHHLKEHPF);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.Inspiration)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LOMPBFHJAML);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.SimCafeWarmUpData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JLPDFIGHMLH);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.SimCafeData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NHCKJMLPKGL);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.Bingo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HAMJLMIFEHJ);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.GeoWarmUpData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(APKFNMNKKLD);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.GeoFormalData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OJBFMDMLFAJ);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.DarkZoneCar)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BKEPJGJBLHB);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.MultiWaveData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NNOHILKBAPC);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.Sandbox)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PMIEPJNAMGG);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.PazzleStageData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LOIGIFBEBGB);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.JigsawData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ABFMFIONMHE);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.ActivityTicketData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LDFIKACHDHD);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.TpsShootData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LEJGCNOJFHC);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.RichManData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KMFFABBJMBM);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.ShootspaceData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MNEKJLJMGKH);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.KittyCafeData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NLNCFHPKFIK);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.CandyCatchData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FIPLAJEDBHI);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.CardFlipData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EOPPDDPFHHN);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.AuditionData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ADNMMIMKBPN);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.DoodleJumpData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JOMMEMPMIIO);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.MotorcycleData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IDCIIJFKKNA);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.KittyCafe2Data)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IHPAOPDLNDB);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.YuntuData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CNOEELJJAAD);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.ThemeLobbyPartyData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KDPJDDEIGHJ);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.ButtGameData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DMCEFHHALJA);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.IwannaDate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HJACFFDAJOF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MBOCGJHIGEM Clone()
	{
		return new MBOCGJHIGEM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MBOCGJHIGEM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MBOCGJHIGEM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DGEAHCNOAON == GLNMEFJAFLD.WarmUpData)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(EEJKJEEAIFF);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.MonopolyData)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(PIMHHLKEHPF);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.Inspiration)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LOMPBFHJAML);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.SimCafeWarmUpData)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(JLPDFIGHMLH);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.SimCafeData)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(NHCKJMLPKGL);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.Bingo)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(HAMJLMIFEHJ);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.GeoWarmUpData)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(APKFNMNKKLD);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.GeoFormalData)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(OJBFMDMLFAJ);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.DarkZoneCar)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(BKEPJGJBLHB);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.MultiWaveData)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(NNOHILKBAPC);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.Sandbox)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(PMIEPJNAMGG);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.PazzleStageData)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(LOIGIFBEBGB);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.JigsawData)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(ABFMFIONMHE);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.ActivityTicketData)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(LDFIKACHDHD);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.TpsShootData)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(LEJGCNOJFHC);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.RichManData)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteMessage(KMFFABBJMBM);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.ShootspaceData)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(MNEKJLJMGKH);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.KittyCafeData)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(NLNCFHPKFIK);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.CandyCatchData)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteMessage(FIPLAJEDBHI);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.CardFlipData)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteMessage(EOPPDDPFHHN);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.AuditionData)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteMessage(ADNMMIMKBPN);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.DoodleJumpData)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteMessage(JOMMEMPMIIO);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.MotorcycleData)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteMessage(IDCIIJFKKNA);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.KittyCafe2Data)
		{
			PIDKCNDGKEF.WriteRawTag(194, 1);
			PIDKCNDGKEF.WriteMessage(IHPAOPDLNDB);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.YuntuData)
		{
			PIDKCNDGKEF.WriteRawTag(202, 1);
			PIDKCNDGKEF.WriteMessage(CNOEELJJAAD);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.ThemeLobbyPartyData)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteMessage(KDPJDDEIGHJ);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.ButtGameData)
		{
			PIDKCNDGKEF.WriteRawTag(218, 1);
			PIDKCNDGKEF.WriteMessage(DMCEFHHALJA);
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.IwannaDate)
		{
			PIDKCNDGKEF.WriteRawTag(226, 1);
			PIDKCNDGKEF.WriteMessage(HJACFFDAJOF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			case 10u:
			{
				DJJPBIEPNPB dJJPBIEPNPB = new DJJPBIEPNPB();
				if (DGEAHCNOAON == GLNMEFJAFLD.WarmUpData)
				{
					dJJPBIEPNPB.MergeFrom(EEJKJEEAIFF);
				}
				NJLELAOLJLP.ReadMessage(dJJPBIEPNPB);
				EEJKJEEAIFF = dJJPBIEPNPB;
				break;
			}
			case 18u:
			{
				AEGDHEKGPCM aEGDHEKGPCM = new AEGDHEKGPCM();
				if (DGEAHCNOAON == GLNMEFJAFLD.MonopolyData)
				{
					aEGDHEKGPCM.MergeFrom(PIMHHLKEHPF);
				}
				NJLELAOLJLP.ReadMessage(aEGDHEKGPCM);
				PIMHHLKEHPF = aEGDHEKGPCM;
				break;
			}
			case 26u:
			{
				KEKONCLOOEG kEKONCLOOEG = new KEKONCLOOEG();
				if (DGEAHCNOAON == GLNMEFJAFLD.Inspiration)
				{
					kEKONCLOOEG.MergeFrom(LOMPBFHJAML);
				}
				NJLELAOLJLP.ReadMessage(kEKONCLOOEG);
				LOMPBFHJAML = kEKONCLOOEG;
				break;
			}
			case 34u:
			{
				DBELMPEEFOP dBELMPEEFOP = new DBELMPEEFOP();
				if (DGEAHCNOAON == GLNMEFJAFLD.SimCafeWarmUpData)
				{
					dBELMPEEFOP.MergeFrom(JLPDFIGHMLH);
				}
				NJLELAOLJLP.ReadMessage(dBELMPEEFOP);
				JLPDFIGHMLH = dBELMPEEFOP;
				break;
			}
			case 42u:
			{
				DOODBFKECMN dOODBFKECMN = new DOODBFKECMN();
				if (DGEAHCNOAON == GLNMEFJAFLD.SimCafeData)
				{
					dOODBFKECMN.MergeFrom(NHCKJMLPKGL);
				}
				NJLELAOLJLP.ReadMessage(dOODBFKECMN);
				NHCKJMLPKGL = dOODBFKECMN;
				break;
			}
			case 50u:
			{
				HAKPMJJAHMB hAKPMJJAHMB = new HAKPMJJAHMB();
				if (DGEAHCNOAON == GLNMEFJAFLD.Bingo)
				{
					hAKPMJJAHMB.MergeFrom(HAMJLMIFEHJ);
				}
				NJLELAOLJLP.ReadMessage(hAKPMJJAHMB);
				HAMJLMIFEHJ = hAKPMJJAHMB;
				break;
			}
			case 58u:
			{
				COIMHEHBECD cOIMHEHBECD = new COIMHEHBECD();
				if (DGEAHCNOAON == GLNMEFJAFLD.GeoWarmUpData)
				{
					cOIMHEHBECD.MergeFrom(APKFNMNKKLD);
				}
				NJLELAOLJLP.ReadMessage(cOIMHEHBECD);
				APKFNMNKKLD = cOIMHEHBECD;
				break;
			}
			case 66u:
			{
				OCJHJENHIII oCJHJENHIII = new OCJHJENHIII();
				if (DGEAHCNOAON == GLNMEFJAFLD.GeoFormalData)
				{
					oCJHJENHIII.MergeFrom(OJBFMDMLFAJ);
				}
				NJLELAOLJLP.ReadMessage(oCJHJENHIII);
				OJBFMDMLFAJ = oCJHJENHIII;
				break;
			}
			case 74u:
			{
				ODNBGGKMOPJ oDNBGGKMOPJ = new ODNBGGKMOPJ();
				if (DGEAHCNOAON == GLNMEFJAFLD.DarkZoneCar)
				{
					oDNBGGKMOPJ.MergeFrom(BKEPJGJBLHB);
				}
				NJLELAOLJLP.ReadMessage(oDNBGGKMOPJ);
				BKEPJGJBLHB = oDNBGGKMOPJ;
				break;
			}
			case 82u:
			{
				PCDPLPINFAD pCDPLPINFAD = new PCDPLPINFAD();
				if (DGEAHCNOAON == GLNMEFJAFLD.MultiWaveData)
				{
					pCDPLPINFAD.MergeFrom(NNOHILKBAPC);
				}
				NJLELAOLJLP.ReadMessage(pCDPLPINFAD);
				NNOHILKBAPC = pCDPLPINFAD;
				break;
			}
			case 90u:
			{
				NOJNEANEOOG nOJNEANEOOG = new NOJNEANEOOG();
				if (DGEAHCNOAON == GLNMEFJAFLD.Sandbox)
				{
					nOJNEANEOOG.MergeFrom(PMIEPJNAMGG);
				}
				NJLELAOLJLP.ReadMessage(nOJNEANEOOG);
				PMIEPJNAMGG = nOJNEANEOOG;
				break;
			}
			case 98u:
			{
				BGBDOHBMIGA bGBDOHBMIGA = new BGBDOHBMIGA();
				if (DGEAHCNOAON == GLNMEFJAFLD.PazzleStageData)
				{
					bGBDOHBMIGA.MergeFrom(LOIGIFBEBGB);
				}
				NJLELAOLJLP.ReadMessage(bGBDOHBMIGA);
				LOIGIFBEBGB = bGBDOHBMIGA;
				break;
			}
			case 106u:
			{
				MBHKEGPNKPC mBHKEGPNKPC = new MBHKEGPNKPC();
				if (DGEAHCNOAON == GLNMEFJAFLD.JigsawData)
				{
					mBHKEGPNKPC.MergeFrom(ABFMFIONMHE);
				}
				NJLELAOLJLP.ReadMessage(mBHKEGPNKPC);
				ABFMFIONMHE = mBHKEGPNKPC;
				break;
			}
			case 114u:
			{
				BOIOMNGCMPO bOIOMNGCMPO = new BOIOMNGCMPO();
				if (DGEAHCNOAON == GLNMEFJAFLD.ActivityTicketData)
				{
					bOIOMNGCMPO.MergeFrom(LDFIKACHDHD);
				}
				NJLELAOLJLP.ReadMessage(bOIOMNGCMPO);
				LDFIKACHDHD = bOIOMNGCMPO;
				break;
			}
			case 122u:
			{
				FGNLHLEAKEK fGNLHLEAKEK = new FGNLHLEAKEK();
				if (DGEAHCNOAON == GLNMEFJAFLD.TpsShootData)
				{
					fGNLHLEAKEK.MergeFrom(LEJGCNOJFHC);
				}
				NJLELAOLJLP.ReadMessage(fGNLHLEAKEK);
				LEJGCNOJFHC = fGNLHLEAKEK;
				break;
			}
			case 130u:
			{
				JBMCOJOIJKO.FNFAPNNDOMG.JHLJCPOOGKM jHLJCPOOGKM = new JBMCOJOIJKO.FNFAPNNDOMG.JHLJCPOOGKM();
				if (DGEAHCNOAON == GLNMEFJAFLD.RichManData)
				{
					jHLJCPOOGKM.MergeFrom(KMFFABBJMBM);
				}
				NJLELAOLJLP.ReadMessage(jHLJCPOOGKM);
				KMFFABBJMBM = jHLJCPOOGKM;
				break;
			}
			case 138u:
			{
				HPJNFGMEJMD hPJNFGMEJMD = new HPJNFGMEJMD();
				if (DGEAHCNOAON == GLNMEFJAFLD.ShootspaceData)
				{
					hPJNFGMEJMD.MergeFrom(MNEKJLJMGKH);
				}
				NJLELAOLJLP.ReadMessage(hPJNFGMEJMD);
				MNEKJLJMGKH = hPJNFGMEJMD;
				break;
			}
			case 146u:
			{
				LHGAOFDCKGK lHGAOFDCKGK = new LHGAOFDCKGK();
				if (DGEAHCNOAON == GLNMEFJAFLD.KittyCafeData)
				{
					lHGAOFDCKGK.MergeFrom(NLNCFHPKFIK);
				}
				NJLELAOLJLP.ReadMessage(lHGAOFDCKGK);
				NLNCFHPKFIK = lHGAOFDCKGK;
				break;
			}
			case 154u:
			{
				HODKCDNNKCG hODKCDNNKCG = new HODKCDNNKCG();
				if (DGEAHCNOAON == GLNMEFJAFLD.CandyCatchData)
				{
					hODKCDNNKCG.MergeFrom(FIPLAJEDBHI);
				}
				NJLELAOLJLP.ReadMessage(hODKCDNNKCG);
				FIPLAJEDBHI = hODKCDNNKCG;
				break;
			}
			case 162u:
			{
				BIJEFKJBKGI bIJEFKJBKGI = new BIJEFKJBKGI();
				if (DGEAHCNOAON == GLNMEFJAFLD.CardFlipData)
				{
					bIJEFKJBKGI.MergeFrom(EOPPDDPFHHN);
				}
				NJLELAOLJLP.ReadMessage(bIJEFKJBKGI);
				EOPPDDPFHHN = bIJEFKJBKGI;
				break;
			}
			case 170u:
			{
				ENEJONPGABA eNEJONPGABA = new ENEJONPGABA();
				if (DGEAHCNOAON == GLNMEFJAFLD.AuditionData)
				{
					eNEJONPGABA.MergeFrom(ADNMMIMKBPN);
				}
				NJLELAOLJLP.ReadMessage(eNEJONPGABA);
				ADNMMIMKBPN = eNEJONPGABA;
				break;
			}
			case 178u:
			{
				NADKGKNANCF nADKGKNANCF = new NADKGKNANCF();
				if (DGEAHCNOAON == GLNMEFJAFLD.DoodleJumpData)
				{
					nADKGKNANCF.MergeFrom(JOMMEMPMIIO);
				}
				NJLELAOLJLP.ReadMessage(nADKGKNANCF);
				JOMMEMPMIIO = nADKGKNANCF;
				break;
			}
			case 186u:
			{
				GBBFEFKBNKJ gBBFEFKBNKJ = new GBBFEFKBNKJ();
				if (DGEAHCNOAON == GLNMEFJAFLD.MotorcycleData)
				{
					gBBFEFKBNKJ.MergeFrom(IDCIIJFKKNA);
				}
				NJLELAOLJLP.ReadMessage(gBBFEFKBNKJ);
				IDCIIJFKKNA = gBBFEFKBNKJ;
				break;
			}
			case 194u:
			{
				HKGHLHBPACG hKGHLHBPACG = new HKGHLHBPACG();
				if (DGEAHCNOAON == GLNMEFJAFLD.KittyCafe2Data)
				{
					hKGHLHBPACG.MergeFrom(IHPAOPDLNDB);
				}
				NJLELAOLJLP.ReadMessage(hKGHLHBPACG);
				IHPAOPDLNDB = hKGHLHBPACG;
				break;
			}
			case 202u:
			{
				OMOMHONAKNK oMOMHONAKNK = new OMOMHONAKNK();
				if (DGEAHCNOAON == GLNMEFJAFLD.YuntuData)
				{
					oMOMHONAKNK.MergeFrom(CNOEELJJAAD);
				}
				NJLELAOLJLP.ReadMessage(oMOMHONAKNK);
				CNOEELJJAAD = oMOMHONAKNK;
				break;
			}
			case 210u:
			{
				GGEAPCAFHAK gGEAPCAFHAK = new GGEAPCAFHAK();
				if (DGEAHCNOAON == GLNMEFJAFLD.ThemeLobbyPartyData)
				{
					gGEAPCAFHAK.MergeFrom(KDPJDDEIGHJ);
				}
				NJLELAOLJLP.ReadMessage(gGEAPCAFHAK);
				KDPJDDEIGHJ = gGEAPCAFHAK;
				break;
			}
			case 218u:
			{
				KOPHNMLEBBA kOPHNMLEBBA = new KOPHNMLEBBA();
				if (DGEAHCNOAON == GLNMEFJAFLD.ButtGameData)
				{
					kOPHNMLEBBA.MergeFrom(DMCEFHHALJA);
				}
				NJLELAOLJLP.ReadMessage(kOPHNMLEBBA);
				DMCEFHHALJA = kOPHNMLEBBA;
				break;
			}
			case 226u:
			{
				PIAHKIGFFHI pIAHKIGFFHI = new PIAHKIGFFHI();
				if (DGEAHCNOAON == GLNMEFJAFLD.IwannaDate)
				{
					pIAHKIGFFHI.MergeFrom(HJACFFDAJOF);
				}
				NJLELAOLJLP.ReadMessage(pIAHKIGFFHI);
				HJACFFDAJOF = pIAHKIGFFHI;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DGEAHCNOAON == GLNMEFJAFLD.WarmUpData)
		{
			num ^= EEJKJEEAIFF.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.MonopolyData)
		{
			num ^= PIMHHLKEHPF.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.Inspiration)
		{
			num ^= LOMPBFHJAML.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.SimCafeWarmUpData)
		{
			num ^= JLPDFIGHMLH.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.SimCafeData)
		{
			num ^= NHCKJMLPKGL.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.Bingo)
		{
			num ^= HAMJLMIFEHJ.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.GeoWarmUpData)
		{
			num ^= APKFNMNKKLD.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.GeoFormalData)
		{
			num ^= OJBFMDMLFAJ.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.DarkZoneCar)
		{
			num ^= BKEPJGJBLHB.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.MultiWaveData)
		{
			num ^= NNOHILKBAPC.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.Sandbox)
		{
			num ^= PMIEPJNAMGG.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.PazzleStageData)
		{
			num ^= LOIGIFBEBGB.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.JigsawData)
		{
			num ^= ABFMFIONMHE.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.ActivityTicketData)
		{
			num ^= LDFIKACHDHD.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.TpsShootData)
		{
			num ^= LEJGCNOJFHC.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.RichManData)
		{
			num ^= KMFFABBJMBM.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.ShootspaceData)
		{
			num ^= MNEKJLJMGKH.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.KittyCafeData)
		{
			num ^= NLNCFHPKFIK.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.CandyCatchData)
		{
			num ^= FIPLAJEDBHI.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.CardFlipData)
		{
			num ^= EOPPDDPFHHN.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.AuditionData)
		{
			num ^= ADNMMIMKBPN.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.DoodleJumpData)
		{
			num ^= JOMMEMPMIIO.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.MotorcycleData)
		{
			num ^= IDCIIJFKKNA.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.KittyCafe2Data)
		{
			num ^= IHPAOPDLNDB.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.YuntuData)
		{
			num ^= CNOEELJJAAD.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.ThemeLobbyPartyData)
		{
			num ^= KDPJDDEIGHJ.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.ButtGameData)
		{
			num ^= DMCEFHHALJA.GetHashCode();
		}
		if (DGEAHCNOAON == GLNMEFJAFLD.IwannaDate)
		{
			num ^= HJACFFDAJOF.GetHashCode();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void HIEEPMPIBJD()
	{
		DGEAHCNOAON = GLNMEFJAFLD.None;
		LOMMLHFDEBO = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MBOCGJHIGEM(MBOCGJHIGEM FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.MHGAGAFGKIJ)
		{
		case GLNMEFJAFLD.WarmUpData:
			EEJKJEEAIFF = FAGMGGJEEDO.EEJKJEEAIFF.Clone();
			break;
		case GLNMEFJAFLD.MonopolyData:
			PIMHHLKEHPF = FAGMGGJEEDO.PIMHHLKEHPF.Clone();
			break;
		case GLNMEFJAFLD.Inspiration:
			LOMPBFHJAML = FAGMGGJEEDO.LOMPBFHJAML.Clone();
			break;
		case GLNMEFJAFLD.SimCafeWarmUpData:
			JLPDFIGHMLH = FAGMGGJEEDO.JLPDFIGHMLH.Clone();
			break;
		case GLNMEFJAFLD.SimCafeData:
			NHCKJMLPKGL = FAGMGGJEEDO.NHCKJMLPKGL.Clone();
			break;
		case GLNMEFJAFLD.Bingo:
			HAMJLMIFEHJ = FAGMGGJEEDO.HAMJLMIFEHJ.Clone();
			break;
		case GLNMEFJAFLD.GeoWarmUpData:
			APKFNMNKKLD = FAGMGGJEEDO.APKFNMNKKLD.Clone();
			break;
		case GLNMEFJAFLD.GeoFormalData:
			OJBFMDMLFAJ = FAGMGGJEEDO.OJBFMDMLFAJ.Clone();
			break;
		case GLNMEFJAFLD.DarkZoneCar:
			BKEPJGJBLHB = FAGMGGJEEDO.BKEPJGJBLHB.Clone();
			break;
		case GLNMEFJAFLD.MultiWaveData:
			NNOHILKBAPC = FAGMGGJEEDO.NNOHILKBAPC.Clone();
			break;
		case GLNMEFJAFLD.Sandbox:
			PMIEPJNAMGG = FAGMGGJEEDO.PMIEPJNAMGG.Clone();
			break;
		case GLNMEFJAFLD.PazzleStageData:
			LOIGIFBEBGB = FAGMGGJEEDO.LOIGIFBEBGB.Clone();
			break;
		case GLNMEFJAFLD.JigsawData:
			ABFMFIONMHE = FAGMGGJEEDO.ABFMFIONMHE.Clone();
			break;
		case GLNMEFJAFLD.ActivityTicketData:
			LDFIKACHDHD = FAGMGGJEEDO.LDFIKACHDHD.Clone();
			break;
		case GLNMEFJAFLD.TpsShootData:
			LEJGCNOJFHC = FAGMGGJEEDO.LEJGCNOJFHC.Clone();
			break;
		case GLNMEFJAFLD.RichManData:
			KMFFABBJMBM = FAGMGGJEEDO.KMFFABBJMBM.Clone();
			break;
		case GLNMEFJAFLD.ShootspaceData:
			MNEKJLJMGKH = FAGMGGJEEDO.MNEKJLJMGKH.Clone();
			break;
		case GLNMEFJAFLD.KittyCafeData:
			NLNCFHPKFIK = FAGMGGJEEDO.NLNCFHPKFIK.Clone();
			break;
		case GLNMEFJAFLD.CandyCatchData:
			FIPLAJEDBHI = FAGMGGJEEDO.FIPLAJEDBHI.Clone();
			break;
		case GLNMEFJAFLD.CardFlipData:
			EOPPDDPFHHN = FAGMGGJEEDO.EOPPDDPFHHN.Clone();
			break;
		case GLNMEFJAFLD.AuditionData:
			ADNMMIMKBPN = FAGMGGJEEDO.ADNMMIMKBPN.Clone();
			break;
		case GLNMEFJAFLD.DoodleJumpData:
			JOMMEMPMIIO = FAGMGGJEEDO.JOMMEMPMIIO.Clone();
			break;
		case GLNMEFJAFLD.MotorcycleData:
			IDCIIJFKKNA = FAGMGGJEEDO.IDCIIJFKKNA.Clone();
			break;
		case GLNMEFJAFLD.KittyCafe2Data:
			IHPAOPDLNDB = FAGMGGJEEDO.IHPAOPDLNDB.Clone();
			break;
		case GLNMEFJAFLD.YuntuData:
			CNOEELJJAAD = FAGMGGJEEDO.CNOEELJJAAD.Clone();
			break;
		case GLNMEFJAFLD.ThemeLobbyPartyData:
			KDPJDDEIGHJ = FAGMGGJEEDO.KDPJDDEIGHJ.Clone();
			break;
		case GLNMEFJAFLD.ButtGameData:
			DMCEFHHALJA = FAGMGGJEEDO.DMCEFHHALJA.Clone();
			break;
		case GLNMEFJAFLD.IwannaDate:
			HJACFFDAJOF = FAGMGGJEEDO.HJACFFDAJOF.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
