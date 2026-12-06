using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class AMJCCKDFEOJ : CNCPOPCHHJH
{
	private Transform AGDFMIPGEHJ;

	private void DLINBHONOFN()
	{
		if (!(HLMOFAMOPEF == null))
		{
			return;
		}
		Transform kNPKFEEOGDJ = KKJNOCOJFFI.FMNOBCJOIOC.EDMBEPIGOKE(PIMILFHPNJI.NameplateNode);
		uint num = 0u;
		if (KKJNOCOJFFI.CJGMPBIJDOL == BMBAMAFMGMP.NPC && KKJNOCOJFFI.GHOANJEJADK == LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM)
		{
			num = 612u;
		}
		AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(num, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		if (dataById.IEPJMIFCGBD == 1)
		{
			GameObject gameObject = KPMGEOGIKLJ("Assets/_UI/Lobby/LobbyFurnitureInterSItem.prefab", kNPKFEEOGDJ, Vector3.zero);
			gameObject.name = $"LobbyModelNpcTopIcon_{KKJNOCOJFFI.GHOANJEJADK}";
			PNHNJFFIMLP(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.NJJPFLNOOFC);
			HLMOFAMOPEF = gameObject;
			Transform transform = gameObject.transform.Find("GrpNormal");
			Transform transform2 = gameObject.transform.Find("GrpCp");
			bool flag = dataById.ELICMKOKKFL == 601;
			transform.KJKHOEOBEPE(!flag);
			transform2.KJKHOEOBEPE(flag);
			Transform transform3 = transform.transform.Find("RedPoint");
			if (flag)
			{
				transform3 = transform2.transform.Find("RedPoint");
			}
			if (!(transform3 != null))
			{
				return;
			}
			UICommonContainer component = transform3.GetComponent<UICommonContainer>();
			if (component != null)
			{
				GameObject gameObject2 = component.HFMJBAMEBMN();
				if (gameObject2 != null)
				{
					KBEBLHEANKM.CKHENGIOEJI(gameObject2.transform, KBEBLHEANKM.FPNKAKCJJOI);
				}
			}
			transform3.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (KKJNOCOJFFI.GHOANJEJADK == LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM)
			{
				UIRedPointWatcher.FNHOIPPPNIL(AGDFMIPGEHJ, "Main/Lobby/MayLingTopIcon");
			}
		}
		else
		{
			if (dataById.IEPJMIFCGBD != 2)
			{
				return;
			}
			GameObject gameObject3 = KPMGEOGIKLJ("Assets/_UI/Lobby/LobbyFurnitureInterItem.prefab", kNPKFEEOGDJ, Vector3.zero);
			gameObject3.name = $"LobbyModelNpcTopIcon_{KKJNOCOJFFI.GHOANJEJADK}";
			PNHNJFFIMLP(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.NJJPFLNOOFC);
			HLMOFAMOPEF = gameObject3;
			Transform transform4 = gameObject3.transform.Find("Root/Img_Icon");
			if (transform4 != null)
			{
				transform4.GetComponent<SpriteRenderer>().sprite = APCFNMEIDEM.PLFANNNABBO(dataById.LPMCEFCPOFN);
			}
			Transform transform5 = gameObject3.transform.Find("Root/Img_Icon/Img_IconLine");
			if (transform5 != null)
			{
				transform5.GetComponent<SpriteRenderer>().sprite = APCFNMEIDEM.PLFANNNABBO(dataById.LPMCEFCPOFN);
			}
			Transform transform6 = gameObject3.transform.Find("Root/Img_IconShadow");
			if (transform6 != null)
			{
				transform6.GetComponent<SpriteRenderer>().sprite = APCFNMEIDEM.PLFANNNABBO(dataById.LPMCEFCPOFN);
			}
			Transform transform7 = gameObject3.transform.Find("root/RedPoint");
			if (!(transform7 != null))
			{
				return;
			}
			UICommonContainer component2 = transform7.GetComponent<UICommonContainer>();
			if (component2 != null)
			{
				GameObject gameObject4 = component2.HFMJBAMEBMN();
				if (gameObject4 != null)
				{
					KBEBLHEANKM.CKHENGIOEJI(gameObject4.transform, KBEBLHEANKM.FPNKAKCJJOI);
				}
			}
			transform7.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (KKJNOCOJFFI.GHOANJEJADK == LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM)
			{
				UIRedPointWatcher.FNHOIPPPNIL(AGDFMIPGEHJ, "Main/Lobby/MayLingTopIcon");
			}
		}
	}

	protected override Vector3 AGKFMNDFFLG()
	{
		return new Vector3(0f, 0.4f, 0f);
	}

	public override void LPGHBBNLIFA(GPDCPOHFKPD KKJNOCOJFFI)
	{
		base.LPGHBBNLIFA(KKJNOCOJFFI);
		if (!(KKJNOCOJFFI.FMNOBCJOIOC == null))
		{
			DLINBHONOFN();
			AHEBHOMJNII(IDJOLHPECMD: false);
		}
	}

	public override void Update()
	{
		base.Update();
		if (KKJNOCOJFFI.CJGMPBIJDOL == BMBAMAFMGMP.NPC && KKJNOCOJFFI.GHOANJEJADK == LKPKEOCIFAI.IHMIGPPBMCB.NAIKDNPFIOM)
		{
			AHEBHOMJNII(!Singleton<KILCFJOMFKF>.Instance.CPFDFBDLDFF() && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal);
		}
	}

	public void AHEBHOMJNII(bool IDJOLHPECMD)
	{
		PHGOAMJKHEP(IDJOLHPECMD);
	}
}
