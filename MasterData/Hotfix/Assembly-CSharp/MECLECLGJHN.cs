using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using MiniGames.Chess;
using UnityEngine;

public class MECLECLGJHN
{
	public OAHBCEPFCAL HMAGFIPFNOH;

	[CompilerGenerated]
	private float HAFIKPGGNMA__BackingField;

	public KFCFAKPNHCD JKBFIAPPDKF;

	private CEPLGABIMLC ALADHCDPOGE;

	private Dictionary<int, Queue<float[]>> PHDALCIJADI = new Dictionary<int, Queue<float[]>>();

	private bool KHDACMIJBPB;

	private float CGJJBJIOJIE;

	private float[] INNGLHMPKNL = new float[2];

	public float HKLMIDDLBAG
	{
		[CompilerGenerated]
		get
		{
			return HAFIKPGGNMA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HAFIKPGGNMA__BackingField = value;
		}
	}

	public float KBEPJFFLHIN()
	{
		return CGJJBJIOJIE;
	}

	public void KNFFBMFNIOI(float LNMBPJHDCHD)
	{
		INNGLHMPKNL[(!(LNMBPJHDCHD > 0f)) ? 1u : 0u] += Math.Abs(LNMBPJHDCHD);
	}

	public void IHDCCHPJCBH(int OAJJGAINOHH)
	{
		switch (OAJJGAINOHH)
		{
		case 0:
			INNGLHMPKNL[0] = 0f;
			INNGLHMPKNL[1] = 0f;
			break;
		case 1:
			INNGLHMPKNL[0] = 0f;
			break;
		case 2:
			INNGLHMPKNL[1] = 0f;
			break;
		}
	}

	public void LJAJBPHJJLF(int NDCDDHDEHGD, float[] DAJKDKHDDBP)
	{
		if (!PHDALCIJADI.ContainsKey(NDCDDHDEHGD))
		{
			PHDALCIJADI.set_Item(NDCDDHDEHGD, new Queue<float[]>());
		}
		PHDALCIJADI.get_Item(NDCDDHDEHGD).Enqueue(DAJKDKHDDBP);
		EFNKABBDJLN();
	}

	public void GGMBBFPLMHH(OAHBCEPFCAL PAPJDGEPNMB)
	{
		if (HMAGFIPFNOH != OAHBCEPFCAL.Start || PAPJDGEPNMB != OAHBCEPFCAL.Start)
		{
			HMAGFIPFNOH = PAPJDGEPNMB;
			JKBFIAPPDKF = LKPKEOCIFAI.MIAOCKOGLPP.GetDataById((long)HMAGFIPFNOH, ignoreEmpty: true);
			HKLMIDDLBAG = 0f;
			CGJJBJIOJIE = 0f;
			INNGLHMPKNL[0] = 0f;
			INNGLHMPKNL[1] = 0f;
			PHDALCIJADI.Clear();
			EFNKABBDJLN();
		}
	}

	public static float[] EACJFDLIMKB()
	{
		float[] array = new float[3];
		for (int i = 0; i < 3; i++)
		{
			array[i] = 0f;
		}
		return array;
	}

	public void ABMAJFKIKKG(int NDCDDHDEHGD)
	{
		if (PHDALCIJADI.ContainsKey(NDCDDHDEHGD) && PHDALCIJADI.get_Item(NDCDDHDEHGD).Count > 0)
		{
			PHDALCIJADI.get_Item(NDCDDHDEHGD).Dequeue();
			EFNKABBDJLN();
		}
	}

	private void EFNKABBDJLN()
	{
		KHDACMIJBPB = true;
		ALADHCDPOGE.EFNKABBDJLN();
	}

	public float IOHEKCJIHKI(int KAABCJHOAGA)
	{
		if (KAABCJHOAGA != 0 && KAABCJHOAGA != 1)
		{
			return 0f;
		}
		if (KHDACMIJBPB)
		{
			BCFLBDAHIDM();
		}
		return INNGLHMPKNL[KAABCJHOAGA];
	}

	public MECLECLGJHN(OAHBCEPFCAL OLLFOONEOBL, CEPLGABIMLC LBDKJNCPAIO)
	{
		ALADHCDPOGE = LBDKJNCPAIO;
		GGMBBFPLMHH(OLLFOONEOBL);
	}

	public void BCFLBDAHIDM()
	{
		if (!KHDACMIJBPB)
		{
			return;
		}
		float cGJJBJIOJIE = CGJJBJIOJIE;
		IELBCDCLFJO();
		if (HMAGFIPFNOH == OAHBCEPFCAL.Hpmax)
		{
			float num = ((cGJJBJIOJIE == 0f) ? 0f : (ALADHCDPOGE.NDLCNIDOGAJ / cGJJBJIOJIE));
			float iMBDBDFDNLH = CGJJBJIOJIE * num;
			ALADHCDPOGE.PLCKMNACLJN(iMBDBDFDNLH);
			if (ChessDebug.DBGPrintAttr)
			{
				LoggerHelper.Info($"Entity[{ALADHCDPOGE.AGFOOEIJDHF.IIHMKDNGOAA.name}] HP: => {ALADHCDPOGE.NDLCNIDOGAJ}");
			}
		}
		if ((Mathf.Approximately(cGJJBJIOJIE, CGJJBJIOJIE) ? (-1) : ((CGJJBJIOJIE > cGJJBJIOJIE || true) ? 1 : 0)) > 0)
		{
			ALADHCDPOGE.MDBGJPFCPEM((int)HMAGFIPFNOH, CGJJBJIOJIE - cGJJBJIOJIE);
			if (HMAGFIPFNOH == OAHBCEPFCAL.Damage_Increase)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnCardDamageFactorChanged, ALADHCDPOGE.AGFOOEIJDHF, CGJJBJIOJIE - cGJJBJIOJIE);
			}
		}
	}

	private void IELBCDCLFJO()
	{
		float cGJJBJIOJIE = CGJJBJIOJIE;
		KFCFAKPNHCD jKBFIAPPDKF = JKBFIAPPDKF;
		if (jKBFIAPPDKF != null && jKBFIAPPDKF.LCOOAKNPFFE == 0)
		{
			float num = 0f;
			float num2 = 0f;
			foreach (KeyValuePair<int, Queue<float[]>> item in PHDALCIJADI)
			{
				foreach (float[] item2 in item.Value)
				{
					if (ChessDebug.DBGPrintAttr)
					{
						LoggerHelper.Info($"[ChessAttr] |--(检查影响参数) attrResultId:[{item.Key}]");
					}
					if (ChessDebug.DBGPrintAttr)
					{
						LoggerHelper.Info($"[ChessAttr] |--|--(检查影响参数) fixedValue = {num} + {item2[1]}");
					}
					num += item2[1];
					if (ChessDebug.DBGPrintAttr)
					{
						LoggerHelper.Info($"[ChessAttr] |--|--(检查影响参数) factor = {num2} + {item2[2]}");
					}
					num2 += item2[2];
				}
			}
			if (JKBFIAPPDKF.AAIBFNNFLFD)
			{
				CGJJBJIOJIE = HKLMIDDLBAG + num2;
				if (num > 0f && ChessDebug.DBGPrintAttr)
				{
					LoggerHelper.Info($"[ChessAttr] |--(WARNING) Entity[{ALADHCDPOGE.AGFOOEIJDHF.IIHMKDNGOAA.name}] 千分比类型属性 [{HMAGFIPFNOH}] 存在 fixedValue=[{num}]");
				}
			}
			else
			{
				num2 = 1f + num2 / 1000f;
				if (ChessDebug.DBGPrintAttr)
				{
					LoggerHelper.Info($"[ChessAttr] Entity[{ALADHCDPOGE.AGFOOEIJDHF.IIHMKDNGOAA.name}] 属性 [{HMAGFIPFNOH}] 计算 mFinalValue = {HKLMIDDLBAG} * {num2} + {num} ");
				}
				CGJJBJIOJIE = HKLMIDDLBAG * num2 + num;
			}
		}
		else
		{
			KFCFAKPNHCD jKBFIAPPDKF2 = JKBFIAPPDKF;
			if (jKBFIAPPDKF2 != null && jKBFIAPPDKF2.LCOOAKNPFFE == 1)
			{
				float num3 = 0f;
				foreach (KeyValuePair<int, Queue<float[]>> item3 in PHDALCIJADI)
				{
					foreach (float[] item4 in item3.Value)
					{
						num3 *= 1f - item4[2];
					}
				}
				if (ChessDebug.DBGPrintAttr)
				{
					LoggerHelper.Info($"[ChessAttr] Entity[{ALADHCDPOGE.AGFOOEIJDHF.IIHMKDNGOAA.name}] 属性 [{HMAGFIPFNOH}] 计算 mFinalValue = Math.Min({num3}, 1)");
				}
				CGJJBJIOJIE = Math.Min(num3, 1f);
			}
		}
		CGJJBJIOJIE = (float)Math.Round(CGJJBJIOJIE, 3);
		KHDACMIJBPB = false;
		float num4 = CGJJBJIOJIE - cGJJBJIOJIE;
		INNGLHMPKNL[(!(num4 > 0f)) ? 1u : 0u] += Math.Abs(num4);
		if (ChessDebug.DBGPrintAttr)
		{
			LoggerHelper.Info($"[ChessAttr] Entity[{ALADHCDPOGE.AGFOOEIJDHF.IIHMKDNGOAA.name}] 属性 [{HMAGFIPFNOH}] 变化 {cGJJBJIOJIE} => {CGJJBJIOJIE}");
		}
	}

	public float AHIHKMIMBLO()
	{
		if (KHDACMIJBPB)
		{
			BCFLBDAHIDM();
		}
		return CGJJBJIOJIE;
	}

	public void LANEEGDOJEP(float IMBDBDFDNLH)
	{
		HKLMIDDLBAG = IMBDBDFDNLH;
		EFNKABBDJLN();
	}
}
