using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UI.UIGizmos.Common.ComScreenItem;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class NNHAJKKJGGJ : Singleton<NNHAJKKJGGJ>
{
	[CompilerGenerated]
	private sealed class OKJMNLCIOII
	{
		public NNHAJKKJGGJ _003C_003E4__this;

		public GameObject itemRectObj;

		public GameObject scrollRectObj;

		internal void BIALBKIMAFO(Unit unit)
		{
			_003C_003E4__this.MAOKHGLOKKB(itemRectObj.GetComponent<RectTransform>(), scrollRectObj.GetComponent<ScrollRect>());
		}

		public OKJMNLCIOII()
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
	private sealed class JJOIDKKODEG
	{
		public NNHAJKKJGGJ _003C_003E4__this;

		public GameObject itemRectObj;

		public GameObject scrollRectObj;

		internal void GELEICGJCNL(Unit unit)
		{
			_003C_003E4__this.KGFAIKJIDCH(itemRectObj.GetComponent<RectTransform>(), scrollRectObj.GetComponent<ScrollRect>(), 0f);
		}

		public JJOIDKKODEG()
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

	public Rect ODKMBEEDKME;

	private DHOPFLNKHNK MIOAPELLMAI;

	public ComScreenItemV2Decompose NKBANDLJEBF(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = true)
	{
		return AMONDLLFAHA<ComScreenItemV2Decompose>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, null, Array.Empty<object>());
	}

	public ComScreenItemV2Guild MICJGLNLPFG(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null)
	{
		return AMONDLLFAHA<ComScreenItemV2Guild>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2VoicePlot LILINHNMCDJ(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null)
	{
		return AMONDLLFAHA<ComScreenItemV2VoicePlot>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2ESWeaponChr LOPCNGDNAHC(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null)
	{
		return AMONDLLFAHA<ComScreenItemV2ESWeaponChr>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2Formula GPHKDIEPDCE(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = true)
	{
		return AMONDLLFAHA<ComScreenItemV2Formula>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, null, Array.Empty<object>());
	}

	public ComScreenItemV2WorldBossChrSupport KCGMNPGBOCA(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, object KADMGCKFHND = null)
	{
		return AMONDLLFAHA<ComScreenItemV2WorldBossChrSupport>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, MJFOEKIIKNI: false, KADMGCKFHND, Array.Empty<object>());
	}

	public void BOGAIOIAONA()
	{
		MIOAPELLMAI.FALCDMCOLAO();
	}

	public ComScreenItemV2 CONLMGBFCPB(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB)
	{
		return AMONDLLFAHA<ComScreenItemV2CustomSticker>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2WeaponPart DECDHGDHCJA(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, int CBJNDIILHBB = 0, bool CFLEKEBOLJJ = true, bool OGIJNIMGJDO = false)
	{
		ComScreenItemV2WeaponPart comScreenItemV2WeaponPart = AMONDLLFAHA<ComScreenItemV2WeaponPart>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: true, null, Array.Empty<object>());
		comScreenItemV2WeaponPart.DCPIPPLDOFG = CBJNDIILHBB;
		comScreenItemV2WeaponPart.BJBJIOLLKIB = OGIJNIMGJDO;
		comScreenItemV2WeaponPart.AFCBDPIKLJJ = CFLEKEBOLJJ;
		return comScreenItemV2WeaponPart;
	}

	public ComScreenItemV2GuildGun PBEAAIHOLAO(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2GuildGun>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2LobbyMedal BNEMMGPLHEI(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI, object LCHDHKPOFMB)
	{
		return AMONDLLFAHA<ComScreenItemV2LobbyMedal>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: true, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2ESFormationGun NLMPLJGGDGJ(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2ESFormationGun>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2RemouldPluginBase JJEPDEHBGLI(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = true)
	{
		return AMONDLLFAHA<ComScreenItemV2RemouldPluginBase>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, null, Array.Empty<object>());
	}

	public static float HJEBELBOCIJ(RectTransform AHKOKMMOBLO, ScrollRect DGDEAALIDFK)
	{
		Rect rect = DGDEAALIDFK.GetComponent<RectTransform>().rect;
		float height = rect.height;
		float width = rect.width;
		RectTransform viewport = DGDEAALIDFK.viewport;
		_ = DGDEAALIDFK.content;
		Rect rect2 = NAKAIADLDOB(viewport, AHKOKMMOBLO);
		if (DGDEAALIDFK.vertical)
		{
			float num = rect2.yMax - height / 2f;
			float num2 = rect2.yMin + height / 2f;
			float result = 0f;
			if (num > 0f)
			{
				result = -1f * num;
			}
			if (num2 < 0f)
			{
				result = -1f * num2;
			}
			return result;
		}
		float num3 = rect2.xMax - width / 2f;
		float num4 = rect2.xMin + width / 2f;
		float result2 = 0f;
		if (num3 > 0f)
		{
			result2 = -1f * num3;
		}
		if (num4 < 0f)
		{
			result2 = -1f * num4;
		}
		return result2;
	}

	public ComScreenItemV2 NKJEBDJNIJD(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB)
	{
		return AMONDLLFAHA<ComScreenItemV2CookLoveFood>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public static Vector2 ICINEKMKMGB(RectTransform DHCNDEABCNH, RectTransform AHKOKMMOBLO)
	{
		float height = DHCNDEABCNH.GetComponent<RectTransform>().rect.height;
		float width = DHCNDEABCNH.GetComponent<RectTransform>().rect.width;
		return ENHIMNNOEOH(DHCNDEABCNH, AHKOKMMOBLO, width, height);
	}

	public void MAOKHGLOKKB(RectTransform AHKOKMMOBLO, ScrollRect DGDEAALIDFK)
	{
		if (!(DGDEAALIDFK == null))
		{
			RectTransform content = DGDEAALIDFK.content;
			float num = HJEBELBOCIJ(AHKOKMMOBLO, DGDEAALIDFK);
			Vector2 anchoredPosition = content.anchoredPosition;
			anchoredPosition.y += num;
			content.anchoredPosition = anchoredPosition;
		}
	}

	public ComScreenItemV2PublicTalent HKKPKGAOKJH(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, int CBJNDIILHBB = 0)
	{
		bool activeSelf = PFIKKHLKCJB.activeSelf;
		PFIKKHLKCJB.SetActive(value: false);
		ComScreenItemV2PublicTalent comScreenItemV2PublicTalent = GMBACJEEACH<ComScreenItemV2PublicTalent>(PFIKKHLKCJB, NLGHKEIMJDB, MJFOEKIIKNI: false, null, Array.Empty<object>());
		comScreenItemV2PublicTalent.ELJBEGGFCNM(JPFCMHEDDEJ);
		comScreenItemV2PublicTalent.MEPGDMBOEJG(NIAOPGNHFEI);
		PFIKKHLKCJB.SetActive(activeSelf);
		return comScreenItemV2PublicTalent;
	}

	public ComScreenItemV2SupportChip FMGIOJJCDMH(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = true)
	{
		return AMONDLLFAHA<ComScreenItemV2SupportChip>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, null, Array.Empty<object>());
	}

	public ComScreenItemV2RemouldPluginBase JDNOEGGCKMC(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, object LCHDHKPOFMB = null, bool EMOIPPNLMFM = false, params object[] PDDJJPFGMJO)
	{
		return AMONDLLFAHA<ComScreenItemV2RemouldPluginDecompose>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, EMOIPPNLMFM, LCHDHKPOFMB, PDDJJPFGMJO);
	}

	public ComScreenItemV2 NEJIMAFHFBG(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB)
	{
		return AMONDLLFAHA<ComScreenItemV2CookBook>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, MJFOEKIIKNI: true, null, Array.Empty<object>());
	}

	public ComScreenItemV2 OEELDIKCPCM(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB)
	{
		return AMONDLLFAHA<ComScreenItemV2DarkovHandbookItem>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2WeaponPartPowerUp NJHHNOLKJHN(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null)
	{
		return AMONDLLFAHA<ComScreenItemV2WeaponPartPowerUp>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: true, null, Array.Empty<object>());
	}

	public ComScreenItemV2Gun EMGIGOAJONI(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2Gun>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public void HBCFHNNOPBK(RectTransform JJOJAPPPGBB, RectTransform FCMKJABEDAA, bool PHHEFGADGBK = true)
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(JJOJAPPPGBB);
		LayoutRebuilder.ForceRebuildLayoutImmediate(FCMKJABEDAA);
		Vector2 vector = new Vector2(0f, (JJOJAPPPGBB.rect.size.y + FCMKJABEDAA.rect.size.y) / 2f);
		VerticalLayoutGroup component = FCMKJABEDAA.GetComponent<VerticalLayoutGroup>();
		RectOffset padding = component.padding;
		Canvas canvas = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC;
		if (null != component)
		{
			if (PHHEFGADGBK)
			{
				vector.y -= padding.top;
			}
			else
			{
				vector.y += padding.bottom;
			}
		}
		if (PHHEFGADGBK)
		{
			FCMKJABEDAA.anchoredPosition = JJOJAPPPGBB.anchoredPosition - vector;
		}
		else
		{
			FCMKJABEDAA.anchoredPosition = JJOJAPPPGBB.anchoredPosition + vector;
		}
		Rect rect = NAKAIADLDOB(canvas.transform, FCMKJABEDAA);
		float num = rect.yMin;
		if (!PHHEFGADGBK)
		{
			num = rect.yMax;
		}
		float num2 = (0f - canvas.GetComponent<CanvasScaler>().referenceResolution.y) / 2f;
		if (!(num < num2))
		{
			return;
		}
		if (null != component)
		{
			if (PHHEFGADGBK)
			{
				vector.y += padding.top;
				vector.y += padding.bottom;
			}
			else
			{
				vector.y -= padding.top;
				vector.y -= padding.bottom;
			}
		}
		FCMKJABEDAA.anchoredPosition = JJOJAPPPGBB.anchoredPosition + vector;
	}

	public static Rect NAKAIADLDOB(Transform IIHMKDNGOAA, Transform IIFNEBFEMAN)
	{
		RectTransform rectTransform = IIFNEBFEMAN as RectTransform;
		if (null == rectTransform)
		{
			return new Rect(Vector3.zero, Vector3.zero);
		}
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		Matrix4x4 worldToLocalMatrix = IIHMKDNGOAA.worldToLocalMatrix;
		Vector3[] array = new Vector3[4];
		rectTransform.GetWorldCorners(array);
		for (int i = 0; i < 4; i++)
		{
			Vector3 lhs = worldToLocalMatrix.MultiplyPoint3x4(array[i]);
			vector = Vector3.Min(lhs, vector);
			vector2 = Vector3.Max(lhs, vector2);
		}
		return new Rect(vector, vector2 - vector);
	}

	private T GMBACJEEACH<T>(GameObject PFIKKHLKCJB, Action NLGHKEIMJDB, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null, params object[] PDDJJPFGMJO) where T : ComScreenItemV2
	{
		Transform transform = UnityEngine.Object.Instantiate(PFIKKHLKCJB.GetComponent<ScrollListChild>().childItem, PFIKKHLKCJB.transform);
		T val = transform.GetComponent<T>();
		if (val == null)
		{
			val = transform.gameObject.AddComponent<T>();
		}
		val.KGNEJHINBOB(PDDJJPFGMJO);
		val.FAGHHFMMNLH();
		if (LCHDHKPOFMB != null)
		{
			val.AMKMDIKFMGE(LCHDHKPOFMB);
		}
		val.OnValueChanged = NLGHKEIMJDB;
		val.IsMultipleChoice = MJFOEKIIKNI;
		val.NHGANGHNBGP();
		return val;
	}

	public ComScreenItemV2ESOutsideStore DCGMJAPOOAB(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null)
	{
		return AMONDLLFAHA<ComScreenItemV2ESOutsideStore>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2 LGNAPBIEEAE(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB)
	{
		return AMONDLLFAHA<ComScreenItemV2RefrigeratorSticker>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2RogueChip GDPDNOJEPKE(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = true, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2RogueChip>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2SupportCoreChip ILKDPHBGPGJ(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = true)
	{
		return AMONDLLFAHA<ComScreenItemV2SupportCoreChip>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, null, Array.Empty<object>());
	}

	public ComScreenItemV2SupportBaseChip NNKAJCALAMA(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = true)
	{
		return AMONDLLFAHA<ComScreenItemV2SupportBaseChip>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, null, Array.Empty<object>());
	}

	public ComScreenItemV2 MKJGPNBDLGH(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB)
	{
		return AMONDLLFAHA<ComScreenItemV2OrnamentSticker>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2CookBuffGun MBHBGDLMCKD(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2CookBuffGun>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2DormGun PMBKJBBBDCI(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2DormGun>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	private T AMONDLLFAHA<T>(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null, params object[] PDDJJPFGMJO) where T : ComScreenItemV2
	{
		T val = GMBACJEEACH<T>(PFIKKHLKCJB, NLGHKEIMJDB, MJFOEKIIKNI, LCHDHKPOFMB, PDDJJPFGMJO);
		val.ELJBEGGFCNM(JPFCMHEDDEJ);
		val.MEPGDMBOEJG(NIAOPGNHFEI);
		return val;
	}

	public ComScreenItemV2HandmadeInventory HGIPEDHEJDC(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2HandmadeInventory>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2 INOJMIHEPDI(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, uint JAHPAJMKMAA)
	{
		ComScreenItemV2StickerBg comScreenItemV2StickerBg = AMONDLLFAHA<ComScreenItemV2StickerBg>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, MJFOEKIIKNI: false, null, Array.Empty<object>());
		comScreenItemV2StickerBg.EOMIHHDDAEN(JAHPAJMKMAA);
		return comScreenItemV2StickerBg;
	}

	public ComScreenItemV2_PresetTeamTalent OBKGPKFHILO(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false)
	{
		return AMONDLLFAHA<ComScreenItemV2_PresetTeamTalent>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, null, Array.Empty<object>());
	}

	public ComScreenItemV2EmbattleGun EMGIGOAJONI<T>(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null) where T : PAEIKICPDMA
	{
		return AMONDLLFAHA<ComScreenItemV2EmbattleGun>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public void HBCFHNNOPBK(GameObject JJOJAPPPGBB, GameObject FCMKJABEDAA, bool PHHEFGADGBK = true)
	{
		HBCFHNNOPBK(JJOJAPPPGBB.GetComponent<RectTransform>(), FCMKJABEDAA.GetComponent<RectTransform>(), PHHEFGADGBK);
	}

	public ComScreenItemV2Assist JKHPCDEFFDK(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2Assist>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2TpsShoot_OpenFireModel DOFCOGGLEOD(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null)
	{
		return AMONDLLFAHA<ComScreenItemV2TpsShoot_OpenFireModel>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2RepositoryDecompose DKNCGMNLOKJ(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, object LCHDHKPOFMB = null, bool EMOIPPNLMFM = false)
	{
		return AMONDLLFAHA<ComScreenItemV2RepositoryDecompose>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, EMOIPPNLMFM, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2ESDecomposeQuickSelect LFJBECLJHKP(GameObject PFIKKHLKCJB, List<CELIGHEOLLK> KIHGHGCCPAB, Action NLGHKEIMJDB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2ESDecomposeQuickSelect>(PFIKKHLKCJB, null, NLGHKEIMJDB, null, MJFOEKIIKNI: false, KIHGHGCCPAB, Array.Empty<object>());
	}

	public ComScreenItemV2 NBECGDINMEP(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2LobbyWeapon>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2GachaGun HOCMECHPDEF(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2GachaGun>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2SelectSort LIJOJIPLOEE(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null)
	{
		return AMONDLLFAHA<ComScreenItemV2SelectSort>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public DarkZoneRepoComScreenItemV2 EAMCLAFLNCM(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, int CBJNDIILHBB = 0)
	{
		DarkZoneRepoComScreenItemV2 darkZoneRepoComScreenItemV = AMONDLLFAHA<DarkZoneRepoComScreenItemV2>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
		darkZoneRepoComScreenItemV.DCPIPPLDOFG = CBJNDIILHBB;
		return darkZoneRepoComScreenItemV;
	}

	public ComScreenItemV2EndlessTower KOBBNHFPACO(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = true)
	{
		return AMONDLLFAHA<ComScreenItemV2EndlessTower>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, null, Array.Empty<object>());
	}

	public ComScreenItemV2 GIPMDINICKO(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2Weapon>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2PublicSkill OGOECDNKFLP(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, int CBJNDIILHBB = 0)
	{
		return AMONDLLFAHA<ComScreenItemV2PublicSkill>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public void OLCBIBPNMBA(GameObject FNAKJPGDJML, GameObject NBEMBLLBGBD)
	{
		JJOIDKKODEG CS_0024_003C_003E8__locals6 = new JJOIDKKODEG();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.itemRectObj = FNAKJPGDJML;
		CS_0024_003C_003E8__locals6.scrollRectObj = NBEMBLLBGBD;
		Observable.NextFrame().Subscribe((Unit unit) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.KGFAIKJIDCH(CS_0024_003C_003E8__locals6.itemRectObj.GetComponent<RectTransform>(), CS_0024_003C_003E8__locals6.scrollRectObj.GetComponent<ScrollRect>(), 0f);
		});
	}

	public ComScreenItemV2Robot FKMBNIEMALK(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = true)
	{
		return AMONDLLFAHA<ComScreenItemV2Robot>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, null, Array.Empty<object>());
	}

	public ComScreenItemV2Souvenir EJLIILEDFIJ(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, int CBJNDIILHBB = 0)
	{
		return AMONDLLFAHA<ComScreenItemV2Souvenir>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2WeaponSkin IFLCEHKBEAM(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null)
	{
		return AMONDLLFAHA<ComScreenItemV2WeaponSkin>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2TpsShoot_CasterSkillModel NGLPBOBBDFF(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null)
	{
		return AMONDLLFAHA<ComScreenItemV2TpsShoot_CasterSkillModel>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2KittyCat IAPMCACBICP(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, int CBJNDIILHBB = 0)
	{
		return AMONDLLFAHA<ComScreenItemV2KittyCat>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2ESScienceCompose MJHGEDMBAPP(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null)
	{
		return AMONDLLFAHA<ComScreenItemV2ESScienceCompose>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: true, null, Array.Empty<object>());
	}

	public ComScreenItemV2 ADGIIDFINIE(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB)
	{
		return AMONDLLFAHA<ComScreenItemV2FurnitureOutfit>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	private static Vector2 ICINEKMKMGB(RectTransform AHKOKMMOBLO, ScrollRect DGDEAALIDFK, float GIANBBJADPH)
	{
		Rect rect = DGDEAALIDFK.GetComponent<RectTransform>().rect;
		float height = rect.height;
		float width = rect.width;
		RectTransform viewport = DGDEAALIDFK.viewport;
		_ = DGDEAALIDFK.content;
		Rect rect2 = NAKAIADLDOB(viewport, AHKOKMMOBLO);
		Vector2 pivot = DGDEAALIDFK.GetComponent<RectTransform>().pivot;
		Vector2 zero = Vector2.zero;
		if (DGDEAALIDFK.vertical)
		{
			zero.y = height * (1f - pivot.y + GIANBBJADPH) - rect2.yMax;
		}
		else
		{
			zero.x = width * (pivot.x + GIANBBJADPH) - rect2.xMin;
		}
		return zero;
	}

	public ComScreenItemV2GuildWarGun COCFMGCKMAF(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2GuildWarGun>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2RepositoryDecomposeWeaponPart HAOIPPJIFPG(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, object LCHDHKPOFMB = null, bool EMOIPPNLMFM = false, params object[] PDDJJPFGMJO)
	{
		return AMONDLLFAHA<ComScreenItemV2RepositoryDecomposeWeaponPart>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, EMOIPPNLMFM, LCHDHKPOFMB, PDDJJPFGMJO);
	}

	public T BOOLIDOFCNF<T>(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, object LCHDHKPOFMB = null, bool EMOIPPNLMFM = false, params object[] PDDJJPFGMJO) where T : ComScreenItemV2
	{
		return AMONDLLFAHA<T>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, EMOIPPNLMFM, LCHDHKPOFMB, PDDJJPFGMJO);
	}

	public TalentSkillItem GFMGLLPPGHK(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, int CBJNDIILHBB = 0)
	{
		bool activeSelf = PFIKKHLKCJB.activeSelf;
		PFIKKHLKCJB.SetActive(value: false);
		TalentSkillItem talentSkillItem = GMBACJEEACH<TalentSkillItem>(PFIKKHLKCJB, NLGHKEIMJDB, MJFOEKIIKNI: false, null, Array.Empty<object>());
		talentSkillItem.ELJBEGGFCNM(JPFCMHEDDEJ);
		talentSkillItem.MEPGDMBOEJG(NIAOPGNHFEI);
		PFIKKHLKCJB.SetActive(activeSelf);
		return talentSkillItem;
	}

	public ComScreenItemV2 MAAMHOHHNJH(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2LobbyHandmade>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2Talent GBLMBAAFIIM(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false)
	{
		return AMONDLLFAHA<ComScreenItemV2Talent>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, null, Array.Empty<object>());
	}

	public ComScreenItemV2LobbyGun BDLGCKNEJJF(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2LobbyGun>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2 APDKPACHKDP(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB)
	{
		return AMONDLLFAHA<ComScreenItemV2FoodMat>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2 KADEGAJEBFE(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB)
	{
		return AMONDLLFAHA<ComScreenItemV2CookAttrFood>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public void PPCKPAIJFDK(DHOPFLNKHNK AACBBNIIOMF)
	{
		MIOAPELLMAI = AACBBNIIOMF;
	}

	public bool INKFICKDAML()
	{
		if (MIOAPELLMAI != null)
		{
			return MIOAPELLMAI.CPFDFBDLDFF;
		}
		return false;
	}

	public ComScreenItemV2 KDEHNPHKGIP(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB)
	{
		return AMONDLLFAHA<ComScreenItemV2CookFood>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public void MAOKHGLOKKB(GameObject FNAKJPGDJML, GameObject NBEMBLLBGBD)
	{
		OKJMNLCIOII CS_0024_003C_003E8__locals6 = new OKJMNLCIOII();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.itemRectObj = FNAKJPGDJML;
		CS_0024_003C_003E8__locals6.scrollRectObj = NBEMBLLBGBD;
		Observable.NextFrame().Subscribe((Unit unit) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.MAOKHGLOKKB(CS_0024_003C_003E8__locals6.itemRectObj.GetComponent<RectTransform>(), CS_0024_003C_003E8__locals6.scrollRectObj.GetComponent<ScrollRect>());
		});
	}

	public ComScreenItemV2RemouldPluginReplace KPCHJBOAKPH(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, uint NLICOIEBJDC, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = true)
	{
		ComScreenItemV2RemouldPluginReplace comScreenItemV2RemouldPluginReplace = GMBACJEEACH<ComScreenItemV2RemouldPluginReplace>(PFIKKHLKCJB, NLGHKEIMJDB, MJFOEKIIKNI, null, Array.Empty<object>());
		comScreenItemV2RemouldPluginReplace.MOKJDJEMCMH(NLICOIEBJDC);
		comScreenItemV2RemouldPluginReplace.ELJBEGGFCNM(JPFCMHEDDEJ);
		comScreenItemV2RemouldPluginReplace.MEPGDMBOEJG(NIAOPGNHFEI);
		return comScreenItemV2RemouldPluginReplace;
	}

	public ComScreenItemV2 JNJPJIMFBIB(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB)
	{
		return AMONDLLFAHA<ComScreenItemV2Scheme>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2 HMIDANBCKMM(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2LobbyFurniture>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2ESDecompose IBAFAPOLKLM(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null)
	{
		return AMONDLLFAHA<ComScreenItemV2ESDecompose>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	private static Vector2 ENHIMNNOEOH(Transform DHCNDEABCNH, Transform AHKOKMMOBLO, float GHMICEOOBKK, float AKHEKMMLPIP)
	{
		Rect rect = NAKAIADLDOB(DHCNDEABCNH, AHKOKMMOBLO);
		float num = rect.yMax - AKHEKMMLPIP / 2f;
		float num2 = rect.yMin + AKHEKMMLPIP / 2f;
		float y = 0f;
		if (num > 0f)
		{
			y = -1f * num;
		}
		if (num2 < 0f)
		{
			y = -1f * num2;
		}
		Vector2 result = default;
		result.y = y;
		float num3 = rect.xMax - GHMICEOOBKK / 2f;
		float num4 = rect.xMin + GHMICEOOBKK / 2f;
		float x = 0f;
		if (num3 > 0f)
		{
			x = -1f * num3;
		}
		if (num4 < 0f)
		{
			x = -1f * num4;
		}
		result.x = x;
		return result;
	}

	public HandbookFilter ACIMBAKCILH(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = true, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<HandbookFilter>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2KittyCoffee MNJDGGPLLCH(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, int CBJNDIILHBB = 0)
	{
		return AMONDLLFAHA<ComScreenItemV2KittyCoffee>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2ESKillEffect FMBHMDBFFIB(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null)
	{
		return AMONDLLFAHA<ComScreenItemV2ESKillEffect>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	private void KGFAIKJIDCH(RectTransform AHKOKMMOBLO, ScrollRect DGDEAALIDFK, float GNKMFIDAFLO)
	{
		if (!(DGDEAALIDFK == null))
		{
			RectTransform content = DGDEAALIDFK.content;
			Vector2 vector = ICINEKMKMGB(AHKOKMMOBLO, DGDEAALIDFK, GNKMFIDAFLO);
			Vector2 anchoredPosition = content.anchoredPosition;
			anchoredPosition += vector;
			content.anchoredPosition = anchoredPosition;
		}
	}

	public ComScreenItemV2Friend POABCIDENCI(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, bool MJFOEKIIKNI = false, object LCHDHKPOFMB = null)
	{
		return AMONDLLFAHA<ComScreenItemV2Friend>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI, LCHDHKPOFMB, Array.Empty<object>());
	}

	public ComScreenItemV2 OLPGIPDHHNF(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB)
	{
		return AMONDLLFAHA<ComScreenItemV2FurnitureTheme>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, null, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2ESWeaponSkinChr JANLJCMLHAL(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null)
	{
		return AMONDLLFAHA<ComScreenItemV2ESWeaponSkinChr>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}

	public ComScreenItemV2KittyGuest IIBDIEDGBLD(GameObject PFIKKHLKCJB, object JPFCMHEDDEJ, Action NLGHKEIMJDB, GameObject NIAOPGNHFEI = null, int CBJNDIILHBB = 0)
	{
		return AMONDLLFAHA<ComScreenItemV2KittyGuest>(PFIKKHLKCJB, JPFCMHEDDEJ, NLGHKEIMJDB, NIAOPGNHFEI, MJFOEKIIKNI: false, null, Array.Empty<object>());
	}
}
