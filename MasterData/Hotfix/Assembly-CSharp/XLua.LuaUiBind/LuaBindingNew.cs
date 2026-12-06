using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using LogEngine;
using UI.MultiPlatform;
using UnityEngine;
using UnityEngine.UI;

namespace XLua.LuaUiBind;

[DefaultMember("Item")]
public class LuaBindingNew : MonoBehaviour
{
	[HideInInspector]
	public Selectable firstSelect;

	private LIGPPKBKAII ONEIIOHKOLL;

	[JDIMOFDFJIA]
	private HIDInputBindPage LHKIBIICEFP;

	[JDIMOFDFJIA]
	private HIDInputBindMainPage MAHPHEKDJFC;

	private Dictionary<string, Component> FCELGKFCJPP;

	private Dictionary<string, UISwitchElement> HPJEPPMJJNF;

	private List<string> NPMCJLBBCEG;

	[SerializeField]
	private Binding[] variables;

	private LIGPPKBKAII BMEKIGEHFCI
	{
		get
		{
			if (ONEIIOHKOLL == null)
			{
				ONEIIOHKOLL = LIGPPKBKAII.GMBACJEEACH(transform);
			}
			return ONEIIOHKOLL;
		}
	}

	public List<string> HOBDJGKFHHB
	{
		get
		{
			if (FCELGKFCJPP == null)
			{
				PDFIIPJNMII();
			}
			if (NPMCJLBBCEG == null)
			{
				NPMCJLBBCEG = FCELGKFCJPP.Keys.ToList();
			}
			return NPMCJLBBCEG;
		}
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public Component JOKJKBCBJAG(string JMEHJMHMAMH)
	{
		if (FCELGKFCJPP == null)
		{
			PDFIIPJNMII();
		}
		if (!FCELGKFCJPP.TryGetValue(JMEHJMHMAMH, out var value))
		{
			return null;
		}
		return value;
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public Component JOKJKBCBJAG(int JFDBEBMJNEE)
	{
		if (FCELGKFCJPP == null)
		{
			PDFIIPJNMII();
		}
		return FCELGKFCJPP.get_Item(NPMCJLBBCEG.get_Item(JFDBEBMJNEE));
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public Component JOKJKBCBJAG(Binding DCKLJADOBMN)
	{
		if (FCELGKFCJPP == null)
		{
			PDFIIPJNMII();
		}
		return FCELGKFCJPP.get_Item(DCKLJADOBMN.Name);
	}

	public void MCLAGDIJIDN(RectTransform MEDBFFEIMGC, int JKHLGKJOAEA)
	{
		BMEKIGEHFCI.MCLAGDIJIDN(MEDBFFEIMGC, JKHLGKJOAEA);
	}

	public void BKHIIOLAPEG(Transform NJKEGFIFOPH)
	{
		BMEKIGEHFCI.BKHIIOLAPEG(NJKEGFIFOPH);
	}

	public void NNOLIKPFIEE()
	{
		BMEKIGEHFCI.NNOLIKPFIEE();
	}

	public void GPOJEDNBGIM(RectTransform NJKEGFIFOPH)
	{
		BMEKIGEHFCI.GPOJEDNBGIM(NJKEGFIFOPH);
	}

	public void LDLENEOGGLC(KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK)
	{
		BMEKIGEHFCI.LDLENEOGGLC(NCIOMIIICEK);
	}

	public void LOBPLAJMABN(Transform NDNOIOMJCGA)
	{
		BMEKIGEHFCI.LOBPLAJMABN(NDNOIOMJCGA);
	}

	public void JDDIIOKDCEM(Transform ODDLGPEOPGF, Transform CKFNLEDBAAG, bool MJCHDMEICGH = false)
	{
		BMEKIGEHFCI.JDDIIOKDCEM(ODDLGPEOPGF, CKFNLEDBAAG, MJCHDMEICGH);
	}

	public HIDInputActionBinding ELDBBLFAKNG(HIDInputBindPage EJGNAFIODKB, NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, LPNDCCNIKME JJKNCOLEFOO, PPMBNIEFEDN IIMDMPBLNOK = PPMBNIEFEDN.None)
	{
		return BMEKIGEHFCI.ELDBBLFAKNG(EJGNAFIODKB, EKKHGACDHMG, JJKNCOLEFOO, IIMDMPBLNOK);
	}

	public HIDInputActionBinding ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, LPNDCCNIKME JJKNCOLEFOO, PPMBNIEFEDN IIMDMPBLNOK = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0)
	{
		return BMEKIGEHFCI.ELDBBLFAKNG(EKKHGACDHMG, JJKNCOLEFOO, IIMDMPBLNOK, KFHKDLHKMLC);
	}

	public void JPHOEGPCOOL(HIDInputActionBinding PEGKPGKABMP)
	{
		BMEKIGEHFCI.JPHOEGPCOOL(PEGKPGKABMP);
	}

	public RectTransform JOGCAHGFLCN(RectTransform LFJLHONAEBF)
	{
		return BMEKIGEHFCI.JOGCAHGFLCN(LFJLHONAEBF);
	}

	public void LPFGCBMGACF(Transform ODDLGPEOPGF, Action JJKNCOLEFOO)
	{
		BMEKIGEHFCI.LPFGCBMGACF(ODDLGPEOPGF, JJKNCOLEFOO);
	}

	public void PDAHHMNDOGJ(Transform GEEAGJKNEPL)
	{
		BMEKIGEHFCI.PDAHHMNDOGJ(GEEAGJKNEPL);
	}

	public void PDFIIPJNMII()
	{
		UIElementSwitch component = GetComponent<UIElementSwitch>();
		if (component != null)
		{
			HPJEPPMJJNF = component.elements.ToDictionary((UISwitchElement e) => e.name, (UISwitchElement e) => e);
		}
		else
		{
			HPJEPPMJJNF = new Dictionary<string, UISwitchElement>();
		}
		FCELGKFCJPP = new Dictionary<string, Component>();
		Binding[] array = variables;
		foreach (Binding dCKLJADOBMN in array)
		{
			DALOLIFGFNJ(dCKLJADOBMN);
		}
		NPMCJLBBCEG = FCELGKFCJPP.Keys.ToList();
	}

	public void BBHACHIMJDN(Transform ODDLGPEOPGF, Action JJKNCOLEFOO)
	{
		BMEKIGEHFCI.BBHACHIMJDN(ODDLGPEOPGF, JJKNCOLEFOO);
	}

	private void Awake()
	{
		if (FCELGKFCJPP == null)
		{
			PDFIIPJNMII();
		}
	}

	public T GMBACJEEACH<T>(Binding DCKLJADOBMN) where T : Component
	{
		return this.JOKJKBCBJAG(DCKLJADOBMN) as T;
	}

	public Component BOPCJOMIGAC(string JMEHJMHMAMH)
	{
		if (FCELGKFCJPP == null)
		{
			PDFIIPJNMII();
		}
		if (FCELGKFCJPP.ContainsKey(JMEHJMHMAMH))
		{
			return FCELGKFCJPP.get_Item(JMEHJMHMAMH);
		}
		return null;
	}

	public void DHNDPMHPEJB(Transform NJKEGFIFOPH)
	{
		BMEKIGEHFCI.DHNDPMHPEJB(NJKEGFIFOPH);
	}

	public HIDInputActionBinding PCADGMCDCHB(HIDInputBindPage EJGNAFIODKB, NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, Button ILBHDFODPJI, RectTransform MEDBFFEIMGC = null, PPMBNIEFEDN JPPAJHDGPPI = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0)
	{
		return BMEKIGEHFCI.PCADGMCDCHB(EJGNAFIODKB, EKKHGACDHMG, ILBHDFODPJI, MEDBFFEIMGC, JPPAJHDGPPI, KFHKDLHKMLC);
	}

	public void PFEFGEDNDDL(GFPSHintContainer KGNMBIOBCLO)
	{
		BMEKIGEHFCI.PFEFGEDNDDL(KGNMBIOBCLO);
	}

	public T GMBACJEEACH<T>(string JMEHJMHMAMH) where T : Component
	{
		Component component = this.JOKJKBCBJAG(JMEHJMHMAMH);
		if (component == null)
		{
			return null;
		}
		if (component is T result)
		{
			return result;
		}
		if (HPJEPPMJJNF != null && HPJEPPMJJNF.TryGetValue(JMEHJMHMAMH, out var _))
		{
			LoggerHelper.Error("UIElementSwitch中存在类型不一致的同名切换:" + JMEHJMHMAMH);
		}
		return null;
	}

	public void GPOJEDNBGIM(Transform NJKEGFIFOPH)
	{
		BMEKIGEHFCI.GPOJEDNBGIM(NJKEGFIFOPH);
	}

	public HIDInputActionBinding PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, Button ILBHDFODPJI, RectTransform MEDBFFEIMGC = null, PPMBNIEFEDN JPPAJHDGPPI = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0)
	{
		return BMEKIGEHFCI.PCADGMCDCHB(EKKHGACDHMG, ILBHDFODPJI, MEDBFFEIMGC, JPPAJHDGPPI, KFHKDLHKMLC);
	}

	public HIDInputActionBinding HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, Transform MEDBFFEIMGC, Action MGECHKNIMJO = null, int KFHKDLHKMLC = 0)
	{
		return BMEKIGEHFCI.HEGNACLEPMC(EKKHGACDHMG, MEDBFFEIMGC, MGECHKNIMJO, KFHKDLHKMLC);
	}

	public NavigableGridBase BEFLEJOKBMF()
	{
		return BMEKIGEHFCI.BEFLEJOKBMF();
	}

	public HIDInputActionBinding PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, RectTransform GEEAGJKNEPL, RectTransform MEDBFFEIMGC = null, PPMBNIEFEDN JPPAJHDGPPI = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0)
	{
		return PCADGMCDCHB(EKKHGACDHMG, GEEAGJKNEPL.transform, MEDBFFEIMGC, JPPAJHDGPPI, KFHKDLHKMLC);
	}

	public LuaBindingNew()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void EKGIFIOJFDL()
	{
		BMEKIGEHFCI.EKGIFIOJFDL();
	}

	public T GMBACJEEACH<T>(int JFDBEBMJNEE) where T : Component
	{
		return this.JOKJKBCBJAG(JFDBEBMJNEE) as T;
	}

	public void MANDOPDKCMK(bool OLNJLCGMCGL)
	{
		BMEKIGEHFCI.MANDOPDKCMK(OLNJLCGMCGL);
	}

	public void MDJGLLHBPHO(bool NMBFAHLNFFF)
	{
		BMEKIGEHFCI.MDJGLLHBPHO(NMBFAHLNFFF);
	}

	public List<Tuple<string, Component>> OAAJIJIFCNM(GameObject JKJEHJIGGNK)
	{
		if (JKJEHJIGGNK == null)
		{
			return null;
		}
		if (FCELGKFCJPP == null)
		{
			PDFIIPJNMII();
		}
		List<Tuple<string, Component>> list = new List<Tuple<string, Component>>();
		foreach (KeyValuePair<string, Component> item in FCELGKFCJPP)
		{
			if (item.Value.gameObject == JKJEHJIGGNK)
			{
				list.Add(new Tuple<string, Component>(item.Key, item.Value));
			}
		}
		return list;
	}

	public void NPKPGKBHBGG(Transform GEEAGJKNEPL)
	{
		BMEKIGEHFCI.NPKPGKBHBGG(GEEAGJKNEPL);
	}

	public void BKHIIOLAPEG(RectTransform NJKEGFIFOPH)
	{
		BMEKIGEHFCI.BKHIIOLAPEG(NJKEGFIFOPH);
	}

	public void HONLKJDKKON(Transform NJKEGFIFOPH)
	{
		BMEKIGEHFCI.HONLKJDKKON(NJKEGFIFOPH);
	}

	public void IFFEBLMKDKP(Transform NJKEGFIFOPH, bool ECACABAAFDJ)
	{
		BMEKIGEHFCI.IFFEBLMKDKP(NJKEGFIFOPH, ECACABAAFDJ);
	}

	public void EDHIDLHBKEF(GFPSHintContainer KGNMBIOBCLO)
	{
		BMEKIGEHFCI.EDHIDLHBKEF(KGNMBIOBCLO);
	}

	public void KNLHDKELCAF(RectTransform OFMMBJAKPIN)
	{
		BMEKIGEHFCI.KNLHDKELCAF(OFMMBJAKPIN);
	}

	public void AKONIIKDHEC()
	{
		BMEKIGEHFCI.AKONIIKDHEC();
	}

	public void LOBPLAJMABN(RectTransform NDNOIOMJCGA)
	{
		BMEKIGEHFCI.LOBPLAJMABN(NDNOIOMJCGA);
	}

	public void DHNDPMHPEJB(RectTransform NJKEGFIFOPH)
	{
		BMEKIGEHFCI.DHNDPMHPEJB(NJKEGFIFOPH);
	}

	public void BOMPAAMLPKN()
	{
		BMEKIGEHFCI.BOMPAAMLPKN();
	}

	public void MBCEAGGPGOL(Transform GEEAGJKNEPL)
	{
		BMEKIGEHFCI.MBCEAGGPGOL(GEEAGJKNEPL);
	}

	public HIDInputActionBinding PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, Transform GEEAGJKNEPL, RectTransform MEDBFFEIMGC = null, PPMBNIEFEDN JPPAJHDGPPI = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0)
	{
		return BMEKIGEHFCI.PCADGMCDCHB(EKKHGACDHMG, GEEAGJKNEPL, MEDBFFEIMGC, JPPAJHDGPPI, KFHKDLHKMLC);
	}

	public static void CHGNOCOPMDF(LACJHPEEBJD FCGHMOIMAFG, Component AAKDAINNPBB)
	{
		if (FCGHMOIMAFG != null && !(AAKDAINNPBB == null))
		{
			CHGNOCOPMDF(FCGHMOIMAFG, AAKDAINNPBB.gameObject);
		}
	}

	public void FEMHHBGDKPF(Transform GEEAGJKNEPL, bool DCNCKLOKFJM)
	{
		BMEKIGEHFCI.FEMHHBGDKPF(GEEAGJKNEPL, DCNCKLOKFJM);
	}

	public void PDAHHMNDOGJ(RectTransform GEEAGJKNEPL)
	{
		BMEKIGEHFCI.PDAHHMNDOGJ(GEEAGJKNEPL);
	}

	private string EAHJEPCJOJJ(Transform IEELGIJIDAL, Transform IIHMKDNGOAA)
	{
		if (IEELGIJIDAL == IIHMKDNGOAA)
		{
			return "";
		}
		Transform transform = IEELGIJIDAL;
		string text = transform.name;
		while (transform.parent != IIHMKDNGOAA)
		{
			transform = transform.parent;
			if (transform == null)
			{
				break;
			}
			text = transform.name + "/" + text;
		}
		return text;
	}

	public static void CHGNOCOPMDF(LACJHPEEBJD FCGHMOIMAFG, GameObject AAEMPNOOIBI)
	{
		if (FCGHMOIMAFG == null || AAEMPNOOIBI == null)
		{
			return;
		}
		LuaBindingNew component = AAEMPNOOIBI.GetComponent<LuaBindingNew>();
		if (component == null)
		{
			return;
		}
		foreach (string item in component.HOBDJGKFHHB)
		{
			FCGHMOIMAFG.FEFCMDCNIAL(item, component.BOPCJOMIGAC(item));
		}
		FCGHMOIMAFG.FEFCMDCNIAL("mainLuaBinding", component);
	}

	private void OnDestroy()
	{
		FCELGKFCJPP?.Clear();
		HPJEPPMJJNF?.Clear();
		NPMCJLBBCEG?.Clear();
		if (ONEIIOHKOLL != null)
		{
			ONEIIOHKOLL.GCOIBHGFMOC();
			ONEIIOHKOLL = null;
		}
	}

	public void NPKPGKBHBGG(RectTransform GEEAGJKNEPL)
	{
		BMEKIGEHFCI.NPKPGKBHBGG(GEEAGJKNEPL);
	}

	public void IJHDOHIDJAF(RectTransform NDNOIOMJCGA)
	{
		BMEKIGEHFCI.IJHDOHIDJAF(NDNOIOMJCGA);
	}

	public GFPSHintContainer LLFILOPOEAI(PPMBNIEFEDN LNPAMCBEKCL)
	{
		return BMEKIGEHFCI.LLFILOPOEAI(LNPAMCBEKCL);
	}

	public void IJHDOHIDJAF(Transform NDNOIOMJCGA)
	{
		BMEKIGEHFCI.IJHDOHIDJAF(NDNOIOMJCGA);
	}

	public void DGMIHEGPOFM(bool OLNJLCGMCGL)
	{
		BMEKIGEHFCI.DGMIHEGPOFM(OLNJLCGMCGL);
	}

	private void DALOLIFGFNJ(Binding DCKLJADOBMN)
	{
		Component component = DCKLJADOBMN.objectValue;
		if (component == null)
		{
			return;
		}
		if (HPJEPPMJJNF.ContainsKey(DCKLJADOBMN.Name))
		{
			UISwitchElement uISwitchElement = HPJEPPMJJNF.get_Item(DCKLJADOBMN.Name);
			switch (GameRoot.Instance.AdapterPlatform)
			{
			case JNPNBDMGFKB.JEJPLLIPMBJ.Mobile:
				component = uISwitchElement.Mobile;
				break;
			case JNPNBDMGFKB.JEJPLLIPMBJ.PC:
				component = uISwitchElement.PC;
				break;
			case JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch:
				component = uISwitchElement.NS;
				break;
			case JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation:
				component = uISwitchElement.PS;
				break;
			}
		}
		if (component is UIContainer uIContainer)
		{
			Button button = uIContainer.BAELAHFIHKD();
			if (!(button != null))
			{
				return;
			}
			FCELGKFCJPP.set_Item(DCKLJADOBMN.Name, (Component)button);
			LuaBindingNew component2 = button.GetComponent<LuaBindingNew>();
			if (component2 != null)
			{
				Binding[] array = component2.variables;
				foreach (Binding dCKLJADOBMN in array)
				{
					DALOLIFGFNJ(dCKLJADOBMN);
				}
			}
			UIElementSwitch.NMMOFDFLMLL(uIContainer);
		}
		else if (component is GFPSHintContainer gFPSHintContainer)
		{
			Button button2 = gFPSHintContainer.CBIPLGMGOHJ();
			if (!(button2 != null))
			{
				return;
			}
			FCELGKFCJPP.set_Item(DCKLJADOBMN.Name, (Component)button2);
			LuaBindingNew component3 = button2.GetComponent<LuaBindingNew>();
			if (component3 != null)
			{
				Binding[] array = component3.variables;
				foreach (Binding dCKLJADOBMN2 in array)
				{
					DALOLIFGFNJ(dCKLJADOBMN2);
				}
			}
		}
		else if (component is UICommonContainer uICommonContainer)
		{
			GameObject gameObject = uICommonContainer.HFMJBAMEBMN();
			if (gameObject == null)
			{
				return;
			}
			FCELGKFCJPP.set_Item(DCKLJADOBMN.Name, (Component)gameObject.GetComponent<RectTransform>());
			LuaBindingNew component4 = gameObject.GetComponent<LuaBindingNew>();
			if (component4 != null)
			{
				Binding[] array = component4.variables;
				foreach (Binding dCKLJADOBMN3 in array)
				{
					DALOLIFGFNJ(dCKLJADOBMN3);
				}
			}
		}
		else if (!FCELGKFCJPP.ContainsKey(DCKLJADOBMN.Name))
		{
			FCELGKFCJPP.set_Item(DCKLJADOBMN.Name, component);
		}
		else
		{
			int num = 0;
			string key = $"{DCKLJADOBMN.Name}{num}";
			while (FCELGKFCJPP.ContainsKey(key))
			{
				num++;
				key = $"{DCKLJADOBMN.Name}{num}";
			}
			FCELGKFCJPP.set_Item(key, component);
		}
	}

	public bool DEEGNNPPAOH<TBindComp>(string JMEHJMHMAMH, out TBindComp LFMBGFBHEBI, bool GFNKLLBLKLK = true) where TBindComp : Component
	{
		if (FCELGKFCJPP == null)
		{
			PDFIIPJNMII();
		}
		if (FCELGKFCJPP.TryGetValue(JMEHJMHMAMH, out var value) && value != null)
		{
			if (value is TBindComp val)
			{
				LFMBGFBHEBI = val;
			}
			else
			{
				LFMBGFBHEBI = null;
			}
			return LFMBGFBHEBI != null;
		}
		if (GFNKLLBLKLK)
		{
			LoggerHelper.Error($"get bindingComponent error name = {JMEHJMHMAMH} type = {typeof(TBindComp)}!");
		}
		LFMBGFBHEBI = null;
		return false;
	}

	public void KNLHDKELCAF(Transform OFMMBJAKPIN)
	{
		BMEKIGEHFCI.KNLHDKELCAF(OFMMBJAKPIN);
	}

	public HIDInputActionBinding HEGNACLEPMC(HIDInputBindPage EJGNAFIODKB, NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, Transform MEDBFFEIMGC, Action MGECHKNIMJO = null, int KFHKDLHKMLC = 0)
	{
		return BMEKIGEHFCI.HEGNACLEPMC(EJGNAFIODKB, EKKHGACDHMG, MEDBFFEIMGC, MGECHKNIMJO, KFHKDLHKMLC);
	}

	public void HONLKJDKKON(RectTransform NJKEGFIFOPH)
	{
		BMEKIGEHFCI.HONLKJDKKON(NJKEGFIFOPH);
	}

	public KOOODOBOGBA.OFPKOLFGBEM GKDLMBNDBIE()
	{
		return BMEKIGEHFCI.GKDLMBNDBIE();
	}

	public HIDInputActionBinding HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, RectTransform MEDBFFEIMGC, Action MGECHKNIMJO = null, int KFHKDLHKMLC = 0)
	{
		return BMEKIGEHFCI.HEGNACLEPMC(EKKHGACDHMG, MEDBFFEIMGC, MGECHKNIMJO, KFHKDLHKMLC);
	}

	public void PKIGGPEMOPA(Transform GEEAGJKNEPL, int MLIFPOFBLAD)
	{
		BMEKIGEHFCI.PKIGGPEMOPA(GEEAGJKNEPL, MLIFPOFBLAD);
	}

	public void JDDIIOKDCEM(RectTransform ODDLGPEOPGF, Transform CKFNLEDBAAG, bool MJCHDMEICGH = false)
	{
		BMEKIGEHFCI.JDDIIOKDCEM(ODDLGPEOPGF, CKFNLEDBAAG, MJCHDMEICGH);
	}
}
