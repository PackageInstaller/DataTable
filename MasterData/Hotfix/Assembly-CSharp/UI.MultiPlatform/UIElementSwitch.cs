using System.Collections.Generic;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

namespace UI.MultiPlatform;

public class UIElementSwitch : UIMultiPlatformBehaviour
{
	public static Dictionary<GameObject, MFDFFBDCLOO> showPlatformHook = new Dictionary<GameObject, MFDFFBDCLOO>();

	public UISwitchElement[] elements;

	private JNPNBDMGFKB.JEJPLLIPMBJ CDIJOOJHEGN;

	private bool PFIHAPAPCJF;

	public Component CNLEJGCFMID(string PIPJLKJDBMA)
	{
		UISwitchElement uISwitchElement = LEMGIBKKPLM(PIPJLKJDBMA);
		if (uISwitchElement != null)
		{
			Component component = uISwitchElement.PACKANCIIMI();
			if (null != component)
			{
				return component;
			}
		}
		return null;
	}

	private void OnEnable()
	{
		if (GameRoot.Instance != null && CDIJOOJHEGN != GameRoot.Instance.AdapterPlatform)
		{
			GGKJCGLJEKO();
		}
	}

	public static void FPNPPHIPMGF(GameObject BPNAMLNEDMJ, bool ECACABAAFDJ)
	{
		if (!(BPNAMLNEDMJ == null))
		{
			if (showPlatformHook.TryGetValue(BPNAMLNEDMJ, out var value))
			{
				value.FPNPPHIPMGF(BPNAMLNEDMJ, ECACABAAFDJ);
			}
			else
			{
				BPNAMLNEDMJ.JMHGAPHAOEO(ECACABAAFDJ);
			}
		}
	}

	private void FNLBLODPFFB()
	{
		UISwitchElement[] array = elements;
		foreach (UISwitchElement uISwitchElement in array)
		{
			bool flag = false;
			if (uISwitchElement.Mobile != null && showPlatformHook.TryGetValue(uISwitchElement.Mobile.gameObject, out var value))
			{
				showPlatformHook.Remove(uISwitchElement.Mobile.gameObject);
				if (value.DNLDJJDBPAF != null)
				{
					showPlatformHook.Remove(value.DNLDJJDBPAF.gameObject);
				}
				flag = true;
				EAHFCLCHNPL.MGBABOEPEIH(value);
			}
			if (uISwitchElement.PC != null && showPlatformHook.TryGetValue(uISwitchElement.PC.gameObject, out var value2))
			{
				showPlatformHook.Remove(uISwitchElement.PC.gameObject);
				if (!flag)
				{
					if (value2.DNLDJJDBPAF != null)
					{
						showPlatformHook.Remove(value2.DNLDJJDBPAF.gameObject);
					}
					flag = true;
					EAHFCLCHNPL.MGBABOEPEIH(value2);
				}
			}
			if (!(uISwitchElement.PS != null) || !showPlatformHook.TryGetValue(uISwitchElement.PS.gameObject, out var value3))
			{
				continue;
			}
			showPlatformHook.Remove(uISwitchElement.PS.gameObject);
			if (!flag)
			{
				if (value3.DNLDJJDBPAF != null)
				{
					showPlatformHook.Remove(value3.DNLDJJDBPAF.gameObject);
				}
				flag = true;
				EAHFCLCHNPL.MGBABOEPEIH(value3);
			}
		}
	}

	public void GGKJCGLJEKO()
	{
		if (GameRoot.Instance == null)
		{
			return;
		}
		JNPNBDMGFKB.JEJPLLIPMBJ adapterPlatform = GameRoot.Instance.AdapterPlatform;
		UISwitchElement[] array = elements;
		foreach (UISwitchElement uISwitchElement in array)
		{
			if (!PFIHAPAPCJF)
			{
				EDKEHIIFJHI(uISwitchElement);
			}
			uISwitchElement.GGKJCGLJEKO(adapterPlatform);
		}
		PFIHAPAPCJF = true;
		CDIJOOJHEGN = adapterPlatform;
	}

	public static GameObject MEBOKKPGOLO(Component BPNAMLNEDMJ, JNPNBDMGFKB.JEJPLLIPMBJ FOMFAONJJPG)
	{
		if (BPNAMLNEDMJ == null)
		{
			return null;
		}
		if (showPlatformHook.TryGetValue(BPNAMLNEDMJ.gameObject, out var value))
		{
			Component component = value.DHAHANAGPJP(FOMFAONJJPG);
			if (component != null)
			{
				return component.gameObject;
			}
		}
		return BPNAMLNEDMJ.gameObject;
	}

	public static bool AHAIJHDNMHI(GameObject BPNAMLNEDMJ)
	{
		if (NCLIFGJMABN.HMPIAHGAOHN())
		{
			JNPNBDMGFKB.JEJPLLIPMBJ adapterPlatform = GameRoot.Instance.AdapterPlatform;
			if (showPlatformHook.TryGetValue(BPNAMLNEDMJ, out var value))
			{
				if (value.NLIPJBADMNL(BPNAMLNEDMJ, adapterPlatform))
				{
					return value.DPLOAMHFIBC();
				}
				return NCLIFGJMABN.LEHIDDCFGEA();
			}
		}
		return BPNAMLNEDMJ.activeInHierarchy;
	}

	public void KDDEEOBIKOH()
	{
		if (CDIJOOJHEGN != GameRoot.Instance.AdapterPlatform)
		{
			GGKJCGLJEKO();
		}
	}

	public static bool MAHJDEDCDLO(Component BPNAMLNEDMJ)
	{
		if (!Application.isPlaying)
		{
			return false;
		}
		JNPNBDMGFKB.JEJPLLIPMBJ adapterPlatform = GameRoot.Instance.AdapterPlatform;
		if (showPlatformHook.TryGetValue(BPNAMLNEDMJ.gameObject, out var value))
		{
			if (value.NLIPJBADMNL(BPNAMLNEDMJ.gameObject, adapterPlatform))
			{
				return value.DPLOAMHFIBC();
			}
			return false;
		}
		return BPNAMLNEDMJ.gameObject.activeInHierarchy;
	}

	public static void NMMOFDFLMLL(UIContainer KGNMBIOBCLO)
	{
		if (!(KGNMBIOBCLO == null) && !(KGNMBIOBCLO.gameObject == null) && showPlatformHook.TryGetValue(KGNMBIOBCLO.gameObject, out var value))
		{
			GameObject key = KGNMBIOBCLO.JMMBMPEOOIA().gameObject;
			if (!showPlatformHook.ContainsKey(key))
			{
				showPlatformHook.Add(key, value);
				value.DNLDJJDBPAF = KGNMBIOBCLO.JMMBMPEOOIA();
			}
		}
	}

	public static void IIPEHNHLNBH(GameObject FPCBBCBABEO, JNPNBDMGFKB.JEJPLLIPMBJ LGBCHGNLDFN, GameObject ABOGHOLIIAI)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM() || FPCBBCBABEO == null)
		{
			return;
		}
		if (!showPlatformHook.TryGetValue(FPCBBCBABEO, out var value))
		{
			LoggerHelper.Error(FPCBBCBABEO.name + "没有被作为ElementSwitch的元素，无法进行运行时绑定多平台组件");
			return;
		}
		Component component = value.DHAHANAGPJP(LGBCHGNLDFN);
		if (component != null && component.gameObject == FPCBBCBABEO)
		{
			LoggerHelper.Error(FPCBBCBABEO.name + "和" + ABOGHOLIIAI.name + "都是来源于同一个平台的组件，无法进行绑定！！！");
			return;
		}
		if (showPlatformHook.TryGetValue(ABOGHOLIIAI, out var value2))
		{
			Component component2 = value2.DHAHANAGPJP(LGBCHGNLDFN);
			if (component2 == null || component2.gameObject != ABOGHOLIIAI)
			{
				LoggerHelper.Error($"{ABOGHOLIIAI.name}已被作为多平台组件且不归属于{LGBCHGNLDFN}，无法进行运行中绑定");
				return;
			}
			value2.GBEBFGNPAGK(LGBCHGNLDFN, null);
			showPlatformHook.Remove(ABOGHOLIIAI);
			UIContainer component3 = ABOGHOLIIAI.GetComponent<UIContainer>();
			if (LGBCHGNLDFN != JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation && component3 != null && component3.JMMBMPEOOIA() != null)
			{
				Button button = component3.JMMBMPEOOIA();
				if (button != null)
				{
					showPlatformHook.Remove(button.gameObject);
				}
			}
		}
		if (component != null)
		{
			showPlatformHook.Remove(component.gameObject);
			UIContainer component4 = component.GetComponent<UIContainer>();
			if (component4 != null)
			{
				Button button2 = component4.JMMBMPEOOIA();
				if (value.DNLDJJDBPAF == button2)
				{
					showPlatformHook.Remove(button2.gameObject);
					value.DNLDJJDBPAF = null;
				}
			}
			if (LGBCHGNLDFN != JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation && value.DNLDJJDBPAF == null)
			{
				UIContainer component5 = ABOGHOLIIAI.GetComponent<UIContainer>();
				if (component5 != null)
				{
					Button button3 = component5.JMMBMPEOOIA();
					if (button3 != null)
					{
						value.DNLDJJDBPAF = button3;
						showPlatformHook.Add(button3.gameObject, value);
					}
				}
			}
		}
		Component component6 = ABOGHOLIIAI.GetComponent<GFPSHintContainer>();
		if (component6 == null)
		{
			component6 = ABOGHOLIIAI.transform;
		}
		value.GBEBFGNPAGK(LGBCHGNLDFN, component6);
		showPlatformHook.Add(ABOGHOLIIAI, value);
	}

	public static bool MNJLGKIMIGP(Component BPNAMLNEDMJ)
	{
		if (!Application.isPlaying)
		{
			return false;
		}
		JNPNBDMGFKB.JEJPLLIPMBJ adapterPlatform = GameRoot.Instance.AdapterPlatform;
		if (showPlatformHook.TryGetValue(BPNAMLNEDMJ.gameObject, out var value))
		{
			if (value.NLIPJBADMNL(BPNAMLNEDMJ.gameObject, adapterPlatform))
			{
				return true;
			}
			return false;
		}
		return BPNAMLNEDMJ.gameObject.activeInHierarchy;
	}

	public static bool MAHJDEDCDLO(GameObject BPNAMLNEDMJ)
	{
		JNPNBDMGFKB.JEJPLLIPMBJ adapterPlatform = GameRoot.Instance.AdapterPlatform;
		if (showPlatformHook.TryGetValue(BPNAMLNEDMJ, out var value))
		{
			if (value.NLIPJBADMNL(BPNAMLNEDMJ, adapterPlatform))
			{
				return value.DPLOAMHFIBC();
			}
			return false;
		}
		return BPNAMLNEDMJ.activeInHierarchy;
	}

	public UIElementSwitch()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public static void LHOJMEIKEBA(Component BPNAMLNEDMJ, bool ECACABAAFDJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		MFDFFBDCLOO value;
		if (!ECACABAAFDJ)
		{
			BPNAMLNEDMJ.gameObject.SetActive(value: false);
		}
		else if (showPlatformHook.TryGetValue(BPNAMLNEDMJ.gameObject, out value))
		{
			bool active = HNPDKPBBNJF.JFPOPMMFDDA(BPNAMLNEDMJ);
			if (BPNAMLNEDMJ is GFPSHintContainer gFPSHintContainer)
			{
				gFPSHintContainer.KMKLIDFPBDC();
				BPNAMLNEDMJ.gameObject.SetActive(HNPDKPBBNJF.JONMPDBOIKA(BPNAMLNEDMJ) && gFPSHintContainer.GHBBPPICJHA);
			}
			else
			{
				BPNAMLNEDMJ.gameObject.SetActive(active);
			}
		}
		else
		{
			BPNAMLNEDMJ.gameObject.SetActive(value: true);
		}
	}

	public static void GDGBBEMKABF(GameObject FPCBBCBABEO, JNPNBDMGFKB.JEJPLLIPMBJ LGBCHGNLDFN)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM() || FPCBBCBABEO == null)
		{
			return;
		}
		if (!showPlatformHook.TryGetValue(FPCBBCBABEO, out var value))
		{
			LoggerHelper.Error(FPCBBCBABEO.name + "没有被作为ElementSwitch的元素，无法进行运行时解绑多平台组件");
			return;
		}
		Component component = value.DHAHANAGPJP(LGBCHGNLDFN);
		if (component != null && showPlatformHook.ContainsKey(component.gameObject))
		{
			showPlatformHook.Remove(component.gameObject);
			UIContainer component2 = component.GetComponent<UIContainer>();
			if (component2 != null)
			{
				Button button = component2.JMMBMPEOOIA();
				if (value.DNLDJJDBPAF == button)
				{
					showPlatformHook.Remove(button.gameObject);
					value.DNLDJJDBPAF = null;
				}
			}
		}
		value.APAMEJIJPED(LGBCHGNLDFN);
		Component component3 = value.DHAHANAGPJP(LGBCHGNLDFN);
		if (!(component3 != null))
		{
			return;
		}
		if (!showPlatformHook.ContainsKey(component3.gameObject))
		{
			showPlatformHook.Add(component3.gameObject, value);
		}
		if (LGBCHGNLDFN == JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation || !(value.DNLDJJDBPAF == null))
		{
			return;
		}
		UIContainer component4 = component.GetComponent<UIContainer>();
		if (component4 != null)
		{
			Button button2 = component4.JMMBMPEOOIA();
			if (button2 != null)
			{
				value.DNLDJJDBPAF = button2;
				showPlatformHook.Add(button2.gameObject, value);
			}
		}
	}

	public static GameObject OANLFLLJLIJ(Component BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return null;
		}
		if (showPlatformHook.TryGetValue(BPNAMLNEDMJ.gameObject, out var value))
		{
			JNPNBDMGFKB.JEJPLLIPMBJ adapterPlatform = GameRoot.Instance.AdapterPlatform;
			Component component = value.DHAHANAGPJP(adapterPlatform);
			if (component != null)
			{
				return component.gameObject;
			}
		}
		return BPNAMLNEDMJ.gameObject;
	}

	private void EDKEHIIFJHI(UISwitchElement GMJFDPFJNDK)
	{
		MFDFFBDCLOO mFDFFBDCLOO = null;
		if (GMJFDPFJNDK.Mobile != null)
		{
			GameObject gameObject = GMJFDPFJNDK.Mobile.gameObject;
			if (!showPlatformHook.ContainsKey(gameObject))
			{
				if (mFDFFBDCLOO == null)
				{
					mFDFFBDCLOO = EAHFCLCHNPL.MELJHACHKMH();
					mFDFFBDCLOO.LPGHBBNLIFA(GMJFDPFJNDK);
				}
				showPlatformHook.Add(gameObject, mFDFFBDCLOO);
			}
			UIContainer component = gameObject.GetComponent<UIContainer>();
			if (component != null && component.JMMBMPEOOIA() != null)
			{
				NMMOFDFLMLL(component);
			}
		}
		if (GMJFDPFJNDK.PC != null)
		{
			GameObject gameObject2 = GMJFDPFJNDK.PC.gameObject;
			if (!showPlatformHook.ContainsKey(gameObject2))
			{
				if (mFDFFBDCLOO == null)
				{
					mFDFFBDCLOO = EAHFCLCHNPL.MELJHACHKMH();
					mFDFFBDCLOO.LPGHBBNLIFA(GMJFDPFJNDK);
				}
				showPlatformHook.Add(gameObject2, mFDFFBDCLOO);
			}
			UIContainer component2 = gameObject2.GetComponent<UIContainer>();
			if (component2 != null && component2.JMMBMPEOOIA() != null)
			{
				NMMOFDFLMLL(component2);
			}
		}
		if (GMJFDPFJNDK.PS != null && !showPlatformHook.ContainsKey(GMJFDPFJNDK.PS.gameObject))
		{
			if (mFDFFBDCLOO == null)
			{
				mFDFFBDCLOO = EAHFCLCHNPL.MELJHACHKMH();
				mFDFFBDCLOO.LPGHBBNLIFA(GMJFDPFJNDK);
			}
			showPlatformHook.Add(GMJFDPFJNDK.PS.gameObject, mFDFFBDCLOO);
		}
	}

	private void OnDestroy()
	{
		FNLBLODPFFB();
	}

	public UISwitchElement LEMGIBKKPLM(string PIPJLKJDBMA)
	{
		UISwitchElement[] array = elements;
		foreach (UISwitchElement uISwitchElement in array)
		{
			if (uISwitchElement.name.Equals(PIPJLKJDBMA))
			{
				return uISwitchElement;
			}
		}
		return null;
	}

	public static bool IKLJGGMOBJA(Component BPNAMLNEDMJ, JNPNBDMGFKB.JEJPLLIPMBJ FOMFAONJJPG)
	{
		if (showPlatformHook.TryGetValue(BPNAMLNEDMJ.gameObject, out var value))
		{
			if (value.DHAHANAGPJP(FOMFAONJJPG) != null)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public void Awake()
	{
		GGKJCGLJEKO();
	}

	public Component OEJGNANDMDG(string PIPJLKJDBMA)
	{
		UISwitchElement uISwitchElement = LEMGIBKKPLM(PIPJLKJDBMA);
		if (uISwitchElement != null)
		{
			Component component = uISwitchElement.FGHMBFHNLMC();
			if (null != component)
			{
				return component;
			}
		}
		return null;
	}

	public static void HFNNGIKKGEP(Component BPNAMLNEDMJ)
	{
		if (!(BPNAMLNEDMJ == null) && showPlatformHook.TryGetValue(BPNAMLNEDMJ.gameObject, out var value))
		{
			Component component = value.DHAHANAGPJP(JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation);
			if (component != null && component is GFPSHintContainer gFPSHintContainer)
			{
				BPNAMLNEDMJ.gameObject.SetActive(HNPDKPBBNJF.JONMPDBOIKA(BPNAMLNEDMJ) && gFPSHintContainer.GHBBPPICJHA);
			}
		}
	}

	public void GGKJCGLJEKO(JNPNBDMGFKB.JEJPLLIPMBJ BGIDBEKAOGA)
	{
		UISwitchElement[] array = elements;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].GGKJCGLJEKO(BGIDBEKAOGA);
		}
	}
}
