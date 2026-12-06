using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OJECNMKLLMC
{
	private uint IHGEBIICHPL;

	private AKBJJOPGJOK.FEOFIEENANJ NKHCEDNILOB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HPCEGINJOIE;

	private RectTransform KJJNMDDGAJL;

	private RectTransform NOOFIJHINNP;

	private RectTransform JKGFPEAMHJH;

	private Text MDPHBEDHNFI;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HPCEGINJOIE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LeftTabItemSelf");
		KJJNMDDGAJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftTabItemRedPoint");
		NOOFIJHINNP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLocked");
		JKGFPEAMHJH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgIcon");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
	}

	public void MAIFJPCNBGP(bool NMBFAHLNFFF)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 162 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ <= /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error near IL_0009: Unknown opcode: 0xAE*/;
	}

	private uint DICPOCMKLDM()
	{
		uint result = 0u;
		AKBJJOPGJOK.FEOFIEENANJ nKHCEDNILOB = NKHCEDNILOB;
		if (nKHCEDNILOB == AKBJJOPGJOK.FEOFIEENANJ.Record)
		{
			result = 14005u;
		}
		return result;
	}

	private void NGLHBMNGPCN()
	{
		if (IHGEBIICHPL != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(IHGEBIICHPL))
		{
			PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(LKPKEOCIFAI.KLJENOKHPAH.GetDataById(IHGEBIICHPL, ignoreEmpty: true)));
			return;
		}
		switch (NKHCEDNILOB)
		{
		case AKBJJOPGJOK.FEOFIEENANJ.Record:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPVPChallengeRecordDialog);
			break;
		case AKBJJOPGJOK.FEOFIEENANJ.Title:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPVPRankRewardDialog);
			break;
		}
	}

	public OJECNMKLLMC(Transform IIHMKDNGOAA, AKBJJOPGJOK.FEOFIEENANJ GGFKMNJJDLE)
	{
		NKHCEDNILOB = GGFKMNJJDLE;
		CABFAEFNFJI(IIHMKDNGOAA);
		IHGEBIICHPL = DICPOCMKLDM();
		if (IHGEBIICHPL < 0)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(NOOFIJHINNP, ECACABAAFDJ: true);
			HNPDKPBBNJF.BOCNBCKMHOI(JKGFPEAMHJH, ECACABAAFDJ: false);
			MDPHBEDHNFI.color = new Color(239f / 255f, 239f / 255f, 239f / 255f, 4f / 15f);
		}
		else
		{
			bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(IHGEBIICHPL);
			HNPDKPBBNJF.BOCNBCKMHOI(NOOFIJHINNP, !flag);
			HNPDKPBBNJF.BOCNBCKMHOI(JKGFPEAMHJH, flag);
			if (flag)
			{
				MDPHBEDHNFI.color = new Color(239f / 255f, 239f / 255f, 239f / 255f, 1f);
			}
			else
			{
				MDPHBEDHNFI.color = new Color(239f / 255f, 239f / 255f, 239f / 255f, 4f / 15f);
			}
		}
		MHCKECCEIAH.DCCGIKDBLPO(HPCEGINJOIE).onClick = (GameObject PJIBLJBPEAO) =>
		{
			NGLHBMNGPCN();
		};
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject PJIBLJBPEAO)
	{
		NGLHBMNGPCN();
	}

	public void LIECKMJFODD(bool IDJOLHPECMD)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 162 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ <= /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error near IL_0009: Unknown opcode: 0xAE*/;
	}
}
