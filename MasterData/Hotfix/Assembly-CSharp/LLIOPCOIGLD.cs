using UnityEngine;

public class LLIOPCOIGLD : global::ABGCCGFOAND<GDJJPGNLGOF>
{
	private const float BABGKOBFBFL = 1.73f;

	private const float PILNOPNAIPC = 0.5f;

	private const string PHOBGLFEGMO = "grapple";

	private Transform OEDHOBOMHMJ;

	public Vector3 NIMHONBPEJD => DDFILLABJKL.OHILDPHIANB * 0.01f;

	public Transform EGKDHNDCKCH => OEDHOBOMHMJ;

	public float NIBOHHDLOBD => NIMHONBPEJD.y + 1.73f;

	public float PDHIPPCBEOJ => DNCPDCJEAIG.COAJIAIFHLN.NNIKPDKALCI.y;

	public float HMMMLKPOEBG => PDHIPPCBEOJ - 0.5f;

	public Vector3 MPDNCJKBLCC
	{
		get
		{
			Vector3 vector = DNCPDCJEAIG.COAJIAIFHLN.GKNDENADGJN * Vector3.forward;
			vector.y = 0f;
			vector = -vector;
			if (!(vector.sqrMagnitude > 0.0001f))
			{
				return Vector3.forward;
			}
			return vector.normalized;
		}
	}

	private void OKAGKLIBMMK(KLEJAKJNEKA IMKMEEMFBJP)
	{
		OEDHOBOMHMJ = ONLCDHGBEAI(IMKMEEMFBJP, "grapple");
		if (OEDHOBOMHMJ == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("[EsGrapple] 未找到名为 {0} 的子物体, ServerId:{1}", "grapple", DNCPDCJEAIG.EJNJEKKMDMC));
			return;
		}
		Vector3 position = OEDHOBOMHMJ.position;
		position.y = NIBOHHDLOBD;
		OEDHOBOMHMJ.position = position;
	}

	public override void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
		base.OKGJPLHBPJC(IMKMEEMFBJP);
		OKAGKLIBMMK(IMKMEEMFBJP);
	}

	private Transform ONLCDHGBEAI(KLEJAKJNEKA IMKMEEMFBJP, string AHEIGFLMOBP)
	{
		if (IMKMEEMFBJP == null || !IMKMEEMFBJP.KABMFOHBPCK<Transform>(out var COAFHLEADCK) || COAFHLEADCK == null)
		{
			return null;
		}
		for (int i = 0; i < COAFHLEADCK.Length; i++)
		{
			if (COAFHLEADCK[i] != null && COAFHLEADCK[i].name == AHEIGFLMOBP)
			{
				return COAFHLEADCK[i];
			}
		}
		return null;
	}

	public override void CPOOIFKGBHA(GFPKAOMCCAD BMBCCIFFPIA)
	{
		if (BMBCCIFFPIA is FPHBEOMEPFB fPHBEOMEPFB)
		{
			fPHBEOMEPFB.KIENALJFGEE(NIMHONBPEJD);
			fPHBEOMEPFB.PPMMOGDCNCC(this);
		}
	}
}
