using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class NewBDCardIconItem : AUIItemView
{
	private const string Ani_NewBDCardIconItem_1 = "Ani_NewBDCardIconItem_1";

	private const string Ani_NewBDCardIconItem_2 = "Ani_NewBDCardIconItem_2";

	private const string Ani_NewBDCardIconItem_3 = "Ani_NewBDCardIconItem_3";

	private const string Ani_NewBDCardIconItem_4 = "Ani_NewBDCardIconItem_4";

	private const string Ani_RoleBDCardIconItem_1 = "Ani_RoleBDCardIconItem_1";

	private const string Ani_RoleBDCardIconItem_2 = "Ani_RoleBDCardIconItem_2";

	private const string Ani_RoleBDCardIconItem_3 = "Ani_RoleBDCardIconItem_3";

	private const string Ani_RoleBDCardIconItem_4 = "Ani_RoleBDCardIconItem_4";

	private const string Img_BDCardBG_Green = "Img_BuildCard_Bd_Frm_Green.png";

	private const string Img_BDCardBG_Blue = "Img_BuildCard_Bd_Frm_Blue.png";

	private const string Img_BDCardBG_Purple = "Img_BuildCard_Bd_Frm_Purple.png";

	private const string Img_BDCardBG_Yellow = "Img_BuildCard_Bd_Frm_Yellow.png";

	private bool isRoleBD;

	private Animation ani_newGet;

	private Animation ani_skillQuality;

	private Image imgBgQuality;

	private Image imgIcon;

	private GameObject goEmpty;

	private GameObject goNormal;

	private UITextMeshPro txtCD;

	private Image imgDisable;

	private GameObject goHighlight;

	private bool isInit;

	public new void Init()
	{
		UIMonoBase component = GetComponent<UIMonoBase>();
		if (component != null)
		{
			if (component is MonoNewBDCardIconItem)
			{
				Init(component as MonoNewBDCardIconItem);
			}
			else if (component is MonoRoleBDCardIconItem)
			{
				Init(component as MonoRoleBDCardIconItem);
			}
			else if (component is MonoNewBDCardIconItem_Buff)
			{
				Init(component as MonoNewBDCardIconItem_Buff);
			}
			gameObject.TryGetComponent<Animation>(out ani_newGet);
			SetSelect(isSelect: false);
		}
	}

	private void Init(MonoNewBDCardIconItem monoData)
	{
		ani_skillQuality = monoData.Root.GetComponent<Animation>();
		imgBgQuality = monoData.imgBgQuality;
		imgIcon = monoData.imgIcon;
		imgDisable = monoData.imgDisable;
		goHighlight = monoData.goHighlight;
	}

	private void Init(MonoRoleBDCardIconItem monoData)
	{
		isRoleBD = true;
		ani_skillQuality = monoData.rootNormal.GetComponent<Animation>();
		imgIcon = monoData.imgSkillIcon;
		goEmpty = monoData.rootEmpty.gameObject;
		goNormal = monoData.rootNormal.gameObject;
		imgDisable = monoData.imgDisable;
	}

	private void Init(MonoNewBDCardIconItem_Buff monoData)
	{
		imgIcon = monoData.imgIcon;
		imgDisable = monoData.imgDisable;
		txtCD = monoData.txtCd;
	}

	public void ShowItemView(int id, bool playAni = false)
	{
		PassiveSkillGroup passiveSkillGroup = null;
		if (id != 0)
		{
			passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(id);
		}
		ShowItemView(passiveSkillGroup, playAni);
	}

	public void ShowItemView(PassiveSkillGroup passiveSkillGroup, bool playAni = false)
	{
		if (!isInit)
		{
			Init();
		}
		if (passiveSkillGroup == null)
		{
			UIUtils.SetActive(imgIcon.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(imgIcon.gameObject, flag: true);
		if (passiveSkillGroup.SkillGroupIconID > 0)
		{
			UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, imgIcon);
		}
		SetQuality(passiveSkillGroup.GradeLevel);
		if (playAni && ani_newGet != null)
		{
			ani_newGet.Play();
		}
	}

	public void SetSelect(bool isSelect)
	{
		if (goHighlight != null)
		{
			UIUtils.SetActive(goHighlight, isSelect);
		}
	}

	public void SetStat(bool isDisable)
	{
		if (imgDisable != null)
		{
			imgDisable.fillAmount = 1f;
			UIUtils.SetActive(imgDisable.gameObject, isDisable);
		}
		if (txtCD != null)
		{
			txtCD.text = string.Empty;
		}
	}

	public void SetCD(float remainSec, float totalSec)
	{
		if (remainSec > 0f)
		{
			if (txtCD != null)
			{
				txtCD.SetText(remainSec.ToString("0") + "S");
			}
			imgDisable.fillAmount = remainSec / totalSec;
		}
	}

	private void SetQuality(int gradeLevel)
	{
		if (ani_skillQuality == null && imgBgQuality == null)
		{
			return;
		}
		string empty = string.Empty;
		string empty2 = string.Empty;
		switch ((EItemQuality)gradeLevel)
		{
		case EItemQuality.Golden:
			empty = (isRoleBD ? "Ani_RoleBDCardIconItem_4" : "Ani_NewBDCardIconItem_4");
			empty2 = "Img_BuildCard_Bd_Frm_Yellow.png";
			break;
		case EItemQuality.Purple:
			empty = (isRoleBD ? "Ani_RoleBDCardIconItem_3" : "Ani_NewBDCardIconItem_3");
			empty2 = "Img_BuildCard_Bd_Frm_Purple.png";
			break;
		case EItemQuality.Blue:
			empty = (isRoleBD ? "Ani_RoleBDCardIconItem_2" : "Ani_NewBDCardIconItem_2");
			empty2 = "Img_BuildCard_Bd_Frm_Blue.png";
			break;
		default:
			empty = (isRoleBD ? "Ani_RoleBDCardIconItem_1" : "Ani_NewBDCardIconItem_1");
			empty2 = "Img_BuildCard_Bd_Frm_Green.png";
			break;
		}
		if (ani_skillQuality != null)
		{
			ani_skillQuality.Play(empty);
		}
		if (imgBgQuality != null)
		{
			Sprite sprite = AssetFacadeAdapter.LoadSprite("Assets/GameRes/UI/Common/Atlas/BD/" + empty2);
			if (sprite != null)
			{
				imgBgQuality.sprite = sprite;
			}
		}
	}
}
