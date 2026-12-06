using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class JOPIFKDFMPK
{
	public NIHHHLGHNAM JKBFIAPPDKF;

	public HNOIJIAPLAD HPOFMLPILJM;

	[CompilerGenerated]
	private readonly List<NGAJBFHJENP> OBDGPOAONKO__BackingField;

	public uint BJHIGAPDGBP => JKBFIAPPDKF.BJHIGAPDGBP;

	public string MOLMKCBPIAH => JPKBLHJDOAI.MEKONCAOKFG(HPOFMLPILJM.MOLMKCBPIAH);

	public string HGJOJJNDECG => JPKBLHJDOAI.MEKONCAOKFG(HPOFMLPILJM.HGJOJJNDECG);

	public bool FNLGCMJABCJ
	{
		get
		{
			NIHHHLGHNAM dataById = LKPKEOCIFAI.KBEKMLKIMEA.GetDataById(JKBFIAPPDKF.OLEKALOLFCE, ignoreEmpty: true);
			if (dataById == null)
			{
				return true;
			}
			uint pAPNJOHELJJ = dataById.IHCHOJFOAAJ;
			if (Singleton<KILGDGPEMBF>.Instance.DOKFFMBMHLF(pAPNJOHELJJ))
			{
				return true;
			}
			return false;
		}
	}

	public bool ANCLLGMIGPE
	{
		get
		{
			if (Singleton<KILGDGPEMBF>.Instance.DOKFFMBMHLF(JKBFIAPPDKF.IHCHOJFOAAJ))
			{
				return true;
			}
			return false;
		}
	}

	public List<NGAJBFHJENP> KECIBIDDLLG
	{
		[CompilerGenerated]
		get
		{
			return OBDGPOAONKO__BackingField;
		}
	}

	public bool MOMNFLLAMCD()
	{
		if (FNLGCMJABCJ && !ANCLLGMIGPE)
		{
			return GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_sim_tutorial_level_{JKBFIAPPDKF.IHCHOJFOAAJ}") == 0;
		}
		return false;
	}

	public void ELJKDMLNCNN()
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_sim_tutorial_level_{JKBFIAPPDKF.IHCHOJFOAAJ}", 1);
	}

	public JOPIFKDFMPK(NIHHHLGHNAM DMLAAAJAFLL)
	{
		JKBFIAPPDKF = DMLAAAJAFLL;
		HPOFMLPILJM = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(DMLAAAJAFLL.IHCHOJFOAAJ);
		OBDGPOAONKO__BackingField = JKBFIAPPDKF.KJCHIHAGGOI.Select((uint t) => LKPKEOCIFAI.KBEEGKICCFM.GetDataById(t)).ToList();
	}
}
