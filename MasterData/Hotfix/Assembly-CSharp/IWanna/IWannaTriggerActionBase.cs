using System.Collections.Generic;
using System.Text;

namespace IWanna;

public abstract class IWannaTriggerActionBase : TriggerActionBase, global::CFCGMJDLKLG<IEOCGBMOEHB>
{
	protected virtual void BBPHGANHJIP(IEOCGBMOEHB JDNMKPCKAOB, IDictionary<string, string> DMLAAAJAFLL)
	{
	}

	public virtual StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		/*Error: Read out of bounds.*/;
	}

	public void OBLEOBCPNCO(JMCDNJHENIL JDNMKPCKAOB, StringBuilder MKBCPAMGEJG)
	{
		MKBCPAMGEJG.Append("id:" + mId + ",");
		MKBCPAMGEJG.Append($"type:{(int)Type},");
	}

	public void LLBPDIEJGMJ(IEOCGBMOEHB JDNMKPCKAOB)
	{
		if (JDNMKPCKAOB.CEGOMBCLFEM is KJPFOPPAKNP kJPFOPPAKNP)
		{
			mId = (uint)kJPFOPPAKNP.BJHIGAPDGBP;
		}
		else if (JDNMKPCKAOB.CEGOMBCLFEM is CDCHEHLPEII cDCHEHLPEII)
		{
			mId = cDCHEHLPEII.MAGGIFBPLNC;
		}
	}

	public void OKOPLNFOENC(JMCDNJHENIL JDNMKPCKAOB)
	{
		mId = JDNMKPCKAOB.AHGPOEPMHBG();
	}

	public void IDFLDEACODM(IEOCGBMOEHB JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		LLBPDIEJGMJ(JDNMKPCKAOB);
		if (JDNMKPCKAOB.CEGOMBCLFEM is KJPFOPPAKNP kJPFOPPAKNP)
		{
			BBPHGANHJIP(JDNMKPCKAOB, kJPFOPPAKNP.CEGOMBCLFEM);
		}
		else if (JDNMKPCKAOB.CEGOMBCLFEM is CDCHEHLPEII cDCHEHLPEII)
		{
			BBPHGANHJIP(JDNMKPCKAOB, cDCHEHLPEII.NEMCFNGIKKB);
		}
	}

	public virtual void IHBEMBHOCNM()
	{
	}
}
