using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GHJAHBMLBML : global::IEHFMHJIOKH<(uint dungeonItemId, string text)>
{
	private Button LJKCDPGOGCF;

	private RectTransform JEDCPFPIGPG;

	private Image PGMOMBPCCEA;

	private Image EJODPAHDAGL;

	private Text ALECGJNLLNK;

	private GFButton MNEADCHPGHP;

	private Animator EOBHELMIIEL;

	private new RectTransform OCJJGAOBAFC;

	protected override void IBFLLHDMMKE()
	{
		Object.Destroy(OCJJGAOBAFC.gameObject);
		base.IBFLLHDMMKE();
	}

	public GHJAHBMLBML(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LJKCDPGOGCF = componentInChildren.GMBACJEEACH<Button>("mBtn_Plus");
		JEDCPFPIGPG = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Right");
		PGMOMBPCCEA = componentInChildren.GMBACJEEACH<Image>("mImage_ResRank");
		EJODPAHDAGL = componentInChildren.GMBACJEEACH<Image>("mImage_ResourceIcon");
		ALECGJNLLNK = componentInChildren.GMBACJEEACH<Text>("mText_Num");
		MNEADCHPGHP = componentInChildren.GMBACJEEACH<GFButton>("mBtn_SelfButton");
		EOBHELMIIEL = componentInChildren.GMBACJEEACH<Animator>("mAnimator");
		OCJJGAOBAFC = IIHMKDNGOAA;
		JEDCPFPIGPG.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		MHCKECCEIAH.DCCGIKDBLPO(MNEADCHPGHP).onClick = PHKMMPGAKNC;
	}

	private void PHKMMPGAKNC(GameObject PJIBLJBPEAO)
	{
		uint item = JPCDKDEOKMG.Item1;
		NLMJDPDDGON.JLKLAKGIIAK(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item), -1, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
	}

	public override void OOBMAFNFHCM()
	{
		uint item = JPCDKDEOKMG.Item1;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item);
		if (dataById != null)
		{
			EJODPAHDAGL.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.HJANMMINPGN);
			ALECGJNLLNK.text = JPCDKDEOKMG.Item2;
		}
	}
}
