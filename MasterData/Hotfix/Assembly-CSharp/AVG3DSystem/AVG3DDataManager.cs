using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3D.Common;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DDataManager : MonoBehaviour
{
	public BIMHIAPDNGO MetaData;

	public List<uint> AllMetaDataIdList = new List<uint>();

	[SerializeField]
	protected AVG3DEngine engine;

	private bool HBMNOCECEKK = true;

	public bool EnableEndBlackScreen = true;

	public bool ForceCloseEnhanceBlack = true;

	public float BlackScreenFadeDuration = 1f;

	public bool HideCommander;

	public bool HideOtherCharacters;

	public bool DisableLobbyBGM = true;

	public bool EnableRaycastHideFurniture;

	public bool EnableCharacterRootMotion;

	public bool DisableLight;

	private KNBFPKMPLLC PFKJHAGIIGK;

	public float LookAtSpeed = 1f;

	[CompilerGenerated]
	private bool CALKOGEGMJA__BackingField;

	private AJKNCHEJGEA HLOMLGHOKIN;

	private bool IFJDLGMLLIK;

	private const float CFIKIGAOHHP = 15f;

	public AVG3DEngine AFCNKFAELJK => JGEJNDODHIP.MCJFCCOOKJM(this, ref engine);

	public bool ABJJEPEOANL
	{
		get
		{
			if (MetaData != null && !MetaData.LOBDJJIGDGJ)
			{
				return false;
			}
			return HBMNOCECEKK;
		}
	}

	public bool OHILKJLJJML
	{
		get
		{
			if (MetaData != null && MetaData.HADJFCGNIDN)
			{
				return true;
			}
			return HBMNOCECEKK;
		}
	}

	public float PGAADELGGII => BlackScreenFadeDuration * 0.5f;

	public KNBFPKMPLLC KLGKEIEMABD
	{
		get
		{
			return PFKJHAGIIGK;
		}
		set
		{
			PFKJHAGIIGK = value;
		}
	}

	public bool OJHAKNGPOEN
	{
		[CompilerGenerated]
		get
		{
			return CALKOGEGMJA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CALKOGEGMJA__BackingField = value;
		}
	}

	public AVG3DScenarioData JANLOIPDOJK
	{
		get
		{
			if (MetaData == null)
			{
				return null;
			}
			return MetaData.JANLOIPDOJK;
		}
	}

	public DCHOHJHIGOA CCFPDLPLAAL
	{
		get
		{
			if (MetaData == null)
			{
				return null;
			}
			return MetaData.CCFPDLPLAAL;
		}
	}

	public GameObject LPLAPHFKGHB
	{
		get
		{
			if (MetaData == null)
			{
				return null;
			}
			return MetaData.LPLAPHFKGHB;
		}
	}

	public GameObject DBGAODACANG
	{
		get
		{
			if (MetaData == null)
			{
				return null;
			}
			return MetaData.DBGAODACANG;
		}
	}

	public GameObject KKDPCNKOEHF
	{
		get
		{
			if (MetaData == null)
			{
				return null;
			}
			return MetaData.KKDPCNKOEHF;
		}
	}

	public GameObject KJDJDABADOF
	{
		get
		{
			if (MetaData == null)
			{
				return null;
			}
			return MetaData.KJDJDABADOF;
		}
	}

	public GameObject OBMLHAKFKBF
	{
		get
		{
			if (MetaData == null)
			{
				return null;
			}
			return MetaData.OBMLHAKFKBF;
		}
	}

	public GameObject IHPNHCKCDAC
	{
		get
		{
			if (MetaData == null)
			{
				return null;
			}
			return MetaData.IHPNHCKCDAC;
		}
	}

	public bool KDJBCGOBDIB()
	{
		if (AFCNKFAELJK.BAECKMHJHKB.HPLPHLEFEFM == null)
		{
			return true;
		}
		if (CCFPDLPLAAL != null && AFCNKFAELJK.BAECKMHJHKB.HPLPHLEFEFM.JIHMJKMMILL == CCFPDLPLAAL.JIHMJKMMILL)
		{
			return true;
		}
		return false;
	}

	public void DJOIBFBMKMG(BIMHIAPDNGO OCOBNKEAJOB)
	{
		NIJCKENBIHJ();
		MetaData = OCOBNKEAJOB;
		AllMetaDataIdList.Add(MetaData.BJHIGAPDGBP);
	}

	public DCHOHJHIGOA ALCAADMMEOM(string DDDBJCFCICI)
	{
		return new DCHOHJHIGOA(JANLOIPDOJK.DGBPBNDJKID(DDDBJCFCICI));
	}

	public void JILAOJOCHLL()
	{
		if (JANLOIPDOJK != null)
		{
			HBMNOCECEKK = JANLOIPDOJK.enableStartBlackScreen;
			EnableEndBlackScreen = JANLOIPDOJK.enableEndBlackScreen;
			BlackScreenFadeDuration = JANLOIPDOJK.blackScreenFadeDuration;
			HideCommander = JANLOIPDOJK.hideCommander;
			HideOtherCharacters = JANLOIPDOJK.hideOtherCharacters;
			DisableLobbyBGM = JANLOIPDOJK.disableLobbyBGM;
			EnableRaycastHideFurniture = JANLOIPDOJK.enableRaycastHideFurniture;
			EnableCharacterRootMotion = JANLOIPDOJK.enableCharacterRootMotion;
			DisableLight = JANLOIPDOJK.disableLight;
			ForceCloseEnhanceBlack = true;
		}
	}

	public IIHAPHKNLBJ MJKHKJNNGPP(string FGLFAKPDCAB = "")
	{
		IIHAPHKNLBJ iIHAPHKNLBJ = IIHAPHKNLBJ.Default;
		if (MetaData == null)
		{
			return iIHAPHKNLBJ;
		}
		bool flag = FGLFAKPDCAB == "";
		foreach (AVG3DPageData page in MetaData.JANLOIPDOJK.pages)
		{
			if (page.id == FGLFAKPDCAB)
			{
				flag = true;
			}
			if (!flag)
			{
				continue;
			}
			foreach (AVG3DCommandBase command in page.commands)
			{
				if (command != null && command is AVG3DCommand_ChangeUIType aVG3DCommand_ChangeUIType)
				{
					iIHAPHKNLBJ = aVG3DCommand_ChangeUIType.uiType;
				}
				if (iIHAPHKNLBJ != IIHAPHKNLBJ.NoText)
				{
					break;
				}
			}
			if (iIHAPHKNLBJ != IIHAPHKNLBJ.NoText)
			{
				break;
			}
		}
		return iIHAPHKNLBJ;
	}

	public void GALCGKAKIDD(bool KGHPEMADGFE)
	{
		if (MetaData != null && MetaData.LPLAPHFKGHB != null)
		{
			MetaData.LPLAPHFKGHB.SetActive(KGHPEMADGFE);
		}
	}

	public void NIJCKENBIHJ()
	{
		if (MetaData != null)
		{
			MetaData.NIJCKENBIHJ();
		}
		MetaData = null;
		HBMNOCECEKK = true;
		EnableEndBlackScreen = true;
		ForceCloseEnhanceBlack = true;
		BlackScreenFadeDuration = 0.5f;
		HideCommander = true;
		HideOtherCharacters = false;
		PFKJHAGIIGK = KNBFPKMPLLC.None;
		LookAtSpeed = 1f;
		DisableLobbyBGM = true;
		OJHAKNGPOEN = false;
		NPPBIKCLLHO();
		IFJDLGMLLIK = false;
	}

	public string DIBHOIJBFCC(DCHOHJHIGOA IMGMGNEHCGF, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= IMGMGNEHCGF.NCMJIKHFNFG.nextPageIds.Count)
		{
			if (IMGMGNEHCGF.NCMJIKHFNFG.nextPageIds.Count > 0)
			{
				LoggerHelper.Info("AVG3D nextPageIds next page id: " + IMGMGNEHCGF.NCMJIKHFNFG.nextPageIds.get_Item(0));
				return IMGMGNEHCGF.NCMJIKHFNFG.nextPageIds.get_Item(0);
			}
			LoggerHelper.Info("AVG3D nextPageIds empty next page id");
			if (MetaData.FOPAOAMGKIC == "Regress")
			{
				return "END";
			}
			return "";
		}
		LoggerHelper.Info("AVG3D next page id: " + IMGMGNEHCGF.NCMJIKHFNFG.nextPageIds.get_Item(0));
		return IMGMGNEHCGF.NCMJIKHFNFG.nextPageIds.get_Item(JFDBEBMJNEE);
	}

	[CompilerGenerated]
	private void IKNIONDDJGP(object BPHHALPPCME)
	{
		IFJDLGMLLIK = true;
	}

	public void FKFBMCFFBNP(BIMHIAPDNGO OCOBNKEAJOB)
	{
		NIJCKENBIHJ();
		AllMetaDataIdList.Clear();
		MetaData = OCOBNKEAJOB;
		AllMetaDataIdList.Add(MetaData.BJHIGAPDGBP);
	}

	public void NPPBIKCLLHO()
	{
		if (HLOMLGHOKIN != null)
		{
			HLOMLGHOKIN.OFCHJEBIIKP();
		}
		HLOMLGHOKIN = null;
	}

	public bool DJPJCJCJBJL()
	{
		if (MetaData != null)
		{
			if (MetaData.IBIDGAALIHO)
			{
				return false;
			}
			if (MetaData.DDBBDMFGOFN)
			{
				if (HLOMLGHOKIN != null)
				{
					HLOMLGHOKIN.OFCHJEBIIKP();
					HLOMLGHOKIN = null;
				}
				IFJDLGMLLIK = false;
			}
			return MetaData.DDBBDMFGOFN;
		}
		return false;
	}

	public DCHOHJHIGOA DGBPBNDJKID(string DDDBJCFCICI)
	{
		if (MetaData == null)
		{
			return null;
		}
		return MetaData.DGBPBNDJKID(DDDBJCFCICI);
	}

	public DCHOHJHIGOA ALCAADMMEOM(DCHOHJHIGOA IMGMGNEHCGF)
	{
		if (IMGMGNEHCGF == null || IMGMGNEHCGF.NCMJIKHFNFG == null || IMGMGNEHCGF.NCMJIKHFNFG.nextPageIds.Count == 0)
		{
			return null;
		}
		return new DCHOHJHIGOA(JANLOIPDOJK.DGBPBNDJKID(IMGMGNEHCGF.NCMJIKHFNFG.nextPageIds.get_Item(0)));
	}

	public DCHOHJHIGOA ALCAADMMEOM(DCHOHJHIGOA IMGMGNEHCGF, int JFDBEBMJNEE)
	{
		if (IMGMGNEHCGF == null || IMGMGNEHCGF.NCMJIKHFNFG == null || IMGMGNEHCGF.NCMJIKHFNFG.nextPageIds.Count == 0)
		{
			return null;
		}
		return new DCHOHJHIGOA(JANLOIPDOJK.DGBPBNDJKID(IMGMGNEHCGF.NCMJIKHFNFG.nextPageIds.get_Item(JFDBEBMJNEE)));
	}

	public bool EJFKHEMGBCI()
	{
		if (HLOMLGHOKIN == null)
		{
			HLOMLGHOKIN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(15f, (object BPHHALPPCME) =>
			{
				IFJDLGMLLIK = true;
			});
		}
		return IFJDLGMLLIK;
	}
}
