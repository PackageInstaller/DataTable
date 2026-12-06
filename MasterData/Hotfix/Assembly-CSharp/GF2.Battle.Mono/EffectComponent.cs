using System;
using System.Linq;
using CommonFrameWork;
using UnityEngine;

namespace GF2.Battle.Mono;

public class EffectComponent : MonoBehaviour
{
	public bool ApplyRootMotion;

	public bool EnableSpit;

	public int DeathFrame;

	public GameObject[] SplitEffect;

	private AJKNCHEJGEA GDNEOGBMPII;

	private Animator[] EOBHELMIIEL;

	private string FMKICMFGMLK;

	public void OnDestroy()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF1*/;
	}

	private void Awake()
	{
		EOBHELMIIEL = GetComponentsInChildren<Animator>();
		FMKICMFGMLK = name;
		Animator[] eOBHELMIIEL = EOBHELMIIEL;
		for (int i = 0; i < eOBHELMIIEL.Length; i++)
		{
			eOBHELMIIEL[i].applyRootMotion = ApplyRootMotion;
		}
	}

	public EffectComponent()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void EIIEEPCLNNI(object BPNAMLNEDMJ)
	{
		try
		{
			gameObject.SetActive(value: false);
		}
		catch (Exception)
		{
			NKPCJIMOOLG.HCACLDKOOCC("可以无视，特效【" + FMKICMFGMLK + "】在设置显隐时出现问题，多半是特效实体已经被销毁，无法设置显隐");
		}
	}

	private void OnDisable()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF1*/;
	}

	public void FCHGPGONDMM(bool NMBFAHLNFFF, Action AHBNDPBCEGH = null)
	{
		try
		{
			if (EnableSpit)
			{
				if (NMBFAHLNFFF)
				{
					gameObject.SetActive(value: true);
					for (int i = 0; i < gameObject.transform.childCount; i++)
					{
						gameObject.transform.GetChild(i).gameObject.SetActive(value: true);
					}
					GDNEOGBMPII?.OFCHJEBIIKP();
					GDNEOGBMPII = null;
				}
				else
				{
					if (!gameObject.activeSelf)
					{
						return;
					}
					for (int j = 0; j < gameObject.transform.childCount; j++)
					{
						Transform child = gameObject.transform.GetChild(j);
						if (!SplitEffect.Contains(child.gameObject))
						{
							child.gameObject.SetActive(value: false);
						}
					}
					GDNEOGBMPII = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)DeathFrame / 60f, EIIEEPCLNNI);
				}
			}
			else
			{
				gameObject.SetActive(NMBFAHLNFFF);
			}
		}
		catch (Exception)
		{
			NKPCJIMOOLG.HCACLDKOOCC("可以无视，特效【" + FMKICMFGMLK + "】在设置显隐时出现问题,多半是特效实体已经被销毁，无法设置显隐");
		}
	}

	private void APFLDEHNIID(object BLBAOLKJKLI)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Invalid branch target*/;
	}
}
