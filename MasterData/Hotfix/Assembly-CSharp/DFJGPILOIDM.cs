using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DFJGPILOIDM
{
	[CompilerGenerated]
	private sealed class PAJNGGGFCKP
	{
		public bool[] segAllOwned;

		internal bool MMPGKGBKICD(int i)
		{
			return segAllOwned[i];
		}

		public PAJNGGGFCKP()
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

	private readonly List<NIKAAOMAKHL> FPHMONFFNBO = new List<NIKAAOMAKHL>();

	private LDLDDKKCPLH AEMNBFLDPLA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JNIFLDMOINM;

	private RectTransform MMAPLBCEKMD;

	private RectTransform IHINNJABGEC;

	private ScrollListChild ONAFCKGHDDA;

	private Text BBOANNPMDAB;

	private RectTransform NFBLMKHLNKL;

	private Button CEHKHDKNMLA;

	private RectTransform FLNCOKNAHDC;

	private ScrollListChild MKIOMDKOLNP;

	private void NBOEEFNNIPB(GameObject ILBHDFODPJI)
	{
		if (AEMNBFLDPLA != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDesDialog, new BJMPNDLOEEC.DIMKBJHJAPF
			{
				GOLAOIABNFD = HOMJKCMHFCE.OEFJKLGKDEC(260438),
				NGKDJOAJPGD = AEMNBFLDPLA.NDNLKANMBJF().MAMGEMHFCBL.EFBNCCHMFCE,
				DCFNHFMNHBD = false
			});
		}
	}

	private void CAMEAJNANIM()
	{
		foreach (NIKAAOMAKHL item in FPHMONFFNBO)
		{
			item.MHEEICBDOEE();
		}
		FPHMONFFNBO.Clear();
		MKIOMDKOLNP.PNIJEOPHBEE();
	}

	public void PKBKGFGNFBL(LDLDDKKCPLH AEMNBFLDPLA)
	{
		this.AEMNBFLDPLA = AEMNBFLDPLA;
		if (AEMNBFLDPLA == null)
		{
			return;
		}
		JNIFLDMOINM.text = AEMNBFLDPLA.JNKJGPLPKNN;
		if (AEMNBFLDPLA.HNBNOGKEIIL.Count <= 0)
		{
			LoggerHelper.Error($"商品{AEMNBFLDPLA.IHCHOJFOAAJ}没有配置任何可获得的商品");
			return;
		}
		uint iMJMMNPMIEH = (uint)AEMNBFLDPLA.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH;
		CNDLNOCNNAM dataById = LKPKEOCIFAI.PPNMBKEDGLO.GetDataById(iMJMMNPMIEH);
		if (dataById == null)
		{
			LoggerHelper.Error($"无效的道具id({iMJMMNPMIEH}), 检查CollectionDrop表配置");
			return;
		}
		List<List<uint>> jNGOIFILJIC = dataById.LMNFHLNBNOA();
		bool flag = BCMINPOLPLP(jNGOIFILJIC);
		BJGEOALKPLE(flag);
		NFHLEADJAGD(dataById, jNGOIFILJIC);
		if (flag)
		{
			IOPGFEIGPGH(dataById);
		}
	}

	private bool BCMINPOLPLP(List<List<uint>> JNGOIFILJIC)
	{
		if (JNGOIFILJIC == null || JNGOIFILJIC.Count == 0)
		{
			return false;
		}
		foreach (List<uint> item in JNGOIFILJIC)
		{
			if (item == null)
			{
				continue;
			}
			foreach (uint item2 in item)
			{
				if (!PLNOKHGIEKN.NJHAMCIFKAG(item2))
				{
					return false;
				}
			}
		}
		return true;
	}

	private void NFHLEADJAGD(CNDLNOCNNAM OHOBGIGFMNL, List<List<uint>> JNGOIFILJIC)
	{
		PAJNGGGFCKP CS_0024_003C_003E8__locals5 = new PAJNGGGFCKP();
		CAMEAJNANIM();
		if (JNGOIFILJIC == null || JNGOIFILJIC.Count == 0)
		{
			return;
		}
		int count = JNGOIFILJIC.Count;
		CS_0024_003C_003E8__locals5.segAllOwned = new bool[count];
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			CS_0024_003C_003E8__locals5.segAllOwned[i] = FBGBGOMLINB(JNGOIFILJIC.get_Item(i));
			if (!CS_0024_003C_003E8__locals5.segAllOwned[i])
			{
				num += OHOBGIGFMNL.HDKGEEBGIKJ(i);
			}
		}
		foreach (int item in (from num3 in Enumerable.Range(0, count)
			orderby CS_0024_003C_003E8__locals5.segAllOwned[num3]
			select num3).ToList())
		{
			int num2 = ((!CS_0024_003C_003E8__locals5.segAllOwned[item]) ? OHOBGIGFMNL.HDKGEEBGIKJ(item) : 0);
			float gEMMDGOPGKM = ((num > 0) ? ((float)num2 * 100f / (float)num) : 0f);
			NIKAAOMAKHL nIKAAOMAKHL = new NIKAAOMAKHL(MKIOMDKOLNP.JBJILGPFMHJ());
			nIKAAOMAKHL.MDIOMBNPLAJ(JNGOIFILJIC.get_Item(item));
			nIKAAOMAKHL.DFLDGHIOPJJ(gEMMDGOPGKM);
			FPHMONFFNBO.Add(nIKAAOMAKHL);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public DFJGPILOIDM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(CEHKHDKNMLA).onClick = NBOEEFNNIPB;
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(CEHKHDKNMLA).onClick = null;
		ONAFCKGHDDA.PNIJEOPHBEE();
		CAMEAJNANIM();
	}

	private void IOPGFEIGPGH(CNDLNOCNNAM OHOBGIGFMNL)
	{
		ONAFCKGHDDA.PNIJEOPHBEE();
		if (OHOBGIGFMNL.MNNFFFJEJJK == null || OHOBGIGFMNL.MNNFFFJEJJK.Count == 0)
		{
			return;
		}
		string text = null;
		foreach (KeyValuePair<uint, uint> item in OHOBGIGFMNL.MNNFFFJEJJK)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO((int)item.Key);
			if (oIJFLKHENML != null)
			{
				if (text == null)
				{
					text = oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE;
				}
				new MJHJCPICCOD(ONAFCKGHDDA.JBJILGPFMHJ()).AGBIEHDPONB(oIJFLKHENML, (int)item.Value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			}
		}
		BBOANNPMDAB.text = HOMJKCMHFCE.OEFJKLGKDEC(260441, text);
	}

	private void BJGEOALKPLE(bool LAMDGDGGLNH)
	{
		MMAPLBCEKMD.KJKHOEOBEPE(LAMDGDGGLNH);
		IHINNJABGEC.KJKHOEOBEPE(LAMDGDGGLNH);
		NFBLMKHLNKL.KJKHOEOBEPE(JLDANEKNAAH: true);
		FLNCOKNAHDC.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private bool FBGBGOMLINB(List<uint> OCMBBOHMIPN)
	{
		if (OCMBBOHMIPN == null || OCMBBOHMIPN.Count == 0)
		{
			return false;
		}
		foreach (uint item in OCMBBOHMIPN)
		{
			if (!PLNOKHGIEKN.NJHAMCIFKAG(item))
			{
				return false;
			}
		}
		return true;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		MMAPLBCEKMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AllReceiveTips");
		IHINNJABGEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AllReceiveRewards");
		ONAFCKGHDDA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_AllReceiveRewards");
		BBOANNPMDAB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AllReceiveTips");
		NFBLMKHLNKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RandomRewardTips");
		CEHKHDKNMLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RandomRewardHelper");
		FLNCOKNAHDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RandomPossibility");
		MKIOMDKOLNP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_RandomPossibility");
	}
}
