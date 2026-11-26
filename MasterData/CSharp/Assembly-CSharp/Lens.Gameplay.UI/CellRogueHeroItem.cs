using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRogueHeroItem : UIModule
{
	private CellHeroHeadItemCircle cellHeroHeadItemCircle;

	private GameObject objHero;

	private GameObject objEmpty;

	private LButton btn;

	private ulong guid;

	public override void Created()
	{
		objHero = bind.GetComponent<RectTransform>("cellHero").gameObject;
		objEmpty = bind.GetComponent<Transform>("cellEmpty").gameObject;
		btn = bind.GetComponent<LButton>("btn");
		cellHeroHeadItemCircle = AddModule<CellHeroHeadItemCircle, GameObject>(this, objHero);
		btn.onClick.AddListener(OnClick_Btn);
	}

	public override void Destroy()
	{
		base.Destroy();
		btn.onClick.RemoveAllListeners();
	}

	private void OnClick_Btn()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("formationType", 3);
		luaOptions.table.Set("teamIndex", 1);
		luaOptions.table.Set("heroGuid", guid);
		UIManager.Open("pageQuickFormation", luaOptions);
	}

	public void SetHeroGUID(ulong guid)
	{
		this.guid = guid;
		if (guid == 0L)
		{
			objHero.SetActive(value: false);
			objEmpty.SetActive(value: true);
		}
		else
		{
			objHero.SetActive(value: true);
			objEmpty.SetActive(value: false);
			cellHeroHeadItemCircle.scriptObject.DoAction("setHeroGUID", guid);
		}
	}

	public void SetClickEnable(bool enable)
	{
		btn.enabled = enable;
	}
}
