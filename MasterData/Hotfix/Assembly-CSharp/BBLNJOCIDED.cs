using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class BBLNJOCIDED : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class HLHMDDLDCKO
	{
		public BBLNJOCIDED _003C_003E4__this;

		public string label;

		public List<int> ids;

		public HLHMDDLDCKO()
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

		internal void KKNMHKIMDCP()
		{
			_003C_003E4__this.NIGOHONHPOK(label, ids);
		}
	}

	private Button NAKHBCOODDE;

	private Button BAJFFCBJKGE;

	private Button HCGGJEMCGCB;

	private Transform AEAKPGKGFEJ;

	private Transform BNOCPBDPJLC;

	private Transform KLGHBELGIML;

	private Transform HMNFNGMMKEO;

	private GameObject KFCOFHFEMPM;

	private GameObject GEGHFKEMLMM;

	private GameObject MDAFMAMJDJD;

	private GameObject DNEMDIAIJJM;

	private Text MBIKIOFCCMH;

	private Text FABPIDCBIDK;

	private GameObject KPAGCGCFMIL;

	private GameObject HGIKIGGFKFI;

	private Button OHCKCAIDDAH;

	private Button GHJMKHKJDPD;

	public BBLNJOCIDED(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	[CompilerGenerated]
	private void HFJCJEFHFMH()
	{
		if (KPAGCGCFMIL != null)
		{
			KPAGCGCFMIL.SetActive(value: false);
		}
	}

	private void IEPJNGABBBD(GameObject PJIBLJBPEAO, string NKBLLIDEIHL, IReadOnlyList<int> ECIEEIFPAII)
	{
		HLHMDDLDCKO CS_0024_003C_003E8__locals7 = new HLHMDDLDCKO();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.label = NKBLLIDEIHL;
		Text componentInChildren = PJIBLJBPEAO.GetComponentInChildren<Text>();
		if (componentInChildren != null)
		{
			componentInChildren.text = CS_0024_003C_003E8__locals7.label;
		}
		if (ECIEEIFPAII == null || ECIEEIFPAII.Count == 0)
		{
			return;
		}
		Button component = PJIBLJBPEAO.GetComponent<Button>();
		if (!(component == null))
		{
			CS_0024_003C_003E8__locals7.ids = new List<int>(ECIEEIFPAII);
			component.onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.NIGOHONHPOK(CS_0024_003C_003E8__locals7.label, CS_0024_003C_003E8__locals7.ids);
			});
		}
	}

	private void NIGOHONHPOK(string NKBLLIDEIHL, IReadOnlyList<int> ECIEEIFPAII)
	{
		if (Singleton<OGNDAJIEOHA>.Instance?.APKALADMIMI == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL("当前没有可用的战斗场景");
			return;
		}
		foreach (int item in ECIEEIFPAII)
		{
			LNPADGHKLEF.GCCFPBKCMOI(StageSide.Player1, item, 1);
		}
		PDOCNHDPILG.DLPJCGHFIBL("已成功对player1阵营施加" + NKBLLIDEIHL + "食物效果");
	}

	protected override void FAGHHFMMNLH()
	{
		NAKHBCOODDE = DKLDMOIJKBG("TopBar/BackButton");
		if (NAKHBCOODDE != null)
		{
			NAKHBCOODDE.onClick.AddListener(() =>
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(30096, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			});
		}
		BAJFFCBJKGE = DKLDMOIJKBG("Middle/Left/Button");
		if (BAJFFCBJKGE != null)
		{
			BAJFFCBJKGE.onClick.AddListener(CJBCEOBMGHG);
		}
		Transform transform = FGHOGOPGPKH("Middle/Left/Scroll View/Viewport/Content");
		if (transform != null)
		{
			if (transform.childCount > 0)
			{
				Transform transform2 = (AEAKPGKGFEJ = transform.GetChild(0)).Find("Button");
				if (transform2 != null)
				{
					KFCOFHFEMPM = transform2.gameObject;
					KFCOFHFEMPM.SetActive(value: false);
				}
			}
			if (transform.childCount > 1)
			{
				Transform transform3 = (BNOCPBDPJLC = transform.GetChild(1)).Find("Button");
				if (transform3 != null)
				{
					GEGHFKEMLMM = transform3.gameObject;
					GEGHFKEMLMM.SetActive(value: false);
				}
			}
		}
		HCGGJEMCGCB = DKLDMOIJKBG("Middle/Right/Button");
		if (HCGGJEMCGCB != null)
		{
			HCGGJEMCGCB.onClick.AddListener(NJLIMLIFIGM);
		}
		Transform transform4 = FGHOGOPGPKH("Middle/Right/Scroll View/Viewport/Content");
		if (transform4 != null)
		{
			if (transform4.childCount > 0)
			{
				Transform transform5 = (KLGHBELGIML = transform4.GetChild(0)).Find("Button");
				if (transform5 != null)
				{
					MDAFMAMJDJD = transform5.gameObject;
					MDAFMAMJDJD.SetActive(value: false);
				}
			}
			if (transform4.childCount > 1)
			{
				Transform transform6 = (HMNFNGMMKEO = transform4.GetChild(1)).Find("Button");
				if (transform6 != null)
				{
					DNEMDIAIJJM = transform6.gameObject;
					DNEMDIAIJJM.SetActive(value: false);
				}
			}
		}
		MBIKIOFCCMH = EFLEEAPLPGK("Middle/LeftDetail/BuffDetail/Viewport/Content/Text");
		FABPIDCBIDK = EFLEEAPLPGK("Middle/RightDetail/BuffDetail/Viewport/Content/Text");
		KPAGCGCFMIL = FGHOGOPGPKH("Middle/LeftDetail")?.gameObject;
		HGIKIGGFKFI = FGHOGOPGPKH("Middle/RightDetail")?.gameObject;
		if (KPAGCGCFMIL != null)
		{
			KPAGCGCFMIL.SetActive(value: false);
		}
		if (HGIKIGGFKFI != null)
		{
			HGIKIGGFKFI.SetActive(value: false);
		}
		GHJMKHKJDPD = DKLDMOIJKBG("Middle/RightDetail/Button");
		if (GHJMKHKJDPD != null)
		{
			GHJMKHKJDPD.onClick.AddListener(() =>
			{
				if (HGIKIGGFKFI != null)
				{
					HGIKIGGFKFI.SetActive(value: false);
				}
			});
		}
		OHCKCAIDDAH = DKLDMOIJKBG("Middle/LeftDetail/Button");
		if (OHCKCAIDDAH != null)
		{
			OHCKCAIDDAH.onClick.AddListener(() =>
			{
				if (KPAGCGCFMIL != null)
				{
					KPAGCGCFMIL.SetActive(value: false);
				}
			});
		}
		PKBPJEBJDDL();
		CELACHMMNAH();
	}

	private void CJBCEOBMGHG()
	{
		if (!(KPAGCGCFMIL == null))
		{
			if (KPAGCGCFMIL.activeSelf)
			{
				KPAGCGCFMIL.SetActive(value: false);
				return;
			}
			KPAGCGCFMIL.SetActive(value: true);
			IPEGOAKPGCH();
		}
	}

	private Button DKLDMOIJKBG(string LJOKKHADJFE)
	{
		Transform transform = FGHOGOPGPKH(LJOKKHADJFE);
		if (!(transform != null))
		{
			return null;
		}
		return transform.GetComponent<Button>();
	}

	private void PKBPJEBJDDL()
	{
		if (KFCOFHFEMPM != null)
		{
			LKPKEOCIFAI.GIMIEPCGHED?.ForcePreLoadAll();
			if (LKPKEOCIFAI.GIMIEPCGHED != null)
			{
				foreach (AINEJLDIPDC item in LKPKEOCIFAI.GIMIEPCGHED.GetList())
				{
					string nKBLLIDEIHL = item.GEKCIAINONG?.EFBNCCHMFCE ?? "???";
					if (item.JFBIHLDPBLD != 0)
					{
						AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(item.JFBIHLDPBLD, ignoreEmpty: true);
						if (dataById != null && !string.IsNullOrEmpty(dataById.LOFOELMBDBM?.EFBNCCHMFCE))
						{
							nKBLLIDEIHL = dataById.LOFOELMBDBM.EFBNCCHMFCE;
						}
					}
					GameObject gameObject = Object.Instantiate(KFCOFHFEMPM, AEAKPGKGFEJ);
					gameObject.SetActive(value: true);
					IEPJNGABBBD(gameObject, nKBLLIDEIHL, new List<int> { (int)item.JFBIHLDPBLD });
				}
			}
		}
		if (!(GEGHFKEMLMM != null))
		{
			return;
		}
		LKPKEOCIFAI.MHFBFDBOKCF?.ForcePreLoadAll();
		if (LKPKEOCIFAI.MHFBFDBOKCF == null)
		{
			return;
		}
		foreach (FGJFHJBAGHM item2 in LKPKEOCIFAI.MHFBFDBOKCF.GetList())
		{
			if (item2.JHFEPMJBNEB == 3)
			{
				GameObject gameObject2 = Object.Instantiate(GEGHFKEMLMM, BNOCPBDPJLC);
				gameObject2.SetActive(value: true);
				IEPJNGABBBD(gameObject2, item2.NMINKOKIIGE?.EFBNCCHMFCE ?? "???", MGOBBBLMKIB(item2.MOELFJNGPDD));
			}
		}
	}

	private void CELACHMMNAH()
	{
		if (MDAFMAMJDJD != null)
		{
			LKPKEOCIFAI.PHPCAAFLICK?.ForcePreLoadAll();
			if (LKPKEOCIFAI.PHPCAAFLICK != null)
			{
				foreach (ODAEGNGHOJG item in LKPKEOCIFAI.PHPCAAFLICK.GetList())
				{
					string nKBLLIDEIHL = item.DOBECFGDNCH?.EFBNCCHMFCE ?? "???";
					List<int> list = MGOBBBLMKIB(item.MOELFJNGPDD);
					if (list.Count > 0)
					{
						AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(list.get_Item(0), ignoreEmpty: true);
						if (dataById != null && !string.IsNullOrEmpty(dataById.LOFOELMBDBM?.EFBNCCHMFCE))
						{
							nKBLLIDEIHL = dataById.LOFOELMBDBM.EFBNCCHMFCE + "（" + item.DOBECFGDNCH?.EFBNCCHMFCE + "）";
						}
					}
					GameObject gameObject = Object.Instantiate(MDAFMAMJDJD, KLGHBELGIML);
					gameObject.SetActive(value: true);
					IEPJNGABBBD(gameObject, nKBLLIDEIHL, list);
				}
			}
		}
		if (!(DNEMDIAIJJM != null))
		{
			return;
		}
		LKPKEOCIFAI.KCEKNANFPAO?.ForcePreLoadAll();
		if (LKPKEOCIFAI.KCEKNANFPAO == null)
		{
			return;
		}
		foreach (GHBJPMNBCGM item2 in LKPKEOCIFAI.KCEKNANFPAO.GetList())
		{
			uint num = NIMIFGOFODE(item2);
			string text = "???";
			if (num != 0)
			{
				AMOLJFDNBBA dataById2 = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(num, ignoreEmpty: true);
				if (dataById2 != null && !string.IsNullOrEmpty(dataById2.LOFOELMBDBM?.EFBNCCHMFCE))
				{
					text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
				}
			}
			if (text == "???")
			{
				OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item2.CICBJAGANKJ);
				if (dataById3 != null && !string.IsNullOrEmpty(dataById3.MOLMKCBPIAH?.EFBNCCHMFCE))
				{
					text = dataById3.MOLMKCBPIAH.EFBNCCHMFCE;
				}
			}
			GameObject gameObject2 = Object.Instantiate(DNEMDIAIJJM, HMNFNGMMKEO);
			gameObject2.SetActive(value: true);
			IEPJNGABBBD(gameObject2, text, (num != 0) ? new List<int> { (int)num } : null);
		}
	}

	[CompilerGenerated]
	private void FBHEPLEBGNF()
	{
		if (HGIKIGGFKFI != null)
		{
			HGIKIGGFKFI.SetActive(value: false);
		}
	}

	private List<int> MGOBBBLMKIB(string OOIJIDDLHDP)
	{
		List<int> list = new List<int>();
		if (string.IsNullOrEmpty(OOIJIDDLHDP))
		{
			return list;
		}
		string[] array = OOIJIDDLHDP.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				list.Add(result);
			}
		}
		return list;
	}

	private Transform FGHOGOPGPKH(string LJOKKHADJFE)
	{
		return MLLNNPOCEDM.transform.Find(LJOKKHADJFE);
	}

	private void EHMEDFPMFDM(StringBuilder NLPHAFMBOPM, uint JDIOPLGDMBD, string NKBLLIDEIHL)
	{
		if (JDIOPLGDMBD == 0)
		{
			return;
		}
		AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(JDIOPLGDMBD, ignoreEmpty: true);
		if (dataById != null)
		{
			string text = dataById.LOFOELMBDBM?.EFBNCCHMFCE;
			string text2 = dataById.JNKJGPLPKNN?.EFBNCCHMFCE;
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				NLPHAFMBOPM.AppendLine(NKBLLIDEIHL + text + "：" + text2);
			}
			else if (!string.IsNullOrEmpty(text))
			{
				NLPHAFMBOPM.AppendLine(NKBLLIDEIHL + text);
			}
			else if (!string.IsNullOrEmpty(text2))
			{
				NLPHAFMBOPM.AppendLine(NKBLLIDEIHL + text2);
			}
		}
	}

	private void BNBNFILKLFN(StringBuilder NLPHAFMBOPM, string OOIJIDDLHDP, string EMFNIKDGKHG)
	{
		if (string.IsNullOrEmpty(OOIJIDDLHDP))
		{
			return;
		}
		string[] array = OOIJIDDLHDP.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (!long.TryParse(array[i], out var result))
			{
				continue;
			}
			AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(result, ignoreEmpty: true);
			if (dataById != null)
			{
				string text = dataById.LOFOELMBDBM?.EFBNCCHMFCE;
				string text2 = dataById.JNKJGPLPKNN?.EFBNCCHMFCE;
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					NLPHAFMBOPM.AppendLine(EMFNIKDGKHG + text + "：" + text2);
				}
				else if (!string.IsNullOrEmpty(text))
				{
					NLPHAFMBOPM.AppendLine(EMFNIKDGKHG + text);
				}
				else if (!string.IsNullOrEmpty(text2))
				{
					NLPHAFMBOPM.AppendLine(EMFNIKDGKHG + text2);
				}
			}
		}
	}

	private Text EFLEEAPLPGK(string LJOKKHADJFE)
	{
		Transform transform = FGHOGOPGPKH(LJOKKHADJFE);
		if (!(transform != null))
		{
			return null;
		}
		return transform.GetComponent<Text>();
	}

	private void PEPKDPIFBDJ()
	{
		if (FABPIDCBIDK == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<b>【二期 — Buff详情】</b>\n── 菜品前缀 ──");
		LKPKEOCIFAI.PHPCAAFLICK?.ForcePreLoadAll();
		if (LKPKEOCIFAI.PHPCAAFLICK != null)
		{
			foreach (ODAEGNGHOJG item in LKPKEOCIFAI.PHPCAAFLICK.GetList())
			{
				BNBNFILKLFN(stringBuilder, item.MOELFJNGPDD, item.DOBECFGDNCH.EFBNCCHMFCE + ":");
			}
		}
		stringBuilder.AppendLine("\n── 菜品 ──");
		LKPKEOCIFAI.KCEKNANFPAO?.ForcePreLoadAll();
		if (LKPKEOCIFAI.KCEKNANFPAO != null)
		{
			foreach (GHBJPMNBCGM item2 in LKPKEOCIFAI.KCEKNANFPAO.GetList())
			{
				uint num = NIMIFGOFODE(item2);
				if (num != 0)
				{
					BNBNFILKLFN(stringBuilder, num.ToString(), "");
				}
			}
		}
		FABPIDCBIDK.text = stringBuilder.ToString();
	}

	private void IPEGOAKPGCH()
	{
		if (MBIKIOFCCMH == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<b>【一期 — Buff详情】</b>\n── 菜品(等级3) ──");
		LKPKEOCIFAI.MHFBFDBOKCF?.ForcePreLoadAll();
		if (LKPKEOCIFAI.MHFBFDBOKCF != null)
		{
			foreach (FGJFHJBAGHM item in LKPKEOCIFAI.MHFBFDBOKCF.GetList())
			{
				if (item.JHFEPMJBNEB == 3)
				{
					BNBNFILKLFN(stringBuilder, item.MOELFJNGPDD, "");
				}
			}
		}
		stringBuilder.AppendLine("\n── 配菜 ──");
		LKPKEOCIFAI.GIMIEPCGHED?.ForcePreLoadAll();
		if (LKPKEOCIFAI.GIMIEPCGHED != null)
		{
			foreach (AINEJLDIPDC item2 in LKPKEOCIFAI.GIMIEPCGHED.GetList())
			{
				EHMEDFPMFDM(stringBuilder, item2.JFBIHLDPBLD, "");
			}
		}
		MBIKIOFCCMH.text = stringBuilder.ToString();
	}

	private uint NIMIFGOFODE(GHBJPMNBCGM GLMFLEDLPEK)
	{
		if (GLMFLEDLPEK == null)
		{
			return 0u;
		}
		if (!string.IsNullOrEmpty(GLMFLEDLPEK.HJIIDJENFBK))
		{
			string[] array = GLMFLEDLPEK.HJIIDJENFBK.Split(':');
			if (array.Length >= 3 && uint.TryParse(array[2], out var result) && result != 0)
			{
				return result;
			}
		}
		if (GLMFLEDLPEK.HIBCFGCOBEH.TryGetValue(4u, out var value) && value != 0)
		{
			return value;
		}
		return 0u;
	}

	private void NJLIMLIFIGM()
	{
		if (!(HGIKIGGFKFI == null))
		{
			if (HGIKIGGFKFI.activeSelf)
			{
				HGIKIGGFKFI.SetActive(value: false);
				return;
			}
			HGIKIGGFKFI.SetActive(value: true);
			PEPKDPIFBDJ();
		}
	}
}
