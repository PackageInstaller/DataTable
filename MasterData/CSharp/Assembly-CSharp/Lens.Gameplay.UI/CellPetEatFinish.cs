using System;
using System.Collections;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellPetEatFinish : UIModuleAsyncImageBase, IFlymsgListCell<PetEatInfo>
{
	private const string img_food = "img_food";

	private const string txt_food = "txt_food";

	private const string txt_desc = "txt_desc";

	private const string color_food = "color_food";

	private const string color_desc = "color_desc";

	private Color[] ColorConfig = new Color[5]
	{
		LuaUtility.ParseHtmlStringColor("#3AB3FF"),
		LuaUtility.ParseHtmlStringColor("#A264FF"),
		LuaUtility.ParseHtmlStringColor("#EC9900"),
		LuaUtility.ParseHtmlStringColor("#4F525D"),
		LuaUtility.ParseHtmlStringColor("#27AE89")
	};

	private Color COLOR_GRAY = LuaUtility.ParseHtmlStringColor("#4F525D");

	private Animation anim;

	private RectTransform rectTrans;

	public WaitForSeconds waitForSeconds_1;

	public WaitForSeconds waitForSeconds_2;

	public WaitForSeconds waitForSeconds_3;

	public Action OnNext { get; set; }

	public Action OnEnd { get; set; }

	public Action OnPrepare { get; set; }

	public override void Created()
	{
		base.Created();
		anim = gameObject.GetComponent<Animation>();
		rectTrans = gameObject.GetComponent<RectTransform>();
	}

	public void Show(PetEatInfo msg)
	{
		InitAsyncImageLoad();
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(msg.petGuid);
		if (pet != null)
		{
			bind.SetString("txt_desc", TDWordsTable.Get("notice_home_pet_eat", pet.petName));
			bind.SetColor("color_desc", COLOR_GRAY);
		}
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)msg.foodId);
		if (data != null)
		{
			bind.SetLangString("txt_food", data.name);
			bind.SetColor("color_food", ColorConfig[data.rarity]);
			LoadImageAsync(bind.Get<LImage>("img_food"), data.icon[0]);
		}
		FinishImageLoadSetup(OnAsyncLoadComplete, "petEatFinishImageLoad");
	}

	private void OnAsyncLoadComplete()
	{
		if (!ShowUIAfterImageLoad())
		{
			OnEnd?.Invoke();
			return;
		}
		rectTrans.anchoredPosition = new Vector2(0f, -35f);
		OnPrepare?.Invoke();
		uiBinding.StartCoroutine(Flow());
	}

	private IEnumerator Flow()
	{
		anim.Play("anim_petEatFinish_show");
		yield return waitForSeconds_1;
		OnNext?.Invoke();
		yield return waitForSeconds_2;
		anim.Play("anim_rewardmsg_hide");
		yield return waitForSeconds_3;
		OnEnd?.Invoke();
	}
}
