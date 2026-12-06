using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IIHDGNAOLPM
{
	[CompilerGenerated]
	private sealed class ECHODGKBIJB
	{
		public Transform transChallengeItem;

		internal void HHKCBPHDNBP(object o)
		{
			if (transChallengeItem != null)
			{
				transChallengeItem.gameObject.SetActive(value: false);
			}
		}

		public ECHODGKBIJB()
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

	private Transform IJEOHIDGNGE;

	public IIHDGNAOLPM(IMACBEIAMOK DOOKDDOEPED, Transform KMJIHGABOMM)
	{
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		IJEOHIDGNGE = component.GMBACJEEACH<Transform>("mTransChallengeContent");
	}

	public void EICDANMMHBO(OGNDAJIEOHA.ENDMMDMBANB IHIJNGMLPPK)
	{
		ECHODGKBIJB CS_0024_003C_003E8__locals5 = new ECHODGKBIJB();
		if (!(Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is NPJHBDMNFLC) && !(Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is NIEPFPNHMBO))
		{
			return;
		}
		NLJMIDDLAFP nLJMIDDLAFP = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB;
		if (nLJMIDDLAFP == null)
		{
			return;
		}
		OJKLJBHFLLF oJKLJBHFLLF = null;
		if (nLJMIDDLAFP.MEFJMGAHFDG != null)
		{
			oJKLJBHFLLF = nLJMIDDLAFP.MEFJMGAHFDG;
		}
		uint num = 0u;
		if (oJKLJBHFLLF != null)
		{
			num = ((Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB == null || !Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.NBBFFJLIFIC) ? oJKLJBHFLLF.ILCLKEOEEBF : oJKLJBHFLLF.PGDHDKJAHLN);
		}
		RepeatedField<uint> repeatedField = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JPAPDACHEFJ.EODFAJBFABI;
		for (int i = 0; i < repeatedField.Length; i++)
		{
			uint num2 = repeatedField[i];
			if ((num & (uint)Math.Pow(2.0, i)) != 0 && num2 == IHIJNGMLPPK.DMLAAAJAFLL.IHCHOJFOAAJ)
			{
				return;
			}
		}
		CS_0024_003C_003E8__locals5.transChallengeItem = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/CombatChallengeItem.prefab", MOAEJIFDJCF: false)).transform;
		CS_0024_003C_003E8__locals5.transChallengeItem.SetParent(IJEOHIDGNGE, worldPositionStays: false);
		LuaBindingNew component = CS_0024_003C_003E8__locals5.transChallengeItem.GetComponent<LuaBindingNew>();
		Text text = component.GMBACJEEACH<Text>("mTextFail");
		Text text2 = component.GMBACJEEACH<Text>("mTextSucc");
		Text text3 = component.GMBACJEEACH<Text>("mText_Target");
		Image image = component.GMBACJEEACH<Image>("mIcon");
		Image image2 = component.GMBACJEEACH<Image>("mIconHero");
		Transform transform = component.JOKJKBCBJAG("mTransRoundMask").transform;
		text3.text = JPKBLHJDOAI.MEKONCAOKFG(IHIJNGMLPPK.DMLAAAJAFLL.JNKJGPLPKNN);
		bool flag = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.NBBFFJLIFIC ?? false;
		image.gameObject.SetActive(!flag);
		image2.gameObject.SetActive(flag);
		if (IHIJNGMLPPK.DCNCKLOKFJM == LHKFBABNPMG.State_Failed)
		{
			text.gameObject.SetActive(value: true);
			text2.gameObject.SetActive(value: false);
			ColorUtility.TryParseHtmlString("#ffffff", out var color);
			image.color = color;
			MMJCJHGDHGJ.DGGKOILCEBJ(image, 76f / 255f);
			image2.color = color;
			MMJCJHGDHGJ.DGGKOILCEBJ(image2, 76f / 255f);
		}
		else if (IHIJNGMLPPK.DCNCKLOKFJM == LHKFBABNPMG.State_Success)
		{
			text.gameObject.SetActive(value: false);
			text2.gameObject.SetActive(value: true);
			ColorUtility.TryParseHtmlString("#94E83A", out var color2);
			image.color = color2;
			image2.color = color2;
			transform.gameObject.SetActive(value: true);
		}
		if (IJEOHIDGNGE != null)
		{
			IJEOHIDGNGE.gameObject.SetActive(value: false);
			IJEOHIDGNGE.gameObject.SetActive(value: true);
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.4f, (object o) =>
		{
			if (CS_0024_003C_003E8__locals5.transChallengeItem != null)
			{
				CS_0024_003C_003E8__locals5.transChallengeItem.gameObject.SetActive(value: false);
			}
		});
	}
}
