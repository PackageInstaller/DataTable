using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[Serializable]
public abstract class IWannaTriggerBase : TriggerBase, global::CFCGMJDLKLG<JOFLICKAFED>
{
	[SerializeField]
	private bool rebornReset = true;

	public bool RebornReset => rebornReset;

	protected IDictionary<string, string> NEDKNALGBBO(JOFLICKAFED JDNMKPCKAOB)
	{
		if (JDNMKPCKAOB.CEGOMBCLFEM is MEEEMHEENFP mEEEMHEENFP)
		{
			return mEEEMHEENFP.CEGOMBCLFEM;
		}
		if (JDNMKPCKAOB.CEGOMBCLFEM is MEOGIPNKJPL mEOGIPNKJPL)
		{
			return mEOGIPNKJPL.NEMCFNGIKKB;
		}
		return null;
	}

	protected void HFEOAKACCJI(JOFLICKAFED JDNMKPCKAOB)
	{
		if (JDNMKPCKAOB.CEGOMBCLFEM is MEEEMHEENFP mGECHKNIMJO)
		{
			List<CMJLLDJKDDI> list = JDNMKPCKAOB.OJKMOLNEDOL.NNPICBABLIA(JDNMKPCKAOB.OBABGIKACIM, mGECHKNIMJO);
			JPNGFGHGJLI jPNGFGHGJLI = new JPNGFGHGJLI
			{
				HFNHLPHPGOP = JDNMKPCKAOB.HFNHLPHPGOP
			};
			{
				foreach (CMJLLDJKDDI item in list)
				{
					jPNGFGHGJLI.NIJCKENBIHJ();
					jPNGFGHGJLI.CEGOMBCLFEM = item;
					OMMDFMABHBI oMMDFMABHBI = DMIFLEEGBLH(item.NLCEOGLCJCH);
					oMMDFMABHBI.IDFLDEACODM(jPNGFGHGJLI);
					mEvent.conditions.Add(oMMDFMABHBI);
				}
				return;
			}
		}
		if (!(JDNMKPCKAOB.CEGOMBCLFEM is MEOGIPNKJPL mEOGIPNKJPL))
		{
			return;
		}
		IList<uint> list2 = mEOGIPNKJPL.PNEHGJGMHPK;
		JPNGFGHGJLI jPNGFGHGJLI2 = new JPNGFGHGJLI();
		jPNGFGHGJLI2.HFNHLPHPGOP = JDNMKPCKAOB.HFNHLPHPGOP;
		for (int i = 0; i < list2.Count; i++)
		{
			HDCKIEBNKKB dataById = LKPKEOCIFAI.DEPLEBJNLHC.GetDataById(list2.get_Item(i));
			if (dataById != null)
			{
				jPNGFGHGJLI2.NIJCKENBIHJ();
				jPNGFGHGJLI2.CEGOMBCLFEM = dataById;
				OMMDFMABHBI oMMDFMABHBI2 = DMIFLEEGBLH((AJPJBJDKALN)dataById.NLCEOGLCJCH);
				oMMDFMABHBI2.IDFLDEACODM(jPNGFGHGJLI2);
				mEvent.conditions.Add(oMMDFMABHBI2);
			}
		}
	}

	public virtual void IDFLDEACODM(JOFLICKAFED JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		LLBPDIEJGMJ(JDNMKPCKAOB);
	}

	public string FKOHJOKFDIF(uint DHIALHLNLFH)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (TriggerActionBase action in mEvent.actions)
		{
			stringBuilder.Append(string.Format("{0}{1}", flag ? "" : ",", DHIALHLNLFH * 1000 + action.Id));
			flag = false;
		}
		return stringBuilder.ToString();
	}

	protected void OBLEOBCPNCO(JMCDNJHENIL JDNMKPCKAOB, StringBuilder MKBCPAMGEJG)
	{
		MKBCPAMGEJG.Append($"type:{(int)Type},");
		MKBCPAMGEJG.Append("id:" + triggerId + ",");
		MKBCPAMGEJG.Append($"multiTriggerTimes:{(multiTriggerTimes ? 1 : 0)},");
		if (multiTriggerTimes)
		{
			MKBCPAMGEJG.Append("triggerTimes:" + triggerTimes + ",");
			MKBCPAMGEJG.Append($"alwaysTrigger:{(alwaysTrigger ? 1 : 0)},");
		}
	}

	public void OKOPLNFOENC(JMCDNJHENIL JDNMKPCKAOB)
	{
		triggerId = JDNMKPCKAOB.PFOPNALNNJE();
		foreach (TriggerActionBase action in mEvent.actions)
		{
			if (action is IWannaTriggerActionBase wannaTriggerActionBase)
			{
				wannaTriggerActionBase.OKOPLNFOENC(JDNMKPCKAOB);
			}
		}
		foreach (TriggerConditionBase condition in mEvent.conditions)
		{
			if (condition is OMMDFMABHBI oMMDFMABHBI)
			{
				oMMDFMABHBI.OKOPLNFOENC(JDNMKPCKAOB);
			}
		}
	}

	protected void KEOJNLOIOOA(JOFLICKAFED JDNMKPCKAOB)
	{
		if (JDNMKPCKAOB.CEGOMBCLFEM is MEEEMHEENFP mGECHKNIMJO)
		{
			List<KJPFOPPAKNP> list = JDNMKPCKAOB.OJKMOLNEDOL.OENLHGPHAFG(JDNMKPCKAOB.OBABGIKACIM, mGECHKNIMJO);
			IEOCGBMOEHB iEOCGBMOEHB = new IEOCGBMOEHB
			{
				HFNHLPHPGOP = JDNMKPCKAOB.HFNHLPHPGOP
			};
			{
				foreach (KJPFOPPAKNP item in list)
				{
					iEOCGBMOEHB.NIJCKENBIHJ();
					iEOCGBMOEHB.CEGOMBCLFEM = item;
					IWannaTriggerActionBase wannaTriggerActionBase = COJKHMEKJDE.KJDKBIFNCLI(item.NLCEOGLCJCH);
					wannaTriggerActionBase.IDFLDEACODM(iEOCGBMOEHB);
					mEvent.actions.Add(wannaTriggerActionBase);
				}
				return;
			}
		}
		if (!(JDNMKPCKAOB.CEGOMBCLFEM is MEOGIPNKJPL mEOGIPNKJPL))
		{
			return;
		}
		IList<uint> list2 = mEOGIPNKJPL.KKFIKCIJABG;
		IEOCGBMOEHB iEOCGBMOEHB2 = new IEOCGBMOEHB();
		iEOCGBMOEHB2.HFNHLPHPGOP = JDNMKPCKAOB.HFNHLPHPGOP;
		for (int i = 0; i < list2.Count; i++)
		{
			CDCHEHLPEII dataById = LKPKEOCIFAI.GGKKJEKOELL.GetDataById(list2.get_Item(i));
			if (dataById != null)
			{
				iEOCGBMOEHB2.NIJCKENBIHJ();
				iEOCGBMOEHB2.CEGOMBCLFEM = dataById;
				IWannaTriggerActionBase wannaTriggerActionBase2 = COJKHMEKJDE.KJDKBIFNCLI((FOHNHKDCDHO)dataById.NLCEOGLCJCH);
				wannaTriggerActionBase2.IDFLDEACODM(iEOCGBMOEHB2);
				mEvent.actions.Add(wannaTriggerActionBase2);
			}
		}
	}

	public string BBCIDKIHGAC(uint DHIALHLNLFH)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (TriggerConditionBase condition in mEvent.conditions)
		{
			stringBuilder.Append(string.Format("{0}{1}", flag ? "" : ",", DHIALHLNLFH * 1000 + condition.ConditionId));
			flag = false;
		}
		return stringBuilder.ToString();
	}

	protected void LLBPDIEJGMJ(JOFLICKAFED JDNMKPCKAOB)
	{
		triggerId = JDNMKPCKAOB.GPNEDNDNELJ;
		if (JDNMKPCKAOB.CEGOMBCLFEM is MEEEMHEENFP mEEEMHEENFP)
		{
			rebornReset = mEEEMHEENFP.JILLNHKEAKG;
			NDBFFFDJAPG(mEEEMHEENFP.CEGOMBCLFEM);
		}
		else if (JDNMKPCKAOB.CEGOMBCLFEM is MEOGIPNKJPL mEOGIPNKJPL)
		{
			rebornReset = mEOGIPNKJPL.JILLNHKEAKG == 1;
			NDBFFFDJAPG(mEOGIPNKJPL.NEMCFNGIKKB);
		}
		HFEOAKACCJI(JDNMKPCKAOB);
		KEOJNLOIOOA(JDNMKPCKAOB);
	}

	protected void NDBFFFDJAPG(IDictionary<string, string> DMLAAAJAFLL)
	{
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("multiTriggerTimes", out value))
		{
			multiTriggerTimes = Convert.ToInt32(value) == 1;
		}
		if (DMLAAAJAFLL.TryGetValue("triggerTimes", out value))
		{
			triggerTimes = Convert.ToInt32(value);
		}
		if (DMLAAAJAFLL.TryGetValue("alwaysTrigger", out value))
		{
			alwaysTrigger = Convert.ToInt32(value) == 1;
		}
	}

	public virtual void IHBEMBHOCNM()
	{
		foreach (TriggerActionBase action in mEvent.actions)
		{
			if (action is IWannaTriggerActionBase wannaTriggerActionBase)
			{
				wannaTriggerActionBase.IHBEMBHOCNM();
			}
		}
	}

	protected OMMDFMABHBI DMIFLEEGBLH(AJPJBJDKALN PAPJDGEPNMB)
	{
		/*Error: Read out of bounds.*/;
	}

	public virtual StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error near IL_000b: Unknown opcode: 0xEF*/;
	}
}
