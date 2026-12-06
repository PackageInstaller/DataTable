using CommonFrameWork;
using UnityEngine;

namespace Activities.ActivityKittyCafe;

public class ActivityKittycafe2ArticleModel : ActivityKittyCafeModel
{
	private JAJFPFMAKBI KIDBCEOHNLD;

	private FFMJLJNIILJ GAHONENBMFO;

	public bool CanMultiAvatar;

	private uint OACODMDEKON;

	public float InteractOffsetX;

	private Transform ENKDIIPOMBE;

	public bool IsUpdateLevel;

	public JAJFPFMAKBI PKCMHEJCJNC => KIDBCEOHNLD;

	public FFMJLJNIILJ BFEGBEDCDDC => GAHONENBMFO;

	public new uint MLAGAKAELEJ => OACODMDEKON;

	public override bool PDICEIHONLG()
	{
		return HMKPNMDKPFJ() > 0;
	}

	public override bool DDJOICBAOMO()
	{
		if (!CanMultiAvatar)
		{
			return HMKPNMDKPFJ() == 0;
		}
		return true;
	}

	public override bool AJAFILEEGBP()
	{
		return true;
	}

	public Vector3 EMJKLFHGECA()
	{
		return OGAAIKAOKJM.EMJKLFHGECA();
	}

	public void HIGOIAFEJHA(uint JJDBINEHHEK)
	{
		IsUpdateLevel = false;
		POJJAPLJFGN dataById = LKPKEOCIFAI.NFKCCCEGIBN.GetDataById(GAHONENBMFO.MEADJEFAKLH);
		if (dataById == null || dataById.KJDGFOJPJCL == null || dataById.KJDGFOJPJCL.Length == 0)
		{
			return;
		}
		JAJFPFMAKBI jAJFPFMAKBI = null;
		foreach (uint item in dataById.KJDGFOJPJCL)
		{
			JAJFPFMAKBI dataById2 = LKPKEOCIFAI.DGOKJIFMHKI.GetDataById(item);
			if (Singleton<LMAIIFAKIDH>.Instance.NFIONIGGFKH(dataById2.OAECAMNLCID) == JJDBINEHHEK)
			{
				jAJFPFMAKBI = (KIDBCEOHNLD = LKPKEOCIFAI.DGOKJIFMHKI.GetDataById(item));
				if (!IELMFHBLJPM.Equals(jAJFPFMAKBI.EKEGCFLMJLD))
				{
					IELMFHBLJPM = jAJFPFMAKBI.EKEGCFLMJLD;
					OGAAIKAOKJM = new AGKNNGEJMPM(this, IELMFHBLJPM, ENKDIIPOMBE);
					IsUpdateLevel = true;
				}
				break;
			}
		}
	}

	public void MACBHLPMPPL()
	{
		if (IsUpdateLevel)
		{
			((AGKNNGEJMPM)OGAAIKAOKJM).MACBHLPMPPL();
		}
	}

	public override void FAGMBBLGAGD(object LCHDHKPOFMB = null)
	{
		global::LKIEDBJHDOG<ActivityKittyCafeModel>[] bJFADKFHDDO = new global::LKIEDBJHDOG<ActivityKittyCafeModel>[1]
		{
			new MNLEPMHIAEI()
		};
		GOPAPKMFLNG = global::KNKMJFCBJNF<ActivityKittyCafeModel>.CPHAJOBJLKL("ActivityModelState", this, new PKFGOHHFKKA(), bJFADKFHDDO);
		GOPAPKMFLNG.Start<MNLEPMHIAEI>(LCHDHKPOFMB);
	}

	public void PCNOOPIDPKH(FFMJLJNIILJ GMLBCGDGLHH)
	{
		GAHONENBMFO = GMLBCGDGLHH;
		OACODMDEKON = GMLBCGDGLHH.IHCHOJFOAAJ;
		POJJAPLJFGN dataById = LKPKEOCIFAI.NFKCCCEGIBN.GetDataById(GAHONENBMFO.MEADJEFAKLH);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item in dataById.KJDGFOJPJCL)
		{
			JAJFPFMAKBI dataById2 = LKPKEOCIFAI.DGOKJIFMHKI.GetDataById(item);
			if (Singleton<LMAIIFAKIDH>.Instance.KKJLIJBBOLP(dataById2.OAECAMNLCID))
			{
				KIDBCEOHNLD = dataById2;
				break;
			}
		}
		if (KIDBCEOHNLD != null)
		{
			CanMultiAvatar = KIDBCEOHNLD.CNHAGDMIOMC == 1;
		}
	}

	public void LBGDADCCFDI(string LOFOELMBDBM)
	{
		if (!OGAAIKAOKJM.LPBKNGMCMHM() || !this.CPBBLICNAGD())
		{
			return;
		}
		GameObject gameObject = base.gameObject.LMJLCJPLEBA(KIDBCEOHNLD.EKEGCFLMJLD + "/" + KIDBCEOHNLD.JIOIBJPNNDB);
		if (gameObject == null)
		{
			return;
		}
		foreach (Transform item in gameObject.transform)
		{
			item.gameObject.SetActive(value: false);
		}
		GameObject gameObject2 = base.gameObject;
		if ((object)gameObject2 != null)
		{
			gameObject2.LMJLCJPLEBA(KIDBCEOHNLD.EKEGCFLMJLD + "/" + KIDBCEOHNLD.JIOIBJPNNDB + "/" + LOFOELMBDBM).KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	protected override void LPGJJLFBFHO(Transform NMMILDIJDLE)
	{
		ENKDIIPOMBE = NMMILDIJDLE;
		OGAAIKAOKJM = new AGKNNGEJMPM(this, IELMFHBLJPM, NMMILDIJDLE);
	}

	public BDCLPAOIKGP AKDDMOLDNOI()
	{
		return OGAAIKAOKJM;
	}
}
