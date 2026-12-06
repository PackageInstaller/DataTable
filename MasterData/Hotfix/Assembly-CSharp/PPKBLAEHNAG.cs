using System.Collections.Generic;
using CommonFrameWork;
using Lobby.World;
using LogEngine;
using UnityEngine;

public class PPKBLAEHNAG : ADGOOKJEIPP
{
	public KOALNCOOKKG ELMFNGIGAFA;

	private KODADNOCELN OPGENCPCLNB;

	private bool DABLMMPKPNA;

	private Transform AKFDILDLIAA;

	public override void Update()
	{
		base.Update();
		if (OPGENCPCLNB != null && OPGENCPCLNB.DDJOICBAOMO() && ELMFNGIGAFA != null && Singleton<KCCEOAPFOEH>.Instance.KPNPBMFEDGA(ELMFNGIGAFA.FCPGFIFHLFO) && (!DABLMMPKPNA || GNMIAOEJPMB()))
		{
			PHGOAMJKHEP(JMIBAFKJDJF: true);
		}
		else
		{
			PHGOAMJKHEP(JMIBAFKJDJF: false);
		}
	}

	public PPKBLAEHNAG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCE*/;
	}

	public void FNHOIPPPNIL(string JOKMLKMJMFD)
	{
		if (AKFDILDLIAA != null)
		{
			UIRedPointWatcher.FNHOIPPPNIL(AKFDILDLIAA, JOKMLKMJMFD);
		}
	}

	private bool GNMIAOEJPMB()
	{
		KIFAHDCJPML kIFAHDCJPML = OPGENCPCLNB.JNDFOMBONDE;
		if (kIFAHDCJPML == null)
		{
			return false;
		}
		return BMJJNJKOHMM.DFHBADPIPPG(kIFAHDCJPML).Count > 0;
	}

	public void LPGHBBNLIFA(KOALNCOOKKG ELMFNGIGAFA)
	{
		this.ELMFNGIGAFA = ELMFNGIGAFA;
		Transform transform = ELMFNGIGAFA.GBNCDMBLKMC().transform.Find("InteractPoint");
		foreach (KODADNOCELN item in ELMFNGIGAFA.MDDAAOBADCH)
		{
			KODADNOCELN kODADNOCELN = (OPGENCPCLNB = item);
			bool flag = false;
			List<AGHCPJJAOJM> list = kODADNOCELN.JDCNJBCDKIP;
			for (int i = 0; i < list.Count; i++)
			{
				AGHCPJJAOJM aGHCPJJAOJM = list.get_Item(i);
				if (aGHCPJJAOJM == null || aGHCPJJAOJM.IEPJMIFCGBD == 0)
				{
					continue;
				}
				if (transform == null)
				{
					LoggerHelper.Error($"家具配置显示交互点图标，但找不到InteractPoint挂点，furnitureId：{ELMFNGIGAFA.FCPGFIFHLFO}，interactType：{aGHCPJJAOJM.ELICMKOKKFL}");
					continue;
				}
				if (aGHCPJJAOJM.IEPJMIFCGBD == 1)
				{
					GameObject gameObject = KPMGEOGIKLJ("Assets/_UI/Lobby/LobbyFurnitureInterSItem.prefab", transform, Vector3.zero);
					PNHNJFFIMLP(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.NJJPFLNOOFC);
					Transform transform2 = gameObject.transform.Find("GrpNormal");
					Transform transform3 = gameObject.transform.Find("GrpCp");
					bool flag2 = aGHCPJJAOJM.ELICMKOKKFL == 601;
					transform2.KJKHOEOBEPE(!flag2);
					transform3.KJKHOEOBEPE(flag2);
					if (flag2)
					{
						AKFDILDLIAA = transform3.transform.Find("RedPoint");
					}
					else
					{
						AKFDILDLIAA = transform2.transform.Find("RedPoint");
					}
					if (AKFDILDLIAA != null)
					{
						UICommonContainer component = AKFDILDLIAA.GetComponent<UICommonContainer>();
						if (component != null)
						{
							GameObject gameObject2 = component.HFMJBAMEBMN();
							if (gameObject2 != null)
							{
								KBEBLHEANKM.CKHENGIOEJI(gameObject2.transform, KBEBLHEANKM.FPNKAKCJJOI);
							}
						}
						AKFDILDLIAA.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
				}
				else if (aGHCPJJAOJM.IEPJMIFCGBD == 2)
				{
					GameObject gameObject3 = KPMGEOGIKLJ("Assets/_UI/Lobby/LobbyFurnitureInterItem.prefab", transform, Vector3.zero);
					PNHNJFFIMLP(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.NJJPFLNOOFC);
					Transform transform4 = gameObject3.transform.Find("Root/Img_Icon");
					if (transform4 != null)
					{
						transform4.GetComponent<SpriteRenderer>().sprite = APCFNMEIDEM.PLFANNNABBO(aGHCPJJAOJM.LPMCEFCPOFN);
					}
					Transform transform5 = gameObject3.transform.Find("Root/Img_Icon/Img_IconLine");
					if (transform5 != null)
					{
						transform5.GetComponent<SpriteRenderer>().sprite = APCFNMEIDEM.PLFANNNABBO(aGHCPJJAOJM.LPMCEFCPOFN);
					}
					Transform transform6 = gameObject3.transform.Find("Root/Img_IconShadow");
					if (transform6 != null)
					{
						transform6.GetComponent<SpriteRenderer>().sprite = APCFNMEIDEM.PLFANNNABBO(aGHCPJJAOJM.LPMCEFCPOFN);
					}
				}
				flag = true;
				DABLMMPKPNA = aGHCPJJAOJM.ELICMKOKKFL == 601;
				break;
			}
			if (flag)
			{
				break;
			}
		}
		if (OPGENCPCLNB != null)
		{
			OPGENCPCLNB.ELGNHCHIAOF(this);
		}
	}
}
