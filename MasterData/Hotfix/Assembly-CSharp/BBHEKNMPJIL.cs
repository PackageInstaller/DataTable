using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class BBHEKNMPJIL : DGMOGBPNPHL
{
	public override GameObject MGHBIHNFAHG(OHMJJOBIMHE KJLDMPIDMEC, bool MAIMINDFNBD = true)
	{
		if (KJLDMPIDMEC.CIENNEBFEHB == null)
		{
			return null;
		}
		if (MNIKLKDLHDN(KJLDMPIDMEC, out var BPNAMLNEDMJ))
		{
			return BPNAMLNEDMJ;
		}
		if (KJLDMPIDMEC.DILOAJEMLCP)
		{
			BPNAMLNEDMJ = Singleton<JIHMNDGPNMF>.Instance.FGEBCNHFIHI(KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.GEHDGIPELJC);
			if (BPNAMLNEDMJ != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
			{
				BPNAMLNEDMJ.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BOANEGHBOGO);
			}
			return BPNAMLNEDMJ;
		}
		BPNAMLNEDMJ = Singleton<JIHMNDGPNMF>.Instance.LLLONIEJFCK(KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.GEHDGIPELJC);
		if (BPNAMLNEDMJ == null)
		{
			Debug.LogError("不存在 " + KJLDMPIDMEC.OIHEGFCFBPG + " 的模型！");
			return null;
		}
		BPNAMLNEDMJ.name = KJLDMPIDMEC.OIHEGFCFBPG;
		LBKJEONKPPA(KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.KAALBFPOOKC, BPNAMLNEDMJ);
		return BPNAMLNEDMJ;
	}

	public override GameObject GOGOFPIIMGG(HGMCBKNLAEM BIHKLBCJIJH, bool KKEDOCFPANC)
	{
		GameObject gameObject = null;
		if (BIHKLBCJIJH != null && BIHKLBCJIJH.HOHEFNPLCLH != 0)
		{
			if (BIHKLBCJIJH.FLIBLCGJDEE != 0)
			{
				EHFANEJCICO eHFANEJCICO = WeaponAssembler.DCKPDOMNDNO(BIHKLBCJIJH.HOHEFNPLCLH, BIHKLBCJIJH.FLIBLCGJDEE);
				gameObject = Singleton<JIHMNDGPNMF>.Instance.HHIFJBGAEDF(eHFANEJCICO.IPFDFCDNOGE);
			}
			else
			{
				gameObject = Singleton<JIHMNDGPNMF>.Instance.GMPKOEHJFDB(BIHKLBCJIJH.ADKHNIMFJMC());
			}
			WeaponAssembler component = gameObject.GetComponent<WeaponAssembler>();
			if (component == null)
			{
				LoggerHelper.Error("武器" + gameObject.name + "上没有挂载WeaponAssembler脚本，无法完成武器配件装配！");
			}
			else
			{
				component.EMLMAJEFOJL(BIHKLBCJIJH);
			}
		}
		return gameObject;
	}
}
