using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class COKJOKKMHDA
{
	[CompilerGenerated]
	private sealed class EKDEJECACBA
	{
		public MAILIGGMICF playerData;

		public COKJOKKMHDA _003C_003E4__this;

		internal void KINHMCKOPAF(string s, UnityEngine.Object o, object arg3)
		{
			if (o != null)
			{
				GameObject gameObject = (GameObject)o;
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				if ((bool)component)
				{
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				}
				SkeletonGraphic component2 = gameObject.GetComponent<SkeletonGraphic>();
				if ((bool)component2)
				{
					component2.initialSkinName = (MFOJJCADFLK.FNGCCMMKDEK(playerData.HKABJEGPDIO) ? "default" : playerData.HKABJEGPDIO);
					component2.Initialize(overwrite: true);
				}
				MHCKECCEIAH.CDGBJPIFIIN(gameObject, _003C_003E4__this.KDNGDCHEIHO.gameObject);
				_003C_003E4__this.NNADKKIKKMM.Add(playerData.IHCHOJFOAAJ, component);
			}
			_003C_003E4__this.NNJEDNPPBFL(playerData.IHCHOJFOAAJ);
			if (_003C_003E4__this.BJEJOHFLHKP)
			{
				_003C_003E4__this.KMPDNKBNPNB.PADJHECFOCO(OMMJIBKJKGE.FEEJPOONKEC, EIJJJNEBLLN: true);
			}
		}

		public EKDEJECACBA()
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

	private Dictionary<uint, GFSpineUI> NNADKKIKKMM = new Dictionary<uint, GFSpineUI>();

	private MAILIGGMICF CLHMGKPGCAO;

	private List<Transform> BHOPNJHJGIG = new List<Transform>();

	private List<LuaBindingNew> NMLBLDIKKLI = new List<LuaBindingNew>();

	private Action<uint, COKJOKKMHDA> EMPPCMLDAAG;

	private GFSpineUI KMPDNKBNPNB;

	private bool BJEJOHFLHKP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text GFDGICNIDEC;

	private Text ANPABCMIHPI;

	private Text FJPMGMNGNFI;

	private GFButton FFMKONOGMHJ;

	private RectTransform ABILHHMEMPK;

	private RectTransform BICLGKPMBGO;

	private RectTransform EAMAENAGFLD;

	private LuaBindingNew GKFJBHGFDCF;

	private RectTransform KDNGDCHEIHO;

	private void NNJEDNPPBFL(uint IHCHOJFOAAJ)
	{
		foreach (KeyValuePair<uint, GFSpineUI> item in NNADKKIKKMM)
		{
			item.Value.gameObject.SetActive(item.Key == IHCHOJFOAAJ);
			if (item.Key == IHCHOJFOAAJ)
			{
				KMPDNKBNPNB = item.Value;
			}
		}
	}

	public void MHJLAIADGPA(MAILIGGMICF IOMJJOIODFH)
	{
		EKDEJECACBA CS_0024_003C_003E8__locals14 = new EKDEJECACBA();
		CS_0024_003C_003E8__locals14.playerData = IOMJJOIODFH;
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		if (NNADKKIKKMM.TryGetValue(CS_0024_003C_003E8__locals14.playerData.IHCHOJFOAAJ, out var _))
		{
			NNJEDNPPBFL(CS_0024_003C_003E8__locals14.playerData.IHCHOJFOAAJ);
			return;
		}
		Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(CS_0024_003C_003E8__locals14.playerData.ENLMGGLOEFO, (string s, UnityEngine.Object o, object arg3) =>
		{
			if (o != null)
			{
				GameObject gameObject = (GameObject)o;
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				if ((bool)component)
				{
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				}
				SkeletonGraphic component2 = gameObject.GetComponent<SkeletonGraphic>();
				if ((bool)component2)
				{
					component2.initialSkinName = (MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals14.playerData.HKABJEGPDIO) ? "default" : CS_0024_003C_003E8__locals14.playerData.HKABJEGPDIO);
					component2.Initialize(overwrite: true);
				}
				MHCKECCEIAH.CDGBJPIFIIN(gameObject, CS_0024_003C_003E8__locals14._003C_003E4__this.KDNGDCHEIHO.gameObject);
				CS_0024_003C_003E8__locals14._003C_003E4__this.NNADKKIKKMM.Add(CS_0024_003C_003E8__locals14.playerData.IHCHOJFOAAJ, component);
			}
			CS_0024_003C_003E8__locals14._003C_003E4__this.NNJEDNPPBFL(CS_0024_003C_003E8__locals14.playerData.IHCHOJFOAAJ);
			if (CS_0024_003C_003E8__locals14._003C_003E4__this.BJEJOHFLHKP)
			{
				CS_0024_003C_003E8__locals14._003C_003E4__this.KMPDNKBNPNB.PADJHECFOCO(OMMJIBKJKGE.FEEJPOONKEC, EIJJJNEBLLN: true);
			}
		});
	}

	public COKJOKKMHDA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = CKPMCCCGHCG;
	}

	private void EBMEEFOCLFK()
	{
		ABILHHMEMPK.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int i = 0; i < CLHMGKPGCAO.FNLEFMLEHNK; i++)
		{
			Transform transform = null;
			if (i >= BHOPNJHJGIG.Count)
			{
				transform = UnityEngine.Object.Instantiate(ABILHHMEMPK, BICLGKPMBGO);
				BHOPNJHJGIG.Add(transform);
			}
			else
			{
				transform = BHOPNJHJGIG.get_Item(i);
			}
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		for (int j = (int)CLHMGKPGCAO.FNLEFMLEHNK; j < BHOPNJHJGIG.Count; j++)
		{
			BHOPNJHJGIG.get_Item(j).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void ACOMPOALMKF()
	{
		GKFJBHGFDCF.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int i = 0; i < CLHMGKPGCAO.OBMPCABEPHF.Count; i++)
		{
			LuaBindingNew luaBindingNew = null;
			if (i >= NMLBLDIKKLI.Count)
			{
				luaBindingNew = UnityEngine.Object.Instantiate(GKFJBHGFDCF, EAMAENAGFLD);
				NMLBLDIKKLI.Add(luaBindingNew);
			}
			else
			{
				luaBindingNew = NMLBLDIKKLI.get_Item(i);
			}
			Text text = luaBindingNew.GMBACJEEACH<Text>("mText_Attribute");
			Image image = luaBindingNew.GMBACJEEACH<Image>("mImg_Color");
			ICEKBIKCAMH dataById = LKPKEOCIFAI.NKGAIFNBNEN.GetDataById(CLHMGKPGCAO.LCHEENAAGGA[i]);
			text.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			image.color = BJELBPNBMGF.JPDCCPKBBJJ(dataById.LFPLAOOIIHC);
			luaBindingNew.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		for (int j = CLHMGKPGCAO.OBMPCABEPHF.Count; j < NMLBLDIKKLI.Count; j++)
		{
			NMLBLDIKKLI.get_Item(j).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GFDGICNIDEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Speed");
		ANPABCMIHPI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Speed_1");
		FJPMGMNGNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Speed_2");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		ABILHHMEMPK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHP1");
		BICLGKPMBGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHPList");
		EAMAENAGFLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAttributeList");
		GKFJBHGFDCF = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mLua_Attribute");
		KDNGDCHEIHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineChr");
	}

	private void CKPMCCCGHCG(GameObject PJIBLJBPEAO)
	{
		EMPPCMLDAAG(CLHMGKPGCAO.BJHIGAPDGBP, this);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBOPPHBMCE(string KEDNIANDCPA)
	{
		if (KMPDNKBNPNB == null)
		{
			if (KEDNIANDCPA == OMMJIBKJKGE.FEEJPOONKEC)
			{
				BJEJOHFLHKP = true;
			}
		}
		else
		{
			KMPDNKBNPNB.PADJHECFOCO(KEDNIANDCPA, EIJJJNEBLLN: true);
		}
	}

	public void ABDJHMBFMBN(bool NGADOECMJMP)
	{
		FFMKONOGMHJ.interactable = NGADOECMJMP;
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < BHOPNJHJGIG.Count; i++)
		{
			HNPDKPBBNJF.BGEOHDGJPOC(BHOPNJHJGIG.get_Item(i).gameObject);
		}
		BHOPNJHJGIG.Clear();
		for (int j = 0; j < NMLBLDIKKLI.Count; j++)
		{
			HNPDKPBBNJF.BGEOHDGJPOC(NMLBLDIKKLI.get_Item(j).gameObject);
		}
		foreach (KeyValuePair<uint, GFSpineUI> item in NNADKKIKKMM)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value.gameObject);
		}
		NMLBLDIKKLI.Clear();
		HNPDKPBBNJF.BGEOHDGJPOC(IIOABMACGMK);
	}

	public void PKBKGFGNFBL(uint GLMHFKJLMDP, Action<uint, COKJOKKMHDA> EMPPCMLDAAG)
	{
		CLHMGKPGCAO = LKPKEOCIFAI.AOPHEMDDPPC.GetDataById(GLMHFKJLMDP);
		DCLHIBHKHKB.text = CLHMGKPGCAO.LOFOELMBDBM.EFBNCCHMFCE;
		GFDGICNIDEC.text = CLHMGKPGCAO.BHPOIKAKNJE.EFBNCCHMFCE;
		ANPABCMIHPI.text = CLHMGKPGCAO.GNFKMFKDMGO.EFBNCCHMFCE;
		FJPMGMNGNFI.text = CLHMGKPGCAO.MKDONAPKNPG.EFBNCCHMFCE;
		this.EMPPCMLDAAG = EMPPCMLDAAG;
		EBMEEFOCLFK();
		ACOMPOALMKF();
		MHJLAIADGPA(CLHMGKPGCAO);
	}
}
