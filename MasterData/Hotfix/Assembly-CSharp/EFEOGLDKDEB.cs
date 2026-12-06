using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.Animations;

public class EFEOGLDKDEB : KNENPGBDCJE
{
	public class ODPHCBDEBIK
	{
		public HALAGPGGAAO OHOBGIGFMNL;

		public GameObject BPNAMLNEDMJ;

		public float BKAHDCCPEHL;

		public bool JBNOAFGKKLJ;

		public ODPHCBDEBIK()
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
	}

	private List<ODPHCBDEBIK> HKKDDNDJAIM = new List<ODPHCBDEBIK>();

	private Dictionary<int, ODPHCBDEBIK> HJFPDIIPECD = new Dictionary<int, ODPHCBDEBIK>();

	private DitherSetting CEHKFAIHOOA;

	private Transform FALCLOIICML;

	public override void EPAEMFLAKDN()
	{
		LBLBEBIHLBP();
	}

	public void OLHFJCKFJBL(ODPHCBDEBIK ILCDDLDDHCM)
	{
		ILCDDLDDHCM.BPNAMLNEDMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (ILCDDLDDHCM.BPNAMLNEDMJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(ILCDDLDDHCM.BPNAMLNEDMJ);
		}
		HKKDDNDJAIM.Remove(ILCDDLDDHCM);
	}

	public override void FAGHHFMMNLH()
	{
		HKKDDNDJAIM.Clear();
		CEHKFAIHOOA = IIHMKDNGOAA.gameObject.AddComponent<DitherSetting>();
		CEHKFAIHOOA.shouldHolographic = true;
		HBJIPEHDFBB(0);
		FALCLOIICML = new GameObject("effect_root").transform;
		FALCLOIICML.SetParent(IIHMKDNGOAA);
		FALCLOIICML.MDCAEBBOIKK();
		RotationConstraint rotationConstraint = FALCLOIICML.gameObject.AddComponent<RotationConstraint>();
		rotationConstraint.constraintActive = true;
		rotationConstraint.AddSource(new ConstraintSource
		{
			sourceTransform = Singleton<LPPNLNMMMBN>.Instance.KPKDKNCECHP,
			weight = 1f
		});
		rotationConstraint.weight = 1f;
	}

	public void DJFNJEGMKCG(RepeatedField<int> AKIKAKILJHH, bool MBJFHPPMFHA = false)
	{
		foreach (int item in AKIKAKILJHH)
		{
			GBHAOOAIMGA(item, null, null, MBJFHPPMFHA);
		}
	}

	public ODPHCBDEBIK GBHAOOAIMGA(int NDJODELPCEN, MIDCHPOCOAJ IMJEPJKHLDA = null, MIDCHPOCOAJ IEELGIJIDAL = null, bool MBJFHPPMFHA = false)
	{
		if (IMJEPJKHLDA == null)
		{
			IMJEPJKHLDA = KFNJFGGPNCE;
		}
		HALAGPGGAAO hALAGPGGAAO = ((NDJODELPCEN > 0) ? LKPKEOCIFAI.FBCIJIMEKDM.GetDataById(NDJODELPCEN) : null);
		if (hALAGPGGAAO != null)
		{
			Transform transform = HFDJAMHIMAA<HPKFHINNGDB>()?.GNGLOGNENCG(hALAGPGGAAO.PLBJLNMMDCI);
			if (transform == null || string.IsNullOrEmpty(hALAGPGGAAO.PLBJLNMMDCI))
			{
				transform = FALCLOIICML;
			}
			double num = 0.0;
			num = ((!MFOJJCADFLK.FNGCCMMKDEK(hALAGPGGAAO.NLEPJEHDPIN)) ? DLPLGNHPJKE.OBMBLPHCNOB(IMJEPJKHLDA, IEELGIJIDAL, hALAGPGGAAO.NLEPJEHDPIN) : 1.0);
			string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Chess/" + hALAGPGGAAO.DHFDLIIJLKP + ".prefab";
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
			if (gameObject != null)
			{
				gameObject.transform.SetParent(transform);
				gameObject.transform.MDCAEBBOIKK();
				gameObject.transform.localScale = Vector3.one * (float)num;
			}
			ODPHCBDEBIK oDPHCBDEBIK = new ODPHCBDEBIK
			{
				OHOBGIGFMNL = hALAGPGGAAO,
				BPNAMLNEDMJ = gameObject,
				BKAHDCCPEHL = Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK,
				JBNOAFGKKLJ = MBJFHPPMFHA
			};
			HKKDDNDJAIM.Add(oDPHCBDEBIK);
			NKPMFJPBNHL();
			return oDPHCBDEBIK;
		}
		if (NDJODELPCEN != 0)
		{
			LoggerHelper.Error($"配置错误 不存在特效{NDJODELPCEN}");
			return null;
		}
		return null;
	}

	public void HBJIPEHDFBB(int IMFBKLEMOOJ)
	{
		if (!(CEHKFAIHOOA == null))
		{
			CEHKFAIHOOA.DAIKNLPJHPG();
			switch (IMFBKLEMOOJ)
			{
			case 0:
				CEHKFAIHOOA.concealLerp = 0f;
				CEHKFAIHOOA.holographicColor = Color.white;
				break;
			case 1:
				CEHKFAIHOOA.concealLerp = 1f;
				CEHKFAIHOOA.holographicColor = Color.white;
				break;
			case 2:
				CEHKFAIHOOA.concealLerp = 1f;
				CEHKFAIHOOA.holographicColor = new Color(2.297397f, 1.081681f, 0f);
				break;
			}
			CEHKFAIHOOA.APNGOKOPEDD();
		}
	}

	private void LBLBEBIHLBP()
	{
		foreach (ODPHCBDEBIK item in HKKDDNDJAIM)
		{
			if (item.BPNAMLNEDMJ != null)
			{
				item.BPNAMLNEDMJ.transform.SetParent(null);
				item.BPNAMLNEDMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.BPNAMLNEDMJ);
			}
		}
		HKKDDNDJAIM.Clear();
	}

	public override void ODMOPHHJKIN(float PHLIBECGKMO)
	{
		base.ODMOPHHJKIN(PHLIBECGKMO);
		for (int num = HKKDDNDJAIM.Count - 1; num >= 0; num--)
		{
			ODPHCBDEBIK oDPHCBDEBIK = HKKDDNDJAIM.get_Item(num);
			if ((double)oDPHCBDEBIK.BKAHDCCPEHL + oDPHCBDEBIK.OHOBGIGFMNL.JJBGBNHILAD < (double)Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK)
			{
				oDPHCBDEBIK.BPNAMLNEDMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
				if (oDPHCBDEBIK.BPNAMLNEDMJ != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(oDPHCBDEBIK.BPNAMLNEDMJ);
				}
				HKKDDNDJAIM.RemoveAt(num);
			}
		}
	}

	public override void PPDFDNHBAIB()
	{
		LBLBEBIHLBP();
		Object.Destroy(CEHKFAIHOOA);
		FALCLOIICML.transform.SetParent(null);
		Object.Destroy(FALCLOIICML.gameObject);
	}

	public override void BMMBONAJGPO(FBHGKEFNKJO ILCDDLDDHCM, MDOOOEFIHNC FEJNILNCPEL, object AAIHONDHEGA)
	{
		if (ILCDDLDDHCM == FBHGKEFNKJO.OnPauseGame)
		{
			foreach (ODPHCBDEBIK item in HKKDDNDJAIM)
			{
				ParticleSystem[] array = item?.BPNAMLNEDMJ?.GetComponentsInChildren<ParticleSystem>();
				if (array != null)
				{
					ParticleSystem[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						array2[i]?.Pause();
					}
				}
			}
		}
		if (ILCDDLDDHCM != FBHGKEFNKJO.OnResumeGame)
		{
			return;
		}
		foreach (ODPHCBDEBIK item2 in HKKDDNDJAIM)
		{
			ParticleSystem[] array3 = item2?.BPNAMLNEDMJ?.GetComponentsInChildren<ParticleSystem>();
			if (array3 != null)
			{
				ParticleSystem[] array2 = array3;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i]?.Play();
				}
			}
		}
	}

	private void NKPMFJPBNHL()
	{
		HJFPDIIPECD.Clear();
		foreach (ODPHCBDEBIK item in HKKDDNDJAIM)
		{
			HJFPDIIPECD.TryGetValue(item.OHOBGIGFMNL.ECOAIAMODHN, out var value);
			if (value == null || value.OHOBGIGFMNL.PNENHJNNDGN < item.OHOBGIGFMNL.PNENHJNNDGN)
			{
				HJFPDIIPECD.set_Item(item.OHOBGIGFMNL.ECOAIAMODHN, item);
			}
			else if (value.OHOBGIGFMNL.PNENHJNNDGN == item.OHOBGIGFMNL.PNENHJNNDGN && value.BKAHDCCPEHL < item.BKAHDCCPEHL)
			{
				HJFPDIIPECD.set_Item(item.OHOBGIGFMNL.ECOAIAMODHN, item);
			}
		}
		foreach (ODPHCBDEBIK item2 in HKKDDNDJAIM)
		{
			item2.BPNAMLNEDMJ?.SetActive(HJFPDIIPECD.ContainsValue(item2) || item2.OHOBGIGFMNL.ECOAIAMODHN == 0);
		}
	}

	public override void MGNDPPLEBDM(ACKOOLJKGCD ILCDDLDDHCM, object AAIHONDHEGA)
	{
		if (ILCDDLDDHCM != ACKOOLJKGCD.OnDie)
		{
			return;
		}
		for (int num = HKKDDNDJAIM.Count - 1; num >= 0; num--)
		{
			ODPHCBDEBIK oDPHCBDEBIK = HKKDDNDJAIM.get_Item(num);
			if (oDPHCBDEBIK.JBNOAFGKKLJ)
			{
				oDPHCBDEBIK.BPNAMLNEDMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
				if (oDPHCBDEBIK.BPNAMLNEDMJ != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(oDPHCBDEBIK.BPNAMLNEDMJ);
				}
				HKKDDNDJAIM.RemoveAt(num);
			}
		}
	}
}
