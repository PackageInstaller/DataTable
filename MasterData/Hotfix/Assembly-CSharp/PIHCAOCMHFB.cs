using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PIHCAOCMHFB
{
	private GameObject AAFLPOEJELP;

	private RawImage IAADKIDONBM;

	private RenderTexture JCNCGAEBBLJ;

	[CompilerGenerated]
	private readonly Text NDCGFAAFIHA__BackingField;

	[CompilerGenerated]
	private readonly Text GFHEOEHKMNK__BackingField;

	[CompilerGenerated]
	private readonly Text GHKJCDBNALN__BackingField;

	public GameObject LLJMDMEOLKJ => AAFLPOEJELP;

	public Text BPDLGNHLNJK
	{
		[CompilerGenerated]
		get
		{
			return NDCGFAAFIHA__BackingField;
		}
	}

	public Text CJPNIKIIHBO
	{
		[CompilerGenerated]
		get
		{
			return GFHEOEHKMNK__BackingField;
		}
	}

	public Text GEDELJBMPCN
	{
		[CompilerGenerated]
		get
		{
			return GHKJCDBNALN__BackingField;
		}
	}

	public RenderTexture DJOEBGPEPCA
	{
		get
		{
			if (JCNCGAEBBLJ == null)
			{
				Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
				float num = Singleton<MBHDLHCPHHN>.Instance.COIDGLLAMHB();
				Rect rect = IAADKIDONBM.rectTransform.rect;
				float num2 = rect.width / rect.height;
				float num3 = (float)camera.pixelWidth * 1f / (float)camera.pixelHeight;
				float num4 = num2 / num3;
				Vector2Int vector2Int = new Vector2Int((int)((float)camera.pixelWidth * num * num4), (int)((float)camera.pixelHeight * num));
				JCNCGAEBBLJ = RenderTexture.GetTemporary(vector2Int.x, vector2Int.y, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
				IAADKIDONBM.texture = JCNCGAEBBLJ;
			}
			return JCNCGAEBBLJ;
		}
	}

	public PIHCAOCMHFB(Transform IIHMKDNGOAA)
	{
		AAFLPOEJELP = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/CombatCharacterShowDialog.prefab");
		AAFLPOEJELP.transform.SetParent(IIHMKDNGOAA, worldPositionStays: false);
		AAFLPOEJELP.GetComponent<RectTransform>().ForceUpdateRectTransforms();
		LuaBindingNew component = AAFLPOEJELP.GetComponent<LuaBindingNew>();
		IAADKIDONBM = component.GMBACJEEACH<RawImage>("RTRawImage");
		AAFLPOEJELP.SetActive(value: false);
		NDCGFAAFIHA__BackingField = component.GMBACJEEACH<Text>("mSkillName");
		GFHEOEHKMNK__BackingField = component.GMBACJEEACH<Text>("mSupportName");
		GHKJCDBNALN__BackingField = component.GMBACJEEACH<Text>("mSlotName");
	}
}
