using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using MiniGames.Bicycle;
using UnityEngine;

public class KAMNEKGJGJG : Singleton<KAMNEKGJGJG>
{
	[CompilerGenerated]
	private sealed class COIJGCGOBPD
	{
		public LODCustomGroup lodCustomGroup;

		public COIJGCGOBPD()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void AAKNGGGNAKE()
		{
			lodCustomGroup.FOILKELLMPC(0);
		}
	}

	public GameObject JABLMDBMBNO()
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Dorm/Prop/Tandem/Tandem.prefab";
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		Animator animator = gameObject.GGIKAPJFCNL<Animator>();
		string lJOKKHADJFE2 = "Assets/ArtsResource/MNgame/MNgame_Bicycle/Object/Tandem/Tandem_Animator.overrideController";
		RuntimeAnimatorController runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE2);
		if (runtimeAnimatorController != null)
		{
			animator.runtimeAnimatorController = runtimeAnimatorController;
		}
		uint itemIndex = BicycleGameManager.ItemIndex;
		LKPKEOCIFAI.EMFBFGPBMJA.ForcePreLoadAll();
		foreach (FJABCEONKFK item in LKPKEOCIFAI.EMFBFGPBMJA.GetList())
		{
			if (!string.IsNullOrEmpty(item.FPGEFLMBLHH))
			{
				gameObject.transform.Find(item.FPGEFLMBLHH).KJKHOEOBEPE(item.GMIPMGAEFIL == itemIndex);
			}
		}
		return gameObject;
	}

	public GameObject MGHBIHNFAHG()
	{
		uint num = 1105602u;
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num);
		if (dataById == null)
		{
			Debug.LogError($"取不到id为{num}的ClothesData数据");
			return null;
		}
		uint oMCFMAAIIDJ = dataById.DHHOFLAJEIH;
		GameObject gameObject = Singleton<GLMEJIBLAKL>.Instance.MGHBIHNFAHG(oMCFMAAIIDJ, 0u, 0u);
		if (gameObject == null)
		{
			return null;
		}
		ReplaceableModel component = gameObject.GetComponent<ReplaceableModel>();
		if (component != null)
		{
			var (num2, num3) = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(dataById.AHIMLLJCLLP);
			if (num2 != num)
			{
				num2 = num;
				num3 = 0u;
			}
			if (num3 == 0 && Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(dataById))
			{
				num3 = new Dictionary<uint, uint>(dataById.CLNBDIDKEEM(0u)).HFIOGCOCBPK(dataById.IHCHOJFOAAJ);
			}
			uint mJDIKNKFKNB = ((num == num2) ? num3 : 0u);
			OCPKOJOMJJE.AABFLHBICFC(component.gameObject, 0, DPAAPGDMIKK.NPLKIBKPGIP(num, mJDIKNKFKNB));
		}
		Animator animator = gameObject.GGIKAPJFCNL<Animator>();
		string lJOKKHADJFE = "Assets/ArtsResource/MNgame/MNgame_Bicycle/Char/LevaSSR0102/LevaSSR0102_Animator.overrideController";
		RuntimeAnimatorController runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
		if (runtimeAnimatorController != null)
		{
			animator.runtimeAnimatorController = runtimeAnimatorController;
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

	public GameObject JCLIPMLHDLH()
	{
		COIJGCGOBPD CS_0024_003C_003E8__locals5 = new COIJGCGOBPD();
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.PJKLGBAFLLN(NEHNHAKBBHB.FBJHJELNDKJ);
		KBEBLHEANKM.CKHENGIOEJI(gameObject.transform, KBEBLHEANKM.HFBHJCMDEBI);
		CS_0024_003C_003E8__locals5.lodCustomGroup = gameObject.GetComponent<LODCustomGroup>();
		if (CS_0024_003C_003E8__locals5.lodCustomGroup != null)
		{
			CS_0024_003C_003E8__locals5.lodCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
			CS_0024_003C_003E8__locals5.lodCustomGroup.FMIGCLBEFLP(0, BOGLNCMNGGG: true, EEDDFJCHJJD: false, () =>
			{
				CS_0024_003C_003E8__locals5.lodCustomGroup.FOILKELLMPC(0);
			});
		}
		Animator animator = gameObject.GGIKAPJFCNL<Animator>();
		string lJOKKHADJFE = "Assets/ArtsResource/MNgame/MNgame_Bicycle/Char/" + NEHNHAKBBHB.FBJHJELNDKJ + "/" + NEHNHAKBBHB.FBJHJELNDKJ + "_Animator.overrideController";
		RuntimeAnimatorController runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
		if (runtimeAnimatorController != null)
		{
			animator.runtimeAnimatorController = runtimeAnimatorController;
		}
		return gameObject;
	}
}
