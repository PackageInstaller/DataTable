using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FHKMLCPKHBB
{
	[CompilerGenerated]
	private sealed class HNIFNDCNBGK
	{
		public DJINAHNHCPP data;

		public HNIFNDCNBGK()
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

		internal void IONALCKIEOG(GameObject gameObj)
		{
			Debug.Log($"打开子成就列表，父achievement_id：{data.MBLOAALJMJH}");
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIQuestAchievementInfoDialog, data.MBLOAALJMJH);
		}
	}

	private List<MJHJCPICCOD> AOKBLENKION = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ACHMCPDFFNM;

	private Text ALECGJNLLNK;

	private Text EGGFMCMCMOK;

	private Text AEAEMNGPIFA;

	private GFButton CLGCPGOHAND;

	private Button NMLEDDFACCG;

	private ScrollListChild KOAOKFEEHHA;

	private Image DFPALKFMADL;

	private RectTransform HJACHMMDFAL;

	private RectTransform GMJGMENDLDL;

	private RectTransform KKMMGECEJFO;

	private RectTransform BEGAAGOCPOH;

	private RectTransform BGEIEBECFHN;

	private RectTransform EDKBGHAIHEI;

	private RectTransform HLPHBIFMDFN;

	public FHKMLCPKHBB(Transform NMMILDIJDLE)
	{
		ScrollListChild component = NMMILDIJDLE.GetComponent<ScrollListChild>();
		if (!(component == null) && !(component.childItem == null))
		{
			GameObject gameObject = Object.Instantiate(component.childItem.gameObject);
			CABFAEFNFJI(gameObject.transform);
			if (NMMILDIJDLE != null)
			{
				MHCKECCEIAH.AEADHDGMMFL(gameObject, NMMILDIJDLE.gameObject);
			}
			AOKBLENKION = new List<MJHJCPICCOD>();
		}
	}

	public void GCOIBHGFMOC()
	{
		if (AOKBLENKION != null)
		{
			for (int i = 0; i < AOKBLENKION.Count; i++)
			{
				AOKBLENKION.get_Item(i)?.MHEEICBDOEE();
			}
			AOKBLENKION.Clear();
		}
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(DJINAHNHCPP DMLAAAJAFLL)
	{
		HNIFNDCNBGK CS_0024_003C_003E8__locals13 = new HNIFNDCNBGK();
		CS_0024_003C_003E8__locals13.data = DMLAAAJAFLL;
		if (CS_0024_003C_003E8__locals13.data != null)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(IIOABMACGMK, ECACABAAFDJ: true);
			ACHMCPDFFNM.text = CS_0024_003C_003E8__locals13.data.MOLMKCBPIAH.EFBNCCHMFCE;
			EGGFMCMCMOK.text = CS_0024_003C_003E8__locals13.data.LFGKLDPELDJ.EFBNCCHMFCE;
			HNPDKPBBNJF.BOCNBCKMHOI(KKMMGECEJFO, ECACABAAFDJ: false);
			HNPDKPBBNJF.BOCNBCKMHOI(NMLEDDFACCG, ECACABAAFDJ: false);
			HNPDKPBBNJF.BOCNBCKMHOI(GMJGMENDLDL, ECACABAAFDJ: false);
			int num = 0;
			foreach (KeyValuePair<uint, uint> item in CS_0024_003C_003E8__locals13.data.NLDIEBOKMDP)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.Key);
				if (oIJFLKHENML != null)
				{
					if (num < AOKBLENKION.Count)
					{
						AOKBLENKION.get_Item(num).AGBIEHDPONB(oIJFLKHENML, (int)item.Value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
					}
					else
					{
						MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HJACHMMDFAL, OCGOGGDCOFE: true);
						mJHJCPICCOD.AGBIEHDPONB(oIJFLKHENML, (int)item.Value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
						mJHJCPICCOD.HOODHEPCCMM.transform.SetAsLastSibling();
						AOKBLENKION.Add(mJHJCPICCOD);
					}
					HOMJKCMHFCE.OMFPOKKFHHO(item.Key);
					Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(AOKBLENKION.get_Item(num).HOODHEPCCMM.gameObject, oIJFLKHENML, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
					num++;
				}
			}
			bool flag = Singleton<MGBNOPPFPEK>.Instance.NKAOGMDPPCM(CS_0024_003C_003E8__locals13.data.IHCHOJFOAAJ);
			bool flag2 = Singleton<MGBNOPPFPEK>.Instance.ODJIFJANIJI(CS_0024_003C_003E8__locals13.data.IHCHOJFOAAJ);
			int num2 = Singleton<MGBNOPPFPEK>.Instance.EOCFLLHOMFK(CS_0024_003C_003E8__locals13.data.IHCHOJFOAAJ);
			uint num3 = (uint)num2;
			if (num3 == 0)
			{
				num3 = LKPKEOCIFAI.GKNDOBKDFHF.GetDataById(CS_0024_003C_003E8__locals13.data.MBLOAALJMJH)?.JANBCAGKDBA ?? 1;
			}
			if (flag)
			{
				DFPALKFMADL.fillAmount = 1f;
				if (flag2)
				{
					ALECGJNLLNK.text = $"<color=#384B52>{num3}/{num3}</color>";
					HNPDKPBBNJF.BOCNBCKMHOI(GMJGMENDLDL, ECACABAAFDJ: true);
					AEAEMNGPIFA.text = Singleton<MGBNOPPFPEK>.Instance.CMGFILEPHLK(CS_0024_003C_003E8__locals13.data.IHCHOJFOAAJ);
				}
				else
				{
					ALECGJNLLNK.text = $"<color=#f26c1c>{num3}/{num3}</color>";
					HNPDKPBBNJF.BOCNBCKMHOI(NMLEDDFACCG, ECACABAAFDJ: true);
				}
			}
			else
			{
				float num4 = Singleton<MGBNOPPFPEK>.Instance.EKKBJCPFCCJ(CS_0024_003C_003E8__locals13.data.IHCHOJFOAAJ);
				DFPALKFMADL.fillAmount = num4 / (float)num3;
				ALECGJNLLNK.text = $"<color=#384B52>{Mathf.FloorToInt(num4)}/{num3}</color>";
				HNPDKPBBNJF.BOCNBCKMHOI(KKMMGECEJFO, ECACABAAFDJ: true);
			}
			bool flag3 = num2 > 0;
			HNPDKPBBNJF.BOCNBCKMHOI(BEGAAGOCPOH, flag3);
			HNPDKPBBNJF.BOCNBCKMHOI(EDKBGHAIHEI, flag3);
			HNPDKPBBNJF.BOCNBCKMHOI(BGEIEBECFHN, !flag3);
			HNPDKPBBNJF.BOCNBCKMHOI(HLPHBIFMDFN, !flag3);
			if (!flag3)
			{
				return;
			}
			ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND);
			if (buttonEventTriggerListener != null)
			{
				buttonEventTriggerListener.onClick = (GameObject gameObj) =>
				{
					Debug.Log($"打开子成就列表，父achievement_id：{CS_0024_003C_003E8__locals13.data.MBLOAALJMJH}");
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIQuestAchievementInfoDialog, CS_0024_003C_003E8__locals13.data.MBLOAALJMJH);
				};
			}
		}
		else
		{
			HNPDKPBBNJF.BOCNBCKMHOI(IIOABMACGMK, ECACABAAFDJ: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Detail");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
		HJACHMMDFAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Item");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		KKMMGECEJFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotFinished");
		BEGAAGOCPOH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnDetail");
		BGEIEBECFHN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDecoNormal");
		EDKBGHAIHEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDeco");
		HLPHBIFMDFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpProgressBar");
	}

	public Button NBGAFOCMGCL()
	{
		return NMLEDDFACCG;
	}
}
