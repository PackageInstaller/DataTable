using CommonFrameWork;
using GF2.Battle;
using UnityEngine;

public class OMHLKPAOINB : BOJFGPGNBNC
{
	private BOJFGPGNBNC ADCLPLOABPO;

	private NEFPJNGDHCP FJKPLGAEIJH;

	private PNKNHPBGGFG JHEKIJMMNBG;

	public BOJFGPGNBNC PDDBCLOMKOJ => ADCLPLOABPO;

	public NEFPJNGDHCP HPOJNFBEIIN => FJKPLGAEIJH;

	public PNKNHPBGGFG APIDPBIGHFD => JHEKIJMMNBG;

	public void DNOKEFJFPGD(HGDAPNHKOBM FMMAKAFCODO, KLFLCLAAAAC PAPJDGEPNMB, Transform NMMILDIJDLE)
	{
		GameObject gameObject = OABJDMGHCIA(FMMAKAFCODO);
		if (!(gameObject == null))
		{
			FJKPLGAEIJH = gameObject.GetComponent<NEFPJNGDHCP>();
			if (FJKPLGAEIJH == null)
			{
				Debug.LogError($"模型{gameObject.name}  ModelConfig id = {FMMAKAFCODO.BJHIGAPDGBP} Gadget组件找不到");
			}
			gameObject.SetActive(value: true);
			if (NMMILDIJDLE != null)
			{
				gameObject.transform.SetParent(NMMILDIJDLE);
			}
			DNOKEFJFPGD(FMMAKAFCODO, PAPJDGEPNMB, gameObject);
			if (FMMAKAFCODO.IMLIPDGHFHP.x == 0f || FMMAKAFCODO.IMLIPDGHFHP.y == 0f || FMMAKAFCODO.IMLIPDGHFHP.z == 0f)
			{
				Debug.LogError(string.Format("模型{0}  ModelConfig id = {1} 缩放值异常 {2} {3} = {4}", gameObject.name, FMMAKAFCODO.BJHIGAPDGBP, FMMAKAFCODO.IMLIPDGHFHP, "ModelScale", FMMAKAFCODO.IMLIPDGHFHP), gameObject);
			}
			gameObject.transform.localScale = FMMAKAFCODO.IMLIPDGHFHP * 0.001f;
		}
	}

	public void DEBLAGNFEKJ(PIMILFHPNJI HFJFPNGDBJK, Vector3 EDNAEAFJFBC, float NLEPJEHDPIN)
	{
		GameObject gameObject = JLJJLHALGAD as GameObject;
		FJKPLGAEIJH = gameObject.GetComponent<NEFPJNGDHCP>();
		if (FJKPLGAEIJH == null)
		{
			Debug.LogError($"模型{gameObject.name}  ModelConfig id = {CIENNEBFEHB.BJHIGAPDGBP} Gadget组件找不到");
		}
		PNKNHPBGGFG pNKNHPBGGFG = ADCLPLOABPO.MPJKALMKEDE(HFJFPNGDBJK);
		if (pNKNHPBGGFG != null)
		{
			JHEKIJMMNBG = pNKNHPBGGFG;
			FJKPLGAEIJH?.MLCBIPNBJLE(pNKNHPBGGFG.EEICGDNBCHC, NLEPJEHDPIN);
			FJKPLGAEIJH?.NNMFPHAGGGB();
		}
		if (FJKPLGAEIJH is FollowingGadget followingGadget)
		{
			float num = (Mathf.Approximately((float)ADCLPLOABPO.CIENNEBFEHB.OFIAJLNMJLD, 0f) ? 1f : ((float)ADCLPLOABPO.CIENNEBFEHB.OFIAJLNMJLD));
			EDNAEAFJFBC *= num;
			followingGadget.MovingRadius = num;
			followingGadget.FollowOffset = EDNAEAFJFBC;
			followingGadget.enabled = true;
			followingGadget.Aim = FEAFLBIGDDE.SameAsTarget;
		}
	}

	protected virtual GameObject OABJDMGHCIA(HGDAPNHKOBM FMMAKAFCODO)
	{
		return Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.GCHGCCJMOJD(FMMAKAFCODO);
	}

	public override void ACCGEHLMDBC()
	{
		base.ACCGEHLMDBC();
		if (FJKPLGAEIJH is FollowingGadget followingGadget)
		{
			followingGadget.enabled = false;
		}
	}

	public OMHLKPAOINB(BOJFGPGNBNC IIPBFMBCHIO)
		: base(0L)
	{
		ADCLPLOABPO = IIPBFMBCHIO;
	}

	public override void GCOIBHGFMOC(bool MNNGPDJEIKF = true)
	{
		if (FNBPEMFDKOM != null)
		{
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.GENJAPLEAPK(new OHMJJOBIMHE(CIENNEBFEHB, 0u, null), FNBPEMFDKOM, default);
			FNBPEMFDKOM = null;
		}
		base.GCOIBHGFMOC(MNNGPDJEIKF);
	}

	protected override void IKOCNDLCPEB(Transform BBLMDLANAKJ, bool GBHNNNPNLDJ, out KIOINEHAAON IINKOPCEIEO)
	{
		IINKOPCEIEO = null;
	}
}
