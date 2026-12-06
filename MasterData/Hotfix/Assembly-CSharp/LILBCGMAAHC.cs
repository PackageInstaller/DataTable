using CommonFrameWork;
using Google.Protobuf.Collections;
using Lobby.World;
using UnityEngine;

public class LILBCGMAAHC : CNCPOPCHHJH
{
	private TextMeshAdaptBg NAIDCINMHHK;

	private float NIIFDJDJMNP;

	private float HCBOLPJDEAL;

	private float CDPHLJPHNHL;

	private float ACOEBHGMMHP;

	private bool CPKMHFKPEON;

	private uint HNDBHNLLBAM;

	protected override RepeatedField<double> EOMNJILFLGM()
	{
		return LKPKEOCIFAI.IHMIGPPBMCB.PKCOHIOFCGC;
	}

	public void AJGHEEBAFLP()
	{
		if (OAALJJIPACC)
		{
			BLKMNHNJHGI(JMIBAFKJDJF: false);
			CPKMHFKPEON = false;
		}
	}

	private void MPCNKJNKGOL()
	{
		NIIFDJDJMNP = LKPKEOCIFAI.IHMIGPPBMCB.LLFCJBKECCK;
		HCBOLPJDEAL = LKPKEOCIFAI.IHMIGPPBMCB.NENDEMOLJOA;
	}

	private void FHLIKLLMMAO()
	{
		if (!(NAIDCINMHHK == null) && !(NAIDCINMHHK.textMeshPro == null) && KKJNOCOJFFI.HBEHIPAIAFG != 0 && HNDBHNLLBAM != KKJNOCOJFFI.HBEHIPAIAFG)
		{
			HNDBHNLLBAM = KKJNOCOJFFI.HBEHIPAIAFG;
			NAIDCINMHHK.textMeshPro.SetText(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunDialogManager.JGLAILLNFEA(HNDBHNLLBAM));
		}
	}

	public override void LPGHBBNLIFA(GPDCPOHFKPD KKJNOCOJFFI)
	{
		base.LPGHBBNLIFA(KKJNOCOJFFI);
		if (KKJNOCOJFFI == null || KKJNOCOJFFI.FMNOBCJOIOC == null)
		{
			return;
		}
		Transform transform = KKJNOCOJFFI.FMNOBCJOIOC.EDMBEPIGOKE(PIMILFHPNJI.NameplateNode);
		if (!(transform == null))
		{
			KPMGEOGIKLJ("Assets/_UI/Lobby/LobbyChatingItem.prefab", transform, Vector3.zero);
			if (HLMOFAMOPEF != null)
			{
				NAIDCINMHHK = HLMOFAMOPEF.GetComponent<TextMeshAdaptBg>();
			}
			PHGOAMJKHEP(JMIBAFKJDJF: true);
			BLKMNHNJHGI(JMIBAFKJDJF: false, JOACDLDDPAE: true);
			MPCNKJNKGOL();
		}
	}

	public override void Update()
	{
		base.Update();
		if (!FGDDBABBHFE())
		{
			PHGOAMJKHEP(JMIBAFKJDJF: false);
			ACOEBHGMMHP = 0.01f;
			return;
		}
		if (!JLDANEKNAAH && ACOEBHGMMHP > 0f && Time.time - ACOEBHGMMHP >= HCBOLPJDEAL)
		{
			PHGOAMJKHEP(JMIBAFKJDJF: true);
			CDPHLJPHNHL = 0f;
			ACOEBHGMMHP = 0f;
			return;
		}
		if (JLDANEKNAAH && CDPHLJPHNHL > 0f && Time.time - CDPHLJPHNHL >= NIIFDJDJMNP)
		{
			PHGOAMJKHEP(JMIBAFKJDJF: false);
			CDPHLJPHNHL = 0f;
			ACOEBHGMMHP = Time.time;
			return;
		}
		if (OAALJJIPACC != CPKMHFKPEON && OAALJJIPACC)
		{
			CDPHLJPHNHL = Time.time;
		}
		if (OAALJJIPACC)
		{
			FHLIKLLMMAO();
		}
		CPKMHFKPEON = OAALJJIPACC;
	}

	private bool FGDDBABBHFE()
	{
		if (KKJNOCOJFFI.CJGMPBIJDOL != BMBAMAFMGMP.Lobby && !KKJNOCOJFFI.HKGODKKOHGL())
		{
			return false;
		}
		uint hBEHIPAIAFG = KKJNOCOJFFI.HBEHIPAIAFG;
		if (hBEHIPAIAFG == 0)
		{
			return false;
		}
		return LKPKEOCIFAI.DENNOMIPEHN.GetDataById(hBEHIPAIAFG, ignoreEmpty: true)?.GFCAGPNEDNF ?? false;
	}
}
