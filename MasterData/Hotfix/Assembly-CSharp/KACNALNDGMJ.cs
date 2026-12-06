using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KACNALNDGMJ : LAFHHMMEIFI
{
	private List<IOHHNMENFJD> JEHDDLLNDOP = new List<IOHHNMENFJD>();

	private bool MBLPAOPKIGD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private ScrollListChild MLFEFOEBGHP;

	private ScrollRect JANNAICKDJP;

	private Image GBPKIOJKBPO;

	private Image DHAIJNHGOKM;

	private Image OIIBGJOGPKD;

	private void BBAHFHJFANH()
	{
		if (IIOABMACGMK == null)
		{
			return;
		}
		Singleton<MLNAEGGEIGI>.Instance.PBJKCNJGDMP(FNGJOOCFPDL, out var INGDNGOJBEE, out var APEJLAGPNBJ);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.DGLNCNNFAGD.GetDataById(FNGJOOCFPDL).BJHIGAPDGBP;
		JANNAICKDJP.enabled = repeatedField.Count > 7;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num = repeatedField[i];
			IDHAOOPBNPL dataById = LKPKEOCIFAI.OBKMHBMKKKP.GetDataById(num);
			if (i >= JEHDDLLNDOP.Count)
			{
				IOHHNMENFJD item = new IOHHNMENFJD(MLFEFOEBGHP.GHHMGPGKEBD());
				JEHDDLLNDOP.Add(item);
			}
			IOHHNMENFJD iOHHNMENFJD = JEHDDLLNDOP.get_Item(i);
			iOHHNMENFJD.PKBKGFGNFBL(FNGJOOCFPDL, dataById, INGDNGOJBEE, APEJLAGPNBJ);
			iOHHNMENFJD.ELGBDMANPHM(KDPEEOEGMLB);
		}
		JEHDDLLNDOP.Sort((IOHHNMENFJD a, IOHHNMENFJD b) => a.MHKCMOAAGHP().CompareTo(b.MHKCMOAAGHP()));
		for (int num2 = 0; num2 < JEHDDLLNDOP.Count; num2++)
		{
			JEHDDLLNDOP.get_Item(num2).IGPGPFPFPKL()?.SetAsLastSibling();
		}
		PCELLLIMCDJ();
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MLFEFOEBGHP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_RewardList");
		JANNAICKDJP = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScroll_Reward");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		DHAIJNHGOKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg");
		OIIBGJOGPKD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DownLine");
	}

	public KACNALNDGMJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		OHFINPJHGHO();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void LIDGPDFIAII(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, BBAHFHJFANH);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		KBGJHDGKDMN dataById2 = LKPKEOCIFAI.LKPHMDPDHBK.GetDataById(FNGJOOCFPDL);
		if (dataById2 != null && !MFOJJCADFLK.FNGCCMMKDEK(dataById2.HOLIGFLIEDK))
		{
			GBPKIOJKBPO.sprite = APCFNMEIDEM.DJPIJMGCPPB("Activity/SignIn/" + dataById2.HOLIGFLIEDK);
		}
		if (dataById2 != null && !MFOJJCADFLK.FNGCCMMKDEK(dataById2.AEMMHPNFGIK) && DHAIJNHGOKM != null)
		{
			DHAIJNHGOKM.color = OGHFECDKBND.JPDCCPKBBJJ(dataById2.AEMMHPNFGIK);
		}
		if (dataById2 != null && !MFOJJCADFLK.FNGCCMMKDEK(dataById2.EPOKELEOEAB) && OIIBGJOGPKD != null)
		{
			OIIBGJOGPKD.color = OGHFECDKBND.JPDCCPKBBJJ(dataById2.EPOKELEOEAB);
		}
		BBAHFHJFANH();
	}

	private void KDPEEOEGMLB()
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<MLNAEGGEIGI>.Instance.KACEHGJNFHL(FNGJOOCFPDL, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, BBAHFHJFANH);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	private void PCELLLIMCDJ()
	{
		if (JEHDDLLNDOP.Count == 0 || JANNAICKDJP == null)
		{
			return;
		}
		IOHHNMENFJD iOHHNMENFJD = JEHDDLLNDOP.get_Item(JEHDDLLNDOP.Count - 1);
		RectTransform viewport = JANNAICKDJP.viewport;
		RectTransform component = iOHHNMENFJD.IIOABMACGMK.GetComponent<RectTransform>();
		if (component == null)
		{
			return;
		}
		Vector3[] array = new Vector3[4];
		component.GetWorldCorners(array);
		Vector3[] array2 = array;
		foreach (Vector3 worldPoint in array2)
		{
			Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, worldPoint);
			if (!RectTransformUtility.RectangleContainsScreenPoint(viewport, screenPoint, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA))
			{
				JANNAICKDJP.enabled = true;
				break;
			}
		}
	}
}
