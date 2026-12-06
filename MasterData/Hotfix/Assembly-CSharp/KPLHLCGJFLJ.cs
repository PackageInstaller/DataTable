using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KPLHLCGJFLJ
{
	private KGMCKCGNLHH LICFINCJPOL;

	private RectTransform EDOGGLLBNCF;

	private Vector2 MKEMAJFGGCH = new Vector2(150f, 150f);

	private Vector3 ELAKKIFFIEP = Vector3.zero;

	private EMFFNKCBGJB PJFFJNOPMNC;

	private RectTransform JPOKDPCDPFM;

	private Vector3 NJBACHKEBBD = Vector3.zero;

	private const int NNGJCJCCONJ = 3;

	private const float NMPEKDDBBOG = 2f;

	private int NAALIEBDJFD;

	private float KKNOHFMOLMF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image HENCOHLCFPG;

	private RectTransform IBGHIAEDABF;

	private void BIJOFPKIIKA()
	{
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.HMFAGAIFKNI<HDOBCHJAKAO>() || LICFINCJPOL == null || LICFINCJPOL.CNLMPCFIHMD.MEOBLINMHAE == 1 || LICFINCJPOL.PFHPKCEANMK != KGMCKCGNLHH.LJHICHKABBF.InProgress)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		var (flag, flag2) = DDENIJADGMB(EDOGGLLBNCF, ELAKKIFFIEP);
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.KIAFHMOCHGL(LICFINCJPOL.CNLMPCFIHMD.FDDMBOMMIPI))
		{
			AGHHMENBCAK(IDJOLHPECMD: true);
			return;
		}
		bool flag3 = (LICFINCJPOL.PMIMGMNDPCG != null && LICFINCJPOL.PMIMGMNDPCG.HFMANEFAIDP()) || (LICFINCJPOL.AIDIDKCIKEC != null && LICFINCJPOL.AIDIDKCIKEC.HFMANEFAIDP());
		bool flag4 = (LICFINCJPOL.PMIMGMNDPCG != null && LICFINCJPOL.PMIMGMNDPCG.OAALJJIPACC) || (LICFINCJPOL.AIDIDKCIKEC != null && LICFINCJPOL.AIDIDKCIKEC.OAALJJIPACC);
		AGHHMENBCAK(!flag4 && ((flag | flag2) || !flag3));
	}

	public KPLHLCGJFLJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void GHDJNLEFLLB(KGMCKCGNLHH LICFINCJPOL, RectTransform EDOGGLLBNCF)
	{
		PJFFJNOPMNC = EMFFNKCBGJB.Quest;
		this.LICFINCJPOL = LICFINCJPOL;
		this.EDOGGLLBNCF = EDOGGLLBNCF;
		ELAKKIFFIEP = new Vector3((float)LICFINCJPOL.INNBNOIPPKJ.BNIGNOEECPP[0], (float)LICFINCJPOL.INNBNOIPPKJ.BNIGNOEECPP[1], (float)LICFINCJPOL.INNBNOIPPKJ.BNIGNOEECPP[2]);
		string pPLJJKBFGDO = "";
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			pPLJJKBFGDO = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(521L).LPMCEFCPOFN;
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			FCHBBIOKNLE dataById = LKPKEOCIFAI.LPIFMKDHAAG.GetDataById(LICFINCJPOL.HLONONMPEDJ);
			PGHHLLCJJJH dataById2 = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(dataById.HBAMABIFEIL);
			pPLJJKBFGDO = "Lobby_Inter_" + dataById2.DJHKCIMONGH + "_M";
		}
		HENCOHLCFPG.sprite = APCFNMEIDEM.PLFANNNABBO(pPLJJKBFGDO);
	}

	private (bool, bool) DDENIJADGMB(RectTransform GBKJPEKJALF, Vector3 HIBJHKBGELE)
	{
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		if (camera == null)
		{
			return (false, false);
		}
		Vector3 vector = camera.WorldToScreenPoint(HIBJHKBGELE);
		bool flag = vector.z < 0f;
		if (flag)
		{
			Vector2 vector2 = new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f);
			vector.x = vector2.x + (vector2.x - vector.x);
			vector.y = vector2.y + (vector2.y - vector.y);
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(GBKJPEKJALF, vector, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
		Rect rect = GBKJPEKJALF.rect;
		Vector2 vector3 = new Vector2(rect.width * 0.5f, rect.height * 0.5f) - MKEMAJFGGCH;
		bool num = Mathf.Abs(localPoint.x) > vector3.x || Mathf.Abs(localPoint.y) > vector3.y;
		if (num | flag)
		{
			float a = vector3.x / Mathf.Abs(localPoint.x);
			float b = vector3.y / Mathf.Abs(localPoint.y);
			float num2 = Mathf.Min(a, b);
			Vector2 vector4 = localPoint * num2;
			IIOABMACGMK.transform.localPosition = vector4;
			if (IBGHIAEDABF != null)
			{
				IBGHIAEDABF.KJKHOEOBEPE(JLDANEKNAAH: true);
				IBGHIAEDABF.right = localPoint.normalized;
			}
		}
		else
		{
			IIOABMACGMK.transform.localPosition = localPoint;
			if (IBGHIAEDABF != null)
			{
				IBGHIAEDABF.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		return (num, flag);
	}

	public void Update()
	{
		if (PJFFJNOPMNC == EMFFNKCBGJB.Quest)
		{
			BIJOFPKIIKA();
		}
		else if (PJFFJNOPMNC == EMFFNKCBGJB.Cleanliness)
		{
			EAGPCAMFKPA();
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void EAGPCAMFKPA()
	{
		if (NJBACHKEBBD == Vector3.zero && NAALIEBDJFD < 3)
		{
			KKNOHFMOLMF += Time.deltaTime;
			if (KKNOHFMOLMF >= 2f)
			{
				KKNOHFMOLMF = 0f;
				NAALIEBDJFD++;
				NJBACHKEBBD = Singleton<BKEHAFOPMIA>.Instance.BHLEINJEGBP();
			}
		}
		bool flag = false;
		BPFLPEPFCEE mOJJDDMMIGE = Singleton<BKEHAFOPMIA>.Instance.MOJJDDMMIGE;
		if (mOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Vitality)
		{
			if (LKPKEOCIFAI.LHPBCFMNOPJ.GetDataById(mOJJDDMMIGE.EGMMPPMFOHG).FDKMFJFIDEI.Count > 0)
			{
				flag = true;
			}
		}
		else if (mOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Cleanliness && LKPKEOCIFAI.DKNCNJIBOGH.GetDataById(mOJJDDMMIGE.OMLLHNECHED).MEOBLINMHAE != 3)
		{
			flag = true;
		}
		(bool, bool) tuple = DDENIJADGMB(JPOKDPCDPFM, NJBACHKEBBD);
		bool item = tuple.Item1;
		bool item2 = tuple.Item2;
		NDGPLFNJGMJ nDGPLFNJGMJ = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.OJIKMCPEDGH;
		bool flag2 = nDGPLFNJGMJ?.HFMANEFAIDP() ?? false;
		bool flag3 = nDGPLFNJGMJ?.OAALJJIPACC ?? false;
		if (mOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Vitality)
		{
			AGHHMENBCAK(flag && !flag3 && ((item | item2) || !flag2));
		}
		else if (mOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Cleanliness)
		{
			AGHHMENBCAK(flag && (item | item2));
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void ICMLCNPFLAB(RectTransform EDOGGLLBNCF)
	{
		PJFFJNOPMNC = EMFFNKCBGJB.Cleanliness;
		JPOKDPCDPFM = EDOGGLLBNCF;
		if (Singleton<BKEHAFOPMIA>.Instance.MOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Cleanliness)
		{
			HENCOHLCFPG.sprite = APCFNMEIDEM.PLFANNNABBO("Lobby_Inter_Durability_01_M");
		}
		else
		{
			HENCOHLCFPG.sprite = APCFNMEIDEM.PLFANNNABBO("Lobby_Inter_DailyHeatTrace_M");
		}
		NJBACHKEBBD = Singleton<BKEHAFOPMIA>.Instance.BHLEINJEGBP();
		NAALIEBDJFD = 0;
		KKNOHFMOLMF = 0f;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HENCOHLCFPG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Mark1");
		IBGHIAEDABF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ArrowAirection");
	}
}
