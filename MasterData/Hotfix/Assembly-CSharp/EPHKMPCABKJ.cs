using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EPHKMPCABKJ : IMHOCDOPHBO
{
	public Scene GAIJCGKOOKH;

	private LobbyWeaponShowDetailHelper CHPDHDAKODO;

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
		}
		KFLIDJDIOIC(KGLHBNLBMMA);
	}

	public EPHKMPCABKJ()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < -108)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		GAIJCGKOOKH = SceneManager.GetSceneByName(name);
		SceneManager.SetActiveScene(GAIJCGKOOKH);
		CHPDHDAKODO = new GameObject("[LobbyWeaponShowDetailHelper]").AddComponent<LobbyWeaponShowDetailHelper>();
		CHPDHDAKODO.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void KFLIDJDIOIC(bool JLDANEKNAAH)
	{
		CHPDHDAKODO.KJKHOEOBEPE(JLDANEKNAAH);
	}
}
