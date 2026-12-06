using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.FixedMath;
using UnityEngine;

public class EAJJGLJAECB : global::MAIJMBNIEIM<PGDBPDECDLN>
{
	private const int DCGNPLJBJHL = 10;

	private int PPHPBLJOJPD;

	public bool DPOCHKMMPEO => Time.frameCount - PPHPBLJOJPD >= 10;

	public EAJJGLJAECB(GBPPAFFPGME BKAAJALFCPE)
		: base(BKAAJALFCPE)
	{
	}

	protected override void IIMNMENPAAL(PGDBPDECDLN FJOHFBDLKDH)
	{
		PPHPBLJOJPD = Time.frameCount;
		MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
		List<NCNLJOAEJGK> list = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		PJMCJFAEDFP pGBOJOIBNEE = mLGCBFDMNPA.JINMJKMEGOE.KEAOCKHLLPJ();
		for (int i = 0; i < FJOHFBDLKDH.LLALOKAAKJH.Length; i++)
		{
			FDJALNLHPJL fDJALNLHPJL = FJOHFBDLKDH.LLALOKAAKJH[i];
			if (FJOHFBDLKDH.PPNMBFDNBPB)
			{
				OEOECJDKKGM.MAAEMEEONAF(fixV3.MEKONCAOKFG(fDJALNLHPJL.CONEILLICCH), fixV3.MEKONCAOKFG(fDJALNLHPJL.JCECOLIPJCB), pGBOJOIBNEE, list);
				for (int j = 0; j < list.Count; j++)
				{
					long num = mLGCBFDMNPA.PHOLBPNDNGM.HIHGMJKGBID(list.get_Item(j).GPNEDNDNELJ);
					if (num != 0L)
					{
						HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(num);
						if (hCMEGELGGDA != null && !hCMEGELGGDA.LADOMFNPHAO && hCMEGELGGDA.AEMIODFJKKJ != null)
						{
							CLALIDLLIOC(hCMEGELGGDA);
						}
					}
				}
				if (fDJALNLHPJL.BJEEFAMCJLI == KBEBLHEANKM.KAELPOHMDKC())
				{
					continue;
				}
			}
			Vector3 cONEILLICCH = fDJALNLHPJL.CONEILLICCH;
			Vector3 vector = fDJALNLHPJL.JCECOLIPJCB - cONEILLICCH;
			Debug.DrawLine(cONEILLICCH, fDJALNLHPJL.JCECOLIPJCB, Color.blue, 1f);
			float magnitude = vector.magnitude;
			int num2 = 0;
			if (fDJALNLHPJL.MICLJJNHJEA == Vector2.zero)
			{
				num2 = Physics.OverlapSphereNonAlloc(cONEILLICCH, 0.5f, global::MAIJMBNIEIM<PGDBPDECDLN>.DFJGEJEAIEB, fDJALNLHPJL.BJEEFAMCJLI);
				for (int k = 0; k < num2; k++)
				{
					PPOLEPAOFEE(global::MAIJMBNIEIM<PGDBPDECDLN>.DFJGEJEAIEB[k]);
					global::MAIJMBNIEIM<PGDBPDECDLN>.DFJGEJEAIEB[k] = null;
				}
				num2 = ((!(magnitude < 0.5f)) ? Physics.RaycastNonAlloc(cONEILLICCH, vector, global::MAIJMBNIEIM<PGDBPDECDLN>.LBLMIENIEDM, magnitude, fDJALNLHPJL.BJEEFAMCJLI) : 0);
			}
			else
			{
				num2 = Physics.BoxCastNonAlloc((fDJALNLHPJL.JCECOLIPJCB + fDJALNLHPJL.CONEILLICCH) * 0.5f, new Vector3(fDJALNLHPJL.MICLJJNHJEA.x, fDJALNLHPJL.MICLJJNHJEA.y, magnitude) * 0.5f, orientation: Quaternion.FromToRotation(Vector3.forward, vector), direction: vector.normalized, results: global::MAIJMBNIEIM<PGDBPDECDLN>.LBLMIENIEDM, maxDistance: 0f);
			}
			for (int l = 0; l < num2; l++)
			{
				Collider collider = global::MAIJMBNIEIM<PGDBPDECDLN>.LBLMIENIEDM[l].collider;
				PPOLEPAOFEE(collider);
			}
			Array.Clear(global::MAIJMBNIEIM<PGDBPDECDLN>.LBLMIENIEDM, 0, num2);
		}
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
	}
}
