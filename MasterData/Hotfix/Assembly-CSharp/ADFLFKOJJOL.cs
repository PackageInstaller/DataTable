using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using LogEngine;
using UnityEngine;

public class ADFLFKOJJOL : FFKENNGPGKI
{
	[CompilerGenerated]
	private sealed class CHFJLGEPDAD
	{
		public BIMHIAPDNGO avg3DMetaData;

		public CHFJLGEPDAD()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void FHNEBGJLKHM(object _)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(0f);
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(avg3DMetaData);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.BGDBIELGLEN(KGLHBNLBMMA: false);
		}
	}

	private AJKNCHEJGEA EJGCOLHEKKL;

	private uint MLPFPOFKDCI;

	private const string HLNNFJDPCOM = "LobbyTutorial";

	public override LGAFFKLLECD PGCPEMEDFHF
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	protected override void MHEEICBDOEE()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFD*/;
	}

	protected override void FAGHHFMMNLH()
	{
	}

	protected override void HPEMFOAJBLD()
	{
		CHFJLGEPDAD CS_0024_003C_003E8__locals9 = new CHFJLGEPDAD();
		MFHOLEKNKBO dataById = LKPKEOCIFAI.FJIFOMFBCKN.GetDataById(JPOCADNPBHI.AEFGIBDDDPM[0]);
		if (dataById == null)
		{
			LoggerHelper.Error($"[LobbyTutorial] AVG: 找不到 AvgData id={JPOCADNPBHI.AEFGIBDDDPM[0]}");
			PEFMBBAICOH(PLDNADKNAIA: true);
			return;
		}
		KIFAHDCJPML dataById2 = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(dataById.IEFEGJGGKMH);
		if (dataById2 == null)
		{
			LoggerHelper.Error($"[LobbyTutorial] AVG: 找不到 SpotData spotId={dataById.IEFEGJGGKMH}");
			PEFMBBAICOH(PLDNADKNAIA: true);
			return;
		}
		MLPFPOFKDCI = dataById.DMHCKOJOPNN;
		Vector3 oPADFCOKLIM = dataById2.KHIIAHDOGJN;
		Quaternion lLKOLAIIBDB = Quaternion.Euler(dataById2.CAEKEIIOBAJ.get_Item(0), dataById2.CAEKEIIOBAJ.get_Item(1), dataById2.CAEKEIIOBAJ.get_Item(2));
		Vector3 one = Vector3.one;
		CS_0024_003C_003E8__locals9.avg3DMetaData = new BIMHIAPDNGO(dataById.DMHCKOJOPNN, new BIMHIAPDNGO.PHBOCIGOKEC(oPADFCOKLIM, lLKOLAIIBDB, one));
		CS_0024_003C_003E8__locals9.avg3DMetaData.FOPAOAMGKIC = "LobbyTutorial";
		if (dataById.NMFPIFOLIIN <= 1)
		{
			CS_0024_003C_003E8__locals9.avg3DMetaData.LOBDJJIGDGJ = dataById.NMFPIFOLIIN != 0;
		}
		if (dataById.LNINFFHENOJ <= 1)
		{
			CS_0024_003C_003E8__locals9.avg3DMetaData.HADJFCGNIDN = dataById.LNINFFHENOJ != 0;
		}
		if (dataById.OAAGJNMCGOA <= 1)
		{
			CS_0024_003C_003E8__locals9.avg3DMetaData.GJLMGFDKHII = dataById.OAAGJNMCGOA != 0;
		}
		if (dataById.PPKONHNNCOL <= 1)
		{
			CS_0024_003C_003E8__locals9.avg3DMetaData.BCOELJGOHMO = dataById.PPKONHNNCOL != 0;
		}
		Singleton<MessageSystemEx>.Instance.AddListener(400003u, IHLDELEEGNP);
		if (dataById.DFLNOENNFNB == 1)
		{
			float num = ((dataById.MHNLELMDLHI != 0) ? ((float)dataById.MHNLELMDLHI / 1000f) : 0f);
			if (num > 0f)
			{
				EJGCOLHEKKL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object _) =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(0f);
					AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals9.avg3DMetaData);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.BGDBIELGLEN(KGLHBNLBMMA: false);
				});
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(0f);
				AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals9.avg3DMetaData);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.BGDBIELGLEN(KGLHBNLBMMA: false);
			}
		}
		else
		{
			AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(CS_0024_003C_003E8__locals9.avg3DMetaData);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.BGDBIELGLEN(KGLHBNLBMMA: false);
		}
	}

	private void IHLDELEEGNP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		INLAKKOIMAP iNLAKKOIMAP = (INLAKKOIMAP)IHIJNGMLPPK.NGKDJOAJPGD;
		if (iNLAKKOIMAP != null && iNLAKKOIMAP.BJHIGAPDGBP == MLPFPOFKDCI && !(iNLAKKOIMAP.FOPAOAMGKIC != "LobbyTutorial"))
		{
			LoggerHelper.Info($"[LobbyTutorial] AVG 结束: avgId={MLPFPOFKDCI}, pageId={JPOCADNPBHI.IHCHOJFOAAJ}");
			OOOJLECMINE();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.BGDBIELGLEN(KGLHBNLBMMA: true);
			PEFMBBAICOH(PLDNADKNAIA: true);
		}
	}

	public override void OFCHJEBIIKP()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFD*/;
	}

	private void OOOJLECMINE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(400003u, IHLDELEEGNP);
	}
}
