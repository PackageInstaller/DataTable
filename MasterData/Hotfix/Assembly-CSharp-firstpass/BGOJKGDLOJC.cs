using System;
using System.Collections.Generic;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

public class BGOJKGDLOJC
{
	private LoopStaggeredGridView BDKKCEANCEG;

	private NALAEBGNPGP GMFDAIKCFOA;

	private List<LoopStaggeredGridViewItem> FEDBDKKLNEB = new List<LoopStaggeredGridViewItem>();

	private RectTransform JMOAHPELGOO;

	private ScrollRect CAIECOMPLCA;

	public int GAEAECLKKCF;

	private GameObject ADEEMNGBBNB;

	private List<int> OJEHJKOBDLK = new List<int>();

	private RectTransform CHMEPNKBNBC;

	private RectTransform PKMJLNHIDMJ;

	private float PBACLEGONIP;

	private int GBIIJKFIOHC;

	private bool FIIOGKEDHEO;

	private Func<int, int, LoopStaggeredGridViewItem> AOMGMPGOALP;

	private Vector3[] GNFPNIBBHJK = new Vector3[4];

	private Vector3[] ANAEGKMCJFC = new Vector3[4];

	private int CEDMOGEEJBE;

	private int JGOFBAILOLK;

	private bool KAMDAHDNENM = true;

	private bool DDHFENJKMEM = true;

	private DHGOEAHMMMA JGKKDBNEEHE;

	private bool MEKFCINANBA = true;

	private int DHIFFMOKCFL;

	private float KOMMGFHNGGN;

	private Vector3 OEPCJIHKCIA = Vector3.zero;

	private int ILNAIKDPAIJ;

	public List<int> POOOGPGCPMO => OJEHJKOBDLK;

	public float FCBAPBJEOMG
	{
		get
		{
			if (FIIOGKEDHEO)
			{
				return PKMJLNHIDMJ.rect.height;
			}
			return PKMJLNHIDMJ.rect.width;
		}
	}

	public float OOLJNABNOPN => PKMJLNHIDMJ.rect.width;

	public float GPLLFLEIBFJ => PKMJLNHIDMJ.rect.height;

	private bool OCIOEKODNBC => BDKKCEANCEG.OCIOEKODNBC;

	public int DOJOEBNCNBC => OJEHJKOBDLK.Count;

	public void MPMEMMPGJID(LoopStaggeredGridViewItem OIAPNLFMIFI)
	{
		BDKKCEANCEG.MPMEMMPGJID(OIAPNLFMIFI);
	}

	public void LPGHBBNLIFA(LoopStaggeredGridView NMMILDIJDLE, int ABJLICGLNLM, int NEGDFCHNILB, Func<int, int, LoopStaggeredGridViewItem> ALCHBMFNHMH)
	{
		GAEAECLKKCF = NEGDFCHNILB;
		BDKKCEANCEG = NMMILDIJDLE;
		GMFDAIKCFOA = BDKKCEANCEG.AOONHEONOMH;
		ADEEMNGBBNB = BDKKCEANCEG.gameObject;
		CAIECOMPLCA = ADEEMNGBBNB.GetComponent<ScrollRect>();
		JGKKDBNEEHE = new DHGOEAHMMMA(PBACLEGONIP);
		CHMEPNKBNBC = CAIECOMPLCA.GetComponent<RectTransform>();
		JMOAHPELGOO = CAIECOMPLCA.content;
		PKMJLNHIDMJ = CAIECOMPLCA.viewport;
		if (PKMJLNHIDMJ == null)
		{
			PKMJLNHIDMJ = CHMEPNKBNBC;
		}
		FIIOGKEDHEO = GMFDAIKCFOA == NALAEBGNPGP.TopToBottom || GMFDAIKCFOA == NALAEBGNPGP.BottomToTop;
		AOMGMPGOALP = ALCHBMFNHMH;
		GBIIJKFIOHC = ABJLICGLNLM;
		PKMJLNHIDMJ.GetLocalCorners(ANAEGKMCJFC);
		if (GBIIJKFIOHC < 0)
		{
			MEKFCINANBA = false;
		}
		if (MEKFCINANBA)
		{
			JGKKDBNEEHE.MELFNIGCDHO(GBIIJKFIOHC);
		}
		else
		{
			JGKKDBNEEHE.MELFNIGCDHO(0);
		}
		JGOFBAILOLK = 0;
		CEDMOGEEJBE = 0;
		DDHFENJKMEM = true;
		KAMDAHDNENM = true;
	}

	public float OIBLGLBDHCL(int FBLOLLOFEGM)
	{
		return JGKKDBNEEHE.OIBLGLBDHCL(FBLOLLOFEGM);
	}

	public void FDHFCAKNNID()
	{
		if (FEDBDKKLNEB.Count == 0)
		{
			return;
		}
		if (GMFDAIKCFOA == NALAEBGNPGP.TopToBottom)
		{
			LoopStaggeredGridViewItem loopStaggeredGridViewItem = FEDBDKKLNEB.get_Item(0);
			LoopStaggeredGridViewItem loopStaggeredGridViewItem2 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			if (loopStaggeredGridViewItem.BJHMKIKDFBG > 0f || (loopStaggeredGridViewItem.NDPKDCOAHLF == CEDMOGEEJBE && loopStaggeredGridViewItem.BJHMKIKDFBG != 0f))
			{
				FJMOMGDEIOC();
				return;
			}
			float num = CNFKCLJHEPF();
			if (0f - loopStaggeredGridViewItem2.BENPJIOPEPG > num || (loopStaggeredGridViewItem2.NDPKDCOAHLF == JGOFBAILOLK && 0f - loopStaggeredGridViewItem2.BENPJIOPEPG != num))
			{
				FJMOMGDEIOC();
			}
		}
		else if (GMFDAIKCFOA == NALAEBGNPGP.BottomToTop)
		{
			LoopStaggeredGridViewItem loopStaggeredGridViewItem3 = FEDBDKKLNEB.get_Item(0);
			LoopStaggeredGridViewItem loopStaggeredGridViewItem4 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			if (loopStaggeredGridViewItem3.BENPJIOPEPG < 0f || (loopStaggeredGridViewItem3.NDPKDCOAHLF == CEDMOGEEJBE && loopStaggeredGridViewItem3.BENPJIOPEPG != 0f))
			{
				FJMOMGDEIOC();
				return;
			}
			float num2 = CNFKCLJHEPF();
			if (loopStaggeredGridViewItem4.BJHMKIKDFBG > num2 || (loopStaggeredGridViewItem4.NDPKDCOAHLF == JGOFBAILOLK && loopStaggeredGridViewItem4.BJHMKIKDFBG != num2))
			{
				FJMOMGDEIOC();
			}
		}
		else if (GMFDAIKCFOA == NALAEBGNPGP.LeftToRight)
		{
			LoopStaggeredGridViewItem loopStaggeredGridViewItem5 = FEDBDKKLNEB.get_Item(0);
			LoopStaggeredGridViewItem loopStaggeredGridViewItem6 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			if (loopStaggeredGridViewItem5.KPIDKKGGJCB < 0f || (loopStaggeredGridViewItem5.NDPKDCOAHLF == CEDMOGEEJBE && loopStaggeredGridViewItem5.KPIDKKGGJCB != 0f))
			{
				FJMOMGDEIOC();
				return;
			}
			float num3 = CNFKCLJHEPF();
			if (loopStaggeredGridViewItem6.AFNNAFMKBIB > num3 || (loopStaggeredGridViewItem6.NDPKDCOAHLF == JGOFBAILOLK && loopStaggeredGridViewItem6.AFNNAFMKBIB != num3))
			{
				FJMOMGDEIOC();
			}
		}
		else
		{
			if (GMFDAIKCFOA != NALAEBGNPGP.RightToLeft)
			{
				return;
			}
			LoopStaggeredGridViewItem loopStaggeredGridViewItem7 = FEDBDKKLNEB.get_Item(0);
			LoopStaggeredGridViewItem loopStaggeredGridViewItem8 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			if (loopStaggeredGridViewItem7.AFNNAFMKBIB > 0f || (loopStaggeredGridViewItem7.NDPKDCOAHLF == CEDMOGEEJBE && loopStaggeredGridViewItem7.AFNNAFMKBIB != 0f))
			{
				FJMOMGDEIOC();
				return;
			}
			float num4 = CNFKCLJHEPF();
			if (0f - loopStaggeredGridViewItem8.KPIDKKGGJCB > num4 || (loopStaggeredGridViewItem8.NDPKDCOAHLF == JGOFBAILOLK && 0f - loopStaggeredGridViewItem8.KPIDKKGGJCB != num4))
			{
				FJMOMGDEIOC();
			}
		}
	}

	public float IMMBKAMAKCP()
	{
		if (FEDBDKKLNEB.Count == 0)
		{
			return 0f;
		}
		LoopStaggeredGridViewItem loopStaggeredGridViewItem = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
		if (GMFDAIKCFOA == NALAEBGNPGP.TopToBottom)
		{
			return Mathf.Abs(loopStaggeredGridViewItem.BENPJIOPEPG);
		}
		if (GMFDAIKCFOA == NALAEBGNPGP.BottomToTop)
		{
			return Mathf.Abs(loopStaggeredGridViewItem.BJHMKIKDFBG);
		}
		if (GMFDAIKCFOA == NALAEBGNPGP.LeftToRight)
		{
			return Mathf.Abs(loopStaggeredGridViewItem.AFNNAFMKBIB);
		}
		if (GMFDAIKCFOA == NALAEBGNPGP.RightToLeft)
		{
			return Mathf.Abs(loopStaggeredGridViewItem.KPIDKKGGJCB);
		}
		return 0f;
	}

	public bool HPLICMDONGN(float HPLFPIBDGEJ, float AEKOKAKICFP, float FIDAPDIDAFJ, float HGHFINKPALJ)
	{
		if (FIIOGKEDHEO)
		{
			return OIBBFIJCLPO(HPLFPIBDGEJ, AEKOKAKICFP, FIDAPDIDAFJ, HGHFINKPALJ);
		}
		return BOJDFLKPDOP(HPLFPIBDGEJ, AEKOKAKICFP, FIDAPDIDAFJ, HGHFINKPALJ);
	}

	public bool BOJDFLKPDOP(float HPLFPIBDGEJ, float AEKOKAKICFP, float FIDAPDIDAFJ, float HGHFINKPALJ)
	{
		if (GBIIJKFIOHC == 0)
		{
			if (FEDBDKKLNEB.Count > 0)
			{
				ODEAKJIFMIA();
			}
			return false;
		}
		if (GMFDAIKCFOA == NALAEBGNPGP.LeftToRight)
		{
			if (FEDBDKKLNEB.Count == 0)
			{
				float num = JMOAHPELGOO.anchoredPosition3D.x;
				if (num > 0f)
				{
					num = 0f;
				}
				int JFDBEBMJNEE = 0;
				float IHOCPHIEBCH = 0f - num;
				if (MEKFCINANBA && !IJBNEACBHBA(0f - num, ref JFDBEBMJNEE, ref IHOCPHIEBCH))
				{
					return false;
				}
				LoopStaggeredGridViewItem loopStaggeredGridViewItem = ALGGNHKPCMF(JFDBEBMJNEE);
				if (loopStaggeredGridViewItem == null)
				{
					return false;
				}
				if (MEKFCINANBA)
				{
					EADEJGFFEEP(JFDBEBMJNEE, loopStaggeredGridViewItem.HEBBAPGFALO.rect.width, loopStaggeredGridViewItem.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopStaggeredGridViewItem);
				loopStaggeredGridViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(IHOCPHIEBCH, loopStaggeredGridViewItem.EGBHPIOMCFM, 0f);
				return true;
			}
			LoopStaggeredGridViewItem loopStaggeredGridViewItem2 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopStaggeredGridViewItem2.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			if (PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]).x - ANAEGKMCJFC[2].x < HGHFINKPALJ)
			{
				if (loopStaggeredGridViewItem2.NDPKDCOAHLF > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopStaggeredGridViewItem2.NDPKDCOAHLF;
					DDHFENJKMEM = true;
				}
				int num2 = loopStaggeredGridViewItem2.NDPKDCOAHLF + 1;
				if (num2 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopStaggeredGridViewItem loopStaggeredGridViewItem3 = ALGGNHKPCMF(num2);
					if (!(loopStaggeredGridViewItem3 == null))
					{
						if (MEKFCINANBA)
						{
							EADEJGFFEEP(num2, loopStaggeredGridViewItem3.HEBBAPGFALO.rect.width, loopStaggeredGridViewItem3.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Add(loopStaggeredGridViewItem3);
						float x = loopStaggeredGridViewItem2.HEBBAPGFALO.anchoredPosition3D.x + loopStaggeredGridViewItem2.HEBBAPGFALO.rect.width + loopStaggeredGridViewItem2.HHNFJCNFFPH;
						loopStaggeredGridViewItem3.HEBBAPGFALO.anchoredPosition3D = new Vector3(x, loopStaggeredGridViewItem3.EGBHPIOMCFM, 0f);
						FDHFCAKNNID();
						if (num2 > JGOFBAILOLK)
						{
							JGOFBAILOLK = num2;
						}
						return true;
					}
					JGOFBAILOLK = loopStaggeredGridViewItem2.NDPKDCOAHLF;
					DDHFENJKMEM = false;
					FDHFCAKNNID();
				}
			}
		}
		else
		{
			if (FEDBDKKLNEB.Count == 0)
			{
				float num3 = JMOAHPELGOO.anchoredPosition3D.x;
				if (num3 < 0f)
				{
					num3 = 0f;
				}
				int JFDBEBMJNEE2 = 0;
				float IHOCPHIEBCH2 = 0f - num3;
				if (MEKFCINANBA)
				{
					if (!IJBNEACBHBA(num3, ref JFDBEBMJNEE2, ref IHOCPHIEBCH2))
					{
						return false;
					}
					IHOCPHIEBCH2 = 0f - IHOCPHIEBCH2;
				}
				LoopStaggeredGridViewItem loopStaggeredGridViewItem4 = ALGGNHKPCMF(JFDBEBMJNEE2);
				if (loopStaggeredGridViewItem4 == null)
				{
					return false;
				}
				if (MEKFCINANBA)
				{
					EADEJGFFEEP(JFDBEBMJNEE2, loopStaggeredGridViewItem4.HEBBAPGFALO.rect.width, loopStaggeredGridViewItem4.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopStaggeredGridViewItem4);
				loopStaggeredGridViewItem4.HEBBAPGFALO.anchoredPosition3D = new Vector3(IHOCPHIEBCH2, loopStaggeredGridViewItem4.EGBHPIOMCFM, 0f);
				return true;
			}
			LoopStaggeredGridViewItem loopStaggeredGridViewItem5 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopStaggeredGridViewItem5.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			if (ANAEGKMCJFC[1].x - vector.x < HGHFINKPALJ)
			{
				if (loopStaggeredGridViewItem5.NDPKDCOAHLF > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopStaggeredGridViewItem5.NDPKDCOAHLF;
					DDHFENJKMEM = true;
				}
				int num4 = loopStaggeredGridViewItem5.NDPKDCOAHLF + 1;
				if (num4 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopStaggeredGridViewItem loopStaggeredGridViewItem6 = ALGGNHKPCMF(num4);
					if (!(loopStaggeredGridViewItem6 == null))
					{
						if (MEKFCINANBA)
						{
							EADEJGFFEEP(num4, loopStaggeredGridViewItem6.HEBBAPGFALO.rect.width, loopStaggeredGridViewItem6.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Add(loopStaggeredGridViewItem6);
						float x2 = loopStaggeredGridViewItem5.HEBBAPGFALO.anchoredPosition3D.x - loopStaggeredGridViewItem5.HEBBAPGFALO.rect.width - loopStaggeredGridViewItem5.HHNFJCNFFPH;
						loopStaggeredGridViewItem6.HEBBAPGFALO.anchoredPosition3D = new Vector3(x2, loopStaggeredGridViewItem6.EGBHPIOMCFM, 0f);
						FDHFCAKNNID();
						if (num4 > JGOFBAILOLK)
						{
							JGOFBAILOLK = num4;
						}
						return true;
					}
					JGOFBAILOLK = loopStaggeredGridViewItem5.NDPKDCOAHLF;
					DDHFENJKMEM = false;
					FDHFCAKNNID();
				}
			}
		}
		return false;
	}

	public float CNFKCLJHEPF()
	{
		float num = ((JGKKDBNEEHE.PJJOPANPFEF > 0f) ? (JGKKDBNEEHE.PJJOPANPFEF - KOMMGFHNGGN) : 0f);
		if (num < 0f)
		{
			num = 0f;
		}
		return num;
	}

	private void EADEJGFFEEP(int FBLOLLOFEGM, float CLNJDMBKPON, float LIAJHOKAFPH)
	{
		JGKKDBNEEHE.EADEJGFFEEP(FBLOLLOFEGM, CLNJDMBKPON + LIAJHOKAFPH);
		if (FBLOLLOFEGM >= DHIFFMOKCFL)
		{
			DHIFFMOKCFL = FBLOLLOFEGM;
			KOMMGFHNGGN = LIAJHOKAFPH;
		}
	}

	public bool PKIPKNOABEB(float HPLFPIBDGEJ, float AEKOKAKICFP, float FIDAPDIDAFJ, float HGHFINKPALJ)
	{
		if (GBIIJKFIOHC == 0)
		{
			if (FEDBDKKLNEB.Count > 0)
			{
				ODEAKJIFMIA();
			}
			return false;
		}
		if (GMFDAIKCFOA == NALAEBGNPGP.TopToBottom)
		{
			if (FEDBDKKLNEB.Count == 0)
			{
				float num = JMOAHPELGOO.anchoredPosition3D.y;
				if (num < 0f)
				{
					num = 0f;
				}
				int JFDBEBMJNEE = 0;
				float IHOCPHIEBCH = 0f - num;
				if (MEKFCINANBA)
				{
					if (!IJBNEACBHBA(num, ref JFDBEBMJNEE, ref IHOCPHIEBCH))
					{
						return false;
					}
					IHOCPHIEBCH = 0f - IHOCPHIEBCH;
				}
				LoopStaggeredGridViewItem loopStaggeredGridViewItem = ALGGNHKPCMF(JFDBEBMJNEE);
				if (loopStaggeredGridViewItem == null)
				{
					return false;
				}
				if (MEKFCINANBA)
				{
					EADEJGFFEEP(JFDBEBMJNEE, loopStaggeredGridViewItem.HEBBAPGFALO.rect.height, loopStaggeredGridViewItem.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopStaggeredGridViewItem);
				loopStaggeredGridViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopStaggeredGridViewItem.EGBHPIOMCFM, IHOCPHIEBCH, 0f);
				return true;
			}
			LoopStaggeredGridViewItem loopStaggeredGridViewItem2 = FEDBDKKLNEB.get_Item(0);
			loopStaggeredGridViewItem2.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector2 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]);
			if (!OCIOEKODNBC && loopStaggeredGridViewItem2.KNMOPPAGIHK != ILNAIKDPAIJ && vector2.y - ANAEGKMCJFC[1].y > HPLFPIBDGEJ)
			{
				FEDBDKKLNEB.RemoveAt(0);
				MPMEMMPGJID(loopStaggeredGridViewItem2);
				if (!MEKFCINANBA)
				{
					FDHFCAKNNID();
				}
				return true;
			}
			LoopStaggeredGridViewItem loopStaggeredGridViewItem3 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopStaggeredGridViewItem3.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector3 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector4 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]);
			if (!OCIOEKODNBC && loopStaggeredGridViewItem3.KNMOPPAGIHK != ILNAIKDPAIJ && ANAEGKMCJFC[0].y - vector3.y > AEKOKAKICFP)
			{
				FEDBDKKLNEB.RemoveAt(FEDBDKKLNEB.Count - 1);
				MPMEMMPGJID(loopStaggeredGridViewItem3);
				if (!MEKFCINANBA)
				{
					FDHFCAKNNID();
				}
				return true;
			}
			if (vector.y - ANAEGKMCJFC[1].y < FIDAPDIDAFJ)
			{
				if (loopStaggeredGridViewItem2.NDPKDCOAHLF < CEDMOGEEJBE)
				{
					CEDMOGEEJBE = loopStaggeredGridViewItem2.NDPKDCOAHLF;
					KAMDAHDNENM = true;
				}
				int num2 = loopStaggeredGridViewItem2.NDPKDCOAHLF - 1;
				if (num2 >= CEDMOGEEJBE || KAMDAHDNENM)
				{
					LoopStaggeredGridViewItem loopStaggeredGridViewItem4 = ALGGNHKPCMF(num2);
					if (!(loopStaggeredGridViewItem4 == null))
					{
						if (MEKFCINANBA)
						{
							EADEJGFFEEP(num2, loopStaggeredGridViewItem4.HEBBAPGFALO.rect.height, loopStaggeredGridViewItem4.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Insert(0, loopStaggeredGridViewItem4);
						float y = loopStaggeredGridViewItem2.HEBBAPGFALO.anchoredPosition3D.y + loopStaggeredGridViewItem4.HEBBAPGFALO.rect.height + loopStaggeredGridViewItem4.HHNFJCNFFPH;
						loopStaggeredGridViewItem4.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopStaggeredGridViewItem4.EGBHPIOMCFM, y, 0f);
						FDHFCAKNNID();
						if (num2 < CEDMOGEEJBE)
						{
							CEDMOGEEJBE = num2;
						}
						return true;
					}
					CEDMOGEEJBE = loopStaggeredGridViewItem2.NDPKDCOAHLF;
					KAMDAHDNENM = false;
				}
			}
			if (ANAEGKMCJFC[0].y - vector4.y < HGHFINKPALJ)
			{
				if (loopStaggeredGridViewItem3.NDPKDCOAHLF > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopStaggeredGridViewItem3.NDPKDCOAHLF;
					DDHFENJKMEM = true;
				}
				int num3 = loopStaggeredGridViewItem3.NDPKDCOAHLF + 1;
				if (num3 >= OJEHJKOBDLK.Count)
				{
					return false;
				}
				if (num3 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopStaggeredGridViewItem loopStaggeredGridViewItem5 = ALGGNHKPCMF(num3);
					if (loopStaggeredGridViewItem5 == null)
					{
						JGOFBAILOLK = loopStaggeredGridViewItem3.NDPKDCOAHLF;
						DDHFENJKMEM = false;
						FDHFCAKNNID();
						return false;
					}
					if (MEKFCINANBA)
					{
						EADEJGFFEEP(num3, loopStaggeredGridViewItem5.HEBBAPGFALO.rect.height, loopStaggeredGridViewItem5.HHNFJCNFFPH);
					}
					FEDBDKKLNEB.Add(loopStaggeredGridViewItem5);
					float y2 = loopStaggeredGridViewItem3.HEBBAPGFALO.anchoredPosition3D.y - loopStaggeredGridViewItem3.HEBBAPGFALO.rect.height - loopStaggeredGridViewItem3.HHNFJCNFFPH;
					loopStaggeredGridViewItem5.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopStaggeredGridViewItem5.EGBHPIOMCFM, y2, 0f);
					FDHFCAKNNID();
					if (num3 > JGOFBAILOLK)
					{
						JGOFBAILOLK = num3;
					}
					return true;
				}
			}
		}
		else
		{
			if (FEDBDKKLNEB.Count == 0)
			{
				float num4 = JMOAHPELGOO.anchoredPosition3D.y;
				if (num4 > 0f)
				{
					num4 = 0f;
				}
				int JFDBEBMJNEE2 = 0;
				float IHOCPHIEBCH2 = 0f - num4;
				if (MEKFCINANBA && !IJBNEACBHBA(0f - num4, ref JFDBEBMJNEE2, ref IHOCPHIEBCH2))
				{
					return false;
				}
				LoopStaggeredGridViewItem loopStaggeredGridViewItem6 = ALGGNHKPCMF(JFDBEBMJNEE2);
				if (loopStaggeredGridViewItem6 == null)
				{
					return false;
				}
				if (MEKFCINANBA)
				{
					EADEJGFFEEP(JFDBEBMJNEE2, loopStaggeredGridViewItem6.HEBBAPGFALO.rect.height, loopStaggeredGridViewItem6.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopStaggeredGridViewItem6);
				loopStaggeredGridViewItem6.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopStaggeredGridViewItem6.EGBHPIOMCFM, IHOCPHIEBCH2, 0f);
				return true;
			}
			LoopStaggeredGridViewItem loopStaggeredGridViewItem7 = FEDBDKKLNEB.get_Item(0);
			loopStaggeredGridViewItem7.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector5 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector6 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]);
			if (!OCIOEKODNBC && loopStaggeredGridViewItem7.KNMOPPAGIHK != ILNAIKDPAIJ && ANAEGKMCJFC[0].y - vector5.y > HPLFPIBDGEJ)
			{
				FEDBDKKLNEB.RemoveAt(0);
				MPMEMMPGJID(loopStaggeredGridViewItem7);
				if (!MEKFCINANBA)
				{
					FDHFCAKNNID();
				}
				return true;
			}
			LoopStaggeredGridViewItem loopStaggeredGridViewItem8 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopStaggeredGridViewItem8.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector7 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector8 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]);
			if (!OCIOEKODNBC && loopStaggeredGridViewItem8.KNMOPPAGIHK != ILNAIKDPAIJ && vector8.y - ANAEGKMCJFC[1].y > AEKOKAKICFP)
			{
				FEDBDKKLNEB.RemoveAt(FEDBDKKLNEB.Count - 1);
				MPMEMMPGJID(loopStaggeredGridViewItem8);
				if (!MEKFCINANBA)
				{
					FDHFCAKNNID();
				}
				return true;
			}
			if (ANAEGKMCJFC[0].y - vector6.y < FIDAPDIDAFJ)
			{
				if (loopStaggeredGridViewItem7.NDPKDCOAHLF < CEDMOGEEJBE)
				{
					CEDMOGEEJBE = loopStaggeredGridViewItem7.NDPKDCOAHLF;
					KAMDAHDNENM = true;
				}
				int num5 = loopStaggeredGridViewItem7.NDPKDCOAHLF - 1;
				if (num5 >= CEDMOGEEJBE || KAMDAHDNENM)
				{
					LoopStaggeredGridViewItem loopStaggeredGridViewItem9 = ALGGNHKPCMF(num5);
					if (!(loopStaggeredGridViewItem9 == null))
					{
						if (MEKFCINANBA)
						{
							EADEJGFFEEP(num5, loopStaggeredGridViewItem9.HEBBAPGFALO.rect.height, loopStaggeredGridViewItem9.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Insert(0, loopStaggeredGridViewItem9);
						float y3 = loopStaggeredGridViewItem7.HEBBAPGFALO.anchoredPosition3D.y - loopStaggeredGridViewItem9.HEBBAPGFALO.rect.height - loopStaggeredGridViewItem9.HHNFJCNFFPH;
						loopStaggeredGridViewItem9.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopStaggeredGridViewItem9.EGBHPIOMCFM, y3, 0f);
						FDHFCAKNNID();
						if (num5 < CEDMOGEEJBE)
						{
							CEDMOGEEJBE = num5;
						}
						return true;
					}
					CEDMOGEEJBE = loopStaggeredGridViewItem7.NDPKDCOAHLF;
					KAMDAHDNENM = false;
				}
			}
			if (vector7.y - ANAEGKMCJFC[1].y < HGHFINKPALJ)
			{
				if (loopStaggeredGridViewItem8.NDPKDCOAHLF > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopStaggeredGridViewItem8.NDPKDCOAHLF;
					DDHFENJKMEM = true;
				}
				int num6 = loopStaggeredGridViewItem8.NDPKDCOAHLF + 1;
				if (num6 >= OJEHJKOBDLK.Count)
				{
					return false;
				}
				if (num6 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopStaggeredGridViewItem loopStaggeredGridViewItem10 = ALGGNHKPCMF(num6);
					if (loopStaggeredGridViewItem10 == null)
					{
						JGOFBAILOLK = loopStaggeredGridViewItem8.NDPKDCOAHLF;
						DDHFENJKMEM = false;
						FDHFCAKNNID();
						return false;
					}
					if (MEKFCINANBA)
					{
						EADEJGFFEEP(num6, loopStaggeredGridViewItem10.HEBBAPGFALO.rect.height, loopStaggeredGridViewItem10.HHNFJCNFFPH);
					}
					FEDBDKKLNEB.Add(loopStaggeredGridViewItem10);
					float y4 = loopStaggeredGridViewItem8.HEBBAPGFALO.anchoredPosition3D.y + loopStaggeredGridViewItem8.HEBBAPGFALO.rect.height + loopStaggeredGridViewItem8.HHNFJCNFFPH;
					loopStaggeredGridViewItem10.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopStaggeredGridViewItem10.EGBHPIOMCFM, y4, 0f);
					FDHFCAKNNID();
					if (num6 > JGOFBAILOLK)
					{
						JGOFBAILOLK = num6;
					}
					return true;
				}
			}
		}
		return false;
	}

	public void HONPNAIJHAA(int GKJFAEFFFGH)
	{
		int count = FEDBDKKLNEB.Count;
		if (count == 0 || GKJFAEFFFGH < FEDBDKKLNEB.get_Item(0).NDPKDCOAHLF || GKJFAEFFFGH > FEDBDKKLNEB.get_Item(count - 1).NDPKDCOAHLF)
		{
			return;
		}
		int num = FEDBDKKLNEB.get_Item(0).NDPKDCOAHLF;
		int index = GKJFAEFFFGH - num;
		LoopStaggeredGridViewItem loopStaggeredGridViewItem = FEDBDKKLNEB.get_Item(index);
		Vector3 anchoredPosition3D = loopStaggeredGridViewItem.HEBBAPGFALO.anchoredPosition3D;
		MPMEMMPGJID(loopStaggeredGridViewItem);
		LoopStaggeredGridViewItem loopStaggeredGridViewItem2 = ALGGNHKPCMF(GKJFAEFFFGH);
		if (loopStaggeredGridViewItem2 == null)
		{
			JEJIDJGKGKO(num);
			return;
		}
		FEDBDKKLNEB.set_Item(index, loopStaggeredGridViewItem2);
		if (FIIOGKEDHEO)
		{
			anchoredPosition3D.x = loopStaggeredGridViewItem2.EGBHPIOMCFM;
		}
		else
		{
			anchoredPosition3D.y = loopStaggeredGridViewItem2.EGBHPIOMCFM;
		}
		loopStaggeredGridViewItem2.HEBBAPGFALO.anchoredPosition3D = anchoredPosition3D;
		BCHFPAIGGDC(GKJFAEFFFGH);
		LMGJJOJDDCJ();
	}

	public void LMGJJOJDDCJ()
	{
		BDKKCEANCEG.LMGJJOJDDCJ();
	}

	public bool OIBBFIJCLPO(float HPLFPIBDGEJ, float AEKOKAKICFP, float FIDAPDIDAFJ, float HGHFINKPALJ)
	{
		if (GBIIJKFIOHC == 0)
		{
			if (FEDBDKKLNEB.Count > 0)
			{
				ODEAKJIFMIA();
			}
			return false;
		}
		if (GMFDAIKCFOA == NALAEBGNPGP.TopToBottom)
		{
			if (FEDBDKKLNEB.Count == 0)
			{
				float num = JMOAHPELGOO.anchoredPosition3D.y;
				if (num < 0f)
				{
					num = 0f;
				}
				int JFDBEBMJNEE = 0;
				float IHOCPHIEBCH = 0f - num;
				if (MEKFCINANBA)
				{
					if (!IJBNEACBHBA(num, ref JFDBEBMJNEE, ref IHOCPHIEBCH))
					{
						return false;
					}
					IHOCPHIEBCH = 0f - IHOCPHIEBCH;
				}
				LoopStaggeredGridViewItem loopStaggeredGridViewItem = ALGGNHKPCMF(JFDBEBMJNEE);
				if (loopStaggeredGridViewItem == null)
				{
					return false;
				}
				if (MEKFCINANBA)
				{
					EADEJGFFEEP(JFDBEBMJNEE, loopStaggeredGridViewItem.HEBBAPGFALO.rect.height, loopStaggeredGridViewItem.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopStaggeredGridViewItem);
				loopStaggeredGridViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopStaggeredGridViewItem.EGBHPIOMCFM, IHOCPHIEBCH, 0f);
				return true;
			}
			LoopStaggeredGridViewItem loopStaggeredGridViewItem2 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopStaggeredGridViewItem2.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[0]);
			if (ANAEGKMCJFC[0].y - vector.y < HGHFINKPALJ)
			{
				if (loopStaggeredGridViewItem2.NDPKDCOAHLF > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopStaggeredGridViewItem2.NDPKDCOAHLF;
					DDHFENJKMEM = true;
				}
				int num2 = loopStaggeredGridViewItem2.NDPKDCOAHLF + 1;
				if (num2 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopStaggeredGridViewItem loopStaggeredGridViewItem3 = ALGGNHKPCMF(num2);
					if (loopStaggeredGridViewItem3 == null)
					{
						JGOFBAILOLK = loopStaggeredGridViewItem2.NDPKDCOAHLF;
						DDHFENJKMEM = false;
						FDHFCAKNNID();
						return false;
					}
					if (MEKFCINANBA)
					{
						EADEJGFFEEP(num2, loopStaggeredGridViewItem3.HEBBAPGFALO.rect.height, loopStaggeredGridViewItem3.HHNFJCNFFPH);
					}
					FEDBDKKLNEB.Add(loopStaggeredGridViewItem3);
					float y = loopStaggeredGridViewItem2.HEBBAPGFALO.anchoredPosition3D.y - loopStaggeredGridViewItem2.HEBBAPGFALO.rect.height - loopStaggeredGridViewItem2.HHNFJCNFFPH;
					loopStaggeredGridViewItem3.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopStaggeredGridViewItem3.EGBHPIOMCFM, y, 0f);
					FDHFCAKNNID();
					if (num2 > JGOFBAILOLK)
					{
						JGOFBAILOLK = num2;
					}
					return true;
				}
			}
		}
		else
		{
			if (FEDBDKKLNEB.Count == 0)
			{
				float num3 = JMOAHPELGOO.anchoredPosition3D.y;
				if (num3 > 0f)
				{
					num3 = 0f;
				}
				int JFDBEBMJNEE2 = 0;
				float IHOCPHIEBCH2 = 0f - num3;
				if (MEKFCINANBA && !IJBNEACBHBA(0f - num3, ref JFDBEBMJNEE2, ref IHOCPHIEBCH2))
				{
					return false;
				}
				LoopStaggeredGridViewItem loopStaggeredGridViewItem4 = ALGGNHKPCMF(JFDBEBMJNEE2);
				if (loopStaggeredGridViewItem4 == null)
				{
					return false;
				}
				if (MEKFCINANBA)
				{
					EADEJGFFEEP(JFDBEBMJNEE2, loopStaggeredGridViewItem4.HEBBAPGFALO.rect.height, loopStaggeredGridViewItem4.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopStaggeredGridViewItem4);
				loopStaggeredGridViewItem4.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopStaggeredGridViewItem4.EGBHPIOMCFM, IHOCPHIEBCH2, 0f);
				return true;
			}
			LoopStaggeredGridViewItem loopStaggeredGridViewItem5 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopStaggeredGridViewItem5.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			if (PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]).y - ANAEGKMCJFC[1].y < HGHFINKPALJ)
			{
				if (loopStaggeredGridViewItem5.NDPKDCOAHLF > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopStaggeredGridViewItem5.NDPKDCOAHLF;
					DDHFENJKMEM = true;
				}
				int num4 = loopStaggeredGridViewItem5.NDPKDCOAHLF + 1;
				if (num4 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopStaggeredGridViewItem loopStaggeredGridViewItem6 = ALGGNHKPCMF(num4);
					if (loopStaggeredGridViewItem6 == null)
					{
						JGOFBAILOLK = loopStaggeredGridViewItem5.NDPKDCOAHLF;
						DDHFENJKMEM = false;
						FDHFCAKNNID();
						return false;
					}
					if (MEKFCINANBA)
					{
						EADEJGFFEEP(num4, loopStaggeredGridViewItem6.HEBBAPGFALO.rect.height, loopStaggeredGridViewItem6.HHNFJCNFFPH);
					}
					FEDBDKKLNEB.Add(loopStaggeredGridViewItem6);
					float y2 = loopStaggeredGridViewItem5.HEBBAPGFALO.anchoredPosition3D.y + loopStaggeredGridViewItem5.HEBBAPGFALO.rect.height + loopStaggeredGridViewItem5.HHNFJCNFFPH;
					loopStaggeredGridViewItem6.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopStaggeredGridViewItem6.EGBHPIOMCFM, y2, 0f);
					FDHFCAKNNID();
					if (num4 > JGOFBAILOLK)
					{
						JGOFBAILOLK = num4;
					}
					return true;
				}
			}
		}
		return false;
	}

	public void JEJIDJGKGKO(int JANJGCJPDEE)
	{
		int count = FEDBDKKLNEB.Count;
		if (count == 0)
		{
			return;
		}
		Vector3 anchoredPosition3D = FEDBDKKLNEB.get_Item(0).HEBBAPGFALO.anchoredPosition3D;
		ODEAKJIFMIA();
		for (int i = 0; i < count; i++)
		{
			int num = JANJGCJPDEE + i;
			LoopStaggeredGridViewItem loopStaggeredGridViewItem = ALGGNHKPCMF(num);
			if (loopStaggeredGridViewItem == null)
			{
				break;
			}
			if (FIIOGKEDHEO)
			{
				anchoredPosition3D.x = loopStaggeredGridViewItem.EGBHPIOMCFM;
			}
			else
			{
				anchoredPosition3D.y = loopStaggeredGridViewItem.EGBHPIOMCFM;
			}
			loopStaggeredGridViewItem.HEBBAPGFALO.anchoredPosition3D = anchoredPosition3D;
			if (MEKFCINANBA)
			{
				if (FIIOGKEDHEO)
				{
					EADEJGFFEEP(num, loopStaggeredGridViewItem.HEBBAPGFALO.rect.height, loopStaggeredGridViewItem.HHNFJCNFFPH);
				}
				else
				{
					EADEJGFFEEP(num, loopStaggeredGridViewItem.HEBBAPGFALO.rect.width, loopStaggeredGridViewItem.HHNFJCNFFPH);
				}
			}
			FEDBDKKLNEB.Add(loopStaggeredGridViewItem);
		}
		FJMOMGDEIOC();
		LMGJJOJDDCJ();
	}

	public Vector3 HKHKMNFAEMB(LoopStaggeredGridViewItem OIAPNLFMIFI, OCGHMIKPMEO JJBBPAKODEP = OCGHMIKPMEO.LeftBottom)
	{
		OIAPNLFMIFI.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
		return PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[(int)JJBBPAKODEP]);
	}

	private bool IJBNEACBHBA(float HIBJHKBGELE, ref int JFDBEBMJNEE, ref float IHOCPHIEBCH)
	{
		return JGKKDBNEEHE.FBCGHHMHPKA(HIBJHKBGELE, ref JFDBEBMJNEE, ref IHOCPHIEBCH);
	}

	public void FHFAPLPACHG(int ODCLEJNOGJF)
	{
		if (ODCLEJNOGJF == GBIIJKFIOHC)
		{
			return;
		}
		int gBIIJKFIOHC = GBIIJKFIOHC;
		GBIIJKFIOHC = ODCLEJNOGJF;
		HCPCHDMLAKM(gBIIJKFIOHC);
		if (gBIIJKFIOHC < GBIIJKFIOHC)
		{
			JGKKDBNEEHE.MELFNIGCDHO(GBIIJKFIOHC);
		}
		else
		{
			JGKKDBNEEHE.MELFNIGCDHO(DOJOEBNCNBC);
			JGKKDBNEEHE.MELFNIGCDHO(GBIIJKFIOHC);
		}
		ODEAKJIFMIA();
		if (GBIIJKFIOHC == 0)
		{
			JGOFBAILOLK = 0;
			CEDMOGEEJBE = 0;
			DDHFENJKMEM = false;
			KAMDAHDNENM = false;
			OJEHJKOBDLK.Clear();
		}
		else
		{
			if (JGOFBAILOLK >= GBIIJKFIOHC)
			{
				JGOFBAILOLK = GBIIJKFIOHC - 1;
			}
			DDHFENJKMEM = true;
			KAMDAHDNENM = true;
		}
	}

	public int KNILEAONNCH(LoopStaggeredGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return -1;
		}
		int count = FEDBDKKLNEB.Count;
		if (count == 0)
		{
			return -1;
		}
		for (int i = 0; i < count; i++)
		{
			if (FEDBDKKLNEB.get_Item(i) == OIAPNLFMIFI)
			{
				return i;
			}
		}
		return -1;
	}

	public void MOIKDNDMMGK(float HPLFPIBDGEJ, float AEKOKAKICFP, float FIDAPDIDAFJ, float HGHFINKPALJ)
	{
		if (MEKFCINANBA)
		{
			JGKKDBNEEHE.Update(EMLKIPEMFDD: false);
		}
		ILNAIKDPAIJ = BDKKCEANCEG.NGPDFBFIFDL;
		bool flag = true;
		int num = 0;
		int num2 = 9999;
		while (flag)
		{
			num++;
			if (num >= num2)
			{
				Debug.LogError("UpdateListViewPart1 while loop " + num + " times! something is wrong!");
				break;
			}
			flag = ((!FIIOGKEDHEO) ? BLIEKCFBBNN(HPLFPIBDGEJ, AEKOKAKICFP, FIDAPDIDAFJ, HGHFINKPALJ) : PKIPKNOABEB(HPLFPIBDGEJ, AEKOKAKICFP, FIDAPDIDAFJ, HGHFINKPALJ));
		}
		OEPCJIHKCIA = JMOAHPELGOO.anchoredPosition3D;
	}

	private LoopStaggeredGridViewItem ALGGNHKPCMF(int GKJFAEFFFGH)
	{
		return BDKKCEANCEG.DNNHEBLEOPB(GAEAECLKKCF, GKJFAEFFFGH);
	}

	public bool BLIEKCFBBNN(float HPLFPIBDGEJ, float AEKOKAKICFP, float FIDAPDIDAFJ, float HGHFINKPALJ)
	{
		if (GBIIJKFIOHC == 0)
		{
			if (FEDBDKKLNEB.Count > 0)
			{
				ODEAKJIFMIA();
			}
			return false;
		}
		if (GMFDAIKCFOA == NALAEBGNPGP.LeftToRight)
		{
			if (FEDBDKKLNEB.Count == 0)
			{
				float num = JMOAHPELGOO.anchoredPosition3D.x;
				if (num > 0f)
				{
					num = 0f;
				}
				int JFDBEBMJNEE = 0;
				float IHOCPHIEBCH = 0f - num;
				if (MEKFCINANBA && !IJBNEACBHBA(0f - num, ref JFDBEBMJNEE, ref IHOCPHIEBCH))
				{
					return false;
				}
				LoopStaggeredGridViewItem loopStaggeredGridViewItem = ALGGNHKPCMF(JFDBEBMJNEE);
				if (loopStaggeredGridViewItem == null)
				{
					return false;
				}
				if (MEKFCINANBA)
				{
					EADEJGFFEEP(JFDBEBMJNEE, loopStaggeredGridViewItem.HEBBAPGFALO.rect.width, loopStaggeredGridViewItem.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopStaggeredGridViewItem);
				loopStaggeredGridViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(IHOCPHIEBCH, loopStaggeredGridViewItem.EGBHPIOMCFM, 0f);
				return true;
			}
			LoopStaggeredGridViewItem loopStaggeredGridViewItem2 = FEDBDKKLNEB.get_Item(0);
			loopStaggeredGridViewItem2.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector2 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]);
			if (!OCIOEKODNBC && loopStaggeredGridViewItem2.KNMOPPAGIHK != ILNAIKDPAIJ && ANAEGKMCJFC[1].x - vector2.x > HPLFPIBDGEJ)
			{
				FEDBDKKLNEB.RemoveAt(0);
				MPMEMMPGJID(loopStaggeredGridViewItem2);
				if (!MEKFCINANBA)
				{
					FDHFCAKNNID();
				}
				return true;
			}
			LoopStaggeredGridViewItem loopStaggeredGridViewItem3 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopStaggeredGridViewItem3.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector3 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector4 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]);
			if (!OCIOEKODNBC && loopStaggeredGridViewItem3.KNMOPPAGIHK != ILNAIKDPAIJ && vector3.x - ANAEGKMCJFC[2].x > AEKOKAKICFP)
			{
				FEDBDKKLNEB.RemoveAt(FEDBDKKLNEB.Count - 1);
				MPMEMMPGJID(loopStaggeredGridViewItem3);
				if (!MEKFCINANBA)
				{
					FDHFCAKNNID();
				}
				return true;
			}
			if (ANAEGKMCJFC[1].x - vector.x < FIDAPDIDAFJ)
			{
				if (loopStaggeredGridViewItem2.NDPKDCOAHLF < CEDMOGEEJBE)
				{
					CEDMOGEEJBE = loopStaggeredGridViewItem2.NDPKDCOAHLF;
					KAMDAHDNENM = true;
				}
				int num2 = loopStaggeredGridViewItem2.NDPKDCOAHLF - 1;
				if (num2 >= CEDMOGEEJBE || KAMDAHDNENM)
				{
					LoopStaggeredGridViewItem loopStaggeredGridViewItem4 = ALGGNHKPCMF(num2);
					if (!(loopStaggeredGridViewItem4 == null))
					{
						if (MEKFCINANBA)
						{
							EADEJGFFEEP(num2, loopStaggeredGridViewItem4.HEBBAPGFALO.rect.width, loopStaggeredGridViewItem4.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Insert(0, loopStaggeredGridViewItem4);
						float x = loopStaggeredGridViewItem2.HEBBAPGFALO.anchoredPosition3D.x - loopStaggeredGridViewItem4.HEBBAPGFALO.rect.width - loopStaggeredGridViewItem4.HHNFJCNFFPH;
						loopStaggeredGridViewItem4.HEBBAPGFALO.anchoredPosition3D = new Vector3(x, loopStaggeredGridViewItem4.EGBHPIOMCFM, 0f);
						FDHFCAKNNID();
						if (num2 < CEDMOGEEJBE)
						{
							CEDMOGEEJBE = num2;
						}
						return true;
					}
					CEDMOGEEJBE = loopStaggeredGridViewItem2.NDPKDCOAHLF;
					KAMDAHDNENM = false;
				}
			}
			if (vector4.x - ANAEGKMCJFC[2].x < HGHFINKPALJ)
			{
				if (loopStaggeredGridViewItem3.NDPKDCOAHLF > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopStaggeredGridViewItem3.NDPKDCOAHLF;
					DDHFENJKMEM = true;
				}
				int num3 = loopStaggeredGridViewItem3.NDPKDCOAHLF + 1;
				if (num3 >= OJEHJKOBDLK.Count)
				{
					return false;
				}
				if (num3 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopStaggeredGridViewItem loopStaggeredGridViewItem5 = ALGGNHKPCMF(num3);
					if (!(loopStaggeredGridViewItem5 == null))
					{
						if (MEKFCINANBA)
						{
							EADEJGFFEEP(num3, loopStaggeredGridViewItem5.HEBBAPGFALO.rect.width, loopStaggeredGridViewItem5.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Add(loopStaggeredGridViewItem5);
						float x2 = loopStaggeredGridViewItem3.HEBBAPGFALO.anchoredPosition3D.x + loopStaggeredGridViewItem3.HEBBAPGFALO.rect.width + loopStaggeredGridViewItem3.HHNFJCNFFPH;
						loopStaggeredGridViewItem5.HEBBAPGFALO.anchoredPosition3D = new Vector3(x2, loopStaggeredGridViewItem5.EGBHPIOMCFM, 0f);
						FDHFCAKNNID();
						if (num3 > JGOFBAILOLK)
						{
							JGOFBAILOLK = num3;
						}
						return true;
					}
					JGOFBAILOLK = loopStaggeredGridViewItem3.NDPKDCOAHLF;
					DDHFENJKMEM = false;
					FDHFCAKNNID();
				}
			}
		}
		else
		{
			if (FEDBDKKLNEB.Count == 0)
			{
				float num4 = JMOAHPELGOO.anchoredPosition3D.x;
				if (num4 < 0f)
				{
					num4 = 0f;
				}
				int JFDBEBMJNEE2 = 0;
				float IHOCPHIEBCH2 = 0f - num4;
				if (MEKFCINANBA)
				{
					if (!IJBNEACBHBA(num4, ref JFDBEBMJNEE2, ref IHOCPHIEBCH2))
					{
						return false;
					}
					IHOCPHIEBCH2 = 0f - IHOCPHIEBCH2;
				}
				LoopStaggeredGridViewItem loopStaggeredGridViewItem6 = ALGGNHKPCMF(JFDBEBMJNEE2);
				if (loopStaggeredGridViewItem6 == null)
				{
					return false;
				}
				if (MEKFCINANBA)
				{
					EADEJGFFEEP(JFDBEBMJNEE2, loopStaggeredGridViewItem6.HEBBAPGFALO.rect.width, loopStaggeredGridViewItem6.HHNFJCNFFPH);
				}
				FEDBDKKLNEB.Add(loopStaggeredGridViewItem6);
				loopStaggeredGridViewItem6.HEBBAPGFALO.anchoredPosition3D = new Vector3(IHOCPHIEBCH2, loopStaggeredGridViewItem6.EGBHPIOMCFM, 0f);
				return true;
			}
			LoopStaggeredGridViewItem loopStaggeredGridViewItem7 = FEDBDKKLNEB.get_Item(0);
			loopStaggeredGridViewItem7.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector5 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector6 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]);
			if (!OCIOEKODNBC && loopStaggeredGridViewItem7.KNMOPPAGIHK != ILNAIKDPAIJ && vector5.x - ANAEGKMCJFC[2].x > HPLFPIBDGEJ)
			{
				FEDBDKKLNEB.RemoveAt(0);
				MPMEMMPGJID(loopStaggeredGridViewItem7);
				if (!MEKFCINANBA)
				{
					FDHFCAKNNID();
				}
				return true;
			}
			LoopStaggeredGridViewItem loopStaggeredGridViewItem8 = FEDBDKKLNEB.get_Item(FEDBDKKLNEB.Count - 1);
			loopStaggeredGridViewItem8.HEBBAPGFALO.GetWorldCorners(GNFPNIBBHJK);
			Vector3 vector7 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[1]);
			Vector3 vector8 = PKMJLNHIDMJ.InverseTransformPoint(GNFPNIBBHJK[2]);
			if (!OCIOEKODNBC && loopStaggeredGridViewItem8.KNMOPPAGIHK != ILNAIKDPAIJ && ANAEGKMCJFC[1].x - vector8.x > AEKOKAKICFP)
			{
				FEDBDKKLNEB.RemoveAt(FEDBDKKLNEB.Count - 1);
				MPMEMMPGJID(loopStaggeredGridViewItem8);
				if (!MEKFCINANBA)
				{
					FDHFCAKNNID();
				}
				return true;
			}
			if (vector6.x - ANAEGKMCJFC[2].x < FIDAPDIDAFJ)
			{
				if (loopStaggeredGridViewItem7.NDPKDCOAHLF < CEDMOGEEJBE)
				{
					CEDMOGEEJBE = loopStaggeredGridViewItem7.NDPKDCOAHLF;
					KAMDAHDNENM = true;
				}
				int num5 = loopStaggeredGridViewItem7.NDPKDCOAHLF - 1;
				if (num5 >= CEDMOGEEJBE || KAMDAHDNENM)
				{
					LoopStaggeredGridViewItem loopStaggeredGridViewItem9 = ALGGNHKPCMF(num5);
					if (!(loopStaggeredGridViewItem9 == null))
					{
						if (MEKFCINANBA)
						{
							EADEJGFFEEP(num5, loopStaggeredGridViewItem9.HEBBAPGFALO.rect.width, loopStaggeredGridViewItem9.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Insert(0, loopStaggeredGridViewItem9);
						float x3 = loopStaggeredGridViewItem7.HEBBAPGFALO.anchoredPosition3D.x + loopStaggeredGridViewItem9.HEBBAPGFALO.rect.width + loopStaggeredGridViewItem9.HHNFJCNFFPH;
						loopStaggeredGridViewItem9.HEBBAPGFALO.anchoredPosition3D = new Vector3(x3, loopStaggeredGridViewItem9.EGBHPIOMCFM, 0f);
						FDHFCAKNNID();
						if (num5 < CEDMOGEEJBE)
						{
							CEDMOGEEJBE = num5;
						}
						return true;
					}
					CEDMOGEEJBE = loopStaggeredGridViewItem7.NDPKDCOAHLF;
					KAMDAHDNENM = false;
				}
			}
			if (ANAEGKMCJFC[1].x - vector7.x < HGHFINKPALJ)
			{
				if (loopStaggeredGridViewItem8.NDPKDCOAHLF > JGOFBAILOLK)
				{
					JGOFBAILOLK = loopStaggeredGridViewItem8.NDPKDCOAHLF;
					DDHFENJKMEM = true;
				}
				int num6 = loopStaggeredGridViewItem8.NDPKDCOAHLF + 1;
				if (num6 >= OJEHJKOBDLK.Count)
				{
					return false;
				}
				if (num6 <= JGOFBAILOLK || DDHFENJKMEM)
				{
					LoopStaggeredGridViewItem loopStaggeredGridViewItem10 = ALGGNHKPCMF(num6);
					if (!(loopStaggeredGridViewItem10 == null))
					{
						if (MEKFCINANBA)
						{
							EADEJGFFEEP(num6, loopStaggeredGridViewItem10.HEBBAPGFALO.rect.width, loopStaggeredGridViewItem10.HHNFJCNFFPH);
						}
						FEDBDKKLNEB.Add(loopStaggeredGridViewItem10);
						float x4 = loopStaggeredGridViewItem8.HEBBAPGFALO.anchoredPosition3D.x - loopStaggeredGridViewItem8.HEBBAPGFALO.rect.width - loopStaggeredGridViewItem8.HHNFJCNFFPH;
						loopStaggeredGridViewItem10.HEBBAPGFALO.anchoredPosition3D = new Vector3(x4, loopStaggeredGridViewItem10.EGBHPIOMCFM, 0f);
						FDHFCAKNNID();
						if (num6 > JGOFBAILOLK)
						{
							JGOFBAILOLK = num6;
						}
						return true;
					}
					JGOFBAILOLK = loopStaggeredGridViewItem8.NDPKDCOAHLF;
					DDHFENJKMEM = false;
					FDHFCAKNNID();
				}
			}
		}
		return false;
	}

	public void MCHBBCINPMJ(int JANJGCJPDEE, Vector3 HIBJHKBGELE)
	{
		ODEAKJIFMIA();
		LoopStaggeredGridViewItem loopStaggeredGridViewItem = ALGGNHKPCMF(JANJGCJPDEE);
		if (loopStaggeredGridViewItem == null)
		{
			return;
		}
		if (FIIOGKEDHEO)
		{
			HIBJHKBGELE.x = loopStaggeredGridViewItem.EGBHPIOMCFM;
		}
		else
		{
			HIBJHKBGELE.y = loopStaggeredGridViewItem.EGBHPIOMCFM;
		}
		loopStaggeredGridViewItem.HEBBAPGFALO.anchoredPosition3D = HIBJHKBGELE;
		if (MEKFCINANBA)
		{
			if (FIIOGKEDHEO)
			{
				EADEJGFFEEP(JANJGCJPDEE, loopStaggeredGridViewItem.HEBBAPGFALO.rect.height, loopStaggeredGridViewItem.HHNFJCNFFPH);
			}
			else
			{
				EADEJGFFEEP(JANJGCJPDEE, loopStaggeredGridViewItem.HEBBAPGFALO.rect.width, loopStaggeredGridViewItem.HHNFJCNFFPH);
			}
		}
		FEDBDKKLNEB.Add(loopStaggeredGridViewItem);
		FJMOMGDEIOC();
		BDKKCEANCEG.FKICHKDDCOK();
		LMGJJOJDDCJ();
	}

	public void ODEAKJIFMIA()
	{
		foreach (LoopStaggeredGridViewItem item in FEDBDKKLNEB)
		{
			MPMEMMPGJID(item);
		}
		FEDBDKKLNEB.Clear();
	}

	public void FJMOMGDEIOC()
	{
		int count = FEDBDKKLNEB.Count;
		if (count == 0)
		{
			return;
		}
		if (GMFDAIKCFOA == NALAEBGNPGP.TopToBottom)
		{
			float num = 0f;
			if (MEKFCINANBA)
			{
				num = 0f - OIBLGLBDHCL(FEDBDKKLNEB.get_Item(0).NDPKDCOAHLF);
			}
			float num2 = num;
			for (int i = 0; i < count; i++)
			{
				LoopStaggeredGridViewItem loopStaggeredGridViewItem = FEDBDKKLNEB.get_Item(i);
				loopStaggeredGridViewItem.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopStaggeredGridViewItem.EGBHPIOMCFM, num2, 0f);
				num2 = num2 - loopStaggeredGridViewItem.HEBBAPGFALO.rect.height - loopStaggeredGridViewItem.HHNFJCNFFPH;
			}
		}
		else if (GMFDAIKCFOA == NALAEBGNPGP.BottomToTop)
		{
			float num3 = 0f;
			if (MEKFCINANBA)
			{
				num3 = OIBLGLBDHCL(FEDBDKKLNEB.get_Item(0).NDPKDCOAHLF);
			}
			float num4 = num3;
			for (int j = 0; j < count; j++)
			{
				LoopStaggeredGridViewItem loopStaggeredGridViewItem2 = FEDBDKKLNEB.get_Item(j);
				loopStaggeredGridViewItem2.HEBBAPGFALO.anchoredPosition3D = new Vector3(loopStaggeredGridViewItem2.EGBHPIOMCFM, num4, 0f);
				num4 = num4 + loopStaggeredGridViewItem2.HEBBAPGFALO.rect.height + loopStaggeredGridViewItem2.HHNFJCNFFPH;
			}
		}
		else if (GMFDAIKCFOA == NALAEBGNPGP.LeftToRight)
		{
			float num5 = 0f;
			if (MEKFCINANBA)
			{
				num5 = OIBLGLBDHCL(FEDBDKKLNEB.get_Item(0).NDPKDCOAHLF);
			}
			float num6 = num5;
			for (int k = 0; k < count; k++)
			{
				LoopStaggeredGridViewItem loopStaggeredGridViewItem3 = FEDBDKKLNEB.get_Item(k);
				loopStaggeredGridViewItem3.HEBBAPGFALO.anchoredPosition3D = new Vector3(num6, loopStaggeredGridViewItem3.EGBHPIOMCFM, 0f);
				num6 = num6 + loopStaggeredGridViewItem3.HEBBAPGFALO.rect.width + loopStaggeredGridViewItem3.HHNFJCNFFPH;
			}
		}
		else if (GMFDAIKCFOA == NALAEBGNPGP.RightToLeft)
		{
			float num7 = 0f;
			if (MEKFCINANBA)
			{
				num7 = 0f - OIBLGLBDHCL(FEDBDKKLNEB.get_Item(0).NDPKDCOAHLF);
			}
			float num8 = num7;
			for (int l = 0; l < count; l++)
			{
				LoopStaggeredGridViewItem loopStaggeredGridViewItem4 = FEDBDKKLNEB.get_Item(l);
				loopStaggeredGridViewItem4.HEBBAPGFALO.anchoredPosition3D = new Vector3(num8, loopStaggeredGridViewItem4.EGBHPIOMCFM, 0f);
				num8 = num8 - loopStaggeredGridViewItem4.HEBBAPGFALO.rect.width - loopStaggeredGridViewItem4.HHNFJCNFFPH;
			}
		}
	}

	public void KLIHPBHEEFL()
	{
		if (FEDBDKKLNEB.Count != 0)
		{
			JEJIDJGKGKO(FEDBDKKLNEB.get_Item(0).NDPKDCOAHLF);
		}
	}

	public LoopStaggeredGridViewItem LEKCBCDJGKO(int GKJFAEFFFGH)
	{
		int count = FEDBDKKLNEB.Count;
		if (count == 0)
		{
			return null;
		}
		if (GKJFAEFFFGH < FEDBDKKLNEB.get_Item(0).NDPKDCOAHLF || GKJFAEFFFGH > FEDBDKKLNEB.get_Item(count - 1).NDPKDCOAHLF)
		{
			return null;
		}
		int index = GKJFAEFFFGH - FEDBDKKLNEB.get_Item(0).NDPKDCOAHLF;
		return FEDBDKKLNEB.get_Item(index);
	}

	public LoopStaggeredGridViewItem HLGHJGFADJB(int FBLOLLOFEGM)
	{
		int count = FEDBDKKLNEB.Count;
		if (count == 0)
		{
			return null;
		}
		if (FBLOLLOFEGM < FEDBDKKLNEB.get_Item(0).CKBCDPFIMLH || FBLOLLOFEGM > FEDBDKKLNEB.get_Item(count - 1).CKBCDPFIMLH)
		{
			return null;
		}
		for (int i = 0; i < count; i++)
		{
			LoopStaggeredGridViewItem loopStaggeredGridViewItem = FEDBDKKLNEB.get_Item(i);
			if (loopStaggeredGridViewItem.CKBCDPFIMLH == FBLOLLOFEGM)
			{
				return loopStaggeredGridViewItem;
			}
		}
		return null;
	}

	public void BCHFPAIGGDC(int GKJFAEFFFGH)
	{
		LoopStaggeredGridViewItem loopStaggeredGridViewItem = LEKCBCDJGKO(GKJFAEFFFGH);
		if (loopStaggeredGridViewItem == null)
		{
			return;
		}
		if (MEKFCINANBA)
		{
			if (FIIOGKEDHEO)
			{
				EADEJGFFEEP(GKJFAEFFFGH, loopStaggeredGridViewItem.HEBBAPGFALO.rect.height, loopStaggeredGridViewItem.HHNFJCNFFPH);
			}
			else
			{
				EADEJGFFEEP(GKJFAEFFFGH, loopStaggeredGridViewItem.HEBBAPGFALO.rect.width, loopStaggeredGridViewItem.HHNFJCNFFPH);
			}
		}
		FJMOMGDEIOC();
	}

	private void HCPCHDMLAKM(int PGJJOPHIKPO)
	{
		int count = OJEHJKOBDLK.Count;
		if (count == 0)
		{
			return;
		}
		if (GBIIJKFIOHC == 0)
		{
			OJEHJKOBDLK.Clear();
		}
		else
		{
			if (GBIIJKFIOHC >= PGJJOPHIKPO)
			{
				return;
			}
			int num = BDKKCEANCEG.OKNMDDOCCPI;
			if (OJEHJKOBDLK.get_Item(count - 1) < num)
			{
				return;
			}
			int num2 = 0;
			int num3 = count - 1;
			int num4 = 0;
			while (num2 <= num3)
			{
				int num5 = (num2 + num3) / 2;
				int num6 = OJEHJKOBDLK.get_Item(num5);
				if (num6 == num)
				{
					num4 = num5;
					break;
				}
				if (num6 >= num)
				{
					break;
				}
				num2 = num5 + 1;
				num4 = num2;
			}
			int num7 = 0;
			for (int i = num4; i < count; i++)
			{
				if (OJEHJKOBDLK.get_Item(i) >= num)
				{
					num7 = i;
					break;
				}
			}
			OJEHJKOBDLK.RemoveRange(num7, count - num7);
		}
	}

	public void LEGFODDCFFP()
	{
		PKMJLNHIDMJ.GetLocalCorners(ANAEGKMCJFC);
	}
}
