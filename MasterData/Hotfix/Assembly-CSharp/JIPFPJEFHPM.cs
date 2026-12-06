using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using StaticTable;
using UnityEngine;
using UnityEngine.UI;

public class JIPFPJEFHPM
{
	private const int BMHAOICBKHB = 146;

	private Dictionary<string, uint> PKKIJLMDGAI = new Dictionary<string, uint>
	{
		{ "intl", 141u },
		{ "jp", 142u },
		{ "kr", 143u },
		{ "tw", 144u }
	};

	private Transform IIHMKDNGOAA;

	private Text JJBAIJPBOCH;

	private Text MPLBBHCAJPG;

	private Button IHFIPDFJEAN;

	private bool BOJIGEPEJJG(string JJHIEGJDPCP, out string LOFOELMBDBM)
	{
		LOFOELMBDBM = "UnDefine";
		if (PKKIJLMDGAI.TryGetValue(JJHIEGJDPCP, out var value))
		{
			LOFOELMBDBM = LanguageDataManager.Instance.GetLanguageStringContent(value);
			return true;
		}
		return false;
	}

	public void Start(EventTriggerListener.ADAEIOBCAMB EKKHGACDHMG)
	{
		if (null != IHFIPDFJEAN)
		{
			EventTriggerListener.GMBACJEEACH(IHFIPDFJEAN.gameObject).onClick = EKKHGACDHMG;
		}
		if (null != JJBAIJPBOCH)
		{
			JJBAIJPBOCH.text = LanguageDataManager.Instance.GetLanguageStringContent(146L);
		}
	}

	private void DIEHKGKOEPO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IIJOBKKCIDG(ClientConfig.CurrentServerName);
	}

	public void GLBPBKBLCOE(Transform IIHMKDNGOAA, Text FGEANDDHBBM, Text JOCLPKEJGPM, Button GEHDMMMGNOI)
	{
		this.IIHMKDNGOAA = IIHMKDNGOAA;
		JJBAIJPBOCH = FGEANDDHBBM;
		MPLBBHCAJPG = JOCLPKEJGPM;
		IHFIPDFJEAN = GEHDMMMGNOI;
	}

	public void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(33027u, DIEHKGKOEPO);
	}

	public void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(33027u, DIEHKGKOEPO);
	}

	public void IIJOBKKCIDG(string EFBNCCHMFCE)
	{
		BOJIGEPEJJG(EFBNCCHMFCE, out var LOFOELMBDBM);
		if (null != MPLBBHCAJPG)
		{
			MPLBBHCAJPG.text = LOFOELMBDBM;
		}
	}
}
