using CommonFrameWork;
using UnityEngine;

public class APEBDBONLFN
{
	private static Material[] CKKAHJNIJIA = new Material[50];

	private static Texture[] ICNOGCDIEPH = new Texture[7];

	private static readonly Texture[] ODBLJPMJNEM = new Texture[5];

	private static Font[] IOHMBFPIBFO = new Font[4];

	public static Material OJBEACEOCJG(HNLEPPBJLBO FDHINIBGILE)
	{
		if ((int)FDHINIBGILE >= CKKAHJNIJIA.Length)
		{
			return null;
		}
		if (CKKAHJNIJIA[(int)FDHINIBGILE] == null)
		{
			switch (FDHINIBGILE)
			{
			case HNLEPPBJLBO.eGhost:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("Ghost/Ghost");
				break;
			case HNLEPPBJLBO.eGlassUI:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("Ui/Glass");
				break;
			case HNLEPPBJLBO.eShadow:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("Shadow/Shadow");
				break;
			case HNLEPPBJLBO.eArrowLine:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/ArrowLine");
				break;
			case HNLEPPBJLBO.eArrowMagiLine:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/ArrowLine_Magi");
				break;
			case HNLEPPBJLBO.eBlur:
				CKKAHJNIJIA[(int)FDHINIBGILE] = null;
				break;
			case HNLEPPBJLBO.eFluxayLine:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("Fluxay/Line");
				break;
			case HNLEPPBJLBO.eCharTransparent:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("BelowTransparent/CharTransparent");
				break;
			case HNLEPPBJLBO.eCharTransparentDZ:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("BelowTransparent/CharTransparent_dz");
				break;
			case HNLEPPBJLBO.eEnemyTransparent:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("BelowTransparent/EnemyTransparent");
				break;
			case HNLEPPBJLBO.eMoveLine:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/MoveLine");
				break;
			case HNLEPPBJLBO.eShineLine:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/ShineLine");
				break;
			case HNLEPPBJLBO.eShineLineQuad:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/ArrowLineQuad");
				break;
			case HNLEPPBJLBO.eEnvTransparent:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ObjectTransparent/EnvTrans");
				break;
			case HNLEPPBJLBO.eTranslateRole:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("Ghost/TranslateModel");
				break;
			case HNLEPPBJLBO.ePremoveRole:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("Ghost/PremoveModel");
				break;
			case HNLEPPBJLBO.eTargetLineHighlight:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/ArrowLine_add");
				break;
			case HNLEPPBJLBO.eTargetLineMagHighlight:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/ArrowLine_addMagi");
				break;
			case HNLEPPBJLBO.eTargetLineFriend:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/FriendArrowLine");
				break;
			case HNLEPPBJLBO.eTargetLineFriendHighlight:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/FriendArrowLine_add");
				break;
			case HNLEPPBJLBO.eSuppressFromHighlight:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/TempArrow_Red");
				break;
			case HNLEPPBJLBO.eSuppressToHighlight:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/TempArrow_Blue");
				break;
			case HNLEPPBJLBO.eUnattackLine:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/UnattackLine");
				break;
			case HNLEPPBJLBO.eWeakenLine:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/ArrowLine");
				break;
			case HNLEPPBJLBO.eWeakenUnattackLine:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/UnattackLine");
				break;
			case HNLEPPBJLBO.eEnemyWarning:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("EnemyWarning/holographic_material");
				break;
			case HNLEPPBJLBO.eAllEnemyAttack:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/AttackLine");
				break;
			case HNLEPPBJLBO.eHalfTransparent:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("Ghost/DZHalfTransparent");
				break;
			case HNLEPPBJLBO.eFriendSupportAttack:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/CoAttackLine");
				break;
			case HNLEPPBJLBO.eAttackFirstPlayer1:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/AttackLine_3");
				break;
			case HNLEPPBJLBO.eAttackFirstPlayer2:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/AttackLine_1");
				break;
			case HNLEPPBJLBO.eAttackFirstPlayer3:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/AttackLine_2");
				break;
			case HNLEPPBJLBO.eAttackFirstPlayer4:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/AttackLine_4");
				break;
			case HNLEPPBJLBO.eParasitism1:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("parasitism/wb_rg_parasitism1_500");
				break;
			case HNLEPPBJLBO.eParasitism2:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("parasitism/wb_rg_parasitism2_500");
				break;
			case HNLEPPBJLBO.eParasitism3:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("parasitism/wb_rg_parasitism3_500");
				break;
			case HNLEPPBJLBO.eMagicFiledUC1:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/Gridburn");
				break;
			case HNLEPPBJLBO.eMagicFiledUC2:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/Gridcorrosion");
				break;
			case HNLEPPBJLBO.eMagicFiledUC3:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/Gridfrosts");
				break;
			case HNLEPPBJLBO.eMagicFiledUC4:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/Gridlightning");
				break;
			case HNLEPPBJLBO.eMagicFiledUC5:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/Gridother");
				break;
			case HNLEPPBJLBO.eMagicFiledUC6:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("ArrowLine/Gridwater");
				break;
			case HNLEPPBJLBO.eFrostLightning1:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("None_TankColoured/Fx_TX_AegisMelee_lightning_401");
				break;
			case HNLEPPBJLBO.eFrostLightning2:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("None_TankColoured/Fx_TX_AegisMelee_water_401");
				break;
			case HNLEPPBJLBO.ePoisonGridLv1:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("parasitism/Grideffect_poison_cover1");
				break;
			case HNLEPPBJLBO.ePoisonGridLv2:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("parasitism/Grideffect_poison_cover2");
				break;
			case HNLEPPBJLBO.ePoisonGridLv3:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("parasitism/Grideffect_poison_cover3");
				break;
			case HNLEPPBJLBO.eEnemyMirror:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("Mityl/FX_MitylSSR01_enemy_2003");
				break;
			case HNLEPPBJLBO.eFreeze:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("Freeze/ice_freeze_5000");
				break;
			case HNLEPPBJLBO.eUAV:
				CKKAHJNIJIA[(int)FDHINIBGILE] = Singleton<JIHMNDGPNMF>.Instance.IJHPDJCCLJE("Kuro/c_KuroSSR01_slg_UAV_vfx");
				break;
			default:
				return null;
			}
		}
		return CKKAHJNIJIA[(int)FDHINIBGILE];
	}

	public static Texture KCIKIBJPKLK(PFAKDENFBHI ENECFPEAOLJ)
	{
		int num = 0;
		switch (ENECFPEAOLJ)
		{
		case PFAKDENFBHI.e1_right:
		case PFAKDENFBHI.e1_left:
		case PFAKDENFBHI.e1_back:
		case PFAKDENFBHI.e1_forward:
			num = 0;
			break;
		case PFAKDENFBHI.e2_forward_back:
		case PFAKDENFBHI.e2_left_right:
			num = 1;
			break;
		case PFAKDENFBHI.e2_left_forward:
		case PFAKDENFBHI.e2_left_back:
		case PFAKDENFBHI.e2_right_foward:
		case PFAKDENFBHI.e2_right_back:
			num = 2;
			break;
		case PFAKDENFBHI.e3_forward:
		case PFAKDENFBHI.e3_back:
		case PFAKDENFBHI.e3_left:
		case PFAKDENFBHI.e3_right:
			num = 3;
			break;
		case PFAKDENFBHI.e4_full:
			num = 4;
			break;
		}
		if (ODBLJPMJNEM[num] == null)
		{
			switch (num)
			{
			case 0:
				ODBLJPMJNEM[num] = Singleton<JIHMNDGPNMF>.Instance.LGBLGLBBLFM("mask_090_01.png");
				break;
			case 1:
				ODBLJPMJNEM[num] = Singleton<JIHMNDGPNMF>.Instance.LGBLGLBBLFM("mask_090_02.png");
				break;
			case 2:
				ODBLJPMJNEM[num] = Singleton<JIHMNDGPNMF>.Instance.LGBLGLBBLFM("mask_090_03.png");
				break;
			case 3:
				ODBLJPMJNEM[num] = Singleton<JIHMNDGPNMF>.Instance.LGBLGLBBLFM("mask_090_04.png");
				break;
			case 4:
				ODBLJPMJNEM[num] = Singleton<JIHMNDGPNMF>.Instance.LGBLGLBBLFM("mask_090.png");
				break;
			}
		}
		return ODBLJPMJNEM[num];
	}

	public static Font BLJCKNFEKNN(HJDPCFPPOFM GMDCGDEEDLK)
	{
		if ((int)GMDCGDEEDLK >= IOHMBFPIBFO.Length)
		{
			return null;
		}
		if (IOHMBFPIBFO[(int)GMDCGDEEDLK] == null)
		{
			switch (GMDCGDEEDLK)
			{
			case HJDPCFPPOFM.eNOTOSANSHANS_Bold:
				IOHMBFPIBFO[(int)GMDCGDEEDLK] = Singleton<JIHMNDGPNMF>.Instance.BDLOLCOEHLF("NOTOSANSHANS-Bold.otf");
				break;
			case HJDPCFPPOFM.eNOTOSANSHANS_MEDIUM:
				IOHMBFPIBFO[(int)GMDCGDEEDLK] = Singleton<JIHMNDGPNMF>.Instance.BDLOLCOEHLF("NOTOSANSHANS-MEDIUM.otf");
				break;
			case HJDPCFPPOFM.eDIN2014_Bold:
				IOHMBFPIBFO[(int)GMDCGDEEDLK] = Singleton<JIHMNDGPNMF>.Instance.BDLOLCOEHLF("DIN2014-Bold.ttf");
				break;
			default:
				return null;
			}
		}
		return IOHMBFPIBFO[(int)GMDCGDEEDLK];
	}

	public static Texture NEPNMLCOBMP(HICEHFOEPCO HDKHELILEPF)
	{
		if ((int)HDKHELILEPF >= ICNOGCDIEPH.Length)
		{
			return null;
		}
		if (ICNOGCDIEPH[(int)HDKHELILEPF] == null)
		{
			switch (HDKHELILEPF)
			{
			case HICEHFOEPCO.eFluxay:
				ICNOGCDIEPH[(int)HDKHELILEPF] = Singleton<JIHMNDGPNMF>.Instance.PMCMEMPGGBF("Fluxay/Fluxay.png");
				break;
			case HICEHFOEPCO.eFluxayLine:
				ICNOGCDIEPH[(int)HDKHELILEPF] = Singleton<JIHMNDGPNMF>.Instance.PMCMEMPGGBF("Fluxay/Fluxay_Line.png");
				break;
			case HICEHFOEPCO.eDisslove:
				ICNOGCDIEPH[(int)HDKHELILEPF] = Singleton<JIHMNDGPNMF>.Instance.PMCMEMPGGBF("DissolveTex/DissolveMain.png");
				break;
			case HICEHFOEPCO.eCelRamp:
				ICNOGCDIEPH[(int)HDKHELILEPF] = Singleton<JIHMNDGPNMF>.Instance.PMCMEMPGGBF("Ramp/rampMono_Skin01.png");
				break;
			case HICEHFOEPCO.eCelSpecRamp:
				ICNOGCDIEPH[(int)HDKHELILEPF] = Singleton<JIHMNDGPNMF>.Instance.PMCMEMPGGBF("Ramp/rampMono_StdSpec01.png");
				break;
			case HICEHFOEPCO.eStdRamp:
				ICNOGCDIEPH[(int)HDKHELILEPF] = Singleton<JIHMNDGPNMF>.Instance.PMCMEMPGGBF("Ramp/rampMono_Cloth01.png");
				break;
			case HICEHFOEPCO.eCharReflectionCube:
				ICNOGCDIEPH[(int)HDKHELILEPF] = Singleton<JIHMNDGPNMF>.Instance.PMCMEMPGGBF("EnvTex/Char_Reflection01.exr");
				break;
			default:
				return null;
			}
		}
		return ICNOGCDIEPH[(int)HDKHELILEPF];
	}

	public static void FOCHBCIPKBM()
	{
		for (int i = 0; i < CKKAHJNIJIA.Length; i++)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CKKAHJNIJIA[i]);
			CKKAHJNIJIA[i] = null;
		}
		for (int j = 0; j < ICNOGCDIEPH.Length; j++)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ICNOGCDIEPH[j]);
			ICNOGCDIEPH[j] = null;
		}
		for (int k = 0; k < IOHMBFPIBFO.Length; k++)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(IOHMBFPIBFO[k]);
			IOHMBFPIBFO[k] = null;
		}
	}

	public APEBDBONLFN()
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
}
