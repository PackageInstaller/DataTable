using CommonFrameWork;
using UnityEngine;

public class LAKHDDIDGLI : Singleton<LAKHDDIDGLI>
{
	public GameObject MGHBIHNFAHG(uint GLMHFKJLMDP, bool IJEPFFNGJLP)
	{
		ANNJDADDKMH dataById = LKPKEOCIFAI.KIFGLCLNHPN.GetDataById(GLMHFKJLMDP);
		uint oMCFMAAIIDJ = dataById.DMNKAJIIKHO;
		uint eICKOKPLAJM = 0u;
		GameObject gameObject = Singleton<GLMEJIBLAKL>.Instance.MGHBIHNFAHG(oMCFMAAIIDJ, eICKOKPLAJM, 0u);
		if (gameObject == null)
		{
			return null;
		}
		Animator component = gameObject.GetComponent<Animator>();
		string text = dataById.OCNFJAIHCOL;
		if (!text.EndsWith(".controller") && !text.EndsWith(".overrideController"))
		{
			text += ".controller";
		}
		RuntimeAnimatorController runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(text);
		if (runtimeAnimatorController != null)
		{
			component.runtimeAnimatorController = runtimeAnimatorController;
		}
		return gameObject;
	}

	public void DEKAKHNOCNA(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			_ = 5;
			/*Error near IL_0003: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		if (/*Error near IL_0029: Stack underflow*/ <= /*Error near IL_0029: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_002b: Stack underflow*/ > /*Error near IL_002b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_002b: Unknown opcode: 0xE9*/;
	}

	public GameObject JKDHAPKJJKP(uint GLMHFKJLMDP)
	{
		ANNJDADDKMH dataById = LKPKEOCIFAI.KIFGLCLNHPN.GetDataById(GLMHFKJLMDP);
		HDPPKPNPPGP dataById2 = LKPKEOCIFAI.IDIFFBOHIHD.GetDataById(dataById.GHPEEAJIFEO);
		string text = dataById2.PKPJIBPPPDM;
		if (!text.EndsWith(".prefab"))
		{
			text += ".prefab";
		}
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(text);
		if (gameObject == null)
		{
			return null;
		}
		Animator component = gameObject.GetComponent<Animator>();
		string text2 = dataById2.ECGBIBEHEPE;
		if (!text2.EndsWith(".controller") && !text2.EndsWith(".overrideController"))
		{
			text2 += ".controller";
		}
		RuntimeAnimatorController runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(text2);
		if (runtimeAnimatorController != null)
		{
			component.runtimeAnimatorController = runtimeAnimatorController;
		}
		return gameObject;
	}

	public GameObject IDKPBBHIFJM(uint GLMHFKJLMDP)
	{
		string text = LKPKEOCIFAI.KIFGLCLNHPN.GetDataById(GLMHFKJLMDP).POOJPKGPKBE;
		if (!text.EndsWith(".prefab"))
		{
			text += ".prefab";
		}
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(text);
		LODCustomGroup lODCustomGroup = gameObject.GGIKAPJFCNL<LODCustomGroup>();
		lODCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
		lODCustomGroup.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
		lODCustomGroup.FOILKELLMPC(0, EEHMCOEDBDI: false, COCPLDFPOOD: true);
		return gameObject;
	}
}
