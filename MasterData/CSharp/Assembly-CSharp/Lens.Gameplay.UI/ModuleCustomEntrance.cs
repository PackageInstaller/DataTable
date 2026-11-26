using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleCustomEntrance : UIModule
{
	private const string OnClick_Sex = "onClick_sex";

	private const string OnClick_Eye = "onClick_Eye";

	private const string OnClick_Ear = "onClick_Ear";

	private const string OnClick_Hair = "onClick_Hair";

	private const string OnClick_Skin = "onClick_Skin";

	private const string Btn_Eye = "btn_eye";

	private const string Btn_Ear = "btn_ear";

	private const string Btn_Hair = "btn_hair";

	private const string Btn_Skin = "btn_skin";

	private Dictionary<EPlayerModType, RectTransform> btnTransDic = new Dictionary<EPlayerModType, RectTransform>();

	public override void BindComponent()
	{
		base.BindComponent();
		btnTransDic.set_Item(EPlayerModType.Eye, bind.GetComponent<RectTransform>("btn_eye"));
		btnTransDic.set_Item(EPlayerModType.Ear, bind.GetComponent<RectTransform>("btn_ear"));
		btnTransDic.set_Item(EPlayerModType.Hair, bind.GetComponent<RectTransform>("btn_hair"));
		btnTransDic.set_Item(EPlayerModType.Skin, bind.GetComponent<RectTransform>("btn_skin"));
	}

	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RegisterEvents();
	}

	private void RegisterEvents()
	{
		bind.SetAction("onClick_Eye", () =>
		{
			OnClickTab(EPlayerModType.Eye);
		});
		bind.SetAction("onClick_Ear", () =>
		{
			OnClickTab(EPlayerModType.Ear);
		});
		bind.SetAction("onClick_Hair", () =>
		{
			OnClickTab(EPlayerModType.Hair);
		});
		bind.SetAction("onClick_Skin", () =>
		{
			OnClickTab(EPlayerModType.Skin);
		});
		bind.SetAction("onClick_sex", () =>
		{
			OnClickSex();
		});
	}

	private void OnClickTab(EPlayerModType modType)
	{
		(parent as PageCustomPlayer)?.OnClickPartTab((int)modType);
	}

	private void OnClickSex()
	{
		(parent as PageCustomPlayer)?.OnClickSexChange();
	}

	public void SetBtnsVisible(bool visible)
	{
		foreach (KeyValuePair<EPlayerModType, RectTransform> item in btnTransDic)
		{
			if (item.Value != null)
			{
				item.Value.gameObject.SetActive(visible);
			}
		}
	}
}
