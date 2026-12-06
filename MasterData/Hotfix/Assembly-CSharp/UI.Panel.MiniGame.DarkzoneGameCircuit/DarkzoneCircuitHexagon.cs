using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

namespace UI.Panel.MiniGame.DarkzoneGameCircuit;

public class DarkzoneCircuitHexagon : MonoBehaviour
{
	private JDHHCELDMPG BLJNLCHAMNF;

	private int IBLDDINIOIP = 6;

	internal int MDLJCPCEJCM;

	internal int JNMGEKPDOCF;

	private int CBOJFJMLKAP;

	private float IEJOGHOKIIB;

	public GameObject obj;

	public GFButton mBtn_Root;

	public Animator mAnimator_Root;

	public RectTransform[] _lines;

	public RectTransform[] _lineLights;

	private Dictionary<int, bool> AKBGKCGJPNE;

	public Dictionary<int, int> _conIndex;

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	public int INIKDJNLHMI => CBOJFJMLKAP;

	public void GCOIBHGFMOC()
	{
		for (int i = 0; i < IBLDDINIOIP; i++)
		{
			_lines[i].gameObject.SetActive(value: false);
		}
		Object.Destroy(obj);
		Object.Destroy(this);
	}

	public void PMIBPHFKOAG(bool NMBFAHLNFFF)
	{
		mBtn_Root.enabled = NMBFAHLNFFF;
	}

	public void FPNPPHIPMGF(bool HAGLNLAFGNA)
	{
		obj.SetActive(HAGLNLAFGNA);
	}

	public void GNKIDKIGJPO()
	{
		int iNIKDJNLHMI = (INIKDJNLHMI >> 1) | (((INIKDJNLHMI & 1) != 0) ? 32 : 0);
		IGLJGLDECGI(iNIKDJNLHMI);
		IEJOGHOKIIB -= 60f;
		IEJOGHOKIIB = Mathf.Repeat(IEJOGHOKIIB, 360f);
		int num = 1;
		while ((num & 0x3F) != 0)
		{
			_conIndex.set_Item(num, (_conIndex.get_Item(num) + 1) % 6);
			num <<= 1;
		}
	}

	public void IGLJGLDECGI(int INIKDJNLHMI)
	{
		obj.name = string.Concat(INIKDJNLHMI);
		CBOJFJMLKAP = INIKDJNLHMI;
	}

	public void COLFBFCIBGD()
	{
		mAnimator_Root.SetInteger(GGKJCGLJEKO, 2);
	}

	private void ADIFAOJBCFC(bool PPPEJEMJBOC = false, float MKLGCENPBKL = 0f)
	{
		int num = INIKDJNLHMI;
		RectTransform component = obj.GetComponent<RectTransform>();
		Quaternion quaternion = Quaternion.Euler(0f, 0f, IEJOGHOKIIB);
		if (MKLGCENPBKL != 0f)
		{
			component.DOLocalRotateQuaternion(quaternion, MKLGCENPBKL).SetEase(Ease.Linear);
		}
		else
		{
			component.localRotation = quaternion;
		}
		if (!PPPEJEMJBOC)
		{
			return;
		}
		if (num != 0)
		{
			for (int i = 0; i < IBLDDINIOIP; i++)
			{
				bool active = (num & 1) != 0;
				_lines[i].gameObject.SetActive(active);
				num >>= 1;
			}
		}
		else
		{
			for (int j = 0; j < IBLDDINIOIP; j++)
			{
				_lines[j].gameObject.SetActive(value: false);
			}
		}
	}

	public void LDCPNAICDDJ(int NHENLLJEMLJ, int CDLPOJOIGNO, int EBFDANCALKL, JDHHCELDMPG JKKOMFAEGIJ)
	{
		BLJNLCHAMNF = JKKOMFAEGIJ;
		MDLJCPCEJCM = NHENLLJEMLJ;
		JNMGEKPDOCF = CDLPOJOIGNO;
		ScrollListChild component = GetComponent<ScrollListChild>();
		obj = component.GHHMGPGKEBD().gameObject;
		obj.name = string.Concat(EBFDANCALKL);
		IGLJGLDECGI(EBFDANCALKL);
		LuaBindingNew component2 = obj.GetComponent<LuaBindingNew>();
		mBtn_Root = component2.GMBACJEEACH<GFButton>("mBtn_Root");
		PMIBPHFKOAG(NMBFAHLNFFF: true);
		mAnimator_Root = component2.GMBACJEEACH<Animator>("mAnimator_Root");
		MHCKECCEIAH.DCCGIKDBLPO(mBtn_Root).onClick = LMJPEMCENCC;
		_lines = new RectTransform[IBLDDINIOIP];
		_lineLights = new RectTransform[IBLDDINIOIP];
		AKBGKCGJPNE = new Dictionary<int, bool>();
		for (int i = 0; i < IBLDDINIOIP; i++)
		{
			int num = i + 1;
			_lines[i] = component2.GMBACJEEACH<RectTransform>($"mTrans_ActiveLine{num}");
			_lineLights[i] = component2.GMBACJEEACH<RectTransform>($"mTrans_ImgLineLight{num}");
			AKBGKCGJPNE.Add(i, value: false);
		}
		_conIndex = new Dictionary<int, int>(BLJNLCHAMNF.DGBMJCMIKML);
	}

	public void LMJPEMCENCC(GameObject PJIBLJBPEAO)
	{
		BLJNLCHAMNF.NBIEBAPJDIG(this);
		BLJNLCHAMNF.PCIPAMNGDDM();
	}

	public void DNODLOGKAIC(bool DEFDKNHGHEM, int JFDBEBMJNEE)
	{
		if (DEFDKNHGHEM)
		{
			AKBGKCGJPNE.set_Item(JFDBEBMJNEE, true);
			_lineLights[JFDBEBMJNEE].gameObject.SetActive(value: true);
		}
		else
		{
			AKBGKCGJPNE.set_Item(JFDBEBMJNEE, false);
			_lineLights[JFDBEBMJNEE].gameObject.SetActive(value: false);
		}
		bool flag = AKBGKCGJPNE.Any((KeyValuePair<int, bool> lightDic) => lightDic.Value);
		mAnimator_Root.SetInteger(GGKJCGLJEKO, flag ? 1 : 0);
	}

	public int KKJPBFGMCPM(int PBINKFAFJLM)
	{
		return _conIndex.get_Item(PBINKFAFJLM);
	}

	public void GGNNEMEMGOE(bool PPPEJEMJBOC = false, float MKLGCENPBKL = 0f)
	{
		ADIFAOJBCFC(PPPEJEMJBOC, MKLGCENPBKL);
	}
}
