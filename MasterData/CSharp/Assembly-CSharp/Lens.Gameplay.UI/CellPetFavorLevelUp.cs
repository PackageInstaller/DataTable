using System;
using System.Collections;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellPetFavorLevelUp : UIModuleAsyncImageBase, IFlymsgListCell<FlymsgPetFavorLevelUp.PetFavorLevelUpMsg>
{
	private const string favorLevelText = "favorLevelText";

	private const string favorLevelTextLeft = "favorLevelTextLeft";

	private const string petImg = "petImg";

	private const string petImgLeft = "petImgLeft";

	private const string content = "content";

	private const string contentLeft = "contentLeft";

	public WaitForSeconds waitForSeconds_1;

	public WaitForSeconds waitForSeconds_2;

	public WaitForSeconds waitForSeconds_3;

	private Animation anim;

	private RectTransform rectTrans;

	public Action OnNext { get; set; }

	public Action OnEnd { get; set; }

	public Action OnPrepare { get; set; }

	public override void Created()
	{
		base.Created();
		anim = gameObject.GetComponent<Animation>();
		rectTrans = gameObject.GetComponent<RectTransform>();
	}

	public void Show(FlymsgPetFavorLevelUp.PetFavorLevelUpMsg msg)
	{
		InitAsyncImageLoad();
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(msg.petGuid);
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(pet.configId);
		string petPixelIconPath = GetPetPixelIconPath(data, (int)pet.IsSpecialPet());
		if (msg.isLeft)
		{
			bind.SetString("favorLevelTextLeft", "Lv." + pet.favorLv);
			bind.SetBool("content", val: false);
			bind.SetBool("contentLeft", val: true);
			LoadImageAsync(bind.Get<LImage>("petImgLeft"), petPixelIconPath);
		}
		else
		{
			bind.SetString("favorLevelText", "Lv." + pet.favorLv);
			bind.SetBool("content", val: true);
			bind.SetBool("contentLeft", val: false);
			LoadImageAsync(bind.Get<LImage>("petImg"), petPixelIconPath);
		}
		FinishImageLoadSetup(OnAsyncLoadComplete, "petFavorLevelUpImageLoad");
	}

	private string GetPetPixelIconPath(TDPet petTpl, int special)
	{
		if (special > 0 && petTpl.petPixelIconSp != null)
		{
			int num = special - 1;
			if (num >= 0 && num < petTpl.petPixelIconSp.Count)
			{
				List<string> list = petTpl.petPixelIconSp.get_Item(num);
				if (list != null && list.Count > 0 && !string.IsNullOrEmpty(list.get_Item(0)))
				{
					return list.get_Item(0);
				}
			}
		}
		if (petTpl.petPixelIcon == null || petTpl.petPixelIcon.Length == 0)
		{
			return string.Empty;
		}
		return petTpl.petPixelIcon[0];
	}

	private void OnAsyncLoadComplete()
	{
		if (!ShowUIAfterImageLoad())
		{
			OnEnd?.Invoke();
			return;
		}
		rectTrans.anchoredPosition = new Vector2(0f, -35f);
		uiBinding.StartCoroutine(Flow());
	}

	private IEnumerator Flow()
	{
		AudioManager.Play("Play_SFX_System_HUD_Qibo_BondUp");
		anim.Play("anim_petEatFinish_show");
		yield return waitForSeconds_1;
		OnNext?.Invoke();
		yield return waitForSeconds_2;
		anim.Play("anim_rewardmsg_hide");
		yield return waitForSeconds_3;
		OnEnd?.Invoke();
	}
}
