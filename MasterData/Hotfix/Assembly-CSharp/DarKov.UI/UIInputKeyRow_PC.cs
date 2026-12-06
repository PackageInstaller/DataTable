using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace DarKov.UI;

[ExecuteAlways]
public class UIInputKeyRow_PC : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class EFLKHHKGPLA
	{
		public UIInputKeyRow_PC _003C_003E4__this;

		public Transform child;

		public EFLKHHKGPLA()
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

		internal void PHLIOFDAKCO()
		{
			_003C_003E4__this.KCAEOOFGDIO(child);
		}
	}

	[SerializeField]
	private List<InputKeyToken> tokens = new List<InputKeyToken>();

	[SerializeField]
	private GameObject keyCapPrefab;

	[SerializeField]
	private GameObject iconPrefab;

	[SerializeField]
	private GameObject separatorPrefab;

	[SerializeField]
	private GameObject i18nPrefab;

	private readonly List<GameObject> GIILNGIAJLE = new List<GameObject>();

	private readonly List<EDBCJCMPAHC> MNMIPBJMCDA = new List<EDBCJCMPAHC>();

	private bool DNNIKHJAMPK;

	public event Action<int> JEGDOINNJBG;

	public void FNEGDOACHAB(CNHLOBBMOPE IJCIDCPAGHL)
	{
		if (IJCIDCPAGHL == null || tokens == null)
		{
			return;
		}
		for (int i = 0; i < tokens.Count; i++)
		{
			InputKeyToken inputKeyToken = tokens.get_Item(i);
			if (inputKeyToken.type == EDBCJCMPAHC.Key && inputKeyToken.keyCode != KeyCode.None)
			{
				Button button = IMFFPPOKGGL(i);
				if (button != null)
				{
					IJCIDCPAGHL.FIEKLPCOAKP(inputKeyToken.keyCode, button);
				}
			}
		}
	}

	private void OnEnable()
	{
		if (Application.isPlaying)
		{
			if (!DNNIKHJAMPK)
			{
				FDCHEKJPFDJ();
				DNNIKHJAMPK = true;
			}
		}
		else
		{
			FDCHEKJPFDJ();
		}
	}

	private void MEGBENKDIPG(UITemplate LDKKJJFBOLA, string FCMKJABEDAA)
	{
		if (LDKKJJFBOLA.Texts != null && LDKKJJFBOLA.Texts.Length != 0 && LDKKJJFBOLA.Texts[0] != null)
		{
			LDKKJJFBOLA.Texts[0].text = FCMKJABEDAA;
		}
	}

	private void GEBGLOIOHON()
	{
	}

	private static string DBAAILLKGKD(InputKeyToken FLJLLILPOHI)
	{
		if (FLJLLILPOHI.hintId <= 0)
		{
			return FLJLLILPOHI.text;
		}
		LJKAONNAMOB lJKAONNAMOB = LKPKEOCIFAI.FJHELPGOLFH(FLJLLILPOHI.hintId);
		if (lJKAONNAMOB == null)
		{
			return FLJLLILPOHI.text;
		}
		return JPKBLHJDOAI.MEKONCAOKFG(lJKAONNAMOB.EIMFKKINHMG);
	}

	private void GIAFMNBPMEE(UITemplate LDKKJJFBOLA, InputKeyToken FLJLLILPOHI)
	{
		MEGBENKDIPG(LDKKJJFBOLA, DBAAILLKGKD(FLJLLILPOHI));
	}

	private void FAKDNDNLCEC(GameObject PJIBLJBPEAO)
	{
		EFLKHHKGPLA CS_0024_003C_003E8__locals4 = new EFLKHHKGPLA();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		Button component = PJIBLJBPEAO.GetComponent<Button>();
		if (!(component == null))
		{
			CS_0024_003C_003E8__locals4.child = PJIBLJBPEAO.transform;
			component.onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.KCAEOOFGDIO(CS_0024_003C_003E8__locals4.child);
			});
		}
	}

	public void LOBOGPEJPIN(List<InputKeyToken> LLHFJNGIMDL)
	{
		tokens = ((LLHFJNGIMDL != null) ? LLHFJNGIMDL : new List<InputKeyToken>());
		FDCHEKJPFDJ();
	}

	private GameObject MIOBHCLNPNB(EDBCJCMPAHC PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			EDBCJCMPAHC.Icon => iconPrefab, 
			EDBCJCMPAHC.Separator => separatorPrefab, 
			EDBCJCMPAHC.I18n => i18nPrefab, 
			_ => keyCapPrefab, 
		};
	}

	private void EMLHAHFBDJM(InputKeyToken FLJLLILPOHI, UITemplate LDKKJJFBOLA)
	{
		if (!(LDKKJJFBOLA == null))
		{
			switch (FLJLLILPOHI.type)
			{
			case EDBCJCMPAHC.Icon:
				HACMGHNIMIE(LDKKJJFBOLA, FLJLLILPOHI.icon);
				break;
			case EDBCJCMPAHC.I18n:
				GIAFMNBPMEE(LDKKJJFBOLA, FLJLLILPOHI);
				break;
			default:
				MEGBENKDIPG(LDKKJJFBOLA, FLJLLILPOHI.text);
				break;
			}
		}
	}

	public void FDCHEKJPFDJ()
	{
		int num = ((tokens != null) ? tokens.Count : 0);
		for (int num2 = GIILNGIAJLE.Count - 1; num2 >= num; num2--)
		{
			OHPHKOCAHFB(GIILNGIAJLE.get_Item(num2));
			GIILNGIAJLE.RemoveAt(num2);
			MNMIPBJMCDA.RemoveAt(num2);
		}
		for (int i = 0; i < num; i++)
		{
			InputKeyToken inputKeyToken = tokens.get_Item(i);
			GameObject gameObject = ((i < GIILNGIAJLE.Count) ? GIILNGIAJLE.get_Item(i) : null);
			if (gameObject != null && MNMIPBJMCDA.get_Item(i) == inputKeyToken.type)
			{
				EMLHAHFBDJM(inputKeyToken, gameObject.GetComponent<UITemplate>());
				MCDBLKIHKDG(gameObject, inputKeyToken);
				continue;
			}
			if (gameObject != null)
			{
				OHPHKOCAHFB(gameObject);
			}
			GameObject gameObject2 = FOMLOOJAAEN(inputKeyToken);
			if (i < GIILNGIAJLE.Count)
			{
				GIILNGIAJLE.set_Item(i, gameObject2);
				MNMIPBJMCDA.set_Item(i, inputKeyToken.type);
			}
			else
			{
				GIILNGIAJLE.Add(gameObject2);
				MNMIPBJMCDA.Add(inputKeyToken.type);
			}
		}
		for (int j = 0; j < GIILNGIAJLE.Count; j++)
		{
			if (GIILNGIAJLE.get_Item(j) != null && GIILNGIAJLE.get_Item(j).transform.GetSiblingIndex() != j)
			{
				GIILNGIAJLE.get_Item(j).transform.SetSiblingIndex(j);
			}
		}
		for (int num3 = transform.childCount - 1; num3 >= GIILNGIAJLE.Count; num3--)
		{
			OHPHKOCAHFB(transform.GetChild(num3).gameObject);
		}
	}

	private void KCAEOOFGDIO(Transform IIFNEBFEMAN)
	{
		if (!(IIFNEBFEMAN == null) && tokens != null)
		{
			int siblingIndex = IIFNEBFEMAN.GetSiblingIndex();
			if (siblingIndex >= 0 && siblingIndex < tokens.Count && FOEMOECPPDF(tokens.get_Item(siblingIndex)) && JEGDOINNJBG != null)
			{
				JEGDOINNJBG(siblingIndex);
			}
		}
	}

	private GameObject FOMLOOJAAEN(InputKeyToken FLJLLILPOHI)
	{
		GameObject gameObject = MIOBHCLNPNB(FLJLLILPOHI.type);
		if (gameObject == null)
		{
			return null;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, transform);
		GNENFLGKBBM(gameObject2);
		EMLHAHFBDJM(FLJLLILPOHI, gameObject2.GetComponent<UITemplate>());
		FAKDNDNLCEC(gameObject2);
		MCDBLKIHKDG(gameObject2, FLJLLILPOHI);
		return gameObject2;
	}

	private void OHPHKOCAHFB(GameObject PJIBLJBPEAO)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/<< 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			if (4 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0012: ldloc 213 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0016: Invalid branch target*/;
		}
		if (/*Error near IL_001e: Stack underflow*/ < /*Error near IL_001e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001e: Read out of bounds.*/;
	}

	private static bool FOEMOECPPDF(InputKeyToken FLJLLILPOHI)
	{
		if (FLJLLILPOHI != null && FLJLLILPOHI.clickable)
		{
			if (FLJLLILPOHI.type != EDBCJCMPAHC.Key)
			{
				return FLJLLILPOHI.type == EDBCJCMPAHC.Icon;
			}
			return true;
		}
		return false;
	}

	private void MCDBLKIHKDG(GameObject PJIBLJBPEAO, InputKeyToken FLJLLILPOHI)
	{
		Button component = PJIBLJBPEAO.GetComponent<Button>();
		if (component != null)
		{
			component.interactable = FOEMOECPPDF(FLJLLILPOHI);
		}
	}

	public Button IMFFPPOKGGL(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= GIILNGIAJLE.Count || GIILNGIAJLE.get_Item(JFDBEBMJNEE) == null)
		{
			return null;
		}
		return GIILNGIAJLE.get_Item(JFDBEBMJNEE).GetComponent<Button>();
	}

	private static void GNENFLGKBBM(GameObject PJIBLJBPEAO)
	{
	}

	private void HACMGHNIMIE(UITemplate LDKKJJFBOLA, Sprite IFECOKPIPNB)
	{
		if (LDKKJJFBOLA.Images != null && LDKKJJFBOLA.Images.Length != 0 && LDKKJJFBOLA.Images[0] != null)
		{
			LDKKJJFBOLA.Images[0].sprite = IFECOKPIPNB;
		}
	}
}
