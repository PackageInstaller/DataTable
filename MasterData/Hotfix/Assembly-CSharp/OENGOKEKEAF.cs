using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class OENGOKEKEAF : global::MAIJMBNIEIM<GEDOJPFMCMG>
{
	public OENGOKEKEAF(GBPPAFFPGME BKAAJALFCPE)
		: base(BKAAJALFCPE)
	{
	}

	protected override void IIMNMENPAAL(GEDOJPFMCMG IOJPEFJHEJM)
	{
		if (IOJPEFJHEJM == null)
		{
			LoggerHelper.Error("role is null!");
			return;
		}
		AEMIODFJKKJ aEMIODFJKKJ = IOJPEFJHEJM.AEMIODFJKKJ;
		if (aEMIODFJKKJ == null || aEMIODFJKKJ.HCGOICAFHMJ == null)
		{
			return;
		}
		Collider[] array = aEMIODFJKKJ.HCGOICAFHMJ;
		foreach (Collider collider in array)
		{
			if (collider == null)
			{
				continue;
			}
			Bounds bounds = collider.bounds;
			int num = Physics.OverlapBoxNonAlloc(bounds.center, bounds.extents, global::MAIJMBNIEIM<GEDOJPFMCMG>.DFJGEJEAIEB, aEMIODFJKKJ.MBBACMGANGM, KBEBLHEANKM.KAELPOHMDKC());
			for (int j = 0; j < num; j++)
			{
				GameObject gameObject = global::MAIJMBNIEIM<GEDOJPFMCMG>.DFJGEJEAIEB[j].gameObject;
				if (gameObject == null)
				{
					LoggerHelper.Error("gameObject is null!");
					continue;
				}
				GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HEMPIMFMKFE(gameObject);
				if (gEDOJPFMCMG == null)
				{
					continue;
				}
				if (gEDOJPFMCMG != IOJPEFJHEJM)
				{
					if (gEDOJPFMCMG is OAPGPFCGHPA oAPGPFCGHPA && oAPGPFCGHPA.HAGCIPIKHFH == IOJPEFJHEJM.GPNEDNDNELJ)
					{
						continue;
					}
					if (gEDOJPFMCMG is OAPGPFCGHPA || gEDOJPFMCMG is JLHMKBPLDGB)
					{
						List<GEDOJPFMCMG> OJKAHIPDOGA = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
						JJIHCAPFEHO.MDOGAKEHJKF(gEDOJPFMCMG, ref OJKAHIPDOGA);
						foreach (GEDOJPFMCMG item in OJKAHIPDOGA)
						{
							CLALIDLLIOC(item);
						}
						global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(OJKAHIPDOGA);
						continue;
					}
					CLALIDLLIOC(gEDOJPFMCMG);
				}
				global::MAIJMBNIEIM<GEDOJPFMCMG>.DFJGEJEAIEB[j] = null;
			}
		}
	}
}
