using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Battle.Meta;
using UnityEngine;
using UnityEngine.UI;

public class DamageReporterPanel : ReporterPanel
{
	[CompilerGenerated]
	private sealed class KPKFEICCOIL
	{
		public object side;

		public DamageReporterPanel _003C_003E4__this;

		internal void GPNBNNMECFF()
		{
			_003C_003E4__this.PNNICBGAPMH((StageSide)side);
		}

		public KPKFEICCOIL()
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

	[CompilerGenerated]
	private sealed class EBJGHIDDBKH
	{
		public DamageReporterPanel _003C_003E4__this;

		public GEDOJPFMCMG unit;

		internal void GILJIJPBEEO()
		{
			_003C_003E4__this.DPANAGNIODP(unit.GPNEDNDNELJ);
		}

		public EBJGHIDDBKH()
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

	public GameObject CampItem;

	public Transform CampNodeRoot;

	public GameObject CharacterItem;

	public Transform CharacterNodeRoot;

	public GameObject DamageItem;

	public Transform DamageNodeRoot;

	public Text TotalDamageText;

	[Space(20f)]
	public Color CampOriginalColor = Color.white;

	public Color CampSelectedColor = Color.white;

	public Color CharacterOriginalColor = Color.white;

	public Color CharacterSelectedColor = Color.white;

	private Dictionary<StageSide, CombatDebugCampButton> DIDJBGEEFBE = new Dictionary<StageSide, CombatDebugCampButton>();

	private List<CombatDebugCharacterButton> JKODNMBFGCO = new List<CombatDebugCharacterButton>();

	private List<CombatDebugCharacterButton> FNNIHMNILPM = new List<CombatDebugCharacterButton>();

	private HashSet<long> BBMJFLBKEHG = new HashSet<long>();

	private List<CombatDebugDamageItem> KPIOJIJDFAD = new List<CombatDebugDamageItem>();

	private List<CombatDebugDamageItem> LOKGMNOMGHA = new List<CombatDebugDamageItem>();

	private StageSide JHHEBHMKHFG = StageSide.Player1;

	private long? OGKCECCDNPB;

	private string ICJAHDHBLHP(GBOGBNPBCHN KFIHBBKIGCH)
	{
		switch (KFIHBBKIGCH.AOLNEMEDBHL.CJKLCFFNLKE)
		{
		case GGDHJOHFDPA.BJKMMHFNKIB.None:
			return "无法识别的伤害类型";
		case GGDHJOHFDPA.BJKMMHFNKIB.Ability:
		{
			HOOKCBGHHLC hOOKCBGHHLC2 = LKPKEOCIFAI.FHDAGNCLMFK(KFIHBBKIGCH.AOLNEMEDBHL.PIEMDGAANNC);
			return $"{KFIHBBKIGCH.AOLNEMEDBHL.PIEMDGAANNC}-技能-{hOOKCBGHHLC2.GEGFPOOFMCO.MOLMKCBPIAH.EFBNCCHMFCE}";
		}
		case GGDHJOHFDPA.BJKMMHFNKIB.Buff:
		{
			AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(KFIHBBKIGCH.AOLNEMEDBHL.GGFDMPGBHHE);
			return $"{KFIHBBKIGCH.AOLNEMEDBHL.GGFDMPGBHHE}-Buff-{dataById.MOLMKCBPIAH.EFBNCCHMFCE}";
		}
		case GGDHJOHFDPA.BJKMMHFNKIB.LeaveSuppress:
			return "脱离压制状态";
		case GGDHJOHFDPA.BJKMMHFNKIB.ChipGlobalAbility:
		{
			HOOKCBGHHLC hOOKCBGHHLC = LKPKEOCIFAI.FHDAGNCLMFK(KFIHBBKIGCH.AOLNEMEDBHL.OKFEAGABAAN);
			return $"{KFIHBBKIGCH.AOLNEMEDBHL.OKFEAGABAAN}-芯片全局技能-{hOOKCBGHHLC.GEGFPOOFMCO.LOFOELMBDBM.EFBNCCHMFCE}";
		}
		default:
			return string.Empty;
		}
	}

	private void JIDEIACGFAE()
	{
		for (int num = JKODNMBFGCO.Count - 1; num >= 0; num--)
		{
			CombatDebugCharacterButton combatDebugCharacterButton = JKODNMBFGCO.get_Item(num);
			combatDebugCharacterButton.CharacterImg.color = CharacterOriginalColor;
			combatDebugCharacterButton.NIJCKENBIHJ();
			combatDebugCharacterButton.gameObject.SetActive(value: false);
			FNNIHMNILPM.Add(combatDebugCharacterButton);
			JKODNMBFGCO.RemoveAt(num);
		}
		BBMJFLBKEHG.Clear();
		MBMEEHNNBBM();
	}

	public override void NIJCKENBIHJ()
	{
		JIDEIACGFAE();
		MJIGDOHGLHC();
	}

	public override void NPDMGKJOMDO()
	{
		if (Singleton<OGNDAJIEOHA>.Instance == null)
		{
			return;
		}
		JHHEBHMKHFG = StageSide.Player1;
		IEnumerator enumerator = Enum.GetValues(typeof(StageSide)).GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				KPKFEICCOIL CS_0024_003C_003E8__locals8 = new KPKFEICCOIL();
				CS_0024_003C_003E8__locals8._003C_003E4__this = this;
				CS_0024_003C_003E8__locals8.side = enumerator.Current;
				if ((StageSide)CS_0024_003C_003E8__locals8.side != StageSide.NAN)
				{
					CombatDebugCampButton component = UnityEngine.Object.Instantiate(CampItem).GetComponent<CombatDebugCampButton>();
					component.CampIndex = (int)CS_0024_003C_003E8__locals8.side;
					component.CampText.text = CS_0024_003C_003E8__locals8.side.ToString();
					component.CampBtn.onClick.AddListener(() =>
					{
						CS_0024_003C_003E8__locals8._003C_003E4__this.PNNICBGAPMH((StageSide)CS_0024_003C_003E8__locals8.side);
					});
					RectTransform component2 = component.GetComponent<RectTransform>();
					component2.SetParent(CampNodeRoot);
					component2.anchoredPosition = Vector2.zero;
					component2.localPosition = Vector3.zero;
					component2.sizeDelta = Vector2.zero;
					component2.localScale = Vector3.one;
					component.gameObject.SetActive(value: true);
					DIDJBGEEFBE.Add((StageSide)CS_0024_003C_003E8__locals8.side, component);
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		PNNICBGAPMH(JHHEBHMKHFG);
		JIDEIACGFAE();
		MJIGDOHGLHC();
	}

	private void FBJOGLOMJJN(OFDDNOLPMMG ENJBHIMCLOE)
	{
		foreach (GBOGBNPBCHN item in ENJBHIMCLOE.FABAADAGKIK)
		{
			CombatDebugDamageItem combatDebugDamageItem = null;
			if (LOKGMNOMGHA.Count > 0)
			{
				combatDebugDamageItem = LOKGMNOMGHA.get_Item(LOKGMNOMGHA.Count - 1);
				LOKGMNOMGHA.RemoveAt(LOKGMNOMGHA.Count - 1);
				LDGEMMNMMGD(combatDebugDamageItem, ENJBHIMCLOE, item);
			}
			else
			{
				combatDebugDamageItem = UnityEngine.Object.Instantiate(DamageItem).GetComponent<CombatDebugDamageItem>();
				LDGEMMNMMGD(combatDebugDamageItem, ENJBHIMCLOE, item);
			}
			KPIOJIJDFAD.Add(combatDebugDamageItem);
		}
	}

	public void Awake()
	{
		if (CampItem.activeSelf)
		{
			CampItem.SetActive(value: false);
		}
		if (CharacterItem.activeSelf)
		{
			CharacterItem.SetActive(value: false);
		}
		if (DamageItem.activeSelf)
		{
			DamageItem.SetActive(value: false);
		}
		TotalDamageText.text = string.Empty;
	}

	private void LLMOOEOJGHC()
	{
		for (int num = KPIOJIJDFAD.Count - 1; num >= 0; num--)
		{
			CombatDebugDamageItem combatDebugDamageItem = KPIOJIJDFAD.get_Item(num);
			combatDebugDamageItem.NIJCKENBIHJ();
			combatDebugDamageItem.gameObject.SetActive(value: false);
			KPIOJIJDFAD.RemoveAt(num);
			LOKGMNOMGHA.Add(combatDebugDamageItem);
		}
	}

	private void LDGEMMNMMGD(CombatDebugDamageItem OIAPNLFMIFI, OFDDNOLPMMG ENJBHIMCLOE, GBOGBNPBCHN NJMOPBODHLJ)
	{
		OIAPNLFMIFI.Total.text = $"总伤:{NJMOPBODHLJ.JNMBCMFDCOD}";
		float num = 0f;
		if (ENJBHIMCLOE.KHCPNIKBHAL > 0)
		{
			num = (float)NJMOPBODHLJ.JNMBCMFDCOD / (float)ENJBHIMCLOE.KHCPNIKBHAL;
		}
		OIAPNLFMIFI.Percent.text = $"{(int)(num * 100f)}%";
		OIAPNLFMIFI.Source.text = ICJAHDHBLHP(NJMOPBODHLJ);
		OIAPNLFMIFI.DmgPercentBar.fillAmount = num;
		OIAPNLFMIFI.gameObject.SetActive(value: true);
		OIAPNLFMIFI.transform.SetParent(DamageNodeRoot);
		RectTransform component = OIAPNLFMIFI.GetComponent<RectTransform>();
		component.localScale = Vector3.one;
		component.anchoredPosition3D = new Vector3(component.anchoredPosition.x, component.anchoredPosition.y, 0f);
	}

	private void PNNICBGAPMH(StageSide JHFANBOIACB)
	{
		foreach (KeyValuePair<StageSide, CombatDebugCampButton> item in DIDJBGEEFBE)
		{
			item.Value.CampImg.color = ((item.Key == JHFANBOIACB) ? CampSelectedColor : CampOriginalColor);
			item.Value.CampText.color = ((item.Key == JHFANBOIACB) ? CampSelectedColor : CampOriginalColor);
		}
		if (JHFANBOIACB != JHHEBHMKHFG)
		{
			JHHEBHMKHFG = JHFANBOIACB;
			OGKCECCDNPB = null;
			JIDEIACGFAE();
			MJIGDOHGLHC();
		}
	}

	private void DPANAGNIODP(long EKAICMDIJDF)
	{
		foreach (CombatDebugCharacterButton item in JKODNMBFGCO)
		{
			item.CharacterImg.color = ((item.CharacterId == EKAICMDIJDF) ? CharacterSelectedColor : CharacterOriginalColor);
		}
		if (!OGKCECCDNPB.HasValue || OGKCECCDNPB != EKAICMDIJDF)
		{
			OGKCECCDNPB = EKAICMDIJDF;
			LLMOOEOJGHC();
			MJIGDOHGLHC(EKAICMDIJDF);
		}
	}

	private void DHBHCAJPABG(GEDOJPFMCMG DJKCIMOBOCM)
	{
		CombatDebugCharacterButton combatDebugCharacterButton = OKIPHPNCAOK(DJKCIMOBOCM);
		RectTransform component = combatDebugCharacterButton.GetComponent<RectTransform>();
		component.SetParent(CharacterNodeRoot);
		component.localScale = Vector3.one;
		component.anchoredPosition3D = new Vector3(component.anchoredPosition.x, component.anchoredPosition.y, 0f);
		combatDebugCharacterButton.gameObject.SetActive(value: true);
		JKODNMBFGCO.Add(combatDebugCharacterButton);
		BBMJFLBKEHG.Add(DJKCIMOBOCM.GPNEDNDNELJ);
	}

	private CombatDebugCharacterButton OKIPHPNCAOK(GEDOJPFMCMG LHNLBNABPBD)
	{
		EBJGHIDDBKH CS_0024_003C_003E8__locals10 = new EBJGHIDDBKH();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.unit = LHNLBNABPBD;
		CombatDebugCharacterButton combatDebugCharacterButton;
		if (FNNIHMNILPM.Count > 0)
		{
			int index = FNNIHMNILPM.Count - 1;
			combatDebugCharacterButton = FNNIHMNILPM.get_Item(index);
			combatDebugCharacterButton.NIJCKENBIHJ();
			FNNIHMNILPM.RemoveAt(index);
		}
		else
		{
			combatDebugCharacterButton = UnityEngine.Object.Instantiate(CharacterItem).GetComponent<CombatDebugCharacterButton>();
		}
		combatDebugCharacterButton.CharacterId = CS_0024_003C_003E8__locals10.unit.GPNEDNDNELJ;
		Unique unique = new Unique(CS_0024_003C_003E8__locals10.unit.GPNEDNDNELJ);
		long? num = Singleton<OGNDAJIEOHA>.Instance.MAEKONGFNPP?.PBHPLHGENHL(CS_0024_003C_003E8__locals10.unit.HPMLIOLJFFH, CS_0024_003C_003E8__locals10.unit.GPNEDNDNELJ);
		combatDebugCharacterButton.CharacterImg.color = CharacterOriginalColor;
		combatDebugCharacterButton.CharacterText.text = $"{CS_0024_003C_003E8__locals10.unit.BOJNNPENBGF.HEAKDELLBPK}  {CS_0024_003C_003E8__locals10.unit.GPNEDNDNELJ}-{unique.BitId}  Total：{num}";
		combatDebugCharacterButton.CharacterBtn.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.DPANAGNIODP(CS_0024_003C_003E8__locals10.unit.GPNEDNDNELJ);
		});
		return combatDebugCharacterButton;
	}

	public override void FJCKNDEFDKB()
	{
		if (Singleton<OGNDAJIEOHA>.Instance != null)
		{
			OGKCECCDNPB = null;
			JIDEIACGFAE();
			MJIGDOHGLHC();
			gameObject.SetActive(value: true);
		}
	}

	private void MBMEEHNNBBM()
	{
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OLIDDNBAMOL)
		{
			if (item.Value.HPMLIOLJFFH == JHHEBHMKHFG && !BBMJFLBKEHG.Contains(item.Key))
			{
				DHBHCAJPABG(item.Value);
			}
		}
	}

	public unsafe override void BNMIMODLHDJ()
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
		if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)((short[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void MJIGDOHGLHC(long? EKAICMDIJDF = null)
	{
		TotalDamageText.text = string.Empty;
		if (!EKAICMDIJDF.HasValue)
		{
			LLMOOEOJGHC();
			return;
		}
		Unique unique = new Unique(EKAICMDIJDF.Value);
		FEAOJHGABFL fEAOJHGABFL = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.PICEMFNAOGB(unique.ID);
		long? num = Singleton<OGNDAJIEOHA>.Instance.MAEKONGFNPP?.PBHPLHGENHL(JHHEBHMKHFG, unique.ID);
		TotalDamageText.text = $"{fEAOJHGABFL.BOJNNPENBGF.HEAKDELLBPK}  ID:{unique.ID}-{unique.BitId}  Total:{num}";
		OFDDNOLPMMG oFDDNOLPMMG = Singleton<OGNDAJIEOHA>.Instance.MAEKONGFNPP?.OGDOLOHDOGP(JHHEBHMKHFG, EKAICMDIJDF.Value);
		if (oFDDNOLPMMG != null)
		{
			FBJOGLOMJJN(oFDDNOLPMMG);
		}
	}
}
